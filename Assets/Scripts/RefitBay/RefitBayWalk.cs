// Walk-around controller for the Refit bay scene (Assets/Scenes/RefitBay.unity,
// built by Breachline.EditorTools.RefitBaySceneBuilder).
// The player is a depot pilot on foot: W A S D walk, Shift run, left-drag orbit, wheel zoom.
// The bay mech walks from the hauler to the service pad and turns to the bay door.
// The ring robot trolley circles its overhead track and its saw disc spins.
// A small OnGUI HUD shows the controls, the hauler card and the bay card.
// Public state (stage, nearBayNow, nearTruckNow, PilotPosition, MechAtBay) is read by the checks.

using UnityEngine;

namespace Breachline.RefitBay
{
    [RequireComponent(typeof(CharacterController))]
    public class RefitBayWalk : MonoBehaviour
    {
        [Header("Pilot rig")]
        public Transform rig;
        public Transform legL, legR, armL, armR;
        public float walkSpeed = 4.2f;
        public float runFactor = 1.7f;
        public float turnRate = 720f;
        public float gravity = -25f;
        public float startYaw = 180f;

        [Header("Chase camera")]
        public Camera chaseCamera;
        public float camYaw;
        public float camDist = 11.5f;
        public float camH = 5.8f;
        public float lookHeight = 1.85f;
        public float zoomMin = 5f, zoomMax = 30f, heightMin = 2.6f, heightMax = 8.6f;
        public float dragYaw = 3.4f, dragHeight = 0.3f;
        // Camera blockers: x0, z0, x1, z1 (container stacks, generator, dumpster, hauler).
        public Vector4[] camBlockers;

        [Header("Bay mech")]
        public Transform mech;
        public Transform mechLegL, mechLegR;
        public Vector3 mechStart = new Vector3(4.6f, 0f, 14f);
        public Vector3 mechDoor = new Vector3(0f, 0f, 9.0f);
        public Vector3 mechPad = Vector3.zero;
        public float mechSpeed = 2.4f;
        public float mechTurnTime = 0.9f;

        [Header("Ring robot")]
        public Transform ringTrolley;
        public Transform ringSaw;
        public float ringCenterX = 0f, ringCenterZ = 1f, ringRadius = 4.9f;
        public float ringAngle = 23f;
        public float ringSpeed = 10f;
        public float sawSpeed = 300f;
        public bool ringOn = true;

        [Header("Zones")]
        public float nearBay = 7.2f;
        public float nearTruck = 5.0f;
        public Vector2 bayPoint = new Vector2(0f, 1.15f);
        public Vector2 truckPoint = new Vector2(11f, 14.5f);

        // Runtime state.
        public string stage = "incoming";   // incoming -> turnIn -> atBay
        public bool nearBayNow, nearTruckNow;
        public bool inputEnabled = true;
        public Vector2 externalMove;
        public bool externalRun;
        public bool Dragging { get; private set; }

        CharacterController cc;
        float vertical, gait, moveAmt, yaw;
        float mechX, mechZ, mechYaw = 180f, mechTurnT, mechGait, mechFrom, mechTo;
        int mechLeg;
        Quaternion armLBase = Quaternion.identity, armRBase = Quaternion.identity;
        Quaternion mechLegLBase = Quaternion.identity, mechLegRBase = Quaternion.identity;

        // HUD.
        float hudK = -1f;
        Texture2D white;
        GUIStyle titleStyle, subStyle, hintStyle, chipTitle, chipSub, panelTitle, panelBody;

        public Vector3 PilotPosition { get { return transform.position; } }
        public bool MechAtBay { get { return stage == "atBay"; } }
        public int MechLeg { get { return mechLeg; } }
        public float GaitPhase { get { return gait; } }

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            yaw = startYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (armL != null) armLBase = armL.localRotation;
            if (armR != null) armRBase = armR.localRotation;
            if (mechLegL != null) mechLegLBase = mechLegL.localRotation;
            if (mechLegR != null) mechLegRBase = mechLegR.localRotation;
            if (mech != null)
            {
                mechX = mechStart.x;
                mechZ = mechStart.z;
                mechYaw = 180f;
                mech.position = new Vector3(mechX, 0f, mechZ);
                mech.rotation = Quaternion.Euler(0f, mechYaw, 0f);
            }
            if (ringTrolley != null)
            {
                float a = ringAngle * Mathf.Deg2Rad;
                Vector3 rp = ringTrolley.position;
                rp.x = ringCenterX + Mathf.Cos(a) * ringRadius;
                rp.z = ringCenterZ + Mathf.Sin(a) * ringRadius;
                ringTrolley.position = rp;
                ringTrolley.rotation = Quaternion.Euler(0f, 90f - ringAngle, 0f);
            }
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (dt <= 0f) return;
            ReadLook();
            UpdatePilot(dt);
            UpdateMech(dt);
            UpdateRing(dt);
        }

        void ReadLook()
        {
            if (!inputEnabled) { Dragging = false; return; }
            if (Input.GetMouseButtonDown(0)) Dragging = true;
            if (Input.GetMouseButtonUp(0) && !Input.GetMouseButton(0)) Dragging = false;
            if (Dragging)
            {
                camYaw -= Input.GetAxisRaw("Mouse X") * dragYaw;
                camH -= Input.GetAxisRaw("Mouse Y") * dragHeight;
            }
            camYaw = Mathf.Repeat(camYaw + 180f, 360f) - 180f;
            camH = Mathf.Clamp(camH, heightMin, heightMax);
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.01f)
                camDist = Mathf.Clamp(camDist * (wheel > 0f ? 0.92f : 1.08f), zoomMin, zoomMax);
        }

        void UpdatePilot(float dt)
        {
            float h, v;
            bool run;
            if (inputEnabled)
            {
                h = Input.GetAxisRaw("Horizontal");
                v = Input.GetAxisRaw("Vertical");
                run = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            }
            else
            {
                h = externalMove.x;
                v = externalMove.y;
                run = externalRun;
            }

            Vector2 mv = new Vector2(h, v);
            if (mv.sqrMagnitude > 1f) mv.Normalize();
            bool moving = mv.sqrMagnitude > 0.01f;

            if (moving)
            {
                float cy = camYaw * Mathf.Deg2Rad;
                float cs = Mathf.Cos(cy), sn = Mathf.Sin(cy);
                Vector3 dir = new Vector3(-sn * mv.y + cs * mv.x, 0f, -cs * mv.y - sn * mv.x);
                dir.Normalize();
                float sp = walkSpeed * (run ? runFactor : 1f);
                if (cc != null && cc.enabled)
                {
                    vertical = cc.isGrounded ? -3f : vertical + gravity * dt;
                    cc.Move((dir * sp + Vector3.up * vertical) * dt);
                }
                else
                {
                    transform.position += dir * sp * dt;
                }
                yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                gait += sp * dt;
            }
            else if (cc != null && cc.enabled)
            {
                vertical = cc.isGrounded ? -3f : vertical + gravity * dt;
                cc.Move(Vector3.up * vertical * dt);
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, yaw, 0f), turnRate * dt);

            // Gait: legs swing in counter phase, arms counter-swing, rig bobs.
            moveAmt = Mathf.MoveTowards(moveAmt, moving ? 1f : 0f, dt * 8f);
            float ph = gait * 3.3f;
            float sw = Mathf.Sin(ph) * moveAmt;
            if (rig != null) rig.localPosition = new Vector3(0f, 0.035f * Mathf.Abs(Mathf.Sin(ph)) * moveAmt, 0f);
            if (legL != null) legL.localRotation = Quaternion.Euler(-sw * 29f, 0f, 0f);
            if (legR != null) legR.localRotation = Quaternion.Euler(sw * 29f, 0f, 0f);
            if (armL != null) armL.localRotation = armLBase * Quaternion.Euler(sw * 21f + 2f * moveAmt, 0f, 0f);
            if (armR != null) armR.localRotation = armRBase * Quaternion.Euler(-sw * 21f + 2f * moveAmt, 0f, 0f);

            Vector3 p = transform.position;
            float bx = p.x - bayPoint.x, bz = p.z - bayPoint.y;
            nearBayNow = bx * bx + bz * bz < nearBay * nearBay;
            float tx = p.x - truckPoint.x, tz = p.z - truckPoint.y;
            nearTruckNow = tx * tx + tz * tz < nearTruck * nearTruck;
        }

        void UpdateMech(float dt)
        {
            if (mech == null) return;
            float bob = 0f, legSwing = 0f;
            if (stage == "incoming")
            {
                Vector3 target = mechLeg == 0 ? mechDoor : mechPad;
                float dx = target.x - mechX, dz = target.z - mechZ;
                float d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < 0.05f)
                {
                    mechX = target.x;
                    mechZ = target.z;
                    if (mechLeg == 0)
                    {
                        mechLeg = 1;
                    }
                    else
                    {
                        stage = "turnIn";
                        mechTurnT = 0f;
                        mechFrom = mechYaw;
                        mechTo = 0f;
                    }
                }
                else
                {
                    float step = Mathf.Min(d, mechSpeed * dt);
                    mechX += dx / d * step;
                    mechZ += dz / d * step;
                    float want = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
                    mechYaw = Mathf.MoveTowardsAngle(mechYaw, want, 180f * dt);
                    mechGait += step;
                    bob = 0.07f * Mathf.Abs(Mathf.Sin(mechGait * 1.3f));
                    legSwing = Mathf.Sin(mechGait * 2.2f) * 15f;
                }
            }
            else if (stage == "turnIn")
            {
                mechTurnT += dt;
                float u = Mathf.Clamp01(mechTurnT / Mathf.Max(0.05f, mechTurnTime));
                float e = u * u * (3f - 2f * u);
                mechYaw = Mathf.LerpAngle(mechFrom, mechTo, e);
                if (u >= 1f)
                {
                    mechYaw = mechTo;
                    stage = "atBay";
                }
            }
            mech.position = new Vector3(mechX, bob, mechZ);
            mech.rotation = Quaternion.Euler(0f, mechYaw, 0f);
            if (mechLegL != null) mechLegL.localRotation = mechLegLBase * Quaternion.Euler(legSwing, 0f, 0f);
            if (mechLegR != null) mechLegR.localRotation = mechLegRBase * Quaternion.Euler(-legSwing, 0f, 0f);
        }

        void UpdateRing(float dt)
        {
            if (ringTrolley != null && ringOn)
            {
                ringAngle += ringSpeed * dt;
                if (ringAngle > 360f) ringAngle -= 360f;
                float a = ringAngle * Mathf.Deg2Rad;
                Vector3 p = ringTrolley.position;
                p.x = ringCenterX + Mathf.Cos(a) * ringRadius;
                p.z = ringCenterZ + Mathf.Sin(a) * ringRadius;
                ringTrolley.position = p;
                ringTrolley.rotation = Quaternion.Euler(0f, 90f - ringAngle, 0f);
            }
            if (ringSaw != null && ringOn) ringSaw.Rotate(0f, sawSpeed * dt, 0f, Space.Self);
        }

        void LateUpdate()
        {
            if (chaseCamera == null) return;
            Vector3 p = transform.position;
            float cy = camYaw * Mathf.Deg2Rad;
            float ox = Mathf.Sin(cy), oz = Mathf.Cos(cy);
            float cd = camDist;
            if (CamOk(p.x, p.z) && !CamOk(p.x + ox * cd, p.z + oz * cd))
            {
                float lo = 0f, hi = 1f;
                for (int i = 0; i < 12; i++)
                {
                    float mid = (lo + hi) * 0.5f;
                    if (CamOk(p.x + ox * cd * mid, p.z + oz * cd * mid)) lo = mid; else hi = mid;
                }
                cd *= Mathf.Max(0.08f, lo);
            }
            Vector3 target = new Vector3(p.x, p.y + lookHeight, p.z);
            Vector3 camPos = new Vector3(p.x + ox * cd, camH, p.z + oz * cd);
            chaseCamera.transform.position = camPos;
            chaseCamera.transform.rotation = Quaternion.LookRotation(target - camPos, Vector3.up);
        }

        // True when a camera position is inside the walkable envelope and not inside a blocker.
        public bool CamOk(float x, float z)
        {
            if (camBlockers != null)
            {
                for (int i = 0; i < camBlockers.Length; i++)
                {
                    Vector4 b = camBlockers[i];
                    if (x > b.x && x < b.z && z > b.y && z < b.w) return false;
                }
            }
            if (z >= 7.8f) return Mathf.Abs(x) <= 18.5f && z <= 31f;
            return Mathf.Abs(x) <= 10.25f && z >= -4.55f;
        }

        // Move the pilot at once (checks and quick jumps).
        public void Teleport(float x, float z, float newYaw)
        {
            bool was = cc != null && cc.enabled;
            if (cc != null) cc.enabled = false;
            transform.position = new Vector3(x, 0.08f, z);
            yaw = newYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            vertical = 0f;
            if (cc != null) cc.enabled = was;
        }

        public void SetView(float newYaw, float newDist, float newHeight)
        {
            camYaw = newYaw;
            camDist = newDist;
            camH = newHeight;
        }

        // ---------------------------------------------------------------- HUD

        void EnsureHud()
        {
            float k = Mathf.Clamp(Screen.height / 800f, 0.75f, 2.2f);
            if (titleStyle != null && Mathf.Abs(k - hudK) < 0.01f) return;
            hudK = k;
            if (white == null) white = Texture2D.whiteTexture;
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = Mathf.RoundToInt(19f * k);
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleLeft;
            subStyle = new GUIStyle(GUI.skin.label);
            subStyle.fontSize = Mathf.RoundToInt(12.5f * k);
            subStyle.alignment = TextAnchor.MiddleLeft;
            hintStyle = new GUIStyle(GUI.skin.label);
            hintStyle.fontSize = Mathf.RoundToInt(12.5f * k);
            hintStyle.alignment = TextAnchor.MiddleCenter;
            chipTitle = new GUIStyle(GUI.skin.label);
            chipTitle.fontSize = Mathf.RoundToInt(16f * k);
            chipTitle.fontStyle = FontStyle.Bold;
            chipTitle.alignment = TextAnchor.MiddleCenter;
            chipSub = new GUIStyle(GUI.skin.label);
            chipSub.fontSize = Mathf.RoundToInt(12.5f * k);
            chipSub.alignment = TextAnchor.MiddleCenter;
            panelTitle = new GUIStyle(GUI.skin.label);
            panelTitle.fontSize = Mathf.RoundToInt(16f * k);
            panelTitle.fontStyle = FontStyle.Bold;
            panelTitle.alignment = TextAnchor.MiddleLeft;
            panelBody = new GUIStyle(GUI.skin.label);
            panelBody.fontSize = Mathf.RoundToInt(12.5f * k);
            panelBody.alignment = TextAnchor.MiddleLeft;
        }

        void Plate(Rect r, Color c)
        {
            Color o = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, white);
            GUI.color = o;
        }

        void OnGUI()
        {
            EnsureHud();
            float k = hudK;
            float sw = Screen.width, sh = Screen.height;
            Color gold = new Color(1f, 0.74f, 0.34f, 1f);
            Color teal = new Color(0.50f, 0.90f, 0.84f, 1f);
            Color bg = new Color(0.02f, 0.03f, 0.04f, 0.66f);

            // Top-left title plate.
            Rect tl = new Rect(24f * k, 20f * k, 430f * k, 62f * k);
            Plate(tl, bg);
            Plate(new Rect(tl.x, tl.y, 4f * k, tl.height), gold);
            titleStyle.normal.textColor = new Color(0.95f, 0.96f, 0.97f);
            GUI.Label(new Rect(tl.x + 16f * k, tl.y + 6f * k, tl.width - 20f * k, 28f * k), "IRONHOLD MECHA DEPOT", titleStyle);
            subStyle.normal.textColor = new Color(0.72f, 0.78f, 0.82f);
            GUI.Label(new Rect(tl.x + 16f * k, tl.y + 33f * k, tl.width - 20f * k, 22f * k), "REFIT BAY 01  ·  WALK-AROUND", subStyle);

            // Top-centre hint pill.
            Rect hint = new Rect(sw * 0.5f - 285f * k, 22f * k, 570f * k, 30f * k);
            Plate(hint, bg);
            hintStyle.normal.textColor = new Color(0.88f, 0.91f, 0.93f);
            GUI.Label(hint, "W A S D  walk   ·   Shift  run   ·   drag  look   ·   wheel  zoom", hintStyle);

            // Bay card.
            if (nearBayNow)
            {
                Rect p = new Rect(24f * k, 96f * k, 430f * k, 112f * k);
                Plate(p, bg);
                Plate(new Rect(p.x, p.y, 4f * k, p.height), teal);
                panelTitle.normal.textColor = teal;
                GUI.Label(new Rect(p.x + 16f * k, p.y + 8f * k, p.width - 20f * k, 26f * k), "REFIT BAY 01", panelTitle);
                panelBody.normal.textColor = new Color(0.88f, 0.91f, 0.93f);
                string l1 = stage == "atBay" ? "Bay mech docked on pad  ·  drive plates locked" : "Bay mech incoming  ·  keep the pad clear";
                GUI.Label(new Rect(p.x + 16f * k, p.y + 36f * k, p.width - 20f * k, 22f * k), l1, panelBody);
                GUI.Label(new Rect(p.x + 16f * k, p.y + 58f * k, p.width - 20f * k, 22f * k), "Pilot on foot  ·  hauler ready in the yard", panelBody);
                GUI.Label(new Rect(p.x + 16f * k, p.y + 80f * k, p.width - 20f * k, 22f * k), "Ring bot  ·  overhead track  ·  paint cycle", panelBody);
            }

            // Hauler card.
            if (nearTruckNow)
            {
                float w = 520f * k, h = 74f * k;
                Rect c = new Rect(sw * 0.5f - w * 0.5f, sh - h - 28f * k, w, h);
                Plate(c, bg);
                Plate(new Rect(c.x, c.y, c.width, 3f * k), gold);
                chipTitle.normal.textColor = new Color(0.96f, 0.96f, 0.96f);
                GUI.Label(new Rect(c.x, c.y + 8f * k, c.width, 26f * k), "HAULER 04  —  REFIT RUN", chipTitle);
                chipSub.normal.textColor = new Color(0.80f, 0.85f, 0.88f);
                string msg = stage == "incoming" ? "Bay mech walking to the service pad" : "Bay mech on the pad  ·  ready for refit";
                GUI.Label(new Rect(c.x, c.y + 38f * k, c.width, 24f * k), msg, chipSub);
            }
        }
    }
}

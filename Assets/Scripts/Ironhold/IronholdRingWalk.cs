// First-person walk controller for the Ironhold ring level (Assets/Scenes/IronholdRing.unity,
// built by Breachline.EditorTools.IronholdRingSceneBuilder).
// Walk: WASD or arrow keys, Shift runs, hold the right mouse button and drag to look.
// Camera presets: C toggles the free camera (off at start), [ and ] cycle the 12 ring cameras.
// A HUD shows the current area name and the controls. Public state (CurrentZoneName,
// PresetMode, PresetLabel, PilotPosition) and the externalMove / inputEnabled test hooks are
// read by the play-mode checks and the editor self-test.

using UnityEngine;

namespace Breachline.Ironhold
{
    [RequireComponent(typeof(CharacterController))]
    public class IronholdRingWalk : MonoBehaviour
    {
        [Header("Walk")]
        public float walkSpeed = 4f;
        public float runSpeed = 8f;
        public float eyeHeight = 1.7f;
        public float lookSensitivity = 2.2f;
        public float gravity = -25f;

        [Header("Cameras")]
        public Camera walkCamera;
        public Camera presetCamera;
        public Vector3[] presetPos;
        public Vector3[] presetLook;
        public float[] presetFov;
        public string[] presetLabels;

        [Header("Areas")]
        public string[] zoneNames;
        public Vector3[] zonePoints;
        public float[] zoneReach;

        // Test hooks: when inputEnabled is false the move vector and run flag drive the walk.
        public bool inputEnabled = true;
        public Vector2 externalMove;
        public bool externalRun;

        CharacterController cc;
        float yaw, pitch, vertical;
        bool presetMode;
        int presetIndex;
        string zoneName = "";

        public string CurrentZoneName { get { return zoneName; } }
        public bool PresetMode { get { return presetMode; } }
        public int PresetIndex { get { return presetIndex; } }
        public int PresetCount { get { return presetPos != null ? presetPos.Length : 0; } }
        public string PresetLabel
        {
            get
            {
                if (presetLabels == null || presetLabels.Length == 0) return "";
                int i = ((presetIndex % presetLabels.Length) + presetLabels.Length) % presetLabels.Length;
                return presetLabels[i];
            }
        }
        public Vector3 PilotPosition { get { return transform.position; } }
        public float Yaw { get { return yaw; } }

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;
            pitch = 0f;
            vertical = 0f;
            if (walkCamera != null)
            {
                walkCamera.transform.localPosition = new Vector3(0f, eyeHeight, 0f);
                walkCamera.transform.localRotation = Quaternion.identity;
            }
            if (presetCamera != null) presetCamera.enabled = false;
            ApplyPreset();
            zoneName = NearestZone(out zoneName);
        }

        /// <summary>Move the pilot to a spot and set the facing (used by checks).</summary>
        public void Teleport(Vector3 pos, float newYaw)
        {
            if (cc != null) cc.enabled = false;
            transform.position = pos;
            yaw = newYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            vertical = 0f;
            pitch = 0f;
            if (walkCamera != null) walkCamera.transform.localRotation = Quaternion.identity;
            if (cc != null) cc.enabled = true;
            zoneName = NearestZone(out zoneName);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (dt <= 0f) return;

            if (inputEnabled)
            {
                if (Input.GetMouseButton(1))
                {
                    yaw += Input.GetAxisRaw("Mouse X") * lookSensitivity;
                    pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * lookSensitivity, -80f, 80f);
                }
                if (Input.GetKeyDown(KeyCode.C)) SetPresetMode(!presetMode);
                if (presetMode)
                {
                    int dir = 0;
                    if (Input.GetKeyDown(KeyCode.RightBracket)) dir = 1;
                    else if (Input.GetKeyDown(KeyCode.LeftBracket)) dir = -1;
                    if (dir != 0) CyclePreset(dir);
                }
            }

            if (presetMode)
            {
                UpdateZone();
                UpdatePresetCamera();
                return;
            }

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
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (moving)
            {
                Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(mv.x, 0f, mv.y);
                dir.Normalize();
                float sp = run ? runSpeed : walkSpeed;
                if (cc != null && cc.enabled)
                {
                    vertical = cc.isGrounded ? -3f : vertical + gravity * dt;
                    cc.Move((dir * sp + Vector3.up * vertical) * dt);
                }
                else
                {
                    transform.position += dir * sp * dt;
                }
            }
            else if (cc != null && cc.enabled)
            {
                vertical = cc.isGrounded ? -3f : vertical + gravity * dt;
                cc.Move(Vector3.up * vertical * dt);
            }

            if (walkCamera != null)
            {
                walkCamera.transform.localPosition = new Vector3(0f, eyeHeight, 0f);
                walkCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
            UpdateZone();
        }

        public void SetPresetMode(bool on)
        {
            if (on && PresetCount == 0) return;
            presetMode = on;
            if (walkCamera != null) walkCamera.enabled = !on;
            if (presetCamera != null) presetCamera.enabled = on;
            if (on) UpdatePresetCamera();
        }

        public void CyclePreset(int dir)
        {
            int n = PresetCount;
            if (n == 0) return;
            presetIndex = ((presetIndex + dir) % n + n) % n;
            UpdatePresetCamera();
        }

        void ApplyPreset()
        {
            if (presetCamera == null || presetPos == null || presetLook == null || PresetCount == 0) return;
            int n = presetPos.Length;
            int i = ((presetIndex % n) + n) % n;
            presetCamera.transform.position = presetPos[i];
            if (presetLook.Length > i)
            {
                Vector3 look = presetLook[i];
                Vector3 d = look - presetPos[i];
                if (d.sqrMagnitude > 0.001f) presetCamera.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
            }
            if (presetFov != null && presetFov.Length > i) presetCamera.fieldOfView = presetFov[i];
        }

        void UpdatePresetCamera()
        {
            ApplyPreset();
            if (walkCamera != null && walkCamera.enabled) walkCamera.enabled = false;
            if (presetCamera != null && !presetCamera.enabled) presetCamera.enabled = true;
        }

        void UpdateZone()
        {
            string z = NearestZone(out z);
            if (!string.IsNullOrEmpty(z)) zoneName = z;
        }

        // Name of the area whose point is nearest within its reach; keeps the last area in corridors.
        string NearestZone(out string keep)
        {
            keep = zoneName;
            if (zoneNames == null || zonePoints == null || zoneNames.Length == 0) return "";
            Vector3 p = transform.position;
            float best = float.MaxValue;
            string found = "";
            for (int i = 0; i < zoneNames.Length && i < zonePoints.Length; i++)
            {
                float dx = p.x - zonePoints[i].x;
                float dz = p.z - zonePoints[i].z;
                float d = Mathf.Sqrt(dx * dx + dz * dz);
                float reach = zoneReach != null && i < zoneReach.Length ? zoneReach[i] : 40f;
                if (d <= reach && d < best) { best = d; found = zoneNames[i]; }
            }
            return found;
        }

        // ----- HUD -----

        GUIStyle zoneStyle, hintStyle, camStyle;

        void OnGUI()
        {
            if (zoneStyle == null)
            {
                zoneStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
                zoneStyle.normal.textColor = new Color(1f, 0.92f, 0.70f);
                hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 13 };
                hintStyle.normal.textColor = new Color(0.86f, 0.90f, 0.94f);
                camStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
                camStyle.normal.textColor = new Color(0.55f, 0.95f, 0.90f);
            }
            float x = 18f, y = 16f;
            string zone = string.IsNullOrEmpty(zoneName) ? "IRONHOLD MECHA DEPOT" : zoneName;
            GUI.Label(new Rect(x + 2f, y + 2f, 700f, 28f), zone, zoneStyle);
            GUI.Label(new Rect(x, y, 700f, 28f), zone, zoneStyle);
            y += 30f;
            if (presetMode)
            {
                string line = "CAMERA: " + PresetLabel + "  ( [ and ] cycle, C back to walk )";
                GUI.Label(new Rect(x + 1f, y + 1f, 700f, 24f), line, camStyle);
                GUI.Label(new Rect(x, y, 700f, 24f), line, camStyle);
                y += 24f;
            }
            else
            {
                string line = "WASD walk   Shift run   Right mouse drag look   C camera presets";
                GUI.Label(new Rect(x + 1f, y + 1f, 760f, 22f), line, hintStyle);
                GUI.Label(new Rect(x, y, 760f, 22f), line, hintStyle);
            }
        }
    }
}

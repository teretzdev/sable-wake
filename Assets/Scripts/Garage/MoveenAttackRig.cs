// Rig and attack loop player for the Moveen "2 leg robot" in the Garage configurator
// (Ironhold handoff item 2, Dec 30, 2026).
//
// The "2 leg robot" prefab has two IK legs, a procedural walk and a body block, but no arms and
// no attack motion. MoveenAttackRig adds a simple upper-body rig at run time (a torso pivot with
// two shoulder / elbow / hand chains and shoulder pads, built from Unity cubes, no downloaded
// art) and plays the 10 Ironhold roster attack loops of the shown mech (mech-roster.json:
// 46 mechs x 10 = 460 loops).
//
// Each loop uses its own data: timing frames (windup / active / recover) and event target
// (handR, footL, muzzle, shoulder ...). EffectorFor maps every target to the right arm, left arm,
// right leg, left leg or body. At hitAt (the CreateAbility event frame) the loop counts a hit,
// sets LastEvent and shows a short hit flash at the effector. Loops repeat until StopAttack.
//
// Loading: IronholdKit.EnsureLoaded() (File.ReadAllText in the Editor and desktop builds;
// WebGL loading is not wired here, as in the rest of the Garage configurator).
// Self-test hooks: ShowRoster, PlayAttack, SelectAttack, StopAttack, NextAttack, PrevAttack,
// TogglePlay, Tick(dt) (works in edit mode), Phase, PhaseName, HitCount, LastEvent, EffectorFor.

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Garage
{
    [DefaultExecutionOrder(100)]
    public class MoveenAttackRig : MonoBehaviour
    {
        public enum Effector { Body, ArmL, ArmR, LegL, LegR }
        public enum AttackPhase { Idle, Windup, Active, Recover }

        // The prefab bounds start at y = -0.42, so the root sits 0.42 * scale above the floor.
        public const float RobotFootLift = 0.42f;

        // Scene builder links (set by GarageSceneBuilder).
        public Transform robot;
        public Material robotMaterial;
        public Material armorMaterial;
        public Material fxMaterial;
        public float baseScale = 0.8f;        // display scale for a roster mech at referenceHeight (guess)
        public float referenceHeight = 3.6f;  // roster height in metres that uses baseScale (guess)

        // Rig joints (armature-local coordinates of the 2 leg robot, about 6 m tall at scale 1).
        Transform armature, torsoPivot, shoulderL, shoulderR, elbowL, elbowR, handL, handR;
        Transform ikTargetR, ikTargetL;
        Vector3 ikRestR, ikRestL;
        Quaternion torsoRest, shoulderLRest, shoulderRRest, elbowLRest, elbowRRest;
        bool rigBuilt;
        GameObject hitFlash;
        Renderer hitFlashRenderer;

        // Roster and attack state.
        int shownIndex;
        RosterMech shownMech;
        RosterAttack attack;
        int attackIndex;
        float shownScale = 1f;
        Vector3 shownBasePos;
        bool playing;
        float time, duration, hitAt, phaseWindupEnd, phaseActiveEnd;
        bool hitFired;
        int hitCount;
        string lastEvent = "";
        float fxTimer;
        float fxLife = 0.22f;
        float fxSize = 0.3f;
        bool ikModified;
        Vector3 legOffL, legOffR;

        struct PoseKey
        {
            public Vector3 torso, shL, elL, shR, elR, legL, legR;
            public float lunge;
        }

        // ----- Public state (UI and self-test) -----

        public bool RigBuilt => rigBuilt;
        public Transform Robot => robot;
        public Transform TorsoPivot => torsoPivot;
        public Transform ShoulderL => shoulderL;
        public Transform ShoulderR => shoulderR;
        public Transform ElbowL => elbowL;
        public Transform ElbowR => elbowR;
        public Transform HandL => handL;
        public Transform HandR => handR;
        public Transform IkTargetL => ikTargetL;
        public Transform IkTargetR => ikTargetR;
        public Vector3 IkRestL => ikRestL;
        public Vector3 IkRestR => ikRestR;

        public int ShownIndex => shownIndex;
        public RosterMech ShownMech => shownMech;
        public string ShownMechId => shownMech != null ? shownMech.Id : "";
        public float DisplayScale => shownScale;
        public int AttackCount => shownMech != null ? shownMech.Attacks.Count : 0;
        public int AttackIndex => attackIndex;
        public RosterAttack CurrentAttack => attack;
        public bool IsPlaying => playing;
        public float LoopTime => time;
        public float Duration => duration;
        public float HitAt => hitAt;
        public int HitCount => hitCount;
        public string LastEvent => lastEvent;

        public Effector CurrentEffector => attack != null ? EffectorFor(attack.Target) : Effector.Body;

        public AttackPhase Phase
        {
            get
            {
                if (!playing || attack == null) return AttackPhase.Idle;
                if (time < phaseWindupEnd) return AttackPhase.Windup;
                if (time < phaseActiveEnd) return AttackPhase.Active;
                return AttackPhase.Recover;
            }
        }

        public string PhaseName
        {
            get
            {
                switch (Phase)
                {
                    case AttackPhase.Windup: return "WINDUP";
                    case AttackPhase.Active: return "ACTIVE";
                    case AttackPhase.Recover: return "RECOVER";
                    default: return "IDLE";
                }
            }
        }

        // ----- Target to effector mapping -----

        static readonly HashSet<string> LegLTargets = new HashSet<string> { "footL", "shinL", "bootL", "legL" };
        static readonly HashSet<string> LegRTargets = new HashSet<string> { "footR", "shinR", "kneeR", "bootR", "legR" };
        static readonly HashSet<string> BodyTargets = new HashSet<string>
        {
            "shoulder", "chest", "body", "core", "shield", "buckler", "offhand", "under", "jaw", "tail", "head", "torso",
        };
        static readonly HashSet<string> ArmLTargets = new HashSet<string>
        {
            "handL", "fistL", "palmL", "gauntletL", "wristL", "elbowL", "forearmL", "clawL", "bladeL", "batonL",
            "blasterL", "pistolL", "ribbonL", "ringL", "legArmL", "armL", "bucklerL",
        };
        static readonly HashSet<string> ArmRNoSideTargets = new HashSet<string>
        {
            "muzzle", "minigun", "shotgun", "launcher", "pod", "mortar", "harpoon", "tether", "winch", "hook",
            "palmCannon", "armCannon", "hand", "stock", "hammer", "sabre", "sword", "cleaver", "blade", "baton",
            "staff", "pike", "glaive", "lance",
        };

        /// <summary>Which body part swings for an attack event target string (all 71 roster targets map).</summary>
        public static Effector EffectorFor(string target)
        {
            if (string.IsNullOrEmpty(target)) return Effector.Body;
            if (LegLTargets.Contains(target)) return Effector.LegL;
            if (LegRTargets.Contains(target)) return Effector.LegR;
            if (BodyTargets.Contains(target)) return Effector.Body;
            if (ArmLTargets.Contains(target)) return Effector.ArmL;
            if (ArmRNoSideTargets.Contains(target)) return Effector.ArmR;
            if (target.EndsWith("L", StringComparison.Ordinal)) return Effector.ArmL;
            if (target.EndsWith("R", StringComparison.Ordinal)) return Effector.ArmR;
            return Effector.Body;
        }

        // ----- Unity lifecycle -----

        void Awake()
        {
            EnsureReady();
        }

        void Update()
        {
            if (Application.isPlaying) Tick(UnityEngine.Time.deltaTime);
        }

        // Runs after the Moveen procedural animation / IK scripts, so a kick can hold its leg target.
        void LateUpdate()
        {
            if (!rigBuilt || !playing || attack == null) return;
            Effector e = EffectorFor(attack.Target);
            if (e == Effector.LegL || e == Effector.LegR) ApplyLegTargets(legOffL, legOffR);
        }

        // ----- Rig building -----

        static Transform FindDeep(Transform root, string name)
        {
            if (root == null) return null;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        void AutoFindRobot()
        {
            if (robot != null) return;
            Transform arm = FindDeep(transform, "Armature");
            if (arm == null) return;
            Transform p = arm;
            while (p.parent != null && p.parent != transform) p = p.parent;
            if (p.parent == transform) robot = p;
        }

        /// <summary>Find the robot joints and build the upper-body rig once. Safe to call in edit mode.</summary>
        public void EnsureReady()
        {
            if (rigBuilt) return;
            AutoFindRobot();
            if (robot == null) return;
            armature = FindDeep(robot, "Armature");
            ikTargetR = FindDeep(robot, "IK_target");
            ikTargetL = FindDeep(robot, "IK (1)_target");
            if (armature == null || ikTargetR == null || ikTargetL == null) return;

            ikRestR = ikTargetR.localPosition;
            ikRestL = ikTargetL.localPosition;
            if (robot.parent != null) shownBasePos = robot.localPosition;

            torsoPivot = armature.Find("Torso Pivot");
            if (torsoPivot == null) BuildRig();
            else
            {
                shoulderL = FindDeep(torsoPivot, "Shoulder L");
                shoulderR = FindDeep(torsoPivot, "Shoulder R");
                elbowL = FindDeep(torsoPivot, "Elbow L");
                elbowR = FindDeep(torsoPivot, "Elbow R");
                handL = FindDeep(torsoPivot, "Hand L");
                handR = FindDeep(torsoPivot, "Hand R");
            }
            if (torsoPivot == null || shoulderL == null || shoulderR == null || elbowL == null
                || elbowR == null || handL == null || handR == null) return;

            torsoRest = torsoPivot.localRotation;
            shoulderLRest = shoulderL.localRotation;
            shoulderRRest = shoulderR.localRotation;
            elbowLRest = elbowL.localRotation;
            elbowRRest = elbowR.localRotation;

            if (hitFlash == null) BuildFlash();
            rigBuilt = true;
        }

        void BuildRig()
        {
            // The prefab "head" block spans y 3.62..5.62 and is 2.41 m wide, so the torso pivot sits
            // at the lower chest (armature-local y 4.75; the armature hangs at 0.42 below the root).
            torsoPivot = MakeJoint("Torso Pivot", armature, new Vector3(0f, 4.75f, 0f), Quaternion.identity);

            Material dark = armorMaterial != null ? armorMaterial : robotMaterial;
            Material body = robotMaterial != null ? robotMaterial : armorMaterial;

            // Static shoulder pads sit on the torso pivot; arms hang outside the body block.
            MakeBox("Shoulder Pad L", torsoPivot, new Vector3(-1.62f, 0.42f, 0f), new Vector3(0.95f, 0.68f, 1.0f), dark);
            MakeBox("Shoulder Pad R", torsoPivot, new Vector3(1.62f, 0.42f, 0f), new Vector3(0.95f, 0.68f, 1.0f), dark);

            shoulderL = MakeJoint("Shoulder L", torsoPivot, new Vector3(-1.55f, 0.28f, 0f), Quaternion.Euler(0f, 0f, -6f));
            shoulderR = MakeJoint("Shoulder R", torsoPivot, new Vector3(1.55f, 0.28f, 0f), Quaternion.Euler(0f, 0f, 6f));
            elbowL = BuildArm(shoulderL, "L", dark, body, out handL);
            elbowR = BuildArm(shoulderR, "R", dark, body, out handR);
        }

        Transform BuildArm(Transform shoulder, string side, Material dark, Material body, out Transform hand)
        {
            MakeBox("Upper Arm " + side, shoulder, new Vector3(0f, -0.62f, 0f), new Vector3(0.60f, 1.22f, 0.60f), dark);
            Transform elbow = MakeJoint("Elbow " + side, shoulder, new Vector3(0f, -1.22f, 0f), Quaternion.Euler(-25f, 0f, 0f));
            MakeBox("Forearm " + side, elbow, new Vector3(0f, -0.56f, 0f), new Vector3(0.70f, 1.12f, 0.70f), dark);
            hand = MakeJoint("Hand " + side, elbow, new Vector3(0f, -1.12f, 0f), Quaternion.identity);
            MakeBox("Fist " + side, hand, new Vector3(0f, -0.30f, 0f), new Vector3(0.82f, 0.60f, 0.82f), body);
            MakeBox("Knuckle " + side, hand, new Vector3(0f, -0.32f, 0.42f), new Vector3(0.66f, 0.36f, 0.22f), dark);
            return elbow;
        }

        Transform MakeJoint(string name, Transform parent, Vector3 localPos, Quaternion localRot)
        {
            var go = new GameObject(name);
            go.layer = Breachline.World.Layers.Mech;
            Transform t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = localPos;
            t.localRotation = localRot;
            t.localScale = Vector3.one;
            return t;
        }

        GameObject MakeBox(string name, Transform parent, Vector3 localPos, Vector3 size, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            RemoveCollider(go);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = size;
            go.layer = Breachline.World.Layers.Mech;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                if (mat != null) mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                mr.receiveShadows = true;
            }
            return go;
        }

        static void RemoveCollider(GameObject go)
        {
            Collider c = go.GetComponent<Collider>();
            if (c == null) return;
            c.enabled = false;
            if (Application.isPlaying) Destroy(c);
            else DestroyImmediate(c);
        }

        void BuildFlash()
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Attack Flash";
            RemoveCollider(go);
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * 0.3f;
            go.layer = Breachline.World.Layers.Mech;
            hitFlashRenderer = go.GetComponent<MeshRenderer>();
            if (hitFlashRenderer != null)
            {
                Material m = fxMaterial != null ? fxMaterial : armorMaterial;
                if (m != null) hitFlashRenderer.sharedMaterial = m;
                hitFlashRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            go.SetActive(false);
            hitFlash = go;
        }

        // ----- Roster and attack selection -----

        /// <summary>Show roster mech by index (wraps through all 46) and arm its 10 attack loops.</summary>
        public bool ShowRoster(int index)
        {
            EnsureReady();
            IronholdKit kit = IronholdKit.EnsureLoaded();
            if (kit == null || !kit.IsLoaded || kit.Roster.Count == 0) return false;
            int wrapped = ((index % kit.Roster.Count) + kit.Roster.Count) % kit.Roster.Count;
            shownIndex = wrapped;
            shownMech = kit.Roster[wrapped];
            shownScale = baseScale * (shownMech.Height / referenceHeight);
            if (robot != null)
            {
                shownBasePos = new Vector3(0f, RobotFootLift * shownScale, 0f);
                robot.localScale = Vector3.one * shownScale;
                robot.localPosition = shownBasePos;
            }
            playing = false;
            time = 0f;
            hitFired = false;
            hitCount = 0;
            lastEvent = "";
            fxTimer = 0f;
            if (hitFlash != null) hitFlash.SetActive(false);
            attackIndex = 0;
            attack = shownMech.Attacks.Count > 0 ? shownMech.Attacks[0] : null;
            PrepareAttack();
            ResetPose();
            return true;
        }

        int WrapAttack(int index)
        {
            int n = AttackCount;
            if (n <= 0) return 0;
            return ((index % n) + n) % n;
        }

        /// <summary>Pick an attack loop without starting it.</summary>
        public bool SelectAttack(int index)
        {
            EnsureReady();
            playing = false;
            time = 0f;
            hitFired = false;
            fxTimer = 0f;
            if (hitFlash != null) hitFlash.SetActive(false);
            attackIndex = WrapAttack(index);
            attack = shownMech != null && shownMech.Attacks.Count > 0 ? shownMech.Attacks[attackIndex] : null;
            PrepareAttack();
            ResetPose();
            return attack != null;
        }

        /// <summary>Start looping the attack at index. Fires the hit event at hitAt on every loop.</summary>
        public bool PlayAttack(int index)
        {
            if (!SelectAttack(index)) return false;
            time = 0f;
            hitFired = false;
            hitCount = 0;
            lastEvent = "";
            fxTimer = 0f;
            playing = true;
            if (hitAt <= 0f) FireHit();
            ApplyPose();
            return true;
        }

        public bool NextAttack()
        {
            bool was = playing;
            int next = WrapAttack(attackIndex + 1);
            return was ? PlayAttack(next) : SelectAttack(next);
        }

        public bool PrevAttack()
        {
            bool was = playing;
            int next = WrapAttack(attackIndex - 1);
            return was ? PlayAttack(next) : SelectAttack(next);
        }

        public bool TogglePlay()
        {
            if (playing) StopAttack();
            else PlayAttack(attackIndex);
            return playing;
        }

        /// <summary>Stop the loop and return the rig to its rest pose. True when an attack is selected.</summary>
        public bool StopAttack()
        {
            playing = false;
            time = 0f;
            hitFired = false;
            fxTimer = 0f;
            if (hitFlash != null) hitFlash.SetActive(false);
            ResetPose();
            return attack != null;
        }

        void PrepareAttack()
        {
            if (attack == null)
            {
                duration = hitAt = phaseWindupEnd = phaseActiveEnd = 0f;
                return;
            }
            float fps = Mathf.Max(1, attack.Fps);
            int frames = attack.Windup + attack.Active + attack.Recover;
            duration = attack.Duration > 0.01f ? attack.Duration : (frames > 0 ? frames / fps : 0.67f);
            if (duration <= 0.01f) duration = 0.67f;
            if (frames > 0)
            {
                phaseWindupEnd = duration * (attack.Windup / (float)frames);
                phaseActiveEnd = duration * ((attack.Windup + attack.Active) / (float)frames);
            }
            else
            {
                phaseWindupEnd = duration * 0.35f;
                phaseActiveEnd = duration * 0.6f;
            }
            if (phaseActiveEnd <= phaseWindupEnd) phaseActiveEnd = Mathf.Min(duration, phaseWindupEnd + 0.05f);
            hitAt = attack.HitAt > 0f ? attack.HitAt : phaseWindupEnd;
            hitAt = Mathf.Clamp(hitAt, 0f, duration);
        }

        // ----- Playback -----

        /// <summary>Advance the loop by dt seconds (Update calls this in play mode; self-tests call it directly).</summary>
        public void Tick(float dt)
        {
            if (dt < 0f) dt = 0f;
            if (!playing || attack == null)
            {
                UpdateFlash(dt);
                return;
            }
            time += dt;
            if (time >= duration)
            {
                time = duration > 0f ? time % duration : 0f;
                hitFired = false; // the loop starts again: the hit event fires once per loop
            }
            if (!hitFired && time >= hitAt)
            {
                hitFired = true;
                FireHit();
            }
            ApplyPose();
            UpdateFlash(dt);
        }

        void FireHit()
        {
            hitCount++;
            string category = !string.IsNullOrEmpty(attack.AbilityCategory) ? attack.AbilityCategory : attack.Kind;
            lastEvent = attack.EventType + " · " + category + " · " + attack.Name + " @ " + attack.Target
                + " (frame " + attack.EventFrame + ", " + attack.HitAt.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " s)";
            ShowFlash();
        }

        void ShowFlash()
        {
            if (hitFlash == null) return;
            Effector e = CurrentEffector;
            Vector3 fwd = robot != null ? robot.forward : transform.forward;
            Vector3 up = Vector3.up;
            Vector3 p;
            if (e == Effector.ArmL && handL != null)
                p = handL.position + fwd * (Mathf.Clamp(attack.Reach, 1f, 4f) * 0.55f * shownScale) + up * (0.15f * shownScale);
            else if (e == Effector.ArmR && handR != null)
                p = handR.position + fwd * (Mathf.Clamp(attack.Reach, 1f, 4f) * 0.55f * shownScale) + up * (0.15f * shownScale);
            else if (e == Effector.LegL && ikTargetL != null)
                p = ikTargetL.position + fwd * (0.35f * shownScale) + up * 0.2f;
            else if (e == Effector.LegR && ikTargetR != null)
                p = ikTargetR.position + fwd * (0.35f * shownScale) + up * 0.2f;
            else
                p = transform.position + fwd * (Mathf.Clamp(attack.Reach, 1f, 4f) * shownScale) + up * (4.4f * shownScale);

            fxSize = 0.28f + 0.0018f * Mathf.Clamp(attack.Arc, 0f, 360f) + (attack.Kind == "heavy" ? 0.12f : 0f);
            hitFlash.transform.position = p;
            hitFlash.transform.localScale = Vector3.one * fxSize;
            hitFlash.SetActive(true);
            fxLife = 0.22f;
            fxTimer = fxLife;
        }

        void UpdateFlash(float dt)
        {
            if (hitFlash == null || !hitFlash.activeSelf) return;
            fxTimer -= dt;
            if (fxTimer <= 0f)
            {
                hitFlash.SetActive(false);
                return;
            }
            float k = 1f - fxTimer / fxLife; // 0 -> 1 over the flash
            hitFlash.transform.localScale = Vector3.one * (fxSize * (0.55f + 0.75f * k));
        }

        // ----- Pose keyframes and application -----

        static float Smooth01(float u)
        {
            u = Mathf.Clamp01(u);
            return u * u * (3f - 2f * u);
        }

        static Vector3 LerpV(Vector3 a, Vector3 b, float t) => Vector3.LerpUnclamped(a, b, t);

        static PoseKey LerpKey(PoseKey a, PoseKey b, float t)
        {
            return new PoseKey
            {
                torso = LerpV(a.torso, b.torso, t),
                shL = LerpV(a.shL, b.shL, t),
                elL = LerpV(a.elL, b.elL, t),
                shR = LerpV(a.shR, b.shR, t),
                elR = LerpV(a.elR, b.elR, t),
                legL = LerpV(a.legL, b.legL, t),
                legR = LerpV(a.legR, b.legR, t),
                lunge = Mathf.LerpUnclamped(a.lunge, b.lunge, t),
            };
        }

        static bool IsRanged(RosterAttack a)
        {
            string cat = a.AbilityCategory ?? "";
            return a.Kind == "ranged" || cat == "Bullet Projectile" || cat == "Rocket Projectile" || cat == "Beam" || cat == "Flame";
        }

        static void BuildKeys(RosterAttack a, Effector e, out PoseKey ka, out PoseKey ks)
        {
            ka = new PoseKey();
            ks = new PoseKey();
            string target = a.Target ?? "";
            string kind = a.Kind ?? "";
            bool ranged = IsRanged(a);

            switch (e)
            {
                case Effector.ArmR:
                    ka.torso = new Vector3(-6f, 20f, 0f);
                    ka.shR = new Vector3(ranged ? -70f : 35f, 0f, 0f);
                    ka.elR = new Vector3(ranged ? -60f : -105f, 0f, 0f);
                    ka.shL = new Vector3(-30f, 0f, 0f);
                    ka.elL = new Vector3(-70f, 0f, 0f);
                    ka.lunge = ranged ? 0.03f : -0.05f;
                    ks.torso = new Vector3(12f, -20f, 0f);
                    ks.shR = new Vector3(ranged ? -100f : -95f, 0f, 0f);
                    ks.elR = new Vector3(-8f, 0f, 0f);
                    ks.shL = new Vector3(10f, 0f, 0f);
                    ks.elL = new Vector3(-50f, 0f, 0f);
                    ks.lunge = ranged ? -0.04f : 0.35f;
                    break;

                case Effector.ArmL:
                    ka.torso = new Vector3(-6f, -20f, 0f);
                    ka.shL = new Vector3(ranged ? -70f : 35f, 0f, 0f);
                    ka.elL = new Vector3(ranged ? -60f : -105f, 0f, 0f);
                    ka.shR = new Vector3(-30f, 0f, 0f);
                    ka.elR = new Vector3(-70f, 0f, 0f);
                    ka.lunge = ranged ? 0.03f : -0.05f;
                    ks.torso = new Vector3(12f, 20f, 0f);
                    ks.shL = new Vector3(ranged ? -100f : -95f, 0f, 0f);
                    ks.elL = new Vector3(-8f, 0f, 0f);
                    ks.shR = new Vector3(10f, 0f, 0f);
                    ks.elR = new Vector3(-50f, 0f, 0f);
                    ks.lunge = ranged ? -0.04f : 0.35f;
                    break;

                case Effector.LegR:
                case Effector.LegL:
                    ka.torso = new Vector3(-12f, 0f, 0f);
                    ka.shL = new Vector3(-20f, 0f, -30f);
                    ka.shR = new Vector3(-20f, 0f, 30f);
                    ka.elL = new Vector3(-45f, 0f, 0f);
                    ka.elR = new Vector3(-45f, 0f, 0f);
                    ka.lunge = -0.05f;
                    ks.torso = new Vector3(16f, 0f, 0f);
                    ks.shL = new Vector3(35f, 0f, -10f);
                    ks.shR = new Vector3(35f, 0f, 10f);
                    ks.elL = new Vector3(-30f, 0f, 0f);
                    ks.elR = new Vector3(-30f, 0f, 0f);
                    ks.lunge = 0.25f;
                    bool stomp = kind == "heavy" && (target.StartsWith("foot") || target.StartsWith("boot"));
                    Vector3 legKa = new Vector3(0f, 1.0f, -0.5f);
                    Vector3 legKs = stomp ? new Vector3(0f, 0.45f, 1.3f) : new Vector3(0f, 1.25f, 2.6f);
                    if (e == Effector.LegL) { ka.legL = legKa; ks.legL = legKs; }
                    else { ka.legR = legKa; ks.legR = legKs; }
                    break;

                default: // Effector.Body
                    if (kind == "counter" || target == "shield" || target == "buckler" || target == "offhand" || target == "core")
                    {
                        // Guard and thrust both arms forward.
                        ka.shL = new Vector3(-50f, 0f, 32f);
                        ka.shR = new Vector3(-50f, 0f, -32f);
                        ka.elL = new Vector3(-95f, 0f, 0f);
                        ka.elR = new Vector3(-95f, 0f, 0f);
                        ka.lunge = -0.08f;
                        ks.torso = new Vector3(14f, 0f, 0f);
                        ks.shL = new Vector3(-75f, 0f, 10f);
                        ks.shR = new Vector3(-75f, 0f, -10f);
                        ks.elL = new Vector3(-20f, 0f, 0f);
                        ks.elR = new Vector3(-20f, 0f, 0f);
                        ks.lunge = 0.3f;
                    }
                    else if (kind == "dash" || target == "shoulder" || target == "body" || target == "chest")
                    {
                        // Shoulder rush or ram: lean back, then drive forward with arms swept back.
                        ka.torso = new Vector3(-14f, 0f, 0f);
                        ka.shL = new Vector3(25f, 0f, -12f);
                        ka.shR = new Vector3(25f, 0f, 12f);
                        ka.elL = new Vector3(-60f, 0f, 0f);
                        ka.elR = new Vector3(-60f, 0f, 0f);
                        ka.lunge = -0.18f;
                        ks.torso = new Vector3(24f, 0f, 0f);
                        ks.shL = new Vector3(45f, 0f, -8f);
                        ks.shR = new Vector3(45f, 0f, 8f);
                        ks.elL = new Vector3(-30f, 0f, 0f);
                        ks.elR = new Vector3(-30f, 0f, 0f);
                        ks.lunge = 0.65f;
                    }
                    else
                    {
                        // Spin or area move: twist the torso with both arms out.
                        ka.torso = new Vector3(0f, 55f, 0f);
                        ka.shL = new Vector3(-20f, 0f, -55f);
                        ka.shR = new Vector3(-20f, 0f, 55f);
                        ka.elL = new Vector3(-40f, 0f, 0f);
                        ka.elR = new Vector3(-40f, 0f, 0f);
                        ka.lunge = 0f;
                        ks.torso = new Vector3(10f, -55f, 0f);
                        ks.shL = new Vector3(-20f, 0f, -55f);
                        ks.shR = new Vector3(-20f, 0f, 55f);
                        ks.elL = new Vector3(-20f, 0f, 0f);
                        ks.elR = new Vector3(-20f, 0f, 0f);
                        ks.lunge = 0.3f;
                    }
                    break;
            }
        }

        void ApplyPose()
        {
            if (!rigBuilt) return;
            if (!playing || attack == null)
            {
                ResetPose();
                return;
            }
            PoseKey ka, ks;
            BuildKeys(attack, EffectorFor(attack.Target), out ka, out ks);
            PoseKey zero = new PoseKey();
            PoseKey p;
            float t = Mathf.Clamp(time, 0f, duration);
            if (t < phaseWindupEnd)
            {
                float u = phaseWindupEnd > 0.0001f ? t / phaseWindupEnd : 1f;
                p = LerpKey(zero, ka, Smooth01(u));
            }
            else if (t < phaseActiveEnd)
            {
                float u = (t - phaseWindupEnd) / Mathf.Max(0.0001f, phaseActiveEnd - phaseWindupEnd);
                float e = 1f - (1f - u) * (1f - u); // fast strike out of the windup
                p = LerpKey(ka, ks, e);
            }
            else
            {
                float u = (t - phaseActiveEnd) / Mathf.Max(0.0001f, duration - phaseActiveEnd);
                p = LerpKey(ks, zero, Smooth01(u));
            }

            torsoPivot.localRotation = torsoRest * Quaternion.Euler(p.torso.x, p.torso.y, p.torso.z);
            shoulderL.localRotation = shoulderLRest * Quaternion.Euler(p.shL.x, p.shL.y, p.shL.z);
            shoulderR.localRotation = shoulderRRest * Quaternion.Euler(p.shR.x, p.shR.y, p.shR.z);
            elbowL.localRotation = elbowLRest * Quaternion.Euler(p.elL.x, p.elL.y, p.elL.z);
            elbowR.localRotation = elbowRRest * Quaternion.Euler(p.elR.x, p.elR.y, p.elR.z);

            if (robot != null)
            {
                Vector3 fwdLocal = transform.InverseTransformDirection(robot.forward);
                robot.localPosition = shownBasePos + fwdLocal * (p.lunge * shownScale);
            }
            legOffL = p.legL;
            legOffR = p.legR;
            ApplyLegTargets(legOffL, legOffR);
        }

        void ApplyLegTargets(Vector3 offL, Vector3 offR)
        {
            if (ikTargetL == null || ikTargetR == null) return;
            bool any = offL != Vector3.zero || offR != Vector3.zero;
            if (ikTargetL != null) ikTargetL.localPosition = ikRestL + offL;
            if (ikTargetR != null) ikTargetR.localPosition = ikRestR + offR;
            ikModified = any;
        }

        void ResetPose()
        {
            if (rigBuilt)
            {
                if (torsoPivot != null) torsoPivot.localRotation = torsoRest;
                if (shoulderL != null) shoulderL.localRotation = shoulderLRest;
                if (shoulderR != null) shoulderR.localRotation = shoulderRRest;
                if (elbowL != null) elbowL.localRotation = elbowLRest;
                if (elbowR != null) elbowR.localRotation = elbowRRest;
                if (robot != null) robot.localPosition = shownBasePos;
                legOffL = Vector3.zero;
                legOffR = Vector3.zero;
                if (ikModified || (ikTargetL != null && ikTargetL.localPosition != ikRestL)
                    || (ikTargetR != null && ikTargetR.localPosition != ikRestR))
                    ApplyLegTargets(Vector3.zero, Vector3.zero);
                ikModified = false;
            }
        }
    }
}

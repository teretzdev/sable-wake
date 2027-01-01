// Idle sway, walk swing and ladder-climb motion for the basic robots from the Sci-Fi Robots
// Bundle (Dec 30, 2026).
// The bundle bots have rigged bones but no animation clips. The rig is stored in a T-pose and its
// bone axes point in mixed directions (Arm0.L local X points down, so the old local-space swing
// only twisted the arm around the bone). This poses the bones in the bot's own right / up /
// forward axes instead: chest sway and head turn while standing, arms lowered to the sides with
// alternating arm and opposite leg swings while walking, and an alternating hand-over-hand reach
// with knee lifts while the bot is on a ladder (SetClimbing).
// Walking speed comes from the CharacterController on the bot root (or its parent), so the yard
// bots stay in the idle sway only. Bones are found by name (Chest, Head, Arm0.L/R, ClawArm0.L/R or
// ShoulderBlade.L/R, Hand.L, Leg0.L/R, LegJoint.L/R); a missing bone is skipped.

using UnityEngine;

namespace SableWake.Ai
{
    public class BasicBotIdle : MonoBehaviour
    {
        public float speed = 1.3f;
        public float phase;
        public float chestSwayDegrees = 5f;
        public float headTurnDegrees = 14f;
        public float armSwingDegrees = 4f;
        public float legSwingDegrees = 26f;
        public float armWalkDegrees = 18f;
        public float armDownDegrees = 78f;       // T-pose arm lowered to the side
        public float climbRate = 9f;             // climb cycle, radians per second

        /// <summary>0 = walking / idle pose, 1 = fully on the ladder.</summary>
        public float ClimbBlend { get { return climbBlend; } }
        /// <summary>Hand bone of the left arm (for checks), or null.</summary>
        public Transform HandL { get { return handL; } }

        Transform chest, head, armL, armR, handL, legL, legR;
        Quaternion chestBase, headBase, armLBase, armRBase, legLBase, legRBase;
        CharacterController cc;
        Transform root;
        float time, stride, walkPhase, climbPhase, climbBlend;
        bool climbing;

        void Awake()
        {
            var all = GetComponentsInChildren<Transform>(true);
            chest = Find(all, "Chest");
            head = Find(all, "Head");
            armL = Find(all, "Arm0.L") ?? Find(all, "ClawArm0.L") ?? Find(all, "ShoulderBlade.L");
            armR = Find(all, "Arm0.R") ?? Find(all, "ClawArm0.R") ?? Find(all, "ShoulderBlade.R");
            handL = Find(all, "Hand.L");
            legL = Find(all, "Leg0.L") ?? Find(all, "LegJoint.L");
            legR = Find(all, "Leg0.R") ?? Find(all, "LegJoint.R");
            cc = GetComponentInParent<CharacterController>();
            root = cc != null ? cc.transform : transform;
            // The rig is stored in a T-pose with mixed bone axes: every parent bone (Pelvis,
            // ShoulderBlade) has its own large rotation, so a bone's local rotation is not its
            // pose. Store the rest rotation in the bot's own frame (relative to the root) and
            // rebuild the pose from that, or the bones snap to wrong directions (legs up).
            chestBase = RestRel(chest);
            headBase = RestRel(head);
            armLBase = RestRel(armL);
            armRBase = RestRel(armR);
            legLBase = RestRel(legL);
            legRBase = RestRel(legR);
            time = phase;
        }

        // Rest rotation of a bone in the bot root's frame.
        Quaternion RestRel(Transform bone)
        {
            if (bone == null) return Quaternion.identity;
            return Quaternion.Inverse(root.rotation) * bone.rotation;
        }

        static Transform Find(Transform[] all, string name)
        {
            foreach (var t in all) if (t.name == name) return t;
            return null;
        }

        /// <summary>True while the bot climbs a ladder: arms reach up alternately, legs step.</summary>
        public void SetClimbing(bool on)
        {
            climbing = on;
        }

        // A rotation in the bot's own frame (right / up / forward) applied over the bone rest pose
        // (rest is the rest rotation relative to the bot root, see RestRel).
        static Quaternion Turn(Quaternion rootRot, Quaternion rest, Vector3 right, Vector3 up, Vector3 forward, float pitchRight, float yawUp, float rollForward)
        {
            var r = Quaternion.identity;
            if (Mathf.Abs(pitchRight) > 0.0001f) r = Quaternion.AngleAxis(pitchRight, right) * r;
            if (Mathf.Abs(yawUp) > 0.0001f) r = Quaternion.AngleAxis(yawUp, up) * r;
            if (Mathf.Abs(rollForward) > 0.0001f) r = Quaternion.AngleAxis(rollForward, forward) * r;
            return r * (rootRot * rest);
        }

        void LateUpdate()
        {
            var dt = Time.deltaTime;
            if (dt <= 0f) return;

            var groundSpeed = 0f;
            if (cc != null && cc.enabled)
            {
                var v = cc.velocity;
                v.y = 0f;
                groundSpeed = v.magnitude;
            }
            if (groundSpeed > 3f) groundSpeed = 3f; // teleport frames do not count
            stride = Mathf.MoveTowards(stride, Mathf.Clamp01(groundSpeed / 4f), dt * 5f);
            if (stride > 0.02f) walkPhase += dt * (4.5f + groundSpeed * 1.4f);
            climbBlend = Mathf.MoveTowards(climbBlend, climbing ? 1f : 0f, dt * 6f);
            if (climbBlend > 0.001f) climbPhase += dt * climbRate;
            time += dt * speed;

            var rt = root != null ? root : transform;
            var right = rt.right;
            var up = rt.up;
            var fwd = rt.forward;
            var rootRot = rt.rotation;
            var onFoot = 1f - climbBlend;

            if (chest != null)
                chest.rotation = Turn(rootRot, chestBase, right, up, fwd,
                    Mathf.Sin(time * 0.9f) * 2f,
                    Mathf.Sin(time * 0.55f) * chestSwayDegrees * onFoot,
                    Mathf.Sin(time * 0.7f + 1f) * 1.5f * onFoot);
            if (head != null)
                head.rotation = Turn(rootRot, headBase, right, up, fwd,
                    Mathf.Sin(time * 0.6f + 0.5f) * 3f - 3f * stride - 6f * climbBlend,
                    Mathf.Sin(time * 0.45f + 2f) * headTurnDegrees * (1f - 0.5f * stride) * onFoot,
                    0f);

            // Arms: lowered to the sides, swung forward / back while walking; on a ladder they
            // reach forward and up to the next rung, left and right alternating.
            var swing = Mathf.Sin(time * 1.1f) * armSwingDegrees * onFoot + Mathf.Sin(walkPhase) * armWalkDegrees * stride;
            if (armL != null)
            {
                var walk = Quaternion.AngleAxis(swing, right) * Quaternion.AngleAxis(armDownDegrees, fwd);
                // Reach up in front: raise the T-pose arm about the forward axis (negative for the left).
                var climb = Quaternion.AngleAxis(-18f, right) * Quaternion.AngleAxis(-(105f + 32f * Mathf.Sin(climbPhase)), fwd);
                armL.rotation = Quaternion.Slerp(walk, climb, climbBlend) * (rootRot * armLBase);
            }
            if (armR != null)
            {
                var walk = Quaternion.AngleAxis(-swing, right) * Quaternion.AngleAxis(-armDownDegrees, fwd);
                var climb = Quaternion.AngleAxis(-18f, right) * Quaternion.AngleAxis(105f - 32f * Mathf.Sin(climbPhase), fwd);
                armR.rotation = Quaternion.Slerp(walk, climb, climbBlend) * (rootRot * armRBase);
            }

            // Legs: walk swing, or alternating steps up the rungs on a ladder.
            var leg = Mathf.Sin(walkPhase) * legSwingDegrees * stride;
            if (legL != null)
            {
                var walk = Quaternion.AngleAxis(-leg, right);
                var climb = Quaternion.AngleAxis(-(20f + 26f * Mathf.Sin(climbPhase)), right);
                legL.rotation = Quaternion.Slerp(walk, climb, climbBlend) * (rootRot * legLBase);
            }
            if (legR != null)
            {
                var walk = Quaternion.AngleAxis(leg, right);
                var climb = Quaternion.AngleAxis(-(20f - 26f * Mathf.Sin(climbPhase)), right);
                legR.rotation = Quaternion.Slerp(walk, climb, climbBlend) * (rootRot * legRBase);
            }
        }
    }
}

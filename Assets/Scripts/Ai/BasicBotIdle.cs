// Idle sway and walk swing for the basic robots from the Sci-Fi Robots Bundle (Dec 29, 2026).
// The bundle bots have rigged bones but no animation clips, so this moves a few bones with sine
// waves: chest sway, head turn and arm swing while standing, plus alternating legs and wider arm
// swing while walking. Walking speed comes from the CharacterController on the bot root (or its
// parent), so the yard bots stay in the idle sway only. Bones are found by name (Chest, Head,
// Arm0.L/R, ClawArm0.L/R or ShoulderBlade.L/R, Leg0.L/R); a missing bone is skipped.

using UnityEngine;

namespace Breachline.Ai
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

        Transform chest, head, armL, armR, legL, legR;
        Quaternion chestBase, headBase, armLBase, armRBase, legLBase, legRBase;
        CharacterController cc;
        float time;
        float stride;
        float walkPhase;

        void Awake()
        {
            var all = GetComponentsInChildren<Transform>(true);
            chest = Find(all, "Chest");
            head = Find(all, "Head");
            armL = Find(all, "Arm0.L") ?? Find(all, "ClawArm0.L") ?? Find(all, "ShoulderBlade.L");
            armR = Find(all, "Arm0.R") ?? Find(all, "ClawArm0.R") ?? Find(all, "ShoulderBlade.R");
            legL = Find(all, "Leg0.L") ?? Find(all, "LegJoint.L");
            legR = Find(all, "Leg0.R") ?? Find(all, "LegJoint.R");
            cc = GetComponentInParent<CharacterController>();
            if (chest != null) chestBase = chest.localRotation;
            if (head != null) headBase = head.localRotation;
            if (armL != null) armLBase = armL.localRotation;
            if (armR != null) armRBase = armR.localRotation;
            if (legL != null) legLBase = legL.localRotation;
            if (legR != null) legRBase = legR.localRotation;
            time = phase;
        }

        static Transform Find(Transform[] all, string name)
        {
            foreach (var t in all) if (t.name == name) return t;
            return null;
        }

        void Update()
        {
            var dt = Time.deltaTime;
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
            time += dt * speed;

            if (chest != null)
                chest.localRotation = chestBase * Quaternion.Euler(Mathf.Sin(time * 0.9f) * 2f, Mathf.Sin(time * 0.55f) * chestSwayDegrees, Mathf.Sin(time * 0.7f + 1f) * 1.5f);
            if (head != null)
                head.localRotation = headBase * Quaternion.Euler((Mathf.Sin(time * 0.6f + 0.5f) * 3f - 3f * stride), Mathf.Sin(time * 0.45f + 2f) * headTurnDegrees * (1f - 0.5f * stride), 0f);

            var arm = Mathf.Sin(time * 1.1f) * armSwingDegrees + Mathf.Sin(walkPhase) * armWalkDegrees * stride;
            if (armL != null)
                armL.localRotation = armLBase * Quaternion.Euler(arm, 0f, 0f);
            if (armR != null)
                armR.localRotation = armRBase * Quaternion.Euler(-arm, 0f, 0f);

            var leg = Mathf.Sin(walkPhase) * legSwingDegrees * stride;
            if (legL != null)
                legL.localRotation = legLBase * Quaternion.Euler(leg, 0f, 0f);
            if (legR != null)
                legR.localRotation = legRBase * Quaternion.Euler(-leg, 0f, 0f);
        }
    }
}

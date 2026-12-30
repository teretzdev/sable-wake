// Crouch pose for a Mech Constructor humanoid mech (Dec 29, 2026).
// Runs in LateUpdate, after the Animator has written the Idle / Walk / Run pose: the hips lower,
// the thighs swing forward, the knees bend, the feet stay level and the spine leans forward. The
// hip height is then corrected so the feet stay on the floor. crouch = 0 is the normal standing
// pose; crouch = 1 is the full crouch used while a pilot climbs in.

using UnityEngine;

namespace Breachline.Ai
{
    public class MechPose : MonoBehaviour
    {
        public float crouch;                 // target: 0 standing, 1 crouched
        public float crouchTime = 0.6f;      // seconds from standing to crouched
        public float crouchDrop = 1.25f;     // how far the hips come down at crouch 1
        public float thighDeg = 52f;
        public float kneeDeg = 100f;
        public float leanDeg = 10f;

        /// <summary>Current crouch amount, 0 standing .. 1 crouched.</summary>
        public float CrouchAmount { get; private set; }

        Transform hips, upLegL, upLegR, legL, legR, footL, footR, spine1, spine2;
        bool ready;
        float footStandY;
        bool hasFootRef;

        void Awake()
        {
            var all = GetComponentsInChildren<Transform>(true);
            hips = Find(all, "Mech_Humanoid_Hips");
            upLegL = Find(all, "Mech_Humanoid_LeftUpLeg");
            upLegR = Find(all, "Mech_Humanoid_RightUpLeg");
            legL = Find(all, "Mech_Humanoid_LeftLeg");
            legR = Find(all, "Mech_Humanoid_RightLeg");
            footL = Find(all, "Mech_Humanoid_LeftFoot");
            footR = Find(all, "Mech_Humanoid_RightFoot");
            spine1 = Find(all, "Mech_Humanoid_Spine_1");
            spine2 = Find(all, "Mech_Humanoid_Spine_2");
            ready = hips != null && upLegL != null && upLegR != null && legL != null && legR != null && footL != null && footR != null;
        }

        static Transform Find(Transform[] all, string name)
        {
            foreach (var t in all) if (t.name == name) return t;
            return null;
        }

        /// <summary>Jump straight to a crouch amount (used when the mech starts parked).</summary>
        public void Snap(float amount)
        {
            crouch = amount;
            CrouchAmount = Mathf.Clamp01(amount);
        }

        void LateUpdate()
        {
            if (!ready) return;
            CrouchAmount = Mathf.MoveTowards(CrouchAmount, Mathf.Clamp01(crouch), Time.deltaTime / crouchTime);

            // Remember the foot height of the standing animator pose; the crouch keeps the feet there.
            var stand = (footL.position.y + footR.position.y) * 0.5f;
            if (CrouchAmount <= 0.0001f || !hasFootRef)
            {
                footStandY = stand;
                hasFootRef = true;
                if (CrouchAmount <= 0.0001f) return;
            }

            var c = CrouchAmount;
            var axis = transform.right;
            hips.position -= Vector3.up * (crouchDrop * c);
            Rotate(upLegL, axis, -thighDeg * c);
            Rotate(upLegR, axis, -thighDeg * c);
            Rotate(legL, axis, kneeDeg * c);
            Rotate(legR, axis, kneeDeg * c);
            Rotate(footL, axis, -(kneeDeg - thighDeg) * c);
            Rotate(footR, axis, -(kneeDeg - thighDeg) * c);
            Rotate(spine1, axis, -leanDeg * c);
            Rotate(spine2, axis, -leanDeg * 0.5f * c);

            // Keep the feet at the height they had while standing.
            var avg = (footL.position.y + footR.position.y) * 0.5f;
            hips.position += Vector3.up * (footStandY - avg);
        }

        static void Rotate(Transform bone, Vector3 axis, float deg)
        {
            if (bone != null && Mathf.Abs(deg) > 0.0001f) bone.rotation = Quaternion.AngleAxis(deg, axis) * bone.rotation;
        }
    }
}

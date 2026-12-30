using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class CharacterHead
    {
        public const float DefaultHeight = 1.6f;

        // The humanoid head bone, or a standing head height above the root of anything else.
        public static Vector3 PositionOf(Transform character)
        {
            var animator = character.GetComponentInChildren<Animator>();
            var head = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
            return head != null ? head.position : character.position + Vector3.up * DefaultHeight;
        }
    }
}

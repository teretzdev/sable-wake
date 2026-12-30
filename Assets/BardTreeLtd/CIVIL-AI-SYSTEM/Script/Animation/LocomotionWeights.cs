using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public readonly struct LocomotionWeights
    {
        public readonly float Idle;
        public readonly float Move;
        public readonly float Rotate;

        public LocomotionWeights(float idle, float move, float rotate)
        {
            Idle = idle;
            Move = move;
            Rotate = rotate;
        }

        public static LocomotionWeights From(in LocomotionState state, bool hasRotateClip, float turnRateAtFullWeight)
        {
            var move = state.IsMoving ? Mathf.Clamp01(state.ResolvedSpeed) : 0f;

            var rotate = 0f;
            if (hasRotateClip && turnRateAtFullWeight > 0f)
                rotate = Mathf.Clamp01(Mathf.Abs(state.ResolvedTurnRate) / turnRateAtFullWeight) * (1f - move);

            return new LocomotionWeights(Mathf.Max(0f, 1f - move - rotate), move, rotate);
        }
    }
}

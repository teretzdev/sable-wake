namespace BardTreeLtd.CivilAiSystem.Animation
{
    public readonly struct LocomotionState
    {
        public readonly bool? Moving;
        public readonly float? Speed;
        public readonly float? TurnRate;

        public LocomotionState(bool? moving = null, float? speed = null, float? turnRate = null)
        {
            Moving = moving;
            Speed = speed;
            TurnRate = turnRate;
        }

        public bool IsMoving => Moving ?? false;

        public float ResolvedSpeed => Speed ?? 0f;

        public float ResolvedTurnRate => TurnRate ?? 0f;

        public LocomotionState Merge(in LocomotionState update)
        {
            return new LocomotionState(
                update.Moving ?? Moving,
                update.Speed ?? Speed,
                update.TurnRate ?? TurnRate);
        }
    }
}

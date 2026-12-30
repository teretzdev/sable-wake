namespace BardTreeLtd.CivilAiSystem.Interest
{
    public enum InterestSpotShape
    {
        Solo,
        Gathering
    }

    public enum InterestGateResult
    {
        Allowed,
        Disabled,
        NoKind,
        OnCooldown,
        NoCapacity,
        AlreadyVisiting,
        AgentBusy,
        AlreadyRolled,
        RequirementsNotMet,
        RollFailed,
        Declined
    }

    public static class InterestSpotGate
    {
        public static InterestGateResult EvaluateSpot(bool enabled, bool hasKind, float now, float nextOfferTime, bool hasCapacity)
        {
            if (!enabled)
                return InterestGateResult.Disabled;

            if (!hasKind)
                return InterestGateResult.NoKind;

            if (now < nextOfferTime)
                return InterestGateResult.OnCooldown;

            if (!hasCapacity)
                return InterestGateResult.NoCapacity;

            return InterestGateResult.Allowed;
        }

        public static InterestGateResult EvaluateAgent(
            bool alreadyVisiting,
            bool agentBusy,
            bool alreadyRolled,
            bool requirementsMet,
            float roll,
            float probability)
        {
            if (alreadyVisiting)
                return InterestGateResult.AlreadyVisiting;

            if (agentBusy)
                return InterestGateResult.AgentBusy;

            if (alreadyRolled)
                return InterestGateResult.AlreadyRolled;

            if (!requirementsMet)
                return InterestGateResult.RequirementsNotMet;

            if (roll > probability)
                return InterestGateResult.RollFailed;

            return InterestGateResult.Allowed;
        }
    }
}

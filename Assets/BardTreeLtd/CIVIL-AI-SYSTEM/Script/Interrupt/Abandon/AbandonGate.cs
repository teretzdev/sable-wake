using BardTreeLtd.CivilAiSystem.Agent;
using System;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public static class AbandonGate
    {
        public static readonly int[] TravelActionTypes = { 3, 5, 6, 9, 10, 11, 12, 14, 15 };

        const int PickUpActionType = 1;
        const int DropOffActionType = 2;
        const int DismountActionType = 4;

        public static AbandonResult Evaluate(AbandonTier tier, IActionProcessState state, bool isMounted)
        {
            var action = state?.GetAction();

            if (action == null)
                return AbandonResult.NoAction;

            if (tier == AbandonTier.Urgent)
                return AbandonResult.Abandoned;

            if (isMounted || action.ActionType == DismountActionType)
                return AbandonResult.RefusedMounted;

            if (state.IsPickUpProcess() || action.ActionType == PickUpActionType || action.ActionType == DropOffActionType)
                return AbandonResult.RefusedPickUp;

            if (state.IsCustom())
                return AbandonResult.RefusedCustom;

            if (Array.IndexOf(TravelActionTypes, action.ActionType) < 0)
                return AbandonResult.RefusedActionType;

            if (tier == AbandonTier.Polite && state.AppliedEndpointBehaviour() == true)
                return AbandonResult.RefusedEndpointStarted;

            return AbandonResult.Abandoned;
        }
    }
}

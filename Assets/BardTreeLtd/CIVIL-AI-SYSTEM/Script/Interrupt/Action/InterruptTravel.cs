using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public static class InterruptTravel
    {
        public const int ActionType = 15;

        public static bool? Step(IAgentService agent, IInterruptTargetProvider target, Func<Vector3, bool> hasArrived)
        {
            if (agent == null || target == null || !target.IsValid)
                return false;

            var processor = agent.GetActionProcessor();
            var process = processor?.GetActionProcessState();

            if (process == null)
                return false;

            var goal = process.GetGoalLocation();

            // Set once only: re-issuing a location resets the animator's Dynamic and cancels the endpoint clip.
            if (!goal.HasValue)
            {
                if (!target.TryGetStandPoint(agent, out var point, out _))
                    return false;

                var item = target.GoalItem;
                processor.SetActionLocation(item != null ? new ActionLocation(item, point) : new ActionLocation(point));
                goal = point;
            }

            return hasArrived(goal.Value) ? true : null;
        }
    }
}

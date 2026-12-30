using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Behaviours;

namespace BardTreeLtd.CivilAiSystem.Requirements.Conditions
{
    internal static class CivilConditionHelper
    {
        public static INeedData FindNeed(Shared.Agent.IAgentService agent, string needName)
        {
            if (agent is not Agent.IAgentService civilAgent || string.IsNullOrWhiteSpace(needName))
                return null;

            if (civilAgent.GetControllerService()?.GetController(BehaviourType.Need) is not NeedBehaviourApplicator needApplicator)
                return null;

            var needs = needApplicator.GetNeedService()?.GetAll();
            if (needs == null)
                return null;

            foreach (var need in needs)
            {
                if (need != null && string.Equals(need.GetName(), needName, System.StringComparison.OrdinalIgnoreCase))
                    return need;
            }

            return null;
        }
    }
}

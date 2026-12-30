using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public static class BehaviourApplicatorFactory
    {
        public static IBehaviourApplicator[] Create(
            IAgentService agent,
            IPosition workPosition,
            IBuildingService workplace,
            IPosition homePosition,
            IBuildingService home)
        {
            var applicators = new List<IBehaviourApplicator>
            {
                new WorkBehaviourApplicator(agent, workPosition, workplace),
            };

            if (SettingsLoader.NeedSystemEnabled())
                applicators.Add(new NeedBehaviourApplicator(agent, homePosition, home));

            if (ReactiveBehaviourApplicator.IsAvailable)
                applicators.Add(new ReactiveBehaviourApplicator(agent));

            return applicators.ToArray();
        }
    }
}

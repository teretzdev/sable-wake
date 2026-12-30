using BardTreeLtd.CivilAiSystem.Agent;
using System;

namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    public sealed class AnimationSelectorService : IAnimationSelectorService
    {
        readonly Func<CoreAnimationSelector> resolve;

        public AnimationSelectorService(Func<CoreAnimationSelector> resolve)
        {
            this.resolve = resolve;
        }

        public CoreAnimationSelector GetSelector()
        {
            return resolve?.Invoke();
        }

        public void CheckToUpdate(IAgentService agent)
        {
            if (agent == null)
                return;

            GetSelector()?.CheckToUpdate(agent);
        }
    }
}

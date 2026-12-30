using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    public interface IAnimationSelectorService
    {
        CoreAnimationSelector GetSelector();

        void CheckToUpdate(IAgentService agent);
    }
}

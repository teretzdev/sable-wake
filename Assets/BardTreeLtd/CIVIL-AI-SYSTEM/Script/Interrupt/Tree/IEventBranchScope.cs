using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public interface IEventBranchScope
    {
        bool IsActive { get; }

        int BranchLevel { get; }

        void OnBranchExhausted(IBehaviourTreeData tree, IAgentService agent);

        void OnBranchFailed(IBehaviourTreeData tree, IAgentService agent);
    }
}

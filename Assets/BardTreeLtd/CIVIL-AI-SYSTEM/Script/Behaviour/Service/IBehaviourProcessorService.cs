using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Interrupt;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourProcessorService
    {
        IBehaviourTreeData Setup(IAgentService agent);

        void SetBranchScope(IEventBranchScope scope);

        BaseNode FindEventBranch(InterruptKind kind, IBehaviourTreeData tree, int branchLevel);

        IBehaviourNodeData[] BuildBranch(BaseNode head, int headLevel, IAgentService agent);

        void Process(IBehaviourTreeData behaviourTreeData, IAgentService agent);

        void RollbackToLastLocation(IBehaviourTreeData behaviourTreeData, IAgentService agent);

        void UpdateStateOnSuccess(IBehaviourTreeData behaviourTreeData, IAgentService agent);

        void UpdateStateOnFail(IBehaviourTreeData behaviourTreeData, IAgentService agent);
    }
}

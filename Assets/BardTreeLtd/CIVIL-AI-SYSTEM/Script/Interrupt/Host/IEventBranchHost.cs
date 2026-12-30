using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public interface IEventBranchHost : IInterruptHost
    {
        EventBranchRunner EventBranch { get; }

        IBehaviourTreeData EventBranchTree { get; }

        bool AcceptsEvents => true;

        bool IInterruptHost.IsHandling => EventBranch.IsHandling;

        bool IInterruptHost.HasFlowFor(InterruptKind kind)
        {
            return EventBranch.HasFlowFor(kind, EventBranchTree);
        }

        bool IInterruptHost.CanHandle(InterruptKind kind, IAgentService agent)
        {
            return AcceptsEvents && EventBranch.CanHandle(kind, EventBranchTree);
        }

        bool IInterruptHost.Accept(InterruptRequest request, IInterruptReceiver receiver)
        {
            return EventBranch.Accept(request, receiver);
        }

        void IInterruptHost.Cancel(IAgentService agent)
        {
            EventBranch.Cancel(EventBranchTree, agent);
        }
    }
}

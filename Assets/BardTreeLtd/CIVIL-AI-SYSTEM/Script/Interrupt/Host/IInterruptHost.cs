using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public interface IInterruptHost
    {
        InterruptHost HostKind { get; }

        bool IsHandling { get; }

        bool HasFlowFor(InterruptKind kind);

        bool CanHandle(InterruptKind kind, IAgentService agent);

        bool Accept(InterruptRequest request, IInterruptReceiver receiver);

        void Cancel(IAgentService agent);
    }

    public interface IInterruptReceiver
    {
        IAgentService Agent { get; }

        InterruptRequest Active { get; }

        IInterruptTargetProvider ActiveTarget { get; }

        void NotifyEnded(InterruptRequest request, InterruptOutcome outcome);
    }
}

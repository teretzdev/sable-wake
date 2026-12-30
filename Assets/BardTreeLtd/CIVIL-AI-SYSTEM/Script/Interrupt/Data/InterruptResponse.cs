namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public enum InterruptResponseKind
    {
        AcceptedNow,
        Declined
    }

    public enum InterruptDeclineReason
    {
        None,
        Disabled,
        NoReceiver,
        AgentNotReady,
        AgentPaused,
        AlreadyInterrupted,
        OnCooldown,
        GlobalCapReached,
        NoHandlerForKind,
        HostUnavailable,
        AbandonRefused,
        TargetInvalid
    }

    public enum InterruptHost
    {
        None,
        Work,
        Need,
        Reactive
    }

    public readonly struct InterruptResponse
    {
        InterruptResponse(InterruptResponseKind kind, InterruptDeclineReason reason, InterruptHost host)
        {
            Kind = kind;
            Reason = reason;
            Host = host;
        }

        public InterruptResponseKind Kind { get; }

        public InterruptDeclineReason Reason { get; }

        public InterruptHost Host { get; }

        public bool Accepted => Kind == InterruptResponseKind.AcceptedNow;

        public static InterruptResponse AcceptedNow(InterruptHost host)
        {
            return new InterruptResponse(InterruptResponseKind.AcceptedNow, InterruptDeclineReason.None, host);
        }

        public static InterruptResponse Declined(InterruptDeclineReason reason)
        {
            return new InterruptResponse(InterruptResponseKind.Declined, reason, InterruptHost.None);
        }

        public override string ToString()
        {
            return Accepted ? $"AcceptedNow({Host})" : $"Declined({Reason})";
        }
    }
}

using System.Collections.Generic;

namespace BardTreeLtd.Shared.Agent
{
    public enum DialogueParticipantTarget
    {
        Self,
        Listener,
    }

    public readonly struct DialogueParticipants
    {
        static readonly IReadOnlyList<IAgentService> EmptyOthers = new IAgentService[0];

        public DialogueParticipants(IAgentService speaker, IReadOnlyList<IAgentService> others = null)
        {
            Speaker = speaker;
            Others = others ?? EmptyOthers;
        }

        public IAgentService Speaker { get; }
        public IReadOnlyList<IAgentService> Others { get; }
        public IAgentService PrimaryListener => Others.Count > 0 ? Others[0] : null;

        public IAgentService Resolve(DialogueParticipantTarget target)
        {
            return target == DialogueParticipantTarget.Listener ? PrimaryListener : Speaker;
        }
    }
}

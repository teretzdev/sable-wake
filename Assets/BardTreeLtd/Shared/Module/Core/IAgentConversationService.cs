using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Module
{
    public interface IAgentConversationService
    {
        bool TryStartConversation(IAgentService initiator, IAgentService target);

        void EndConversation(IAgentService initiator, IAgentService target);
    }
}

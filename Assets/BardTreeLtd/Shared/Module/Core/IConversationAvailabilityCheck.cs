using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Module
{
    public interface IConversationAvailabilityCheck
    {
        bool IsAvailableForConversation(IAgentService agent, bool isPlayerInitiated);
    }
}

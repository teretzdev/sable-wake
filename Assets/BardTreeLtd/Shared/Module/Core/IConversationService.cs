using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Module
{
    public interface IConversationService
    {
        bool IsInConversation(IAgentService agent);

        IAgentService GetConversationPartner(IAgentService agent);

        void ReserveAgent(IAgentService agent) { }
        void ReleaseAgent(IAgentService agent) { }
    }
}

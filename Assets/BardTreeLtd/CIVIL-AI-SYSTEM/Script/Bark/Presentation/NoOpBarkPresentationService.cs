using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class NoOpBarkPresentationService : IBarkPresentationService
    {
        public void Present(IAgentService agent, string text, float duration)
        {
        }

        public void Cancel(IAgentService agent)
        {
        }

        public void CancelAll()
        {
        }
    }
}

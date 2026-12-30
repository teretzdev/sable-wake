using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkPresentationService
    {
        void Present(IAgentService agent, string text, float duration);

        void Cancel(IAgentService agent);

        void CancelAll();
    }
}

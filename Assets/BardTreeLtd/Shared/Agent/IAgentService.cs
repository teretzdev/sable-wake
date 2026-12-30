using BardTreeLtd.Shared.Pause;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.Shared.Agent
{
    public interface IAgentService : IMonoBehaviour
    {
        IPauseService GetPauseService();

        IBlackboardService GetBlackboardService();

        // RendererController GetRendererController();

        string GetID();

        string GetDisplayName();
    }
}

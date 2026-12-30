using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Spawn;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IBespokeAgent : IMonoBehaviour
    {
        void Setup(IBespokeAgentData data);

        IBespokeAgentData GetData();

        bool Create(ICharacterSpawner characterSpawner, IActionService actionService, ILookingService lookingService);
    }
}

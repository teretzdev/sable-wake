using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using UnityEngine;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Pause;
using BardTreeLtd.CivilAiSystem.Common.Performance;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IAgentService : BardTreeLtd.Shared.Agent.IAgentService, IMonoBehaviour
    {
        bool Setup(IBehaviourApplicator[] behaviourRepositories, IActionService actionService, ILookingService lookingService);

        bool TryRehydrateRuntimeServices();

        bool HasRuntimeBehaviourControllers();

        bool UpdateProcess(ITimeService timeService);

        bool Reset();

        IBehaviourService GetControllerService();

        IAgentState GetAgentState();

        IAgentActionProcessor GetActionProcessor();

        IOwnershipService GetOwnershipService();

        IApplicatorService GetApplicatorService();

        IPauseService GetPauseService();

        RendererController GetRendererController();

        string GetID();

        static void SetObjectRepositoryService<Item>(IObjectRepositoryService<Item> service)
        {
            SettingsLoader.SetAgentObjectRepositoryService(service);
        }
    }
}

using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Common.Performance;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using System;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common.ItemSystem;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Pause;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using System.Linq;
using System.Collections.Generic;




#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent.Inspector.Gizmo;
#endif

namespace BardTreeLtd.CivilAiSystem.Agent
{ 
    public class AgentService : MonoBehaviour, IAgentService
    {
        IAgentState state; // This is a readonly store affected by other services - info dump
        IAgentActionProcessor actionProcessor;

        IPauseService pauseService;
        readonly IBlackboardService blackboardService = new BlackboardService();

        IApplicatorService applicatorService; // Applies the actions to the model
        IBehaviourService controllerService; // WorkController and NeedController to get the next action
        bool hasRuntimeBehaviourControllers;
        bool coreAnimationSelected;

        RendererController rendererController; // Used to display and hide the visual model
        OwnershipService ownershipService; // Used to access items that have a relationship with the agent

        void Awake()
        {
            TryRehydrateRuntimeServices();
        }

        void OnEnable()
        {
            TryRehydrateRuntimeServices();
        }

        public bool Setup(IBehaviourApplicator[] behaviourRepositories, IActionService actionService, ILookingService lookingService)
        {
            var result = InitializeRuntimeServices(behaviourRepositories, actionService, lookingService);
            if (result)
                AgentLifecycle.NotifyAgentStarted(this);
            return result;
        }

        public bool TryRehydrateRuntimeServices()
        {
            if (!Application.isPlaying)
                return false;

            var actionService = ModuleInitializer.GetService<IActionService>();
            var lookingService = ModuleInitializer.GetService<ILookingService>();
            if (actionService == null || lookingService == null)
                return false;

            if (actionProcessor != null && state != null && applicatorService != null && controllerService != null)
            {
                TryPopulateBehaviourControllers();
                return true;
            }

            TryResolveBehaviourRepositories(out var behaviourRepositories);
            return InitializeRuntimeServices(behaviourRepositories ?? Array.Empty<IBehaviourApplicator>(), actionService, lookingService);
        }

        public bool HasRuntimeBehaviourControllers()
        {
            TryPopulateBehaviourControllers();
            return hasRuntimeBehaviourControllers;
        }

        bool InitializeRuntimeServices(IBehaviourApplicator[] behaviourRepositories, IActionService actionService, ILookingService lookingService)
        {
            EnsureOwnershipService();

            pauseService = new PauseService();
            actionProcessor = new AgentActionProcessor(this, actionService, lookingService);
            controllerService = new BehaviourService(new AIControllerQueue());

            foreach (var behaviourRepository in behaviourRepositories ?? Array.Empty<IBehaviourApplicator>())
                controllerService.AddController(behaviourRepository);

            hasRuntimeBehaviourControllers = behaviourRepositories != null && behaviourRepositories.Length > 0;

            var animationSettings = (SettingsLoader.GetModuleSettings() as CivilAIModuleSettings)?.animation ?? new AnimationModuleSettings();
            var animationService = new AnimationService(new PlayableAnimationDriver(animationSettings.profile, animationSettings));
            var dynamicAnimationService = new DynamicAnimationService(pauseService);
            animationService.Setup(gameObject, dynamicAnimationService);

            applicatorService = new ApplicatorService(
                new LookApplicator(this),
                new MoveApplicator(this),
                animationService);

            applicatorService.RegisterPauseService(pauseService);
            coreAnimationSelected = false;
            SelectCoreAnimation();

            state = new AgentState(actionProcessor);
            CivilAISaveSetupBridge.EnsureSaveSetup(this);
            rendererController = new RendererController(gameObject);

            SettingsLoader.GetAgentObjectRepositoryService<IAgentService>()?.Add(Guid.Parse(state.GetID()), this);
            SyncOrchestrators();
            return true;
        }

        void TryPopulateBehaviourControllers()
        {
            if (hasRuntimeBehaviourControllers || controllerService == null)
                return;

            if (!TryResolveBehaviourRepositories(out var behaviourRepositories) || behaviourRepositories == null || behaviourRepositories.Length == 0)
                return;

            foreach (var behaviourRepository in behaviourRepositories)
                controllerService.AddController(behaviourRepository);

            hasRuntimeBehaviourControllers = true;
        }

        void EnsureOwnershipService()
        {
            ownershipService ??= new OwnershipService(
                new OwnershipData(
                    new OwnershipClusterService(),
                    null,
                    new SlotService(gameObject, new ObjectRepositoryService<Item>(new ObjectRepositoryData<Item>(null))),
                    null));

            var home = ResolveBuilding(BUILDING_TYPE.HOUSE);
            if (home != null)
                ownershipService.AddBuilding(BUILDING_TYPE.HOUSE, home);

            var workplace = ResolveBuilding(BUILDING_TYPE.WORKPLACE);
            if (workplace != null)
                ownershipService.AddBuilding(BUILDING_TYPE.WORKPLACE, workplace);
        }

        bool TryResolveBehaviourRepositories(out IBehaviourApplicator[] behaviourRepositories)
        {
            behaviourRepositories = null;

            var home = ResolveBuilding(BUILDING_TYPE.HOUSE);
            var workplace = ResolveBuilding(BUILDING_TYPE.WORKPLACE);
            if (home == null || workplace == null)
                return false;

            var homePosition = home.GetAgentPositionService()?.Get(this)?.Get();
            var workPosition = workplace.GetAgentPositionService()?.Get(this)?.Get();
            if (homePosition == null || workPosition == null)
                return false;

            behaviourRepositories = CreateBehaviourRepositories(workPosition, workplace, homePosition, home);
            return behaviourRepositories.Length > 0;
        }

        IBehaviourApplicator[] CreateBehaviourRepositories(IPosition workPosition, IBuildingService workplace, IPosition homePosition, IBuildingService home)
        {
            return BehaviourApplicatorFactory.Create(this, workPosition, workplace, homePosition, home);
        }

        BuildingService ResolveBuilding(BUILDING_TYPE type)
        {
            try
            {
                if (ownershipService?.GetBuilding(type) is BuildingService ownedBuilding)
                    return ownedBuilding;
            }
            catch (KeyNotFoundException)
            {
                // Freshly spawned agents do not have building ownership assigned until after Setup completes.
            }

            if (GetComponent<BespokeAgent>()?.GetData()?.GetBuildings(type)?.FirstOrDefault(entry => entry != null) is BuildingService bespokeBuilding)
                return bespokeBuilding;

            return FindObjectsByType<BuildingService>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(candidate => candidate != null
                    && candidate.GetCurrentType() == type
                    && candidate.GetAgentPositionService()?.HasAgent(this) == true);
        }

        // An agent placed in the scene is set up while the modules are still initialising, before the selector resolves.
        void SelectCoreAnimation()
        {
            var selector = ModuleInitializer.GetService<IAnimationSelectorService>();

            if (selector == null)
                return;

            selector.CheckToUpdate(this);
            coreAnimationSelected = true;
        }

        void LateUpdate()
        {
            if (applicatorService == null)
                return;

            if (!coreAnimationSelected)
                SelectCoreAnimation();

            var moveApplicator = applicatorService.GetMoveApplicator();
            if (moveApplicator == null)
                return;

            var animService = applicatorService.GetAnimationService();
            float normalizedSpeed = moveApplicator.GetNormalizedSpeed();
            bool isMoving = normalizedSpeed > 0.01f;

            animService.UpdateLocomotion(new LocomotionState(isMoving, normalizedSpeed));
            animService.Tick(Time.deltaTime);
        }

        void OnDestroy()
        {
            applicatorService?.GetAnimationService()?.Dispose();
        }

        public bool UpdateProcess(ITimeService timeService)
        {
            if (!actionProcessor.HasAction())
            {
                controllerService.Update(this, timeService.GetTimeOfDay());
            }
            else
            {
                if (pauseService.IsPaused())
                    return true;

                bool? result = actionProcessor.Update(applicatorService);

                if (result.HasValue)
                {
                    actionProcessor.OnActionFinish(result.Value, controllerService, timeService);
                }
            }

            return true;
        }

        public bool Reset()
        {
            state?.Reset();
            actionProcessor?.Reset();
            return true;
        }

        public string GetID()
        {
            return state?.GetID() ?? name;
        }

        public string GetDisplayName()
        {
            return state?.GetDisplayName();
        }

        public IBehaviourService GetControllerService() { return controllerService; }

        public IAgentActionProcessor GetActionProcessor() { return actionProcessor; }

        public IAgentState GetAgentState() { return state; }

        public IOwnershipService GetOwnershipService() { return ownershipService; }

        public IApplicatorService GetApplicatorService() { return applicatorService; }

        public RendererController GetRendererController() { return rendererController; }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            var goal = GetActionProcessor()?.GetActionProcessState()?.GetGoalLocation();

            if (goal.HasValue)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(goal.Value, 0.2f);
            }

            ActionGizmos.Display(GetActionProcessor(), transform);
        }

        void OnDrawGizmos()
        {
            if (rendererController != null && !rendererController.IsRendered())
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(transform.position, 0.2f);
            }
        }
#endif

        public IPauseService GetPauseService() { return pauseService; }

        public IBlackboardService GetBlackboardService() { return blackboardService; }

        void SyncOrchestrators()
        {
            // Register this agent with the shared LOD grouping owner. The grouping service
            // handles focal point + distance thresholds itself, so no positions are passed.
            ModuleInitializer.GetService<IAgentGroupingService>()?.Add(this);
        }

    }
}

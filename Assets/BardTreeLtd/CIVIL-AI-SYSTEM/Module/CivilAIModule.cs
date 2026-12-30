using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Iterators.NodeSystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Module.Utils;

public class CivilAIModule : ConfigurableModule
{
    private ICharacterPoolService characterPoolService;

    /// <summary>
    /// Optional per-scene override for the work behaviour repository address. When set
    /// (non-empty) it is used instead of the global Module Settings value at module
    /// initialisation. Example scenes set this via ExampleSceneBootstrap so each scene
    /// can self-select its recommended behaviour tree without changing the settings asset.
    /// </summary>
    public static string WorkRepositoryOverride;

    /// <summary>Optional per-scene override for the need behaviour repository address.</summary>
    public static string NeedRepositoryOverride;

    public static string ReactiveRepositoryOverride;

    public CivilAIModule()
        : base(ModuleIdentifier.CivilAI, "Civil AI System", "1.0.0")
    {
    }
    
  protected override void InitializeInternal(IModuleContext context)
        {
            LoadModuleConfig();

            context.Log($"Initializing Civil AI Module v{Version}", LogLevel.Info);
            
            CivilAIModuleSettings settings = GetModuleSettings<CivilAIModuleSettings>();
            
            if (settings == null)
            {
                context.Log("CivilAIModuleSettings not found. Using default settings.", LogLevel.Warning);
                settings = CivilAIModuleSettings.CreateDefault();
            }
            
            context.Log($"Using settings with workBehaviourRepository: {settings?.workBehaviourRepository ?? "null"}, needBehaviourRepository: {settings?.needBehaviourRepository ?? "null"}", LogLevel.Info);
            
            RegisterServices(settings, context);
            
            context.Log("Civil AI Module initialized successfully", LogLevel.Info);
        }
    
    protected override void ShutdownInternal()
    {
         _context.Log("Shutting down Civil AI Module", LogLevel.Info);
        
        if (characterPoolService != null)
        {
            try
            {
                ServiceLocator.UnregisterServiceInstanceStatic(characterPoolService);
            }
            catch (Exception)
            {
                // Ignore unregistration errors
            }
        }
    }
    
    public override IEnumerable<string> GetRequiredModules()
    {
        return Enumerable.Empty<string>();
    }
    
    public override IEnumerable<string> GetOptionalModules()
    {
        return Enumerable.Empty<string>();
    }
    
    private void RegisterActionTypes(CivilAIModuleSettings settings, IModuleContext context)
    {
        context.Log("Registering ActionTypeCollection...", LogLevel.Info);

        var actionTypes = Resources.Load<ActionTypeCollection>(settings?.GetActionTypeCollectionRepository() ?? string.Empty);

        if (actionTypes == null)
        {
            context.Log("Action type collection could not be loaded, so a mounted agent will stand up before every action.", LogLevel.Warning);
            return;
        }

        RegisterService<IActionTypeCollection>(actionTypes);

        foreach (var missing in MountReconciler.FindMissingActionTypes(actionTypes))
            context.Log($"Action type collection has no '{missing}' entry, so its mount rule will not apply.", LogLevel.Warning);
    }

    private void RegisterServices(CivilAIModuleSettings settings, IModuleContext context)
        {
            try 
            {
                context.Log("Registering LocateService...", LogLevel.Info);
                ILocateSevice locateService = new LocateService();
                RegisterService<ILocateSevice>(locateService);

                context.Log("Registering GoalValidation...", LogLevel.Info);
                IGoalValidation goalValidation = new GoalValidation();
                RegisterService<IGoalValidation>(goalValidation);

                RegisterActionTypes(settings, context);

                context.Log("Registering ActionExecution...", LogLevel.Info);
                IActionExecution actionExecution = new ActionExecution();
                RegisterService<IActionExecution>(actionExecution);

                context.Log("Registering LookingService...", LogLevel.Info);
                ILookingService lookingService = new LookingService(locateService);
                RegisterService<ILookingService>(lookingService);
            
                context.Log("Registering ActionService...", LogLevel.Info);
                IActionService actionService = new ActionService(actionExecution, locateService, goalValidation);
                RegisterService<IActionService>(actionService);
            
                context.Log("Registering CharacterPoolService...", LogLevel.Info);
                characterPoolService = settings?.characterPoolService;
                RegisterService<ICharacterPoolService>(characterPoolService);
            
                context.Log("Registering CharacterSpawner...", LogLevel.Info);
                ICharacterSpawner characterSpawner = new CharacterSpawner();
                RegisterService<ICharacterSpawner>(characterSpawner);

                var agentRepository = new ObjectRepositoryService<IAgentService>(new ObjectRepositoryData<IAgentService>(null));
                SettingsLoader.SetAgentObjectRepositoryService(agentRepository);

                var itemRepository = new ObjectRepositoryService<Item>(new ObjectRepositoryData<Item>(null));
                SettingsLoader.SetAgentObjectRepositoryService(itemRepository);
                Item.SetObjectRepository(itemRepository);

                var regionRepository = new ObjectRepositoryService<IRegionService>(new ObjectRepositoryData<IRegionService>(null));
                SettingsLoader.SetRegionObjectRepositoryService(regionRepository);

                context.Log("Registering SpawnService...", LogLevel.Info);
                var spawnStrategies = new Dictionary<SpawnStrategyType, ISpawnStrategy>
                {
                    [SpawnStrategyType.RANDOM] = new SpawnRandomStategy()
                };
                ISpawnService spawnService = new SpawnService(spawnStrategies, SpawnStrategyType.RANDOM, characterSpawner);
                RegisterService<ISpawnService>(spawnService);
            
                context.Log("Registering WorkBehaviourTreeRepository...", LogLevel.Info);
                var workAddress = !string.IsNullOrEmpty(WorkRepositoryOverride)
                    ? WorkRepositoryOverride
                    : settings?.workBehaviourRepository ?? string.Empty;
                if (!string.IsNullOrEmpty(WorkRepositoryOverride))
                    context.Log($"Work behaviour repository overridden to '{workAddress}' by the loaded scene.", LogLevel.Info);
                var workRepository = new BardTreeLtd.CivilAiSystem.Behaviours.BehaviourTreeWorkRepository();
                workRepository.Load(workAddress);
                RegisterService<IBehaviourTreeRepository>(workRepository);
                WorkBehaviourApplicator.SetRepositoryRequirement(workRepository);

                context.Log("Registering NeedBehaviourTreeRepository...", LogLevel.Info);
                var needAddress = !string.IsNullOrEmpty(NeedRepositoryOverride)
                    ? NeedRepositoryOverride
                    : settings?.needBehaviourRepository ?? string.Empty;
                var needRepository = new BardTreeLtd.CivilAiSystem.Behaviours.BehaviourTreeNeedRepository();
                needRepository.Load(needAddress);
                NeedBehaviourApplicator.SetRepositoryRequirement(needRepository);

                var reactiveAddress = !string.IsNullOrEmpty(ReactiveRepositoryOverride)
                    ? ReactiveRepositoryOverride
                    : settings?.reactiveBehaviourRepository ?? string.Empty;
                if (!string.IsNullOrEmpty(reactiveAddress))
                {
                    context.Log("Registering ReactiveBehaviourTreeRepository...", LogLevel.Info);
                    var reactiveRepository = new BardTreeLtd.CivilAiSystem.Behaviours.BehaviourTreeReactiveRepository();
                    reactiveRepository.Load(reactiveAddress);
                    BardTreeLtd.CivilAiSystem.Interrupt.ReactiveBehaviourApplicator.SetRepositoryRequirement(reactiveRepository);
                }
                else
                {
                    BardTreeLtd.CivilAiSystem.Interrupt.ReactiveBehaviourApplicator.SetRepositoryRequirement(null);
                }

                context.Log("Registering IteratorFactory...", LogLevel.Info);
                IIteratorFactory iteratorFactory = new IteratorFactory(new Iterator[]
                {
                    new InOrder(),
                    new UntilRequirementMet(),
                    new RandomOrder(),
                    new RandomUniqueOrder(),
                    new UntilFail(),
                    new Weighted(),
                    new UntilRequirementWeighted(),
                });
                RegisterService<IIteratorFactory>(iteratorFactory);
                BehaviourProcessorService.SetIteratorFactory(iteratorFactory);

                context.Log("Registering PopulationRegionOrchestrator...", LogLevel.Info);
                RegisterService<IPopulationRegionOrchestrator>(new PopulationRegionOrchestrator());

                PopulationRegionService.SetSpawnService(spawnService);
                PopulationRegionService.SetCharacterPoolService(characterPoolService);
                PopulationRegionService.SetActionService(actionService);
                PopulationRegionService.SetLookingService(lookingService);

                ITimeService timeService = null;
                try
                {
                    timeService = context.GetService<ITimeService>();
                }
                catch (InvalidOperationException)
                {
                }

                if (timeService != null)
                {
                    var distanceGrouping = settings?.npcGroupingDistance != null && settings.npcGroupingDistance.Length > 0
                        ? settings.npcGroupingDistance
                        : new[] { 25f, 50f, 100f };
                    var bandInterval = settings?.npcBandUpdateInterval ?? Array.Empty<int>();
                    var maxBatchSize = settings?.maxBatchSize ?? 1;
                    var tickRate = settings?.tickRate ?? 1f;
                    var needTickRate = settings?.needSystemTickRate ?? 1f;
                    var cullingTickRate = settings?.cullingTickRate ?? 1f;
                    var groupingTickRate = settings?.groupingTickRate ?? 1f;
                    var groupingMoveThreshold = settings?.groupingMoveThreshold ?? 2f;
                    var cullFromBand = settings?.npcCullFromBand ?? (distanceGrouping.Length + 1);

                    context.Log("Registering AgentGroupingService...", LogLevel.Info);
                    var groupingService = new AgentGroupingService(distanceGrouping, groupingTickRate, groupingMoveThreshold);
                    RegisterService<IAgentGroupingService>(groupingService);

                    context.Log("Registering ActionOrchestrator...", LogLevel.Info);
                    RegisterService<IAgentActionOrchestratorService>(new AgentOrchestratorService(
                        new AgentActionOrchestratorData(groupingService, maxBatchSize, tickRate, bandInterval, timeService)));

                    context.Log("Registering NeedOrchestrator...", LogLevel.Info);
                    RegisterService<IAgentNeedOrchestratorService>(new AgentOrchestratorService(
                        new AgentNeedOrchestratorData(groupingService, maxBatchSize, needTickRate, bandInterval, timeService)));

                    context.Log("Registering RenderOrchestrator...", LogLevel.Info);
                    RegisterService<IAgentRenderOrchestratorService>(new AgentOrchestratorService(
                        new AgentRenderOrchestratorData(groupingService, cullingTickRate, cullFromBand)));
                }
                else
                {
                    context.Log("ITimeService not available. Skipping orchestrator registration.", LogLevel.Warning);
                }
            }
        catch (Exception ex)
        {
            context.Log($"Error registering services: {ex.Message}", LogLevel.Error);
            throw;
        }
    }
}

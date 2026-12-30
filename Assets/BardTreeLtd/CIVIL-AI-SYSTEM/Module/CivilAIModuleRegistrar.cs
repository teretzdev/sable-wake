using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.Shared.Utils.Base;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.CivilAiSystem.Bark;
using BardTreeLtd.Shared.Localisation;
using BardTreeLtd.CivilAiSystem.Interrupt;

public sealed class CivilAIModuleRegistrar : IModuleRegistrar
{
    private readonly CivilAIModule _runtimeModule = new CivilAIModule();
    private readonly TimeService _timeService = new TimeService();
    private CivilAIModuleSettings _settings;
    private BarkService _barkService;
    private AgentOrchestratorService _barkOrchestrator;

    private const string LegacyCoreSelectorResourcesPath = "AnimationSystem/Core/Core";

    public string ModuleId => ModuleIdentifier.CivilAI;

    public int Order => 100;

    public IModule RuntimeModule => _runtimeModule;

    public void Register(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        registry.RegisterSingleton<ITimeService>(ModuleId, _timeService);
        registry.RegisterSingleton<IWorldClock>(ModuleId, new SharedTimeWorldClockAdapter(_timeService));

        _settings = SettingsLoader.GetModuleSettings(ModuleId) as CivilAIModuleSettings ?? CivilAIModuleSettings.CreateDefault();
        ModuleSettingsLoader.RegisterModule(_settings);
        if (_settings != null)
        {
            registry.RegisterSingleton<IItemCatalog>(ModuleId, new CivilAIItemCatalog(_settings));
            registry.RegisterSingleton<IInterruptService>(ModuleId, new InterruptService(_settings.GetInterruptSettings()));
        }

        registry.TryRegisterSingleton<IAnimationSelectorService>(
            ModuleId, new AnimationSelectorService(ResolveCoreAnimationSelector));

        RegisterBarkServices(registry);
    }

    private CoreAnimationSelector ResolveCoreAnimationSelector()
    {
        if (_settings?.animation?.coreSelector != null)
            return _settings.animation.coreSelector;

        return Resources.Load<CoreAnimationSelector>(
            SettingsLoader.GetResourcesAddress(LegacyCoreSelectorResourcesPath));
    }

    private void RegisterBarkServices(IServiceRegistry registry)
    {
        var barkSettings = _settings?.bark ?? new BarkModuleSettings();

        _barkService = new BarkService(barkSettings, new BarkServiceDependencies
        {
            Presentation = () => registry.TryGet<IBarkPresentationService>(),
            AudioPlayer = () => registry.TryGet<IBarkAudioPlayer>(),
            AudioResolver = () => registry.TryGet<IBarkAudioResolver>(),
            Conversation = () => registry.TryGet<IConversationService>(),
            Localisation = () => registry.TryGet<ILocalisationService>(),
            AvailabilityChecks = () => registry.GetAll<IBarkAvailabilityCheck>(),
        });
        _barkService.AddSource(new GlobalBarkSource());
        registry.TryRegisterSingleton<IBarkService>(ModuleId, _barkService);

        registry.RegisterMulti<IBarkAvailabilityCheck>(ModuleId, new NodeBarkBlockPolicy());
    }

    // Every module registers before any initialises, so an integration's presenter or resolver already holds the slot here.
    private void RegisterBarkDefaults(IServiceRegistry registry)
    {
        var barkSettings = _settings?.bark ?? new BarkModuleSettings();

        registry.TryRegisterSingleton<IBarkAudioResolver>(ModuleId, new DefaultBarkAudioResolver());
        registry.TryRegisterSingleton<IBarkAudioPlayer>(ModuleId, new AgentAudioSourceBarkPlayer(barkSettings));

        if (!registry.IsRegistered(typeof(IBarkPresentationService)))
            registry.TryRegisterSingleton<IBarkPresentationService>(ModuleId, CreateBarkPresentationService(barkSettings));
    }

    // Without TMP Settings, TextMeshPro throws inside Awake in a player.
    private static IBarkPresentationService CreateBarkPresentationService(BarkModuleSettings barkSettings)
    {
        if (!barkSettings.showText)
            return new NoOpBarkPresentationService();

        if (TMPro.TMP_Settings.instance == null)
        {
            Debug.LogWarning(
                "TextMeshPro settings were not found, so bark text is disabled. "
                + "Import TMP Essentials (Window > TextMeshPro > Import TMP Essential Resources) to enable it.");
            return new NoOpBarkPresentationService();
        }

        return new WorldTextBarkPresentationService(barkSettings);
    }

    public void Initialize(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        if (_settings != null)
            _timeService.SetState(_settings.startTime, _settings.startDay);

        _timeService.Start();

        var characterSpawner = registry.TryGet<ICharacterSpawner>();
        var actionService = registry.TryGet<IActionService>();
        var lookingService = registry.TryGet<ILookingService>();
        if (characterSpawner != null && actionService != null && lookingService != null)
        {
            registry.TryGet<IPopulationRegionOrchestrator>()?.SetupBespokeAgents(characterSpawner, actionService, lookingService);
        }

        var agentRepository = SettingsLoader.GetAgentObjectRepositoryService<IAgentService>();
        var agents = agentRepository?.Get() ?? new List<IAgentService>();
        var cameraTransform = Camera.main != null ? Camera.main.transform : null;

        var groupingService = registry.TryGet<IAgentGroupingService>();
        if (groupingService != null)
        {
            groupingService.Set(agents);

            if (cameraTransform != null)
            {
                groupingService.OrderStart(cameraTransform);
            }
            else
            {
                Debug.LogWarning("CivilAI: No main camera found; agent LOD grouping will not update.");
            }
        }

        registry.TryGet<IAgentActionOrchestratorService>()?.Start();
        registry.TryGet<IAgentNeedOrchestratorService>()?.Start();
        registry.TryGet<IAgentRenderOrchestratorService>()?.Start();

        RegisterBarkDefaults(registry);
        StartBarkOrchestrator(registry, groupingService);

        context.GetOrAddComponent<InterruptDriver>();
    }

    private void StartBarkOrchestrator(IServiceRegistry registry, IAgentGroupingService groupingService)
    {
        if (_barkService == null)
            return;

        _barkService.AttachDialogueEvents(registry.TryGet<IDialogueEventingService>());

        var barkSettings = _settings?.bark ?? new BarkModuleSettings();
        if (!barkSettings.enabled || groupingService == null)
            return;

        _barkOrchestrator = new AgentOrchestratorService(new AgentBarkOrchestratorData(
            groupingService, _barkService, barkSettings.tickRate, barkSettings.tickJitter, barkSettings.barkUpToBand));
        registry.TryRegisterSingleton<IAgentBarkOrchestratorService>(ModuleId, _barkOrchestrator);
        _barkOrchestrator.Start();
    }

    public void Shutdown(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        registry.TryGet<IAgentActionOrchestratorService>()?.Stop();
        registry.TryGet<IAgentNeedOrchestratorService>()?.Stop();
        registry.TryGet<IAgentRenderOrchestratorService>()?.Stop();
        _barkOrchestrator?.Stop();
        _barkOrchestrator = null;
        _barkService?.DetachDialogueEvents();
        _barkService?.CancelAll();
        registry.TryGet<IAgentGroupingService>()?.OrderStop();
        _timeService.Stop();
    }

    private sealed class SharedTimeWorldClockAdapter : IWorldClock
    {
        private readonly TimeService _timeService;

        public SharedTimeWorldClockAdapter(TimeService timeService)
        {
            _timeService = timeService;
        }

        public float GetTimeOfDay()
        {
            return _timeService.GetTimeOfDay();
        }

        public int GetDay()
        {
            return _timeService.GetDay();
        }

        public void Start()
        {
            _timeService.Start();
        }

        public void Stop()
        {
            _timeService.Stop();
        }
    }

    private sealed class CivilAIItemCatalog : IItemCatalog
    {
        public CivilAIItemCatalog(CivilAIModuleSettings settings)
        {
            ItemNameCollection = settings.itemNameCollection;
            ItemTypeCollection = settings.itemTypeCollection;
            ItemSizeCollection = settings.itemSizeCollection;
        }

        public IStringIntCollection ItemNameCollection { get; }
        public IStringIntCollection ItemTypeCollection { get; }
        public IStringIntCollection ItemSizeCollection { get; }
    }
}

using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using System;
using System.Linq;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Population
{
    public class PopulationRegionService : MonoBehaviour, IPopulationRegionService
    {
        [SerializeField] RegionService regionService;
        [SerializeReference] IPopulationRegionData data;
        static ISpawnService spawnService;
        static ICharacterPoolService characterPoolService;
        static IActionService actionService;
        static ILookingService lookingService;
        bool hasAttemptedAutoPopulate;

        void Awake()
        {
            CivilAISaveSetupBridge.EnsureSaveSetup(this);
            TryResolveServices();
            RegisterWithOrchestrator();
        }

        void Start()
        {
            TryAutoPopulate();
        }

        void Update()
        {
            if (!hasAttemptedAutoPopulate)
                TryAutoPopulate();
        }

        public void Setup(
            IRegionService regionService,
            IPopulationRegionData populationRegionData
        )
        {
            this.data = populationRegionData;
            this.regionService = regionService as RegionService;
            CivilAISaveSetupBridge.EnsureSaveSetup(this);
        }

        public static void SetSpawnService(ISpawnService candidate)
        {
            spawnService = candidate;
        }

        public static void SetCharacterPoolService(ICharacterPoolService candidate)
        {
            characterPoolService = candidate;
        }

        public static void SetActionService(IActionService candidate)
        {
            actionService = candidate;
        }

        public static void SetLookingService(ILookingService candidate)
        {
            lookingService = candidate;
        }

        public bool Populate(int? characterPoolId = null, int? spawnStratgyId = null)
        {
            if (spawnService == null)
                throw new MissingMemberException($"Missing Spawn Service for {data.GetId()}");

            if (characterPoolService == null)
                throw new MissingMemberException($"Missing Character Pool Service for {data.GetId()}");

            ISpawnStrategy spawnStrategy = spawnStratgyId.HasValue ? 
                spawnService.Find((SpawnStrategyType)spawnStratgyId.Value) : spawnService.GetDefault();

            // Note: We fetch using the function to make sure it is valid
            regionService = GetRegionService() as RegionService;

            if (regionService == null)
                throw new MissingMemberException($"Missing Region Service for {data.GetId()}");

            data.SetBuildings(regionService.GetBuildings());

            data = spawnStrategy.Populate(
                    spawnService,
                    regionService.GetBuildings(),
                    characterPoolService.GetPool(
                        characterPoolId.HasValue ? 
                        characterPoolId : data != null ?
                        data.GetCharacterPoolId() : null
                    ),
                    regionService,
                    actionService,
                    lookingService,
                    characterPoolId.HasValue ?
                        characterPoolId : data != null ?
                        data.GetCharacterPoolId() : null
                );

            if (data.MaxPopulation() == data.GetAgents().Length)
                return true;
            
            return false;
        }

        void RegisterWithOrchestrator()
        {
            if (data == null)
                return;

            var orchestrator = ModuleInitializer.GetService<IPopulationRegionOrchestrator>();
            orchestrator?.Register(this);
        }

        void TryAutoPopulate()
        {
            if (hasAttemptedAutoPopulate || data == null || data.GetAgents().Length > 0)
                return;

            RegisterWithOrchestrator();

            if (!TryResolveServices())
                return;

            hasAttemptedAutoPopulate = true;

            if (GetMaxPopulation() <= 0)
                return;

            var orchestrator = ModuleInitializer.GetService<IPopulationRegionOrchestrator>();
            if (orchestrator != null)
            {
                orchestrator.PopulateAll(null, null);
                return;
            }

            Populate();
        }

        bool TryResolveServices()
        {
            spawnService ??= ModuleInitializer.GetService<ISpawnService>();
            characterPoolService ??= ModuleInitializer.GetService<ICharacterPoolService>();
            actionService ??= ModuleInitializer.GetService<IActionService>();
            lookingService ??= ModuleInitializer.GetService<ILookingService>();

            return spawnService != null
                && characterPoolService != null
                && actionService != null
                && lookingService != null;
        }

        int GetMaxPopulation()
        {
            var resolvedRegionService = GetRegionService();
            var buildings = resolvedRegionService?.GetBuildings();
            if (buildings == null || buildings.Length == 0)
                return 0;

            return new SpawnRandomStategy().CalculateMaxPopulation(
                buildings.Where(entry => entry != null).ToArray(),
                resolvedRegionService);
        }

        public IPopulationRegionData GetPopulationRegionData()
        {
            return data;
        }

        public IRegionService GetRegionService() 
        {
            if (regionService == null)
                regionService = gameObject.GetComponent<RegionService>()
                    ?? gameObject.GetComponentInChildren<RegionService>();

            return regionService; 
        }

        public Guid GetId()
        {
            return Guid.Parse(data.GetId());
        }
    }
}

using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Common.Orchestrator;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.SaveSystem;
using BardTreeLtd.Shared.Module;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.Integrations.CivilAI.Save
{
    [DisallowMultipleComponent]
    public sealed class PopulationRegionSpawnSaveParticipant : SaveParticipantBehaviour<PopulationRegionSpawnSaveParticipant.PopulationRegionSpawnSaveState>
    {
        const string SaveKeyPrefix = "civil.population-region:";

        PopulationRegionService populationRegionService;
        PersistentId persistentId;

        public override SaveRestorePhase RestorePhase => SaveRestorePhase.Spawn;

        public override string SaveKey => TryGetPersistentId(out var id)
            ? $"{SaveKeyPrefix}{id.Id}"
            : string.Empty;

        public override PopulationRegionSpawnSaveState CaptureTypedState(ISaveContext context)
        {
            var service = GetPopulationRegionService();
            var regionData = service?.GetPopulationRegionData();
            if (regionData == null)
                return null;

            var entries = new List<SpawnedCivilAgentState>();
            foreach (var agent in regionData.GetAgents() ?? Array.Empty<IAgentService>())
            {
                if (!TryCaptureAgent(regionData, agent, out var entry))
                    continue;

                entries.Add(entry);
            }

            return new PopulationRegionSpawnSaveState
            {
                characterPoolId = regionData.GetCharacterPoolId(),
                spawnStrategyId = regionData.GetSpawnStrategyId(),
                agents = entries.ToArray(),
            };
        }

        public override void RestoreTypedState(PopulationRegionSpawnSaveState state, ISaveContext context)
        {
            if (state == null)
                return;

            var service = GetPopulationRegionService();
            if (service == null)
                return;

            var regionData = service.GetPopulationRegionData();
            if (regionData == null)
                return;

            var liveAgents = (regionData.GetAgents() ?? Array.Empty<IAgentService>()).Where(entry => entry != null).ToList();
            var savedEntries = (state.agents ?? Array.Empty<SpawnedCivilAgentState>())
                .Where(entry => entry != null && !string.IsNullOrWhiteSpace(entry.persistentId))
                .ToArray();
            var savedIds = new HashSet<string>(savedEntries.Select(entry => entry.persistentId), StringComparer.Ordinal);

            RemoveStaleAgents(liveAgents, savedIds);

            var rebuiltAgents = new List<IAgentService>(savedEntries.Length);
            foreach (var entry in savedEntries)
            {
                if (TryRestoreAgent(entry, context, out var liveAgent) && liveAgent != null)
                    rebuiltAgents.Add(liveAgent);
            }

            regionData.SetAgents(rebuiltAgents.ToArray());
            SyncRepositories(rebuiltAgents);
        }

        bool TryRestoreAgent(SpawnedCivilAgentState state, ISaveContext context, out IAgentService liveAgent)
        {
            liveAgent = null;

            try
            {
                liveAgent = ResolveLiveAgent(state.persistentId);
                if (liveAgent == null)
                    liveAgent = SpawnExactAgent(state, context);

                return liveAgent != null;
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    $"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' failed to restore spawned agent '{state.persistentId}': {ex.Message}",
                    this);
                return false;
            }
        }

        bool TryCaptureAgent(IPopulationRegionData regionData, IAgentService agent, out SpawnedCivilAgentState state)
        {
            state = null;
            if (agent is not Component component)
                return false;

            var spawnedAgent = component.GetComponent<SpawnedCivilAgent>();
            var agentPersistentId = component.GetComponent<PersistentId>();
            if (spawnedAgent == null || agentPersistentId == null || !agentPersistentId.HasValue)
                return false;

            var home = agent.GetOwnershipService()?.GetBuilding(BUILDING_TYPE.HOUSE) as BuildingService;
            var workplace = agent.GetOwnershipService()?.GetBuilding(BUILDING_TYPE.WORKPLACE) as BuildingService;
            if (!TryGetBuildingPersistentId(home, out var homeId) || !TryGetBuildingPersistentId(workplace, out var workplaceId))
                return false;

            if (string.IsNullOrWhiteSpace(spawnedAgent.SourcePrefabName))
            {
                Debug.LogWarning($"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' cannot capture spawned agent '{component.name}' without source prefab metadata.", component);
                return false;
            }

            state = new SpawnedCivilAgentState
            {
                persistentId = agentPersistentId.Id,
                prefabName = spawnedAgent.SourcePrefabName,
                characterPoolId = regionData.GetCharacterPoolId(),
                homeBuildingPersistentId = homeId,
                workplaceBuildingPersistentId = workplaceId,
                jobIndex = ResolveJobIndex(workplace, agent),
                jobRole = ResolveJobRole(workplace, agent),
                jobRoleId = ResolveJobRoleId(workplace, agent),
                hasWorldTransform = true,
                worldPosition = component.transform.position,
                worldRotation = component.transform.rotation,
                displayName = spawnedAgent.DisplayName,
            };
            return true;
        }

        static int ResolveJobIndex(BuildingService workplace, IAgentService agent)
        {
            var positions = workplace?.GetAgentPositionService()?.Get();
            if (positions == null)
                return 0;

            for (var i = 0; i < positions.Length; i++)
            {
                if (positions[i] != null && positions[i].HasAgent(agent))
                    return i;
            }

            return 0;
        }

        static int ResolveJobRole(BuildingService workplace, IAgentService agent)
        {
            var positions = workplace?.GetAgentPositionService()?.Get();
            if (positions == null)
                return -1;

            for (var i = 0; i < positions.Length; i++)
            {
                if (positions[i] != null && positions[i].HasAgent(agent))
                    return positions[i].Get()?.GetRole() ?? -1;
            }

            return -1;
        }

        static string ResolveJobRoleId(BuildingService workplace, IAgentService agent)
        {
            var positions = workplace?.GetAgentPositionService()?.Get();
            if (positions == null)
                return null;

            for (var i = 0; i < positions.Length; i++)
            {
                if (positions[i] != null && positions[i].HasAgent(agent))
                    return positions[i].Get()?.GetRoleId();
            }

            return null;
        }

        IAgentService SpawnExactAgent(SpawnedCivilAgentState state, ISaveContext context)
        {
            var home = context.Resolve<BuildingService>(state.homeBuildingPersistentId);
            var workplace = context.Resolve<BuildingService>(state.workplaceBuildingPersistentId);
            if (home == null || workplace == null)
            {
                Debug.LogWarning(
                    $"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' could not resolve buildings for spawned agent '{state.persistentId}' (home: '{state.homeBuildingPersistentId}', workplace: '{state.workplaceBuildingPersistentId}').",
                    this);
                return null;
            }

            var template = FindTemplatePrefab(state.prefabName, state.characterPoolId, context);
            if (template == null)
            {
                Debug.LogWarning($"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' could not find prefab '{state.prefabName}' for spawned agent '{state.persistentId}'.", this);
                return null;
            }

            if (!TryResolveRestoreServices(context, out var characterSpawner, out var actionService, out var lookingService))
            {
                Debug.LogWarning($"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' is missing spawn services for spawned agent restore.", this);
                return null;
            }

            var restoreJobIndex = ResolveRestoreJobIndex(workplace, state);
            var restored = SpawnExactForRestore(characterSpawner, home, workplace, template, state, actionService, lookingService, restoreJobIndex);
            if (restored is not Component restoredComponent)
                return restored;

            var id = EnsureRestoredPersistentId(restoredComponent.gameObject, state.persistentId);
            if (id == null || !string.Equals(id.Id, state.persistentId, StringComparison.Ordinal))
            {
                Debug.LogWarning($"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' could not assign persistent id '{state.persistentId}' to restored spawned agent.", restoredComponent);
            }

            if (!string.IsNullOrEmpty(state.displayName))
            {
                var spawnedAgent = restoredComponent.GetComponent<SpawnedCivilAgent>();
                spawnedAgent?.Configure(spawnedAgent.SourcePrefab, state.persistentId, state.displayName);

                var agentService = restoredComponent.GetComponent<IAgentService>();
                agentService?.GetAgentState()?.SetDisplayName(state.displayName);

                var shortId = state.persistentId.Length >= 6 ? state.persistentId.Substring(0, 6) : state.persistentId;
                restoredComponent.gameObject.name = $"{state.displayName} ({shortId})";
            }

            ApplySavedTransform(restoredComponent.transform, state);

            return restored;
        }

        IAgentService SpawnExactForRestore(ICharacterSpawner characterSpawner, BuildingService home, BuildingService workplace, GameObject template, SpawnedCivilAgentState state, IActionService actionService, ILookingService lookingService, int? restoreJobIndex)
        {
            if (characterSpawner is CharacterSpawner concreteSpawner)
            {
                var restored = concreteSpawner.SpawnExactForRestore(home, workplace, template, state.persistentId, actionService, lookingService, restoreJobIndex, out var failureReason);
                if (restored == null && !string.IsNullOrWhiteSpace(failureReason))
                {
                    Debug.LogWarning(
                        $"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' could not restore spawned agent '{state.persistentId}' because {failureReason}.",
                        this);
                }

                return restored;
            }

            return characterSpawner.SpawnExact(new IBuildingService[] { home, workplace }, template, state.persistentId, actionService, lookingService, restoreJobIndex);
        }

        static void ApplySavedTransform(Transform transformToRestore, SpawnedCivilAgentState state)
        {
            if (transformToRestore == null || state == null || !state.hasWorldTransform)
                return;

            transformToRestore.SetPositionAndRotation(state.worldPosition, state.worldRotation);
        }

        static bool TryResolveRestoreServices(ISaveContext context, out ICharacterSpawner characterSpawner, out IActionService actionService, out ILookingService lookingService)
        {
            characterSpawner = context.GetService<ICharacterSpawner>() ?? ModuleInitializer.GetService<ICharacterSpawner>();
            actionService = context.GetService<IActionService>() ?? ModuleInitializer.GetService<IActionService>();
            lookingService = context.GetService<ILookingService>() ?? ModuleInitializer.GetService<ILookingService>();

            if (characterSpawner != null && actionService != null && lookingService != null)
            {
                return true;
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                var locateService = ModuleInitializer.GetService<ILocateSevice>() ?? new LocateService();
                var goalValidation = ModuleInitializer.GetService<IGoalValidation>() ?? new GoalValidation();
                var actionExecution = ModuleInitializer.GetService<IActionExecution>() ?? new ActionExecution();
                lookingService ??= new LookingService(locateService);
                actionService ??= new ActionService(actionExecution, locateService, goalValidation);
                characterSpawner ??= new CharacterSpawner();
                var spawnService = ModuleInitializer.GetService<ISpawnService>()
                    ?? new SpawnService(
                        new Dictionary<SpawnStrategyType, ISpawnStrategy>
                        {
                            [SpawnStrategyType.RANDOM] = new SpawnRandomStategy()
                        },
                        SpawnStrategyType.RANDOM,
                        characterSpawner);

                PopulationRegionService.SetSpawnService(spawnService);
                PopulationRegionService.SetActionService(actionService);
                PopulationRegionService.SetLookingService(lookingService);
            }
#endif

            return characterSpawner != null && actionService != null && lookingService != null;
        }

        static PersistentId EnsureRestoredPersistentId(GameObject gameObject, string persistentId)
        {
            if (gameObject == null || string.IsNullOrWhiteSpace(persistentId))
                return null;

            var spawnedAgent = gameObject.GetComponent<SpawnedCivilAgent>();
            spawnedAgent?.Configure(spawnedAgent.SourcePrefab, persistentId);

            var id = gameObject.GetComponent<PersistentId>();
            id?.ClearPersistentId();

            CivilAISaveSetupUtility.EnsureSaveSetup(gameObject.transform);

            id = gameObject.GetComponent<PersistentId>();
            if (id == null)
                return null;

            if (string.Equals(id.Id, persistentId, StringComparison.Ordinal))
                return id;

            id.ClearPersistentId();
            id.TrySetPersistentId(persistentId);
            spawnedAgent?.ClearPersistentIdOverride();
            return id;
        }

        static int? ResolveRestoreJobIndex(BuildingService workplace, SpawnedCivilAgentState state)
        {
            var positions = workplace?.GetAgentPositionService()?.Get();
            if (positions == null || positions.Length == 0)
                return null;

            if (IsUsablePosition(positions, state.jobIndex, state.jobRole, state.jobRoleId))
                return state.jobIndex;

            if (state.jobRole >= 0 || !string.IsNullOrEmpty(state.jobRoleId))
            {
                for (var i = 0; i < positions.Length; i++)
                {
                    if (IsUsablePosition(positions, i, state.jobRole, state.jobRoleId))
                        return i;
                }
            }

            for (var i = 0; i < positions.Length; i++)
            {
                if (positions[i] != null && !positions[i].IsFilled())
                    return i;
            }

            return null;
        }

        static bool IsUsablePosition(IAgentPosition[] positions, int index, int expectedRole, string expectedRoleId)
        {
            if (positions == null || index < 0 || index >= positions.Length)
                return false;

            var position = positions[index];
            if (position == null || position.IsFilled())
                return false;

            // Role ids only decide when both the save and the position carry one; a save written
            // before role ids existed, or a position that has not been stamped yet, still matches
            // on the index the way it always did.
            var roleId = position.Get()?.GetRoleId();

            if (!string.IsNullOrEmpty(expectedRoleId) && !string.IsNullOrEmpty(roleId))
                return string.Equals(roleId, expectedRoleId, StringComparison.Ordinal);

            if (expectedRole < 0)
                return true;

            return position.Get()?.GetRole() == expectedRole;
        }

        static GameObject FindTemplatePrefab(string prefabName, int characterPoolId, ISaveContext context)
        {
            if (string.IsNullOrWhiteSpace(prefabName))
                return null;

            var characterPoolService = context.GetService<ICharacterPoolService>() ?? ModuleInitializer.GetService<ICharacterPoolService>();
            var pool = characterPoolService?.GetPool(characterPoolId);
            var fromPool = FindInPool(pool, prefabName);
            if (fromPool != null)
                return fromPool;

            var fromAllPools = characterPoolService?.GetAll()
                ?.Select(candidate => FindInPool(candidate, prefabName))
                .FirstOrDefault(candidate => candidate != null);
            if (fromAllPools != null)
                return fromAllPools;

#if UNITY_EDITOR
            return FindPrefabAsset(prefabName);
#else
            return null;
#endif
        }

        static GameObject FindInPool(ICharacterPoolData pool, string prefabName)
        {
            if (pool == null)
                return null;

            return pool.GetAll()
                .Select(entry => entry?.Get())
                .FirstOrDefault(entry => entry != null && string.Equals(entry.name, prefabName, StringComparison.Ordinal));
        }

#if UNITY_EDITOR
        static GameObject FindPrefabAsset(string prefabName)
        {
            var assetGuids = AssetDatabase.FindAssets($"{prefabName} t:Prefab");
            for (var i = 0; i < assetGuids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(assetGuids[i]);
                if (string.Equals(Path.GetFileNameWithoutExtension(path), prefabName, StringComparison.Ordinal))
                    return AssetDatabase.LoadAssetAtPath<GameObject>(path);

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null && string.Equals(prefab.name, prefabName, StringComparison.Ordinal))
                    return prefab;
            }

            return null;
        }
#endif

        static void RemoveStaleAgents(List<IAgentService> liveAgents, HashSet<string> savedIds)
        {
            foreach (var liveAgent in liveAgents)
            {
                if (liveAgent is not Component component)
                    continue;

                var persistentId = component.GetComponent<PersistentId>();
                if (persistentId == null || !persistentId.HasValue || savedIds.Contains(persistentId.Id))
                    continue;

                RemoveFromBuildings(liveAgent);
                RemoveFromRepository(liveAgent);
                UnityEngine.Object.DestroyImmediate(component.gameObject);
            }
        }

        static void RemoveFromBuildings(IAgentService agent)
        {
            var ownership = agent.GetOwnershipService();
            var home = ownership?.GetBuilding(BUILDING_TYPE.HOUSE);
            home?.GetAgentPositionService()?.Get(agent)?.Remove(agent);

            var workplace = ownership?.GetBuilding(BUILDING_TYPE.WORKPLACE);
            workplace?.GetAgentPositionService()?.Get(agent)?.Remove(agent);
        }

        static void RemoveFromRepository(IAgentService agent)
        {
            var agentId = agent.GetID();
            if (!Guid.TryParse(agentId, out var parsedId))
                return;

            SettingsLoader.GetAgentObjectRepositoryService<IAgentService>()?.Remove(parsedId);
        }

        static IAgentService ResolveLiveAgent(string persistentId)
        {
            return PersistentObjectRegistry.Shared.Resolve<IAgentService>(persistentId);
        }

        static bool TryGetBuildingPersistentId(BuildingService building, out string id)
        {
            id = null;
            if (building == null)
                return false;

            var persistentId = building.GetComponent<PersistentId>();
            if (persistentId == null || !persistentId.HasValue)
                return false;

            id = persistentId.Id;
            return true;
        }

        void SyncRepositories(List<IAgentService> agents)
        {
            var agentRepository = new ObjectRepositoryService<IAgentService>(new ObjectRepositoryData<IAgentService>(null));
            SettingsLoader.SetAgentObjectRepositoryService(agentRepository);

            var groupingService = ModuleInitializer.GetService<IAgentGroupingService>();

            foreach (var agent in agents)
            {
                if (!Guid.TryParse(agent.GetID(), out var parsedId))
                    continue;

                agentRepository.Add(parsedId, agent);
            }

            var allAgents = agentRepository.Get();
            groupingService?.Set(allAgents);
        }

        PopulationRegionService GetPopulationRegionService()
        {
            return populationRegionService != null ? populationRegionService : populationRegionService = GetComponent<PopulationRegionService>();
        }

        bool TryGetPersistentId(out PersistentId id)
        {
            id = persistentId != null ? persistentId : persistentId = GetComponent<PersistentId>();
            if (id != null && id.HasValue)
                return true;

            Debug.LogWarning($"{nameof(PopulationRegionSpawnSaveParticipant)} on '{name}' requires a valid {nameof(PersistentId)}.", this);
            return false;
        }

        [Serializable]
        public sealed class PopulationRegionSpawnSaveState
        {
            public int characterPoolId;
            public int spawnStrategyId;
            public SpawnedCivilAgentState[] agents;
        }

        [Serializable]
        public sealed class SpawnedCivilAgentState
        {
            public string persistentId;
            public string prefabName;
            public int characterPoolId;
            public string homeBuildingPersistentId;
            public string workplaceBuildingPersistentId;
            public int jobIndex;
            public int jobRole = -1;
            public string jobRoleId;
            public bool hasWorldTransform;
            public Vector3 worldPosition;
            public Quaternion worldRotation = Quaternion.identity;
            public string displayName;
        }
    }
}

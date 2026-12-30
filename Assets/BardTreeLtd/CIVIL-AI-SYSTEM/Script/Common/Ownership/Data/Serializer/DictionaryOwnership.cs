using System;
using System.Collections.Generic;
using System.IO;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Ownership;
using BardTreeLtd.CivilAiSystem.Common.ObjectRepository;
using BardTreeLtd.CivilAiSystem.Common.Objects;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Module;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;

namespace BardTreeLtd.CivilAiSystem.Module.Utils
{
    public static class SettingsLoader
    {
        static readonly Dictionary<Type, object> agentObjectRepositoryServices = new();
        static readonly Dictionary<Type, object> regionObjectRepositoryServices = new();

        public static string GetVersion(string moduleId = null)
        {
            return ModuleSettingsLoader.GetModuleVersion(moduleId ?? ModuleIdentifier.CivilAI);
        }

        public static string GetModuleSettingsLocation(string moduleId = null)
        {
            return moduleId == null || ModuleIdentifier.AreEquivalent(moduleId, ModuleIdentifier.CivilAI)
                ? CivilAIPaths.GetModuleSettingsResourcesPath()
                : ModuleSettingsLoader.GetModuleSettingsLocation(moduleId);
        }

        public static BardTreeLtd.Shared.Module.IModuleSettings GetModuleSettings(string moduleId = null)
        {
            return ModuleSettingsLoader.GetModuleSettings(moduleId ?? ModuleIdentifier.CivilAI);
        }

        public static string GetResourceFileAddress()
        {
            return CivilAIPaths.ActiveResourcesAssetPath;
        }

        public static string GetCanonicalResourceFileAddress()
        {
            return CivilAIPaths.CanonicalResourcesAssetPath;
        }

        public static string GetLegacyResourceFileAddress()
        {
            return CivilAIPaths.LegacyResourcesAssetPath;
        }

        public static string GetResourceAbsolutePath()
        {
            return CivilAIPaths.ActiveResourcesAbsolutePath;
        }

        public static string GetCanonicalResourceAbsolutePath()
        {
            return CivilAIPaths.CanonicalResourcesAbsolutePath;
        }

        public static string GetLegacyResourceAbsolutePath()
        {
            return CivilAIPaths.LegacyResourcesAbsolutePath;
        }

        public static string GetSpawnFileLocation()
        {
            return GetResourcesAddress(CivilAIPaths.SpawnFolder);
        }

        public static string GetBehaviourTreeLocation()
        {
            return GetResourcesAddress(CivilAIPaths.BehaviourTreeFolder);
        }

        public static string GetSpawnFolderName()
        {
            return CivilAIPaths.SpawnFolder;
        }

        public static string GetBehaviourTreeFolderName()
        {
            return CivilAIPaths.BehaviourTreeFolder;
        }

        public static string GetResourcesAddress(string relativePath = "")
        {
            return CivilAIPaths.GetResourcesPath(relativePath);
        }

        public static string GetAssetPath(params string[] relativePath)
        {
            return CivilAIPaths.GetAssetPath(relativePath);
        }

        public static string GetAbsolutePath(params string[] relativePath)
        {
            return CivilAIPaths.GetAbsolutePath(relativePath);
        }

        public static string GetAbsolutePathFromResourcesPath(string resourcesPath)
        {
            return CivilAIPaths.GetAbsolutePathFromResourcesPath(resourcesPath);
        }

        public static string GetModuleSettingsAssetPath()
        {
            return CivilAIPaths.GetModuleSettingsAssetPath();
        }

        public static float GetCullingTickRate()
        {
            return 1f;
        }

        public static bool NeedSystemEnabled()
        {
            return true;
        }

        public static IObjectRepositoryService<T> GetAgentObjectRepositoryService<T>()
        {
            return agentObjectRepositoryServices.TryGetValue(typeof(T), out var service)
                ? service as IObjectRepositoryService<T>
                : null;
        }

        public static void SetAgentObjectRepositoryService<T>(IObjectRepositoryService<T> service)
        {
            if (service == null)
            {
                agentObjectRepositoryServices.Remove(typeof(T));
                return;
            }

            agentObjectRepositoryServices[typeof(T)] = service;
        }

        public static IObjectRepositoryService<T> GetRegionRepositoryService<T>()
        {
            return regionObjectRepositoryServices.TryGetValue(typeof(T), out var service)
                ? service as IObjectRepositoryService<T>
                : null;
        }

        public static void SetRegionObjectRepositoryService<T>(IObjectRepositoryService<T> service)
        {
            if (service == null)
            {
                regionObjectRepositoryServices.Remove(typeof(T));
                return;
            }

            regionObjectRepositoryServices[typeof(T)] = service;
        }

        public static INavMeshAgent LoadNavMeshAgent(GameObject npc)
        {
            var settings = GetModuleSettings() as CivilAIModuleSettings;
            var navMode = settings?.GetProperty<NAV_MODE>(nameof(CivilAIModuleSettings.navMode)) ?? NAV_MODE.NONE;
            var navAgent = CreateProvidedNavMeshAgent(npc) ?? CreateNavMeshAgent(navMode);

            ConfigureNavMeshAgent(navAgent, npc, settings);

            return navAgent;
        }

        /// <summary>
        /// Applies the module's navigation settings to a nav agent.
        /// </summary>
        /// <remarks>
        /// Split out from <see cref="LoadNavMeshAgent"/> so the settings-to-agent mapping can be
        /// exercised against a nav agent of the caller's choosing, and so a custom nav agent
        /// created outside the module can be configured the same way the built-in ones are.
        /// </remarks>
        public static void ConfigureNavMeshAgent(INavMeshAgent navAgent, GameObject npc, CivilAIModuleSettings settings)
        {
            if (navAgent == null)
                return;

            navAgent.Setup(
                npc,
                settings?.GetProperty<float>(nameof(CivilAIModuleSettings.speed)) ?? 0f,
                settings?.GetProperty<float>(nameof(CivilAIModuleSettings.speedOffset)) ?? 0f,
                settings?.GetProperty<float>(nameof(CivilAIModuleSettings.angularSpeed)) ?? 0f,
                settings?.GetProperty<float>(nameof(CivilAIModuleSettings.acceleration)) ?? 0f,
                settings?.GetProperty<float>(nameof(CivilAIModuleSettings.stoppingDistance)) ?? 0f);

            // Only backends that stop short of the requested goal implement this -- see
            // IExactDestinationNavMeshAgent. Setup runs first because it is what creates the
            // underlying component the preference is written to.
            if (navAgent is IExactDestinationNavMeshAgent exactDestinationAgent)
            {
                exactDestinationAgent.SetContinueToExactDestination(
                    settings?.GetProperty<bool>(nameof(CivilAIModuleSettings.continueToExactDestination)) ?? true);
            }
        }

        private static INavMeshAgent CreateProvidedNavMeshAgent(GameObject npc)
        {
            if (npc == null || !npc.TryGetComponent<INavMeshAgentProvider>(out var provider))
                return null;

            return provider.CreateNavMeshAgent();
        }

        private static INavMeshAgent CreateNavMeshAgent(NAV_MODE navMode)
        {
            switch (navMode)
            {
                case NAV_MODE.ASTAR:
#if CAS_ASTAR_EXISTS
                    return new AStarPathfindingAgent();
#endif
                    break;
                case NAV_MODE.AGENT_NAVIGATION:
#if CAS_AGENTNAV_EXISTS
                    return new AgentNavigationAgent();
#endif
                    break;
            }

            return new UnityNavMeshAgent();
        }
    }

    [Serializable]
    public class DictionaryOwnership : Dictionary<OWNERSHIP, IOwnershipGroup>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<OWNERSHIP> _keys = new List<OWNERSHIP>();
        [SerializeField] private List<IOwnershipGroup> _values = new List<IOwnershipGroup>();

        public void OnBeforeSerialize()
        {
            _keys.Clear();
            _values.Clear();

            foreach (var kvp in this)
            {
                _keys.Add(kvp.Key);
                _values.Add(kvp.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            Clear();

            for (var i = 0; i != Math.Min(_keys.Count, _values.Count); i++)
            {
                Add(_keys[i], _values[i]);
            }
        }
    }
}

namespace BardTreeLtd.Shared.Module
{
    public static class ModuleSettingsCompatibilityExtensions
    {
        public static BardTreeLtd.CivilAiSystem.Common.Inventory.ItemNameCollection GetItemNameCollection(this IModuleSettings settings)
            => settings?.GetProperty<BardTreeLtd.CivilAiSystem.Common.Inventory.ItemNameCollection>(nameof(CivilAIModuleSettings.itemNameCollection));

        public static BardTreeLtd.CivilAiSystem.Common.Inventory.ItemTypeCollection GetItemTypeCollection(this IModuleSettings settings)
            => settings?.GetProperty<BardTreeLtd.CivilAiSystem.Common.Inventory.ItemTypeCollection>(nameof(CivilAIModuleSettings.itemTypeCollection));

        public static BardTreeLtd.CivilAiSystem.Common.Inventory.ItemSizeCollection GetItemSizeCollection(this IModuleSettings settings)
            => settings?.GetProperty<BardTreeLtd.CivilAiSystem.Common.Inventory.ItemSizeCollection>(nameof(CivilAIModuleSettings.itemSizeCollection));

        public static string GetWorkBehaviourRepository(this IModuleSettings settings)
            => settings?.GetProperty<string>(nameof(CivilAIModuleSettings.workBehaviourRepository));

        public static string GetNeedBehaviourRepository(this IModuleSettings settings)
            => settings?.GetProperty<string>(nameof(CivilAIModuleSettings.needBehaviourRepository));

        public static BardTreeLtd.CivilAiSystem.Common.Spawn.CharacterPoolService GetCharacterPoolService(this IModuleSettings settings)
            => settings?.GetProperty<BardTreeLtd.CivilAiSystem.Common.Spawn.CharacterPoolService>(nameof(CivilAIModuleSettings.characterPoolService));

        public static GameObject GetDefaultCharacter(this IModuleSettings settings)
            => settings?.GetProperty<GameObject>(nameof(CivilAIModuleSettings.defaultCharacter));

        public static BardTreeLtd.CivilAiSystem.Common.Spawn.CharacterPoolData GetDefaultCharacterPoolData(this IModuleSettings settings)
            => ScriptableObject.CreateInstance<BardTreeLtd.CivilAiSystem.Common.Spawn.CharacterPoolData>();

        public static string GetActionTypeCollectionRepository(this IModuleSettings settings)
        {
            var repository = settings?.GetProperty<string>("actionTypeCollectionRepository");

            if (string.IsNullOrWhiteSpace(repository))
                return string.Empty;

            if (string.Equals(repository, CivilAIPaths.LegacyActionTypeCollectionRepository, StringComparison.Ordinal))
                return CivilAIPaths.GetResourcesPath(CivilAIPaths.DefaultActionTypeCollectionRepository);

            return repository.StartsWith(CivilAIPaths.ResourcesRoot + "/", StringComparison.Ordinal)
                ? repository
                : CivilAIPaths.GetResourcesPath(repository);
        }

        public static BardTreeLtd.CivilAiSystem.Common.POISystem.POITypeGroupRepository GetPOITypeGroupRepository(this IModuleSettings settings)
            => settings?.GetProperty<BardTreeLtd.CivilAiSystem.Common.POISystem.POITypeGroupRepository>("poiTypeGroupRepository");

        public static BardTreeLtd.CivilAiSystem.Behaviours.IBehaviourTreeRepository GetBehaviourTreeRepository(this IModuleSettings settings, BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType type)
        {
            BardTreeLtd.CivilAiSystem.Behaviours.IBehaviourTreeRepository repository = type == BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType.Work
                ? new BardTreeLtd.CivilAiSystem.Behaviours.BehaviourTreeWorkRepository()
                : new BardTreeLtd.CivilAiSystem.Behaviours.BehaviourTreeNeedRepository();

            repository.Load(type == BardTreeLtd.CivilAiSystem.Behaviour.Utils.BehaviourType.Work
                ? settings?.GetWorkBehaviourRepository() ?? string.Empty
                : settings?.GetNeedBehaviourRepository() ?? string.Empty);

            return repository;
        }
    }
}

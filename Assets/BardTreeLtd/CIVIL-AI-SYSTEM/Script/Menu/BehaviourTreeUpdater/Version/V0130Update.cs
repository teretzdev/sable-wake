#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Module;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public class V0130Update : IUpdateProcessor
    {
        private const string Name = "V0.12.6 -> V0.13.0";
        private const string LegacyModuleSceneObjectName = "CIVIL-AI-SYSTEM Module";
        private const string ItemScriptGuid = "476dff41af6b6264f964072c5d88d104";
        private const string BespokeAgentScriptGuid = "69ee23ba494f5ef4d9032f28b65a8fac";
        private const string BuildingServiceScriptGuid = "e00458bc4ab9bec4980e4f29e601fa0a";
        private const string AgentServiceScriptGuid = "f5fb188878e0fcb4693c8cd127ed92e7";
        private const string ModuleInitializerScriptGuid = "73203a28b0b670a4d8d1078854da8fcc";
        private static readonly string LegacySettingsRelativePath = $"{CivilAIPaths.SystemFolder}/{CivilAIPaths.LegacySettingsAssetName}";
        private static readonly string ModuleSettingsRelativePath = $"{CivilAIPaths.SystemFolder}/{CivilAIPaths.ModuleSettingsAssetName}";

        private static readonly string[] NonSceneSerializedExtensionsToScan =
        {
            ".asset",
            ".prefab",
            ".controller",
            ".overrideController",
            ".playable",
        };

        private static readonly string[] SceneSerializedExtensionsToScan =
        {
            ".unity",
        };

        public bool CanBeApplied()
        {
            if (Directory.Exists(LegacyResourcesPath))
                return true;

            var legacySettingsPath = Path.Combine(CanonicalResourcesPath, LegacySettingsRelativePath);
            var moduleSettingsPath = Path.Combine(CanonicalResourcesPath, ModuleSettingsRelativePath);

            if (File.Exists(moduleSettingsPath))
            {
                var moduleSettingsText = File.ReadAllText(moduleSettingsPath);
                if (V0130SettingsMarkers.NeedsModuleSettingsUpgrade(moduleSettingsText))
                {
                    return true;
                }
            }

            if (File.Exists(legacySettingsPath))
            {
                var settingsText = File.ReadAllText(legacySettingsPath);
                if (V0130SettingsMarkers.NeedsLegacyVersionStamp(settingsText))
                {
                    return true;
                }

                if (File.Exists(moduleSettingsPath))
                {
                    var moduleSettingsText = File.ReadAllText(moduleSettingsPath);
                    if (settingsText.Contains("navMode:") && !moduleSettingsText.Contains("navMode:"))
                    {
                        return true;
                    }
                }
            }

            // Cheapest first. These two answer from Unity's dependency index, so they cost a
            // couple of indexed queries rather than a walk over the project.
            if (ContainsLegacyItemTypeDataInPrefabs())
            {
                return true;
            }

            if (ContainsPrefabRepairCandidatesNeedingRepair())
            {
                return true;
            }

            // Last, because it is the only check that has to read files: the GUIDs it looks for
            // are dangling, so no index can see them. PopupRunner's guard keeps a project that
            // has already come back clean from ever reaching this.
            if (ContainsLegacySerializedRemapData(Application.dataPath, NonSceneSerializedExtensionsToScan, IsCivilOwnedNonSceneSerializedAssetText))
            {
                return true;
            }

            return false;
        }

        public string GetDescription()
        {
            return "Moves CIVIL-AI resources, remaps non-scene CIVIL assets, and repairs candidate CIVIL prefabs.";
        }

        public string GetName()
        {
            return Name;
        }

        public bool Process()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("CIVIL-AI-SYSTEM updater cannot run during play mode. Exit play mode and run the update again.");
                return false;
            }

            RunMigration();
            return true;
        }

        public static void RunMigration()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("CIVIL-AI-SYSTEM updater cannot run during play mode.");

            var legacyItemTypeMappings = CaptureLegacyItemTypeMappingsInPrefabs();

            MoveResourcesFolder();
            RemapScriptGuidsInCivilAIResources();
            RemapScriptGuidsInProjectNonSceneAssets();
            AssetDatabase.Refresh();
            RepairBespokeAgentPrefabs();
            RestoreItemTypeKeysInPrefabs(legacyItemTypeMappings);
            MigrateLegacySettingsToModuleSettings();
            NormalizeModuleSettingsActionTypeCollection();
            UpdateLegacySettingsVersion();

            AssetDatabase.SaveAssets();

            // Last, after SaveAssets: writing the assets trips the import hook that clears this
            // stamp, so it has to be set once the writing has finished. If the ordering ever
            // slips the only cost is one more scan, which will come back clean and stamp again.
            CivilAiUpdaterScanState.RecordScanResult(false);
        }

        public static void RunSceneRepair()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("CIVIL-AI-SYSTEM scene repair cannot run during play mode.");

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
                throw new InvalidOperationException("CIVIL-AI-SYSTEM scene repair requires an active loaded scene.");

            var scenePath = NormalizeAssetPath(scene.path);
            var legacyItemTypeMappings = new Dictionary<string, Dictionary<long, int>>(StringComparer.OrdinalIgnoreCase);
            var legacyBespokeAgentMappings = new Dictionary<string, Dictionary<long, LegacyBespokeAgentState>>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(scenePath))
            {
                var fileSystemPath = ToFileSystemPath(scenePath);
                if (File.Exists(fileSystemPath))
                {
                    var legacyItemTypes = CaptureLegacyItemTypeMappingsForAsset(fileSystemPath);
                    if (legacyItemTypes.Count > 0)
                        legacyItemTypeMappings[scenePath] = legacyItemTypes;

                    var legacyBespokeAgents = CaptureLegacyBespokeAgentMappingsForAsset(fileSystemPath);
                    if (legacyBespokeAgents.Count > 0)
                        legacyBespokeAgentMappings[scenePath] = legacyBespokeAgents;

                    RemapScriptGuidsInAssetPaths(new[] { scenePath });
                    RestoreItemTypeKeysInSerializedScenes(legacyItemTypeMappings);
                    AssetDatabase.Refresh();
                    RepairCandidateScene(scenePath, legacyItemTypeMappings, legacyBespokeAgentMappings);
                    return;
                }
            }

            var changed = RepairModuleSceneObject(scene);
            if (changed)
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }

        private static void MoveResourcesFolder()
        {
            if (!Directory.Exists(LegacyResourcesPath))
                return;

            EnsureDirectory("Assets/BardTreeLtd/Resources");

            if (Directory.Exists(CanonicalResourcesPath))
            {
                MoveDirectoryContents(LegacyResourcesPath, CanonicalResourcesPath);
                FileUtil.DeleteFileOrDirectory(LegacyResourcesPath);
                var metaPath = LegacyResourcesPath + ".meta";
                if (File.Exists(metaPath))
                    FileUtil.DeleteFileOrDirectory(metaPath);
                return;
            }

            var result = AssetDatabase.MoveAsset(LegacyResourcesPath, CanonicalResourcesPath);
            if (!string.IsNullOrEmpty(result))
                throw new Exception($"Failed to move CIVIL-AI resources: {result}");
        }

        private static string LegacyResourcesPath => CivilAIPaths.LegacyResourcesAssetPath;

        private static string CanonicalResourcesPath => CivilAIPaths.CanonicalResourcesAssetPath;

        private static void RemapScriptGuidsInCivilAIResources()
        {
            if (!Directory.Exists(CanonicalResourcesPath))
                return;

            RemapScriptGuidsInDirectory(CanonicalResourcesPath, NonSceneSerializedExtensionsToScan);
        }

        private static void RemapScriptGuidsInProjectNonSceneAssets()
        {
            RemapScriptGuidsInDirectory(Application.dataPath, NonSceneSerializedExtensionsToScan, IsCivilOwnedNonSceneSerializedAssetText);
        }

        private static void RemapScriptGuidsInDirectory(string rootPath, string[] extensions, Func<string, bool> shouldProcessText = null)
        {
            if (!Directory.Exists(rootPath))
                return;

            foreach (var assetPath in GetSerializedAssetPaths(rootPath, extensions))
            {
                var text = File.ReadAllText(assetPath);
                if (shouldProcessText != null && !shouldProcessText(text))
                    continue;

                var updated = V0130SerializedRemap.Apply(text);

                if (!string.Equals(text, updated, StringComparison.Ordinal))
                {
                    File.WriteAllText(assetPath, updated);
                }
            }
        }

        private static void RemapScriptGuidsInAssetPaths(IEnumerable<string> assetPaths)
        {
            foreach (var assetPath in assetPaths.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var fileSystemPath = ToFileSystemPath(assetPath);
                if (!File.Exists(fileSystemPath))
                    continue;

                var text = File.ReadAllText(fileSystemPath);
                var updated = V0130SerializedRemap.Apply(text);

                if (!string.Equals(text, updated, StringComparison.Ordinal))
                {
                    File.WriteAllText(fileSystemPath, updated);
                }
            }
        }

        private static void UpdateLegacySettingsVersion()
        {
            var settingsAssetPath = Path.Combine(CanonicalResourcesPath, LegacySettingsRelativePath);
            if (!File.Exists(settingsAssetPath))
                return;

            var text = File.ReadAllText(settingsAssetPath);
            if (V0130SettingsMarkers.NeedsLegacyVersionStamp(text))
                File.WriteAllText(settingsAssetPath, V0130SettingsMarkers.StampMigratedVersion(text));
        }

        private static void RepairBespokeAgentPrefabs()
        {
            var assetPaths = GetPrefabPathsWithBespokeAgent();

            foreach (var assetPath in assetPaths)
            {
                var prefabAssetPath = NormalizeAssetPath(assetPath);
                var prefabRoot = PrefabUtility.LoadPrefabContents(prefabAssetPath);

                try
                {
                    if (RepairBespokeAgents(prefabRoot))
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabAssetPath);
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }
        }

        private static void RepairCandidateScenes(IEnumerable<string> candidateScenePaths, Dictionary<string, Dictionary<long, int>> legacyItemTypeMappings)
        {
            foreach (var candidateScenePath in candidateScenePaths.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    RepairCandidateScene(candidateScenePath, legacyItemTypeMappings);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"CIVIL-AI-SYSTEM skipped scene repair for '{candidateScenePath}': {ex.Message}");
                }
            }
        }

        private static void RepairCandidateScene(
            string candidateScenePath,
            Dictionary<string, Dictionary<long, int>> legacyItemTypeMappings,
            Dictionary<string, Dictionary<long, LegacyBespokeAgentState>> legacyBespokeAgentMappings = null)
        {
            try
            {
                var scene = FindLoadedScene(candidateScenePath);
                var openedTemporarily = false;

                if (!scene.IsValid() || !scene.isLoaded)
                {
                    scene = EditorSceneManager.OpenScene(candidateScenePath, OpenSceneMode.Additive);
                    openedTemporarily = true;
                }

                legacyBespokeAgentMappings ??= new Dictionary<string, Dictionary<long, LegacyBespokeAgentState>>(StringComparer.OrdinalIgnoreCase);
                legacyBespokeAgentMappings.TryGetValue(candidateScenePath, out var legacyBespokeAgents);

                var changed = RepairModuleSceneObject(scene, legacyBespokeAgents);

                if (legacyItemTypeMappings.TryGetValue(candidateScenePath, out var legacyItemTypes)
                    && ApplyLegacyItemTypeKeys(scene, legacyItemTypes))
                {
                    changed = true;
                }

                if (changed)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }

                if (openedTemporarily)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
            catch (Exception ex)
            {

            }
        }

        private static bool RepairModuleSceneObject(Scene scene, Dictionary<long, LegacyBespokeAgentState> legacyBespokeAgents = null)
        {
            var changed = RepairSceneCivilData(scene, legacyBespokeAgents);
            var rootObjects = scene.GetRootGameObjects();
            GameObject moduleObject = null;

            for (var i = 0; i < rootObjects.Length; i++)
            {
                if (rootObjects[i].name == ModuleInitializer.SceneObjectName)
                {
                    moduleObject = rootObjects[i];
                    break;
                }

                if (rootObjects[i].name == LegacyModuleSceneObjectName)
                {
                    moduleObject = rootObjects[i];
                }
            }

            if (moduleObject == null)
            {
                moduleObject = new GameObject(ModuleInitializer.SceneObjectName);
                SceneManager.MoveGameObjectToScene(moduleObject, scene);
                changed = true;
            }
            else if (moduleObject.name != ModuleInitializer.SceneObjectName)
            {
                moduleObject.name = ModuleInitializer.SceneObjectName;
                changed = true;
            }

            var removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(moduleObject);
            if (removed > 0)
            {
                changed = true;
            }

            if (moduleObject.GetComponent<ModuleInitializer>() == null)
            {
                moduleObject.AddComponent<ModuleInitializer>();
                changed = true;
            }

            return changed;
        }

        private static bool RepairSceneCivilData(Scene scene, Dictionary<long, LegacyBespokeAgentState> legacyBespokeAgents = null)
        {
            var rootObjects = scene.GetRootGameObjects();
            var changed = RepairBespokeAgents(rootObjects, legacyBespokeAgents);

            if (RepairBuildings(rootObjects))
                changed = true;

            if (RepairPopulationRegions(rootObjects))
                changed = true;

            if (RepairLegacyItemInteractors(rootObjects))
                changed = true;

            return changed;
        }

        private static bool RepairBespokeAgents(Scene scene)
        {
            var rootObjects = scene.GetRootGameObjects();
            return RepairBespokeAgents(rootObjects);
        }

        private static bool RepairBespokeAgents(GameObject rootObject)
        {
            if (rootObject == null)
                return false;

            return RepairBespokeAgents(new[] { rootObject });
        }

        private static bool RepairBespokeAgents(GameObject[] rootObjects, Dictionary<long, LegacyBespokeAgentState> legacyBespokeAgents = null)
        {
            var buildings = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<BuildingService>(true));
            var buildingsByFileId = BuildComponentLookup(buildings);

            var houses = buildings
                .Where(building => building.GetCurrentType() == BUILDING_TYPE.HOUSE)
                .ToArray();

            var workplaces = buildings
                .Where(building => building.GetCurrentType() == BUILDING_TYPE.WORKPLACE)
                .ToArray();

            var bespokeAgents = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<BespokeAgent>(true));

            var changed = false;

            for (var i = 0; i < bespokeAgents.Length; i++)
            {
                LegacyBespokeAgentState legacyState = null;
                if (legacyBespokeAgents != null
                    && TryGetLocalFileId(bespokeAgents[i], out var bespokeAgentFileId))
                {
                    legacyBespokeAgents.TryGetValue(bespokeAgentFileId, out legacyState);
                }

                if (RepairBespokeAgent(bespokeAgents[i], houses, workplaces, legacyState, buildingsByFileId))
                {
                    changed = true;
                }
            }

            return changed;
        }

        private static bool RepairBuildings(GameObject[] rootObjects)
        {
            var changed = false;
            var buildings = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<BuildingService>(true));

            for (var i = 0; i < buildings.Length; i++)
            {
                var building = buildings[i];
                var data = GetSerializedField<IBuildingData>(building, "data");
                if (data == null)
                    continue;

                var suite = data.GetSuiteService();
                var agentPosition = data.GetAgentPositionService();
                var currentSuite = GetSerializedField<ISuiteService>(building, "suite");
                var currentAgentPosition = GetSerializedField<IAgentPositionService>(building, "agentPosition");

                var replacementData = TryCreateReplacementBuildingData(
                    data,
                    building.gameObject,
                    suite ?? currentSuite,
                    agentPosition ?? currentAgentPosition);

                if (replacementData != null)
                {
                    building.Setup(replacementData, building.gameObject);
                    EditorUtility.SetDirty(building);
                    changed = true;
                    continue;
                }

                if (!ReferenceEquals(currentSuite, suite) || !ReferenceEquals(currentAgentPosition, agentPosition))
                {
                    building.Setup(data, building.gameObject);
                    EditorUtility.SetDirty(building);
                    changed = true;
                }
            }

            return changed;
        }

        private static bool RepairPopulationRegions(GameObject[] rootObjects)
        {
            var changed = false;
            var populationRegions = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<PopulationRegionService>(true));
            var agents = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<AgentService>(true));
            var maxPopulationCalculator = new SpawnRandomStategy();

            for (var i = 0; i < populationRegions.Length; i++)
            {
                var populationRegion = populationRegions[i];
                var populationData = populationRegion.GetPopulationRegionData();
                if (populationData == null)
                    continue;

                var regionService = populationRegion.GetRegionService() as RegionService;
                if (regionService == null)
                {
                    regionService = populationRegion.GetComponent<RegionService>()
                        ?? populationRegion.GetComponentInChildren<RegionService>(true);

                    if (regionService != null)
                    {
                        populationRegion.Setup(regionService, populationData);
                        EditorUtility.SetDirty(populationRegion);
                        changed = true;
                    }
                }

                regionService = populationRegion.GetRegionService() as RegionService;
                if (regionService == null)
                    continue;

                if (RepairRegionService(regionService))
                    changed = true;

                var regionBuildings = regionService.GetBuildings() ?? Array.Empty<IBuildingService>();
                var regionAgents = agents
                    .Where(agent => agent != null && regionService.IsWithinRegion(agent.transform.position))
                    .Cast<IAgentService>()
                    .ToArray();

                var maxPopulation = maxPopulationCalculator.CalculateMaxPopulation(regionBuildings, regionService);
                var replacementPopulationData = CreatePopulationRegionDataCopy(
                    populationData,
                    maxPopulation,
                    regionBuildings,
                    regionAgents);

                if (replacementPopulationData != null)
                {
                    populationRegion.Setup(regionService, replacementPopulationData);
                    EditorUtility.SetDirty(populationRegion);
                    changed = true;
                }
            }

            return changed;
        }

        private static bool RepairRegionService(RegionService regionService)
        {
            var regionData = GetSerializedField<IRegionData>(regionService, "data");
            if (HasPersistedRegionColliderData(regionData))
                return false;

            var colliders = regionService.GetComponentsInChildren<Collider>(true)
                .Where(collider => collider != null)
                .ToList();

            if (colliders.Count == 0)
                return false;

            var replacementRegionData = new RegionData(colliders);
            CopyEntityId(regionData, replacementRegionData);
            regionService.SetData(replacementRegionData);
            EditorUtility.SetDirty(regionService);
            return true;
        }

        private static IBuildingData TryCreateReplacementBuildingData(
            IBuildingData data,
            GameObject buildingObject,
            ISuiteService suite,
            IAgentPositionService agentPosition)
        {
            if (data is WorkplaceData workplaceData)
            {
                if (workplaceData.GetSuiteService() != null && workplaceData.GetAgentPositionService() != null)
                    return null;

                var replacement = new WorkplaceData(
                    workplaceData.GetItems() ?? new List<Item>(),
                    workplaceData.GetRoute()?.ToList() ?? new List<IRouteAction>(),
                    workplaceData.GetZoneService());
                replacement.Setup(buildingObject, suite, agentPosition);
                return replacement;
            }

            if (data is HouseData houseData)
            {
                if (houseData.GetSuiteService() != null && houseData.GetAgentPositionService() != null)
                    return null;

                var replacement = new HouseData();
                replacement.Setup(buildingObject, suite, agentPosition);
                return replacement;
            }

            return null;
        }

        private static IPopulationRegionData CreatePopulationRegionDataCopy(
            IPopulationRegionData source,
            int maxPopulation,
            IBuildingService[] buildings,
            IAgentService[] agents)
        {
            var replacement = new PopulationRegionData(
                maxPopulation,
                source.GetCharacterPoolId(),
                source.GetSpawnStrategyId(),
                buildings?.ToList(),
                agents?.ToList());

            CopyEntityId(source, replacement);

            if (PopulationRegionMatches(source, replacement))
                return null;

            return replacement;
        }

        private static bool PopulationRegionMatches(IPopulationRegionData existing, IPopulationRegionData expected)
        {
            if (existing == null || expected == null)
                return existing == expected;

            return existing.MaxPopulation() == expected.MaxPopulation()
                && existing.GetCharacterPoolId() == expected.GetCharacterPoolId()
                && existing.GetSpawnStrategyId() == expected.GetSpawnStrategyId()
                && ReferenceListMatches(existing.GetBuildings(), expected.GetBuildings())
                && ReferenceListMatches(existing.GetAgents(), expected.GetAgents())
                && string.Equals(existing.GetId(), expected.GetId(), StringComparison.Ordinal);
        }

        private static void CopyEntityId(object source, object destination)
        {
            if (source == null || destination == null)
                return;

            var sourceField = FindField(source.GetType(), "id");
            var destinationField = FindField(destination.GetType(), "id");
            if (sourceField == null || destinationField == null)
                return;

            destinationField.SetValue(destination, sourceField.GetValue(source));
        }

        private static FieldInfo FindField(Type type, string fieldName)
        {
            while (type != null)
            {
                var field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field != null)
                    return field;

                type = type.BaseType;
            }

            return null;
        }

        private static bool HasPersistedRegionColliderData(IRegionData regionData)
        {
            var colliders = regionData?.GetColliders();
            return colliders != null && colliders.Any(collider => collider != null);
        }

        private static bool RepairLegacyItemInteractors(GameObject[] rootObjects)
        {
            var changed = false;
            var items = GetSceneRepairComponents(rootObjects, go => go.GetComponentsInChildren<Item>(true));

            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                if (item.interaction == null || item.interaction.Length == 0)
                    continue;

                if (item.interactors != null && item.interactors.Count > 0)
                    continue;

                item.interactors = item.interaction
                    .Where(interactor => interactor != null)
                    .ToList();

                EditorUtility.SetDirty(item);
                changed = true;
            }

            return changed;
        }

        private static T[] GetSceneRepairComponents<T>(GameObject[] rootObjects, Func<GameObject, T[]> selector) where T : Component
        {
            var components = new List<T>();

            for (var i = 0; i < rootObjects.Length; i++)
            {
                if (rootObjects[i] == null)
                    continue;

                var matches = selector(rootObjects[i]);
                for (var j = 0; j < matches.Length; j++)
                {
                    var match = matches[j];
                    if (match == null || EditorUtility.IsPersistent(match))
                        continue;

                    components.Add(match);
                }
            }

            return components.Distinct().ToArray();
        }

        private static bool RepairBespokeAgent(
            BespokeAgent bespokeAgent,
            BuildingService[] houses,
            BuildingService[] workplaces,
            LegacyBespokeAgentState legacyState,
            Dictionary<long, BuildingService> buildingsByFileId)
        {
            var changed = false;
            var data = bespokeAgent.GetData();

            if (data == null)
            {
                data = new BespokeAgentData();
                RestoreLegacyBespokeAgentData(data, legacyState, buildingsByFileId);
                bespokeAgent.Setup(data);
                changed = true;
            }

            if (RestoreLegacyBespokeAgentData(data, legacyState, buildingsByFileId))
                changed = true;

            if (data.GetBuildings(BUILDING_TYPE.HOUSE)?.FirstOrDefault() == null && houses.Length == 1)
            {
                data.SetHome(houses[0]);
                changed = true;
            }

            if (data.GetBuildings(BUILDING_TYPE.WORKPLACE)?.FirstOrDefault() == null && workplaces.Length == 1)
            {
                data.SetWorkplace(workplaces[0]);
                changed = true;
            }

            var agentService = bespokeAgent.GetComponent<AgentService>();
            if (agentService == null)
            {
                agentService = bespokeAgent.gameObject.AddComponent<AgentService>();
                changed = true;
            }

            if (RepairBespokeAgentWorkplace(data, agentService))
            {
                changed = true;
            }

            if (changed)
            {
                EditorUtility.SetDirty(bespokeAgent);
                EditorUtility.SetDirty(agentService);
            }

            return changed;
        }

        private static bool RepairBespokeAgentWorkplace(IBespokeAgentData data, AgentService agentService)
        {
            var workplace = data.GetBuildings(BUILDING_TYPE.WORKPLACE)?.FirstOrDefault();
            if (workplace == null)
                return false;

            var changed = false;
            var jobId = data.GetJob();
            var agentPositionService = workplace.GetAgentPositionService();
            if (agentPositionService == null)
                return changed;

            IAgentPosition position;
            try
            {
                position = agentPositionService.Get(jobId);
            }
            catch
            {
                return changed;
            }

            if (position == null)
                return changed;

            if (position.Add(agentService, false))
            {
                changed = true;
                EditorUtility.SetDirty(workplace);
            }

            return changed;
        }

        private static void RestoreItemTypeKeysInPrefabs(Dictionary<string, Dictionary<long, int>> legacyItemTypeMappings)
        {
            foreach (var entry in legacyItemTypeMappings)
            {
                if (!string.Equals(Path.GetExtension(entry.Key), ".prefab", StringComparison.OrdinalIgnoreCase))
                    continue;

                var prefabRoot = PrefabUtility.LoadPrefabContents(entry.Key);
                try
                {
                    if (ApplyLegacyItemTypeKeys(prefabRoot, entry.Value))
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefabRoot, entry.Key);
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }
        }

        private static void RestoreItemTypeKeysInSerializedScenes(Dictionary<string, Dictionary<long, int>> legacyItemTypeMappings)
        {
            foreach (var entry in legacyItemTypeMappings)
            {
                if (!string.Equals(Path.GetExtension(entry.Key), ".unity", StringComparison.OrdinalIgnoreCase))
                    continue;

                var scenePath = ToFileSystemPath(entry.Key);
                if (!File.Exists(scenePath))
                    continue;

                var text = File.ReadAllText(scenePath);
                var updated = ApplyLegacyItemTypeKeysToSerializedText(text, entry.Value);
                if (!string.Equals(text, updated, StringComparison.Ordinal))
                {
                    File.WriteAllText(scenePath, updated);
                }
            }
        }

        private static bool ApplyLegacyItemTypeKeys(Scene scene, Dictionary<long, int> legacyItemTypes)
        {
            var changed = false;
            var rootObjects = scene.GetRootGameObjects();

            for (var i = 0; i < rootObjects.Length; i++)
            {
                if (ApplyLegacyItemTypeKeys(rootObjects[i], legacyItemTypes))
                {
                    changed = true;
                }
            }

            return changed;
        }

        private static bool ApplyLegacyItemTypeKeys(GameObject rootObject, Dictionary<long, int> legacyItemTypes)
        {
            var changed = false;
            var items = rootObject.GetComponentsInChildren<Item>(true);

            for (var i = 0; i < items.Length; i++)
            {
                if (items[i].GetTypeKey().HasValue)
                    continue;

                if (TryRestoreItemTypeFromPrefabSource(items[i]))
                {
                    EditorUtility.SetDirty(items[i]);
                    changed = true;
                    continue;
                }

                if (!TryGetLocalFileId(items[i], out var localFileId))
                    continue;

                if (!legacyItemTypes.TryGetValue(localFileId, out var legacyTypeKey))
                    continue;

                items[i].SetTypeKey(legacyTypeKey);
                EditorUtility.SetDirty(items[i]);
                changed = true;
            }

            return changed;
        }

        private static Dictionary<long, LegacyBespokeAgentState> CaptureLegacyBespokeAgentMappingsForAsset(string assetPath)
        {
            var text = File.ReadAllText(assetPath);
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var result = new Dictionary<long, LegacyBespokeAgentState>();

            long? currentFileId = null;
            var inBespokeAgentBlock = false;
            long? currentDataRid = null;
            LegacyBespokeAgentState currentState = null;
            var inCurrentReference = false;
            var readingBuildingServices = false;

            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var trimmed = line.TrimStart();
                var indent = line.Length - trimmed.Length;

                if (trimmed.StartsWith("--- ", StringComparison.Ordinal))
                {
                    CommitCurrentState();
                    currentFileId = TryReadFileId(trimmed);
                    inBespokeAgentBlock = false;
                    currentDataRid = null;
                    inCurrentReference = false;
                    readingBuildingServices = false;
                    continue;
                }

                if (!inBespokeAgentBlock)
                {
                    if (trimmed == $"m_Script: {{fileID: 11500000, guid: {BespokeAgentScriptGuid}, type: 3}}")
                        inBespokeAgentBlock = true;

                    continue;
                }

                if (!currentDataRid.HasValue)
                {
                    if (indent == 4 && trimmed.StartsWith("rid:", StringComparison.Ordinal))
                        currentDataRid = TryReadLongValue(trimmed.Substring("rid:".Length).Trim());

                    continue;
                }

                if (indent == 4 && trimmed.StartsWith("- rid:", StringComparison.Ordinal))
                {
                    CommitCurrentState();

                    var referenceRid = TryReadLongValue(trimmed.Substring("- rid:".Length).Trim());
                    inCurrentReference = currentFileId.HasValue && referenceRid.HasValue && referenceRid.Value == currentDataRid.Value;
                    readingBuildingServices = false;
                    currentState = inCurrentReference ? new LegacyBespokeAgentState(currentFileId.Value) : null;
                    continue;
                }

                if (!inCurrentReference || currentState == null)
                    continue;

                if (indent == 8 && trimmed == "buildingServices:")
                {
                    readingBuildingServices = true;
                    continue;
                }

                if (readingBuildingServices && indent == 8 && trimmed.StartsWith("- {fileID:", StringComparison.Ordinal))
                {
                    var buildingFileId = TryReadInlineFileId(trimmed);
                    if (buildingFileId.HasValue)
                        currentState.AddBuilding(buildingFileId.Value);

                    continue;
                }

                if (indent == 8 && trimmed.StartsWith("jobId:", StringComparison.Ordinal))
                {
                    currentState.JobId = ReadIntValue(trimmed.Substring("jobId:".Length).Trim(), null);
                    readingBuildingServices = false;
                    continue;
                }

                if (readingBuildingServices && indent <= 8 && !trimmed.StartsWith("- {fileID:", StringComparison.Ordinal))
                    readingBuildingServices = false;
            }

            CommitCurrentState();
            return result;

            void CommitCurrentState()
            {
                if (currentState != null)
                    result[currentState.BespokeAgentFileId] = currentState;

                currentState = null;
                inCurrentReference = false;
                readingBuildingServices = false;
            }
        }

        private static bool RestoreLegacyBespokeAgentData(
            IBespokeAgentData data,
            LegacyBespokeAgentState legacyState,
            Dictionary<long, BuildingService> buildingsByFileId)
        {
            if (data == null || legacyState == null || buildingsByFileId == null)
                return false;

            var changed = false;
            if (legacyState.HomeBuildingFileId.HasValue
                && buildingsByFileId.TryGetValue(legacyState.HomeBuildingFileId.Value, out var home)
                && home != null
                && !ReferenceEquals(data.GetBuildings(BUILDING_TYPE.HOUSE)?.FirstOrDefault(), home))
            {
                data.SetHome(home);
                changed = true;
            }

            if (legacyState.WorkplaceBuildingFileId.HasValue
                && buildingsByFileId.TryGetValue(legacyState.WorkplaceBuildingFileId.Value, out var workplace)
                && workplace != null
                && !ReferenceEquals(data.GetBuildings(BUILDING_TYPE.WORKPLACE)?.FirstOrDefault(), workplace))
            {
                data.SetWorkplace(workplace);
                changed = true;
            }

            if (legacyState.JobId.HasValue && data.GetJob() != legacyState.JobId.Value)
            {
                data.SetJob(legacyState.JobId.Value);
                changed = true;
            }

            return changed;
        }

        private static void SetPopulationRegionMax(IPopulationRegionData populationData, int value)
        {
            if (populationData == null)
                return;

            var field = populationData.GetType().GetField("maxPopulation", BindingFlags.Instance | BindingFlags.NonPublic);
            field?.SetValue(populationData, value);
        }

        private static bool ReferenceListMatches<T>(IReadOnlyList<T> existing, IReadOnlyList<T> expected) where T : class
        {
            if (existing == null || expected == null)
                return existing == expected;

            if (existing.Count != expected.Count)
                return false;

            for (var i = 0; i < existing.Count; i++)
            {
                if (!ReferenceEquals(existing[i], expected[i]))
                    return false;
            }

            return true;
        }

        private static T GetSerializedField<T>(object source, string fieldName) where T : class
        {
            if (source == null)
                return null;

            var field = source.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(source) as T;
        }

        private static string ApplyLegacyItemTypeKeysToSerializedText(string text, Dictionary<long, int> legacyItemTypes)
        {
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            long? currentFileId = null;
            var inItemBlock = false;
            var sawTypeKey = false;
            long? legacyTypeRid = null;
            long? currentReferenceRid = null;
            var currentReferenceIsNullableValue = false;
            int? currentReferenceValueLine = null;
            int? currentReferenceHasValueLine = null;

            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var trimmed = line.TrimStart();
                var indent = line.Length - trimmed.Length;

                if (trimmed.StartsWith("--- ", StringComparison.Ordinal))
                {
                    currentFileId = TryReadFileId(trimmed);
                    inItemBlock = false;
                    sawTypeKey = false;
                    legacyTypeRid = null;
                    currentReferenceRid = null;
                    currentReferenceIsNullableValue = false;
                    currentReferenceValueLine = null;
                    currentReferenceHasValueLine = null;
                    continue;
                }

                if (!inItemBlock)
                {
                    if (trimmed == $"m_Script: {{fileID: 11500000, guid: {ItemScriptGuid}, type: 3}}")
                    {
                        inItemBlock = true;
                    }

                    continue;
                }

                if (!sawTypeKey && indent == 2 && trimmed.StartsWith("typeKey:", StringComparison.Ordinal))
                {
                    sawTypeKey = true;
                    continue;
                }

                if (sawTypeKey && !legacyTypeRid.HasValue && indent == 4 && trimmed.StartsWith("rid:", StringComparison.Ordinal))
                {
                    legacyTypeRid = TryReadLongValue(trimmed.Substring("rid:".Length).Trim());
                    continue;
                }

                if (indent == 4 && trimmed.StartsWith("- rid:", StringComparison.Ordinal))
                {
                    CommitReferenceValue();
                    currentReferenceRid = TryReadLongValue(trimmed.Substring("- rid:".Length).Trim());
                    currentReferenceIsNullableValue = false;
                    continue;
                }

                if (currentReferenceRid.HasValue && trimmed.Contains("type: {class: NullableValueInt", StringComparison.Ordinal))
                {
                    currentReferenceIsNullableValue = true;
                    continue;
                }

                if (!currentReferenceIsNullableValue)
                    continue;

                if (!currentReferenceValueLine.HasValue && indent == 8 && trimmed.StartsWith("value:", StringComparison.Ordinal))
                {
                    currentReferenceValueLine = i;
                    continue;
                }

                if (!currentReferenceHasValueLine.HasValue && indent == 8 && trimmed.StartsWith("hasValue:", StringComparison.Ordinal))
                {
                    currentReferenceHasValueLine = i;
                    CommitReferenceValue();
                }
            }

            CommitReferenceValue();
            return string.Join("\n", lines);

            void CommitReferenceValue()
            {
                if (!currentFileId.HasValue
                    || !legacyTypeRid.HasValue
                    || !currentReferenceRid.HasValue
                    || legacyTypeRid.Value != currentReferenceRid.Value
                    || !legacyItemTypes.TryGetValue(currentFileId.Value, out var legacyTypeKey)
                    || !currentReferenceValueLine.HasValue
                    || !currentReferenceHasValueLine.HasValue)
                {
                    currentReferenceRid = null;
                    currentReferenceIsNullableValue = false;
                    currentReferenceValueLine = null;
                    currentReferenceHasValueLine = null;
                    return;
                }

                var valueIndent = lines[currentReferenceValueLine.Value].Length - lines[currentReferenceValueLine.Value].TrimStart().Length;
                var hasValueIndent = lines[currentReferenceHasValueLine.Value].Length - lines[currentReferenceHasValueLine.Value].TrimStart().Length;
                lines[currentReferenceValueLine.Value] = new string(' ', valueIndent) + "value: " + legacyTypeKey.ToString(CultureInfo.InvariantCulture);
                lines[currentReferenceHasValueLine.Value] = new string(' ', hasValueIndent) + "hasValue: 1";

                currentReferenceRid = null;
                currentReferenceIsNullableValue = false;
                currentReferenceValueLine = null;
                currentReferenceHasValueLine = null;
            }
        }

        private static bool TryRestoreItemTypeFromPrefabSource(Item item)
        {
            var sourceItem = PrefabUtility.GetCorrespondingObjectFromSource(item);
            if (sourceItem == null)
                return false;

            var sourceTypeKey = sourceItem.GetTypeKey();
            if (!sourceTypeKey.HasValue)
                return false;

            item.SetTypeKey(sourceTypeKey.Value);
            return true;
        }

        private static void MigrateLegacySettingsToModuleSettings()
        {
            var legacySettingsAssetPath = Path.Combine(CanonicalResourcesPath, LegacySettingsRelativePath);
            if (!File.Exists(legacySettingsAssetPath))
            {
                return;
            }

            var legacyText = File.ReadAllText(legacySettingsAssetPath);
            if (!legacyText.Contains("navMode:"))
            {
                return;
            }

            var moduleSettingsAssetPath = Path.Combine(CanonicalResourcesPath, ModuleSettingsRelativePath);
            var moduleSettings = AssetDatabase.LoadAssetAtPath<CivilAIModuleSettings>(moduleSettingsAssetPath);
            if (moduleSettings == null)
            {
                var settingsDirectory = Path.GetDirectoryName(moduleSettingsAssetPath)?.Replace('\\', '/');
                if (!string.IsNullOrEmpty(settingsDirectory))
                {
                    EnsureDirectory(settingsDirectory);
                }

                moduleSettings = CivilAIModuleSettings.CreateDefault();
                AssetDatabase.CreateAsset(moduleSettings, moduleSettingsAssetPath);
            }

            moduleSettings.navMode = (NAV_MODE)ReadIntValue(legacyText, "navMode", (int)moduleSettings.navMode);
            moduleSettings.speed = ReadFloatValue(legacyText, "speed", moduleSettings.speed);
            moduleSettings.speedOffset = ReadFloatValue(legacyText, "speedOffset", moduleSettings.speedOffset);
            moduleSettings.acceleration = ReadFloatValue(legacyText, "acceleration", moduleSettings.acceleration);
            moduleSettings.angularSpeed = ReadFloatValue(legacyText, "angularSpeed", moduleSettings.angularSpeed);
            moduleSettings.stoppingDistance = ReadFloatValue(legacyText, "stoppingDistance", moduleSettings.stoppingDistance);
            moduleSettings.needSystemEnabled = ReadBoolValue(legacyText, "needSystemEnabled", moduleSettings.needSystemEnabled);
            moduleSettings.maxBatchSize = ReadIntValue(legacyText, "maxBatchSize", moduleSettings.maxBatchSize);
            moduleSettings.groupingTickRate = ReadFloatValue(legacyText, "groupingTickRate", moduleSettings.groupingTickRate);
            moduleSettings.tickRate = ReadFloatValue(legacyText, "tickRate", moduleSettings.tickRate);
            moduleSettings.cullingTickRate = ReadFloatValue(legacyText, "cullingTickRate", moduleSettings.cullingTickRate);
            moduleSettings.needSystemTickRate = ReadFloatValue(legacyText, "needSystemTickRate", moduleSettings.needSystemTickRate);
            moduleSettings.npcGroupingDistance = ReadFloatArray(legacyText, "npcGroupingDistance", moduleSettings.npcGroupingDistance);
            EditorUtility.SetDirty(moduleSettings);
        }

        // Runs with or without legacy settings: a settings asset created by an older release
        // holds the short collection name, and nothing else in the migration would clear it.
        private static void NormalizeModuleSettingsActionTypeCollection()
        {
            var moduleSettingsAssetPath = Path.Combine(CanonicalResourcesPath, ModuleSettingsRelativePath);
            var moduleSettings = AssetDatabase.LoadAssetAtPath<CivilAIModuleSettings>(moduleSettingsAssetPath);
            if (moduleSettings == null)
                return;

            var normalized = V0130SettingsMarkers.NormalizeActionTypeCollectionPath(moduleSettings.actionTypeCollectionRepository);
            if (string.Equals(normalized, moduleSettings.actionTypeCollectionRepository, StringComparison.Ordinal))
                return;

            moduleSettings.actionTypeCollectionRepository = normalized;
            EditorUtility.SetDirty(moduleSettings);
        }

        /// <summary>
        /// Whether any prefab still holds pre-0.13.0 item type data. Only prefabs that actually
        /// carry an Item can, so the YAML parse never runs against the rest of the project.
        /// </summary>
        private static bool ContainsLegacyItemTypeDataInPrefabs()
        {
            foreach (var assetPath in GetPrefabPathsWithItem())
            {
                if (CaptureLegacyItemTypeMappingsForAsset(ToFileSystemPath(assetPath)).Count > 0)
                    return true;
            }

            return false;
        }

        private static Dictionary<string, Dictionary<long, int>> CaptureLegacyItemTypeMappingsInPrefabs(
            Func<string, bool> shouldProcessAssetPath = null)
        {
            var result = new Dictionary<string, Dictionary<long, int>>(StringComparer.OrdinalIgnoreCase);

            foreach (var assetPath in GetPrefabPathsWithItem())
            {
                var normalizedAssetPath = NormalizeAssetPath(assetPath);
                if (shouldProcessAssetPath != null && !shouldProcessAssetPath(normalizedAssetPath))
                    continue;

                var mapping = CaptureLegacyItemTypeMappingsForAsset(ToFileSystemPath(normalizedAssetPath));
                if (mapping.Count == 0)
                    continue;

                result[normalizedAssetPath] = mapping;
            }

            return result;
        }

        private static Dictionary<long, int> CaptureLegacyItemTypeMappingsForAsset(string assetPath)
        {
            var text = File.ReadAllText(assetPath);
            var result = new Dictionary<long, int>();

            // Splitting the whole file is the expensive part, so pay it only when there is an
            // Item block to find. Callers reaching here through the dependency index will
            // almost always pass; scene repair calls in blind.
            if (text.IndexOf(ItemScriptGuid, StringComparison.Ordinal) < 0)
                return result;

            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            long? currentFileId = null;
            var inItemBlock = false;
            int? legacyType = null;
            var sawTypeKey = false;
            long? legacyTypeRid = null;
            long? currentReferenceRid = null;
            var currentReferenceIsNullableValue = false;
            int? currentReferenceValue = null;
            bool? currentReferenceHasValue = null;
            var referencedTypeValues = new Dictionary<long, int?>();

            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var trimmed = line.TrimStart();
                var indent = line.Length - trimmed.Length;

                if (trimmed.StartsWith("--- ", StringComparison.Ordinal))
                {
                    CommitLegacyItemType();
                    currentFileId = TryReadFileId(trimmed);
                    inItemBlock = false;
                    continue;
                }

                if (!inItemBlock)
                {
                    if (trimmed == $"m_Script: {{fileID: 11500000, guid: {ItemScriptGuid}, type: 3}}")
                    {
                        inItemBlock = true;
                    }

                    continue;
                }

                if (!legacyType.HasValue && indent == 2 && trimmed.StartsWith("type:", StringComparison.Ordinal))
                {
                    legacyType = ReadIntValue(trimmed.Substring("type:".Length).Trim(), null);
                    continue;
                }

                if (!sawTypeKey && indent == 2 && trimmed.StartsWith("typeKey:", StringComparison.Ordinal))
                {
                    sawTypeKey = true;
                    continue;
                }

                if (sawTypeKey && !legacyTypeRid.HasValue && indent == 4 && trimmed.StartsWith("rid:", StringComparison.Ordinal))
                {
                    legacyTypeRid = TryReadLongValue(trimmed.Substring("rid:".Length).Trim());
                    continue;
                }

                if (indent == 4 && trimmed.StartsWith("- rid:", StringComparison.Ordinal))
                {
                    CommitReferenceValue();
                    currentReferenceRid = TryReadLongValue(trimmed.Substring("- rid:".Length).Trim());
                    currentReferenceIsNullableValue = false;
                    continue;
                }

                if (currentReferenceRid.HasValue && trimmed.Contains("type: {class: NullableValueInt", StringComparison.Ordinal))
                {
                    currentReferenceIsNullableValue = true;
                    continue;
                }

                if (!currentReferenceIsNullableValue)
                    continue;

                if (!currentReferenceValue.HasValue && indent == 8 && trimmed.StartsWith("value:", StringComparison.Ordinal))
                {
                    currentReferenceValue = ReadIntValue(trimmed.Substring("value:".Length).Trim(), null);
                    continue;
                }

                if (!currentReferenceHasValue.HasValue && indent == 8 && trimmed.StartsWith("hasValue:", StringComparison.Ordinal))
                {
                    currentReferenceHasValue = ReadIntValue(trimmed.Substring("hasValue:".Length).Trim(), null) == 1;
                    CommitReferenceValue();
                }
            }

            CommitReferenceValue();
            CommitLegacyItemType();
            return result;

            void CommitLegacyItemType()
            {
                if (currentFileId.HasValue && sawTypeKey)
                {
                    int? resolvedLegacyType = null;

                    if (legacyTypeRid.HasValue
                        && referencedTypeValues.TryGetValue(legacyTypeRid.Value, out var referencedTypeValue))
                    {
                        resolvedLegacyType = referencedTypeValue;
                    }

                    if (!resolvedLegacyType.HasValue)
                    {
                        resolvedLegacyType = legacyType;
                    }

                    if (resolvedLegacyType.HasValue)
                    {
                        result[currentFileId.Value] = resolvedLegacyType.Value;
                    }
                }

                legacyType = null;
                sawTypeKey = false;
                legacyTypeRid = null;
                currentReferenceRid = null;
                currentReferenceIsNullableValue = false;
                currentReferenceValue = null;
                currentReferenceHasValue = null;
                referencedTypeValues.Clear();
            }

            void CommitReferenceValue()
            {
                if (currentReferenceRid.HasValue && currentReferenceIsNullableValue)
                {
                    referencedTypeValues[currentReferenceRid.Value] = currentReferenceHasValue == true
                        ? currentReferenceValue
                        : null;
                }

                currentReferenceRid = null;
                currentReferenceIsNullableValue = false;
                currentReferenceValue = null;
                currentReferenceHasValue = null;
            }
        }

        private static long? TryReadLongValue(string valueText)
        {
            return long.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : null;
        }

        private sealed class LegacyBespokeAgentState
        {
            private readonly List<long> buildingFileIds = new List<long>(2);

            public LegacyBespokeAgentState(long bespokeAgentFileId)
            {
                BespokeAgentFileId = bespokeAgentFileId;
            }

            public long BespokeAgentFileId { get; }

            public int? JobId { get; set; }

            public long? HomeBuildingFileId => buildingFileIds.Count > 0 ? buildingFileIds[0] : null;

            public long? WorkplaceBuildingFileId => buildingFileIds.Count > 1 ? buildingFileIds[1] : null;

            public void AddBuilding(long buildingFileId)
            {
                if (buildingFileIds.Count < 2)
                    buildingFileIds.Add(buildingFileId);
            }
        }

        private static bool ContainsLegacySerializedRemapData(string rootPath, string[] extensions, Func<string, bool> shouldProcessText = null)
        {
            if (!Directory.Exists(rootPath))
                return false;

            foreach (var assetPath in GetSerializedAssetPaths(rootPath, extensions))
            {
                var text = File.ReadAllText(assetPath);
                if (shouldProcessText != null && !shouldProcessText(text))
                    continue;

                if (V0130SerializedRemap.NeedsRemap(text))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Whether any prefab still needs the BespokeAgent repair.
        ///
        /// The candidate set comes from the dependency index, not a project sweep, so only
        /// prefabs that genuinely carry a BespokeAgent get loaded. RepairBespokeAgents mutating
        /// the loaded copy to answer a yes/no question is a known smell - it is tolerable only
        /// because the set reaching it is now this narrow, and the copy is discarded unsaved.
        /// </summary>
        private static bool ContainsPrefabRepairCandidatesNeedingRepair()
        {
            foreach (var assetPath in GetPrefabPathsWithBespokeAgent())
            {
                var prefabAssetPath = NormalizeAssetPath(assetPath);
                var prefabRoot = PrefabUtility.LoadPrefabContents(prefabAssetPath);

                try
                {
                    if (RepairBespokeAgents(prefabRoot))
                    {
                        return true;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                }
            }

            return false;
        }

        private static bool HasLegacyManagedReferenceMarker(string text)
        {
            return text.IndexOf("ns: AISystem.", StringComparison.Ordinal) >= 0
                || text.IndexOf("BardTreeLtd.CivilAI AISystem.", StringComparison.Ordinal) >= 0
                || text.IndexOf("BardTreeLtd.Shared.Utils.Base.Unity, asm: BardTreeLtd.CivilAI", StringComparison.Ordinal) >= 0
                || text.IndexOf("BardTreeLtd.CivilAI BardTreeLtd.Shared.", StringComparison.Ordinal) >= 0;
        }

        private static bool IsCivilOwnedNonSceneSerializedAssetText(string text)
        {
            return V0130SerializedRemap.NeedsRemap(text)
                || HasCivilSemanticCandidateMarker(text)
                || V0130SettingsMarkers.ContainsLegacySettingsMarker(text)
                || text.IndexOf("navMode:", StringComparison.Ordinal) >= 0;
        }

        private static bool HasCivilSemanticCandidateMarker(string text)
        {
            return text.IndexOf(ItemScriptGuid, StringComparison.Ordinal) >= 0
                || text.IndexOf(BespokeAgentScriptGuid, StringComparison.Ordinal) >= 0
                || text.IndexOf(BuildingServiceScriptGuid, StringComparison.Ordinal) >= 0
                || text.IndexOf(AgentServiceScriptGuid, StringComparison.Ordinal) >= 0
                || text.IndexOf(ModuleInitializerScriptGuid, StringComparison.Ordinal) >= 0
                || text.IndexOf(ModuleInitializer.SceneObjectName, StringComparison.Ordinal) >= 0
                || text.IndexOf(LegacyModuleSceneObjectName, StringComparison.Ordinal) >= 0
                // Deliberately no test for "BardTreeLtd.CivilAiSystem": that is the namespace
                // assets are migrated *to*, so matching it kept every already-migrated asset
                // permanently in the candidate set. The legacy spellings are covered below.
                || HasLegacyManagedReferenceMarker(text);
        }

        // ---------------------------------------------------------------------------------
        // Type-driven candidate discovery.
        //
        // The two GUID sets at the top of this file behave very differently, and the split
        // decides how each check has to work:
        //
        //   ScriptGuidRemap keys are dangling - no .meta owns them any more, so the assets
        //   holding them are missing-script references that Unity's type and dependency
        //   indexes cannot see. Finding those has to stay a text sweep.
        //
        //   ItemScriptGuid and its siblings are live - they resolve to real MonoScripts, so
        //   the assets carrying those components can be found through the import-time
        //   dependency table instead of by reading and parsing every serialized file in the
        //   project.
        //
        // Only the second kind is used below, which is why these helpers never touch the
        // filesystem.
        // ---------------------------------------------------------------------------------

        /// <summary>
        /// The assets matching <paramref name="typeFilter"/> that directly carry the component
        /// declared by <paramref name="scriptGuid"/>.
        ///
        /// Dependencies are read non-recursively on purpose. A direct MonoScript dependency
        /// means the component sits on the asset itself, which is the question being asked, and
        /// it keeps the result set identical to the text scan this replaced - that scan also
        /// only saw components serialized into the asset, not ones inherited from a base prefab.
        /// </summary>
        private static string[] GetAssetPathsWithComponent(string scriptGuid, string typeFilter)
        {
            var scriptPath = AssetDatabase.GUIDToAssetPath(scriptGuid);
            if (string.IsNullOrEmpty(scriptPath))
                return Array.Empty<string>();

            var matches = new List<string>();
            var guids = AssetDatabase.FindAssets(typeFilter);

            for (var i = 0; i < guids.Length; i++)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(assetPath))
                    continue;

                var dependencies = AssetDatabase.GetDependencies(assetPath, false);
                for (var j = 0; j < dependencies.Length; j++)
                {
                    if (string.Equals(dependencies[j], scriptPath, StringComparison.OrdinalIgnoreCase))
                    {
                        matches.Add(assetPath);
                        break;
                    }
                }
            }

            return matches.ToArray();
        }

        /// <summary>Prefabs carrying an Item, the only ones that can hold legacy item type data.</summary>
        private static string[] GetPrefabPathsWithItem()
        {
            return GetAssetPathsWithComponent(ItemScriptGuid, "t:Prefab");
        }

        /// <summary>
        /// Prefabs carrying a BespokeAgent. Holding one is a strict precondition for
        /// <see cref="RepairBespokeAgents(GameObject[], Dictionary{long, LegacyBespokeAgentState})"/>
        /// to report a change, so narrowing to these cannot produce a false negative.
        /// </summary>
        private static string[] GetPrefabPathsWithBespokeAgent()
        {
            return GetAssetPathsWithComponent(BespokeAgentScriptGuid, "t:Prefab");
        }

        private static IEnumerable<string> GetSerializedAssetPaths(string rootPath, string[] extensions)
        {
            if (!Directory.Exists(rootPath))
                yield break;

            // Enumerate lazily rather than materialising every file in the project: callers
            // return on the first hit, and this lets the walk stop there too.
            foreach (var assetPath in Directory.EnumerateFiles(rootPath, "*.*", SearchOption.AllDirectories))
            {
                if (HasSupportedExtension(assetPath, extensions))
                {
                    yield return assetPath;
                }
            }
        }

        private static bool HasSupportedExtension(string assetPath, string[] extensions)
        {
            var extension = Path.GetExtension(assetPath);
            for (var i = 0; i < extensions.Length; i++)
            {
                if (string.Equals(extension, extensions[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private static Scene FindLoadedScene(string assetPath)
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (string.Equals(scene.path, assetPath, StringComparison.OrdinalIgnoreCase))
                    return scene;
            }

            return default;
        }

        private static bool TryGetLocalFileId(UnityEngine.Object obj, out long localFileId)
        {
            if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out _, out localFileId))
                return true;

            var globalObjectId = GlobalObjectId.GetGlobalObjectIdSlow(obj);
            if (globalObjectId.targetObjectId == 0)
            {
                localFileId = 0;
                return false;
            }

            if (globalObjectId.targetObjectId > long.MaxValue)
            {
                localFileId = 0;
                return false;
            }

            localFileId = (long)globalObjectId.targetObjectId;
            return true;
        }

        private static Dictionary<long, T> BuildComponentLookup<T>(IEnumerable<T> components) where T : UnityEngine.Object
        {
            var result = new Dictionary<long, T>();

            foreach (var component in components)
            {
                if (component == null || !TryGetLocalFileId(component, out var localFileId))
                    continue;

                result[localFileId] = component;
            }

            return result;
        }

        private static long? TryReadInlineFileId(string text)
        {
            const string marker = "fileID:";
            var markerIndex = text.IndexOf(marker, StringComparison.Ordinal);
            if (markerIndex < 0)
                return null;

            var valueStart = markerIndex + marker.Length;
            var valueEnd = text.IndexOf('}', valueStart);
            var valueText = valueEnd >= 0
                ? text.Substring(valueStart, valueEnd - valueStart)
                : text.Substring(valueStart);

            return TryReadLongValue(valueText.Trim());
        }

        private static long? TryReadFileId(string headerLine)
        {
            const string marker = "&";
            var markerIndex = headerLine.LastIndexOf(marker, StringComparison.Ordinal);
            if (markerIndex < 0)
                return null;

            var valueText = headerLine.Substring(markerIndex + 1).Trim();
            return long.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                ? value
                : null;
        }

        private static int? ReadIntValue(string valueText, int? fallback)
        {
            return int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : fallback;
        }

        private static string NormalizeAssetPath(string assetPath)
        {
            var normalized = assetPath.Replace('\\', '/');
            var dataPath = Application.dataPath.Replace('\\', '/');
            return normalized.StartsWith(dataPath, StringComparison.OrdinalIgnoreCase)
                ? "Assets" + normalized.Substring(dataPath.Length)
                : normalized;
        }

        private static string ToFileSystemPath(string assetPath)
        {
            var normalized = assetPath.Replace('\\', '/');
            if (normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? string.Empty, normalized).Replace('\\', '/');
            }

            return normalized;
        }

        private static int ReadIntValue(string text, string key, int fallback)
        {
            var value = V0130SettingsMarkers.ReadScalarValue(text, key);
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;
        }

        private static float ReadFloatValue(string text, string key, float fallback)
        {
            var value = V0130SettingsMarkers.ReadScalarValue(text, key);
            return float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;
        }

        private static bool ReadBoolValue(string text, string key, bool fallback)
        {
            var value = V0130SettingsMarkers.ReadScalarValue(text, key);
            return value switch
            {
                "1" => true,
                "0" => false,
                _ => fallback,
            };
        }

        private static float[] ReadFloatArray(string text, string key, float[] fallback)
        {
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (var i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].TrimStart();
                if (!trimmed.StartsWith(key + ":", StringComparison.Ordinal))
                {
                    continue;
                }

                var values = new List<float>();
                for (var j = i + 1; j < lines.Length; j++)
                {
                    var arrayLine = lines[j].TrimStart();
                    if (!arrayLine.StartsWith("- ", StringComparison.Ordinal))
                    {
                        break;
                    }

                    var valueText = arrayLine.Substring(2).Trim();
                    if (float.TryParse(valueText, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsed))
                    {
                        values.Add(parsed);
                    }
                }

                return values.Count > 0 ? values.ToArray() : fallback;
            }

            return fallback;
        }

        private static void EnsureDirectory(string assetPath)
        {
            if (!AssetDatabase.IsValidFolder(assetPath))
            {
                var parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
                var folder = Path.GetFileName(assetPath);
                if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(folder))
                    AssetDatabase.CreateFolder(parent, folder);
            }
        }

        private static void MoveDirectoryContents(string source, string destination)
        {
            foreach (var directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
            {
                var relative = directory.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var targetDir = Path.Combine(destination, relative);
                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);
            }

            foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                var relative = file.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var target = Path.Combine(destination, relative);
                var targetDir = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(targetDir) && !Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                FileUtil.ReplaceFile(file, target);
            }
        }
    }
}
#endif

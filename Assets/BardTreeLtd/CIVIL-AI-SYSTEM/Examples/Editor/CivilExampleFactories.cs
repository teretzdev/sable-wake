#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Demo;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Utils.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    /// <summary>
    /// Scene-object factories for the example scene wizard. Buildings, agents,
    /// items and regions are assembled exactly the way the shipped inspectors do it
    /// (BuildingInspector.CreateData, TemplatesAndActionsMernu, POIWidget).
    /// </summary>
    public static class CivilExampleFactories
    {
        public const string AgentPrefabPath = "Assets/BardTreeLtd/Resources/CIVIL-AI-SYSTEM/System/Objects/Agent.prefab";

        const int NotWalkableArea = 1;

        #region Jobs

        public static string[] GetJobNames()
        {
            return GetJobNames(SettingsLoader.GetModuleSettings().GetWorkBehaviourRepository());
        }

        /// <summary>
        /// Job names from a named work repository rather than whichever one Module Settings
        /// happens to point at, so a scene authored for one repository resolves its roles
        /// against that repository even while the project is set to another.
        /// </summary>
        public static string[] GetJobNames(string workRepository)
        {
            var address = $"{SettingsLoader.GetBehaviourTreeLocation()}/Work/{workRepository}/JobList";
            IBehaviourNodeRepository jobList = Resources.Load<JobList>(address);

            if (jobList == null)
                throw new InvalidOperationException($"JobList not found at Resources path '{address}'. Check the work behaviour repository name '{workRepository}'.");

            return jobList.GetNames();
        }

        public static int ResolveJobIndex(string jobName)
        {
            return ResolveJobIndex(SettingsLoader.GetModuleSettings().GetWorkBehaviourRepository(), jobName);
        }

        /// <summary>
        /// Looks a job up by name in the given repository's JobList and returns its position.
        /// </summary>
        /// <remarks>
        /// Kept for callers that only need the index -- the id from <see cref="ResolveJobRole"/>
        /// is what a role should actually be authored with.
        /// </remarks>
        public static int ResolveJobIndex(string workRepository, string jobName)
        {
            return ResolveJobRole(workRepository, jobName).Index;
        }

        public static JobRoleOption ResolveJobRole(string jobName)
        {
            return ResolveJobRole(SettingsLoader.GetModuleSettings().GetWorkBehaviourRepository(), jobName);
        }

        /// <summary>
        /// Looks a job up by name and returns its id along with its position, so a generated
        /// scene stores the id and keeps the index only as the fallback older readers use.
        /// </summary>
        public static JobRoleOption ResolveJobRole(string workRepository, string jobName)
        {
            var options = JobRoleResolver.GetWorkOptions(workRepository);

            if (options == null)
                throw new InvalidOperationException($"JobList not found for work behaviour repository '{workRepository}'.");

            foreach (var option in options)
            {
                if (option.Name == jobName)
                    return option;
            }

            throw new InvalidOperationException($"Job '{jobName}' not found in the '{workRepository}' JobList. Available jobs: {string.Join(", ", JobRoleResolver.GetOptionNames(options))}");
        }

        #endregion

        #region Buildings

        public static BuildingService CreateHouse(string name, Vector3 position, int spaces = 1, Material material = null)
        {
            var service = CreateBuildingShell(name, position, material);

            var data = new HouseData();
            data.Setup(
                service.gameObject,
                new SuiteService(new SuiteData()),
                new AgentPositionService(new IAgentPosition[]
                {
                    new AgentPosition(new HousePositionRequirement(), new HousePosition(), spaces, null, service)
                }));

            service.Setup(data, service.gameObject);
            EditorUtility.SetDirty(service);
            return service;
        }

        public static BuildingService CreateWorkplace(string name, Vector3 position, string jobName, int spaces = 1, Material material = null, params Item[] items)
        {
            var role = ResolveJobRole(jobName);
            return CreateWorkplaceByRole(name, position, role.Index, role.Id, spaces, material, null, items);
        }

        /// <summary>
        /// Creates a workplace holding one work role, and which optionally follows a set of
        /// routes. The role is passed in already resolved -- see <see cref="ResolveJobRole"/> --
        /// so a scene can be authored against any repository its
        /// ExampleBehaviourRepositoryOverride will select at runtime, rather than against
        /// whichever one Module Settings happens to point at.
        /// </summary>
        /// <param name="roleId">
        /// The job's id. Null falls back to writing the index alone, which is what a caller
        /// with nothing but a number can honestly claim.
        /// </param>
        public static BuildingService CreateWorkplaceByRole(string name, Vector3 position, int role, string roleId = null, int spaces = 1, Material material = null, IEnumerable<IRouteAction> routes = null, params Item[] items)
        {
            var service = CreateBuildingShell(name, position, material);

            var workPosition = new WorkplacePosition();

            if (string.IsNullOrEmpty(roleId))
                workPosition.SetRole(role);
            else
                workPosition.SetRoleId(roleId, role);

            var data = new WorkplaceData(
                items != null ? items.Where(item => item != null).ToList() : new List<Item>(),
                routes != null ? routes.Where(route => route != null).ToList() : new List<IRouteAction>(),
                new ZoneService(null));
            data.Setup(
                service.gameObject,
                new SuiteService(new SuiteData()),
                new AgentPositionService(new IAgentPosition[]
                {
                    new AgentPosition(null, workPosition, spaces, null, service)
                }));

            service.Setup(data, service.gameObject);
            EditorUtility.SetDirty(service);
            return service;
        }

        /// <summary>
        /// Appends a search zone to a workplace. Zone centres are world space, and a tree's
        /// zone actions index this list, so zones have to be added in the order the tree
        /// expects - the first AddZone call is the "zone 0" that Locate Item In Zone reads.
        /// </summary>
        public static void AddZone(BuildingService building, Vector3 centre)
        {
            var zoneService = building != null ? building.GetZoneService() : null;
            if (zoneService == null)
            {
                Debug.LogWarning($"Cannot add a zone to {(building != null ? building.name : "(null)")}; it has no zone service.", building);
                return;
            }

            zoneService.AddZone(new ZoneData(centre));
            EditorUtility.SetDirty(building);
        }

        static BuildingService CreateBuildingShell(string name, Vector3 position, Material material)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            Undo.RegisterCreatedObjectUndo(go, $"Create Building {name}");

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Base";
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(go.transform, false);
            visual.transform.localScale = new Vector3(4f, 0.1f, 4f);
            visual.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            visual.isStatic = true;

            if (material != null)
            {
                var renderer = visual.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.sharedMaterial = material;
            }

            // Trigger collider + entrance child, matching TemplatesAndActionsMernu.CreateBuildingOnObject.
            var collider = go.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 1f, 0f);
            collider.size = new Vector3(4f, 2f, 4f);

            var entrance = new GameObject("entrance");
            entrance.transform.SetParent(go.transform, false);
            entrance.transform.localPosition = new Vector3(0f, 0f, -2.5f);

            return go.AddComponent<BuildingService>();
        }

        #endregion

        #region Agents

        public static GameObject CreateBespokeAgent(string name, Vector3 position, BuildingService home, BuildingService workplace, string jobName)
        {
            return CreateBespokeAgentByRole(name, position, home, workplace, ResolveJobIndex(jobName));
        }

        /// <summary>
        /// Creates a bespoke agent that takes the workplace's agent position holding the
        /// given role index into the active repository's JobList (see
        /// <see cref="CreateWorkplaceByRole"/> for why the numeric role is used instead of
        /// a job name at generation time).
        /// </summary>
        public static GameObject CreateBespokeAgentByRole(string name, Vector3 position, BuildingService home, BuildingService workplace, int role)
        {
            return CreateBespokeAgentAtPosition(name, position, home, workplace, ResolveJobPositionIndex(workplace, role));
        }

        /// <summary>
        /// Creates a bespoke agent that takes the workplace's agent position at
        /// <paramref name="positionIndex"/>. Use this when the position is already known -
        /// walking a workplace's positions, say - so that two agents can hold two positions
        /// carrying the same role rather than both resolving to the first one.
        /// </summary>
        public static GameObject CreateBespokeAgentAtPosition(string name, Vector3 position, BuildingService home, BuildingService workplace, int positionIndex)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AgentPrefabPath);
            GameObject go;

            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                Debug.LogWarning($"Agent prefab not found at {AgentPrefabPath}; creating an empty agent object.");
                go = new GameObject();
            }

            go.name = name;
            go.transform.position = position;
            Undo.RegisterCreatedObjectUndo(go, $"Create Agent {name}");

            var bespoke = go.AddComponent<BespokeAgent>();
            var data = new BespokeAgentData();
            data.SetHome(home);
            data.SetWorkplace(workplace);
            data.SetJobSlot(ResolveJobSlotId(workplace, positionIndex), positionIndex);
            bespoke.Setup(data);

            SetBespokeDisplayName(bespoke, name);
            EditorUtility.SetDirty(go);
            return go;
        }

        /// <summary>
        /// A bespoke agent's job is an index into its workplace's agent position list, not
        /// the role index into the JobList - the two only coincide when the role happens to
        /// be 0. Resolves the position holding <paramref name="role"/>, falling back to the
        /// first position so the agent still spawns against a workplace authored elsewhere.
        /// </summary>
        /// <summary>
        /// The slot's own id, minted here if the workplace has never handed one out, so the
        /// generated agent names the position rather than counting to it.
        /// </summary>
        static string ResolveJobSlotId(BuildingService workplace, int positionIndex)
        {
            var positions = workplace != null ? workplace.GetAgentPositionService()?.Get() : null;

            if (positions == null || positionIndex < 0 || positionIndex >= positions.Length)
                return null;

            return positions[positionIndex]?.GetId();
        }

        static int ResolveJobPositionIndex(BuildingService workplace, int role)
        {
            var positions = workplace != null ? workplace.GetAgentPositionService()?.Get() : null;
            if (positions == null || positions.Length == 0)
                return 0;

            for (int index = 0; index < positions.Length; index++)
            {
                if (positions[index]?.Get()?.GetRole() == role)
                    return index;
            }

            Debug.LogWarning($"Workplace {workplace.name} has no agent position for role {role}; using its first position.", workplace);
            return 0;
        }

        static void SetBespokeDisplayName(BespokeAgent bespoke, string displayName)
        {
            var so = new SerializedObject(bespoke);
            so.Update();
            var prop = so.FindProperty("data.displayName");
            if (prop == null)
                return;

            prop.stringValue = displayName;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(bespoke);
        }

        #endregion

        #region Items

        public static Item CreateItem(string name, Vector3 position, string nameKey, string typeKey = null, string sizeKey = "LARGE", Transform parent = null, Material material = null, float visualScale = 0.6f)
        {
            var item = BuildItemObject(name, position, parent, material, visualScale);
            var settings = SettingsLoader.GetModuleSettings();

            item.SetNameKey(ResolveKey(settings.GetItemNameCollection(), nameKey, "item name"));
            if (!string.IsNullOrEmpty(typeKey))
                item.SetTypeKey(ResolveKey(settings.GetItemTypeCollection(), typeKey, "item type"));
            item.SetSizeKey(ResolveKey(settings.GetItemSizeCollection(), sizeKey, "item size"));

            EditorUtility.SetDirty(item);
            return item;
        }

        /// <summary>
        /// Creates an item using numeric name/type/size keys directly. Behaviour trees
        /// match items on the numeric name key, so authoring by number keeps generated
        /// scenes correct regardless of the (possibly relabelled) item-name collection,
        /// and independent of which collection version is currently installed.
        /// </summary>
        public static Item CreateItemByKey(string name, Vector3 position, int nameKey, int sizeKey = 2, int? typeKey = null, Transform parent = null, Material material = null, float visualScale = 0.6f)
        {
            var item = BuildItemObject(name, position, parent, material, visualScale);

            item.SetNameKey(nameKey);
            if (typeKey.HasValue)
                item.SetTypeKey(typeKey.Value);
            item.SetSizeKey(sizeKey);

            EditorUtility.SetDirty(item);
            return item;
        }

        /// <summary>
        /// Instantiates one of the shipped example item prefabs.
        /// </summary>
        /// <remarks>
        /// Prefer this over <see cref="CreateItemByKey"/> for any item a behaviour tree drives
        /// through a POI. The prefabs carry their Action/Inventory POIs, handle points and
        /// animation groups; a primitive built here has none of that, and an action with
        /// poiAction set finds no matching POI on it.
        /// </remarks>
        public static Item CreateItemFromPrefab(string prefabPath, string name, Vector3 position, Transform parent = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null)
                throw new InvalidOperationException($"Example item prefab not found at '{prefabPath}'.");

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = position;
            Undo.RegisterCreatedObjectUndo(go, $"Create Item {name}");

            var item = go.GetComponentInChildren<Item>();

            if (item == null)
                throw new InvalidOperationException($"Prefab '{prefabPath}' carries no Item component.");

            return item;
        }

        /// <summary>
        /// Adds the "Use Spot" child that <see cref="Item.GetDefaultUseSpot"/> falls back on,
        /// so an agent stands beside an item instead of walking into its centre when no action
        /// names a POI of its own.
        /// </summary>
        public static Transform AddUseSpot(Item item, Vector3 localOffset)
        {
            var spot = new GameObject(UseSpot.CHILD_NAME);
            spot.transform.SetParent(item.transform, false);
            spot.transform.localPosition = localOffset;

            item.InvalidateUseSpot();
            EditorUtility.SetDirty(item);
            return spot.transform;
        }

        static Item BuildItemObject(string name, Vector3 position, Transform parent, Material material, float visualScale)
        {
            var go = new GameObject(name);
            if (parent != null)
                go.transform.SetParent(parent, false);
            go.transform.position = position;
            Undo.RegisterCreatedObjectUndo(go, $"Create Item {name}");

            if (visualScale > 0f)
            {
                var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visual.name = "Visual";
                UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.transform.SetParent(go.transform, false);
                visual.transform.localScale = Vector3.one * visualScale;
                visual.transform.localPosition = new Vector3(0f, visualScale * 0.5f, 0f);
                BlockNavMesh(visual);

                if (material != null)
                {
                    var renderer = visual.GetComponent<Renderer>();
                    if (renderer != null)
                        renderer.sharedMaterial = material;
                }
            }

            var collider = go.AddComponent<BoxCollider>();
            collider.isTrigger = true;

            var item = go.AddComponent<Item>();
            // The shipped item prefabs carry a quantity of one; left at zero an item reads as
            // an empty stack to anything that consumes it.
            item.quanity = 1;

            return item;
        }

        // A low visual is otherwise baked as a step: agents walk up onto it to reach the item.
        public static void BlockNavMesh(GameObject visual)
        {
            var modifier = visual.GetComponent<NavMeshModifier>();

            if (modifier == null)
                modifier = visual.AddComponent<NavMeshModifier>();

            modifier.ignoreFromBuild = false;
            modifier.overrideArea = true;
            modifier.area = NotWalkableArea;
        }

        public static void LeaveOutOfNavMesh(GameObject visual)
        {
            var modifier = visual.GetComponent<NavMeshModifier>();

            if (modifier == null)
                modifier = visual.AddComponent<NavMeshModifier>();

            modifier.overrideArea = false;
            modifier.ignoreFromBuild = true;
        }

        public static Transform AddActionPOI(Item item, string poiTypeName, Vector3 localOffset, float yRotation = 0f)
        {
            var spot = CreatePOISpot(item, localOffset, yRotation);

            var poi = new POI();
            poi.SetPosition(spot);
            poi.SetType(ResolvePOIType("Action", poiTypeName));
            item.poiActionCollection.Add(new POIService(poi));

            EditorUtility.SetDirty(item);
            return spot;
        }

        public static Transform AddInventoryPOI(Item item, string poiTypeName, Vector3 localOffset, float yRotation = 0f)
        {
            var spot = CreatePOISpot(item, localOffset, yRotation);

            var poi = new POI();
            poi.SetPosition(spot);
            poi.SetType(ResolvePOIType("Inventory", poiTypeName));
            item.poiCollection.Add(new POIService(poi));

            EditorUtility.SetDirty(item);
            return spot;
        }

        static Transform CreatePOISpot(Item item, Vector3 localOffset, float yRotation)
        {
            var spot = new GameObject("Use Spot");
            spot.transform.SetParent(item.transform, false);
            spot.transform.localPosition = localOffset;
            spot.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
            return spot.transform;
        }

        static int ResolvePOIType(string collectionName, string typeName)
        {
            var repository = SettingsLoader.GetModuleSettings().GetPOITypeGroupRepository();
            if (repository == null)
                throw new InvalidOperationException("No POI type group repository configured in Module Settings.");

            var collection = repository.GetCollection(collectionName);
            if (collection == null)
                throw new InvalidOperationException($"POI type collection '{collectionName}' not found in the POI type group repository.");

            var id = collection.GetId(typeName);

            if (!id.HasValue)
                throw new InvalidOperationException($"POI type '{typeName}' not found in the '{collectionName}' collection. Available: {string.Join(", ", collection.GetKeys())}");

            return id.Value;
        }

        public static Slot AddSlot(Item item, string sizeKey, Vector3 localOffset, bool allowSmaller = true)
        {
            var slotGo = new GameObject("Slot");
            slotGo.transform.SetParent(item.transform, false);
            slotGo.transform.localPosition = localOffset;

            var slot = slotGo.AddComponent<Slot>();
            slot.itemSizeKey = ResolveKey(SettingsLoader.GetModuleSettings().GetItemSizeCollection(), sizeKey, "item size");
            slot.allowSmaller = allowSmaller;

            EditorUtility.SetDirty(slot);
            return slot;
        }

        static int ResolveKey(IStringIntCollection collection, string key, string label)
        {
            if (collection == null)
                throw new InvalidOperationException($"No {label} collection configured in Module Settings.");

            var id = collection.GetId(key);
            if (!id.HasValue)
                throw new InvalidOperationException($"{label} '{key}' not found. Available: {string.Join(", ", collection.GetKeys())}");

            return id.Value;
        }

        #endregion

        #region Mounts

        public static MountService CreateMount(string name, Vector3 position, string nameKey, int seats = 1, Material material = null)
        {
            var item = CreateItem(name, position, nameKey, null, "LARGE", null, material, 1.2f);
            var mount = item.gameObject.AddComponent<MountService>();

            for (var i = 0; i < seats; i++)
            {
                var seatGo = new GameObject($"Seat {i + 1}");
                seatGo.transform.SetParent(item.transform, false);
                seatGo.transform.localPosition = new Vector3(0f, 1.2f, -0.6f * i);

                var dismount = new GameObject("Dismount");
                dismount.transform.SetParent(seatGo.transform, false);
                dismount.transform.localPosition = new Vector3(1.5f, -1.2f, 0f);

                var seat = seatGo.AddComponent<SeatService>();
                // The first seat controls the mount: SeatService.Start builds its move
                // applicator from the parent MountService so riding moves the mount.
                var seatData = new SeatData(i == 0, dismount.transform);
                seatData.SetDistanceTolerance(2.5f);
                seat.Setup(seatData);
                EditorUtility.SetDirty(seat);
            }

            mount.RecalculateSeats();
            EditorUtility.SetDirty(mount);
            return mount;
        }

        #endregion

        #region Regions

        public static PopulationRegionService CreateRegion(string name, Vector3 position, Vector3 size, int maxPopulation, int characterPoolId = 0, int spawnStrategyId = 0)
        {
            var go = new GameObject($"{name} Civil Manager");
            go.transform.position = position;
            Undo.RegisterCreatedObjectUndo(go, "Create Region");

            var area = go.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.center = new Vector3(0f, size.y * 0.5f, 0f);
            area.size = size;

            var regionService = go.AddComponent<RegionService>();
            regionService.SetData(new RegionData(new List<Collider> { area }));

            var populationService = go.AddComponent<PopulationRegionService>();
            populationService.Setup(regionService, new PopulationRegionData(maxPopulation, characterPoolId, spawnStrategyId));

            EditorUtility.SetDirty(go);
            return populationService;
        }

        #endregion

        #region Routes

        /// <summary>
        /// Builds a single patrol route from the given world-space waypoints, for the
        /// Patroller work repository (its tree issues Follow Route / Follow Route Reverse
        /// over the workplace's routes, so one route is enough for a there-and-back patrol).
        /// </summary>
        public static IRouteAction CreateRoute(params Vector3[] nodes)
        {
            return RouteActionFactory.Create<RouteAction>(nodes, false);
        }

        #endregion

        #region Clock

        /// <summary>
        /// Creates the floating clock read-out used by the shipped example scenes: a
        /// world-space TextMeshPro driven by ClockDisplay, which shows the simulation
        /// time once the module's time service is running.
        /// </summary>
        public static ClockDisplay CreateClockDisplay(string name, Vector3 position, float scale = 0.25f)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scale;
            Undo.RegisterCreatedObjectUndo(go, "Create Clock");

            var text = go.AddComponent<TextMeshPro>();
            text.text = "00:00";
            text.fontSize = 8f;
            text.alignment = TextAlignmentOptions.Center;

            var clock = go.AddComponent<ClockDisplay>();
            var so = new SerializedObject(clock);
            var prop = so.FindProperty("text");
            if (prop != null)
            {
                prop.objectReferenceValue = text;
                so.ApplyModifiedProperties();
            }

            EditorUtility.SetDirty(clock);
            return clock;
        }

        #endregion
    }
}
#endif

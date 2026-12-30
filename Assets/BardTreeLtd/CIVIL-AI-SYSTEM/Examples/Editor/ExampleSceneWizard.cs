#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Examples;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Examples.Editor;
using BardTreeLtd.Player;
using BardTreeLtd.Shared.Module;
using System;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    public sealed class ExampleSceneWizard : EditorWindow
    {
        const string ScenesFolder = "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/Examples/Scenes";

        // The hand-authored demo town that ships with the package. Scenes that need a working
        // world are copied from it rather than rebuilt: it already carries the houses,
        // workplaces, items, lighting and baked NavMesh, so a derived scene only has to add
        // the one thing it demonstrates.
        const string TemplateScenePath = ScenesFolder + "/Example Scene.unity";

        // Shipped item prefabs. These carry the POIs, handle points and animation groups the
        // behaviour trees drive, so anything a tree interacts with comes from here rather than
        // from a hand-built primitive.
        const string ItemPrefabFolder = "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/Examples/Prefab/Item";
        const string WoodItemPrefab = ItemPrefabFolder + "/Wood.prefab";
        const string PlankItemPrefab = ItemPrefabFolder + "/Plank.prefab";

        // Recommended behaviour repositories, baked into each generated scene's
        // ExampleBehaviourRepositoryOverride so it self-selects the right trees at Play.
        const string WorkDemo = "Demo0.3.0";
        const string WorkPatroller = "Patroller";
        const string WorkSlot = "Slot Example";
        const string NeedBasic = "Basic";

        static readonly Vector3 PlayerStart = new Vector3(0f, 0f, -8f);

        Vector2 scrollPosition;
        string[] existingScenePaths = Array.Empty<string>();

        static readonly ExampleSceneDefinition[] Scenes = new[]
        {
            new ExampleSceneDefinition(
                "Bespoke Agents",
                "A copy of the Example Scene with a hand-placed agent in every workplace position, each assigned a home, instead of the population region spawning them from the character pool.",
                WorkDemo, NeedBasic, SceneSetup.BespokeAgents, TemplateScenePath),
            new ExampleSceneDefinition(
                "Route Usage",
                "A patrolling agent that follows a fixed route there and back over the workplace's waypoints.",
                WorkPatroller, NeedBasic, SceneSetup.RouteUsage),
            new ExampleSceneDefinition(
                "Slot System",
                "An agent that picks up items of different sizes into matching inventory slots.",
                WorkSlot, NeedBasic, SceneSetup.SlotSystem),
            new ExampleSceneDefinition(
                "Interrupt Scene",
                "A shopkeeper who leaves the shelves to serve whoever comes to the counter - you included - while passers-by stop to watch a street performer or look in the shop window.",
                InterruptExampleContent.WorkRepository, NeedBasic, SceneSetup.InterruptScene,
                reactiveRepository: InterruptExampleContent.ReactiveRepository, prepare: InterruptExampleContent.CreateOrUpdate),
        };

        // A batch-mode entry point for the same thing the wizard's buttons do, so the committed
        // example scenes can be regenerated from the command line after the player rig changes:
        //   Unity -batchmode -quit -projectPath . -executeMethod BardTreeLtd.CivilAiSystem.Examples.Editor.ExampleSceneWizard.RegenerateAllScenes
        public static void RegenerateAllScenes()
        {
            for (var i = 0; i < Scenes.Length; i++)
                CreateScene(Scenes[i]);
        }

        public static void RegenerateBuiltScenes()
        {
            foreach (var scene in Scenes)
            {
                if (scene.TemplateScene == null)
                    CreateScene(scene);
            }
        }

        public static void RegenerateInterruptScene()
        {
            CreateScene(Array.Find(Scenes, scene => scene.Name == "Interrupt Scene"));
        }

        [MenuItem("BardTreeLtd/Civil AI/Examples/Create Example Scene", false, 200)]
        static void Init()
        {
            var window = GetWindow<ExampleSceneWizard>("Example Scenes");
            window.minSize = new Vector2(440f, 520f);
            window.Show();
        }

        void OnEnable()
        {
            RefreshExistingScenes();
        }

        void OnFocus()
        {
            RefreshExistingScenes();
        }

        void RefreshExistingScenes()
        {
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
            {
                existingScenePaths = Array.Empty<string>();
                return;
            }

            var guids = AssetDatabase.FindAssets("t:Scene", new[] { ScenesFolder });
            var paths = new string[guids.Length];
            for (var i = 0; i < guids.Length; i++)
                paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            Array.Sort(paths, StringComparer.OrdinalIgnoreCase);
            existingScenePaths = paths;
        }

        void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            GUILayout.Space(8);
            GUILayout.Label("CIVIL-AI-SYSTEM Examples", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Create example scenes that demonstrate civil AI features. Each button " +
                "replaces the scene of that name - either by building it from scratch and " +
                "baking its NavMesh, or by copying the shipped Example Scene and adding what " +
                "the scene demonstrates - so if you edit one and break it, just regenerate it. " +
                "Every scene self-selects its recommended behaviour tree at Play via an " +
                "ExampleBehaviourRepositoryOverride, so you do not need to change Module " +
                "Settings first.",
                MessageType.Info);
            GUILayout.Space(4);

            DrawExistingScenes();

            for (var i = 0; i < Scenes.Length; i++)
            {
                DrawSceneEntry(Scenes[i]);
            }

            GUILayout.Space(12);
            if (GUILayout.Button("Create All Scenes"))
            {
                if (EditorUtility.DisplayDialog("Create All Example Scenes",
                    $"This will create {Scenes.Length} example scenes. Continue?", "Create", "Cancel"))
                {
                    EditorApplication.delayCall += () =>
                    {
                        for (var i = 0; i < Scenes.Length; i++)
                            CreateScene(Scenes[i]);
                    };
                }
            }

            GUILayout.Space(8);
            EditorGUILayout.EndScrollView();
        }

        void DrawExistingScenes()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Open Existing Scene", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Refresh", GUILayout.Width(70)))
                RefreshExistingScenes();
            EditorGUILayout.EndHorizontal();

            if (existingScenePaths.Length == 0)
            {
                GUILayout.Label("No scenes found in the Examples/Scenes folder yet.", EditorStyles.wordWrappedMiniLabel);
            }
            else
            {
                for (var i = 0; i < existingScenePaths.Length; i++)
                {
                    var path = existingScenePaths[i];
                    var sceneName = System.IO.Path.GetFileNameWithoutExtension(path);

                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label(sceneName, GUILayout.ExpandWidth(true));
                    if (GUILayout.Button("Open", GUILayout.Width(70)))
                    {
                        var scenePath = path;
                        EditorApplication.delayCall += () => OpenScene(scenePath);
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndVertical();
            GUILayout.Space(8);
        }

        static void OpenScene(string scenePath)
        {
            // if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsToSave())
            //    return;

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }

        void DrawSceneEntry(ExampleSceneDefinition definition)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label(definition.Name, EditorStyles.boldLabel);
            GUILayout.Label(definition.Description, EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField($"Recommended tree: {definition.WorkRepository}", EditorStyles.miniLabel);

            if (GUILayout.Button("Create Scene"))
            {
                var def = definition;
                EditorApplication.delayCall += () => CreateScene(def);
            }

            EditorGUILayout.EndVertical();
            GUILayout.Space(2);
        }

        static void CreateScene(ExampleSceneDefinition definition)
        {
            try
            {
                EditorUtility.DisplayProgressBar("Creating Example Scene", definition.Name, 0f);

                ExampleSceneTooling.EnsureDirectory(ScenesFolder);
                var scenePath = $"{ScenesFolder}/{definition.Name}.unity";

                definition.Prepare?.Invoke();

                EditorUtility.DisplayProgressBar("Creating Example Scene", "Building scene...", 0.4f);

                var derived = definition.TemplateScene != null;
                var scene = derived
                    ? OpenCopyOfTemplate(definition.TemplateScene, scenePath)
                    : BuildBaseScene();

                ConfigureBootstrap(definition.WorkRepository, definition.NeedRepository, definition.ReactiveRepository);

                definition.Setup(definition.WorkRepository);

                // A derived scene inherits the template's clock and NavMesh, so only a
                // from-scratch one has to add the read-out and pay for a bake.
                if (!derived)
                {
                    CivilExampleFactories.CreateClockDisplay("Clock", new Vector3(0f, 4f, 6f), 1f);

                    EditorUtility.DisplayProgressBar("Creating Example Scene", "Baking NavMesh...", 0.7f);
                    BakeNavMesh(definition.Name);
                }

                EditorSceneManager.SaveScene(scene, scenePath);

                Debug.Log($"Example scene '{definition.Name}' created at {scenePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to create example scene '{definition.Name}': {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        /// <summary>
        /// Builds the empty world a from-scratch scene starts from: lighting, ground, the
        /// walk-around player and the module object.
        /// </summary>
        static Scene BuildBaseScene()
        {

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            ExampleSceneTooling.CreateLighting();
            ExampleSceneTooling.CreateGround();
            ExampleSceneTooling.CreatePlayer(PlayerStart);
            CreateModuleObject();

            return scene;
        }

        /// <summary>
        /// Copies a template scene to <paramref name="scenePath"/> and opens the copy.
        /// </summary>
        /// <remarks>
        /// The template is only ever read: the copy is made through the asset database
        /// first, and it is the copy that gets opened and edited. Anything already at the
        /// destination is replaced, so regenerating a derived scene starts from the
        /// template again rather than layering onto the last run.
        /// </remarks>
        static Scene OpenCopyOfTemplate(string templatePath, string scenePath)
        {
            if (string.Equals(templatePath, scenePath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"A scene cannot use itself as its template ('{templatePath}').");

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(templatePath) == null)
                throw new InvalidOperationException($"Template scene not found at '{templatePath}'.");

            // Nothing may hold the destination open while it is replaced.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null && !AssetDatabase.DeleteAsset(scenePath))
                throw new InvalidOperationException($"Could not replace the existing scene at '{scenePath}'.");

            if (!AssetDatabase.CopyAsset(templatePath, scenePath))
                throw new InvalidOperationException($"Could not copy '{templatePath}' to '{scenePath}'.");

            return EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }

        /// <summary>
        /// Points the scene's bootstrap at the behaviour repositories it is authored against,
        /// adding the bootstrap first if the scene does not already carry one.
        /// </summary>
        /// <remarks>
        /// The override makes the scene self-contained: at Play it points the module at its
        /// recommended behaviour trees without changing the global Module Settings. A copied
        /// scene brings the template's bootstrap with it, so this reuses whatever is there
        /// rather than leaving two of them fighting over the override.
        /// </remarks>
        static void ConfigureBootstrap(string workRepository, string needRepository, string reactiveRepository)
        {
            var bootstrap = FindFirstObjectByType<ExampleSceneBootstrap>(FindObjectsInactive.Include);
            GameObject host;

            if (bootstrap != null)
            {
                host = bootstrap.gameObject;
            }
            else
            {
                host = new GameObject("ExampleBootstrap");
                host.AddComponent<ExampleSceneBootstrap>();
                Undo.RegisterCreatedObjectUndo(host, "Create Bootstrap");
            }

            var over = host.GetComponent<ExampleBehaviourRepositoryOverride>();
            if (over == null)
                over = host.AddComponent<ExampleBehaviourRepositoryOverride>();

            over.SetRepositories(workRepository, needRepository, reactiveRepository);
            EditorUtility.SetDirty(over);
        }

        static void CreateModuleObject()
        {
            var go = new GameObject(ModuleInitializer.SceneObjectName);
            go.AddComponent<ModuleInitializer>();
            Undo.RegisterCreatedObjectUndo(go, "Create Module Object");
        }

        static void BakeNavMesh(string sceneName)
        {
            var go = new GameObject("NavMesh");
            var surface = go.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.BuildNavMesh();
            Undo.RegisterCreatedObjectUndo(go, "Create NavMesh");

            if (surface.navMeshData == null)
            {
                Debug.LogWarning($"NavMesh bake produced no data for '{sceneName}'. Agents will not be able to move.");
                return;
            }

            var dataFolder = $"{ScenesFolder}/{sceneName}";
            ExampleSceneTooling.EnsureDirectory(dataFolder);
            AssetDatabase.CreateAsset(surface.navMeshData, $"{dataFolder}/NavMesh.asset");
            EditorUtility.SetDirty(surface);
        }

        static Material HouseMaterial => ExampleMaterials.Blue;
        static Material WorkplaceMaterial => ExampleMaterials.Orange;
        static Material ItemMaterial => ExampleMaterials.White;

        static class SceneSetup
        {
            // Item name keys (numeric) that the shipped Demo0.3.0 / Slot Example trees look
            // for. Behaviour trees match on the numeric key, so these stay correct whatever
            // the item-name collection labels them; the GameObject names are just for reading.
            const int Storage = 7;
            const int Chair = 21;

            // The name collection has no BED entry, and the need tree's sleep search filters on
            // type alone, so the bed's name key is free; index 0 matches the shipped Example Scene.
            const int BedName = 0;

            // Item type keys. Only the furnishings carry one: the work trees filter on name
            // alone, and typing a saw as FOOD (as the shipped Example Scene does) only gives
            // the need system a sawmill to eat.
            const int Food = 0;
            const int Sleep = 1;

            // Job names, resolved against each scene's own work repository at generation time
            // into the role id the scene actually stores.
            const string PatrollerJob = "Patroller";
            const string StockerJob = "Slot Example";

            // Item size keys.
            const int Large = 2;

            /// <summary>
            /// Turns the copied Example Scene into its hand-placed counterpart: the pooled
            /// spawner is switched off and one bespoke agent is placed into every workplace
            /// position the template already declares.
            /// </summary>
            /// <remarks>
            /// Nothing is built here. The template's town - houses, workplaces, the item
            /// chains the Demo0.3.0 trees search for - is what the agents work, so this scene
            /// differs from the Example Scene in exactly the one way it is meant to
            /// demonstrate, and stays correct as the template is edited.
            /// </remarks>
            public static void BespokeAgents(string workRepository)
            {
                DisablePooledSpawning();

                var jobNames = CivilExampleFactories.GetJobNames(workRepository);
                var houses = FindBuildings(BUILDING_TYPE.HOUSE);
                var workplaces = FindBuildings(BUILDING_TYPE.WORKPLACE);

                if (houses.Length == 0)
                    throw new InvalidOperationException($"'{TemplateScenePath}' declares no houses, so its agents would have nowhere to live.");

                if (workplaces.Length == 0)
                    throw new InvalidOperationException($"'{TemplateScenePath}' declares no workplaces, so there are no positions to place agents into.");

                var placed = 0;

                foreach (var workplace in workplaces)
                {
                    var positions = workplace.GetAgentPositionService()?.Get() ?? Array.Empty<IAgentPosition>();

                    // One agent per position rather than per space: a position with room for
                    // several is a pool-spawn case, and this scene is the hand-placed one.
                    for (var index = 0; index < positions.Length; index++)
                    {
                        var role = positions[index]?.Get()?.GetRole();

                        if (!role.HasValue)
                            continue;

                        // Homes are handed out round robin, so a template with fewer houses
                        // than workplace positions still places every agent.
                        var home = houses[placed % houses.Length];

                        CivilExampleFactories.CreateBespokeAgentAtPosition(
                            AgentName(jobNames, role.Value, workplace),
                            SpawnPoint(home, placed),
                            home,
                            workplace,
                            index);

                        placed++;
                    }
                }
            }

            /// <summary>
            /// Names an agent after the job it holds, so the hierarchy reads as the roles the
            /// work repository defines rather than as three copies of the agent prefab.
            /// </summary>
            static string AgentName(string[] jobNames, int role, BuildingService workplace)
            {
                if (role >= 0 && role < jobNames.Length)
                    return jobNames[role];

                return $"{workplace.name} Worker";
            }

            /// <summary>
            /// Where a bespoke agent starts: outside its own front door, nudged sideways by
            /// its placement order so two agents sharing a home do not spawn inside each other.
            /// </summary>
            static Vector3 SpawnPoint(BuildingService home, int placementIndex)
            {
                return home.GetEntrance() + new Vector3(placementIndex * 0.75f, 0f, 0f);
            }

            /// <summary>
            /// Deactivates the template's population region.
            /// </summary>
            /// <remarks>
            /// The region auto-populates at Play from the workplaces' capacity - not from the
            /// serialised max population - so leaving it running would race the bespoke agents
            /// for the very positions they were placed into, and whichever lost would sit idle.
            /// It is deactivated rather than deleted so the rig it demonstrates is still there
            /// to switch back on.
            /// </remarks>
            static void DisablePooledSpawning()
            {
                var regions = UnityEngine.Object.FindObjectsByType<PopulationRegionService>(
                    FindObjectsInactive.Include, FindObjectsSortMode.None);

                foreach (var region in regions)
                {
                    Undo.RecordObject(region.gameObject, "Disable Population Region");
                    region.gameObject.SetActive(false);
                }
            }

            /// <summary>
            /// The scene's buildings of one type, ordered by name so regenerating the scene
            /// pairs the same agent with the same home and workplace every time.
            /// </summary>
            static BuildingService[] FindBuildings(BUILDING_TYPE type)
            {
                return UnityEngine.Object
                    .FindObjectsByType<BuildingService>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Where(building => building.GetCurrentType() == type)
                    .OrderBy(building => building.name, StringComparer.Ordinal)
                    .ToArray();
            }

            public static void RouteUsage(string workRepository)
            {
                var patrolRole = CivilExampleFactories.ResolveJobRole(workRepository, PatrollerJob);

                var house = CreateFurnishedHouse("Patrol House", new Vector3(-12f, 0f, 8f), 1);

                // The Patroller tree follows the workplace's route there and back; no items needed.
                var route = CivilExampleFactories.CreateRoute(
                    new Vector3(-8f, 0f, -8f),
                    new Vector3(8f, 0f, -8f),
                    new Vector3(8f, 0f, 8f),
                    new Vector3(-8f, 0f, 8f));
                var post = CivilExampleFactories.CreateWorkplaceByRole("Guard Post", new Vector3(0f, 0f, 8f), patrolRole.Index, patrolRole.Id, 1, WorkplaceMaterial, new[] { route });

                CivilExampleFactories.CreateBespokeAgentByRole("Patroller", new Vector3(-12f, 0f, 5f), house, post, patrolRole.Index);

                // Corner markers so the patrol path is visible. The route runs through them, so they stay out of the NavMesh.
                foreach (var corner in new[] { new Vector3(-8f, 0f, -8f), new Vector3(8f, 0f, -8f), new Vector3(8f, 0f, 8f) })
                {
                    var marker = CivilExampleFactories.CreateItemByKey("Waypoint", corner, Storage, Large, null, null, ItemMaterial, 0.3f);
                    CivilExampleFactories.LeaveOutOfNavMesh(marker.transform.Find("Visual").gameObject);
                }
            }

            public static void SlotSystem(string workRepository)
            {
                var stockerRole = CivilExampleFactories.ResolveJobRole(workRepository, StockerJob);

                var house = CreateFurnishedHouse("House", new Vector3(-12f, 0f, 8f), 1);
                var workplace = CivilExampleFactories.CreateWorkplaceByRole("Workshop", new Vector3(10f, 0f, 8f), stockerRole.Index, stockerRole.Id, 1, WorkplaceMaterial, null);

                CivilExampleFactories.CreateBespokeAgentByRole("Stocker", new Vector3(-12f, 0f, 5f), house, workplace, stockerRole.Index);

                // The Slot Example tree picks a Plank into a slot of type 0 and Wood into a slot
                // of type 1. Both come from the shipped prefabs, which carry the Inventory POI
                // and handle point that position an item once it is in a slot.
                CivilExampleFactories.CreateItemFromPrefab(PlankItemPrefab, "Plank", new Vector3(4f, 0f, 6f));
                CivilExampleFactories.CreateItemFromPrefab(WoodItemPrefab, "Wood", new Vector3(6f, 0f, 6f));

                // A storage rack with matching slots as the drop target.
                var storage = CreateWorkItem("Storage", new Vector3(10f, 0f, 9.5f), Storage);
                CivilExampleFactories.AddSlot(storage, "SMALL", new Vector3(-0.3f, 0.7f, 0f));
                CivilExampleFactories.AddSlot(storage, "MEDIUM", new Vector3(0.3f, 0.7f, 0f));
            }

            public static void InterruptScene(string workRepository)
            {
                var shopkeeper = CivilExampleFactories.ResolveJobRole(workRepository, InterruptExampleContent.ShopkeeperJob);
                var stroller = CivilExampleFactories.ResolveJobRole(workRepository, InterruptExampleContent.StrollerJob);
                var windowShop = RequireKind(InterruptExampleContent.WindowShopKind);
                var watchPerformer = RequireKind(InterruptExampleContent.WatchPerformerKind);
                var serveCustomer = RequireKind(InterruptExampleContent.ServeCustomerKind);
                var visitShop = RequireKind(InterruptExampleContent.VisitShopKind);

                var lodgings = CreateFurnishedHouse("Lodgings", new Vector3(-12f, 0f, 10f), 4);
                InterruptExampleFactories.AddLabel(lodgings.transform, "Lodgings", "where everyone eats and sleeps");

                var shop = CivilExampleFactories.CreateWorkplaceByRole("Shop", new Vector3(10f, 0f, 9f), shopkeeper.Index, shopkeeper.Id, 1, WorkplaceMaterial, null);
                InterruptExampleFactories.AddLabel(shop.transform, "Shop", "the shopkeeper tidies the shelves", 3.2f);

                foreach (var shelfPosition in new[] { new Vector3(8.6f, 0f, 10.4f), new Vector3(10f, 0f, 10.6f), new Vector3(11.4f, 0f, 10.4f) })
                    InterruptExampleFactories.AddLabel(CreateNamedItem("Shelf", shelfPosition, InterruptExampleContent.ShelfKey).transform, "Shelf", null, 1.2f, 2.5f);

                var counter = CivilExampleFactories.CreateItem("Counter", new Vector3(10f, 0f, 6.6f), "STAND", null, "LARGE", null, ItemMaterial, 0.8f);
                var staffMarks = InterruptExampleFactories.CreateMarkGroup("Staff Marks", counter.transform, new Vector3(0f, 0f, 1f));
                var servicePoint = InterruptExampleFactories.AddServicePoint(counter, serveCustomer, staffMarks, shop, new Vector3(0f, 1f, -1.6f), new Vector3(3f, 2f, 2f));
                InterruptExampleFactories.AddLabel(counter.transform, "Counter", "service point", 1.6f);

                // The volume sits out in the square, clear of the shelves, so the shopkeeper is never offered a visit to their own counter.
                CivilExampleFactories.AddUseSpot(counter, new Vector3(0f, 0f, -1.6f));
                var visit = InterruptExampleFactories.AddSoloSpot(counter, visitShop, 0.35f, 25f);
                InterruptExampleFactories.AddInterestVolume(visit, 4.5f, 1f, new Vector3(-1f, 0f, -4.4f));
                InterruptExampleFactories.AddLabel(servicePoint.transform, "Stand here", "to be served - strollers stop by too", 0.6f).transform.localPosition = new Vector3(0f, 0.6f, -1.6f);
                InterruptExampleFactories.AddLabel(staffMarks.transform, "Staff mark", null, 0.3f, 2.5f).transform.localPosition = new Vector3(0f, 0.3f, 1f);

                var shopkeeperAgent = CivilExampleFactories.CreateBespokeAgentByRole("Shopkeeper", new Vector3(-12f, 0f, 7f), lodgings, shop, shopkeeper.Index);
                InterruptExampleFactories.AddLabel(shopkeeperAgent.transform, "Shopkeeper", null, 2.1f, 2.5f);

                var window = CivilExampleFactories.CreateItem("Shop Window", new Vector3(7.4f, 0f, 7.6f), "NEWSPAPER", null, "LARGE", null, ItemMaterial, 0.5f);
                CivilExampleFactories.AddUseSpot(window, new Vector3(0f, 0f, -1.2f));
                InterruptExampleFactories.AddLabel(window.transform, "Shop window", "one stroller at a time stops to look", 1.6f);
                var browse = InterruptExampleFactories.AddSoloSpot(window, windowShop, 0.5f, 15f);
                InterruptExampleFactories.AddInterestVolume(browse, 4.5f);

                var performer = new GameObject("Street Performer");
                performer.transform.position = new Vector3(0f, 0f, 3f);
                Undo.RegisterCreatedObjectUndo(performer, "Create Street Performer");
                InterruptExampleFactories.AddCapsuleVisual(performer, WorkplaceMaterial);
                InterruptExampleFactories.AddLabel(performer.transform, "Street performer", "up to three strollers gather to watch", 2.6f);
                var audience = InterruptExampleFactories.CreateMarkGroup("Audience Marks", performer.transform,
                    new Vector3(-1.7f, 0f, -1.7f), new Vector3(0f, 0f, -2.4f), new Vector3(1.7f, 0f, -1.7f));
                InterruptExampleFactories.AddLabel(audience.transform, "Audience marks", null, 0.3f, 2.5f).transform.localPosition = new Vector3(0f, 0.3f, -3.2f);
                var watch = InterruptExampleFactories.AddGatheringSpot(performer, watchPerformer, audience, 0.6f, 10f);
                InterruptExampleFactories.AddInterestVolume(watch, 7f);

                var promenade = CivilExampleFactories.CreateWorkplaceByRole("Promenade", new Vector3(-8f, 0f, -10f), stroller.Index, stroller.Id, 3, WorkplaceMaterial, null);
                InterruptExampleFactories.AddLabel(promenade.transform, "Promenade", "the strollers' workplace");

                foreach (var treePosition in new[] { new Vector3(-10f, 0f, -1f), new Vector3(10f, 0f, -1f), new Vector3(-2f, 0f, 12f), new Vector3(8f, 0f, -10f) })
                    InterruptExampleFactories.AddLabel(CreateNamedItem("Tree", treePosition, InterruptExampleContent.TreeKey, 0.8f).transform, "Tree", "one stroller at a time walks here", 1.6f);

                for (int i = 0; i < 3; i++)
                {
                    var strollerAgent = CivilExampleFactories.CreateBespokeAgentAtPosition($"Stroller {i + 1}", new Vector3(-10f + i * 1.5f, 0f, 6f), lodgings, promenade, 0);
                    InterruptExampleFactories.AddLabel(strollerAgent.transform, $"Stroller {i + 1}", null, 2.1f, 2.5f);
                }

                var player = FindFirstObjectByType<FirstPersonPlayerController>();

                if (player != null)
                    InterruptExampleFactories.EnsurePlayerAgent(player.gameObject);
            }

            static InterruptKind RequireKind(string kindName)
            {
                var kind = InterruptExampleContent.LoadKind(kindName);

                if (kind == null)
                    throw new InvalidOperationException($"Interrupt kind '{kindName}' was not created; run InterruptExampleContent.CreateOrUpdate first.");

                return kind;
            }

            static Item CreateNamedItem(string name, Vector3 position, string nameKey, float visualScale = 0.6f)
            {
                var item = CivilExampleFactories.CreateItem(name, position, nameKey, null, "LARGE", null, ItemMaterial, visualScale);
                CivilExampleFactories.AddUseSpot(item, new Vector3(0f, 0f, -1f));
                return item;
            }

            /// <summary>
            /// A house with the furniture the Basic need repository searches for.
            /// </summary>
            /// <remarks>
            /// The need tree looks for a SLEEP-typed item and a FOOD-typed one. An unfurnished
            /// house leaves the need half of a scene with nothing to target anywhere in the
            /// world, which is what the shipped Example Scene furnishes its houses for.
            /// </remarks>
            static BuildingService CreateFurnishedHouse(string name, Vector3 position, int spaces)
            {
                var house = CivilExampleFactories.CreateHouse(name, position, spaces, HouseMaterial);

                var bed = CivilExampleFactories.CreateItemByKey(
                    "Bed", position + new Vector3(-1.1f, 0f, 1.1f), BedName, Large, Sleep, house.transform, HouseMaterial, 0.5f);
                CivilExampleFactories.AddUseSpot(bed, new Vector3(0f, 0f, -0.9f));

                var chair = CivilExampleFactories.CreateItemByKey(
                    "Chair", position + new Vector3(1.1f, 0f, 1.1f), Chair, Large, Food, house.transform, HouseMaterial, 0.4f);
                CivilExampleFactories.AddUseSpot(chair, new Vector3(0f, 0f, -0.9f));

                return house;
            }

            /// <summary>
            /// A plain workplace or world item the trees find by name. Anything a tree drives
            /// through a POI comes from a prefab instead; these still get a use spot so the
            /// agent stops beside the item rather than walking into its centre.
            /// </summary>
            static Item CreateWorkItem(string name, Vector3 position, int nameKey, float visualScale = 0.6f)
            {
                var item = CivilExampleFactories.CreateItemByKey(name, position, nameKey, Large, null, null, ItemMaterial, visualScale);
                CivilExampleFactories.AddUseSpot(item, new Vector3(0f, 0f, -1f));
                return item;
            }
        }

        readonly struct ExampleSceneDefinition
        {
            public readonly string Name;
            public readonly string Description;
            public readonly string WorkRepository;
            public readonly string NeedRepository;
            public readonly string ReactiveRepository;

            /// <summary>Runs before the scene is built; writes any assets the scene depends on.</summary>
            public readonly Action Prepare;

            /// <summary>Scene this one is copied from before <see cref="Setup"/> runs, or null
            /// to build it from an empty scene instead.</summary>
            public readonly string TemplateScene;

            /// <summary>Builds the scene body, given the work repository the scene is authored
            /// against (job roles are resolved by name from it).</summary>
            public readonly Action<string> Setup;

            public ExampleSceneDefinition(string name, string description, string workRepository, string needRepository, Action<string> setup, string templateScene = null, string reactiveRepository = null, Action prepare = null)
            {
                Name = name;
                Description = description;
                WorkRepository = workRepository;
                NeedRepository = needRepository;
                ReactiveRepository = reactiveRepository;
                Setup = setup;
                TemplateScene = templateScene;
                Prepare = prepare;
            }
        }
    }
}
#endif

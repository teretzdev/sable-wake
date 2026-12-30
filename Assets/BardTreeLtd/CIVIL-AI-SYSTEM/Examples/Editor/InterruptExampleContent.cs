#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours.Data;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive.Serializer;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Examples.Editor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using Action = BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Action;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    public static class InterruptExampleContent
    {
        public const string WorkRepository = "Interrupt Example";
        public const string ReactiveRepository = "Basic";

        public const string ShopkeeperJob = "Shopkeeper";
        public const string StrollerJob = "Stroller";

        public const string ShelfKey = "STORAGAE";
        public const string TreeKey = "TREE";

        public const string KindFolder = "Interrupt";
        public const string WindowShopKind = "WindowShop";
        public const string WatchPerformerKind = "WatchPerformer";
        public const string ServeCustomerKind = "ServeCustomer";
        public const string VisitShopKind = "VisitShop";

        const string LocateRandomActionName = "Locate Random";

        // Long enough for the shopkeeper to notice, walk over and finish a five second serve.
        const float CounterWaitSeconds = 14f;

        // Fixed so regenerating never invalidates a scene's role reference or a mark's kind.
        static class Ids
        {
            public const string Shopkeeper = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c01";
            public const string RestockDuty = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c02";
            public const string RestockTask = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c03";
            public const string RestockMethod = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c04";
            public const string RestockAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c05";
            public const string ServeDuty = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c06";
            public const string ServeTask = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c07";
            public const string ServeMethod = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c08";
            public const string ServeAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c09";
            public const string Stroller = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c11";
            public const string StrollDuty = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c12";
            public const string StrollTask = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c13";
            public const string StrollMethod = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c14";
            public const string StrollAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c15";
            public const string WatchReaction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c21";
            public const string WatchStep = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c22";
            public const string WatchAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c23";
            public const string BrowseReaction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c24";
            public const string BrowseStep = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c25";
            public const string BrowseAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c26";
            public const string VisitReaction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c27";
            public const string VisitStep = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c28";
            public const string VisitAction = "5b1a9c2e-1f3d-4e6a-9c0b-2d7f8a4e1c29";
        }

        const float ColumnWidth = 500f;
        const float RowHeight = 380f;
        const float FirstColumn = 150f;
        const float FirstRow = 176f;

        public static string KindAssetPath(string kindName)
        {
            return CivilAIPaths.GetAssetPath(KindFolder, kindName + ".asset");
        }

        public static string KindResourcesPath(string kindName)
        {
            return CivilAIPaths.GetResourcesPath(KindFolder + "/" + kindName);
        }

        public static InterruptKind LoadKind(string kindName)
        {
            return AssetDatabase.LoadAssetAtPath<InterruptKind>(KindAssetPath(kindName));
        }

        public static void CreateOrUpdate()
        {
            var windowShop = EnsureKind(WindowShopKind, "Window shop", AbandonTier.Polite, 0.72f, 45f);
            var watchPerformer = EnsureKind(WatchPerformerKind, "Watch performer", AbandonTier.Polite, 0.75f, 60f);
            var serveCustomer = EnsureKind(ServeCustomerKind, "Serve customer", AbandonTier.Firm, 0.95f, 0f);
            var visitShop = EnsureKind(VisitShopKind, "Visit the shop", AbandonTier.Polite, 0.74f, 90f);

            WriteReactiveTree(windowShop, watchPerformer, visitShop);
            WriteWorkTree(serveCustomer);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static InterruptKind EnsureKind(string kindName, string displayName, AbandonTier tier, float weight, float agentCooldownSeconds)
        {
            var existing = LoadKind(kindName);

            if (existing != null)
                return existing;

            ExampleSceneTooling.EnsureDirectory(CivilAIPaths.GetAssetPath(KindFolder));

            var kind = ScriptableObject.CreateInstance<InterruptKind>();
            var so = new SerializedObject(kind);
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("defaultTier").enumValueIndex = (int)tier;
            so.FindProperty("defaultWeight").floatValue = weight;
            so.FindProperty("agentCooldownSeconds").floatValue = agentCooldownSeconds;
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(kind, KindAssetPath(kindName));
            return kind;
        }

        static void WriteReactiveTree(InterruptKind windowShop, InterruptKind watchPerformer, InterruptKind visitShop)
        {
            var reactions = new DictionaryReaction();
            var steps = new DictionaryStep();
            var actions = new DictionaryAction();
            var layout = new List<string>();

            AddReaction(reactions, steps, actions, layout, 0, Ids.WatchReaction, Ids.WatchStep, Ids.WatchAction,
                "Watch performer", "Stand with the crowd for a while.", watchPerformer, "Watch", 8f);
            AddReaction(reactions, steps, actions, layout, 1, Ids.BrowseReaction, Ids.BrowseStep, Ids.BrowseAction,
                "Window shop", "Stop at the window and look in.", windowShop, "Browse", 5f);
            AddReaction(reactions, steps, actions, layout, 2, Ids.VisitReaction, Ids.VisitStep, Ids.VisitAction,
                "Visit the shop", "Stand at the counter long enough to be served.", visitShop, "Wait at the counter", CounterWaitSeconds);

            var folder = TreeAssetFolder("Reactive", ReactiveRepository);
            Save(CreateList<ReactionList>(list => list.nodes = reactions), folder, "ReactionList");
            Save(CreateList<StepList>(list => list.nodes = steps), folder, "StepList");
            Save(CreateList<ActionList>(list => list.nodes = actions), folder, "ActionList");
            WriteLayout("Reactive", ReactiveRepository, layout);
        }

        static void AddReaction(DictionaryReaction reactions, DictionaryStep steps, DictionaryAction actions, List<string> layout, int row,
            string reactionId, string stepId, string actionId, string name, string desc, InterruptKind kind, string stepName, float seconds)
        {
            var reaction = new Reaction { id = reactionId, name = name, desc = desc, kind = kind, iterator = NODE_ITERATOR.IN_ORDER, nodeConnectionData = Connect(stepId) };
            var step = new Step { id = stepId, name = stepName, desc = string.Empty, iterator = NODE_ITERATOR.IN_ORDER, nodeConnectionData = Connect(actionId) };

            reactions.Add(reaction.id, reaction);
            steps.Add(step.id, step);
            actions.Add(actionId, GoToInterruptTarget(actionId, seconds));

            Place(layout, row, reactionId, stepId, actionId);
        }

        static void WriteWorkTree(InterruptKind serveCustomer)
        {
            var jobs = new DictionaryJob();
            var duties = new DictionaryDuty();
            var tasks = new DictionaryDutyTask();
            var methods = new DictionaryTaskMethod();
            var actions = new DictionaryAction();
            var layout = new List<string>();

            jobs.Add(Ids.Shopkeeper, new Job
            {
                id = Ids.Shopkeeper,
                name = ShopkeeperJob,
                desc = "Tidies the shelves, and serves whoever comes to the counter.",
                startTime = 0f,
                endTime = 2400f,
                weighting = 0.7f,
                useGlobals = true,
                checkIn = false,
                iterator = NODE_ITERATOR.IN_ORDER,
                nodeConnectionData = Connect(Ids.RestockDuty, Ids.ServeDuty),
            });

            AddDutyChain(duties, tasks, methods, actions, layout, 0, Ids.RestockDuty, Ids.RestockTask, Ids.RestockMethod, Ids.RestockAction,
                "Restock shelves", "Tidy", null, LocateRandom(Ids.RestockAction, NameKey(ShelfKey), 4f));
            AddDutyChain(duties, tasks, methods, actions, layout, 1, Ids.ServeDuty, Ids.ServeTask, Ids.ServeMethod, Ids.ServeAction,
                "Serve customer", "Serve", serveCustomer, GoToInterruptTarget(Ids.ServeAction, 5f));

            jobs.Add(Ids.Stroller, new Job
            {
                id = Ids.Stroller,
                name = StrollerJob,
                desc = "Takes the air around the square, tree to tree.",
                startTime = 0f,
                endTime = 2400f,
                weighting = 0.7f,
                useGlobals = true,
                checkIn = false,
                iterator = NODE_ITERATOR.IN_ORDER,
                nodeConnectionData = Connect(Ids.StrollDuty),
            });

            AddDutyChain(duties, tasks, methods, actions, layout, 2, Ids.StrollDuty, Ids.StrollTask, Ids.StrollMethod, Ids.StrollAction,
                "Stroll", "Wander", null, LocateRandom(Ids.StrollAction, NameKey(TreeKey), 2f, reserve: true));

            layout.Add(LayoutLine(Ids.Shopkeeper, 0, 0));
            layout.Add(LayoutLine(Ids.Stroller, 0, 2));

            var folder = TreeAssetFolder("Work", WorkRepository);
            Save(CreateList<JobList>(list => list.nodes = jobs), folder, "JobList");
            Save(CreateList<DutyList>(list => list.nodes = duties), folder, "DutyList");
            Save(CreateList<DutyTaskList>(list => list.nodes = tasks), folder, "DutyTaskList");
            Save(CreateList<TaskMethodList>(list => list.nodes = methods), folder, "TaskMethodList");
            Save(CreateList<ActionList>(list => list.nodes = actions), folder, "ActionList");
            WriteLayout("Work", WorkRepository, layout);
        }

        static void AddDutyChain(DictionaryDuty duties, DictionaryDutyTask tasks, DictionaryTaskMethod methods, DictionaryAction actions, List<string> layout, int row,
            string dutyId, string taskId, string methodId, string actionId, string dutyName, string leafName, InterruptKind eventKind, Action action)
        {
            duties.Add(dutyId, new Duty { id = dutyId, name = dutyName, desc = string.Empty, eventKind = eventKind, iterator = NODE_ITERATOR.IN_ORDER, nodeConnectionData = Connect(taskId) });
            tasks.Add(taskId, new DutyTask { id = taskId, name = leafName, desc = string.Empty, iterator = NODE_ITERATOR.UNTIL_REQUIREMENT_MET, nodeConnectionData = Connect(methodId) });
            methods.Add(methodId, new TaskMethod { id = methodId, name = leafName, desc = string.Empty, iterator = NODE_ITERATOR.IN_ORDER, nodeConnectionData = Connect(actionId) });
            actions.Add(actionId, action);

            layout.Add(LayoutLine(dutyId, 1, row));
            layout.Add(LayoutLine(taskId, 2, row));
            layout.Add(LayoutLine(methodId, 3, row));
            layout.Add(LayoutLine(actionId, 4, row));
        }

        static Action GoToInterruptTarget(string id, float seconds)
        {
            return new Action(InterruptTravel.ActionType)
            {
                id = id,
                LookAt = LOOKING_TYPES.FACE_INTERRUPT_TARGET,
                itemSearch = new ItemSearch(),
                endpointBehaviour = Wait(seconds),
            };
        }

        static Action LocateRandom(string id, int nameKey, float seconds, bool reserve = false)
        {
            return new Action(ActionTypeId(LocateRandomActionName))
            {
                id = id,
                SetItemReserved = reserve,
                itemSearch = new ItemSearch(nameKey),
                endpointBehaviour = Wait(seconds),
            };
        }

        static EndpointBehaviour Wait(float seconds)
        {
            var endpoint = new EndpointBehaviour { lengthEnforcementMode = LENGTH_ENFORCEMENT_MODE.POINT };
            endpoint.SetLengthAim(seconds);
            return endpoint;
        }

        static NodeConnection[] Connect(params string[] childIds)
        {
            return childIds.Select(childId => new NodeConnection(childId, null)).ToArray();
        }

        static int NameKey(string key)
        {
            var id = Settings().GetItemNameCollection()?.GetId(key);

            if (!id.HasValue)
                throw new InvalidOperationException($"Item name key '{key}' is not in the module's item name collection.");

            return id.Value;
        }

        static int ActionTypeId(string actionName)
        {
            var collection = Resources.Load<ActionTypeCollection>(Settings().GetActionTypeCollectionRepository());

            if (collection == null || !collection.TryGetActionTypeId(actionName, out var id))
                throw new InvalidOperationException($"Action type '{actionName}' is not in the module's action type collection.");

            return id;
        }

        static CivilAIModuleSettings Settings()
        {
            return (CivilAIModuleSettings)SettingsLoader.GetModuleSettings();
        }

        static T CreateList<T>(System.Action<T> fill) where T : ScriptableObject
        {
            var list = ScriptableObject.CreateInstance<T>();
            fill(list);
            return list;
        }

        static void Save<T>(T list, string folder, string assetName) where T : ScriptableObject
        {
            var path = $"{folder}/{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            list.name = assetName;

            if (existing == null)
            {
                AssetDatabase.CreateAsset(list, path);
                return;
            }

            if (Comparable(list) != Comparable(existing))
            {
                EditorUtility.CopySerialized(list, existing);
                EditorUtility.SetDirty(existing);
            }

            UnityEngine.Object.DestroyImmediate(list);
        }

        // Managed reference ids are minted per instance, so they differ between two identical lists.
        static string Comparable(UnityEngine.Object asset)
        {
            return Regex.Replace(EditorJsonUtility.ToJson(asset), "\"rid\":\\s*-?\\d+", "\"rid\":0");
        }

        static string TreeAssetFolder(string treeType, string repository)
        {
            var folder = CivilAIPaths.GetAssetPath(CivilAIPaths.BehaviourTreeFolder, treeType, repository);
            ExampleSceneTooling.EnsureDirectory(folder);
            return folder;
        }

        static void WriteLayout(string treeType, string repository, List<string> lines)
        {
            var path = CivilAIPaths.GetAbsolutePath(CivilAIPaths.BehaviourTreeFolder, treeType, repository, "nodes.aiflowchart");
            var content = new List<string> { repository, $"V{SettingsLoader.GetVersion()}" };
            content.AddRange(lines);
            File.WriteAllText(path, string.Join(Environment.NewLine, content) + Environment.NewLine);
        }

        static void Place(List<string> layout, int row, params string[] ids)
        {
            for (int column = 0; column < ids.Length; column++)
                layout.Add(LayoutLine(ids[column], column, row));
        }

        static string LayoutLine(string id, int column, int row)
        {
            var culture = CultureInfo.InvariantCulture;
            var x = (FirstColumn + column * ColumnWidth).ToString(culture);
            var y = (FirstRow + row * RowHeight).ToString(culture);
            return $"{id}, {x}, {y}";
        }
    }
}
#endif

#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.Shared.Pause;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Agent.Inspector
{
    [CustomEditor(typeof(AgentService))]
    public class AgentInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        IModuleSettings moduleSettings;

        readonly AgentAnimationInspectorSection animationSection = new AgentAnimationInspectorSection();

        long refreshRate = 250;
        bool playModeBuilt;

        TextElement nameValueLabel;
        TextElement idValueLabel;
        TextElement actionTypeLabel;
        TextElement actionGoalLabel;
        TextElement actionMountLabel;
        TextElement actionWaitLabel;
        TextElement actionPOILabel;
        TextElement homeValueLabel;
        TextElement workplaceValueLabel;

        VisualElement actionWaitRow;
        VisualElement actionPOIRow;
        VisualElement controllerQueueSection;
        VisualElement workTreeSection;
        VisualElement needTreeSection;
        VisualElement needSection;
        VisualElement homeRow;
        VisualElement workplaceRow;
        VisualElement ownershipContent;

        ListView controllerQueueListView;
        ListView workTreeListView;
        ListView needTreeListView;
        ListView needDataListView;

        Button pauseResumeButton;

        IAgentService cachedService;

        public override VisualElement CreateInspectorGUI()
        {
            IAgentService service = (IAgentService)target;
            cachedService = service;

            moduleSettings = SettingsLoader.GetModuleSettings();

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service.gameObject);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            playModeBuilt = false;

            if (Application.isPlaying)
            {
                BuildPlayModeShell(service);
                playModeBuilt = true;
                UpdatePlayModeValues(service);
            }
            else
            {
                BuildEditModeShell(service);
            }

            inspector.schedule.Execute(UpdateAgentInspector).Every(refreshRate);

            return inspector;
        }

        void UpdateAgentInspector()
        {
            if (target == null) return;
            IAgentService service = (IAgentService)target;

            if (Application.isPlaying)
            {
                if (!playModeBuilt)
                {
                    body.Clear();
                    BuildPlayModeShell(service);
                    playModeBuilt = true;
                }
                UpdatePlayModeValues(service);
            }
            else
            {
                if (playModeBuilt)
                {
                    body.Clear();
                    BuildEditModeShell(service);
                    playModeBuilt = false;
                }
            }
        }

        void BuildEditModeShell(IAgentService service)
        {
            var element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            var title = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_TITLE);
            title.AddClasses("title01");
            element.Add(title);

            var desc = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_DESC);
            element.Add(desc);

            var configTitle = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_CONFIGURATION_TITLE);
            configTitle.AddClasses("title02", "groupBreak");
            element.Add(configTitle);

            var configSection = new VisualElement();
            configSection.AddClasses("ident01");

            var bespokeAgent = ((MonoBehaviour)service).GetComponent<BespokeAgent>();

            if (bespokeAgent == null)
            {
                configSection.Add(new HelpBox(AgentText.AGENT_INSPECTOR_NO_BESPOKE, HelpBoxMessageType.Warning));
            }
            else
            {
                var data = bespokeAgent.GetData();
                bool hasWorkplace = data?.GetBuildings(BUILDING_TYPE.WORKPLACE)?.Length > 0 && data.GetBuildings(BUILDING_TYPE.WORKPLACE)[0] != null;
                bool hasHome = data?.GetBuildings(BUILDING_TYPE.HOUSE)?.Length > 0 && data.GetBuildings(BUILDING_TYPE.HOUSE)[0] != null;

                if (!hasWorkplace)
                    configSection.Add(new HelpBox(BuildingText.BESPOKE_NO_WORKPLACE_WARNING, HelpBoxMessageType.Warning));
                if (!hasHome)
                    configSection.Add(new HelpBox(BuildingText.BESPOKE_NO_HOUSE_WARNING, HelpBoxMessageType.Warning));
                if (hasWorkplace && hasHome)
                    configSection.Add(new HelpBox(AgentText.AGENT_INSPECTOR_BESPOKE_READY, HelpBoxMessageType.Info));
            }

            element.Add(configSection);
            body.Add(element);
        }

        void BuildPlayModeShell(IAgentService service)
        {
            var root = new VisualElement();
            root.AddStyleSheets("Inspector/stylesheet.uss");

            var title = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_TITLE);
            title.AddClasses("title01");
            root.Add(title);

            root.Add(BuildIdentitySection());
            root.Add(BuildCurrentActionSection());
            root.Add(BuildControllerQueueSection(service));
            root.Add(BuildBehaviourTreesSection(service));
            root.Add(BuildNeedSection(service));
            root.Add(BuildOwnershipSection(service));
            root.Add(animationSection.Build());
            root.Add(BuildPauseButton());

            body.Add(root);
        }

        VisualElement BuildIdentitySection()
        {
            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_IDENTITY_TITLE, collapsed: true);
            foldout.AddClasses("groupBreak");

            var nameRow = new VisualElement();
            nameRow.AddClasses("valueRow");

            var nameLabel = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_NAME_LABEL);
            nameLabel.AddClasses("textOutlined");
            nameRow.Add(nameLabel);

            nameValueLabel = TextElements.CreateTextElement("");
            nameValueLabel.AddClasses("textOutlinedSpaced");
            nameRow.Add(nameValueLabel);

            nameRow.Add(CreateCopyButton(() => nameValueLabel.text));
            foldout.Add(nameRow);

            var row = new VisualElement();
            row.AddClasses("valueRow");

            var label = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_ID_LABEL);
            label.AddClasses("textOutlined");
            row.Add(label);

            idValueLabel = TextElements.CreateTextElement("");
            idValueLabel.AddClasses("textOutlinedSpaced");
            row.Add(idValueLabel);

            row.Add(CreateCopyButton(() => idValueLabel.text));

            foldout.Add(row);
            return foldout;
        }

        VisualElement BuildCurrentActionSection()
        {
            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_CURRENT_ACTION_TITLE, collapsed: true);
            foldout.tooltip = AgentText.AGENT_INSPECTOR_CURRENT_ACTION_TOOLTIP;
            foldout.AddClasses("groupBreak");

            var content = new VisualElement();
            content.AddClasses("ident01");

            actionTypeLabel = TextElements.CreateTextElement("");
            actionTypeLabel.AddClasses("textOutlined");
            content.Add(actionTypeLabel);

            actionGoalLabel = TextElements.CreateTextElement("");
            actionGoalLabel.AddClasses("textOutlined");
            content.Add(actionGoalLabel);

            actionMountLabel = TextElements.CreateTextElement("");
            actionMountLabel.AddClasses("textOutlined");
            content.Add(actionMountLabel);

            actionWaitRow = new VisualElement();
            actionWaitLabel = TextElements.CreateTextElement("");
            actionWaitLabel.AddClasses("textOutlined");
            actionWaitRow.Add(actionWaitLabel);
            actionWaitRow.style.display = DisplayStyle.None;
            content.Add(actionWaitRow);

            actionPOIRow = new VisualElement();
            actionPOILabel = TextElements.CreateTextElement("");
            actionPOILabel.AddClasses("textOutlined");
            actionPOIRow.Add(actionPOILabel);
            actionPOIRow.style.display = DisplayStyle.None;
            content.Add(actionPOIRow);

            foldout.Add(content);
            return foldout;
        }

        VisualElement BuildControllerQueueSection(IAgentService service)
        {
            controllerQueueSection = new VisualElement();

            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_CONTROLLER_QUEUE_TITLE, collapsed: true);
            foldout.tooltip = AgentText.AGENT_INSPECTOR_CONTROLLER_QUEUE_TOOLTIP;
            foldout.AddClasses("groupBreak");

            var controllerService = service.GetControllerService();
            var queue = controllerService?.GetControllerQueue();

            controllerQueueListView = ControllerQueueWidget.Create(
                queue ?? new AIControllerQueue()
            );
            controllerQueueListView.AddClasses("ident01");
            foldout.Add(controllerQueueListView);

            controllerQueueSection.Add(foldout);
            controllerQueueSection.style.display = controllerService != null ? DisplayStyle.Flex : DisplayStyle.None;

            return controllerQueueSection;
        }

        VisualElement BuildBehaviourTreesSection(IAgentService service)
        {
            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_TITLE, collapsed: true);
            foldout.AddClasses("groupBreak");

            var content = new VisualElement();
            content.AddClasses("ident01");

            var controllerService = service.GetControllerService();

            workTreeSection = new VisualElement();
            var workFoldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_TITLE, collapsed: true);
            workFoldout.tooltip = AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_TOOLTIP;
            workFoldout.AddClasses("title03");

            var workController = controllerService?.GetController(Behaviour.Utils.BehaviourType.Work);
            var workData = workController?.GetState();

            workTreeListView = BehaviourTreeWidget.Create(
                workData ?? new EmptyBehaviourTreeData(),
                moduleSettings,
                AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_NODE_TYPES
            );
            workFoldout.Add(workTreeListView);
            workTreeSection.Add(workFoldout);
            workTreeSection.style.display = workController != null ? DisplayStyle.Flex : DisplayStyle.None;
            content.Add(workTreeSection);

            needTreeSection = new VisualElement();
            var needFoldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_TITLE, collapsed: true);
            needFoldout.tooltip = AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_TOOLTIP;
            needFoldout.AddClasses("title03");

            var needController = controllerService?.GetController(Behaviour.Utils.BehaviourType.Need);
            var needData = needController?.GetState();

            needTreeListView = BehaviourTreeWidget.Create(
                needData ?? new EmptyBehaviourTreeData(),
                moduleSettings,
                AgentText.AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_NODE_TYPES
            );
            needFoldout.Add(needTreeListView);
            needTreeSection.Add(needFoldout);
            needTreeSection.style.display = needController != null ? DisplayStyle.Flex : DisplayStyle.None;
            content.Add(needTreeSection);

            foldout.Add(content);
            return foldout;
        }

        VisualElement BuildNeedSection(IAgentService service)
        {
            needSection = new VisualElement();

            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_NEED_DATA_TITLE, collapsed: true);
            foldout.tooltip = AgentText.AGENT_INSPECTOR_NEED_DATA_TOOLTIP;
            foldout.AddClasses("groupBreak");

            var controllerService = service.GetControllerService();
            var needApplicator = controllerService?.GetController(Behaviour.Utils.BehaviourType.Need) as NeedBehaviourApplicator;
            var needData = needApplicator?.GetNeedService()?.GetAll() ?? new INeedData[0];

            needDataListView = NeedDataWidget.Create(needData);
            needDataListView.AddClasses("ident01");
            foldout.Add(needDataListView);

            needSection.Add(foldout);

            bool showNeeds = SettingsLoader.NeedSystemEnabled() && needApplicator != null;
            needSection.style.display = showNeeds ? DisplayStyle.Flex : DisplayStyle.None;

            return needSection;
        }

        VisualElement BuildOwnershipSection(IAgentService service)
        {
            var foldout = Element.CreateFoldout(AgentText.AGENT_INSPECTOR_OWNERSHIP_TITLE, collapsed: true);
            foldout.AddClasses("groupBreak");

            ownershipContent = new VisualElement();
            ownershipContent.AddClasses("ident01");

            homeRow = new VisualElement();
            homeRow.AddClasses("valueRow");
            var homeLabel = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_HOME_LABEL);
            homeLabel.AddClasses("textOutlined");
            homeRow.Add(homeLabel);
            homeValueLabel = TextElements.CreateTextElement("");
            homeValueLabel.AddClasses("textOutlinedSpaced");
            homeRow.Add(homeValueLabel);
            homeRow.Add(CreateCopyButton(() => homeValueLabel.text));
            homeRow.Add(CreateSelectButton(() => GetBuildingGameObject(service, BUILDING_TYPE.HOUSE)));
            homeRow.style.display = DisplayStyle.None;
            ownershipContent.Add(homeRow);

            workplaceRow = new VisualElement();
            workplaceRow.AddClasses("valueRow");
            var workLabel = TextElements.CreateTextElement(AgentText.AGENT_INSPECTOR_WORKPLACE_LABEL);
            workLabel.AddClasses("textOutlined");
            workplaceRow.Add(workLabel);
            workplaceValueLabel = TextElements.CreateTextElement("");
            workplaceValueLabel.AddClasses("textOutlinedSpaced");
            workplaceRow.Add(workplaceValueLabel);
            workplaceRow.Add(CreateCopyButton(() => workplaceValueLabel.text));
            workplaceRow.Add(CreateSelectButton(() => GetBuildingGameObject(service, BUILDING_TYPE.WORKPLACE)));
            workplaceRow.style.display = DisplayStyle.None;
            ownershipContent.Add(workplaceRow);

            foldout.Add(ownershipContent);
            return foldout;
        }

        VisualElement BuildPauseButton()
        {
            pauseResumeButton = Element.CreateButton("Pause", () =>
            {
                if (cachedService == null) return;
                var ps = cachedService.GetPauseService();
                if (ps != null) ps.SetPaused(!ps.IsPaused());
            });
            pauseResumeButton.AddClasses("groupBreak");
            return pauseResumeButton;
        }

        void UpdatePlayModeValues(IAgentService service)
        {
            nameValueLabel.text = service.GetAgentState()?.GetDisplayName() ?? "";
            idValueLabel.text = service.GetID() ?? "";

            UpdateCurrentAction(service);
            UpdateControllerQueue(service);
            UpdateBehaviourTrees(service);
            UpdateNeedData(service);
            UpdateOwnership(service);
            animationSection.Update(service);
            UpdatePauseButton(service);
        }

        static string MountStatus(IAgentService service, BardTreeLtd.CivilAiSystem.Agent.IAgentActionProcessor processor, BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Action currentAction)
        {
            var status = $"Mount: {currentAction.mountRequirement}";

            if (processor.GetActionProcessState()?.AppliedMainActionLoop() == false
                && new BardTreeLtd.CivilAiSystem.Agent.MountReconciler().RequiresDismount(currentAction, service))
                status += " (dismounting first)";

            return status;
        }

        void UpdateCurrentAction(IAgentService service)
        {
            var processor = service.GetActionProcessor();
            var currentAction = processor?.GetAction();

            if (processor == null || moduleSettings == null)
            {
                actionTypeLabel.text = "Action state unavailable";
                actionGoalLabel.text = "";
                actionGoalLabel.style.display = DisplayStyle.None;
                actionMountLabel.style.display = DisplayStyle.None;
                actionWaitRow.style.display = DisplayStyle.None;
                actionPOIRow.style.display = DisplayStyle.None;
                return;
            }

            if (currentAction == null)
            {
                actionTypeLabel.text = "No Action";
                actionGoalLabel.text = "";
                actionGoalLabel.style.display = DisplayStyle.None;
                actionMountLabel.style.display = DisplayStyle.None;
                actionWaitRow.style.display = DisplayStyle.None;
                actionPOIRow.style.display = DisplayStyle.None;
                return;
            }

            var actionTypeCollection = Resources.Load<ActionTypeCollection>(moduleSettings.GetActionTypeCollectionRepository());
            var actionTypeName = currentAction.ActionType.ToString();
            if (actionTypeCollection != null)
            {
                var names = actionTypeCollection.GetActionTypeName();
                if (names != null && currentAction.ActionType >= 0 && currentAction.ActionType < names.Length)
                    actionTypeName = names[currentAction.ActionType];
            }

            actionTypeLabel.text = $"Type: {actionTypeName}";

            actionGoalLabel.text = $"Goal: {processor.GetActionProcessState()?.GetGoalLocation()}";
            actionGoalLabel.style.display = DisplayStyle.Flex;

            actionMountLabel.text = MountStatus(service, processor, currentAction);
            actionMountLabel.style.display = DisplayStyle.Flex;

            if (currentAction.endpointBehaviour != null)
            {
                string currentTime = Formatter.RemoveDecimalPlace(processor.GetMutationService()?.GetCurrentTime() ?? 0);

                if (currentAction.endpointBehaviour.poiAction == false)
                {
                    var lengthTime = currentAction.endpointBehaviour.GetWaitTime();
                    actionWaitLabel.text = $"Waiting Time: {currentTime}/{lengthTime}";
                    actionWaitRow.style.display = DisplayStyle.Flex;
                    actionPOIRow.style.display = DisplayStyle.None;
                }
                else
                {
                    var poi = processor.GetActionProcessState()?.GetGoalItem()?.poiActionCollection
                        .GetAllPOIs(new POISearch(currentAction.endpointBehaviour.actionId))
                        ?.FirstOrDefault();
                    var lengthTime = poi?.GetEndpointBehaviour()?.GetWaitTime() ?? 0;
                    actionWaitLabel.text = $"Waiting Time: {currentTime}/{lengthTime}";
                    actionWaitRow.style.display = DisplayStyle.Flex;

                    var poiActionCollection = moduleSettings.GetPOITypeGroupRepository()?.GetCollection("Action");
                    var poiActionKeys = poiActionCollection?.GetKeys();
                    var poiActionIndex = currentAction.endpointBehaviour.actionId;
                    var poiActionName = "Unknown";
                    if (poiActionKeys != null && poiActionIndex >= 0 && poiActionIndex < poiActionKeys.Length)
                        poiActionName = poiActionKeys[poiActionIndex];
                    actionPOILabel.text = $"POI Action: {poiActionName}";
                    actionPOIRow.style.display = DisplayStyle.Flex;
                }
            }
            else
            {
                actionWaitRow.style.display = DisplayStyle.None;
                actionPOIRow.style.display = DisplayStyle.None;
            }
        }

        void UpdateControllerQueue(IAgentService service)
        {
            var controllerService = service.GetControllerService();
            if (controllerService != null)
            {
                controllerQueueSection.style.display = DisplayStyle.Flex;
                var queue = controllerService.GetControllerQueue();
                if (queue != null)
                {
                    controllerQueueListView.itemsSource = queue.GetAll();
                    controllerQueueListView.RefreshItems();
                }
            }
            else
            {
                controllerQueueSection.style.display = DisplayStyle.None;
            }
        }

        void UpdateBehaviourTrees(IAgentService service)
        {
            var controllerService = service.GetControllerService();
            if (controllerService == null) return;

            var workController = controllerService.GetController(Behaviour.Utils.BehaviourType.Work);
            if (workController != null)
            {
                workTreeSection.style.display = DisplayStyle.Flex;
                var nodes = workController.GetState()?.GetNodes();
                if (nodes != null)
                {
                    workTreeListView.itemsSource = nodes;
                    workTreeListView.RefreshItems();
                }
            }
            else
            {
                workTreeSection.style.display = DisplayStyle.None;
            }

            var needController = controllerService.GetController(Behaviour.Utils.BehaviourType.Need);
            if (needController != null)
            {
                needTreeSection.style.display = DisplayStyle.Flex;
                var nodes = needController.GetState()?.GetNodes();
                if (nodes != null)
                {
                    needTreeListView.itemsSource = nodes;
                    needTreeListView.RefreshItems();
                }
            }
            else
            {
                needTreeSection.style.display = DisplayStyle.None;
            }
        }

        void UpdateNeedData(IAgentService service)
        {
            var controllerService = service.GetControllerService();
            var needApplicator = controllerService?.GetController(Behaviour.Utils.BehaviourType.Need) as NeedBehaviourApplicator;

            bool showNeeds = SettingsLoader.NeedSystemEnabled() && needApplicator != null;
            needSection.style.display = showNeeds ? DisplayStyle.Flex : DisplayStyle.None;

            if (showNeeds)
            {
                var needData = needApplicator.GetNeedService()?.GetAll();
                if (needData != null)
                {
                    needDataListView.itemsSource = needData;
                    needDataListView.RefreshItems();
                }
            }
        }

        void UpdateOwnership(IAgentService service)
        {
            var ownershipService = service.GetOwnershipService();
            if (ownershipService == null)
            {
                homeRow.style.display = DisplayStyle.None;
                workplaceRow.style.display = DisplayStyle.None;
                return;
            }

            try
            {
                var home = ownershipService.GetBuilding(BUILDING_TYPE.HOUSE);
                if (home != null)
                {
                    homeValueLabel.text = home.gameObject?.name ?? "Unknown";
                    homeRow.style.display = DisplayStyle.Flex;
                }
                else
                {
                    homeRow.style.display = DisplayStyle.None;
                }
            }
            catch
            {
                homeRow.style.display = DisplayStyle.None;
            }

            try
            {
                var workplace = ownershipService.GetBuilding(BUILDING_TYPE.WORKPLACE);
                if (workplace != null)
                {
                    workplaceValueLabel.text = workplace.gameObject?.name ?? "Unknown";
                    workplaceRow.style.display = DisplayStyle.Flex;
                }
                else
                {
                    workplaceRow.style.display = DisplayStyle.None;
                }
            }
            catch
            {
                workplaceRow.style.display = DisplayStyle.None;
            }
        }

        void UpdatePauseButton(IAgentService service)
        {
            var pauseService = service.GetPauseService();
            if (pauseService != null)
            {
                pauseResumeButton.text = pauseService.IsPaused() ? "Resume" : "Pause";
                pauseResumeButton.style.display = DisplayStyle.Flex;
            }
            else
            {
                pauseResumeButton.style.display = DisplayStyle.None;
            }
        }

        GameObject GetBuildingGameObject(IAgentService service, BUILDING_TYPE type)
        {
            try
            {
                var building = service.GetOwnershipService()?.GetBuilding(type);
                return building?.gameObject;
            }
            catch
            {
                return null;
            }
        }

        Button CreateCopyButton(Func<string> getValue)
        {
            var btn = new Button(() => GUIUtility.systemCopyBuffer = getValue());
            btn.text = "Copy";
            btn.tooltip = "Copy to clipboard";
            btn.AddClasses("copyButton");
            return btn;
        }

        Button CreateSelectButton(Func<GameObject> getTarget)
        {
            var btn = Element.CreateButton("Select", () =>
            {
                var go = getTarget();
                if (go != null)
                {
                    Selection.activeGameObject = go;
                    EditorGUIUtility.PingObject(go);
                }
            });
            btn.tooltip = "Select and ping in hierarchy";
            btn.AddClasses("selectButton");
            return btn;
        }

        class EmptyBehaviourTreeData : IBehaviourTreeData
        {
            public BaseNode[] GetNodes() => new BaseNode[0];
            public BaseNode GetNode(int id) => null;
            public Iterator[] GetIterators() => new Iterator[0];
            public Iterator GetIterator(int id) => null;
            public IBehaviourNodeData GetEntry(int id) => null;
            public bool SetEntry(int id, IBehaviourNodeData data) => false;
            public bool Reset() => false;
        }
    }
}
#endif

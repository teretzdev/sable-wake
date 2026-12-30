#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.Shared.Utils.Editor.Flowchart;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class FlowchartWindow : EditorWindow
    {
        private FlowchartEditorMode currentMode = FlowchartEditorMode.WORK;
        private UIToolkitFlowchartGraph graphView;
        private ToolbarWidget toolbarWidget;
        private int toolbarChildNumber;
        private bool isTearingDown;
        private bool isReloading;

        // Single-instance window, so a constant prefix is identity enough. It only has to keep this
        // window's session keys apart from the Dialogue editor's.
        private readonly FlowchartWindowSessionState sessionState = new FlowchartWindowSessionState(
            new EditorSessionStateStore(), "CivilAiFlowchartWindow.");


        [MenuItem("BardTreeLtd/Civil AI/Behaviour Tree Editor", false, 0)]
        public static void Open()
        {
            GetWindow<FlowchartWindow>("Behaviour Tree Editor");
        }

        private void OnEnable()
        {
            isTearingDown = false;
            isReloading = false;

            // -= before += because Clear() used to route through OnEnable; keeping the pair explicit
            // means a stray second call cannot leave the window subscribed twice.
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;

            if (!CanDisplayGraphView())
            {
                // Leave the session state alone -- the module settings may simply not have imported
                // yet, and the tree is still worth restoring once they do.
                DisplayWarning();
                return;
            }

            // Read before BuildUi: currentMode decides which controller UpdateMode() builds, and
            // setting it afterwards would mean going through SetFlowchartMode, which auto-saves and
            // clears its way over the very thing being restored.
            FlowchartRestoreState restore = sessionState.Load();

            if (restore.ShouldRestore)
            {
                currentMode = (FlowchartEditorMode)restore.Mode;
            }

            BuildUi();

            if (restore.ShouldRestore)
            {
                // Deferred: importing reads ScriptableObjects off disk, and the reload tick is not a
                // safe moment to ask the AssetDatabase for anything.
                EditorApplication.delayCall += () => RestoreAfterReload(restore);
            }
        }

        /// <summary>Notes that the window is about to go away for a recompile rather than for good.</summary>
        /// <remarks>
        /// OnDisable fires the same way for a domain reload, a window the user closed and the editor
        /// quitting, and only the first of those should come back. Unity raises this before OnDisable,
        /// so it is the one place the difference is visible.
        /// </remarks>
        private void OnBeforeAssemblyReload()
        {
            isReloading = true;
        }

        /// <summary>Builds the window's contents: the canvas, the toolbar and the stylesheet.</summary>
        /// <remarks>
        /// Split out of OnEnable because Clear() rebuilds the window from scratch and used to call
        /// OnEnable to do it. That re-ran everything OnEnable owns once per clear, which was already
        /// wasteful and becomes wrong once OnEnable owns a domain-reload subscription.
        /// </remarks>
        private void BuildUi()
        {
            AddGraphView();
            AddToolbar();
            AddStyles();
            UpdateToolbar();
        }

        void OnDisable()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            isTearingDown = true;

            if (!CanDisplayGraphView())
            {
                return;
            }

            // Captured while the graph is still live. AutoSave below can delete the snapshot, and the
            // teardown after it takes the graph away entirely.
            FlowchartRestoreState state = new FlowchartRestoreState
            {
                Mode = (int)currentMode,
                GroupName = graphView?.GetGroupName() ?? string.Empty,
                Pan = graphView?.PanOffset ?? Vector2.zero,
                Zoom = graphView?.ZoomLevel ?? 1f
            };
            bool hasNodes = graphView != null && graphView.HasNodes();

            AutoSave();
            sessionState.Save(isReloading, hasNodes, state);

            // Deliberately not Clear(): that rebuilds the canvas and the toolbar an instant before
            // the domain is thrown away, and blanks the group name on its way through.
            rootVisualElement?.Clear();
            graphView = null;
            toolbarWidget = null;
        }

        /// <summary>Puts the tree, the group and the viewport back after a recompile.</summary>
        /// <remarks>
        /// The nodes come from the snapshot AutoSave wrote on the way out -- the same one the Load
        /// Previous button reads -- so nothing about the tree has to survive the reload in memory.
        /// </remarks>
        private void RestoreAfterReload(FlowchartRestoreState restore)
        {
            if (this == null || graphView == null)
            {
                return;
            }

            CloseOrphanedRequirementWindows();

            if (!TempSnapshotExists())
            {
                sessionState.Erase();
                UpdateLoadPreviousButton();
                return;
            }

            bool hasLayout = TempLayoutExists();

            graphView.ClearNodes();

            // setGroupName: false because the snapshot lives under a folder named for the mode, not
            // for the repository the user actually opened. reportErrors: false because a snapshot
            // that turns out to be empty is not worth an error the user did not ask for.
            ImportNodesV2.Import(graphView, "System/Temp", graphView.GetModeController().GetPath(), false, false);

            if (!graphView.HasNodes())
            {
                // Nothing came back. Drop the state rather than retrying a dead snapshot every
                // recompile from here on.
                sessionState.Erase();
                UpdateLoadPreviousButton();
                return;
            }

            graphView.SetGroupName(restore.GroupName);
            UpdateLoadPreviousButton();

            if (!hasLayout)
            {
                // Without nodes.aiflowchart every node imports to the origin in one heap, and putting
                // the old viewport back would just frame the heap.
                graphView.AutoLayoutAll();
                return;
            }

            // Deferred once more: culling gives up while the canvas has no resolved size, so applying
            // the transform before layout has run would leave every node hidden.
            rootVisualElement.schedule.Execute(
                () => graphView?.SetViewTransform(restore.Pan, restore.Zoom)).StartingIn(0);
        }

        /// <summary>Closes requirement windows left over from before the reload.</summary>
        /// <remarks>
        /// They are EditorWindows, so they outlive the reload, but the node and graph they point at
        /// do not -- and the graph's own list of them went with it, so it cannot do the closing. Left
        /// open they would write edits into a tree that has already been replaced.
        /// </remarks>
        private void CloseOrphanedRequirementWindows()
        {
            foreach (RequirementWindow widget in Resources.FindObjectsOfTypeAll<RequirementWindow>())
            {
                if (widget != null && !graphView.GetRequirementWidgets().Contains(widget))
                {
                    widget.Close();
                }
            }
        }

        public IModuleSettings GetModuleSettings()
        {
            return GetModule();
        }

        private IModuleSettings GetModule()
        {
            return SettingsLoader.GetModuleSettings();
        }

        private bool CanDisplayGraphView()
        {
            return SettingsLoader.GetModuleSettings()?.GetItemNameCollection() != null
                && SettingsLoader.GetModuleSettings()?.GetItemSizeCollection() != null
                && SettingsLoader.GetModuleSettings()?.GetItemTypeCollection() != null;
        }

        private void DisplayWarning()
        {
            rootVisualElement.Clear();
            rootVisualElement.Add(HelpBoxElements.CreateItemPropertiesCollectionMissingWarning());
        }

        private void AddGraphView()
        {
            UpdateMode();
            graphView.StretchToParentSize();
            rootVisualElement.Add(graphView);
        }

        private void ChangeGraphView()
        {
            AutoSave();
            UpdateMode();

            graphView.StretchToParentSize();

            string civilGroup = graphView.GetModeController().GetPath();

            Clear();
            // ImportNodesV2.Import(graphView, "System/Temp", civilGroup, false);

            UpdateSaveButton();
            UpdateLoadPreviousButton();
        }

        public void UpdateSaveButton()
        {
            if (graphView.GetGroupName() == "")
            {
                toolbarWidget.ToggleButton("Save", false);
            }
            else
            {
                toolbarWidget.ToggleButton("Save", true);
            }

            UpdateToolbar();
        }

        public void UpdateLoadPreviousButton()
        {
            if (toolbarWidget != null)
            {
                toolbarWidget.ToggleButton("Load Previous", TempSnapshotExists());
                UpdateToolbar();
            }
        }

        /// <summary>Whether AutoSave has a snapshot on disk for the current mode.</summary>
        /// <remarks>
        /// Shared by the Load Previous button and by the restore that runs after a domain reload, so
        /// the two cannot disagree about whether there is anything to load.
        /// </remarks>
        private bool TempSnapshotExists()
        {
            if (graphView == null)
            {
                return false;
            }

            string fileAddress = Path.Combine(
                SettingsLoader.GetResourceAbsolutePath(),
                SettingsLoader.GetBehaviourTreeFolderName(),
                "System",
                "Temp",
                graphView.GetModeController().GetPath(),
                "ActionList.asset");

            return File.Exists(fileAddress);
        }

        /// <summary>Whether the snapshot carries node positions as well as node data.</summary>
        private bool TempLayoutExists()
        {
            if (graphView == null)
            {
                return false;
            }

            string fileAddress = Path.Combine(
                SettingsLoader.GetResourceAbsolutePath(),
                SettingsLoader.GetBehaviourTreeFolderName(),
                "System",
                "Temp",
                graphView.GetModeController().GetPath(),
                "nodes.aiflowchart");

            return File.Exists(fileAddress);
        }

        public IFlowchartEditorGraph GetGraphViewFlowchart()
        {
            return graphView;
        }

        public IFlowchartEditorGraph GetGraphViewFlowchart(FlowchartEditorMode flowchartEditorMode)
        {
            SetFlowchartMode(flowchartEditorMode);
            return graphView;
        }

        public FlowchartEditorMode GetFlowchartMode()
        {
            return currentMode;
        }

        public ToolbarWidget GetToolbar()
        {
            return toolbarWidget;
        }

        public void SetFlowchartMode(FlowchartEditorMode mode)
        {
            currentMode = mode;
            ChangeGraphView();
        }

        private void UpdateMode()
        {
            IFlowchartExporter flowchartExporter = new ExportNodesV2(new IOFileHelper());

            switch (currentMode)
            {
                case FlowchartEditorMode.WORK:
                    graphView = new UIToolkitFlowchartGraph(this, new WorkSystemController(flowchartExporter));
                    break;
                case FlowchartEditorMode.NEED:
                    graphView = new UIToolkitFlowchartGraph(this, new NeedSystemController(flowchartExporter));
                    break;
                case FlowchartEditorMode.REACTIVE:
                    graphView = new UIToolkitFlowchartGraph(this, new ReactiveSystemController(flowchartExporter));
                    break;
            }

        }

        private void UpdateToolbar()
        {
            var toolbar = toolbarWidget.GetToolbar();
            rootVisualElement.Insert(toolbarChildNumber, toolbar);
        }

        private void AddToolbar()
        {
            toolbarWidget = new ToolbarWidget();
            toolbarWidget.Create(this);

            if(graphView?.GetGroupName() == "")
            {
                toolbarWidget.ToggleButton("Save", false);
            }

            var toolbar = toolbarWidget.GetToolbar();

            rootVisualElement.Add(toolbar);
            toolbarChildNumber = rootVisualElement.childCount - 1;

            UpdateLoadPreviousButton();
        }

        private void AddStyles()
        {
            rootVisualElement.AddStyleSheets("Flowchart/V2/DSVariables.uss");
        }

        public void LoadPrevious()
        {
            Clear();
            ImportNodesV2.Import(graphView, "System/Temp", graphView.GetModeController().GetPath(), false);
            graphView.SetGroupName(GetCurrentRepositoryName());
        }

        private string GetCurrentRepositoryName()
        {
            IModuleSettings moduleSettings = GetModuleSettings();

            if (moduleSettings == null)
            {
                return string.Empty;
            }

            switch (currentMode)
            {
                case FlowchartEditorMode.WORK:
                    return moduleSettings.GetWorkBehaviourRepository() ?? string.Empty;
                case FlowchartEditorMode.NEED:
                    return moduleSettings.GetNeedBehaviourRepository() ?? string.Empty;
                case FlowchartEditorMode.REACTIVE:
                    return (moduleSettings as CivilAIModuleSettings)?.GetReactiveBehaviourRepository() ?? string.Empty;
                default:
                    return string.Empty;
            }
        }

        public void Clear()
        {
            if (isTearingDown)
            {
                return;
            }

            // A blank canvas is what the user just asked for, so do not hand it back a tree on the
            // next recompile.
            sessionState.Erase();

            // Copied before the rebuild. BuildUi() replaces graphView, so by the time the windows
            // are closed below they belong to the graph being thrown away, not the new one -- and
            // reading the list off the new graph, as this used to, closes nothing at all.
            List<RequirementWindow> openRequirementWindows =
                new List<RequirementWindow>(graphView.GetRequirementWidgets());

            graphView.NotifyExtensionsOnClear();

            rootVisualElement.Clear();
            graphView.ClearNodes();
            BuildUi();

            graphView.SetGroupName("");
            toolbarWidget.ToggleButton("Save", false);
            UpdateToolbar();

            foreach (RequirementWindow widget in openRequirementWindows)
            {
                if (widget != null)
                {
                    widget.Close();
                }
            }
        }

        public void AutoSave()
        {
            if (graphView == null)
            {
                return;
            }

            if (graphView.HasNodes())
            {
                graphView.GetModeController().GetExporter().Export(graphView, "System/Temp", graphView.GetModeController().GetPath());
            }
            else
            {
                string fileAddress = Path.Combine(
                    SettingsLoader.GetResourceAbsolutePath(),
                    SettingsLoader.GetBehaviourTreeFolderName(),
                    "System",
                    "Temp",
                    graphView.GetModeController().GetPath());
                if (Directory.Exists(fileAddress))
                {
                    Directory.Delete(fileAddress, true);
                }
            }

            List<RequirementWindow> widgets = graphView.GetRequirementWidgets();

            if (widgets != null)
            {
                foreach (RequirementWindow widget in graphView.GetRequirementWidgets())
                {
                    if (widget != null)
                    {
                        widget.Close();
                    }
                }
            }
        }
    }
}
#endif

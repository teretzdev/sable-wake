#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.Nodes;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    /// <summary>
    /// The behaviour flowchart canvas, on plain UI Toolkit.
    /// </summary>
    /// <remarks>
    /// Replaces the GraphView the editor used to be built on. Same shape as the Dialogue
    /// system's canvas: a transformed VisualElement for pan and zoom, nodes as absolutely
    /// positioned children, and edges painted in generateVisualContent from the connections the
    /// nodes hold rather than existing as objects in their own right.
    ///
    /// Connections are made by clicking the source node's exit dot and then the target's entry
    /// dot. GraphView's drag-a-wire-between-ports is gone deliberately: every node here has
    /// exactly one entry and one exit, so there was never a port to choose between.
    /// </remarks>
    public sealed partial class UIToolkitFlowchartGraph : VisualElement, IFlowchartEditorGraph
    {
        const float MinZoom = 0.25f;
        const float MaxZoom = 2.0f;

        readonly FlowchartWindow window;
        readonly Controller modeController;
        readonly VisualElement canvas = new VisualElement();
        readonly EdgeLayer edgeLayer;
        readonly VisualElement nodeLayer = new VisualElement();
        readonly VisualElement selectionBox = new VisualElement();
        readonly List<FlowchartNodeElement> nodes = new List<FlowchartNodeElement>();

        // Every edge is resolved by id on every repaint, so the lookup cannot be a scan.
        readonly Dictionary<string, FlowchartNodeElement> nodesById = new Dictionary<string, FlowchartNodeElement>();
        readonly HashSet<FlowchartNodeElement> selectedNodes = new HashSet<FlowchartNodeElement>();
        readonly Dictionary<FlowchartNodeElement, Vector2> nodeDragStartPositions = new Dictionary<FlowchartNodeElement, Vector2>();
        readonly List<RequirementWindow> requirementWidgets = new List<RequirementWindow>();
        readonly List<string> nodeCreationTypes = new List<string>();

        List<IFlowchartNodeExtension> nodeExtensions;
        string flowchartGroupName = string.Empty;
        Vector2 pan;
        Vector2 panStart;
        Vector2 pointerStartGraph;
        Vector2 nodeDragStartCanvas;
        Vector2 selectionStartCanvas;
        float zoom = 1f;
        bool panning;
        bool selecting;
        bool selectionDragEnabled = true;
        FlowchartNodeElement pendingConnectionSource;
        FlowchartNodeElement selectedEdgeParent;
        string selectedEdgeChildId;

        public UIToolkitFlowchartGraph(FlowchartWindow flowchartWindow, Controller mode)
        {
            window = flowchartWindow;
            modeController = mode;

            style.flexGrow = 1;
            style.backgroundColor = FlowchartPalette.Canvas;
            style.overflow = Overflow.Hidden;
            focusable = true;

            edgeLayer = new EdgeLayer(this);

            canvas.style.position = UnityEngine.UIElements.Position.Absolute;
            canvas.style.left = 0;
            canvas.style.top = 0;
            canvas.style.width = 6000;
            canvas.style.height = 4000;
            canvas.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(0), 0f);

            StretchLayer(edgeLayer);
            edgeLayer.pickingMode = PickingMode.Ignore;
            StretchLayer(nodeLayer);

            selectionBox.style.position = UnityEngine.UIElements.Position.Absolute;
            selectionBox.style.borderLeftWidth = 1;
            selectionBox.style.borderRightWidth = 1;
            selectionBox.style.borderTopWidth = 1;
            selectionBox.style.borderBottomWidth = 1;
            selectionBox.style.borderLeftColor = FlowchartPalette.SelectionBoxBorder;
            selectionBox.style.borderRightColor = FlowchartPalette.SelectionBoxBorder;
            selectionBox.style.borderTopColor = FlowchartPalette.SelectionBoxBorder;
            selectionBox.style.borderBottomColor = FlowchartPalette.SelectionBoxBorder;
            selectionBox.style.backgroundColor = FlowchartPalette.SelectionBox;
            selectionBox.style.display = DisplayStyle.None;
            selectionBox.pickingMode = PickingMode.Ignore;

            canvas.Add(edgeLayer);
            canvas.Add(nodeLayer);
            Add(canvas);
            Add(selectionBox);

            RegisterCallback<WheelEvent>(OnWheel);
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            RegisterCallback<KeyDownEvent>(OnKeyDown);
            RegisterCallback<GeometryChangedEvent>(_ => InvalidateCulling());
            generateVisualContent += OnGenerateVisualContent;
            this.AddManipulator(new ContextualMenuManipulator(BuildGraphContextMenu));

            UpdateCanvasTransform();

            modeController.AddManipulator(this);
        }

        static void StretchLayer(VisualElement layer)
        {
            layer.style.position = UnityEngine.UIElements.Position.Absolute;
            layer.style.left = 0;
            layer.style.top = 0;
            layer.style.width = Length.Percent(100);
            layer.style.height = Length.Percent(100);
        }

        public IModuleSettings GetModuleSettings()
        {
            return window?.GetModuleSettings();
        }

        public Controller GetModeController()
        {
            return modeController;
        }

        public FlowchartWindow GetFlowchartWindow()
        {
            return window;
        }

        public string GetGroupName()
        {
            return flowchartGroupName ?? string.Empty;
        }

        public void SetGroupName(string groupName)
        {
            flowchartGroupName = (groupName ?? string.Empty)
                .Replace("Inactive/", string.Empty)
                .Replace("Temp/", string.Empty)
                .Replace("JobSystem", string.Empty)
                .Replace("NeedSystem", string.Empty);

            window?.UpdateSaveButton();
        }

        #region Node creation

        /// <summary>
        /// Registers a node type in the canvas's right-click menu.
        /// </summary>
        /// <remarks>
        /// The mode controllers call this once per type they own. Under GraphView each call built
        /// a separate ContextualMenuManipulator that was then added to the graph; here the types
        /// are collected and one menu is built from them, so the entries keep a stable order.
        /// </remarks>
        public IManipulator CreateNodeContextualMenu(string type)
        {
            if (!nodeCreationTypes.Contains(type))
            {
                nodeCreationTypes.Add(type);
            }

            return null;
        }

        public void AddManipulatorToFlowchart(IManipulator manipulator)
        {
            if (manipulator != null)
            {
                this.AddManipulator(manipulator);
            }
        }

        public IFlowchartEditorNode CreateNode(string type, Vector2 position, string nodeName, BaseNode nodeData, bool shouldDraw = true)
        {
            var typeText = modeController.GetObjectType(type);
            var nodeType = Type.GetType(typeText);

            if (nodeType == null)
            {
                Debug.LogWarning($"No node class found for '{typeText}'.");
                return null;
            }

            object[] parameters;

            if (nodeData != null)
            {
                var copied = ImportNodesV2.CopyObject(nodeData);
                copied.nodeConnectionData = ImportNodesV2.CopyNodeConnection(copied);
                parameters = new object[] { this, position, copied };
            }
            else
            {
                parameters = new object[] { this, position };
            }

            var node = (IFlowchartEditorNode)Activator.CreateInstance(nodeType, args: parameters);

            if (shouldDraw)
            {
                node.Draw();
            }

            node.SetupLocalWeightingState();

            return node;
        }

        public void AddNode(IFlowchartEditorNode node)
        {
            if (node is not FlowchartNodeElement element || nodes.Contains(element))
            {
                return;
            }

            nodes.Add(element);
            nodesById[element.NodeId] = element;
            nodeLayer.Add(element);
            element.AttachToGraph(this);

            // Only the node just added can have pushed the canvas out, so grow for that one
            // rather than measuring every node -- importing a tree calls this once per node.
            GrowCanvasFor(element);
            InvalidateCulling();
            RefreshView();
        }

        #endregion

        #region Connections

        public void Connect(string parentId, string childId)
        {
            var parent = FindElement(parentId);

            if (parent == null || FindElement(childId) == null)
            {
                return;
            }

            parent.AddConnectionTo(childId);
            RefreshView();
        }

        public void Disconnect(string parentId, string childId)
        {
            FindElement(parentId)?.RemoveConnection(childId);
            RefreshView();
        }

        internal void DisconnectIncoming(FlowchartNodeElement node)
        {
            if (node == null)
            {
                return;
            }

            foreach (var parent in nodes)
            {
                parent.RemoveConnection(node.NodeId);
            }

            RefreshView();
        }

        internal void DisconnectOutgoing(FlowchartNodeElement node)
        {
            if (node == null)
            {
                return;
            }

            foreach (var childId in node.NodeConnections.Select(connection => connection.GetEntryID()).ToArray())
            {
                node.RemoveConnection(childId);
            }

            RefreshView();
        }

        /// <summary>
        /// Whether a parent node type will accept a child of the given type.
        /// </summary>
        /// <remarks>
        /// Unchanged from the GraphView graph, including reaching the rule by reflection: each
        /// node class declares its own static CheckConnectionAllowed. Under GraphView this ran
        /// while a wire was being dragged, through GetCompatiblePorts. It now runs when the
        /// second dot is clicked, which is the only moment a connection is actually proposed.
        /// </remarks>
        // Resolved once per node type. The rule is asked for every node on screen each time a
        // connection is started or cancelled, and GetMethod is far too slow to repeat that often.
        static readonly Dictionary<Type, System.Reflection.MethodInfo> ConnectionRules =
            new Dictionary<Type, System.Reflection.MethodInfo>();

        static readonly Dictionary<Type, string> ConnectionRuleNames = new Dictionary<Type, string>();

        public bool CheckConnectionAllowed(Type parent, Type child)
        {
            return CheckConnectionAllowed(parent, ConnectionRuleName(child));
        }

        static string ConnectionRuleName(Type type)
        {
            if (!ConnectionRuleNames.TryGetValue(type, out var name))
            {
                name = type.ToString().Split(".").Last().Replace("Node", string.Empty);
                ConnectionRuleNames[type] = name;
            }

            return name;
        }

        bool CheckConnectionAllowed(Type parent, string childName)
        {
            if (!ConnectionRules.TryGetValue(parent, out var method))
            {
                method = parent.GetMethod("CheckConnectionAllowed");
                ConnectionRules[parent] = method;

                if (method == null)
                {
                    Debug.LogWarning("Node (" + parent + ") has no CheckConnectionAllowed function");
                }
            }

            if (method == null)
            {
                return false;
            }

            object[] parameters = { childName };

            return (bool)method.Invoke(null, parameters);
        }

        #endregion

        #region Lookups

        public IEnumerable<IFlowchartEditorNode> GetNodes()
        {
            foreach (var node in nodes)
            {
                if (node is IFlowchartEditorNode editorNode)
                {
                    yield return editorNode;
                }
            }
        }

        public IFlowchartEditorNode FindNodebyID(string id)
        {
            return FindElement(id) as IFlowchartEditorNode;
        }

        public IFlowchartEditorNode[] FindNodesOfType(string type)
        {
            return GetNodes().Where(node => node.GetNodeType() == type).ToArray();
        }

        internal FlowchartNodeElement FindElement(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            return nodesById.TryGetValue(id, out var node) ? node : null;
        }

        internal bool HasIncomingConnection(string nodeId)
        {
            return nodes.Any(node => node.NodeConnections.Any(connection => connection.GetEntryID() == nodeId));
        }

        internal IEnumerable<FlowchartNodeElement> Elements => nodes;

        #endregion

        #region Editor plumbing

        public void OnItemKeyChange()
        {
            foreach (var node in FindNodesOfType("Action"))
            {
                (node as ActionNode)?.UpdateItemField();
            }
        }

        public Vector2 GetLocalMousePosition(Vector2 mousePosition, bool isSearchWindow = false)
        {
            var position = mousePosition;

            if (isSearchWindow && window != null)
            {
                position = window.rootVisualElement.ChangeCoordinatesTo(
                    window.rootVisualElement.parent,
                    mousePosition - window.position.position);
            }

            return GraphToCanvas(position);
        }

        public void RemoveDraggableSelector()
        {
            selectionDragEnabled = false;
        }

        public void AddDraggableSelector()
        {
            selectionDragEnabled = true;
        }

        public void AddRequirementWidget(RequirementWindow widget)
        {
            if (widget != null && !requirementWidgets.Contains(widget))
            {
                requirementWidgets.Add(widget);
            }
        }

        public List<RequirementWindow> GetRequirementWidgets()
        {
            return requirementWidgets;
        }

        public void CloseOnOrderWidgetRequirementInfo()
        {
            foreach (var widget in requirementWidgets)
            {
                if (widget != null && widget.IsOnOrderWidget())
                {
                    widget.Close();
                }
            }
        }

        /// <summary>
        /// No-op: the canvas is styled inline.
        /// </summary>
        /// <remarks>
        /// The GraphView stylesheets keyed off class names GraphView put on its own elements, so
        /// they stopped applying the moment the node stopped being a GraphView node. Kept on the
        /// interface because the window still calls it, and a canvas that wants a sheet later has
        /// somewhere to load one.
        /// </remarks>
        public void AddStyles()
        {
        }

        /// <summary>Empties the canvas, the way the window's Clear expects.</summary>
        public void ClearNodes()
        {
            foreach (var node in nodes.ToArray())
            {
                node.RemoveFromHierarchy();
            }

            nodes.Clear();
            nodesById.Clear();
            selectedNodes.Clear();
            nodeDragStartPositions.Clear();
            pendingConnectionSource = null;
            ClearSelectedEdge();
            RefreshView();
        }

        public bool HasNodes()
        {
            return nodes.Count > 0;
        }

        #endregion

        #region Extensions

        public List<IFlowchartNodeExtension> GetNodeExtensions()
        {
            if (nodeExtensions != null)
            {
                return nodeExtensions;
            }

            nodeExtensions = new List<IFlowchartNodeExtension>();

            foreach (var type in TypeCache.GetTypesDerivedFrom<IFlowchartNodeExtension>())
            {
                if (type.IsAbstract || type.IsInterface)
                {
                    continue;
                }

                try
                {
                    nodeExtensions.Add((IFlowchartNodeExtension)Activator.CreateInstance(type));
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Failed to instantiate flowchart node extension {type.Name}: {e.Message}");
                }
            }

            return nodeExtensions;
        }

        public void NotifyExtensionsOnExport(string fileAddress)
        {
            NotifyExtensions(extension => extension.OnExport(fileAddress, this), "export");
        }

        public void NotifyExtensionsOnImport(string fileAddress)
        {
            NotifyExtensions(extension => extension.OnImport(fileAddress, this), "import");
        }

        public void NotifyExtensionsOnClear()
        {
            NotifyExtensions(extension => extension.OnClear(), "clear");
        }

        void NotifyExtensions(Action<IFlowchartNodeExtension> notify, string stage)
        {
            foreach (var extension in GetNodeExtensions())
            {
                try
                {
                    notify(extension);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Extension {extension.GetType().Name} failed on {stage}: {e.Message}");
                }
            }
        }

        #endregion

        void BuildGraphContextMenu(ContextualMenuPopulateEvent evt)
        {
            if (evt.target is not VisualElement target || IsChildOfNode(target))
            {
                return;
            }

            var canvasPosition = GraphToCanvas(EventLocalToGraph(target, evt.localMousePosition));

            foreach (var type in nodeCreationTypes)
            {
                var nodeType = type;

                evt.menu.AppendAction($"Create Node/{nodeType}", _ =>
                {
                    var node = CreateNode(nodeType, canvasPosition, nodeType, null);

                    if (node != null)
                    {
                        AddNode(node);
                    }
                });
            }

            evt.menu.AppendSeparator();
            evt.menu.AppendAction("Auto Layout/All", _ => AutoLayoutAll());
            evt.menu.AppendAction(
                "Auto Layout/Selected",
                _ => AutoLayoutSelected(),
                _ => selectedNodes.Count > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
        }
    }
}
#endif

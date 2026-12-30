#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    /// <summary>
    /// The chrome a node draws itself into, on a plain UI Toolkit canvas.
    /// </summary>
    /// <remarks>
    /// Keeps the container names GraphView's Node used -- titleContainer, extensionContainer and
    /// the rest -- because the six node types build their bodies against them and there is no
    /// reason to churn that. What it does not keep is ports as connection endpoints: a port here
    /// is a dot you click to start or finish a connection, and the edges are painted by the graph
    /// from the connections a node already holds.
    ///
    /// Everything about a node's *content* stays on the node subclasses. This is layout, drag,
    /// selection and hit-testing only.
    /// </remarks>
    public abstract class FlowchartNodeElement : VisualElement
    {
        /// <summary>
        /// Wide enough for the connections list, whose row is a 20px rank, a 100px id and a
        /// 100px requirement button, inside the node's own padding.
        /// </summary>
        public const float DefaultWidth = 380f;

        protected readonly VisualElement mainContainer = new VisualElement();
        protected readonly VisualElement titleContainer = new VisualElement();
        protected readonly VisualElement inputContainer = new VisualElement();
        protected readonly VisualElement outputContainer = new VisualElement();
        protected readonly VisualElement extensionContainer = new VisualElement();

        readonly VisualElement inputPort = new VisualElement();
        readonly VisualElement outputPort = new VisualElement();

        UIToolkitFlowchartGraph graph;
        bool dragging;
        bool expanded = true;

        protected FlowchartNodeElement()
        {
            style.position = UnityEngine.UIElements.Position.Absolute;
            style.width = DefaultWidth;
            style.paddingLeft = 8;
            style.paddingRight = 8;
            style.paddingTop = 6;
            style.paddingBottom = 6;
            style.backgroundColor = FlowchartPalette.NodeBackground;
            style.borderTopLeftRadius = 4;
            style.borderTopRightRadius = 4;
            style.borderBottomLeftRadius = 4;
            style.borderBottomRightRadius = 4;

            SetSelected(false);

            titleContainer.style.flexDirection = FlexDirection.Row;
            titleContainer.style.alignItems = Align.Center;
            titleContainer.style.marginBottom = 4;

            ConfigurePort(inputPort, FlowchartPalette.InputPort);
            ConfigurePort(outputPort, FlowchartPalette.OutputPort);

            inputContainer.style.position = UnityEngine.UIElements.Position.Absolute;
            inputContainer.style.left = -6;
            inputContainer.style.top = 10;
            inputContainer.Add(inputPort);

            outputContainer.style.position = UnityEngine.UIElements.Position.Absolute;
            outputContainer.style.right = -6;
            outputContainer.style.top = 10;
            outputContainer.Add(outputPort);

            mainContainer.Add(titleContainer);
            mainContainer.Add(extensionContainer);

            Add(mainContainer);
            Add(inputContainer);
            Add(outputContainer);

            inputPort.RegisterCallback<PointerDownEvent>(OnInputPortDown);
            outputPort.RegisterCallback<PointerDownEvent>(OnOutputPortDown);

            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            RegisterCallback<MouseCaptureOutEvent>(OnMouseCaptureOut);
            RegisterCallback<GeometryChangedEvent>(_ => graph?.RefreshView());

            this.AddManipulator(new ContextualMenuManipulator(BuildContextualMenu));
        }

        #region What a node must tell the canvas

        /// <summary>The node's id as the connections address it.</summary>
        public abstract string NodeId { get; }

        public abstract List<FlowchartConnection> NodeConnections { get; }

        /// <summary>Records a connection to <paramref name="childId"/>, drawing the edge.</summary>
        public abstract void AddConnectionTo(string childId);

        public abstract void RemoveConnection(string childId);

        public abstract void UpdateConnectionsWidget(bool collapsed = false);

        /// <summary>The text the flowchart's search box matches this node against. May be null.</summary>
        public virtual string GetSearchText()
        {
            return null;
        }

        /// <summary>False for nodes that are only ever leaves, so the exit port is hidden.</summary>
        public virtual bool CanCreateOutgoingConnections()
        {
            return true;
        }

        public virtual bool CanAcceptIncomingConnections()
        {
            return true;
        }

        #endregion

        #region Canvas placement

        internal UIToolkitFlowchartGraph Graph => graph;

        internal void AttachToGraph(UIToolkitFlowchartGraph owner)
        {
            graph = owner;
            RefreshConnectionState();
        }

        /// <summary>Top-left on the canvas.</summary>
        public Vector2 NodePosition
        {
            get => new Vector2(style.left.value.value, style.top.value.value);
            set
            {
                style.left = value.x;
                style.top = value.y;
                graph?.RefreshView();
            }
        }

        Vector2 lastKnownSize = new Vector2(DefaultWidth, 120f);

        /// <summary>
        /// The node's size on the canvas, remembered from the last time it was laid out.
        /// </summary>
        /// <remarks>
        /// A node scrolled off the canvas is hidden outright, and resolvedStyle reports zero for
        /// a hidden element. Edge anchors and auto layout both need a size regardless, so the
        /// last real measurement is kept.
        /// </remarks>
        public Vector2 NodeSize
        {
            get
            {
                if (resolvedStyle.width > 0f && resolvedStyle.height > 0f)
                {
                    lastKnownSize = new Vector2(resolvedStyle.width, resolvedStyle.height);
                }

                return lastKnownSize;
            }
        }

        /// <summary>Where an incoming edge lands. Left-middle -- these trees read left to right.</summary>
        internal Vector2 InputAnchor
        {
            get
            {
                var position = NodePosition;
                return new Vector2(position.x, position.y + 16f);
            }
        }

        internal Vector2 OutputAnchor
        {
            get
            {
                var position = NodePosition;
                return new Vector2(position.x + NodeSize.x, position.y + 16f);
            }
        }

        #endregion

        #region GraphView-shaped surface the node bodies use

        /// <summary>Whether the node body below the title is shown.</summary>
        public bool Expanded
        {
            get => expanded;
            set
            {
                expanded = value;
                extensionContainer.style.display = expanded ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        /// <summary>
        /// Present so node bodies that rebuild themselves keep reading the way they did under
        /// GraphView. A UI Toolkit node re-lays out on its own, so this only repaints the edges.
        /// </summary>
        public void RefreshExpandedState()
        {
            graph?.RefreshView();
        }

        /// <summary>
        /// The node's name. Kept lowercase because that is what GraphView's Node called it and
        /// the node types already assign to it.
        /// </summary>
        public string title
        {
            get => name;
            set => name = value;
        }

        /// <summary>Holds the child-order dropdown, which used to sit inside the exit port.</summary>
        protected void SetTitleAccessory(VisualElement accessory)
        {
            if (titleAccessory != null)
            {
                titleAccessory.RemoveFromHierarchy();
            }

            titleAccessory = accessory;

            if (accessory != null)
            {
                mainContainer.Insert(mainContainer.IndexOf(titleContainer) + 1, accessory);
            }
        }

        VisualElement titleAccessory;

        public bool Movable { get; set; } = true;

        public virtual void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            evt.menu.AppendAction("Disconnect Input Connections", _ => graph?.DisconnectIncoming(this));
            evt.menu.AppendAction("Disconnect Output Connections", _ => graph?.DisconnectOutgoing(this));
            evt.menu.AppendSeparator();
            evt.menu.AppendAction("Delete", _ => graph?.DeleteNode(this));
        }

        #endregion

        #region Selection and connection affordances

        internal void SetSelected(bool value)
        {
            var color = value ? FlowchartPalette.Selected : FlowchartPalette.NodeBorder;
            var width = value ? 2 : 1;

            style.borderLeftColor = color;
            style.borderRightColor = color;
            style.borderTopColor = color;
            style.borderBottomColor = color;
            style.borderLeftWidth = width;
            style.borderRightWidth = width;
            style.borderTopWidth = width;
            style.borderBottomWidth = width;
        }

        internal void RefreshConnectionState()
        {
            outputContainer.style.display = CanCreateOutgoingConnections() ? DisplayStyle.Flex : DisplayStyle.None;

            if (graph == null)
            {
                return;
            }

            outputPort.style.backgroundColor = graph.IsPendingConnectionSource(this)
                ? FlowchartPalette.Selected
                : FlowchartPalette.OutputPort;

            inputPort.style.backgroundColor = graph.CanConnectFrom(this)
                ? FlowchartPalette.InputPort
                : FlowchartPalette.PortDisabled;
        }

        static void ConfigurePort(VisualElement port, Color color)
        {
            port.style.width = 12;
            port.style.height = 12;
            port.style.borderTopLeftRadius = 6;
            port.style.borderTopRightRadius = 6;
            port.style.borderBottomLeftRadius = 6;
            port.style.borderBottomRightRadius = 6;
            port.style.backgroundColor = color;
            port.tooltip = "Click the exit dot, then the entry dot of the node to connect to.";
        }

        void OnOutputPortDown(PointerDownEvent evt)
        {
            if (evt.button != 0)
            {
                return;
            }

            graph?.StartConnection(this);
            evt.StopPropagation();
        }

        void OnInputPortDown(PointerDownEvent evt)
        {
            if (evt.button != 0)
            {
                return;
            }

            graph?.CompleteConnection(this);
            evt.StopPropagation();
        }

        #endregion

        #region Drag

        void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.button != 0 || graph == null)
            {
                return;
            }

            var additive = evt.ctrlKey || evt.commandKey || evt.shiftKey;
            var wasSelected = graph.IsNodeSelected(this);

            graph.CapturePointerStart(graph.WorldToGraph(evt.position));

            if (additive)
            {
                graph.SelectNode(this, true);

                if (!graph.IsNodeSelected(this))
                {
                    evt.StopPropagation();
                    return;
                }
            }
            else if (!wasSelected)
            {
                graph.SelectNode(this, false);
            }

            if (!Movable)
            {
                evt.StopPropagation();
                return;
            }

            graph.BeginNodeDrag(this);
            dragging = true;
            PointerCaptureHelper.CapturePointer(this, evt.pointerId);
            evt.StopPropagation();
        }

        void OnPointerMove(PointerMoveEvent evt)
        {
            if (!dragging)
            {
                return;
            }

            graph.DragSelectedNodes(graph.WorldToGraph(evt.position));
            evt.StopPropagation();
        }

        void OnPointerUp(PointerUpEvent evt)
        {
            if (!dragging)
            {
                return;
            }

            graph.DragSelectedNodes(graph.WorldToGraph(evt.position));
            EndDrag(evt.pointerId);
            evt.StopPropagation();
        }

        void OnMouseCaptureOut(MouseCaptureOutEvent evt)
        {
            if (dragging)
            {
                EndDrag(PointerId.mousePointerId);
            }
        }

        void EndDrag(int pointerId)
        {
            dragging = false;

            if (PointerCaptureHelper.HasPointerCapture(this, pointerId))
            {
                PointerCaptureHelper.ReleasePointer(this, pointerId);
            }

            graph.EndNodeDrag();
        }

        #endregion
    }

    /// <summary>
    /// The colours the canvas paints with.
    /// </summary>
    /// <remarks>
    /// Inline rather than in a stylesheet, matching how the Dialogue system's canvas is styled.
    /// The GraphView-era sheets keyed off class names GraphView itself put on the node, so they
    /// stopped meaning anything once the node stopped being a GraphView node.
    /// </remarks>
    public static class FlowchartPalette
    {
        public static readonly Color Canvas = new Color(0.08f, 0.08f, 0.09f, 1f);
        public static readonly Color NodeBackground = new Color(0.12f, 0.12f, 0.13f, 1f);
        public static readonly Color NodeBorder = new Color(0.28f, 0.28f, 0.3f, 1f);
        public static readonly Color Selected = new Color(1f, 0.72f, 0.2f, 1f);
        public static readonly Color InputPort = new Color(0.32f, 0.5f, 0.75f, 1f);
        public static readonly Color OutputPort = new Color(0.45f, 0.75f, 0.45f, 1f);
        public static readonly Color PortDisabled = new Color(0.25f, 0.25f, 0.27f, 1f);
        public static readonly Color Edge = new Color(0.56f, 0.68f, 0.85f, 0.95f);
        public static readonly Color Grid = new Color(1f, 1f, 1f, 0.06f);
        public static readonly Color SelectionBox = new Color(0.2f, 0.45f, 1f, 0.12f);
        public static readonly Color SelectionBoxBorder = new Color(0.35f, 0.6f, 1f, 1f);
        public static readonly Color SectionDivider = new Color(0.25f, 0.25f, 0.27f, 1f);
    }
}
#endif

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Iterators;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using System.Linq;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.Shared.Requirements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public abstract class Node : FlowchartNodeElement, IFlowchartEditorNode
    {
        protected UIToolkitFlowchartGraph graphView;
        private Color defaultBackgroundColour;
        protected BaseNode data;

        protected Guid id;
        protected List<FlowchartConnection> uiConnections;
        protected VisualElement customDataContainer = new VisualElement();
        protected readonly VisualElement weightingSlot = new VisualElement();
        protected readonly VisualElement connectionsSlot = new VisualElement();

        protected List<RequirementWindow> requirementWidgets = new List<RequirementWindow>();

        public Node(UIToolkitFlowchartGraph graphView, Vector2 position, string nodeName, BaseNode nodeData = null)
        {

            if(nodeData != null)
            {
                data = (BaseNode)nodeData;
                id = Guid.Parse(nodeData.id);
            }
            else
            {
                data =  new BaseNode();
                id = Guid.NewGuid();
            }

           
            uiConnections = new List<FlowchartConnection>();

            NodePosition = position;

            this.graphView = graphView;
            defaultBackgroundColour = new Color(29f / 255f, 29f / 255f, 30f / 255f);

            mainContainer.AsNodeSurface();
            extensionContainer.AsNodeExtension();

        }

        public void SetupLocalWeightingState()
        {
            bool setting = false;

            if (GetIterator() == NODE_ITERATOR.WEIGHTING_BASED || GetIterator() == NODE_ITERATOR.UNTIL_REQUIREMENT_WEIGHTING_BASED)
            {
                setting = true;
            }

            UpdateLocalWeightingInUse(setting);
        }

        public void UpdateLocalWeightingInUse(bool value)
        {
            foreach (var connection in uiConnections)
            {
                Node candidate = (Node)graphView.FindNodebyID(connection.entryId);
                candidate.SetLocalWeightingEnabled(value);
            }
        }

        public Vector2 Position
        {
            get => NodePosition;
            set => NodePosition = value;
        }

        Guid cachedIdSource;
        string cachedNodeId;

        /// <summary>
        /// The node's id as a string, cached.
        /// </summary>
        /// <remarks>
        /// Guid.ToString allocates, and this is read once per candidate on every id lookup and
        /// once per edge on every repaint -- enough to show up as GC pressure while panning a
        /// large tree. Node types assign id in their own constructors, after this class's, so
        /// the cache is keyed on the guid rather than filled once.
        /// </remarks>
        public override string NodeId
        {
            get
            {
                if (cachedNodeId == null || cachedIdSource != id)
                {
                    cachedIdSource = id;
                    cachedNodeId = id.ToString();
                }

                return cachedNodeId;
            }
        }

        public override List<FlowchartConnection> NodeConnections => uiConnections;

        public void SetLocalWeightingEnabled(bool value)
        {
            WeightingSection(value);
        }

        public virtual void Draw()
        {
            string typeName = GetType().ToString().Split(".").Last().Replace("Node", "");

            VisualElement titleBox = new VisualElement();

            /* TITLE CONTAINER */
            TextElement title = TextElements.CreateTextElement(typeName);

            title.AsDataContainer();
                
            titleContainer.Insert(0, title);
        }

        public virtual void HeaderSection(BaseNode data)
        {
            if (titleContainer.childCount > 1)
            {
                titleContainer.RemoveAt(1);
            }

            VisualElement headerElement = NodeGroup.CreateHeaderTitle(data.id, "");
            titleContainer.Insert(1, headerElement);
        }

        #region Actions

        public void DisconnectAllPorts()
        {
            graphView.DisconnectIncoming(this);
            graphView.DisconnectOutgoing(this);
        }

        public static bool CheckConnectionAllowed(string childType)
        {
            return false;
        }

        #endregion

        #region Connections

        bool acceptsIncoming = true;
        bool createsOutgoing = true;

        /// <summary>
        /// Declares which ends this node connects on, and hangs the child-order dropdown off the
        /// exit end.
        /// </summary>
        /// <remarks>
        /// The dropdown used to sit inside the exit Port, which is why it is created here rather
        /// than with the rest of the node body. With ports reduced to dots on the canvas it moves
        /// to the title row, where it still reads as belonging to this node's outgoing edges.
        /// </remarks>
        protected void Connections(BaseNode data, bool entry, bool exit)
        {
            acceptsIncoming = entry;
            createsOutgoing = exit;

            if (!exit)
            {
                return;
            }

            DropdownField iterator = EditorSystem.Utilities.Elements.Element.CreateDropDownField((int)data.iterator, "", System.Enum.GetNames(typeof(NODE_ITERATOR)), callback =>
            {
                data.iterator = (NODE_ITERATOR)System.Enum.Parse(typeof(NODE_ITERATOR), callback.newValue);
                HeaderSection(data);
                SetupLocalWeightingState();
            });

            iterator.tooltip = "The order this node's children are taken in.";
            iterator.style.minWidth = 130;
            iterator.style.marginBottom = 4;

            SetTitleAccessory(iterator);
            RefreshConnectionState();
        }

        public override bool CanAcceptIncomingConnections()
        {
            return acceptsIncoming;
        }

        public override bool CanCreateOutgoingConnections()
        {
            return createsOutgoing;
        }

        public override void UpdateConnectionsWidget(bool collapsed = false)
        {
            if (connectionsSlot.parent == null)
                return;

            connectionsSlot.Clear();
            connectionsSlot.Add(NodeGroup.CreateUIConnections(this, graphView, collapsed));
        }

        public void AddConnection(Guid childNode, string nodeType, bool createEdges = false, bool skipAddingToUIConnections = false, bool connectionListCollapsed = false)
        {
            if (!skipAddingToUIConnections)
            {
                foreach (var entry in uiConnections)
                {
                    if (entry.entryId == childNode.ToString())
                    {
                        return;
                    }
                }

                uiConnections.Add(new FlowchartConnection(childNode));
            }

            // createEdges used to mean "and build the Edge object". The canvas paints edges
            // straight from uiConnections, so there is nothing left to build -- only the widget
            // that lists them, and the weighting state that depends on the child count.
            if (createEdges)
            {
                UpdateConnectionsWidget(connectionListCollapsed);
                SetupLocalWeightingState();
            }
        }

        public override void AddConnectionTo(string childId)
        {
            if (Guid.TryParse(childId, out Guid parsed))
            {
                AddConnection(parsed, null, true);
            }
        }

        public void UpdateConnection(string id, RequirementCollection requirementCollection)
        {
            for (int i = 0; i < uiConnections.Count; i++)
            {
                if (uiConnections[i].GetEntryID().ToString() == id)
                {
                    uiConnections[i].SetRequirementCollection(requirementCollection);
                }
            }
            UpdateConnectionsWidget();
        }

        public override void RemoveConnection(string id)
        {
            // Only rebuild if something actually went. Deleting a node asks every node on the
            // canvas to drop a connection, and all but a couple of them have nothing to drop.
            if (uiConnections.RemoveAll(connection => connection.GetEntryID() == id) == 0)
            {
                return;
            }

            UpdateConnectionsWidget();
        }

        public List<FlowchartConnection> GetConnections()
        {
            return uiConnections;
        }

        public void AddConnections(Behaviours.Data.NodeConnection[] newConnections)
        {
            List<FlowchartConnection> newUiConnections = new List<FlowchartConnection>();

            foreach(Behaviours.Data.NodeConnection currentConnection in newConnections)
            {
                FlowchartConnection candidate = new FlowchartConnection(
                    Guid.Parse(currentConnection.GetGuid()), 
                    currentConnection.GetRequirementData()
                );

                newUiConnections.Add(candidate);
            }

            uiConnections = newUiConnections;
        }

        /// <summary>Links this node to its children once the whole tree has been created.</summary>
        /// <remarks>
        /// Refreshes once for the whole set rather than once per child. Rebuilding the
        /// connection list means discarding a Foldout and a ListView and building new ones, and
        /// the weighting pass touches every child again, so doing it per child made importing a
        /// node quadratic in how many children it has.
        /// </remarks>
        public void SetupConnection(IFlowchartEditorGraph flowchart)
        {
            if (data?.nodeConnectionData == null)
            {
                return;
            }

            var linkedAny = false;

            foreach (Behaviours.Data.NodeConnection connection in data.nodeConnectionData)
            {
                if (graphView.FindNodebyID(connection.GetGuid()) != null)
                {
                    linkedAny = true;
                }
            }

            if (linkedAny)
            {
                UpdateConnectionsWidget(true);
                SetupLocalWeightingState();
            }
        }

        #endregion

        #region Weighting

        protected void GlobalWeightingChange(float value, bool updateChildren = true)
        {
            if (data.SetGlobalWeighting(value))
            {
                UpdateGlobalWeightingChildren(value);
            }
        }

        protected void LocalWeightingChange(float value)
        {
            if (data.SetLocalWeighting(value))
            {
                UpdateLocalWeightingChildren(value);
            }
        }

        void UpdateGlobalWeightingChildren(float value)
        {
            for(int i = 0; i < uiConnections.Count; i++)
            {
                Node linkNode = (Node)graphView.FindNodebyID(uiConnections[i].GetEntryID());
                linkNode.GlobalWeightingChange(value);
                linkNode.WeightingSection();
            }
        }

        void UpdateLocalWeightingChildren(float value)
        {
            for (int i = 0; i < uiConnections.Count; i++)
            {
                Node linkNode = (Node)graphView.FindNodebyID(uiConnections[i].entryId);
                linkNode.LocalWeightingChange(value);
                linkNode.WeightingSection();
            }
        }

        #endregion

        public virtual bool IsStartingNode()
        {
            return !graphView.HasIncomingConnection(NodeId);
        }

        #region Mouse Movement Control
        
        public void SetStatic()
        {
            Movable = false;
        }

        public void SetMovable()
        {
            Movable = true;
        }
        #endregion

        #region Extensions

        protected List<VisualElement> extensionSections = new List<VisualElement>();

        protected void AddExtensionSections()
        {
            foreach (var ext in graphView.GetNodeExtensions())
            {
                try
                {
                    var section = ext.CreateNodeSection(id.ToString(), GetNodeType());
                    if (section != null)
                    {
                        extensionSections.Add(section);
                        customDataContainer.Add(section);
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Extension {ext.GetType().Name} failed creating section for {GetNodeType()}: {e.Message}");
                }
            }
        }

        #endregion

        #region Base Data

        public virtual void WeightingSection(bool localWeightingShown = true)
        {
            weightingSlot.Clear();
            weightingSlot.Add(NodeGroup.CreateWeightingElement(
                localWeightingShown,
                data.GetGlobalWeighting(),
                data.GetLocalWeighting(),
                callback => GlobalWeightingChange(callback.newValue),
                callback => LocalWeightingChange(callback.newValue)));
        }

        public abstract string GetName();

        /// <summary>The text the flowchart's search box matches against.</summary>
        /// <remarks>
        /// Kept apart from GetName because that feeds connection list titles and the workplace
        /// requirement picker, where a node's name has to mean one specific thing. Search wants
        /// everything someone might reasonably type, which for most node types is the name and
        /// the description together. May be null.
        /// </remarks>
        public override string GetSearchText()
        {
            return GetName();
        }

        public Guid GetId()
        {
            return id;
        }

        public string GetNodeType()
        {
            return GetType().ToString().Split(".").Last().Replace("Node", "");
        }

        public abstract NODE_ITERATOR GetIterator();

        public abstract BaseNode GetData();

        public List<string> GetConnectionEntryIDs()
        {
            List<string> connections = new List<string>();

            foreach (var connection in uiConnections)
            {
                connections.Add(connection.GetEntryID().ToString());
            }

            return connections;
        }

        public List<RequirementWindow> GetRequirementDataOfConnections()
        {
            List<RequirementWindow> requirementData = new List<RequirementWindow>();

            foreach (RequirementWindow widget in requirementWidgets)
            {
                requirementData.Add(widget);
            }

            return requirementData;
        }

        public void AddRequirements(Behaviours.Data.NodeConnection[] nodeConnections)
        {
            if(uiConnections == null)
            {
                uiConnections = new List<FlowchartConnection>();
            }

            if (nodeConnections != null)
            {
                foreach (var connection in nodeConnections)
                {
                    uiConnections.Add(new FlowchartConnection(Guid.Parse(connection.GetGuid()), connection.GetRequirementData()));
                }
            }
        }

        #endregion
    }
}
#endif

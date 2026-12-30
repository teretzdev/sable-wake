#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.Shared.Module;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    /// <summary>
    /// What the flowchart's consumers -- the mode controllers, import, export and the node
    /// extensions -- actually need from the graph.
    /// </summary>
    /// <remarks>
    /// Deliberately free of UnityEditor.Experimental.GraphView. GraphView is still experimental
    /// in 6000.3 and Unity has shipped GraphToolkit as its successor, so the graph is going to be
    /// rebuilt on a plain UI Toolkit canvas the way the Dialogue system's already is. Naming only
    /// this interface means that swap is a change of which class the window constructs, rather
    /// than a rewrite of everything that talks to it.
    ///
    /// <see cref="GraphViewFlowchart"/> implements this today and still derives from GraphView;
    /// the members that only make sense there -- ports, edges, GraphElement -- stay off this
    /// interface on purpose.
    /// </remarks>
    public interface IFlowchartEditorGraph
    {
        IModuleSettings GetModuleSettings();

        IManipulator CreateNodeContextualMenu(string type);

        void AddManipulatorToFlowchart(IManipulator manipulator);

        Controller GetModeController();

        FlowchartWindow GetFlowchartWindow();

        string GetGroupName();

        void SetGroupName(string groupName);

        #region Actions

        IFlowchartEditorNode CreateNode(string type, Vector2 position, string nodeName, BaseNode nodeData, bool shouldDraw = true);

        /// <summary>Puts a node the graph created onto the canvas.</summary>
        /// <remarks>
        /// Replaces GraphView's AddElement, which took anything drawable. Only nodes are ever
        /// added from outside the graph -- edges are drawn from the connections a node holds.
        /// </remarks>
        void AddNode(IFlowchartEditorNode node);

        void OnItemKeyChange();

        Vector2 GetLocalMousePosition(Vector2 mousePosition, bool isSearchWindow = false);

        bool CheckConnectionAllowed(Type parent, Type child);

        void RemoveDraggableSelector();

        void AddDraggableSelector();

        void AddRequirementWidget(RequirementWindow widget);

        List<RequirementWindow> GetRequirementWidgets();

        void CloseOnOrderWidgetRequirementInfo();

        #endregion

        #region Styling

        void AddStyles();

        /// <summary>Repaints the canvas after something off-graph changed its contents.</summary>
        void RefreshView();

        #endregion

        #region Nodes

        IEnumerable<IFlowchartEditorNode> GetNodes();

        IFlowchartEditorNode FindNodebyID(string id);

        IFlowchartEditorNode[] FindNodesOfType(string type);

        #endregion

        #region Extensions

        List<IFlowchartNodeExtension> GetNodeExtensions();

        void NotifyExtensionsOnExport(string fileAddress);

        void NotifyExtensionsOnImport(string fileAddress);

        void NotifyExtensionsOnClear();

        #endregion
    }

    /// <summary>
    /// What the flowchart's consumers need from a node on it.
    /// </summary>
    /// <remarks>
    /// The concrete node types (JobNode, NeedNode, ActionNode and friends) are unchanged, so
    /// export still reaches them with OfType and reads their data directly. This interface
    /// carries only what is common.
    /// </remarks>
    public interface IFlowchartEditorNode
    {
        Guid GetId();

        string GetNodeType();

        string GetName();

        BaseNode GetData();

        /// <summary>
        /// Top-left of the node on the canvas.
        /// </summary>
        /// <remarks>
        /// GraphView addressed this as a Rect through GetPosition/SetPosition, but nothing ever
        /// wanted the size -- layout export reads x and y, and import writes them.
        /// </remarks>
        Vector2 Position { get; set; }

        List<FlowchartConnection> GetConnections();

        List<string> GetConnectionEntryIDs();

        void AddRequirements(Behaviours.Data.NodeConnection[] nodeConnections);

        void SetupConnection(IFlowchartEditorGraph flowchart);

        void UpdateConnectionsWidget(bool collapsed = false);

        void SetupLocalWeightingState();

        void Draw();
    }
}
#endif

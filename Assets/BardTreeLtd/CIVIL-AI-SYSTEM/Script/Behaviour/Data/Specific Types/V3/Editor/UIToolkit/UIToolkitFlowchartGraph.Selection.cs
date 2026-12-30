#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    public sealed partial class UIToolkitFlowchartGraph
    {
        internal bool HasSelectedEdge(FlowchartNodeElement parent, string childId)
        {
            return selectedEdgeParent == parent && selectedEdgeChildId == childId;
        }

        internal bool CanConnectFrom(FlowchartNodeElement node)
        {
            if (node == null || !node.CanAcceptIncomingConnections())
            {
                return false;
            }

            if (pendingConnectionSource == null || pendingConnectionSource == node)
            {
                return true;
            }

            return CheckConnectionAllowed(pendingConnectionSource.GetType(), node.GetType());
        }

        internal bool IsPendingConnectionSource(FlowchartNodeElement node)
        {
            return pendingConnectionSource == node;
        }

        internal bool IsNodeSelected(FlowchartNodeElement node)
        {
            return selectedNodes.Contains(node);
        }

        internal void SelectNode(FlowchartNodeElement node, bool additive)
        {
            Focus();
            ClearSelectedEdge();

            if (!additive)
            {
                ClearNodeSelection();
            }

            if (additive && selectedNodes.Contains(node))
            {
                selectedNodes.Remove(node);
                node.SetSelected(false);
                return;
            }

            selectedNodes.Add(node);
            node.SetSelected(true);
        }

        #region Dragging nodes

        internal void BeginNodeDrag(FlowchartNodeElement node)
        {
            if (!selectionDragEnabled)
            {
                return;
            }

            if (!selectedNodes.Contains(node))
            {
                SelectNode(node, false);
            }

            nodeDragStartCanvas = GraphToCanvas(pointerStartGraph);
            nodeDragStartPositions.Clear();

            foreach (var selected in selectedNodes)
            {
                if (selected.Movable)
                {
                    nodeDragStartPositions[selected] = selected.NodePosition;
                }
            }
        }

        internal void DragSelectedNodes(Vector2 graphPosition)
        {
            if (!selectionDragEnabled || nodeDragStartPositions.Count == 0)
            {
                return;
            }

            var delta = GraphToCanvas(graphPosition) - nodeDragStartCanvas;

            foreach (var entry in nodeDragStartPositions)
            {
                entry.Key.NodePosition = entry.Value + delta;
            }

            RefreshView();
        }

        internal void EndNodeDrag()
        {
            if (nodeDragStartPositions.Count > 0)
            {
                EnsureCanvasFitsNodes();
                InvalidateCulling();
            }

            nodeDragStartPositions.Clear();
        }

        #endregion

        #region Making connections

        internal void StartConnection(FlowchartNodeElement source)
        {
            if (source == null || !source.CanCreateOutgoingConnections())
            {
                return;
            }

            pendingConnectionSource = pendingConnectionSource == source ? null : source;
            RefreshNodeConnectionState();
        }

        internal void CompleteConnection(FlowchartNodeElement target)
        {
            if (pendingConnectionSource == null || pendingConnectionSource == target || target == null)
            {
                return;
            }

            var rejection = DescribeRejectedConnection(pendingConnectionSource, target);

            if (rejection != null)
            {
                ConnectionWarningPresenter(ConnectionWarningTitle, rejection);
                return;
            }

            Connect(pendingConnectionSource.NodeId, target.NodeId);
            pendingConnectionSource = null;
            RefreshNodeConnectionState();
        }

        internal const string ConnectionWarningTitle = "Connection not allowed";

        internal Action<string, string> ConnectionWarningPresenter { get; set; } =
            (title, message) => EditorUtility.DisplayDialog(title, message, "OK");

        internal string DescribeRejectedConnection(FlowchartNodeElement source, FlowchartNodeElement target)
        {
            var sourceType = source.GetType();
            var sourceName = ConnectionRuleName(sourceType);
            var targetName = ConnectionRuleName(target.GetType());
            var targetTakesConnections = target.CanAcceptIncomingConnections();

            if (targetTakesConnections && CheckConnectionAllowed(sourceType, targetName))
            {
                return null;
            }

            var message = new StringBuilder();

            message.AppendLine(targetTakesConnections
                ? $"{sourceName} nodes cannot connect to {targetName} nodes."
                : $"{targetName} nodes start a tree, so nothing can connect into them.");
            message.AppendLine();

            var children = nodeCreationTypes.Where(type => CheckConnectionAllowed(sourceType, type)).ToArray();

            message.AppendLine(children.Length > 0
                ? $"{sourceName} nodes connect to: {string.Join(", ", children)}."
                : $"{sourceName} nodes have nothing they can connect to in this flowchart.");

            var parents = ParentTypesAccepting(targetName).ToArray();

            if (targetTakesConnections && parents.Length > 0)
            {
                message.AppendLine($"{targetName} nodes are connected from: {string.Join(", ", parents)}.");
            }

            return message.ToString().TrimEnd();
        }

        IEnumerable<string> ParentTypesAccepting(string childName)
        {
            foreach (var type in nodeCreationTypes)
            {
                var parent = Type.GetType(modeController.GetObjectType(type));

                if (parent?.GetMethod("CheckConnectionAllowed") != null && CheckConnectionAllowed(parent, childName))
                {
                    yield return type;
                }
            }
        }

        internal void CancelConnection()
        {
            pendingConnectionSource = null;
            RefreshNodeConnectionState();
        }

        #endregion

        #region Deleting

        internal void DeleteNode(FlowchartNodeElement node)
        {
            if (node == null || !nodes.Contains(node))
            {
                return;
            }

            foreach (var parent in nodes)
            {
                parent.RemoveConnection(node.NodeId);
            }

            nodes.Remove(node);
            nodesById.Remove(node.NodeId);
            selectedNodes.Remove(node);

            if (pendingConnectionSource == node)
            {
                pendingConnectionSource = null;
            }

            node.RemoveFromHierarchy();
            RefreshView();
        }

        internal void SelectEdge(FlowchartNodeElement parent, string childId)
        {
            Focus();
            ClearNodeSelection();
            selectedEdgeParent = parent;
            selectedEdgeChildId = childId;
            RefreshView();
        }

        void DeleteSelection()
        {
            if (selectedEdgeParent != null && !string.IsNullOrEmpty(selectedEdgeChildId))
            {
                Disconnect(selectedEdgeParent.NodeId, selectedEdgeChildId);
                ClearSelectedEdge();
                return;
            }

            foreach (var node in selectedNodes.ToArray())
            {
                DeleteNode(node);
            }
        }

        #endregion

        #region Selection bookkeeping

        void ClearSelection()
        {
            ClearNodeSelection();
            ClearSelectedEdge();
        }

        void ClearNodeSelection()
        {
            foreach (var node in selectedNodes)
            {
                node.SetSelected(false);
            }

            selectedNodes.Clear();
        }

        void ClearSelectedEdge()
        {
            selectedEdgeParent = null;
            selectedEdgeChildId = null;
            RefreshView();
        }

        void RefreshNodeConnectionState()
        {
            foreach (var node in nodes)
            {
                node.RefreshConnectionState();
            }

            RefreshView();
        }

        void UpdateSelectionBox(Vector2 currentGraphPosition)
        {
            var start = CanvasToGraph(selectionStartCanvas);
            var min = Vector2.Min(start, currentGraphPosition);
            var max = Vector2.Max(start, currentGraphPosition);

            selectionBox.style.left = min.x;
            selectionBox.style.top = min.y;
            selectionBox.style.width = max.x - min.x;
            selectionBox.style.height = max.y - min.y;
            selectionBox.style.display = DisplayStyle.Flex;
        }

        void SelectNodesInBox(Vector2 selectionEndCanvas)
        {
            var min = Vector2.Min(selectionStartCanvas, selectionEndCanvas);
            var max = Vector2.Max(selectionStartCanvas, selectionEndCanvas);
            var rect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);

            ClearNodeSelection();

            foreach (var node in nodes)
            {
                if (rect.Overlaps(new Rect(node.NodePosition, node.NodeSize), true))
                {
                    selectedNodes.Add(node);
                    node.SetSelected(true);
                }
            }
        }

        internal void FocusOnNode(FlowchartNodeElement node)
        {
            if (node == null)
            {
                return;
            }

            ClearSelection();
            SelectNode(node, false);

            var viewSize = new Vector2(resolvedStyle.width, resolvedStyle.height);

            if (viewSize.x <= 0f || viewSize.y <= 0f)
            {
                return;
            }

            pan = viewSize * 0.5f - (node.NodePosition + node.NodeSize * 0.5f) * zoom;
            UpdateCanvasTransform();
            RefreshView();
        }

        #endregion
    }
}
#endif

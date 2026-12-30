#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    public sealed partial class UIToolkitFlowchartGraph
    {
        #region Coordinates

        /// <summary>Graph space is pixels within this element; canvas space is where nodes live.</summary>
        internal Vector2 GraphToCanvas(Vector2 graphPosition)
        {
            return (graphPosition - pan) / zoom;
        }

        internal Vector2 CanvasToGraph(Vector2 canvasPosition)
        {
            return canvasPosition * zoom + pan;
        }

        internal Vector2 WorldToGraph(Vector2 worldPosition)
        {
            return worldPosition - worldBound.position;
        }

        internal Vector2 EventLocalToGraph(VisualElement eventTarget, Vector2 localPosition)
        {
            return eventTarget == null ? localPosition : eventTarget.ChangeCoordinatesTo(this, localPosition);
        }

        internal void CapturePointerStart(Vector2 graphPosition)
        {
            pointerStartGraph = graphPosition;
        }

        public void RefreshView()
        {
            edgeLayer.MarkDirtyRepaint();
            MarkDirtyRepaint();
        }

        #endregion

        #region Grid

        void OnGenerateVisualContent(MeshGenerationContext ctx)
        {
            var painter = ctx.painter2D;
            painter.lineWidth = 1f;
            painter.strokeColor = FlowchartPalette.Grid;

            var spacing = 48f * zoom;

            if (spacing < 12f)
            {
                spacing *= 2f;
            }

            for (var x = pan.x % spacing; x < resolvedStyle.width; x += spacing)
            {
                painter.BeginPath();
                painter.MoveTo(new Vector2(x, 0f));
                painter.LineTo(new Vector2(x, resolvedStyle.height));
                painter.Stroke();
            }

            for (var y = pan.y % spacing; y < resolvedStyle.height; y += spacing)
            {
                painter.BeginPath();
                painter.MoveTo(new Vector2(0f, y));
                painter.LineTo(new Vector2(resolvedStyle.width, y));
                painter.Stroke();
            }
        }

        #endregion

        #region Edge hit-testing

        (FlowchartNodeElement parent, string childId) FindEdgeAt(Vector2 canvasPosition)
        {
            const float maxDistance = 8f;

            foreach (var parent in nodes)
            {
                foreach (var connection in parent.NodeConnections)
                {
                    var child = FindElement(connection.GetEntryID());

                    if (child == null)
                    {
                        continue;
                    }

                    if (DistanceToSegment(canvasPosition, parent.OutputAnchor, child.InputAnchor) <= maxDistance)
                    {
                        return (parent, child.NodeId);
                    }
                }
            }

            return (null, null);
        }

        static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b)
        {
            var segment = b - a;
            var lengthSquared = Vector2.SqrMagnitude(segment);

            if (Mathf.Approximately(lengthSquared, 0f))
            {
                return Vector2.Distance(point, a);
            }

            var t = Mathf.Clamp01(Vector2.Dot(point - a, segment) / lengthSquared);

            return Vector2.Distance(point, a + segment * t);
        }

        static bool IsChildOfNode(VisualElement element)
        {
            while (element != null)
            {
                if (element is FlowchartNodeElement)
                {
                    return true;
                }

                element = element.parent;
            }

            return false;
        }

        #endregion

        /// <summary>
        /// Paints every edge on the canvas.
        /// </summary>
        /// <remarks>
        /// One layer for all of them rather than an object per edge, because an edge here is not
        /// a thing that exists -- it is a drawing of a connection the parent node already holds.
        /// Deleting an edge means removing that connection, and the picture follows.
        /// </remarks>
        sealed class EdgeLayer : VisualElement
        {
            readonly UIToolkitFlowchartGraph graph;

            public EdgeLayer(UIToolkitFlowchartGraph owner)
            {
                graph = owner;
                generateVisualContent += DrawEdges;
            }

            void DrawEdges(MeshGenerationContext ctx)
            {
                var painter = ctx.painter2D;
                painter.lineWidth = 3f;

                foreach (var parent in graph.nodes)
                {
                    foreach (var connection in parent.NodeConnections)
                    {
                        var child = graph.FindElement(connection.GetEntryID());

                        if (child == null)
                        {
                            continue;
                        }

                        var start = parent.OutputAnchor;
                        var end = child.InputAnchor;

                        painter.strokeColor = graph.HasSelectedEdge(parent, child.NodeId)
                            ? FlowchartPalette.Selected
                            : FlowchartPalette.Edge;

                        // Horizontal control points: these trees are authored left to right.
                        var offset = Mathf.Max(70f, Mathf.Abs(end.x - start.x) * 0.45f);

                        painter.BeginPath();
                        painter.MoveTo(start);
                        painter.BezierCurveTo(start + Vector2.right * offset, end + Vector2.left * offset, end);
                        painter.Stroke();

                        painter.fillColor = painter.strokeColor;
                        painter.BeginPath();
                        painter.MoveTo(end);
                        painter.LineTo(end + new Vector2(-10f, -5f));
                        painter.LineTo(end + new Vector2(-10f, 5f));
                        painter.ClosePath();
                        painter.Fill();
                    }
                }
            }
        }
    }
}
#endif

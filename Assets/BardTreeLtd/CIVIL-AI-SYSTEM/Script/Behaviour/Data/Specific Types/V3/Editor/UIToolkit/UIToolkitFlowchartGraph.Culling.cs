#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    public sealed partial class UIToolkitFlowchartGraph
    {
        /// <summary>
        /// How far past the viewport a node is kept alive, as a fraction of the viewport.
        /// </summary>
        /// <remarks>
        /// Generous on purpose. Showing a node again costs a layout pass, so a margin wide
        /// enough to cover a fast drag is cheaper than repeatedly hiding and showing the nodes
        /// sitting on the edge.
        /// </remarks>
        const float CullMargin = 0.75f;

        Rect lastCulledRegion = Rect.zero;

        /// <summary>
        /// Hides the nodes that are nowhere near the viewport.
        /// </summary>
        /// <remarks>
        /// Every node in the visual tree is laid out, painted, and -- the part that hurts most --
        /// hit-tested on every single pointer move. A node here is not one element but dozens,
        /// so a tree of any size makes panning walk thousands of elements per mouse move. Hiding
        /// what cannot be seen takes all three costs off, and display:none is what takes a
        /// subtree out of layout and picking rather than merely out of sight.
        /// </remarks>
        void UpdateVisibleNodes()
        {
            if (nodes.Count == 0)
            {
                return;
            }

            var viewWidth = resolvedStyle.width;
            var viewHeight = resolvedStyle.height;

            if (viewWidth <= 0f || viewHeight <= 0f)
            {
                return;
            }

            var topLeft = GraphToCanvas(Vector2.zero);
            var bottomRight = GraphToCanvas(new Vector2(viewWidth, viewHeight));

            var margin = new Vector2(
                Mathf.Abs(bottomRight.x - topLeft.x) * CullMargin,
                Mathf.Abs(bottomRight.y - topLeft.y) * CullMargin);

            var region = Rect.MinMaxRect(
                Mathf.Min(topLeft.x, bottomRight.x) - margin.x,
                Mathf.Min(topLeft.y, bottomRight.y) - margin.y,
                Mathf.Max(topLeft.x, bottomRight.x) + margin.x,
                Mathf.Max(topLeft.y, bottomRight.y) + margin.y);

            // Panning moves the region every frame; only re-test when it has moved far enough
            // that the answer could have changed for any node.
            if (IsRoughlyTheSame(region, lastCulledRegion))
            {
                return;
            }

            lastCulledRegion = region;

            foreach (var node in nodes)
            {
                var visible = region.Overlaps(new Rect(node.NodePosition, node.NodeSize), true);
                var display = visible ? DisplayStyle.Flex : DisplayStyle.None;

                if (node.style.display != display)
                {
                    node.style.display = display;
                }
            }
        }

        static bool IsRoughlyTheSame(Rect a, Rect b)
        {
            const float tolerance = 24f;

            return Mathf.Abs(a.xMin - b.xMin) < tolerance
                && Mathf.Abs(a.yMin - b.yMin) < tolerance
                && Mathf.Abs(a.width - b.width) < tolerance
                && Mathf.Abs(a.height - b.height) < tolerance;
        }

        /// <summary>Re-tests every node next time, whatever the viewport has done.</summary>
        internal void InvalidateCulling()
        {
            lastCulledRegion = Rect.zero;
            UpdateVisibleNodes();
        }
    }
}
#endif

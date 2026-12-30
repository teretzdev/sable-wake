#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    public sealed partial class UIToolkitFlowchartGraph
    {
        /// <summary>Horizontal gap between one depth column and the next.</summary>
        const float LayerSpacing = 140f;

        /// <summary>Vertical gap between two nodes that sit directly beside each other.</summary>
        const float SiblingSpacing = 40f;

        /// <summary>
        /// Vertical gap between one branch's whole subtree and the next branch's. Wider than
        /// SiblingSpacing on purpose -- the difference is what makes a branch read as a group.
        /// </summary>
        const float BranchSpacing = 120f;

        /// <summary>Gap between two trees that share no connection at all.</summary>
        const float ClusterSpacing = 220f;

        const float LayoutPadding = 40f;
        const float CanvasPadding = 400f;

        internal void AutoLayoutAll()
        {
            AutoLayout(nodes.ToArray(), preserveAnchor: false);
        }

        internal void AutoLayoutSelected()
        {
            if (selectedNodes.Count > 0)
            {
                AutoLayout(selectedNodes.ToArray(), preserveAnchor: true);
            }
        }

        /// <summary>
        /// Lays the graph out so that closeness on screen means closeness in the tree.
        /// </summary>
        /// <remarks>
        /// Every subtree gets a vertical band to itself. A method's actions sit together in that
        /// method's band, and the next method starts below the whole band rather than beside the
        /// first method's actions -- which is what a plain depth-column layout does, and why two
        /// unrelated branches ended up looking adjacent.
        ///
        /// A node's column still comes from its depth, so the graph reads left to right, but its
        /// row comes from its parent's branch. Trees that share no connection are stacked with a
        /// wider gap again.
        /// </remarks>
        void AutoLayout(IReadOnlyCollection<FlowchartNodeElement> targetNodes, bool preserveAnchor)
        {
            if (targetNodes == null || targetNodes.Count == 0)
            {
                return;
            }

            var ordered = targetNodes
                .OrderBy(node => node.NodePosition.y)
                .ThenBy(node => node.NodePosition.x)
                .ThenBy(node => node.NodeId)
                .ToArray();

            var targetSet = new HashSet<FlowchartNodeElement>(ordered);
            var sizes = ordered.ToDictionary(node => node, node => node.NodeSize);
            var children = BuildChildLookup(ordered, targetSet);
            var candidates = new Dictionary<FlowchartNodeElement, Vector2>(ordered.Length);

            var cursorY = 0f;

            foreach (var cluster in FindClusters(ordered, children))
            {
                cursorY = LayoutCluster(cluster, children, sizes, candidates, cursorY) + ClusterSpacing;
            }

            var anchor = preserveAnchor
                ? GetBounds(ordered, node => node.NodePosition, sizes).position
                : new Vector2(LayoutPadding, LayoutPadding);

            var offset = anchor - GetBounds(ordered, node => candidates[node], sizes).position;

            foreach (var node in ordered)
            {
                node.NodePosition = candidates[node] + offset;
            }

            EnsureCanvasFitsNodes();
            InvalidateCulling();
            RefreshView();
        }

        /// <summary>
        /// Children of each node, in the order the connections are authored in.
        /// </summary>
        /// <remarks>
        /// Connection order is the order an in-order iterator runs them, so laying children out
        /// in it makes the picture match the execution.
        /// </remarks>
        static Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> BuildChildLookup(
            IReadOnlyCollection<FlowchartNodeElement> ordered,
            HashSet<FlowchartNodeElement> targetSet)
        {
            var byId = new Dictionary<string, FlowchartNodeElement>();

            foreach (var node in targetSet)
            {
                byId[node.NodeId] = node;
            }

            var children = ordered.ToDictionary(node => node, _ => new List<FlowchartNodeElement>());

            foreach (var node in ordered)
            {
                foreach (var connection in node.NodeConnections)
                {
                    var id = connection.GetEntryID();

                    if (!string.IsNullOrEmpty(id)
                        && byId.TryGetValue(id, out var child)
                        && child != node
                        && !children[node].Contains(child))
                    {
                        children[node].Add(child);
                    }
                }
            }

            return children;
        }

        /// <summary>
        /// Groups the nodes into trees, treating connections as undirected.
        /// </summary>
        /// <remarks>
        /// Undirected on purpose: two children of one parent belong to the same tree, and
        /// following edges only downwards would put them in separate ones.
        /// </remarks>
        static List<List<FlowchartNodeElement>> FindClusters(
            IReadOnlyList<FlowchartNodeElement> ordered,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children)
        {
            var neighbours = ordered.ToDictionary(node => node, _ => new HashSet<FlowchartNodeElement>());

            foreach (var pair in children)
            {
                foreach (var child in pair.Value)
                {
                    neighbours[pair.Key].Add(child);
                    neighbours[child].Add(pair.Key);
                }
            }

            var clusters = new List<List<FlowchartNodeElement>>();
            var seen = new HashSet<FlowchartNodeElement>();

            foreach (var start in ordered)
            {
                if (!seen.Add(start))
                {
                    continue;
                }

                var cluster = new List<FlowchartNodeElement> { start };
                var queue = new Queue<FlowchartNodeElement>();
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    foreach (var neighbour in neighbours[queue.Dequeue()])
                    {
                        if (seen.Add(neighbour))
                        {
                            cluster.Add(neighbour);
                            queue.Enqueue(neighbour);
                        }
                    }
                }

                clusters.Add(cluster);
            }

            return clusters;
        }

        /// <summary>Places one tree with its top edge at <paramref name="topY"/>; returns its bottom.</summary>
        static float LayoutCluster(
            IReadOnlyCollection<FlowchartNodeElement> cluster,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children,
            IDictionary<FlowchartNodeElement, Vector2> sizes,
            IDictionary<FlowchartNodeElement, Vector2> candidates,
            float topY)
        {
            var members = new HashSet<FlowchartNodeElement>(cluster);
            var depths = ResolveDepths(cluster, children, members);
            var columnX = ResolveColumns(cluster, depths, sizes);

            var incoming = CountIncoming(cluster, children, members);

            // Roots first. A tree that is all cycle has none, so fall back to whatever the
            // caller's ordering put first rather than placing nothing.
            var roots = cluster.Where(node => incoming[node] == 0).ToList();

            if (roots.Count == 0)
            {
                roots.Add(cluster.First());
            }

            var placing = new HashSet<FlowchartNodeElement>();
            var cursor = topY;

            foreach (var root in roots)
            {
                cursor = PlaceBranch(root, cursor, depths, columnX, sizes, children, members, candidates, placing);
            }

            // Anything a cycle kept the walk from reaching still needs a position.
            foreach (var node in cluster.Where(node => !candidates.ContainsKey(node)))
            {
                cursor = PlaceBranch(node, cursor, depths, columnX, sizes, children, members, candidates, placing);
            }

            var bottom = topY;

            foreach (var node in cluster)
            {
                bottom = Mathf.Max(bottom, candidates[node].y + sizes[node].y);
            }

            return bottom;
        }

        /// <summary>
        /// Places <paramref name="node"/> and everything below it, returning the next free y.
        /// </summary>
        /// <remarks>
        /// Children are placed first, then the parent is centred against the band they occupy, so
        /// a parent sits beside the middle of its own branch and never beside another's. A node
        /// reached twice -- a shared child, or a cycle -- keeps the position its first parent gave
        /// it; re-placing it would tear one of the two branches apart.
        /// </remarks>
        static float PlaceBranch(
            FlowchartNodeElement node,
            float cursorY,
            IReadOnlyDictionary<FlowchartNodeElement, int> depths,
            IReadOnlyDictionary<int, float> columnX,
            IDictionary<FlowchartNodeElement, Vector2> sizes,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children,
            HashSet<FlowchartNodeElement> members,
            IDictionary<FlowchartNodeElement, Vector2> candidates,
            HashSet<FlowchartNodeElement> placing)
        {
            if (candidates.ContainsKey(node) || !placing.Add(node))
            {
                return cursorY;
            }

            var height = sizes[node].y;
            var x = columnX[depths[node]];

            var pending = children[node]
                .Where(child => members.Contains(child) && !candidates.ContainsKey(child) && !placing.Contains(child))
                .ToArray();

            if (pending.Length == 0)
            {
                candidates[node] = new Vector2(x, cursorY);
                placing.Remove(node);

                return cursorY + height + SiblingSpacing;
            }

            var branchCursor = cursorY;

            for (var i = 0; i < pending.Length; i++)
            {
                var before = branchCursor;

                branchCursor = PlaceBranch(
                    pending[i], branchCursor, depths, columnX, sizes, children, members, candidates, placing);

                // Widen the gap only after a child that brought a subtree with it. Plain
                // siblings -- a method's actions, say -- stay tight together; it is the step
                // from one branch to the next that needs to be visible.
                var broughtASubtree = branchCursor - before > sizes[pending[i]].y + SiblingSpacing + 1f;

                if (i < pending.Length - 1 && broughtASubtree)
                {
                    branchCursor += BranchSpacing - SiblingSpacing;
                }
            }

            var bandTop = float.MaxValue;
            var bandBottom = float.MinValue;

            foreach (var child in pending.Where(candidates.ContainsKey))
            {
                bandTop = Mathf.Min(bandTop, candidates[child].y);
                bandBottom = Mathf.Max(bandBottom, candidates[child].y + sizes[child].y);
            }

            var y = bandTop > bandBottom
                ? cursorY
                : Mathf.Max(cursorY, (bandTop + bandBottom) * 0.5f - height * 0.5f);

            candidates[node] = new Vector2(x, y);
            placing.Remove(node);

            return Mathf.Max(branchCursor, y + height + SiblingSpacing);
        }

        /// <summary>Column x for each depth, from the widest node in each earlier column.</summary>
        static Dictionary<int, float> ResolveColumns(
            IReadOnlyCollection<FlowchartNodeElement> cluster,
            IReadOnlyDictionary<FlowchartNodeElement, int> depths,
            IDictionary<FlowchartNodeElement, Vector2> sizes)
        {
            var widths = new Dictionary<int, float>();

            foreach (var node in cluster)
            {
                var depth = depths[node];
                widths[depth] = Mathf.Max(widths.TryGetValue(depth, out var width) ? width : 0f, sizes[node].x);
            }

            var columnX = new Dictionary<int, float>();
            var x = 0f;

            foreach (var depth in widths.Keys.OrderBy(value => value))
            {
                columnX[depth] = x;
                x += widths[depth] + LayerSpacing;
            }

            return columnX;
        }

        static Dictionary<FlowchartNodeElement, int> CountIncoming(
            IReadOnlyCollection<FlowchartNodeElement> cluster,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children,
            HashSet<FlowchartNodeElement> members)
        {
            var incoming = cluster.ToDictionary(node => node, _ => 0);

            foreach (var node in cluster)
            {
                foreach (var child in children[node].Where(members.Contains))
                {
                    incoming[child]++;
                }
            }

            return incoming;
        }

        /// <summary>
        /// Depth of each node within its tree: one past the deepest parent that reaches it.
        /// </summary>
        /// <remarks>
        /// Every node inside a cycle has an incoming edge, so the ordered walk never starts on
        /// one and they would all keep depth zero -- sharing a column, where centring a parent
        /// against its children drops it exactly on top of one of them. A depth-first pass gives
        /// the ones the walk could not reach a column each.
        /// </remarks>
        static Dictionary<FlowchartNodeElement, int> ResolveDepths(
            IReadOnlyCollection<FlowchartNodeElement> cluster,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children,
            HashSet<FlowchartNodeElement> members)
        {
            var depths = cluster.ToDictionary(node => node, _ => 0);
            var incoming = CountIncoming(cluster, children, members);
            var queue = new Queue<FlowchartNodeElement>(cluster.Where(node => incoming[node] == 0));

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();

                foreach (var child in children[node].Where(members.Contains))
                {
                    depths[child] = Mathf.Max(depths[child], depths[node] + 1);

                    if (--incoming[child] == 0)
                    {
                        queue.Enqueue(child);
                    }
                }
            }

            var walked = new HashSet<FlowchartNodeElement>();

            foreach (var start in cluster.Where(node => incoming[node] > 0))
            {
                DeepenThroughCycle(start, depths, children, members, walked);
            }

            return depths;
        }

        /// <summary>Pushes each node in a cycle one column past the one that reaches it.</summary>
        static void DeepenThroughCycle(
            FlowchartNodeElement node,
            IDictionary<FlowchartNodeElement, int> depths,
            Dictionary<FlowchartNodeElement, List<FlowchartNodeElement>> children,
            HashSet<FlowchartNodeElement> members,
            HashSet<FlowchartNodeElement> walked)
        {
            if (!walked.Add(node))
            {
                return;
            }

            foreach (var child in children[node].Where(members.Contains))
            {
                depths[child] = Mathf.Max(depths[child], depths[node] + 1);
                DeepenThroughCycle(child, depths, children, members, walked);
            }
        }

        static Rect GetBounds(
            IReadOnlyCollection<FlowchartNodeElement> targetNodes,
            Func<FlowchartNodeElement, Vector2> positionOf,
            IDictionary<FlowchartNodeElement, Vector2> sizes)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);

            foreach (var node in targetNodes)
            {
                var position = positionOf(node);
                min = Vector2.Min(min, position);
                max = Vector2.Max(max, position + sizes[node]);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Grows the canvas to cover one node, if it reaches past the current edge.</summary>
        void GrowCanvasFor(FlowchartNodeElement node)
        {
            var corner = node.NodePosition + node.NodeSize;

            canvas.style.width = Mathf.Max(canvas.style.width.value.value, corner.x + CanvasPadding);
            canvas.style.height = Mathf.Max(canvas.style.height.value.value, corner.y + CanvasPadding);
        }

        /// <summary>Grows the canvas so nodes dragged or laid out past its edge stay reachable.</summary>
        void EnsureCanvasFitsNodes()
        {
            if (nodes.Count == 0)
            {
                return;
            }

            var requiredWidth = 0f;
            var requiredHeight = 0f;

            foreach (var node in nodes)
            {
                var corner = node.NodePosition + node.NodeSize;
                requiredWidth = Mathf.Max(requiredWidth, corner.x);
                requiredHeight = Mathf.Max(requiredHeight, corner.y);
            }

            canvas.style.width = Mathf.Max(canvas.style.width.value.value, requiredWidth + CanvasPadding);
            canvas.style.height = Mathf.Max(canvas.style.height.value.value, requiredHeight + CanvasPadding);
        }
    }
}
#endif

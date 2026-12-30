#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    /// <summary>
    /// Finds the nodes on a flowchart that match what someone typed.
    /// </summary>
    /// <remarks>
    /// Deliberately knows nothing about the toolbar or the canvas. The matching is the part
    /// worth pinning down in tests, and a static method over a node list can be tested without
    /// an editor window; the search field wiring cannot.
    /// </remarks>
    public static class FlowchartNodeSearch
    {
        /// <summary>
        /// Every node matching <paramref name="query"/>, in the order they read down the canvas.
        /// </summary>
        /// <remarks>
        /// Ordered by position rather than by how well each matched, so stepping through results
        /// walks the tree the way it is laid out instead of jumping around it. A blank query
        /// matches nothing rather than everything -- an empty box should not select 125 nodes.
        /// </remarks>
        public static IReadOnlyList<T> Find<T>(IEnumerable<T> nodes, string query)
            where T : FlowchartNodeElement
        {
            if (nodes == null || string.IsNullOrWhiteSpace(query))
            {
                return Array.Empty<T>();
            }

            var trimmed = query.Trim();

            return nodes
                .Where(node => node != null && Matches(node, trimmed))
                .OrderBy(node => node.NodePosition.y)
                .ThenBy(node => node.NodePosition.x)
                .ThenBy(node => node.NodeId, StringComparer.Ordinal)
                .ToArray();
        }

        /// <summary>
        /// Whether one node answers to <paramref name="query"/>.
        /// </summary>
        /// <remarks>
        /// Ids match on their start rather than anywhere inside, because an id is only ever
        /// recognised by its first few characters -- that is all the connections list shows of
        /// one. Everything else matches anywhere, so a word from the middle of a description
        /// still finds it.
        /// </remarks>
        public static bool Matches(FlowchartNodeElement node, string query)
        {
            if (node == null || string.IsNullOrWhiteSpace(query))
            {
                return false;
            }

            var trimmed = query.Trim();

            if (!string.IsNullOrEmpty(node.NodeId)
                && node.NodeId.StartsWith(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var text = GetSearchText(node);

            return !string.IsNullOrEmpty(text)
                && text.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// The searchable text of a node, or null for one that has none.
        /// </summary>
        /// <remarks>
        /// A node type builds this from whatever it holds, and can throw doing it -- an Action
        /// reaches into a settings collection that may not have loaded. A search box is not
        /// worth an exception, so a node that cannot describe itself simply does not match.
        /// </remarks>
        static string GetSearchText(FlowchartNodeElement node)
        {
            try
            {
                return node.GetSearchText();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
#endif

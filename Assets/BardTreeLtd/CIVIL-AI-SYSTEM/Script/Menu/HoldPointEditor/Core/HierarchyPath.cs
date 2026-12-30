#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // By sibling index, not name: bone and prop names repeat.
    internal static class HierarchyPath
    {
        public static int[] From(Transform root, Transform child)
        {
            if (root == null || child == null)
                return null;

            var path = new List<int>();

            for (var current = child; current != root; current = current.parent)
            {
                if (current == null)
                    return null;

                path.Add(current.GetSiblingIndex());
            }

            path.Reverse();
            return path.ToArray();
        }

        public static Transform Resolve(Transform root, int[] path)
        {
            if (root == null || path == null)
                return null;

            var current = root;

            foreach (var index in path)
            {
                if (index < 0 || index >= current.childCount)
                    return null;

                current = current.GetChild(index);
            }

            return current;
        }

        public static Transform Map(Transform sourceRoot, Transform child, Transform otherRoot)
        {
            return Resolve(otherRoot, From(sourceRoot, child));
        }
    }
}
#endif

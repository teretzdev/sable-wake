#if UNITY_EDITOR

using System.Linq;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities
{
    public static class EditorDisplayHelper
    {
        public static void UpdateElement(bool show, string name, VisualElement elementToAdd, VisualElement parent)
        {
            var orginal = parent.Q(name);

            if (show)
            {
                if (orginal == null)
                    parent.Add(elementToAdd);
                else
                {
                    orginal.parent.Insert(orginal.parent.IndexOf(orginal), elementToAdd);
                }
            }

            orginal?.parent?.Remove(orginal);
        }

        public static void ReplaceElementUsingName(VisualElement parent, string name, VisualElement newElement)
        {
            if (parent == null)
                return;

            var children = parent.Children().ToArray();

            for (int i = 0; i < parent.childCount; i++)
            {
                if (children[i].name == name)
                {
                    parent.Insert(i, newElement);
                    parent.RemoveAt(i + 1);
                    continue;
                }
            }
        }
    }
}
#endif

#if UNITY_EDITOR
using System;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor
{
    public static class RequirementWidget
    {
        /// <param name="scope">
        /// Identifies the tree the requirement belongs to, as "modePath/groupName". Used to
        /// namespace the requirement's stored data.
        /// </param>
        public static ListView Create(RequirementCollection requirementCollection, string scope)
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (element, i) =>
            {
                element.Clear();

                var requirementCollectionElement = RequirementElements.CreateRequirementCollection(requirementCollection, scope);

                element.Add(requirementCollectionElement);
            };

            var table = new ListView()
            {
                reorderable = false,
                reorderMode = ListViewReorderMode.Animated,
                itemsSource = new RequirementCollection[1] { requirementCollection },
                selectionType = SelectionType.Multiple,
                makeItem = makeItem,
                bindItem = bindItem,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                showAddRemoveFooter = false
            };

            table.style.flexGrow = 1;

            return table;
        }
    }
}
#endif

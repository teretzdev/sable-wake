#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.Shared.Requirements.Conditions.Composite;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Composite
{
    internal static class ConditionGroupElement
    {
        static readonly List<string> ModeOptions = new List<string>
        {
            ConditionGroupMode.All.ToString(),
            ConditionGroupMode.Any.ToString(),
        };

        public static VisualElement Create(ConditionGroup group, VisualElement parent)
        {
            var container = new VisualElement();
            container.style.marginTop = 4;
            container.style.paddingLeft = 8;
            container.style.paddingRight = 8;
            container.style.paddingTop = 6;
            container.style.paddingBottom = 8;
            container.style.borderLeftWidth = 2;
            container.style.borderLeftColor = new UnityEngine.Color(0.78f, 0.6f, 0.23f, 1f);
            container.style.backgroundColor = new UnityEngine.Color(0.15f, 0.15f, 0.17f, 0.35f);

            container.Add(TextElements.CreateTextElement("Condition Group"));

            var modeDropdown = DropdownElements.CreateDropdownElement(group.mode.ToString(), ModeOptions, callback =>
            {
                if (System.Enum.TryParse(callback.newValue, out ConditionGroupMode nextMode))
                {
                    group.mode = nextMode;
                    ObjectManipulation.SaveScriptableObject(group);
                }
            }, "Match");
            modeDropdown.style.maxWidth = 160;
            container.Add(modeDropdown);

            var childrenSection = new VisualElement();
            childrenSection.style.marginTop = 6;
            childrenSection.style.paddingLeft = 6;
            RebuildChildren(childrenSection, group, parent);
            container.Add(childrenSection);

            var addField = ObjectElements.CreateObjectField(null, typeof(ConditionStrategy), "Add Existing", callback =>
            {
                if (callback.newValue is ConditionStrategy candidate && candidate != group && !(group.children ?? new ConditionStrategy[0]).Contains(candidate))
                {
                    group.AddChild(candidate);
                    ObjectManipulation.SaveScriptableObject(group);
                    RebuildChildren(childrenSection, group, parent);
                }
            });
            container.Add(addField);

            return container;
        }

        static void RebuildChildren(VisualElement childrenSection, ConditionGroup group, VisualElement parent)
        {
            childrenSection.Clear();

            var children = group.children ?? new ConditionStrategy[0];

            if (children.Length == 0)
            {
                childrenSection.Add(TextElements.CreateTextElement("No conditions"));
                return;
            }

            foreach (var child in children)
            {
                if (child == null)
                    continue;

                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.FlexStart;

                var content = new VisualElement();
                content.style.flexGrow = 1;
                content.style.flexShrink = 1;
                content.style.minWidth = 0;
                content.Add(SharedAnimationConditionElementMapper.CreateConditionElement(child, parent));

                var removeButton = Element.CreateButton("X", () =>
                {
                    group.children = group.children.Where(candidate => candidate != child).ToArray();
                    ObjectManipulation.SaveScriptableObject(group);
                    RebuildChildren(childrenSection, group, parent);
                });
                removeButton.style.width = 24;
                removeButton.style.minWidth = 24;
                removeButton.style.flexShrink = 0;
                removeButton.style.marginLeft = 6;
                removeButton.style.alignSelf = Align.FlexStart;

                row.Add(content);
                row.Add(removeButton);
                childrenSection.Add(row);
            }
        }
    }
}
#endif

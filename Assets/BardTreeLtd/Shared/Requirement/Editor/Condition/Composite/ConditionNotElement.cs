#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements.Conditions.Composite;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Composite
{
    internal static class ConditionNotElement
    {
        public static VisualElement Create(ConditionNot conditionNot, VisualElement parent)
        {
            var container = new VisualElement();
            container.style.marginTop = 4;
            container.style.paddingLeft = 8;
            container.style.paddingRight = 8;
            container.style.paddingTop = 6;
            container.style.paddingBottom = 8;
            container.style.borderLeftWidth = 2;
            container.style.borderLeftColor = new UnityEngine.Color(0.85f, 0.3f, 0.3f, 1f);
            container.style.backgroundColor = new UnityEngine.Color(0.17f, 0.13f, 0.13f, 0.35f);

            container.Add(TextElements.CreateTextElement("NOT"));

            var childSection = new VisualElement();
            childSection.style.marginTop = 6;
            childSection.style.paddingLeft = 6;
            RebuildChild(childSection, conditionNot, parent);
            container.Add(childSection);

            var assignField = ObjectElements.CreateObjectField(conditionNot.child, typeof(ConditionStrategy), "Condition", callback =>
            {
                if (callback.newValue is ConditionStrategy candidate && candidate != conditionNot)
                {
                    conditionNot.child = candidate;
                    ObjectManipulation.SaveScriptableObject(conditionNot);
                    RebuildChild(childSection, conditionNot, parent);
                }
                else if (callback.newValue == null)
                {
                    conditionNot.child = null;
                    ObjectManipulation.SaveScriptableObject(conditionNot);
                    RebuildChild(childSection, conditionNot, parent);
                }
            });
            container.Add(assignField);

            return container;
        }

        static void RebuildChild(VisualElement childSection, ConditionNot conditionNot, VisualElement parent)
        {
            childSection.Clear();

            if (conditionNot.child == null)
            {
                childSection.Add(TextElements.CreateTextElement("No condition assigned"));
                return;
            }

            childSection.Add(SharedAnimationConditionElementMapper.CreateConditionElement(conditionNot.child, parent));
        }
    }
}
#endif

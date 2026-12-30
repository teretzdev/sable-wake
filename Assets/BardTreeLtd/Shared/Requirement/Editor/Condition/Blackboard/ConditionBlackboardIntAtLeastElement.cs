#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Blackboard
{
    internal static class ConditionBlackboardIntAtLeastElement
    {
        public static VisualElement Create(ConditionBlackboardIntAtLeast condition, VisualElement parent = null)
        {
            var container = BlackboardConditionElementBase.CreateContainer("Blackboard Int At Least");
            container.Add(BlackboardConditionElementBase.CreateScopeDropdown(condition.scope, value =>
            {
                condition.scope = value;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));
            container.Add(BlackboardConditionElementBase.CreateKeyField(condition.key, value =>
            {
                condition.key = value;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));
            container.Add(NumberElements.CreateIntElement(condition.minimumValue, "Minimum", callback =>
            {
                condition.minimumValue = callback.newValue;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));
            return container;
        }
    }
}
#endif

#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Blackboard
{
    internal static class ConditionBlackboardBoolEqualsElement
    {
        public static VisualElement Create(ConditionBlackboardBoolEquals condition, VisualElement parent = null)
        {
            var container = BlackboardConditionElementBase.CreateContainer("Blackboard Bool Equals");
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
            container.Add(Element.CreateToggle(condition.expectedValue, callback =>
            {
                condition.expectedValue = callback.newValue;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }, "Value"));
            return container;
        }
    }
}
#endif

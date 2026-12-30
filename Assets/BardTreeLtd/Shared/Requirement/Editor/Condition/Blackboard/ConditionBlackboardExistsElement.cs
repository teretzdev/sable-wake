#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Blackboard
{
    internal static class ConditionBlackboardExistsElement
    {
        public static VisualElement Create(ConditionBlackboardExists condition, VisualElement parent = null)
        {
            var container = BlackboardConditionElementBase.CreateContainer("Blackboard Exists");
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
            return container;
        }
    }
}
#endif

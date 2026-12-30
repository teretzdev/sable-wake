#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentStateEqualsElement
    {
        public static VisualElement Create(ConditionCivilAgentStateEquals condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Agent State Equals");

            container.Add(CivilConditionEditorHelper.CreateEnumDropdown(condition.state, "State", value =>
            {
                condition.state = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            container.Add(CivilConditionEditorHelper.CreateTargetDropdown(condition.target, value =>
            {
                condition.target = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            return container;
        }
    }
}
#endif

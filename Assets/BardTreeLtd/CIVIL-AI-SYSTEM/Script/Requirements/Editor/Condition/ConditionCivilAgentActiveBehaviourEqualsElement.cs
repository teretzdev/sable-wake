#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentActiveBehaviourEqualsElement
    {
        public static VisualElement Create(ConditionCivilAgentActiveBehaviourEquals condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Active Behaviour Equals");

            container.Add(CivilConditionEditorHelper.CreateEnumDropdown(condition.behaviourType, "Behaviour", value =>
            {
                condition.behaviourType = value;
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

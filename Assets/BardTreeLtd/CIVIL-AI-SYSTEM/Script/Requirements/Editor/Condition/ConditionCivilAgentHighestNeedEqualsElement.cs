#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentHighestNeedEqualsElement
    {
        public static VisualElement Create(ConditionCivilAgentHighestNeedEquals condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Highest Need Equals");

            container.Add(CivilConditionEditorHelper.CreateStringField(condition.needName, "Need Name", value =>
            {
                condition.needName = value;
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

#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentHasActionElement
    {
        public static VisualElement Create(ConditionCivilAgentHasAction condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Has Action");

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

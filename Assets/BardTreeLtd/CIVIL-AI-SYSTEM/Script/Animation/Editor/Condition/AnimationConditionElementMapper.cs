#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Requirements.Conditions.Agent;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Requirements.Editor.Conditions.Agent;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor.Conditions
{
    public class AnimationConditionElementMapper
    {
        public static VisualElement CreateConditionElement(IConditionStrategy condition, VisualElement parent = null)
        {
            VisualElement element = new VisualElement();

            string[] typeArray = condition.GetType().ToString().Split(".");
            string type = typeArray[typeArray.Length - 1];

            switch (type)
            {
                case "ConditionItemCarried":
                    element = ConditionItemCarriedElement.Create((ConditionItemCarried)condition, parent);
                    element.style.flexDirection = FlexDirection.Row;
                    break;
                case "ConditionItemTypeCarried":
                    element = ConditionItemTypeCarriedElement.Create((ConditionItemTypeCarried)condition, parent);
                    element.style.flexDirection = FlexDirection.Row;
                    break;
                case "ConditionItemCarrySizeCarried":
                    element = ConditionItemSizeCarriedElement.Create((ConditionItemCarrySizeCarried)condition, parent);
                    element.style.flexDirection = FlexDirection.Row;
                    break;
                case "ConditionTimeOfDay":
                    element = ConditionTimeOfDayElement.Create((ConditionTimeOfDay)condition, parent);
                    element.style.flexDirection = FlexDirection.Row;
                    break;
            }

            return element;
        }
    }
}
#endif
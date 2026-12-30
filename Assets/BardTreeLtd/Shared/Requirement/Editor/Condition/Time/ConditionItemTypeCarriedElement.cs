#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Editor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Agent
{
    public class ConditionTimeOfDayElement
    {
        public static VisualElement Create(ConditionTimeOfDay condition, VisualElement parent = null)
        {
            VisualElement element = new();

            var startChange = TimeElements.CreateNullableTimeSlider(
                (int)condition.startTime.Value,
                condition.startTime.HasValue,
                true,
                "Start",
                condition,
                true
            );
            startChange.style.width = parent.contentRect.width - 10;
            element.Add(startChange);

            var endChange = TimeElements.CreateNullableTimeSlider(
                (int)condition.endTime.Value,
                condition.endTime.HasValue,
                true,
                "End",
                condition,
                false
            );
            endChange.style.width = parent.contentRect.width - 10;
            element.Add(endChange);


            return element;
        }
    }
}
#endif
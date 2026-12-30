#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements
{
    public static class ElementGroup
    {

        public static VisualElement CreateRangeGroup(string name, float minValue, float maxValue,
            EventCallback<ChangeEvent<float>> onValueChangedMin,
            EventCallback<ChangeEvent<float>> onValueChangedMax)
        {
            VisualElement element = new VisualElement();

            TextElement titleField = Elements.TextElements.CreateTextElement(name);
            var minField = Elements.NumberElements.CreateFloatElement(minValue, "Min", onValueChangedMin);
            var maxField = Elements.NumberElements.CreateFloatElement(maxValue, "Max", onValueChangedMax);

            element.Add(titleField);
            element.Add(minField);
            element.Add(maxField);

            return element;
        }
        

        public static VisualElement CreateTwoSliderTimeGroup(float startValue, float endValue, string title,
            string sliderOneText,
            string sliderTwoText,
            EventCallback<ChangeEvent<float>> onValueChangedOne = null,
            EventCallback<ChangeEvent<float>> onValueChangedTwo = null)
        {
            VisualElement element = new VisualElement();

            TextElement titleField = Elements.TextElements.CreateTextElement(title);

            var start = Elements.TimeElements.CreateTimeSlider((int)startValue, "Start", onValueChangedOne);
            var end = Elements.TimeElements.CreateTimeSlider((int)endValue, "End", onValueChangedTwo);

            element.Add(titleField);
            element.Add(start);
            element.Add(end);

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

        public static VisualElement CreateTwoSliderGroup(float sliderOneValue, float sliderTwoValue, string title,
            string sliderOneText,
            float sliderOneMin,
            float sliderOneMax,
            string sliderTwoText,
            float sliderTwoMin,
            float sliderTwoMax,
            EventCallback<ChangeEvent<float>> onValueChangedOne = null,
            EventCallback<ChangeEvent<float>> onValueChangedTwo = null)
        {
            VisualElement element = new VisualElement();

            TextElement titleField = Elements.TextElements.CreateTextElement(title);

            var start = Elements.NumberElements.CreateSlider(sliderOneValue, sliderOneMin, sliderOneMax, sliderOneText, onValueChangedOne);
            var end = Elements.NumberElements.CreateSlider(sliderTwoValue, sliderTwoMin, sliderTwoMax, sliderTwoText, onValueChangedTwo);

            element.Add(titleField);
            element.Add(start);
            element.Add(end);

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

        
    }

    public static class OutOfElement
    {
        public static VisualElement CreateOutOfElement(
            int current,
            int max,
            bool changeCurrent,
            bool changeMax,
            string label = null,
            string tooltip = null,
            EventCallback<ChangeEvent<int>> onValueChangedCurrent = null,
            EventCallback<ChangeEvent<int>> onValueChangedMax = null)
            => BardTreeLtd.Shared.Utils.Editor.OutOfElement.CreateOutOfElement(
                current,
                max,
                changeCurrent,
                changeMax,
                label,
                tooltip,
                onValueChangedCurrent,
                onValueChangedMax);
    }

    public static class TimeElements
    {
        public static Slider CreateTimeSlider(int value, string label, EventCallback<ChangeEvent<float>> onValueChanged = null)
            => BardTreeLtd.Shared.Utils.Editor.TimeElements.CreateTimeSlider(value, label, onValueChanged);

        public static VisualElement CreateNullableTimeSlider(
            int value,
            bool isEnabled,
            bool nullable,
            string label,
            BardTreeLtd.Shared.Requirements.ConditionTimeOfDay condition,
            bool startTime)
            => BardTreeLtd.Shared.Utils.Editor.TimeElements.CreateNullableTimeSlider(
                value,
                isEnabled,
                nullable,
                label,
                condition,
                startTime);
    }
}

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Unity
{
    public static class Vector3Elements
    {
        public static Vector3Field CreateVector3(UnityEngine.Vector3 value, bool canEdit, EventCallback<ChangeEvent<UnityEngine.Vector3>> onValueChanged = null, string label = null, string tooltip = null)
            => BardTreeLtd.Shared.Utils.Editor.Unity.Vector3Elements.CreateVector3(value, canEdit, onValueChanged, label, tooltip);
    }
}
#endif

#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class NumberElements
    {
        public static FloatField CreateFloatElement(
            float value = 0f, 
            string label = null, 
            EventCallback<ChangeEvent<float>> onValueChanged = null, 
            string tooltip = null,
            float? min = null,
            float? max = null
        )
        {
            FloatField element = new FloatField()
            {
                value = value,
                label = label,
                tooltip = tooltip
            };

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);

                if (min.HasValue || max.HasValue)
                {
                    element.RegisterCallback<BlurEvent>(evnt =>
                    {
                        if (min.HasValue)
                        {
                            if (element.value < min.Value)
                                element.value = min.Value;
                        }

                        if (max.HasValue)
                        {
                            if (element.value > max.Value)
                                element.value = max.Value;
                        }
                    });
                }
            }

            return element;
        }

        public static IntegerField CreateIntElement(int value = 0, string label = null, EventCallback<ChangeEvent<int>> onValueChanged = null, bool changable = true)
        {
            IntegerField element = new IntegerField()
            {
                value = value,
                label = label,
            };

            element.SetEnabled(changable);

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);
            }

            return element;
        }

        public static Slider CreateSlider(float value, float min, float max, string label, EventCallback<ChangeEvent<float>> onValueChanged = null)
        {
            Slider sliderMenu = new Slider()
            {
                label = label,
                highValue = max,
                lowValue = min,
                value = value,
                showInputField = true
            };

            if (onValueChanged != null)
            {
                sliderMenu.RegisterValueChangedCallback<float>(onValueChanged);
            }

            return sliderMenu;
        }

        public static MinMaxSlider CreateSliderMinMax(float minValue, float maxValue, float min, float max, string label, EventCallback<ChangeEvent<Vector2>> onValueChanged = null)
        {
            MinMaxSlider sliderMenu = new MinMaxSlider()
            {
                label = label,
                highLimit = max,
                lowLimit = min,
                minValue = minValue,
                maxValue = maxValue,
                showMixedValue = true
            };

            if (onValueChanged != null)
            {
                sliderMenu.RegisterValueChangedCallback<Vector2>(onValueChanged);
            }

            return sliderMenu;
        }
    }
}
#endif
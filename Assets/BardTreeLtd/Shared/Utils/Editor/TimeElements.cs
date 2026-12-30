#if UNITY_EDITOR
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class TimeElements
    {
        public static Slider CreateTimeSlider(int value, string label, EventCallback<ChangeEvent<float>> onValueChanged = null)
        {
            Slider sliderMenu = new Slider()
            {
                label = label,
                highValue = 2400,
                lowValue = 0,
                value = value,
                showInputField = true
            };

            if (onValueChanged != null)
            {
                sliderMenu.RegisterValueChangedCallback<float>(onValueChanged);
            }

            return sliderMenu;
        }

        public static VisualElement CreateNullableTimeSlider(int value, bool isEnabled, bool nullable, string label, ConditionTimeOfDay condition, bool startTime)
        {
            VisualElement element = new();
            element.style.flexDirection = FlexDirection.Column;

            Slider sliderMenu = new Slider()
            {
                label = label,
                highValue = 2400,
                lowValue = 0,
                value = value,
                showInputField = true,
            };
            sliderMenu.SetEnabled(isEnabled);

            sliderMenu.RegisterValueChangedCallback<float>(value =>
            {
                if (startTime)
                {
                    condition.startTime = new NullableValueFloat(value.newValue);
                }
                else
                {
                    condition.endTime = new NullableValueFloat(value.newValue);
                }
            });

            if (nullable)
            {
                Toggle toggle = Element.CreateToggle(isEnabled, value =>
                {
                    if (value.newValue == false)
                    {
                        if(startTime)
                            condition.startTime = new NullableValueFloat(null);
                        else
                            condition.endTime = new NullableValueFloat(null);
                    }


                    sliderMenu.SetEnabled(value.newValue);
                });
                element.Add(toggle);
            }

            element.Add(sliderMenu);

            return element;
        }
    }
}
#endif
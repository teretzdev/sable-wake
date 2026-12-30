#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class DropdownElements
    {
        public static DropdownField CreateDropdownElement(
            string value, 
            List<string> choices, 
            EventCallback<ChangeEvent<string>> onValueChanged = null,
            string label = null,
            string tooltip = null
        )
        {
            DropdownField element = new DropdownField()
            {
                choices = choices,
                label = label,
                tooltip = tooltip
            };

            element.SetValueWithoutNotify(value);

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);
            }

            return element;
        }

        public static DropdownField CreateDropdownElement(
            string value, 
            string[] choices, 
            EventCallback<ChangeEvent<string>> onValueChanged = null,
            string label = null,
            string tooltip = null
        )
        {
            DropdownField element = new DropdownField()
            {
                choices = new List<string>(choices),
                label = label,
                tooltip = tooltip
            };

            element.SetValueWithoutNotify(value);

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);
            }

            return element;
        }

       
    }
}
#endif

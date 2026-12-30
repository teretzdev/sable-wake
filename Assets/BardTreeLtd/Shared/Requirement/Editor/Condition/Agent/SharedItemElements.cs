#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Editor;
using System;
using System.Linq;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Agent
{
    internal static class SharedItemElements
    {
        public const string addOption = "Edit Collection";

        public static DropdownField CreateItemNameDropdownWithNone(string selectedValue, Func<string[]> getKeys, EventCallback<ChangeEvent<string>> onValueChanged, bool changable = true)
        {
            return CreateDropdown(selectedValue, getKeys, onValueChanged, changable);
        }

        public static DropdownField CreateItemSizeDropdownWithNone(string selectedValue, Func<string[]> getKeys, EventCallback<ChangeEvent<string>> onValueChanged, bool changable = true)
        {
            return CreateDropdown(selectedValue, getKeys, onValueChanged, changable);
        }

        public static DropdownField CreateItemTypeDropdownWithNone(string selectedValue, Func<string[]> getKeys, EventCallback<ChangeEvent<string>> onValueChanged, bool changable = true)
        {
            return CreateDropdown(selectedValue, getKeys, onValueChanged, changable);
        }

        private static DropdownField CreateDropdown(string selectedValue, Func<string[]> getKeys, EventCallback<ChangeEvent<string>> onValueChanged, bool changable)
        {
            var keys = getKeys?.Invoke() ?? Array.Empty<string>();
            var options = (new[] { "None" }).Concat(keys).Concat(new[] { addOption }).ToArray();
            var value = Array.IndexOf(options, string.IsNullOrEmpty(selectedValue) ? "None" : selectedValue);

            if (value < 0)
                value = 0;

            var dropdown = Element.CreateDropDownField(value, string.Empty, options, onValueChanged);
            dropdown.SetEnabled(changable);
            return dropdown;
        }
    }
}
#endif

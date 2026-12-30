#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Items
{
    public class ItemElements
    {
        public const string addOption = "Add New Entry";

        public static DropdownField CreateItemNameDropdownWithNone(
            int currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            var itemNameOptions = new List<string>() { "None" };
            itemNameOptions.AddRange(moduleSettings.GetItemNameCollection().GetKeys());

            return CreateItemDropdown("Name", currentValue, itemNameOptions, onValueChanged, hasAddOption);
        }

        public static DropdownField CreateItemNameDropdown(
            int currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption,
            string name = null,
            string tooltip = null
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            var itemNameOptions = new List<string>() {};
            itemNameOptions.AddRange(moduleSettings.GetItemNameCollection().GetKeys());

            return CreateItemDropdown(name ?? "Name", currentValue, itemNameOptions, onValueChanged, hasAddOption, tooltip);
        }

        public static DropdownField CreateItemTypeDropdownWithNone(
            int currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption,
            string name = null,
            string tooltip = null
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            var itemNameOptions = new List<string>() { "None" };
            itemNameOptions.AddRange(moduleSettings.GetItemTypeCollection().GetKeys());

            return CreateItemDropdown(name ?? "Type", currentValue, itemNameOptions, onValueChanged, hasAddOption, tooltip);
        }

        public static DropdownField CreateItemSizeDropdownWithNone(
            int currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption,
            string name = null,
            string tooltip = null
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            var itemNameOptions = new List<string>() { "None" };
            itemNameOptions.AddRange(moduleSettings.GetItemSizeCollection().GetKeys());

            return CreateItemDropdown(name ?? "Size", currentValue, itemNameOptions, onValueChanged, hasAddOption, tooltip);
        }

        public static DropdownField CreateItemSizeDropdown(
            int currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption,
            string name = null,
            string tooltip = null
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            var itemNameOptions = new List<string>() { };
            itemNameOptions.AddRange(moduleSettings.GetItemSizeCollection().GetKeys());

            return CreateItemDropdown(name ?? "Size", currentValue, itemNameOptions, onValueChanged, hasAddOption, tooltip);
        }

        private static DropdownField CreateItemDropdown(
            string name,
            int value,
            List<string> options,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption,
            string tooltip = null
            )
        {
            if (hasAddOption)
                options.Add(addOption);

            var element = Element.CreateDropDownField(value, name, options.ToArray(), onValueChanged, tooltip);

            if (hasAddOption)
            {
                element.RegisterCallback<BlurEvent>(e =>
                {
                    if (element.value == addOption)
                        element.value = options[0];
                });
            }

            if (onValueChanged != null)
            {
                element.RegisterValueChangedCallback(onValueChanged);
            }

            return element;
        }
    }
}
#endif

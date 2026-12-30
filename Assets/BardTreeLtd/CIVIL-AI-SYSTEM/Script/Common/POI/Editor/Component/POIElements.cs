#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem.Editor
{
    public class POIElements
    {
        public const string addOption = "Add New Entry";

        public static DropdownField CreateSlotDropdownWithAny(
            int? currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            string poiType,
            bool hasAddOption = false
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings();

            var itemNameOptions = new List<string>() { "Any" };
            itemNameOptions.AddRange(moduleSettings.GetPOITypeGroupRepository().GetCollection(poiType)?.GetKeys());


            return CreateDropdown("POI Required Type", currentValue.HasValue ? currentValue.Value + 1 : 0, itemNameOptions, onValueChanged, hasAddOption);
        }

        public static DropdownField CreateSlotDropdown(
            int? currentValue,
            EventCallback<ChangeEvent<string>> onValueChanged,
            string poiType,
            bool hasAddOption = false
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings();

            var itemNameOptions = new List<string>();
            itemNameOptions.AddRange(moduleSettings.GetPOITypeGroupRepository().GetCollection(poiType)?.GetKeys());

            return CreateDropdown("POI Required Type", currentValue.Value, itemNameOptions, onValueChanged, hasAddOption);
        }

        private static DropdownField CreateDropdown(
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

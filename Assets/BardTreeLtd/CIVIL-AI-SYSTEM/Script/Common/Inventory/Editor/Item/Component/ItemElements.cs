#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class ItemElements
    {
        public const string addOption = "Add New Entry";
        public const string missingText = "Missing Entry";

        public static string LookupProperty(
            IStringIntCollection stringIntCollection,
            int value
        )
        {
            if (stringIntCollection == null)
                return missingText;

            try
            {
                return stringIntCollection.GetById(value) ?? missingText;
            }
            catch
            {
                return missingText;
            }
        }

        public static string LookupProperty(
            IStringIntCollection stringIntCollection,
            NullableValueInt value
        )
        {
            if (stringIntCollection == null)
                return missingText;

            if (value == null)
                return "None";

            return value.HasValue 
                ? LookupProperty(stringIntCollection, value.Value)
                : "None";
        }

        public static Label CreateItemNameText(
            int value,
            bool hasAddOption = false
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            return new Label(moduleSettings.GetItemNameCollection().GetById(value) ?? "Missing");
        }

        public static Label CreateItemTypeText(
            int value,
            EventCallback<ChangeEvent<string>> onValueChanged,
            bool hasAddOption
        )
        {
            var moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);
            return new Label(moduleSettings.GetItemTypeCollection().GetById(value) ?? "Missing");
        }
    }
}
#endif

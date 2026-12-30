#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal static class SidebarElements
    {
        // Field labels will not shrink under 150 px nor dropdowns under their text by default.
        public static void FitFieldsToWidth(VisualElement root)
        {
            root.Query<Label>(className: "unity-base-field__label").ForEach(label =>
            {
                // Some fields set a deliberately short label of their own.
                if (label.style.minWidth.keyword == StyleKeyword.Null)
                    label.style.minWidth = 90;
            });

            root.Query(className: "unity-base-field__input").ForEach(input =>
            {
                input.style.minWidth = 0;
                input.style.flexShrink = 1;
                input.style.overflow = Overflow.Hidden;
            });

            root.Query<TextElement>(className: "unity-base-popup-field__text").ForEach(text =>
            {
                text.style.minWidth = 0;
                text.style.flexShrink = 1;
                text.style.overflow = Overflow.Hidden;
                text.style.whiteSpace = WhiteSpace.NoWrap;
                text.style.textOverflow = TextOverflow.Ellipsis;
            });
        }

        public static Label Header(string text)
        {
            var header = new Label(text);
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.style.marginTop = 10;
            header.style.marginBottom = 2;
            return header;
        }

        public static HelpBox Help()
        {
            var help = new HelpBox();
            help.style.display = DisplayStyle.None;
            return help;
        }

        public static void ShowHelp(HelpBox help, string message, HelpBoxMessageType type = HelpBoxMessageType.Info)
        {
            help.text = message ?? "";
            help.messageType = type;
            help.style.display = string.IsNullOrEmpty(message) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public static VisualElement Details()
        {
            var details = new VisualElement();
            details.style.marginTop = 2;
            details.style.paddingLeft = 4;
            details.style.borderLeftWidth = 2;
            details.style.borderLeftColor = new Color(1f, 1f, 1f, 0.12f);
            return details;
        }

        public static VisualElement Row()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = 2;
            return row;
        }

        public static VisualElement RevertAndSaveButtons(Action revert, Action save, string saveText, out Button revertButton, out Button saveButton, string what)
        {
            var row = Row();

            revertButton = new Button(revert) { text = "Revert", tooltip = $"Throw away the {what}'s unsaved hold point changes." };
            revertButton.style.flexGrow = 1;
            row.Add(revertButton);

            saveButton = new Button(save) { text = saveText, tooltip = $"Write the {what}'s hold points into its prefab or scene object." };
            saveButton.style.flexGrow = 2;
            row.Add(saveButton);

            return row;
        }

        public static void SetChoices(DropdownField field, List<string> choices, string value)
        {
            if (!choices.Contains(value))
                choices.Add(value);

            field.choices = choices;
            field.SetValueWithoutNotify(value);
        }

        public static Toggle SettingToggle(string label, string key, Action changed)
        {
            var toggle = new Toggle(label) { value = HoldPointEditorSettings.GetBool(key, true) };
            toggle.RegisterValueChangedCallback(evt =>
            {
                HoldPointEditorSettings.SetBool(key, evt.newValue);
                changed();
            });
            return toggle;
        }
    }
}
#endif

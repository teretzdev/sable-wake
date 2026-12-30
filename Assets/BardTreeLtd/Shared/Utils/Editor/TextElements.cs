#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class TextElements
    {
        public static TextField CreateTextField(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null)
        {
            TextField textField = new()
            {
                value = value,
                label = label,
            };

            if (onValueChanged != null)
            {
                textField.RegisterValueChangedCallback(onValueChanged);
            }

            return textField;
        }

        // Return or keypad Enter submits; Escape cancels when onCancel is given.
        public static void OnSubmit(TextField field, Action onSubmit, Action onCancel = null)
        {
            field.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                    onSubmit?.Invoke();
                else if (evt.keyCode == KeyCode.Escape)
                    onCancel?.Invoke();
            }, TrickleDown.TrickleDown);
        }

        public static TextField CreateTextArea(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null)
        {
            TextField textArea = CreateTextField(value, label, onValueChanged);

            textArea.multiline = true;

            return textArea;
        }

        public static TextElement CreateTextElement(
            string text = null, 
            EventCallback<ChangeEvent<string>> onValueChanged = null,
            string tooltip = null
        )
        {
            TextElement textArea = new()
            {
                text = text,
                tooltip = tooltip
            };

            return textArea;
        }
    }
}

#endif
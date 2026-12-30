#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class CivilConditionEditorHelper
    {
        static readonly List<string> TargetOptions = Enum.GetNames(typeof(DialogueParticipantTarget)).ToList();

        public static VisualElement CreateContainer(string title)
        {
            var container = new VisualElement();
            container.style.marginTop = 4;
            container.style.paddingLeft = 8;
            container.style.paddingRight = 8;
            container.style.paddingTop = 6;
            container.style.paddingBottom = 8;
            container.style.borderLeftWidth = 2;
            container.style.borderLeftColor = new UnityEngine.Color(0.3f, 0.7f, 0.85f, 1f);
            container.style.backgroundColor = new UnityEngine.Color(0.13f, 0.15f, 0.17f, 0.35f);
            container.Add(TextElements.CreateTextElement(title));
            return container;
        }

        public static DropdownField CreateTargetDropdown(DialogueParticipantTarget current, Action<DialogueParticipantTarget> onChanged)
        {
            var dropdown = DropdownElements.CreateDropdownElement(current.ToString(), TargetOptions, callback =>
            {
                if (Enum.TryParse(callback.newValue, out DialogueParticipantTarget next))
                    onChanged(next);
            }, "Target");
            dropdown.style.maxWidth = 200;
            return dropdown;
        }

        public static DropdownField CreateEnumDropdown<T>(T current, string label, Action<T> onChanged) where T : struct, Enum
        {
            var options = Enum.GetNames(typeof(T)).ToList();
            var dropdown = DropdownElements.CreateDropdownElement(current.ToString(), options, callback =>
            {
                if (Enum.TryParse(callback.newValue, out T next))
                    onChanged(next);
            }, label);
            dropdown.style.maxWidth = 200;
            return dropdown;
        }

        public static DropdownField CreateOperatorDropdown(NumericComparisonOperator current, Action<NumericComparisonOperator> onChanged)
        {
            return CreateEnumDropdown(current, "Operator", onChanged);
        }

        public static TextField CreateStringField(string current, string label, Action<string> onChanged)
        {
            return TextElements.CreateTextField(current, label, callback => onChanged(callback.newValue));
        }

        public static UnityEngine.UIElements.FloatField CreateFloatField(float current, string label, Action<float> onChanged)
        {
            var field = new UnityEngine.UIElements.FloatField(label) { value = current };
            field.RegisterValueChangedCallback(callback => onChanged(callback.newValue));
            return field;
        }
    }
}
#endif

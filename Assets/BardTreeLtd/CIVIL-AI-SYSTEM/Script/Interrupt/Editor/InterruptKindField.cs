#if UNITY_EDITOR
using System;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Interrupt.Editor
{
    public static class InterruptKindField
    {
        public static VisualElement Create(string label, string tooltip, InterruptKind value, Action<InterruptKind> changed)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;

            var field = new ObjectField(label)
            {
                objectType = typeof(InterruptKind),
                allowSceneObjects = false,
                value = value,
                tooltip = tooltip,
            };
            field.style.flexGrow = 1f;
            field.style.flexShrink = 1f;
            field.RegisterValueChangedCallback(callback => changed(callback.newValue as InterruptKind));

            Button create = null;
            create = new Button(() => NewInterruptKindPopup.Show(create.worldBound, kind => field.value = kind))
            {
                text = "New",
                tooltip = "Create a new interrupt kind, with its name and settings, and use it here.",
            };

            row.Add(field);
            row.Add(create);
            return row;
        }
    }
}
#endif

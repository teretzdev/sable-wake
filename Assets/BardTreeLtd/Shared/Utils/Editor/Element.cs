#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class Element
    {


        public static Toggle CreateToggle(bool value, EventCallback<ChangeEvent<bool>> onValueChanged, string label = null, string tooltip = null, bool changable = true)
        {
            Toggle toggle = new Toggle()
            {
                label = label,
                value = value,
                tooltip = tooltip,
            };

            toggle.SetEnabled(changable);

            if (onValueChanged != null)
            {
                toggle.RegisterValueChangedCallback(onValueChanged);
            }

            return toggle;
        }

        public static VisualElement CreateRow(params VisualElement[] children)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            foreach (VisualElement child in children)
            {
                row.Add(child);
            }

            return row;
        }

        public static Button CreateButton(string text, Action onClick, string tooltip = null)
        {
            Button button = new Button(onClick)
            {
                text = text,
                tooltip = tooltip
            };

            return button;
        }

        /// <param name="collapsed">
        /// True to start closed. Foldout.value is the opposite -- it is true when the foldout is
        /// open -- and this assigned it straight through, so every caller asking for a collapsed
        /// section got an open one. The flowchart asks for that on every node, which meant a
        /// fully realised connection list per node on a tree of any size.
        /// </param>
        public static Foldout CreateFoldout(string title, bool collapsed = false)
        {
            Foldout foldout = new Foldout()
            {
                text = title,
                value = !collapsed
            };

            return foldout;
        }

        public static DropdownField CreateDropDownField(int value, string label, string[] options, EventCallback<ChangeEvent<string>> onValueChanged = null, string tooltip = null)
        {
            int valueToSet = value;

            if (value >= options.Length)
            {
                valueToSet = 0;
                UnityEngine.Debug.LogWarning($"value {value} out of range. Have you got the right collection present for this Dropdown present?");
            }

            DropdownField dropdownMenu = new DropdownField()
            {
                label = label,
                choices = new List<string>(options),
                tooltip = tooltip,
            };

            dropdownMenu.SetValueWithoutNotify(options[valueToSet]);

            if (onValueChanged != null)
            {
                dropdownMenu.RegisterValueChangedCallback(onValueChanged);
            }

            return dropdownMenu;
        }

        public static ObjectField CreateObjectField(UnityEngine.Object value, System.Type type, string label, EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged = null, bool allowSceneObjects = false, string tooltip = null, bool changable = true)
        {
            ObjectField objectFieldMenu = new ObjectField()
            {
                label = label,
                objectType = type,
                value = value,
                allowSceneObjects = allowSceneObjects,
                tooltip = tooltip,
            };

            objectFieldMenu.SetEnabled(changable);

            if (onValueChanged != null)
            {
                objectFieldMenu.RegisterValueChangedCallback(onValueChanged);
            }

            return objectFieldMenu;
        }

        public static ObjectField CreateAnimationClipField(AnimationClip value, string label, EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged = null, bool allowSceneObjects = false, string tooltip = null, bool changable = true)
        {
            return CreateObjectField(value, new AnimationClip().GetType(), label, onValueChanged, allowSceneObjects, tooltip, changable);
        }

        public static VisualElement CreateVisualElementWithDynamicLabel(string labelText, Length labelWidth, VisualElement element, FlexDirection direction = FlexDirection.Column)
        {
            VisualElement section = new VisualElement();
            section.style.flexDirection = direction;

            Label label = new Label(labelText);
            label.style.width = labelWidth;

            if (labelWidth.unit == LengthUnit.Percent)
                element.style.width = Length.Percent(100 - (labelWidth.value + 5));

            section.Add(label);
            section.Add(element);

            return section;
        }

        /*public static ObjectField CreateAnimationClipField(AudioClip value, string label, EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged = null, bool allowSceneObjects = false, string tooltip = null, bool changable = true)
        {
            return CreateObjectField(value, new AudioClip().GetType(), label, onValueChanged, allowSceneObjects, tooltip, changable);
        }*/

    }
}
#endif

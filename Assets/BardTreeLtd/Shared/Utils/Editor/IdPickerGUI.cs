#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Editor
{
    // The IMGUI counterpart of IdPickerField. A typed id arrives later, through onEntered, once its popup closes.
    public static class IdPickerGUI
    {
        public static bool Draw(Rect position, GUIContent label, string value, IReadOnlyList<IdPickerOption> known,
            IdPickerSettings settings, Action<string> onEntered, out string picked)
        {
            picked = value;
            var choices = IdPickerOptions.Build(known, value, settings);
            var labels = new GUIContent[choices.Labels.Count];
            for (var i = 0; i < labels.Length; i++)
                labels[i] = new GUIContent(choices.Labels[i]);

            EditorGUI.BeginChangeCheck();
            var index = EditorGUI.Popup(position, label, choices.Selected, labels);
            if (!EditorGUI.EndChangeCheck() || index < 0 || index >= choices.Ids.Count)
                return false;

            if (choices.IsNew(index))
            {
                PopupWindow.Show(position, new IdEntryPopup(position.width, onEntered));
                return false;
            }

            picked = choices.Ids[index];
            return true;
        }
    }
}
#endif

#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Editor
{
    internal sealed class IdEntryPopup : PopupWindowContent
    {
        const string ControlName = "IdPickerEntry";
        const float Padding = 4f;

        readonly float width;
        readonly Action<string> onEntered;
        string typed = string.Empty;
        bool focused;

        public IdEntryPopup(float width, Action<string> onEntered)
        {
            this.width = width;
            this.onEntered = onEntered;
        }

        public override Vector2 GetWindowSize()
        {
            return new Vector2(width, EditorGUIUtility.singleLineHeight + Padding * 2f);
        }

        public override void OnGUI(Rect rect)
        {
            var current = Event.current;
            if (current.type == EventType.KeyDown)
            {
                if (current.keyCode == KeyCode.Return || current.keyCode == KeyCode.KeypadEnter)
                {
                    Commit();
                    current.Use();
                    return;
                }

                if (current.keyCode == KeyCode.Escape)
                {
                    editorWindow.Close();
                    current.Use();
                    return;
                }
            }

            var fieldRect = new Rect(rect.x + Padding, rect.y + Padding, rect.width - Padding * 2f, EditorGUIUtility.singleLineHeight);
            GUI.SetNextControlName(ControlName);
            typed = EditorGUI.TextField(fieldRect, typed);

            if (focused)
                return;

            EditorGUI.FocusTextInControl(ControlName);
            focused = true;
        }

        void Commit()
        {
            var entered = (typed ?? string.Empty).Trim();
            editorWindow.Close();

            if (entered.Length > 0)
                onEntered?.Invoke(entered);
        }
    }
}
#endif

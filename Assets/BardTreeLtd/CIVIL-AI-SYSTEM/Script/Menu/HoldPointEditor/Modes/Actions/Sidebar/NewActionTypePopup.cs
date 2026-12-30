#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // A window rather than PopupWindowContent: that places itself from GUI coordinates, and a UI Toolkit click has none.
    internal sealed class NewActionTypePopup : EditorWindow
    {
        const string FIELD_NAME = "NewActionTypeName";
        const float WIDTH = 260f;

        Action<int> created;
        string typed = "";
        string error;
        bool focused;

        // below is in the owner window's panel space, as a UI Toolkit element's worldBound is.
        public static void Show(EditorWindow owner, Rect below, Action<int> created)
        {
            var screen = owner != null ? new Rect(below.position + owner.position.position, below.size) : below;

            // Deferred: a window opened from inside a GenericMenu callback closes again at once.
            EditorApplication.delayCall += () =>
            {
                var popup = CreateInstance<NewActionTypePopup>();
                popup.created = created;
                popup.ShowAsDropDown(screen, new Vector2(Mathf.Max(WIDTH, screen.width), 78f));
            };
        }

        void OnGUI()
        {
            var current = Event.current;
            var submit = current.type == EventType.KeyDown && (current.keyCode == KeyCode.Return || current.keyCode == KeyCode.KeypadEnter);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("New action type", EditorStyles.boldLabel);

                GUI.SetNextControlName(FIELD_NAME);
                typed = EditorGUILayout.TextField(typed);

                if (!focused)
                {
                    EditorGUI.FocusTextInControl(FIELD_NAME);
                    focused = true;
                }

                if (!string.IsNullOrEmpty(error))
                    EditorGUILayout.HelpBox(error, MessageType.Warning);

                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Cancel", GUILayout.Width(70f)))
                        Close();

                    if (GUILayout.Button("Create", GUILayout.Width(70f)) || submit)
                        Create();
                }
            }

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
                Close();
        }

        void Create()
        {
            if (!ActionNames.TryAdd(typed, out var id, out error))
            {
                position = new Rect(position.position, new Vector2(position.width, 112f));
                Repaint();
                return;
            }

            Close();
            created?.Invoke(id);
        }
    }
}
#endif

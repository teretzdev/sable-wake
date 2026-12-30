#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interrupt.Editor
{
    internal sealed class NewInterruptKindPopup : EditorWindow
    {
        const string NAME_FIELD = "NewInterruptKindName";
        const float WIDTH = 380f;
        const float START_HEIGHT = 230f;
        const float BUTTON_WIDTH = 70f;

        Action<InterruptKind> created;
        InterruptKind draft;
        SerializedObject serializedDraft;
        string assetName = "";
        string folder;
        string error;
        bool focused;

        // below is in the owner window's panel space, as a UI Toolkit element's worldBound is.
        public static void Show(Rect below, Action<InterruptKind> created)
        {
            var owner = focusedWindow;
            var origin = owner != null ? below.position + owner.position.position : below.position;

            var popup = CreateInstance<NewInterruptKindPopup>();
            popup.titleContent = new GUIContent("New Interrupt Kind");
            popup.created = created;
            popup.ShowUtility();
            popup.position = new Rect(origin.x, origin.y + below.height, WIDTH, START_HEIGHT);
        }

        void OnEnable()
        {
            draft = CreateInstance<InterruptKind>();
            draft.hideFlags = HideFlags.DontSave;
            serializedDraft = new SerializedObject(draft);
            folder = InterruptKindAssets.DefaultFolder();
            AssemblyReloadEvents.beforeAssemblyReload += Close;
        }

        void OnDisable()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= Close;
        }

        void OnDestroy()
        {
            if (draft != null && !AssetDatabase.Contains(draft))
                DestroyImmediate(draft);
        }

        void OnGUI()
        {
            var current = Event.current;

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
            {
                Close();
                return;
            }

            var body = EditorGUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);

            GUI.SetNextControlName(NAME_FIELD);
            assetName = EditorGUILayout.TextField(new GUIContent("Name", "The asset's file name, and what the kind is called unless it has a display name."), assetName);

            if (!focused)
            {
                EditorGUI.FocusTextInControl(NAME_FIELD);
                focused = true;
            }

            DrawSettings();
            DrawFolder();

            if (!string.IsNullOrEmpty(error))
                EditorGUILayout.HelpBox(error, MessageType.Warning);

            EditorGUILayout.Space();

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Cancel", GUILayout.Width(BUTTON_WIDTH)))
                {
                    Close();
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("Create", GUILayout.Width(BUTTON_WIDTH)))
                    Create();
            }

            EditorGUILayout.Space();
            EditorGUILayout.EndVertical();

            if (current.type == EventType.Repaint && Mathf.Abs(position.height - body.height) > 1f)
                position = new Rect(position.position, new Vector2(WIDTH, body.height));
        }

        void DrawSettings()
        {
            serializedDraft.Update();

            var property = serializedDraft.GetIterator();
            property.NextVisible(true);

            while (property.NextVisible(false))
                EditorGUILayout.PropertyField(property, true);

            serializedDraft.ApplyModifiedPropertiesWithoutUndo();
        }

        void DrawFolder()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(new GUIContent("Folder", "Where the new asset is saved."), new GUIContent(folder, folder));

                if (GUILayout.Button("Change", GUILayout.Width(BUTTON_WIDTH)))
                {
                    string picked = EditorUtility.OpenFolderPanel("Interrupt kind folder", folder, "");

                    if (InterruptKindAssets.TryMakeProjectFolder(picked, out var chosen))
                    {
                        folder = chosen;
                        error = null;
                    }
                    else if (!string.IsNullOrEmpty(picked))
                    {
                        error = "Pick a folder inside this project's Assets.";
                    }

                    GUIUtility.ExitGUI();
                }
            }
        }

        void Create()
        {
            if (!InterruptKindAssets.TryCreate(draft, folder, assetName, out error))
            {
                Repaint();
                return;
            }

            var kind = draft;
            Close();
            created?.Invoke(kind);
            GUIUtility.ExitGUI();
        }
    }
}
#endif

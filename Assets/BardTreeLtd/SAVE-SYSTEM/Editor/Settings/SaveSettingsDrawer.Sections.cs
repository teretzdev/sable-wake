#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.SaveSystem.Editor
{
    public sealed partial class SaveSettingsDrawer
    {
        void DrawStorageSection()
        {
            EditorGUILayout.LabelField("Storage", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                "Configure where save files are stored. Leave a path empty to use the default location.",
                MessageType.Info);

            DrawDirectoryField(
                editorSaveDirectoryProperty,
                new GUIContent("Editor Save Directory", "Directory used when saving in the editor (outside Play mode). Default: {Project}/Saves."),
                GetDefaultEditorDirectory());

            EditorGUILayout.Space(4);

            DrawDirectoryField(
                runtimeSaveDirectoryProperty,
                new GUIContent("Runtime Save Directory", "Directory used during Play mode and in builds. Default: Application.persistentDataPath/Saves."),
                GetDefaultRuntimeDirectory());
        }

        void DrawDirectoryField(SerializedProperty property, GUIContent label, string defaultPath)
        {
            if (property == null)
            {
                EditorGUILayout.HelpBox($"{label.text} is unavailable on this asset.", MessageType.Warning);
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PropertyField(property, label);

                if (GUILayout.Button("Browse", GUILayout.Width(60)))
                {
                    var startDirectory = string.IsNullOrWhiteSpace(property.stringValue) ? defaultPath : property.stringValue;
                    var selected = EditorUtility.OpenFolderPanel(label.text, startDirectory, string.Empty);
                    if (!string.IsNullOrWhiteSpace(selected))
                        property.stringValue = selected;
                }
            }

            var resolvedPath = string.IsNullOrWhiteSpace(property.stringValue) ? defaultPath : property.stringValue;
            var exists = Directory.Exists(resolvedPath);

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(" ", $"→ {resolvedPath}", EditorStyles.miniLabel);

                if (!exists && GUILayout.Button("Create", GUILayout.Width(60)))
                    Directory.CreateDirectory(resolvedPath);
            }
        }

        static string GetDefaultEditorDirectory()
        {
            return Path.Combine(Path.GetDirectoryName(Application.dataPath), "Saves");
        }

        static string GetDefaultRuntimeDirectory()
        {
            return Path.Combine(Application.persistentDataPath, "Saves");
        }
    }
}
#endif

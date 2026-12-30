#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.SaveSystem.Editor
{
    public sealed class SaveModuleSettingsWindow : EditorWindow
    {
        SerializedObject serializedSettings;
        SaveSettingsDrawer drawer;
        Vector2 scrollPosition;
        int selectedTab;

        [MenuItem("BardTreeLtd/Save/Module Settings", false, 20)]
        public static void Open()
        {
            var window = GetWindow<SaveModuleSettingsWindow>("Save Settings");
            window.Show();
        }

        void OnEnable()
        {
            LoadSettings();
        }

        void LoadSettings()
        {
            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.Save) as SaveModuleSettings;
            if (settings == null)
                settings = Resources.Load<SaveModuleSettings>("SAVE-SYSTEM/System/ModuleSettings");

            if (settings == null)
            {
                serializedSettings = null;
                drawer = null;
                return;
            }

            serializedSettings = new SerializedObject(settings);
            drawer = new SaveSettingsDrawer();
            drawer.Bind(serializedSettings);
        }

        void OnGUI()
        {
            if (serializedSettings == null || serializedSettings.targetObject == null)
            {
                EditorGUILayout.HelpBox(
                    "No Save Module Settings asset found. Create one or place a SaveModuleSettings asset under Resources/SAVE-SYSTEM/System/.",
                    MessageType.Warning);

                if (GUILayout.Button("Retry"))
                    LoadSettings();

                if (GUILayout.Button("Create Default"))
                    CreateDefaultSettings();

                return;
            }

            selectedTab = GUILayout.Toolbar(selectedTab, SaveSettingsDrawer.TabLabels);
            EditorGUILayout.Space();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            drawer.DrawTab(selectedTab);
            EditorGUILayout.EndScrollView();
        }

        void CreateDefaultSettings()
        {
            const string root = "Assets/BardTreeLtd/Resources";
            if (!AssetDatabase.IsValidFolder(root))
                AssetDatabase.CreateFolder("Assets/BardTreeLtd", "Resources");

            const string moduleFolder = root + "/SAVE-SYSTEM";
            if (!AssetDatabase.IsValidFolder(moduleFolder))
                AssetDatabase.CreateFolder(root, "SAVE-SYSTEM");

            const string systemFolder = moduleFolder + "/System";
            if (!AssetDatabase.IsValidFolder(systemFolder))
                AssetDatabase.CreateFolder(moduleFolder, "System");

            var settings = SaveModuleSettings.CreateDefault();
            AssetDatabase.CreateAsset(settings, systemFolder + "/ModuleSettings.asset");
            AssetDatabase.SaveAssets();

            LoadSettings();
        }
    }
}
#endif

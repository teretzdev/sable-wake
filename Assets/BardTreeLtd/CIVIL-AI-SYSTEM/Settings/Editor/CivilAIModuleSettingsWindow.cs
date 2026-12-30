#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed class CivilAIModuleSettingsWindow : EditorWindow
    {
        SerializedObject serializedSettings;
        CivilAISettingsDrawer drawer;
        Vector2 scrollPosition;
        int selectedTab;

        [MenuItem("BardTreeLtd/Civil AI/Module Settings", false, 20)]
        public static void Open()
        {
            var window = GetWindow<CivilAIModuleSettingsWindow>("Civil AI Settings");
            window.Show();
        }

        void OnEnable()
        {
            LoadSettings();
        }

        void LoadSettings()
        {
            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI) as CivilAIModuleSettings;
            if (settings == null)
            {
                var settingsPath = SettingsLoader.GetModuleSettingsLocation();
                settings = Resources.Load<CivilAIModuleSettings>(settingsPath);
            }

            if (settings == null)
            {
                serializedSettings = null;
                drawer = null;
                return;
            }

            serializedSettings = new SerializedObject(settings);
            drawer = new CivilAISettingsDrawer();
            drawer.Bind(serializedSettings);
        }

        void OnGUI()
        {
            if (serializedSettings == null || serializedSettings.targetObject == null)
            {
                EditorGUILayout.HelpBox(
                    "No Civil AI Module Settings asset found. Create one via BardTreeLtd > Civil AI > Module Settings or place a CivilAIModuleSettings asset under Resources/CIVIL-AI-SYSTEM/System/.",
                    MessageType.Warning);

                if (GUILayout.Button("Retry"))
                    LoadSettings();

                if (GUILayout.Button("Create Default"))
                    CreateDefaultSettings();

                return;
            }

            selectedTab = GUILayout.Toolbar(selectedTab, CivilAISettingsDrawer.TabLabels);
            EditorGUILayout.Space();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            drawer.DrawTab(selectedTab);
            EditorGUILayout.EndScrollView();
        }

        void CreateDefaultSettings()
        {
            CivilAIModuleSettings newSettings = CivilAIModuleSettings.CreateDefault();
            AssetDatabase.CreateAsset(newSettings, SettingsLoader.GetModuleSettingsAssetPath());
            AssetDatabase.SaveAssets();

            LoadSettings();
        }
    }
}
#endif

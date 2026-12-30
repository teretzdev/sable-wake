using System.IO;
using System.Reflection;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.SaveSystem
{
    public class SaveModuleSettings : ScriptableObject, IModuleSettings
    {
        [Tooltip("Save directory used during editor sessions (outside Play mode). Leave empty to use {Project}/Saves.")]
        [SerializeField] string editorSaveDirectory = string.Empty;

        [Tooltip("Save directory used at runtime (Play mode and builds). Leave empty to use Application.persistentDataPath/Saves.")]
        [SerializeField] string runtimeSaveDirectory = string.Empty;

        public string ModuleId => ModuleIdentifier.Save;
        public int SettingsVersion => 1;
        public IModuleLoaderSettings LoaderSettings { get; private set; } = new SaveModuleLoaderSettings();

        public string EditorSaveDirectory => editorSaveDirectory;
        public string RuntimeSaveDirectory => runtimeSaveDirectory;

        public string GetSaveDirectory()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return ResolveEditorSaveDirectory();
#endif
            return ResolveRuntimeSaveDirectory();
        }

        public string ResolveEditorSaveDirectory()
        {
            if (!string.IsNullOrWhiteSpace(editorSaveDirectory))
                return editorSaveDirectory;

            return Path.Combine(Path.GetDirectoryName(Application.dataPath), "Saves");
        }

        public string ResolveRuntimeSaveDirectory()
        {
            if (!string.IsNullOrWhiteSpace(runtimeSaveDirectory))
                return runtimeSaveDirectory;

            return Path.Combine(Application.persistentDataPath, "Saves");
        }

        public void Validate()
        {
        }

        public T GetProperty<T>(string propertyName)
        {
            try
            {
                var field = GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null)
                    return (T)field.GetValue(this);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Error getting property {propertyName}: {ex.Message}");
            }
            return default;
        }

        public void SetProperty(string propertyName, object value)
        {
            try
            {
                var field = GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null)
                    field.SetValue(this, value);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Error setting property {propertyName}: {ex.Message}");
            }
        }

        public static SaveModuleSettings CreateDefault()
        {
            return CreateInstance<SaveModuleSettings>();
        }

        class SaveModuleLoaderSettings : IModuleLoaderSettings
        {
        }
    }
}

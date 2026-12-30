#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BardTreeLtd.SaveSystem.Editor
{
    public static class SaveCoordinatorEditorTools
    {
        [MenuItem("BardTreeLtd/Save/Save Active Scene To Default Slot")]
        public static void SaveActiveSceneToDefaultSlot()
        {
            var coordinator = FindCoordinatorInOpenScenes();
            if (coordinator == null)
                return;

            coordinator.SaveToSlot();
            Debug.Log($"Saved scene state to default slot using '{coordinator.name}'.", coordinator);
        }

        [MenuItem("BardTreeLtd/Save/Load Active Scene From Default Slot", true)]
        static bool ValidateLoadActiveSceneFromDefaultSlot() => Application.isPlaying;

        [MenuItem("BardTreeLtd/Save/Load Active Scene From Default Slot")]
        public static void LoadActiveSceneFromDefaultSlot()
        {
            var coordinator = FindCoordinatorInOpenScenes();
            if (coordinator == null)
                return;

            LoadFromSlot(coordinator);
        }

        [MenuItem("BardTreeLtd/Save/Save Active Scene To File...")]
        public static void SaveActiveSceneToFile()
        {
            var coordinator = FindCoordinatorInOpenScenes();
            if (coordinator == null)
                return;

            SaveUsingDialog(coordinator);
        }

        [MenuItem("BardTreeLtd/Save/Load Active Scene From File...", true)]
        static bool ValidateLoadActiveSceneFromFile() => Application.isPlaying;

        [MenuItem("BardTreeLtd/Save/Load Active Scene From File...")]
        public static void LoadActiveSceneFromFile()
        {
            var coordinator = FindCoordinatorInOpenScenes();
            if (coordinator == null)
                return;

            LoadUsingDialog(coordinator);
        }

        public static bool SaveUsingDialog(SaveCoordinator coordinator, string slotId = null)
        {
            var path = EditorUtility.SaveFilePanel(
                "Save Scene State",
                ResolveDefaultDirectory(),
                ResolveDefaultFileName(coordinator),
                "json");

            return string.IsNullOrWhiteSpace(path) ? false : SaveToPath(coordinator, path, slotId);
        }

        public static bool LoadUsingDialog(SaveCoordinator coordinator)
        {
            var path = EditorUtility.OpenFilePanel(
                "Load Scene State",
                ResolveDefaultDirectory(),
                "json");

            return string.IsNullOrWhiteSpace(path) ? false : LoadFromPath(coordinator, path);
        }

        public static bool SaveToPath(SaveCoordinator coordinator, string path, string slotId = null)
        {
            if (coordinator == null || string.IsNullOrWhiteSpace(path))
                return false;

            var serializer = new JsonSaveSerializer();
            var saveData = coordinator.Capture(slotId);
            var json = serializer.Serialize(saveData, typeof(SaveGameData), true);
            var directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(path, json ?? string.Empty);
            RefreshAssetDatabaseIfNeeded(path);

            Debug.Log($"Saved scene state to '{path}'.", coordinator);
            return true;
        }

        public static bool LoadFromPath(SaveCoordinator coordinator, string path)
        {
            if (coordinator == null || string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return false;

            var serializer = new JsonSaveSerializer();
            var saveData = serializer.Deserialize<SaveGameData>(File.ReadAllText(path));
            if (saveData == null)
            {
                Debug.LogWarning($"Could not deserialize save data from '{path}'.", coordinator);
                return false;
            }

            EnsureEditorServicesInitialized();
            PrepareEditorRestore();
            coordinator.Restore(saveData);
            FinalizeEditorRestore();
            Debug.Log($"Loaded scene state from '{path}'.", coordinator);
            return true;
        }

        public static bool LoadFromSlot(SaveCoordinator coordinator, string slotId = null)
        {
            if (coordinator == null)
                return false;

            var saveData = coordinator.LoadFromSlot(slotId);
            if (saveData == null)
            {
                Debug.LogWarning("No save file was found for the requested slot.", coordinator);
                return false;
            }

            EnsureEditorServicesInitialized();
            PrepareEditorRestore();
            coordinator.Restore(saveData);
            FinalizeEditorRestore();
            Debug.Log($"Loaded scene state from slot using '{coordinator.name}'.", coordinator);
            return true;
        }

        static SaveCoordinator FindCoordinatorInOpenScenes()
        {
            var coordinators = Object.FindObjectsByType<SaveCoordinator>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(entry => entry != null && entry.gameObject.scene.IsValid())
                .OrderBy(entry => entry.gameObject.scene.path)
                .ThenBy(entry => entry.name)
                .ToArray();

            if (coordinators.Length == 0)
            {
                Debug.LogWarning($"No {nameof(SaveCoordinator)} was found in the open scenes.");
                return null;
            }

            if (coordinators.Length > 1)
            {
                Debug.LogWarning(
                    $"Multiple {nameof(SaveCoordinator)} instances were found. Using '{coordinators[0].name}'.",
                    coordinators[0]);
            }

            return coordinators[0];
        }

        static void PrepareEditorRestore()
        {
            if (Application.isPlaying)
                return;

            var rootObjects = Enumerable.Range(0, SceneManager.sceneCount)
                .Select(SceneManager.GetSceneAt)
                .Where(scene => scene.IsValid() && scene.isLoaded)
                .SelectMany(scene => scene.GetRootGameObjects())
                .ToArray();

            for (var i = 0; i < rootObjects.Length; i++)
                Undo.RegisterFullObjectHierarchyUndo(rootObjects[i], "Load Save State");
        }

        static void EnsureEditorServicesInitialized()
        {
            if (Application.isPlaying || ModuleInitializer.IsInitialized())
                return;

            ModuleInitializer.Instance.InitializeModules();
        }

        static void FinalizeEditorRestore()
        {
            if (Application.isPlaying)
                return;

            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.MarkSceneDirty(scene);
            }

            SceneView.RepaintAll();
        }

        static string ResolveDefaultDirectory()
        {
            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.Save) as SaveModuleSettings;
            if (settings != null)
                return settings.ResolveEditorSaveDirectory();

            return Path.GetDirectoryName(new DiskSaveFileStore().GetPath("autosave"));
        }

        static string ResolveDefaultFileName(SaveCoordinator coordinator)
        {
            var scene = coordinator != null ? coordinator.gameObject.scene : SceneManager.GetActiveScene();
            var sceneName = string.IsNullOrWhiteSpace(scene.name) ? "Scene" : scene.name;
            return $"{sceneName}-save";
        }

        static void RefreshAssetDatabaseIfNeeded(string path)
        {
            var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            var fullPath = Path.GetFullPath(path);
            if (fullPath.StartsWith(projectRoot, System.StringComparison.OrdinalIgnoreCase))
                AssetDatabase.Refresh();
        }
    }
}
#endif

// Editor helper: makes Assets/Scenes/Main.unity and adds it to the build settings.
// The game needs no scene objects because BreachlineGame boots through RuntimeInitializeOnLoadMethod.

#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Breachline.EditorTools
{
    public static class BreachlineSetup
    {
        private const string SceneDir = "Assets/Scenes";
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Breachline/Create Main Scene")]
        public static void CreateMainScene()
        {
            if (!Directory.Exists(SceneDir)) Directory.CreateDirectory(SceneDir);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool found = false;
            foreach (var s in scenes) if (s.path == ScenePath) found = true;
            if (!found)
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
            Debug.Log("Breachline: Main scene is ready at " + ScenePath + " and is in the build settings.");
        }

        // Open the Main scene on first project load if it does not exist yet.
        [InitializeOnLoadMethod]
        private static void EnsureMainScene()
        {
            if (File.Exists(ScenePath)) return;
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(ScenePath) && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if (SceneManager.GetActiveScene().isDirty)
                    {
                        Debug.Log("Breachline: save your scene, then use Breachline > Create Main Scene.");
                        return;
                    }
                    CreateMainScene();
                }
            };
        }
    }
}
#endif

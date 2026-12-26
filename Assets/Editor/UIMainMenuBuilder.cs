// Builds the main menu scene (Assets/Scenes/MainMenu.unity) from code (T41).
// The scene is the Sable dusk sky (skybox, sun, fill and Sable/Grade on the camera) behind the
// MainMenuUI canvas, which is built at runtime in the SableUi style. The same script registers the
// build scene list: MainMenu first, then every gameplay scene that exists on this branch.
// Do not edit MainMenu.unity by hand; change this script and rebuild.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.UIMainMenuBuilder.Build -logFile Temp/uimenu-build.log

using System.Collections.Generic;
using System.IO;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class UIMainMenuBuilder
    {
        public const string ScenePath = "Assets/Scenes/MainMenu.unity";

        // Build Settings order: the menu boots first, then the gameplay scenes it loads.
        static readonly string[] SceneOrder =
        {
            ScenePath,
            "Assets/Scenes/Garage.unity",
            "Assets/Scenes/Junkyard.unity",
            "Assets/Scenes/Arena.unity",
            "Assets/Scenes/Raid_MechaDepot.unity",
            "Assets/Scenes/Main.unity",
        };

        [MenuItem("Breachline/Build Main Menu Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(SableLookBuilder.MaterialDir);
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Sable look: dusk sky, warm key sun, cool fill; the menu panel sits on the left.
            // Same key angle as JunkyardSceneBuilder, so the shared SableSkyMat keeps its sun disc.
            var keyEuler = new Vector3(40f, -32f, 0f);
            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.004f);
            SableLookBuilder.KeyLight(keyEuler, 1.20f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.34f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 3f, -10f);
            camGo.transform.LookAt(new Vector3(0f, 3.4f, 0f));
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());

            var menuGo = new GameObject("MainMenu");
            menuGo.AddComponent<MainMenuUI>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] MAIN MENU SCENE BUILT " + ScenePath);
        }

        /// <summary>Put the main menu first and every existing gameplay scene after it in Build Settings.</summary>
        public static void RegisterScenes()
        {
            var list = new List<EditorBuildSettingsScene>();
            for (int i = 0; i < SceneOrder.Length; i++)
                if (File.Exists(SceneOrder[i])) list.Add(new EditorBuildSettingsScene(SceneOrder[i], true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}

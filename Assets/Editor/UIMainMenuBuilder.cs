// Builds the main menu scene (Assets/Scenes/MainMenu.unity) from code (T41).
// The scene is the Sable dusk sky (skybox, sun, fill and Sable/Grade on the camera) behind the
// MainMenuUI canvas, which is built at runtime in the SableUi style. The same script registers the
// build scene list: MainMenu first, then Garage, Junkyard and Main.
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

        // Build Settings order: the menu boots first, then the scenes it loads.
        static readonly string[] SceneOrder =
        {
            ScenePath,
            "Assets/Scenes/Garage.unity",
            "Assets/Scenes/Arena.unity",
            "Assets/Scenes/Junkyard.unity",
            "Assets/Scenes/Main.unity",
        };

        [MenuItem("Breachline/Build Main Menu Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Sable look: dusk sky, warm key sun, cool fill; the menu panel sits on the left.
            // Same key angle as JunkyardSceneBuilder, so the shared SableSkyMat keeps its sun disc.
            var keyEuler = new Vector3(26f, 196f, 0f);
            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.010f);
            SableLookBuilder.KeyLight(keyEuler, 1.45f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.25f);
            SableLookBuilder.RimLight(new Vector3(16f, 202f, 0f), 0.32f);

            // Backdrop world behind the menu: bay deck, a service mech on the right, salvage towers.
            Material deckMat = SableLookBuilder.Surface("MenuDeckMat.mat", SablePalette.DeckFloor, 0.30f, 0.34f, 3f, 0.60f, 0.14f, 0.50f);
            Material hullMat = SableLookBuilder.Surface("MenuHullMat.mat", SablePalette.HullPlate, 0.40f, 0.40f, 2f, 0.55f, 0.14f, 0.45f);
            Material frameMat = SableLookBuilder.Surface("MenuFrameMat.mat", SablePalette.HullDark, 0.50f, 0.42f, 2.5f, 0.50f, 0.14f, 0.40f);
            Material rustMat = SableLookBuilder.Surface("MenuRustMat.mat", SablePalette.Rust, 0.35f, 0.30f, 1.5f, 0.55f, 0.18f, 0.60f);
            Material glowMat = SableLookBuilder.Surface("MenuGlowMat.mat", SablePalette.SignalAmber, 0.10f, 0.40f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.LampGlow);
            Material hazardMat = SableLookBuilder.Hazard("MenuHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.1f);
            Material visorMat = SableLookBuilder.Surface("MenuVisorMat.mat", new Color(0.10f, 0.40f, 0.75f), 0.20f, 0.65f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.25f, 0.72f, 1.00f));
            Material towerMat = SableLookBuilder.Surface("MenuTowerMat.mat", new Color(0.10f, 0.12f, 0.15f), 0.25f, 0.25f, 12f, 0.25f, 0.08f, 0.30f);
            Material windowMat = SableLookBuilder.Surface("MenuWindowMat.mat", new Color(0.20f, 0.22f, 0.24f), 0.15f, 0.55f, 1f, 0.15f, 0.05f, 0.10f, new Color(0.55f, 0.40f, 0.20f));

            WorldBuild.Box(null, "Menu Deck", new Vector3(0f, -0.1f, 2f), new Vector3(80f, 0.2f, 70f), 0f, deckMat, Layers.Ground);
            WorldBuild.Box(null, "Menu Back Wall", new Vector3(0f, 3.1f, 15f), new Vector3(56f, 6.2f, 0.8f), 0f, frameMat, Layers.Wall);
            for (int i = 0; i < 10; i++)
            {
                WorldBuild.Box(null, "Menu Wall Rib " + i, new Vector3(-22.5f + i * 5f, 3.1f, 14.55f), new Vector3(0.36f, 6.2f, 0.28f), 0f, hullMat, Layers.Wall);
            }
            // Roll-up bay door with a teal status strip and warm lamp bars on the back wall.
            WorldBuild.Box(null, "Menu Bay Door", new Vector3(3.2f, 2.2f, 14.60f), new Vector3(6.4f, 4.2f, 0.10f), 0f, hullMat, Layers.Wall);
            for (int i = 0; i < 5; i++)
                WorldBuild.Box(null, "Menu Door Slat " + i, new Vector3(3.2f, 0.6f + i * 0.8f, 14.53f), new Vector3(6.2f, 0.10f, 0.06f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Door Status", new Vector3(3.2f, 4.42f, 14.50f), new Vector3(4.6f, 0.16f, 0.08f), 0f, visorMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Wall Lamp A", new Vector3(-4.5f, 4.9f, 14.45f), new Vector3(3.4f, 0.16f, 0.16f), 0f, glowMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Wall Lamp B", new Vector3(10f, 4.9f, 14.45f), new Vector3(3.4f, 0.16f, 0.16f), 0f, glowMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Wall Beam", new Vector3(0f, 4.9f, 14.5f), new Vector3(56f, 0.38f, 0.36f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Wall Kick", new Vector3(0f, 0.45f, 14.55f), new Vector3(56f, 0.9f, 0.3f), 0f, frameMat, Layers.Wall);
            // Distant scrap towers over the wall.
            for (int i = 0; i < 10; i++)
            {
                float tx = -30f + i * 7.2f;
                float th = 12f + ((i * 5) % 17);
                WorldBuild.Box(null, "Menu Tower " + i, new Vector3(tx, th * 0.5f, 28f + (i % 3) * 6f), new Vector3(5f, th, 5f), 0f, towerMat, Layers.Debris);
                if (i % 2 == 0)
                    WorldBuild.Box(null, "Menu Tower Lights " + i, new Vector3(tx, th - 2.2f, 25.4f + (i % 3) * 6f), new Vector3(3.2f, 0.45f, 0.12f), 0f, windowMat, Layers.Debris);
                if (i % 4 == 1)
                    WorldBuild.Box(null, "Menu Tower Beacon " + i, new Vector3(tx, th + 0.35f, 28f + (i % 3) * 6f), new Vector3(0.5f, 0.5f, 0.5f), 0f, glowMat, Layers.Debris, true, true);
            }
            // Far crane silhouette against the sky.
            WorldBuild.Box(null, "Menu Crane Mast", new Vector3(-14f, 12f, 32f), new Vector3(1.4f, 24f, 1.4f), 0f, towerMat, Layers.Debris);
            WorldBuild.Box(null, "Menu Crane Boom", new Vector3(-6f, 22f, 32f), new Vector3(18f, 0.9f, 0.9f), 0f, towerMat, Layers.Debris, true, false);
            WorldBuild.Box(null, "Menu Crane Light", new Vector3(2.2f, 21.3f, 32f), new Vector3(0.55f, 0.42f, 0.55f), 0f, glowMat, Layers.Debris, true, true);
            // Service mech on the right of the frame: legs, chassis, core, arms and weapons.
            var mech = new GameObject("Menu Mech");
            mech.transform.position = new Vector3(3.2f, 0f, 0.7f);
            mech.transform.rotation = Quaternion.Euler(0f, 20f, 0f);
            WorldBuild.Box(mech.transform, "Mech Leg L", new Vector3(-0.62f, 1.05f, 0f), new Vector3(0.62f, 2.1f, 0.72f), 0f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Leg R", new Vector3(0.62f, 1.05f, 0f), new Vector3(0.62f, 2.1f, 0.72f), 0f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Foot L", new Vector3(-0.62f, 0.18f, 0.16f), new Vector3(0.78f, 0.36f, 1.15f), 0f, hullMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Foot R", new Vector3(0.62f, 0.18f, 0.16f), new Vector3(0.78f, 0.36f, 1.15f), 0f, hullMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Chassis", new Vector3(0f, 3.0f, 0f), new Vector3(2.3f, 1.55f, 1.5f), 0f, hullMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Chest Plate", new Vector3(0f, 3.05f, 0.78f), new Vector3(1.7f, 1.0f, 0.18f), 0f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Chest Core", new Vector3(0f, 3.1f, 0.90f), new Vector3(0.55f, 0.42f, 0.08f), 0f, visorMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Chest Trim L", new Vector3(-0.62f, 3.05f, 0.88f), new Vector3(0.14f, 0.72f, 0.06f), 0f, rustMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Chest Trim R", new Vector3(0.62f, 3.05f, 0.88f), new Vector3(0.14f, 0.72f, 0.06f), 0f, rustMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Core", new Vector3(0f, 4.15f, 0f), new Vector3(0.9f, 0.7f, 0.9f), 0f, hullMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Visor", new Vector3(0f, 4.18f, 0.46f), new Vector3(0.62f, 0.18f, 0.08f), 0f, visorMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Shoulder L", new Vector3(-1.45f, 3.35f, 0f), new Vector3(0.62f, 0.72f, 1.0f), 0f, rustMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Shoulder R", new Vector3(1.45f, 3.35f, 0f), new Vector3(0.62f, 0.72f, 1.0f), 0f, rustMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Arm L", new Vector3(-1.42f, 2.55f, 0.1f), new Vector3(0.44f, 1.1f, 0.48f), 12f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Arm R", new Vector3(1.42f, 2.55f, 0.1f), new Vector3(0.44f, 1.1f, 0.48f), -12f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Gun L", new Vector3(-1.42f, 2.35f, 1.15f), new Vector3(0.32f, 0.32f, 1.9f), 0f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Gun R", new Vector3(1.42f, 2.35f, 1.15f), new Vector3(0.32f, 0.32f, 1.9f), 0f, frameMat, Layers.Mech);
            WorldBuild.Box(mech.transform, "Mech Muzzle Glow L", new Vector3(-1.42f, 2.35f, 2.12f), new Vector3(0.22f, 0.22f, 0.08f), 0f, glowMat, Layers.Interact, true, true);
            WorldBuild.Box(mech.transform, "Mech Muzzle Glow R", new Vector3(1.42f, 2.35f, 2.12f), new Vector3(0.22f, 0.22f, 0.08f), 0f, glowMat, Layers.Interact, true, true);
            // Bay hazard ring and crates around the mech.
            WorldBuild.Box(null, "Menu Bay Line N", new Vector3(3.2f, 0.03f, 4.2f), new Vector3(6.6f, 0.05f, 0.22f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Menu Bay Line S", new Vector3(3.2f, 0.03f, -2.8f), new Vector3(6.6f, 0.05f, 0.22f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Menu Bay Line W", new Vector3(-0.1f, 0.03f, 0.7f), new Vector3(0.22f, 0.05f, 7.0f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Menu Bay Line E", new Vector3(6.5f, 0.03f, 0.7f), new Vector3(0.22f, 0.05f, 7.0f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Menu Crate A", new Vector3(-2.2f, 0.75f, 3.6f), new Vector3(1.5f, 1.5f, 1.5f), 12f, rustMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Crate B", new Vector3(8.2f, 0.65f, 4.2f), new Vector3(1.3f, 1.3f, 1.3f), -18f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Crate C", new Vector3(8.4f, 0.6f, 1.6f), new Vector3(1.2f, 1.2f, 1.2f), 24f, rustMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Drum A", new Vector3(-2.6f, 0.55f, 1.4f), new Vector3(0.9f, 1.1f, 0.9f), 0f, rustMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Lamp Post", new Vector3(7.2f, 2.2f, -1.2f), new Vector3(0.24f, 4.4f, 0.24f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Menu Lamp Head", new Vector3(7.2f, 4.45f, -1.2f), new Vector3(0.9f, 0.22f, 0.6f), 0f, glowMat, Layers.Wall);
            SableLookBuilder.PointLight(null, "Menu Key Practical", new Vector3(1.4f, 3.6f, -3.2f), SablePalette.PracticalWarm, 3.2f, 14f);
            SableLookBuilder.PointLight(null, "Menu Rim Practical", new Vector3(6.4f, 3.0f, 0.2f), SablePalette.PracticalCool, 1.8f, 12f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(-0.4f, 2.6f, -10.8f);
            camGo.transform.LookAt(new Vector3(1.4f, 2.4f, 0.6f));
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());

            var menuGo = new GameObject("MainMenu");
            menuGo.AddComponent<MainMenuUI>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] MAIN MENU SCENE BUILT " + ScenePath);
        }

        /// <summary>Put the main menu first and the gameplay scenes after it in Build Settings.</summary>
        public static void RegisterScenes()
        {
            var list = new List<EditorBuildSettingsScene>();
            for (int i = 0; i < SceneOrder.Length; i++)
                if (File.Exists(SceneOrder[i])) list.Add(new EditorBuildSettingsScene(SceneOrder[i], true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}

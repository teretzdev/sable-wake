// Builds the Garage scene (Assets/Scenes/Garage.unity) from code.
// The box mech uses WorldBuild.Part and the tier materials; GarageUI builds the uGUI screen at runtime.
// The bay set (hull walls, beams, lamps, bay plate, crates) dresses the 3D view. Look values come
// from SableLookBuilder and SablePalette. Do not edit Garage.unity by hand; change this script and rebuild.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.GarageSceneBuilder.Build -logFile Temp/garage-build.log

using System.IO;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class GarageSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Garage.unity";
        private const string MaterialDir = "Assets/Materials";

        [MenuItem("Breachline/Build Garage Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MaterialDir);
            AssetDatabase.Refresh();

            // Look: painted plates, grime, warm key sun and cool fill (SablePalette).
            var keyEuler = new Vector3(44f, -34f, 0f);
            Material floorMat = SableLookBuilder.Surface("GarageFloorMat.mat", SablePalette.DeckFloor, 0.30f, 0.34f, 3f, 0.60f, 0.14f, 0.50f);
            Material hullMat = SableLookBuilder.Surface("GarageHullMat.mat", SablePalette.HullPlate, 0.35f, 0.34f, 2f, 0.55f, 0.14f, 0.45f);
            Material frameMat = SableLookBuilder.Surface("GarageFrameMat.mat", SablePalette.HullDark, 0.45f, 0.40f, 2.5f, 0.50f, 0.14f, 0.40f);
            Material crateMat = SableLookBuilder.Surface("GarageCrateMat.mat", SablePalette.Rust, 0.30f, 0.28f, 1.2f, 0.55f, 0.18f, 0.60f);
            Material lampMat = SableLookBuilder.Surface("GarageLampMat.mat", SablePalette.SignalAmber, 0.10f, 0.35f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.LampGlow);
            Material hazardMat = SableLookBuilder.Surface("GarageHazardMat.mat", SablePalette.SignalOrange, 0.25f, 0.35f, 1f, 0.30f, 0.10f, 0.25f, SablePalette.HazardGlow);
            Material common = SableLookBuilder.Surface("GarageCommonMat.mat", BoxMechView.ColorForTier(PartTier.Common), 0.45f, 0.52f, 1.0f, 0.50f, 0.14f, 0.22f);
            Material uncommon = SableLookBuilder.Surface("GarageUncommonMat.mat", BoxMechView.ColorForTier(PartTier.Uncommon), 0.45f, 0.52f, 1.0f, 0.50f, 0.14f, 0.22f);
            Material rare = SableLookBuilder.Surface("GarageRareMat.mat", BoxMechView.ColorForTier(PartTier.Rare), 0.45f, 0.52f, 1.0f, 0.50f, 0.14f, 0.22f);
            Material epic = SableLookBuilder.Surface("GarageEpicMat.mat", BoxMechView.ColorForTier(PartTier.Epic), 0.45f, 0.52f, 1.0f, 0.50f, 0.14f, 0.22f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.012f);
            SableLookBuilder.KeyLight(keyEuler, 1.30f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.36f);

            // Floor and bay shell (hull walls, ceiling beams, lamp bars).
            WorldBuild.Box(null, "Garage Floor", new Vector3(0f, -0.1f, 0f), new Vector3(24f, 0.2f, 24f), 0f,
                floorMat, Layers.Ground);
            WorldBuild.Box(null, "Garage Back Wall", new Vector3(0f, 3f, 8f), new Vector3(24f, 6f, 0.6f), 0f, hullMat, Layers.Wall);
            WorldBuild.Box(null, "Garage Wall West", new Vector3(-11.7f, 3f, 0f), new Vector3(0.6f, 6f, 24f), 0f, hullMat, Layers.Wall);
            WorldBuild.Box(null, "Garage Wall East", new Vector3(11.7f, 3f, 0f), new Vector3(0.6f, 6f, 24f), 0f, hullMat, Layers.Wall);
            for (int i = 0; i < 3; i++)
            {
                WorldBuild.Box(null, "Garage Beam " + i, new Vector3(0f, 5.85f, -4f + i * 4.5f),
                    new Vector3(23.4f, 0.35f, 0.45f), 0f, frameMat, Layers.Wall);
            }
            for (int i = 0; i < 2; i++)
            {
                WorldBuild.Box(null, "Garage Lamp " + i, new Vector3(0f, 5.55f, -0.6f + i * 4.2f),
                    new Vector3(5.5f, 0.12f, 0.55f), 0f, lampMat, Layers.Wall);
            }

            // Mech bay plate with a hazard border.
            WorldBuild.Box(null, "Bay Plate", new Vector3(0f, 0.02f, 0f), new Vector3(7f, 0.04f, 7f), 0f, frameMat, Layers.Ground);
            WorldBuild.Box(null, "Bay Line N", new Vector3(0f, 0.02f, 3.8f), new Vector3(7.4f, 0.04f, 0.22f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Bay Line S", new Vector3(0f, 0.02f, -3.8f), new Vector3(7.4f, 0.04f, 0.22f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Bay Line W", new Vector3(-3.8f, 0.02f, 0f), new Vector3(0.22f, 0.04f, 7.4f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Bay Line E", new Vector3(3.8f, 0.02f, 0f), new Vector3(0.22f, 0.04f, 7.4f), 0f, hazardMat, Layers.Interact, true, true);

            // Crates, locker and tool bench at the back of the bay.
            WorldBuild.Box(null, "Crate A", new Vector3(-7.6f, 0.7f, 4.4f), new Vector3(1.4f, 1.4f, 1.4f), 8f, crateMat, Layers.Wall);
            WorldBuild.Box(null, "Crate B", new Vector3(-9.2f, 0.6f, 3.1f), new Vector3(1.2f, 1.2f, 1.2f), -14f, crateMat, Layers.Wall);
            WorldBuild.Box(null, "Crate C", new Vector3(-7.9f, 1.85f, 4.5f), new Vector3(0.9f, 0.9f, 0.9f), 22f, crateMat, Layers.Wall);
            WorldBuild.Box(null, "Locker", new Vector3(8.9f, 1.6f, 4.8f), new Vector3(1.8f, 3.2f, 1.0f), -4f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Tool Bench", new Vector3(6.4f, 0.95f, 4.9f), new Vector3(2.6f, 0.18f, 1.0f), 0f, hullMat, Layers.Wall);
            WorldBuild.Box(null, "Tool Bench Leg L", new Vector3(5.3f, 0.45f, 4.9f), new Vector3(0.16f, 0.9f, 0.9f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Tool Bench Leg R", new Vector3(7.5f, 0.45f, 4.9f), new Vector3(0.16f, 0.9f, 0.9f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Crate D", new Vector3(9.4f, 0.55f, 1.4f), new Vector3(1.1f, 1.1f, 1.1f), 30f, crateMat, Layers.Wall);

            // Camera in front of the mech; Sable/Grade adds contrast, split tone and vignette.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 3.0f, -8.4f);
            camGo.transform.LookAt(new Vector3(0f, 1.95f, 0f));
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());

            var root = new GameObject("GarageRoot");
            var mechGo = new GameObject("Box Mech");
            mechGo.transform.SetParent(root.transform, false);
            mechGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // face the camera, weapons forward
            var view = mechGo.AddComponent<BoxMechView>();
            view.tierMaterials = new[] { common, uncommon, rare, epic };
            view.Build(SaveRules.StarterMech());

            var ui = root.AddComponent<GarageUI>();
            ui.mechView = view;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] GARAGE SCENE BUILT " + ScenePath);
        }
    }
}

// Builds the Arena scene (Assets/Scenes/Arena.unity) from code (T13, design doc Step 2).
// Floor 80 x 80 m, 4 cover pillars, 2 side catwalks with ramps, 2 m walls, one key light, spawns.
// The box mechs, movement and HUD are built at runtime by ArenaMatch and ArenaHud.
// Do not edit Arena.unity by hand; change this script and rebuild.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.ArenaSceneBuilder.Build -logFile Temp/arena-build.log

using System.Collections.Generic;
using System.IO;
using Breachline.Arena;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class ArenaSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Arena.unity";

        [MenuItem("Breachline/Build Arena Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Materials");
            AssetDatabase.Refresh();

            var keyEuler = new Vector3(46f, -30f, 0f);
            Material floorMat = SableLookBuilder.Surface("ArenaFloorMat.mat", new Color(0.24f, 0.25f, 0.27f), 0.30f, 0.30f, 4f, 0.55f, 0.14f, 0.50f);
            Material coverMat = SableLookBuilder.Surface("ArenaCoverMat.mat", new Color(0.14f, 0.15f, 0.17f), 0.40f, 0.38f, 2f, 0.50f, 0.14f, 0.40f);
            Material wallMat = SableLookBuilder.Surface("ArenaWallMat.mat", new Color(0.20f, 0.21f, 0.24f), 0.35f, 0.36f, 2f, 0.55f, 0.14f, 0.45f);
            Material catwalkMat = SableLookBuilder.Surface("ArenaCatwalkMat.mat", new Color(0.28f, 0.29f, 0.32f), 0.40f, 0.40f, 2f, 0.55f, 0.14f, 0.45f);
            Material hazardMat = SableLookBuilder.Hazard("ArenaHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.012f);
            SableLookBuilder.KeyLight(keyEuler, 1.35f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.26f);
            SableLookBuilder.RimLight(new Vector3(16f, 205f, 0f), 0.28f);

            // Floor 80 x 1 x 80 at y = -0.5 (top at y = 0).
            WorldBuild.Box(null, "Arena Floor", new Vector3(0f, -0.5f, 0f), new Vector3(80f, 1f, 80f), 0f, floorMat, Layers.Ground);

            // Boundary walls 2 m high.
            float half = 40f;
            WorldBuild.Box(null, "Arena Wall N", new Vector3(0f, 1f, half), new Vector3(80f, 2f, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Arena Wall S", new Vector3(0f, 1f, -half), new Vector3(80f, 2f, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Arena Wall E", new Vector3(half, 1f, 0f), new Vector3(1f, 2f, 80f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Arena Wall W", new Vector3(-half, 1f, 0f), new Vector3(1f, 2f, 80f), 0f, wallMat, Layers.Wall);

            // 4 cover pillars 4 x 8 x 4 at (+-15, 4, +-15).
            for (int i = 0; i < 4; i++)
            {
                float px = (i % 2 == 0) ? -15f : 15f;
                float pz = (i < 2) ? -15f : 15f;
                WorldBuild.Box(null, "Arena Pillar " + i, new Vector3(px, 4f, pz), new Vector3(4f, 8f, 4f), 0f, coverMat, Layers.Cover);
                WorldBuild.Box(null, "Arena Pillar Base " + i, new Vector3(px, 0.12f, pz), new Vector3(4.6f, 0.24f, 4.6f), 0f, hazardMat, Layers.Interact, true, true);
                WorldBuild.Box(null, "Arena Pillar Cap " + i, new Vector3(px, 8.15f, pz), new Vector3(4.6f, 0.3f, 4.6f), 0f, hazardMat, Layers.Debris);
            }

            // Two catwalks 12 x 0.5 x 5 at y = 5, x = +-30, each with a ramp 14 long to reach 5 m.
            for (int side = 0; side < 2; side++)
            {
                float sign = side == 0 ? -1f : 1f;
                WorldBuild.Box(null, "Arena Catwalk " + side, new Vector3(sign * 30f, 5f, 0f), new Vector3(12f, 0.5f, 5f), 0f, catwalkMat, Layers.Ground);
                // Ramp from the floor (x = 10 / -10) up to the catwalk edge (x = 24 / -24).
                float run = 14f;
                float rise = 5f;
                float length = Mathf.Sqrt(run * run + rise * rise);
                GameObject ramp = WorldBuild.Box(null, "Arena Ramp " + side, new Vector3(sign * 17f, 2.5f, 0f), new Vector3(length, 0.35f, 4.5f), 0f, catwalkMat, Layers.Ground);
                float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
                ramp.transform.rotation = Quaternion.Euler(0f, 0f, sign > 0 ? angle : -angle);
            }

            // Spawns: player at (-28, 0.1, 0), rival at (28, 0, 0).
            var playerSpawn = new GameObject("PlayerSpawn");
            playerSpawn.transform.position = new Vector3(-28f, 0.1f, 0f);
            var rivalSpawn = new GameObject("RivalSpawn");
            rivalSpawn.transform.position = new Vector3(28f, 0f, 0f);

            // Director and HUD.
            var root = new GameObject("ArenaRoot");
            var hudGo = new GameObject("ArenaHud");
            hudGo.transform.SetParent(root.transform, false);
            var hud = hudGo.AddComponent<ArenaHud>();
            var match = root.AddComponent<ArenaMatch>();
            match.playerSpawn = playerSpawn.transform;
            match.rivalSpawn = rivalSpawn.transform;
            match.hud = hud;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            RegisterScene(ScenePath);
            Debug.Log("[Breachline] ARENA SCENE BUILT " + ScenePath);
        }

        static void RegisterScene(string path)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < list.Count; i++)
                if (list[i].path == path) return;
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}

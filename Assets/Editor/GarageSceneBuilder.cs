// Builds the Garage scene (Assets/Scenes/Garage.unity) from code.
// The bay shows the rigged Moveen "2 leg robot" (MoveenAttackRig: procedural arms plus the 460
// Ironhold roster attack loops) with the 46-mech roster picker and attack panel in GarageUI
// (decisions 82 and 88). The robot prefab is the tracked Moveen asset at
// Assets/Procedural Walk Animation/Prefabs/robots prefabs/2 leg robot.prefab.
// The bay set (hull walls, beams, lamps, bay plate, crates) dresses the 3D view. Look values come
// from SableLookBuilder and SablePalette. Do not edit Garage.unity by hand; change this script and rebuild.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.GarageSceneBuilder.Build -logFile Temp/garage-build.log

using System.IO;
using System.Reflection;
using Breachline.Garage;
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
            Material hazardMat = SableLookBuilder.Hazard("GarageHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);
            Material ribMat = SableLookBuilder.Surface("GarageRibMat.mat", SablePalette.HullDeep, 0.50f, 0.42f, 2f, 0.50f, 0.10f, 0.35f);
            Material pipeMat = SableLookBuilder.Surface("GaragePipeMat.mat", SablePalette.Rust, 0.55f, 0.38f, 1.2f, 0.45f, 0.14f, 0.55f);
            Material screenMat = SableLookBuilder.Surface("GarageScreenMat.mat", new Color(0.05f, 0.14f, 0.16f), 0.10f, 0.60f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.TealGlow);
            Material beaconMat = SableLookBuilder.Surface("GarageBeaconMat.mat", SablePalette.SignalRed, 0.10f, 0.45f, 1f, 0.15f, 0.05f, 0.10f, new Color(0.75f, 0.16f, 0.08f));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.012f);
            SableLookBuilder.KeyLight(keyEuler, 1.35f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.26f);
            SableLookBuilder.RimLight(new Vector3(16f, 205f, 0f), 0.28f);
            // Practical lamps over the bay and along the back wall.
            SableLookBuilder.PointLight(null, "Bay Lamp Light A", new Vector3(0f, 5.2f, -0.6f), SablePalette.PracticalWarm, 2.4f, 14f);
            SableLookBuilder.PointLight(null, "Bay Lamp Light B", new Vector3(0f, 5.2f, 3.6f), SablePalette.PracticalWarm, 2.1f, 14f);
            SableLookBuilder.PointLight(null, "Monitor Glow", new Vector3(-4.5f, 3.3f, 6.6f), SablePalette.PracticalCool, 1.1f, 8f);
            SableLookBuilder.SpotLight(null, "Bay Spot", new Vector3(0f, 5.45f, 0.9f), new Vector3(0f, 2.2f, 0f), SablePalette.SignalAmber, 3.6f, 13f, 64f);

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

            // Back wall detail: vertical ribs, raised panels, catwalk with rail and pipes.
            for (int i = 0; i < 7; i++)
            {
                float x = -9f + i * 3f;
                WorldBuild.Box(null, "Wall Rib " + i, new Vector3(x, 3f, 7.64f), new Vector3(0.28f, 6f, 0.24f), 0f, ribMat, Layers.Wall);
            }
            WorldBuild.Box(null, "Wall Kick Plate", new Vector3(0f, 0.45f, 7.62f), new Vector3(23.4f, 0.9f, 0.28f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Wall Upper Beam", new Vector3(0f, 4.95f, 7.62f), new Vector3(23.4f, 0.32f, 0.30f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Catwalk Deck", new Vector3(0f, 4.20f, 6.85f), new Vector3(23.4f, 0.16f, 1.35f), 0f, frameMat, Layers.Wall);
            for (int i = 0; i < 9; i++)
            {
                WorldBuild.Box(null, "Catwalk Post " + i, new Vector3(-11f + i * 2.75f, 4.70f, 6.28f), new Vector3(0.12f, 1.0f, 0.12f), 0f, ribMat, Layers.Wall);
            }
            WorldBuild.Box(null, "Catwalk Rail", new Vector3(0f, 5.18f, 6.28f), new Vector3(23.4f, 0.10f, 0.10f), 0f, hazardMat, Layers.Wall);
            WorldBuild.Box(null, "Catwalk Mid Rail", new Vector3(0f, 4.68f, 6.28f), new Vector3(23.4f, 0.06f, 0.06f), 0f, ribMat, Layers.Wall);
            // Pipes along both side walls.
            for (int i = 0; i < 3; i++)
            {
                float y = 4.55f - i * 0.34f;
                Material pm = i == 0 ? pipeMat : ribMat;
                WorldBuild.Box(null, "Pipe W " + i, new Vector3(-11.15f, y, 0f), new Vector3(0.22f, 0.22f, 22f), 0f, pm, Layers.Wall);
                WorldBuild.Box(null, "Pipe E " + i, new Vector3(11.15f, y, 0f), new Vector3(0.22f, 0.22f, 22f), 0f, pm, Layers.Wall);
            }
            // Wall monitors with teal screens on the back wall.
            for (int i = 0; i < 2; i++)
            {
                float sx = i == 0 ? -4.5f : 4.5f;
                WorldBuild.Box(null, "Monitor Frame " + i, new Vector3(sx, 3.25f, 7.60f), new Vector3(2.5f, 1.55f, 0.16f), 0f, ribMat, Layers.Wall);
                WorldBuild.Box(null, "Monitor Screen " + i, new Vector3(sx, 3.25f, 7.50f), new Vector3(2.15f, 1.20f, 0.06f), 0f, screenMat, Layers.Wall);
            }
            // Overhead gantry truss over the mech bay.
            for (int i = 0; i < 2; i++)
            {
                WorldBuild.Box(null, "Gantry Girder " + i, new Vector3(-4.6f + i * 9.2f, 5.35f, 0f), new Vector3(0.30f, 0.55f, 15f), 0f, frameMat, Layers.Wall);
            }
            WorldBuild.Box(null, "Gantry Cross A", new Vector3(0f, 5.35f, -6.2f), new Vector3(9.4f, 0.38f, 0.30f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Gantry Cross B", new Vector3(0f, 5.35f, 6.2f), new Vector3(9.4f, 0.38f, 0.30f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Gantry Chain", new Vector3(0f, 4.55f, 1.4f), new Vector3(0.10f, 1.1f, 0.10f), 0f, ribMat, Layers.Wall);
            WorldBuild.Box(null, "Gantry Hook", new Vector3(0f, 4.02f, 1.4f), new Vector3(0.34f, 0.34f, 0.34f), 45f, hazardMat, Layers.Wall);
            // Warning beacons at the bay corners.
            for (int i = 0; i < 4; i++)
            {
                float bx = (i % 2 == 0) ? -4.4f : 4.4f;
                float bz = (i < 2) ? 4.0f : -4.0f;
                WorldBuild.Box(null, "Bay Beacon " + i, new Vector3(bx, 0.18f, bz), new Vector3(0.22f, 0.22f, 0.22f), 0f, beaconMat, Layers.Interact, true, true);
            }
            // Oil drums and a parts cart on the east side, stacked pallets on the west.
            WorldBuild.Cyl(null, "Drum A", new Vector3(10.3f, 0.45f, -2.2f), 0.40f, 0.90f, 0f, pipeMat, Layers.Wall);
            WorldBuild.Cyl(null, "Drum B", new Vector3(10.3f, 0.45f, -3.2f), 0.40f, 0.90f, 0f, ribMat, Layers.Wall);
            WorldBuild.Cyl(null, "Drum C", new Vector3(9.4f, 0.45f, -2.6f), 0.40f, 0.90f, 0f, hazardMat, Layers.Wall);
            WorldBuild.Box(null, "Parts Cart", new Vector3(-9.6f, 0.55f, -1.6f), new Vector3(1.7f, 0.85f, 1.1f), 12f, ribMat, Layers.Wall);
            WorldBuild.Box(null, "Parts Cart Top", new Vector3(-9.6f, 1.02f, -1.6f), new Vector3(1.9f, 0.12f, 1.25f), 12f, hullMat, Layers.Wall);
            WorldBuild.Box(null, "Pallet A", new Vector3(-9.8f, 0.14f, 1.4f), new Vector3(1.8f, 0.28f, 1.3f), -6f, crateMat, Layers.Wall);
            WorldBuild.Box(null, "Pallet B", new Vector3(-9.7f, 0.42f, 1.5f), new Vector3(1.5f, 0.28f, 1.1f), 10f, crateMat, Layers.Wall);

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
            IronholdKit kit = IronholdKit.EnsureLoaded();

            // Rigged Moveen "2 leg robot": the prefab legs/body plus the attack rig (MoveenAttackRig
            // adds the procedural arms at run time and plays the roster attack loops).
            Material robotMat = RobotMaterial();
            Material armorMat = RobotArmorMaterial();
            Material fxMat = SableLookBuilder.Surface("GarageAttackFxMat.mat", new Color(1f, 0.55f, 0.15f), 0.15f, 0.60f, 1f, 0.20f, 0.05f, 0.10f, new Color(1f, 0.55f, 0.15f) * 1.8f);
            var mechGo = new GameObject("Moveen Mech Rig");
            mechGo.transform.SetParent(root.transform, false);
            mechGo.transform.localPosition = new Vector3(0f, 0.04f, 0f); // feet on the bay plate
            var rig = mechGo.AddComponent<MoveenAttackRig>();
            rig.baseScale = 0.8f;
            rig.referenceHeight = 3.6f;
            rig.robotMaterial = robotMat;
            rig.armorMaterial = armorMat;
            rig.fxMaterial = fxMat;

            GameObject robotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RobotPrefabPath);
            if (robotPrefab != null)
            {
                GameObject robot = (GameObject)PrefabUtility.InstantiatePrefab(robotPrefab);
                robot.name = "Moveen Robot";
                robot.transform.SetParent(mechGo.transform, false);
                robot.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // face the camera
                float initScale = 0.8f * 3.4f / 3.6f; // roster mech 1 (Knucklebox, 3.4 m)
                robot.transform.localScale = Vector3.one * initScale;
                robot.transform.localPosition = new Vector3(0f, MoveenAttackRig.RobotFootLift * initScale, 0f);
                ConfigureRobot(robot, robotMat);
                rig.robot = robot.transform;
            }
            else
            {
                Debug.LogError("[Breachline] Garage robot prefab not found: " + RobotPrefabPath);
            }

            var ui = root.AddComponent<GarageUI>();
            ui.robotRig = rig;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] GARAGE SCENE BUILT " + ScenePath
                + " roster=" + (kit != null ? kit.Roster.Count : 0)
                + " kitParts=" + (kit != null ? kit.Parts.Count : 0)
                + " robot=" + (robotPrefab != null ? RobotPrefabPath : "missing")
                + " attacks=" + (kit != null ? kit.AttackCount : 0)
                + (IronholdKit.Loaded ? "" : " kitLoadError=" + (kit != null ? kit.LoadError : "null")));
        }

        // ----- Rigged Moveen "2 leg robot" -----

        public const string RobotPrefabPath = "Assets/Procedural Walk Animation/Prefabs/robots prefabs/2 leg robot.prefab";
        const string RobotSourceMatPath = "Assets/Procedural Walk Animation/Materials/RobotsMaterials/2LegRobot.mat";
        const string RobotMatPath = "Assets/Materials/GarageRobotMat.mat";
        const string RobotArmorMatPath = "Assets/Materials/GarageRobotArmorMat.mat";

        /// <summary>Built-in Standard material with the robot texture (the prefab material is URP and shows magenta).</summary>
        static Material RobotMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(RobotMatPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                if (shader == null) return null;
                mat = new Material(shader) { name = "GarageRobotMat" };
                AssetDatabase.CreateAsset(mat, RobotMatPath);
            }
            Material source = AssetDatabase.LoadAssetAtPath<Material>(RobotSourceMatPath);
            Texture tex = source != null ? source.mainTexture : null;
            if (tex == null)
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Procedural Walk Animation/Materials/texturies/2 leg robot/robot2n_DefaultMaterial_BaseColor.png");
            if (tex != null) mat.mainTexture = tex;
            mat.color = Color.white;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.4f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.1f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Dark steel Standard material for the rig shoulder pads, arms and knuckles.</summary>
        static Material RobotArmorMaterial()
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(RobotArmorMatPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                if (shader == null) return null;
                mat = new Material(shader) { name = "GarageRobotArmorMat" };
                AssetDatabase.CreateAsset(mat, RobotArmorMatPath);
            }
            mat.color = new Color(0.17f, 0.19f, 0.22f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.52f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.35f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Standard robot material on every renderer, Mech layer, and Moveen foot raycasts on the Ground layer.</summary>
        static void ConfigureRobot(GameObject robot, Material mat)
        {
            foreach (Transform t in robot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layers.Mech;
            foreach (Renderer r in robot.GetComponentsInChildren<Renderer>(true))
            {
                if (r == null) continue;
                r.gameObject.layer = Layers.Mech;
                if (mat == null) continue;
                Material[] mats = r.sharedMaterials;
                if (mats.Length == 0) mats = new[] { mat };
                else for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                r.sharedMaterials = mats;
            }
            int ground = 1 << Layers.Ground;
            foreach (MonoBehaviour mb in robot.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                string tn = mb.GetType().Name;
                if (tn == "proceduralAnimation" || tn == "GroundAlliment")
                {
                    FieldInfo f = mb.GetType().GetField("layerMask", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (f != null && f.FieldType == typeof(LayerMask)) f.SetValue(mb, (LayerMask)ground);
                }
                if (tn == "proceduralAnimation")
                {
                    FieldInfo g = mb.GetType().GetField("showGizmoz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (g != null && g.FieldType == typeof(bool)) g.SetValue(mb, false);
                }
            }
        }
    }
}

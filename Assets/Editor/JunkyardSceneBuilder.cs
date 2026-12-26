// Builds the Junkyard scene (Assets/Scenes/Junkyard.unity) from code.
// Every block uses WorldBuild (mesh and collider from one call). Do not edit Junkyard.unity by hand;
// change this script and rebuild.
// Scene: ground and walls, 6 section pads at x = 10..135 with 8 junk nodes each, 8 scavengers in
// sections 3-6, the orange crusher box (8 x 6 x 8, hovers at y = 10), the exit truck, the blue
// player capsule with JunkyardRunController, camera, light and the JunkyardHud object.
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.JunkyardSceneBuilder.Build -logFile Temp/junkyard-build.log

using System.IO;
using Breachline.Junkyard;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class JunkyardSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Junkyard.unity";
        private const string MaterialDir = "Assets/Materials";

        [MenuItem("Breachline/Build Junkyard Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MaterialDir);
            AssetDatabase.Refresh();

            Material floorMat = MakeMat("JunkyardFloorMat.mat", new Color(0.13f, 0.14f, 0.15f));
            Material wallMat = MakeMat("JunkyardWallMat.mat", new Color(0.28f, 0.30f, 0.32f));
            Material padCommon = MakeMat("JunkyardPadCommonMat.mat", Scaled(JunkyardLayout.ColorCommon, 0.45f));
            Material padDeep = MakeMat("JunkyardPadDeepMat.mat", Scaled(JunkyardLayout.ColorDeep, 0.45f));
            Material padWreck = MakeMat("JunkyardPadWreckMat.mat", Scaled(JunkyardLayout.ColorWreck, 0.45f));
            Material nodeCommon = MakeMat("JunkyardNodeCommonMat.mat", Scaled(JunkyardLayout.ColorCommon, 1f));
            Material nodeDeep = MakeMat("JunkyardNodeDeepMat.mat", Scaled(JunkyardLayout.ColorDeep, 1f));
            Material nodeWreck = MakeMat("JunkyardNodeWreckMat.mat", Scaled(JunkyardLayout.ColorWreck, 1f));
            Material scavengerMat = MakeMat("JunkyardScavengerMat.mat", new Color(0.20f, 0.72f, 0.30f));
            Material crusherMat = MakeMat("JunkyardCrusherMat.mat", new Color(0.95f, 0.50f, 0.10f));
            Material truckMat = MakeMat("JunkyardTruckMat.mat", new Color(0.62f, 0.66f, 0.72f));
            Material playerMat = MakeMat("JunkyardPlayerMat.mat", new Color(0.25f, 0.50f, 0.88f));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Ground and the four boundary walls.
            float groundWidth = JunkyardLayout.GroundMaxX - JunkyardLayout.GroundMinX;
            float groundDepth = JunkyardLayout.GroundHalfZ * 2f;
            float groundMidX = (JunkyardLayout.GroundMinX + JunkyardLayout.GroundMaxX) * 0.5f;
            WorldBuild.Box(null, "Junkyard Ground", new Vector3(groundMidX, -0.1f, 0f),
                new Vector3(groundWidth, 0.2f, groundDepth), 0f, floorMat, Layers.Ground);
            float wh = JunkyardLayout.WallHeight;
            WorldBuild.Box(null, "Wall West", new Vector3(JunkyardLayout.GroundMinX + 0.5f, wh * 0.5f, 0f),
                new Vector3(1f, wh, groundDepth), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall East", new Vector3(JunkyardLayout.GroundMaxX - 0.5f, wh * 0.5f, 0f),
                new Vector3(1f, wh, groundDepth), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall North", new Vector3(groundMidX, wh * 0.5f, JunkyardLayout.GroundHalfZ - 0.5f),
                new Vector3(groundWidth, wh, 1f), 0f, wallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall South", new Vector3(groundMidX, wh * 0.5f, -JunkyardLayout.GroundHalfZ + 0.5f),
                new Vector3(groundWidth, wh, 1f), 0f, wallMat, Layers.Wall);

            // Section pads (trigger-only colour pads on the Interact layer).
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                JunkyardSectionType type = JunkyardRules.SectionType(s);
                Material mat = type == JunkyardSectionType.Common ? padCommon
                    : type == JunkyardSectionType.Deep ? padDeep : padWreck;
                WorldBuild.Box(null, "Section " + s + " Pad",
                    new Vector3(JunkyardLayout.SectionCenter(s), JunkyardLayout.PadHeight * 0.5f, 0f),
                    new Vector3(JunkyardLayout.PadHalfX * 2f, JunkyardLayout.PadHeight, JunkyardLayout.PadHalfZ * 2f),
                    0f, mat, Layers.Interact, true, true);
            }

            // Junk nodes: 8 per section (trigger-only junk crates on the Interact layer).
            var nodesRoot = new GameObject("Nodes");
            JunkNodeState[] layoutNodes = JunkyardLayout.BuildNodes();
            var nodeObjects = new GameObject[layoutNodes.Length];
            for (int i = 0; i < layoutNodes.Length; i++)
            {
                JunkNodeState n = layoutNodes[i];
                Material mat = n.type == JunkyardSectionType.Common ? nodeCommon
                    : n.type == JunkyardSectionType.Deep ? nodeDeep : nodeWreck;
                float size = JunkyardLayout.NodeSize;
                GameObject go = WorldBuild.Box(nodesRoot.transform, "Node " + n.index.ToString("00"),
                    new Vector3(n.x, size * 0.5f, n.z), new Vector3(size, size, size), 0f, mat, Layers.Interact, true, true);
                nodeObjects[i] = go;
            }

            // Scavengers: 2 green capsules per section in sections 3-6 (capsule primitive: mesh and
            // collider in one call; layer Character, kinematic body so the controller can move it).
            var scavengerRoot = new GameObject("Scavengers");
            ScavengerState[] layoutScavengers = JunkyardLayout.BuildScavengers();
            var scavengerObjects = new GameObject[layoutScavengers.Length];
            // Unit capsule mesh (radius 0.5, height 2) scaled to the scavenger radius and height.
            var scavengerScale = new Vector3(JunkyardLayout.ScavengerRadius * 2f, JunkyardLayout.ScavengerHeight * 0.5f, JunkyardLayout.ScavengerRadius * 2f);
            for (int i = 0; i < layoutScavengers.Length; i++)
            {
                ScavengerState sc = layoutScavengers[i];
                var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.name = "Scavenger " + sc.index;
                go.layer = Layers.Character;
                go.transform.SetParent(scavengerRoot.transform, false);
                go.transform.localScale = scavengerScale;
                go.transform.position = new Vector3(sc.x, JunkyardLayout.ScavengerHeight * 0.5f, sc.z);
                go.GetComponent<MeshRenderer>().sharedMaterial = scavengerMat;
                var rb = go.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
                scavengerObjects[i] = go;
            }

            // Crusher: orange box 8 x 6 x 8 that hovers at y = 10 over the current section.
            GameObject crusher = WorldBuild.Box(null, "Crusher",
                new Vector3(JunkyardLayout.SectionCenter(1), JunkyardLayout.CrusherHoverY, 0f),
                new Vector3(JunkyardLayout.CrusherSize, JunkyardLayout.CrusherHeight, JunkyardLayout.CrusherSize),
                0f, crusherMat, Layers.Debris, false);

            // Exit truck at the gate.
            GameObject truck = WorldBuild.Box(null, "Exit Truck",
                new Vector3(JunkyardLayout.TruckX, JunkyardLayout.TruckSizeY * 0.5f, JunkyardLayout.TruckZ),
                new Vector3(JunkyardLayout.TruckSizeX, JunkyardLayout.TruckSizeY, JunkyardLayout.TruckSizeZ),
                0f, truckMat, Layers.Wall);

            // HUD object (the uGUI screen is built at runtime by JunkyardHud).
            var hudGo = new GameObject("Junkyard HUD");
            var hud = hudGo.AddComponent<JunkyardHud>();

            // Sun.
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            light.color = new Color(1f, 0.93f, 0.80f);
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Camera behind the spawn point.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f);
            camGo.AddComponent<AudioListener>();
            var spawn = new Vector3(JunkyardLayout.SpawnX, 0f, JunkyardLayout.SpawnZ);
            camGo.transform.position = spawn + new Vector3(0f, 12f, -14f);
            camGo.transform.LookAt(spawn + Vector3.up * 1f);

            // Player: blue capsule on a CharacterController, with the Junkyard run controller.
            // The root sits at the feet; the capsule mesh is a child scaled to radius 0.4 and height 1.8
            // so the body matches the CharacterController.
            var player = new GameObject("Player");
            player.layer = Layers.Character;
            player.transform.position = new Vector3(JunkyardLayout.SpawnX, 0f, JunkyardLayout.SpawnZ);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
            body.layer = Layers.Character;
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, JunkyardLayout.PlayerHeight * 0.5f, 0f);
            body.transform.localScale = new Vector3(JunkyardLayout.PlayerRadius * 2f, JunkyardLayout.PlayerHeight * 0.5f, JunkyardLayout.PlayerRadius * 2f);
            body.GetComponent<MeshRenderer>().sharedMaterial = playerMat;
            var cc = player.AddComponent<CharacterController>();
            cc.radius = JunkyardLayout.PlayerRadius;
            cc.height = JunkyardLayout.PlayerHeight;
            cc.center = new Vector3(0f, JunkyardLayout.PlayerHeight * 0.5f, 0f);
            var run = player.AddComponent<JunkyardRunController>();
            run.cameraTransform = camGo.transform;
            run.hud = hud;
            run.nodeObjects = nodeObjects;
            run.scavengerObjects = scavengerObjects;
            run.crusher = crusher.transform;
            run.crusherRenderer = crusher.GetComponent<MeshRenderer>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] JUNKYARD SCENE BUILT " + ScenePath);
        }

        static Color Scaled(float[] rgb, float scale)
        {
            return new Color(rgb[0] * scale, rgb[1] * scale, rgb[2] * scale, 1f);
        }

        private static Material MakeMat(string file, Color color)
        {
            string path = MaterialDir + "/" + file;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard")) { name = Path.GetFileNameWithoutExtension(file) };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}

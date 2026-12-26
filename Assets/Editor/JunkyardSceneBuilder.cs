// Builds the Junkyard scene (Assets/Scenes/Junkyard.unity) from code.
// Every block uses WorldBuild (mesh and collider from one call). Do not edit Junkyard.unity by hand;
// change this script and rebuild.
// Scene: ground and walls, 6 section pads at x = 10..135 with 8 junk nodes each, 8 scavengers in
// sections 3-6, the orange crusher box (8 x 6 x 8, hovers at y = 10), the exit truck and gate arch,
// lamp posts and scrap piles at the edges, the blue player capsule with JunkyardRunController,
// camera, sun, sky and the JunkyardHud object. Look values come from SableLookBuilder and SablePalette.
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

            // Look: painted plates, grime, warm key sun and cool fill (SablePalette).
            var keyEuler = new Vector3(40f, -32f, 0f);
            Material floorMat = SableLookBuilder.Surface("JunkyardFloorMat.mat", SablePalette.DeckFloor, 0.30f, 0.32f, 4f, 0.60f, 0.14f, 0.55f);
            Material wallMat = SableLookBuilder.Surface("JunkyardWallMat.mat", SablePalette.HullPlate, 0.35f, 0.35f, 3f, 0.55f, 0.14f, 0.45f);
            Material padCommon = SableLookBuilder.Surface("JunkyardPadCommonMat.mat", Scaled(JunkyardLayout.ColorCommon, 0.45f), 0.20f, 0.25f, 4f, 0.35f, 0.12f, 0.30f);
            Material padDeep = SableLookBuilder.Surface("JunkyardPadDeepMat.mat", Scaled(JunkyardLayout.ColorDeep, 0.45f), 0.20f, 0.25f, 4f, 0.35f, 0.12f, 0.30f);
            Material padWreck = SableLookBuilder.Surface("JunkyardPadWreckMat.mat", Scaled(JunkyardLayout.ColorWreck, 0.45f), 0.20f, 0.25f, 4f, 0.35f, 0.12f, 0.30f);
            Material nodeCommon = SableLookBuilder.Surface("JunkyardNodeCommonMat.mat", Scaled(JunkyardLayout.ColorCommon, 1f), 0.30f, 0.35f, 0.6f, 0.55f, 0.22f, 0.50f);
            Material nodeDeep = SableLookBuilder.Surface("JunkyardNodeDeepMat.mat", Scaled(JunkyardLayout.ColorDeep, 1f), 0.30f, 0.35f, 0.6f, 0.55f, 0.22f, 0.50f);
            Material nodeWreck = SableLookBuilder.Surface("JunkyardNodeWreckMat.mat", Scaled(JunkyardLayout.ColorWreck, 1f), 0.30f, 0.35f, 0.6f, 0.55f, 0.22f, 0.50f);
            Material scavengerMat = SableLookBuilder.Surface("JunkyardScavengerMat.mat", new Color(0.20f, 0.72f, 0.30f), 0.35f, 0.45f, 0.5f, 0.45f, 0.16f, 0.30f, new Color(0.06f, 0.30f, 0.10f));
            Material crusherMat = SableLookBuilder.Surface("JunkyardCrusherMat.mat", new Color(0.95f, 0.50f, 0.10f), 0.45f, 0.45f, 2f, 0.55f, 0.14f, 0.35f, new Color(0.10f, 0.04f, 0.00f));
            Material truckMat = SableLookBuilder.Surface("JunkyardTruckMat.mat", new Color(0.62f, 0.66f, 0.72f), 0.55f, 0.50f, 1.2f, 0.55f, 0.16f, 0.35f);
            Material playerMat = SableLookBuilder.Surface("JunkyardPlayerMat.mat", new Color(0.25f, 0.50f, 0.88f), 0.45f, 0.50f, 0.5f, 0.45f, 0.14f, 0.25f, new Color(0.02f, 0.05f, 0.12f));
            Material frameMat = SableLookBuilder.Surface("JunkyardFrameMat.mat", SablePalette.HullDark, 0.45f, 0.40f, 2.5f, 0.50f, 0.14f, 0.45f);
            Material scrapMat = SableLookBuilder.Surface("JunkyardScrapMat.mat", SablePalette.Rust, 0.30f, 0.25f, 1.5f, 0.60f, 0.20f, 0.65f);
            Material lampMat = SableLookBuilder.Surface("JunkyardLampMat.mat", SablePalette.SignalAmber, 0.10f, 0.35f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.LampGlow);
            Material hazardMat = SableLookBuilder.Surface("JunkyardHazardMat.mat", SablePalette.SignalOrange, 0.25f, 0.35f, 1f, 0.30f, 0.10f, 0.25f, SablePalette.HazardGlow);
            Material outerMat = SableLookBuilder.Surface("JunkyardOuterMat.mat", SablePalette.HullDark, 0.20f, 0.20f, 10f, 0.35f, 0.10f, 0.50f);
            Material visorMat = SableLookBuilder.Surface("JunkyardVisorMat.mat", new Color(0.12f, 0.45f, 0.85f), 0.20f, 0.65f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.25f, 0.70f, 1.00f));
            Material eyeMat = SableLookBuilder.Surface("JunkyardEyeMat.mat", new Color(0.90f, 0.28f, 0.12f), 0.20f, 0.55f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.85f, 0.28f, 0.08f));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.006f);
            SableLookBuilder.KeyLight(keyEuler, 1.40f);
            SableLookBuilder.FillLight(new Vector3(28f, 148f, 0f), 0.30f);

            // Ground and the four boundary walls.
            float groundWidth = JunkyardLayout.GroundMaxX - JunkyardLayout.GroundMinX;
            float groundDepth = JunkyardLayout.GroundHalfZ * 2f;
            float groundMidX = (JunkyardLayout.GroundMinX + JunkyardLayout.GroundMaxX) * 0.5f;
            WorldBuild.Box(null, "Junkyard Ground", new Vector3(groundMidX, -0.1f, 0f),
                new Vector3(groundWidth, 0.2f, groundDepth), 0f, floorMat, Layers.Ground);
            // Outer ground far past the walls so the yard sits in a plain, not a void.
            WorldBuild.Box(null, "Outer Ground", new Vector3(groundMidX, -0.45f, 0f),
                new Vector3(600f, 0.2f, 600f), 0f, outerMat, Layers.Ground);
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
                // Emissive eye strip on the camera side (-z) of the scaled unit capsule (0.7, 0.8, 0.7).
                WorldBuild.Box(go.transform, "Eye", new Vector3(0f, 0.6f, -0.5f), new Vector3(0.52f, 0.15f, 0.12f), 0f, eyeMat, Layers.Interact, true, true);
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

            // Gate arch behind the truck, with a lamp strip and a hazard bay around the truck pad.
            float gateX = JunkyardLayout.GroundMinX + 2f;
            WorldBuild.Box(null, "Gate Pillar North", new Vector3(gateX, 2.5f, 6.5f), new Vector3(1.2f, 5f, 1.2f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Gate Pillar South", new Vector3(gateX, 2.5f, -6.5f), new Vector3(1.2f, 5f, 1.2f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Gate Beam", new Vector3(gateX, 5.45f, 0f), new Vector3(1.4f, 0.9f, 14.2f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(null, "Gate Light", new Vector3(gateX + 0.76f, 5.3f, 0f), new Vector3(0.12f, 0.32f, 11f), 0f, lampMat, Layers.Wall);
            WorldBuild.Box(null, "Truck Bay Line N", new Vector3(-5f, 0.02f, 4.6f), new Vector3(9f, 0.04f, 0.24f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Truck Bay Line S", new Vector3(-5f, 0.02f, -4.6f), new Vector3(9f, 0.04f, 0.24f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Truck Bay Line W", new Vector3(-9.62f, 0.02f, 0f), new Vector3(0.24f, 0.04f, 8.96f), 0f, hazardMat, Layers.Interact, true, true);
            WorldBuild.Box(null, "Truck Bay Line E", new Vector3(-0.38f, 0.02f, 0f), new Vector3(0.24f, 0.04f, 8.96f), 0f, hazardMat, Layers.Interact, true, true);

            // Lamp posts along both sides of the yard (one pair per section).
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                float x = JunkyardLayout.SectionCenter(s);
                for (int side = -1; side <= 1; side += 2)
                {
                    string tag = s + (side < 0 ? " S" : " N");
                    float z = side * 19f;
                    WorldBuild.Box(null, "Lamp Post " + tag, new Vector3(x, 2f, z), new Vector3(0.24f, 4f, 0.24f), 0f, frameMat, Layers.Wall);
                    WorldBuild.Box(null, "Lamp Head " + tag, new Vector3(x, 4.15f, z), new Vector3(0.8f, 0.26f, 0.8f), 0f, lampMat, Layers.Wall);
                }
            }

            // Scrap piles along the north and south edges, outside the section pads.
            for (int i = 0; i < 12; i++)
            {
                float x = 2f + i * 12f;
                float side = i % 2 == 0 ? 1f : -1f;
                float z = side * (22.5f + (i % 3) * 1.2f);
                float size = 1.4f + (i % 4) * 0.5f;
                float yaw = (i * 37) % 80 - 40;
                WorldBuild.Box(null, "Scrap " + i, new Vector3(x, size * 0.5f, z), new Vector3(size, size, size * 0.8f), yaw,
                    i % 3 == 0 ? scrapMat : frameMat, Layers.Wall);
            }

            // HUD object (the uGUI screen is built at runtime by JunkyardHud).
            var hudGo = new GameObject("Junkyard HUD");
            var hud = hudGo.AddComponent<JunkyardHud>();

            // Camera behind the spawn point; Sable/Grade adds contrast, split tone and vignette.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f);
            camGo.AddComponent<AudioListener>();
            var spawn = new Vector3(JunkyardLayout.SpawnX, 0f, JunkyardLayout.SpawnZ);
            camGo.transform.position = spawn + new Vector3(0f, 12f, -14f);
            camGo.transform.LookAt(spawn + Vector3.up * 1f);
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());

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
            // Emissive visor strip on the camera side (-z) of the capsule.
            WorldBuild.Box(player.transform, "Visor", new Vector3(0f, 1.45f, -0.37f), new Vector3(0.44f, 0.12f, 0.10f), 0f, visorMat, Layers.Interact, true, true);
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
    }
}

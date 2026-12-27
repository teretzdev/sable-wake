// Builds the Junkyard scene (Assets/Scenes/Junkyard.unity) from code.
// Every block uses WorldBuild (mesh and collider from one call). Do not edit Junkyard.unity by hand;
// change this script and rebuild.
// Scene: ground and walls, 6 section pads at x = 10..135 with 8 junk nodes each, sightline cover
// walls in the gaps and low blocks on the pad edges, 8 scavengers in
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
            var keyEuler = new Vector3(32f, 200f, 0f);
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
            Material hazardMat = SableLookBuilder.Hazard("JunkyardHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);
            Material outerMat = SableLookBuilder.Surface("JunkyardOuterMat.mat", SablePalette.HullDark, 0.20f, 0.20f, 10f, 0.35f, 0.10f, 0.50f);
            Material visorMat = SableLookBuilder.Surface("JunkyardVisorMat.mat", new Color(0.12f, 0.45f, 0.85f), 0.20f, 0.65f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.25f, 0.70f, 1.00f));
            Material eyeMat = SableLookBuilder.Surface("JunkyardEyeMat.mat", new Color(0.90f, 0.28f, 0.12f), 0.20f, 0.55f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.85f, 0.28f, 0.08f));
            Material skylineMat = SableLookBuilder.Surface("JunkyardSkylineMat.mat", new Color(0.10f, 0.12f, 0.15f), 0.25f, 0.25f, 12f, 0.25f, 0.08f, 0.30f);
            Material containerMat = SableLookBuilder.Surface("JunkyardContainerMat.mat", new Color(0.30f, 0.38f, 0.34f), 0.35f, 0.32f, 2.4f, 0.55f, 0.16f, 0.60f);
            Material containerRustMat = SableLookBuilder.Surface("JunkyardContainerRustMat.mat", new Color(0.46f, 0.25f, 0.16f), 0.35f, 0.28f, 2.4f, 0.55f, 0.16f, 0.65f);
            Material beaconMat = SableLookBuilder.Surface("JunkyardBeaconMat.mat", SablePalette.SignalRed, 0.10f, 0.45f, 1f, 0.15f, 0.05f, 0.10f, new Color(0.80f, 0.16f, 0.06f));
            Material windowMat = SableLookBuilder.Surface("JunkyardWindowMat.mat", new Color(0.20f, 0.22f, 0.24f), 0.15f, 0.55f, 1f, 0.15f, 0.05f, 0.10f, new Color(0.55f, 0.40f, 0.20f));
            Material tireMat = SableLookBuilder.Surface("JunkyardTireMat.mat", new Color(0.06f, 0.06f, 0.07f), 0.10f, 0.20f, 0.6f, 0.30f, 0.05f, 0.30f);
            Material commonGlowMat = SableLookBuilder.Surface("JunkyardCommonGlowMat.mat", new Color(0.42f, 0.32f, 0.18f), 0.20f, 0.40f, 1f, 0.20f, 0.05f, 0.12f, new Color(0.55f, 0.36f, 0.12f));
            Material deepGlowMat = SableLookBuilder.Surface("JunkyardDeepGlowMat.mat", new Color(0.12f, 0.30f, 0.42f), 0.20f, 0.45f, 1f, 0.20f, 0.05f, 0.12f, new Color(0.10f, 0.42f, 0.60f));
            Material wreckGlowMat = SableLookBuilder.Surface("JunkyardWreckGlowMat.mat", new Color(0.55f, 0.28f, 0.08f), 0.20f, 0.40f, 1f, 0.20f, 0.05f, 0.12f, new Color(0.85f, 0.40f, 0.08f));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.006f);
            SableLookBuilder.KeyLight(keyEuler, 1.45f);
            SableLookBuilder.FillLight(new Vector3(28f, 148f, 0f), 0.24f);
            SableLookBuilder.RimLight(new Vector3(18f, 200f, 0f), 0.26f);
            // Practical yard lights at the gate, the middle section and the wreck section.
            SableLookBuilder.PointLight(null, "Gate Light Source", new Vector3(-8f, 4.6f, 0f), SablePalette.PracticalWarm, 2.4f, 16f);
            SableLookBuilder.PointLight(null, "Yard Light 2", new Vector3(35f, 4.2f, 0f), SablePalette.PracticalWarm, 2.0f, 15f);
            SableLookBuilder.PointLight(null, "Yard Light 4", new Vector3(85f, 4.2f, 0f), SablePalette.PracticalCool, 1.8f, 15f);
            SableLookBuilder.PointLight(null, "Yard Light 6", new Vector3(135f, 4.2f, 0f), SablePalette.PracticalWarm, 2.1f, 16f);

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

            // Distant skyline outside the walls: layered towers, chimneys and cranes for depth.
            var skylineRoot = new GameObject("Skyline");
            for (int i = 0; i < 18; i++)
            {
                float bx = -40f + i * 11.5f;
                float side = (i % 2 == 0) ? 1f : -1f;
                float bz = side * (46f + (i % 3) * 11f);
                float bh = 12f + ((i * 7) % 23);
                float bw = 6f + ((i * 3) % 5);
                float bd = 6f + ((i * 5) % 4);
                WorldBuild.Box(skylineRoot.transform, "Tower " + i, new Vector3(bx, bh * 0.5f - 0.5f, bz),
                    new Vector3(bw, bh, bd), 0f, skylineMat, Layers.Debris);
                if (i % 3 == 0)
                {
                    // Lit window band near the top.
                    WorldBuild.Box(skylineRoot.transform, "Tower Lights " + i, new Vector3(bx, bh - 2.2f, bz - side * (bd * 0.5f + 0.06f)),
                        new Vector3(bw * 0.72f, 0.5f, 0.12f), 0f, windowMat, Layers.Debris);
                }
                if (i % 4 == 1)
                {
                    // Chimney stack.
                    WorldBuild.Cyl(skylineRoot.transform, "Stack " + i, new Vector3(bx + 2.2f, bh + 3.5f, bz),
                        0.9f, 8f, 0f, skylineMat, Layers.Debris);
                }
            }
            // Two tall gantry cranes on the far side.
            for (int c = 0; c < 2; c++)
            {
                float cx = c == 0 ? 55f : 120f;
                float cz = c == 0 ? 54f : -56f;
                WorldBuild.Box(skylineRoot.transform, "Crane Mast " + c, new Vector3(cx, 16f, cz), new Vector3(2.2f, 34f, 2.2f), 0f, skylineMat, Layers.Debris);
                WorldBuild.Box(skylineRoot.transform, "Crane Boom " + c, new Vector3(cx + 8f, 30f, cz), new Vector3(26f, 1.4f, 1.4f), 0f, skylineMat, Layers.Debris);
                WorldBuild.Box(skylineRoot.transform, "Crane Light " + c, new Vector3(cx + 20.5f, 29.0f, cz), new Vector3(0.7f, 0.7f, 0.7f), 0f, beaconMat, Layers.Debris);
            }

            // Section pads (trigger-only colour pads on the Interact layer).
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                JunkyardSectionType type = JunkyardRules.SectionType(s);
                Material mat = type == JunkyardSectionType.Common ? padCommon
                    : type == JunkyardSectionType.Deep ? padDeep : padWreck;
                float cx = JunkyardLayout.SectionCenter(s);
                WorldBuild.Box(null, "Section " + s + " Pad",
                    new Vector3(cx, JunkyardLayout.PadHeight * 0.5f, 0f),
                    new Vector3(JunkyardLayout.PadHalfX * 2f, JunkyardLayout.PadHeight, JunkyardLayout.PadHalfZ * 2f),
                    0f, mat, Layers.Interact, true, true);
                // Section colour frame: four glowing edge strips and corner pillars with a lit cap.
                Material glow = type == JunkyardSectionType.Common ? commonGlowMat
                    : type == JunkyardSectionType.Deep ? deepGlowMat : wreckGlowMat;
                float halfX = JunkyardLayout.PadHalfX;
                float halfZ = JunkyardLayout.PadHalfZ;
                WorldBuild.Box(null, "Section " + s + " Edge N", new Vector3(cx, 0.04f, halfZ), new Vector3(halfX * 2f, 0.05f, 0.24f), 0f, glow, Layers.Interact, true, true);
                WorldBuild.Box(null, "Section " + s + " Edge S", new Vector3(cx, 0.04f, -halfZ), new Vector3(halfX * 2f, 0.05f, 0.24f), 0f, glow, Layers.Interact, true, true);
                WorldBuild.Box(null, "Section " + s + " Edge W", new Vector3(cx - halfX, 0.04f, 0f), new Vector3(0.24f, 0.05f, halfZ * 2f), 0f, glow, Layers.Interact, true, true);
                WorldBuild.Box(null, "Section " + s + " Edge E", new Vector3(cx + halfX, 0.04f, 0f), new Vector3(0.24f, 0.05f, halfZ * 2f), 0f, glow, Layers.Interact, true, true);
                for (int k = 0; k < 4; k++)
                {
                    float px = cx + ((k % 2 == 0) ? -halfX : halfX);
                    float pz = (k < 2 ? 1f : -1f) * halfZ;
                    WorldBuild.Box(null, "Section " + s + " Pillar " + k, new Vector3(px, 1.1f, pz), new Vector3(0.32f, 2.2f, 0.32f), 0f, frameMat, Layers.Wall);
                    WorldBuild.Box(null, "Section " + s + " Pillar Cap " + k, new Vector3(px, 2.25f, pz), new Vector3(0.42f, 0.16f, 0.42f), 0f, glow, Layers.Interact, true, true);
                }
            }

            // Sightline cover from JunkyardLayout.BuildCover(): gap walls between pads with a hazard
            // cap, and low blocks near the pad edges (sable-map-layout rule 2).
            JunkyardCover[] cover = JunkyardLayout.BuildCover();
            for (int i = 0; i < cover.Length; i++)
            {
                JunkyardCover c = cover[i];
                bool barrier = i < JunkyardRules.SectionCount - 1;
                Material cm = barrier ? wallMat : frameMat;
                WorldBuild.Box(null, barrier ? "Cover Barrier " + i : "Cover Block " + i,
                    new Vector3(c.x, c.height * 0.5f, c.z), new Vector3(c.sizeX, c.height, c.sizeZ), 0f, cm, Layers.Wall);
                if (barrier)
                {
                    WorldBuild.Box(null, "Cover Barrier Cap " + i,
                        new Vector3(c.x, c.height + 0.07f, c.z), new Vector3(c.sizeX + 0.16f, 0.14f, c.sizeZ + 0.16f), 0f,
                        hazardMat, Layers.Wall);
                }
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
                var nodeTrim = new GameObject("Node Trim");
                nodeTrim.transform.SetParent(go.transform, false);
                nodeTrim.transform.localScale = Vector3.one / size;
                // Metal strap and a lit tag on top so each node reads as a salvage crate.
                WorldBuild.Box(nodeTrim.transform, "Strap X", new Vector3(0f, size * 0.5f + 0.02f, 0f), new Vector3(size * 1.02f, 0.06f, 0.16f), 0f, frameMat, Layers.Interact, false, true);
                WorldBuild.Box(nodeTrim.transform, "Strap Z", new Vector3(0f, size * 0.5f + 0.02f, 0f), new Vector3(0.16f, 0.06f, size * 1.02f), 0f, frameMat, Layers.Interact, false, true);
                WorldBuild.Box(nodeTrim.transform, "Tag", new Vector3(0f, size * 0.5f + 0.07f, 0f), new Vector3(0.22f, 0.10f, 0.22f), 0f, lampMat, Layers.Interact, false, true);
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
                // Scavenger gear on an unscaled group: shoulder pads, pack, pack lamp and antenna.
                var scavTrim = new GameObject("Scavenger Trim");
                scavTrim.transform.SetParent(go.transform, false);
                scavTrim.transform.localScale = new Vector3(1f / scavengerScale.x, 1f / scavengerScale.y, 1f / scavengerScale.z);
                WorldBuild.Box(scavTrim.transform, "Scav Pad L", new Vector3(-0.36f, 0.42f, 0f), new Vector3(0.24f, 0.20f, 0.34f), 0f, frameMat, Layers.Interact, false, true);
                WorldBuild.Box(scavTrim.transform, "Scav Pad R", new Vector3(0.36f, 0.42f, 0f), new Vector3(0.24f, 0.20f, 0.34f), 0f, frameMat, Layers.Interact, false, true);
                WorldBuild.Box(scavTrim.transform, "Scav Pack", new Vector3(0f, 0.10f, 0.28f), new Vector3(0.42f, 0.50f, 0.24f), 0f, frameMat, Layers.Interact, false, true);
                WorldBuild.Box(scavTrim.transform, "Scav Pack Lamp", new Vector3(0f, 0.24f, 0.405f), new Vector3(0.14f, 0.14f, 0.05f), 0f, eyeMat, Layers.Interact, false, true);
                WorldBuild.Box(scavTrim.transform, "Scav Antenna", new Vector3(0.18f, 0.74f, 0.22f), new Vector3(0.05f, 0.34f, 0.05f), 0f, frameMat, Layers.Interact, false, true);
                var rb = go.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
                scavengerObjects[i] = go;
            }

            // Wall-side dressing inside the yard: shipping containers, tyre stacks and gantry frames.
            for (int i = 0; i < 8; i++)
            {
                float cx = 6f + i * 18f;
                float side = (i % 2 == 0) ? 1f : -1f;
                float cz = side * 25.0f;
                Material cm = (i % 3 == 0) ? containerRustMat : containerMat;
                float yaw = (i % 2 == 0) ? 0f : 180f;
                WorldBuild.Box(null, "Container " + i, new Vector3(cx, 1.35f, cz), new Vector3(6.4f, 2.7f, 2.6f), yaw, cm, Layers.Wall);
                if (i % 3 == 1)
                {
                    WorldBuild.Box(null, "Container Top " + i, new Vector3(cx + 0.6f, 4.0f, cz), new Vector3(5.6f, 2.6f, 2.4f), yaw, containerRustMat, Layers.Wall);
                }
            }
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                float gx = JunkyardLayout.SectionCenter(s);
                // Gantry frame over each section, with a red beacon on top.
                for (int side = -1; side <= 1; side += 2)
                {
                    WorldBuild.Box(null, "Gantry Post " + s + (side < 0 ? " S" : " N"), new Vector3(gx, 4.5f, side * 21f), new Vector3(0.55f, 9f, 0.55f), 0f, frameMat, Layers.Wall);
                }
                WorldBuild.Box(null, "Gantry Beam " + s, new Vector3(gx, 9.1f, 0f), new Vector3(0.60f, 0.65f, 42.6f), 0f, frameMat, Layers.Wall);
                WorldBuild.Box(null, "Gantry Beacon " + s, new Vector3(gx, 9.55f, 0f), new Vector3(0.36f, 0.30f, 0.36f), 0f, beaconMat, Layers.Debris, true, true);
                // Tyre stacks at the edge of the section pads.
                for (int t = 0; t < 3; t++)
                {
                    float tz = (t % 2 == 0 ? 1f : -1f) * 24.0f;
                    WorldBuild.Cyl(null, "Tyres " + s + " " + t, new Vector3(gx + (t - 1) * 7f, 0.55f, tz), 0.55f, 1.1f, 0f, tireMat, Layers.Wall);
                }
            }

            // Extra yard clutter along the container line: wreck hulks, pipe stacks and cable reels.
            for (int i = 0; i < 6; i++)
            {
                float wx = 2f + i * 26f;
                float side = (i % 2 == 0) ? 1f : -1f;
                // Wrecked vehicle hulk: hull body, cabin, bumper and two wheel blocks.
                var hulk = new GameObject("Wreck Hulk " + i);
                hulk.transform.position = new Vector3(wx, 0f, side * 21.2f);
                hulk.transform.rotation = Quaternion.Euler(0f, (i * 23) % 30 - 15f, 0f);
                WorldBuild.Box(hulk.transform, "Hulk Body", new Vector3(0f, 0.75f, 0f), new Vector3(3.6f, 1.0f, 1.7f), 0f, scrapMat, Layers.Wall);
                WorldBuild.Box(hulk.transform, "Hulk Cabin", new Vector3(-0.4f, 1.45f, 0f), new Vector3(1.5f, 0.75f, 1.5f), 0f, frameMat, Layers.Wall);
                WorldBuild.Box(hulk.transform, "Hulk Bumper", new Vector3(1.9f, 0.55f, 0f), new Vector3(0.25f, 0.4f, 1.8f), 0f, frameMat, Layers.Wall);
                WorldBuild.Box(hulk.transform, "Hulk Wheel A", new Vector3(-1.0f, 0.35f, 0.9f), new Vector3(0.8f, 0.7f, 0.3f), 0f, tireMat, Layers.Wall);
                WorldBuild.Box(hulk.transform, "Hulk Wheel B", new Vector3(1.0f, 0.35f, -0.9f), new Vector3(0.8f, 0.7f, 0.3f), 0f, tireMat, Layers.Wall);
                // Cable reel and pipe stack beside the hulk.
                WorldBuild.Cyl(null, "Cable Reel " + i, new Vector3(wx + 3.4f, 0.7f, side * 20.4f), 0.7f, 0.5f, 0f, frameMat, Layers.Wall);
                WorldBuild.Cyl(null, "Pipe Coil " + i, new Vector3(wx - 3.2f, 0.5f, side * 20.8f), 0.45f, 1.2f, 0f, frameMat, Layers.Wall);
            }

            // Crusher: orange box 8 x 6 x 8 that hovers at y = 10 over the current section.
            GameObject crusher = WorldBuild.Box(null, "Crusher",
                new Vector3(JunkyardLayout.SectionCenter(1), JunkyardLayout.CrusherHoverY, 0f),
                new Vector3(JunkyardLayout.CrusherSize, JunkyardLayout.CrusherHeight, JunkyardLayout.CrusherSize),
                0f, crusherMat, Layers.Debris, false);

            // Crusher teeth and warning light ride on the crusher so they move with it.
            // The crusher root is scaled to its box size, so trim children sit under an unscaled group.
            var crusherTrim = new GameObject("Crusher Trim");
            crusherTrim.transform.SetParent(crusher.transform, false);
            crusherTrim.transform.localScale = new Vector3(1f / JunkyardLayout.CrusherSize, 1f / JunkyardLayout.CrusherHeight, 1f / JunkyardLayout.CrusherSize);
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    WorldBuild.Box(crusherTrim.transform, "Tooth " + i + " " + j,
                        new Vector3((i - 1) * 2.2f, -JunkyardLayout.CrusherHeight * 0.5f - 0.25f, (j - 1) * 2.2f),
                        new Vector3(1.2f, 0.9f, 1.2f), 0f, hazardMat, Layers.Interact, false, true);
                }
            }
            WorldBuild.Box(crusherTrim.transform, "Crusher Side Band A", new Vector3(0f, 0.3f, JunkyardLayout.CrusherSize * 0.5f + 0.06f),
                new Vector3(JunkyardLayout.CrusherSize, 0.7f, 0.12f), 0f, scrapMat, Layers.Interact, false, true);
            WorldBuild.Box(crusherTrim.transform, "Crusher Side Band B", new Vector3(0f, 0.3f, -JunkyardLayout.CrusherSize * 0.5f - 0.06f),
                new Vector3(JunkyardLayout.CrusherSize, 0.7f, 0.12f), 0f, scrapMat, Layers.Interact, false, true);
            WorldBuild.Box(crusherTrim.transform, "Crusher Beacon", new Vector3(0f, JunkyardLayout.CrusherHeight * 0.5f + 0.25f, 0f),
                new Vector3(1.4f, 0.6f, 1.4f), 0f, beaconMat, Layers.Interact, false, true);

            // Exit truck at the gate, with cab, bumper, roof light and cargo.
            GameObject truck = WorldBuild.Box(null, "Exit Truck",
                new Vector3(JunkyardLayout.TruckX, JunkyardLayout.TruckSizeY * 0.5f, JunkyardLayout.TruckZ),
                new Vector3(JunkyardLayout.TruckSizeX, JunkyardLayout.TruckSizeY, JunkyardLayout.TruckSizeZ),
                0f, truckMat, Layers.Wall);
            var truckTrim = new GameObject("Truck Trim");
            truckTrim.transform.SetParent(truck.transform, false);
            truckTrim.transform.localScale = new Vector3(1f / JunkyardLayout.TruckSizeX, 1f / JunkyardLayout.TruckSizeY, 1f / JunkyardLayout.TruckSizeZ);
            // Trim children use truck-centre space in metres (trim scale is 1 / truck scale).
            // Cab rests on the ground, flush with the body west face (the side away from the gate approach).
            float bodyHalfX = JunkyardLayout.TruckSizeX * 0.5f;
            float centreY = JunkyardLayout.TruckSizeY * 0.5f;
            WorldBuild.Box(truckTrim.transform, "Truck Cab", new Vector3(-bodyHalfX - 0.95f, 0.9f - centreY, 0f), new Vector3(1.9f, 1.8f, 4.0f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Cab Glass", new Vector3(-bodyHalfX - 1.95f, 1.2f - centreY, 0f), new Vector3(0.10f, 0.75f, 3.2f), 0f, visorMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Bumper", new Vector3(-bodyHalfX - 2.075f, 0.225f - centreY, 0f), new Vector3(0.35f, 0.45f, 4.2f), 0f, frameMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Roof Beacon", new Vector3(-0.3f, JunkyardLayout.TruckSizeY * 0.5f + 0.16f, 0f), new Vector3(0.6f, 0.30f, 1.4f), 0f, lampMat, Layers.Interact, true, true);
            WorldBuild.Box(truckTrim.transform, "Truck Cargo Box", new Vector3(-0.3f, JunkyardLayout.TruckSizeY * 0.5f + 0.55f, 1.1f), new Vector3(2.2f, 1.0f, 1.7f), 0f, scrapMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Cargo Crate", new Vector3(-0.3f, JunkyardLayout.TruckSizeY * 0.5f + 0.45f, -1.2f), new Vector3(1.8f, 0.8f, 1.4f), 8f, scrapMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Wheel A", new Vector3(-0.9f, -1.05f, 2.2f), new Vector3(1.1f, 0.9f, 0.35f), 0f, tireMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Wheel B", new Vector3(-0.9f, -1.05f, -2.6f), new Vector3(1.1f, 0.9f, 0.35f), 0f, tireMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Wheel C", new Vector3(JunkyardLayout.TruckSizeX * 0.5f + 0.9f, -1.05f, 2.2f), new Vector3(1.1f, 0.9f, 0.35f), 0f, tireMat, Layers.Wall);
            WorldBuild.Box(truckTrim.transform, "Truck Wheel D", new Vector3(JunkyardLayout.TruckSizeX * 0.5f + 0.9f, -1.05f, -2.2f), new Vector3(1.1f, 0.9f, 0.35f), 0f, tireMat, Layers.Wall);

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
            // Salvage pilot gear: shoulder pads, backpack, chest lamp and a tool belt.
            WorldBuild.Box(player.transform, "Pilot Pad L", new Vector3(-0.36f, 1.24f, 0f), new Vector3(0.20f, 0.16f, 0.38f), 0f, frameMat, Layers.Interact, true, true);
            WorldBuild.Box(player.transform, "Pilot Pad R", new Vector3(0.36f, 1.24f, 0f), new Vector3(0.20f, 0.16f, 0.38f), 0f, frameMat, Layers.Interact, true, true);
            WorldBuild.Box(player.transform, "Pilot Pack", new Vector3(0f, 1.08f, 0.34f), new Vector3(0.50f, 0.56f, 0.22f), 0f, frameMat, Layers.Interact, true, true);
            WorldBuild.Box(player.transform, "Pilot Pack Lamp", new Vector3(0f, 1.22f, 0.46f), new Vector3(0.16f, 0.12f, 0.05f), 0f, visorMat, Layers.Interact, true, true);
            WorldBuild.Box(player.transform, "Pilot Belt", new Vector3(0f, 0.86f, 0f), new Vector3(0.62f, 0.10f, 0.62f), 0f, scrapMat, Layers.Interact, true, true);
            WorldBuild.Box(player.transform, "Pilot Chest Lamp", new Vector3(0f, 1.18f, -0.40f), new Vector3(0.16f, 0.12f, 0.06f), 0f, lampMat, Layers.Interact, true, true);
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

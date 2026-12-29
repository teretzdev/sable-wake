// Builds the Mecha Depot raid scene (Assets/Scenes/Raid.unity) from code, from the row 39 layout
// (planning/32-decisions-log.md). Every block uses WorldBuild (mesh and collider from one call).
// Do not edit Raid.unity by hand; change this script and rebuild.
//
// Layout: 90 x 90 m floor with a 1 m outer wall, 12 room bays on the 36 m spot ring from
// raid-maps.json (bay local +X points out from the centre, radial 31-41 m). Each bay holds five
// type skins (Primary Vault, Secondary Vault, Armory, Motor Pool, Side Room); the mission roll
// (T21) turns one on. Non-vault rooms have an inner and an outer 3 m door; vaults have the inner
// door only. Hub 24 x 24 m with a 16 x 16 m courtyard, four 3 m gates and four cover blocks.
// Exfils: Standard pad at (0, 0), Quiet pad at (41, 41), Hot pad at (11, -41). Player drop at
// (-15, 0), in front of the hub west gate. Raider spawn anchors at 42.5 m on the spot angles.
// Runtime NavMesh: RaidBootstrap (built-in AI module).
//
// Run headless:
//   NODE_OPTIONS= unity run . -- -nographics \
//     -executeMethod Breachline.EditorTools.RaidSceneBuilder.Build -logFile Temp/raid-build.log

using System;
using System.Collections.Generic;
using System.IO;
using Breachline.Data;
using Breachline.Raid;
using Breachline.Rules;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Breachline.EditorTools
{
    public static class RaidSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Raid.unity";
        public const float FloorHalf = 45f;
        public const float WallHeight = 5f;
        public const float SpotRadius = 36f;
        public const float SpawnAnchorRadius = 42.5f;
        public const float RoomCentreX = 36f;
        public const float ExfilRadius = 2f;
        public static readonly Vector3 PlayerDropPos = new Vector3(-15f, 0f, 0f);
        public static readonly Vector2 QuietPadXZ = new Vector2(41f, 41f);
        public static readonly Vector2 HotPadXZ = new Vector2(11f, -41f);

        struct TypeMats
        {
            public Material wall, lamp, pad, loot;
        }

        static readonly RaidRoomType[] AllTypes =
        {
            RaidRoomType.PrimaryVault, RaidRoomType.SecondaryVault, RaidRoomType.Armory,
            RaidRoomType.MotorPool, RaidRoomType.SideRoom,
        };

        // Default skin per bay in the built scene (a sample roll). T21 turns on the rolled type.
        static readonly RaidRoomType[] DemoSkins =
        {
            RaidRoomType.PrimaryVault, RaidRoomType.Armory, RaidRoomType.MotorPool, RaidRoomType.SideRoom,
            RaidRoomType.SideRoom, RaidRoomType.SideRoom, RaidRoomType.SecondaryVault, RaidRoomType.Armory,
            RaidRoomType.MotorPool, RaidRoomType.SideRoom, RaidRoomType.SideRoom, RaidRoomType.SideRoom,
        };

        static readonly float[] LooseCrateAngles = { 15f, 45f, 75f, 135f, 165f, 195f, 225f, 255f, 315f, 345f };
        static readonly float[] WallCoverOffsets = { -40.5f, -31.5f, -22.5f, -13.5f, -4.5f, 4.5f, 13.5f, 22.5f, 31.5f, 40.5f };

        [MenuItem("Breachline/Build Raid Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(SableLookBuilder.MaterialDir);
            AssetDatabase.Refresh();

            SableData.EnsureLoaded();
            RaidSpotDef[] spots = SableData.RaidMaps.mechaDepotSpots;
            if (spots == null || spots.Length != 12) throw new Exception("raid-maps.json: need 12 Mecha Depot spots");
            double minSpotGap = MinSpotGap(spots);
            if (minSpotGap < 15.0 - 1e-9) throw new Exception("raid-maps.json: spot gap below 15 m: " + minSpotGap);

            // Shared look materials (SablePalette, decision row 30).
            Material floorMat = Surf("RaidFloorMat.mat", SablePalette.DeckFloor, 0.30f, 0.32f, 4f, 0.60f, 0.14f, 0.55f);
            Material outerWallMat = Surf("RaidWallMat.mat", SablePalette.HullPlate, 0.35f, 0.35f, 3f, 0.55f, 0.14f, 0.45f);
            Material hubMat = Surf("RaidHubMat.mat", SablePalette.HullDark, 0.40f, 0.38f, 2.6f, 0.55f, 0.14f, 0.45f);
            Material frameMat = Surf("RaidFrameMat.mat", SablePalette.HullDeep, 0.45f, 0.40f, 2.5f, 0.55f, 0.14f, 0.45f);
            Material coverMat = Surf("RaidCoverMat.mat", Color.Lerp(SablePalette.HullPlate, SablePalette.Rust, 0.35f), 0.35f, 0.32f, 2.2f, 0.55f, 0.16f, 0.50f);
            Material crateMat = Surf("RaidCrateMat.mat", SablePalette.Rust, 0.30f, 0.30f, 1.5f, 0.60f, 0.20f, 0.60f);
            Material hazardMat = SableLookBuilder.Hazard("RaidHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);
            Material playerMat = Surf("RaidPlayerMat.mat", new Color(0.25f, 0.50f, 0.88f), 0.45f, 0.50f, 0.5f, 0.45f, 0.14f, 0.25f, new Color(0.02f, 0.05f, 0.12f));
            Material visorMat = Surf("RaidVisorMat.mat", new Color(0.12f, 0.45f, 0.85f), 0.20f, 0.65f, 1f, 0.20f, 0.05f, 0.10f, new Color(0.25f, 0.70f, 1.00f));
            Material standardPadMat = Surf("RaidExfilStandardPadMat.mat", Dim(SablePalette.SignalAmber, 0.45f), 0.20f, 0.35f, 3f, 0.55f, 0.12f, 0.30f, Dim(SablePalette.SignalAmber, 0.45f));
            Material quietPadMat = Surf("RaidExfilQuietPadMat.mat", Dim(SablePalette.SignalTeal, 0.45f), 0.20f, 0.35f, 3f, 0.55f, 0.12f, 0.30f, Dim(SablePalette.SignalTeal, 0.45f));
            Material hotPadMat = Surf("RaidExfilHotPadMat.mat", Dim(SablePalette.SignalOrange, 0.45f), 0.20f, 0.35f, 3f, 0.55f, 0.12f, 0.30f, Dim(SablePalette.SignalOrange, 0.45f));
            Material standardLampMat = Surf("RaidExfilStandardLampMat.mat", SablePalette.SignalAmber, 0.10f, 0.35f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.SignalAmber);
            Material quietLampMat = Surf("RaidExfilQuietLampMat.mat", SablePalette.SignalTeal, 0.10f, 0.35f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.SignalTeal);
            Material hotLampMat = Surf("RaidExfilHotLampMat.mat", SablePalette.SignalOrange, 0.10f, 0.35f, 1f, 0.20f, 0.05f, 0.10f, SablePalette.SignalOrange);

            // One shape and one palette colour per room type (row 39).
            var typeMats = new TypeMats[5];
            typeMats[(int)RaidRoomType.PrimaryVault] = MakeType("VaultPrimary", SablePalette.SignalAmber);
            typeMats[(int)RaidRoomType.SecondaryVault] = MakeType("VaultSecondary", SablePalette.SignalRed);
            typeMats[(int)RaidRoomType.Armory] = MakeType("Armory", SablePalette.RimLight);
            typeMats[(int)RaidRoomType.MotorPool] = MakeType("MotorPool", SablePalette.SignalOrange);
            typeMats[(int)RaidRoomType.SideRoom] = MakeType("SideRoom", SablePalette.UiGood);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Vector3 keyEuler = new Vector3(32f, 200f, 0f);
            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.0045f);
            SableLookBuilder.KeyLight(keyEuler, 1.45f);
            SableLookBuilder.FillLight(new Vector3(28f, 148f, 0f), 0.24f);
            SableLookBuilder.RimLight(new Vector3(18f, 200f, 0f), 0.26f);
            SableLookBuilder.PointLight(null, "Hub Courtyard Light", new Vector3(0f, 5.5f, 0f), SablePalette.PracticalWarm, 2.2f, 20f);
            SableLookBuilder.PointLight(null, "Yard Light E", new Vector3(24f, 5f, 0f), SablePalette.PracticalWarm, 1.8f, 16f);
            SableLookBuilder.PointLight(null, "Yard Light N", new Vector3(0f, 5f, 24f), SablePalette.PracticalCool, 1.8f, 16f);
            SableLookBuilder.PointLight(null, "Yard Light W", new Vector3(-24f, 5f, 0f), SablePalette.PracticalWarm, 1.8f, 16f);
            SableLookBuilder.PointLight(null, "Yard Light S", new Vector3(0f, 5f, -24f), SablePalette.PracticalCool, 1.8f, 16f);

            // Ground and the four outer walls (inner faces at +/-45 m).
            WorldBuild.Box(null, "Raid Ground", new Vector3(0f, -0.1f, 0f), new Vector3(FloorHalf * 2f, 0.2f, FloorHalf * 2f), 0f, floorMat, Layers.Ground);
            float wallMid = FloorHalf + 0.5f;
            WorldBuild.Box(null, "Wall North", new Vector3(0f, WallHeight * 0.5f, wallMid), new Vector3(FloorHalf * 2f + 2f, WallHeight, 1f), 0f, outerWallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall South", new Vector3(0f, WallHeight * 0.5f, -wallMid), new Vector3(FloorHalf * 2f + 2f, WallHeight, 1f), 0f, outerWallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall East", new Vector3(wallMid, WallHeight * 0.5f, 0f), new Vector3(1f, WallHeight, FloorHalf * 2f + 2f), 0f, outerWallMat, Layers.Wall);
            WorldBuild.Box(null, "Wall West", new Vector3(-wallMid, WallHeight * 0.5f, 0f), new Vector3(1f, WallHeight, FloorHalf * 2f + 2f), 0f, outerWallMat, Layers.Wall);

            // Hub: 24 x 24 m, 4 m walls around a 16 x 16 m courtyard, four 3 m gates at mid-sides.
            BuildHub(hubMat, coverMat);

            // Room bays on the 12 spot ring from raid-maps.json.
            var baysRoot = new GameObject("RoomBays");
            var bayTransforms = new Transform[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                float sx = (float)spots[i].x;
                float sz = (float)spots[i].z;
                float ang = SpotAngle(sx, sz);
                var bay = new GameObject("Bay_" + i.ToString("00"));
                bay.transform.SetParent(baysRoot.transform, false);
                bay.transform.position = new Vector3(sx, 0f, sz);
                // yaw = -angle so bay local +X points out from the centre and local +Z is the tangent.
                bay.transform.rotation = Quaternion.Euler(0f, -ang, 0f);
                foreach (RaidRoomType type in AllTypes)
                    BuildSkin(bay.transform, type, frameMat, hazardMat, typeMats[(int)type]);
                string activeName = "Skin_" + DemoSkins[i];
                for (int c = 0; c < bay.transform.childCount; c++)
                {
                    Transform skin = bay.transform.GetChild(c);
                    skin.gameObject.SetActive(skin.name == activeName);
                }
                bayTransforms[i] = bay.transform;
            }

            // Cover: gap blocks at r = 36 m, inner blocks at r = 20 m, wall blocks every 9 m.
            var coverRoot = new GameObject("Cover");
            int gapCover = 0;
            int innerCover = 0;
            int wallCover = 0;
            for (int i = 0; i < spots.Length; i++)
            {
                float gap = SpotAngle((float)spots[i].x, (float)spots[i].z) + 15f;
                Vector3 g36 = Ring(SpotRadius, gap);
                WorldBuild.Box(coverRoot.transform, "Gap Cover " + i.ToString("00"), new Vector3(g36.x, 0.7f, g36.z),
                    new Vector3(1.0f, 1.4f, 2.4f), -gap, coverMat, Layers.Cover);
                gapCover++;
                Vector3 g20 = Ring(20f, gap);
                WorldBuild.Box(coverRoot.transform, "Inner Cover " + i.ToString("00"), new Vector3(g20.x, 0.75f, g20.z),
                    new Vector3(1.2f, 1.5f, 4.0f), -gap, coverMat, Layers.Cover);
                innerCover++;
            }
            foreach (float off in WallCoverOffsets)
            {
                WorldBuild.Box(coverRoot.transform, "Wall Cover E " + off, new Vector3(wallMid - 1.3f, 0.65f, off), new Vector3(0.8f, 1.3f, 2.4f), 0f, coverMat, Layers.Cover);
                WorldBuild.Box(coverRoot.transform, "Wall Cover W " + off, new Vector3(-(wallMid - 1.3f), 0.65f, off), new Vector3(0.8f, 1.3f, 2.4f), 0f, coverMat, Layers.Cover);
                WorldBuild.Box(coverRoot.transform, "Wall Cover N " + off, new Vector3(off, 0.65f, wallMid - 1.3f), new Vector3(2.4f, 1.3f, 0.8f), 0f, coverMat, Layers.Cover);
                WorldBuild.Box(coverRoot.transform, "Wall Cover S " + off, new Vector3(off, 0.65f, -(wallMid - 1.3f)), new Vector3(2.4f, 1.3f, 0.8f), 0f, coverMat, Layers.Cover);
                wallCover += 4;
            }

            // 10 loose crates near the hub (Interact triggers).
            var cratesRoot = new GameObject("LooseCrates");
            for (int i = 0; i < LooseCrateAngles.Length; i++)
            {
                Vector3 p = Ring(14.5f, LooseCrateAngles[i]);
                WorldBuild.Box(cratesRoot.transform, "LooseCrate_" + i.ToString("00"), new Vector3(p.x, 0.5f, p.z),
                    new Vector3(1.0f, 1.0f, 1.0f), -LooseCrateAngles[i], crateMat, Layers.Interact, true, true);
            }

            // Exfil pads: Standard (0, 0), Quiet (41, 41), Hot (11, -41).
            var exfilsRoot = new GameObject("Exfils");
            Transform standard = BuildExfil(exfilsRoot.transform, "Exfil_Standard", 0f, 0f, standardPadMat, standardLampMat, frameMat, true);
            Transform quiet = BuildExfil(exfilsRoot.transform, "Exfil_Quiet", QuietPadXZ.x, QuietPadXZ.y, quietPadMat, quietLampMat, frameMat, false);
            Transform hot = BuildExfil(exfilsRoot.transform, "Exfil_Hot", HotPadXZ.x, HotPadXZ.y, hotPadMat, hotLampMat, frameMat, false);

            // Raider spawn anchors at 42.5 m on the spot angles (outer corridor, clear of rooms).
            var anchorsRoot = new GameObject("SpawnAnchors");
            var anchorList = new Transform[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                float ang = SpotAngle((float)spots[i].x, (float)spots[i].z);
                Vector3 p = Ring(SpawnAnchorRadius, ang);
                var go = new GameObject("RaiderSpawn_" + i.ToString("00"));
                go.transform.SetParent(anchorsRoot.transform, false);
                go.transform.position = new Vector3(p.x, 0.1f, p.z);
                // Wire a NavMeshAgent now; T22 turns it on when a guard spawns here.
                var agent = go.AddComponent<NavMeshAgent>();
                agent.enabled = false;
                anchorList[i] = go.transform;
            }

            // Player: capsule body on a CharacterController at the drop point (-15, 0).
            var player = new GameObject("Player");
            player.layer = Layers.Character;
            player.transform.position = PlayerDropPos;
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            UnityEngine.Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
            body.layer = Layers.Character;
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.8f, 0.9f, 0.8f);
            body.GetComponent<MeshRenderer>().sharedMaterial = playerMat;
            WorldBuild.Box(player.transform, "Visor", new Vector3(0f, 1.45f, -0.37f), new Vector3(0.44f, 0.12f, 0.10f), 0f, visorMat, Layers.Interact, true, true);
            var cc = player.AddComponent<CharacterController>();
            cc.radius = 0.4f;
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            // Camera overview behind the drop point; Sable/Grade post pass.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(-22f, 12f, -16f);
            camGo.transform.LookAt(new Vector3(-4f, 1f, 0f));
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());

            // Runtime root: NavMesh bake and scene links for T21/T22.
            var bootGo = new GameObject("Raid Bootstrap");
            var boot = bootGo.AddComponent<RaidBootstrap>();
            boot.playerDrop = player.transform;
            boot.roomBays = bayTransforms;
            boot.exfilPads = new[] { standard, quiet, hot };
            boot.spawnAnchors = anchorList;

            // Checks before save.
            int skins = 0;
            for (int i = 0; i < bayTransforms.Length; i++) skins += bayTransforms[i].childCount;
            if (spots.Length != 12 || skins != 60 || gapCover != 12 || innerCover != 12 || wallCover != 40
                || LooseCrateAngles.Length != 10 || anchorList.Length != 12 || boot.exfilPads.Length != 3)
                throw new Exception("Raid scene check failed: bays=" + spots.Length + " skins=" + skins + " gapCover=" + gapCover
                    + " innerCover=" + innerCover + " wallCover=" + wallCover + " crates=" + LooseCrateAngles.Length + " spawns=" + anchorList.Length);
            Debug.Log("[Breachline] RAID SCENE CHECKS PASS bays=" + spots.Length + " skins=" + skins
                + " minSpotGap=" + minSpotGap.ToString("0.0") + " exfils=3 spawns=" + anchorList.Length
                + " crates=" + LooseCrateAngles.Length + " gapCover=" + gapCover + " innerCover=" + innerCover
                + " wallCover=" + wallCover);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Breachline] RAID SCENE BUILT " + ScenePath);
        }

        // ----- Hub -----

        static void BuildHub(Material hubMat, Material coverMat)
        {
            var hub = new GameObject("Hub");
            Transform t = hub.transform;
            // Walls from 8 m to 12 m on each side, broken by a 3 m gate at mid-side (height 3.2 m).
            BuildHubSide(t, hubMat, true, 10f);
            BuildHubSide(t, hubMat, true, -10f);
            BuildHubSide(t, hubMat, false, 10f);
            BuildHubSide(t, hubMat, false, -10f);
            // Roof strips around the open courtyard.
            WorldBuild.Box(t, "Hub Roof N", new Vector3(0f, 4.2f, 10f), new Vector3(24f, 0.4f, 4f), 0f, hubMat, Layers.Wall);
            WorldBuild.Box(t, "Hub Roof S", new Vector3(0f, 4.2f, -10f), new Vector3(24f, 0.4f, 4f), 0f, hubMat, Layers.Wall);
            WorldBuild.Box(t, "Hub Roof E", new Vector3(10f, 4.2f, 0f), new Vector3(4f, 0.4f, 16f), 0f, hubMat, Layers.Wall);
            WorldBuild.Box(t, "Hub Roof W", new Vector3(-10f, 4.2f, 0f), new Vector3(4f, 0.4f, 16f), 0f, hubMat, Layers.Wall);
            // Four courtyard cover blocks that break sightlines through opposite gates.
            WorldBuild.Box(t, "Courtyard Cover E", new Vector3(4.8f, 0.75f, 0f), new Vector3(2.4f, 1.5f, 3.4f), 0f, coverMat, Layers.Cover);
            WorldBuild.Box(t, "Courtyard Cover W", new Vector3(-4.8f, 0.75f, 0f), new Vector3(2.4f, 1.5f, 3.4f), 0f, coverMat, Layers.Cover);
            WorldBuild.Box(t, "Courtyard Cover N", new Vector3(0f, 0.75f, 4.8f), new Vector3(3.4f, 1.5f, 2.4f), 0f, coverMat, Layers.Cover);
            WorldBuild.Box(t, "Courtyard Cover S", new Vector3(0f, 0.75f, -4.8f), new Vector3(3.4f, 1.5f, 2.4f), 0f, coverMat, Layers.Cover);
        }

        static void BuildHubSide(Transform hub, Material mat, bool alongX, float sign)
        {
            // Side wall lies along X when alongX is true (north/south), else along Z (east/west).
            string tag = (alongX ? "Z" : "X") + (sign > 0 ? "+" : "-");
            float segLen = 10.5f;
            float segOff = 6.75f;
            Vector3 segSize = alongX ? new Vector3(segLen, 4f, 4f) : new Vector3(4f, 4f, segLen);
            Vector3 gateSize = alongX ? new Vector3(3f, 0.8f, 4f) : new Vector3(4f, 0.8f, 3f);
            for (int k = 0; k < 2; k++)
            {
                float o = (k == 0 ? -segOff : segOff);
                Vector3 p = alongX ? new Vector3(o, 2f, sign * 10f) : new Vector3(sign * 10f, 2f, o);
                WorldBuild.Box(hub, "Hub Wall " + tag + " " + k, p, segSize, 0f, mat, Layers.Wall);
            }
            Vector3 gate = alongX ? new Vector3(0f, 3.6f, sign * 10f) : new Vector3(sign * 10f, 3.6f, 0f);
            WorldBuild.Box(hub, "Hub Gate Lintel " + tag, gate, gateSize, 0f, mat, Layers.Wall);
        }

        // ----- Room skin -----

        static void BuildSkin(Transform bay, RaidRoomType type, Material frameMat, Material hazardMat, TypeMats tm)
        {
            const float T = 0.4f;
            float D, W, H, doorW, doorH;
            bool outerDoor, locked;
            int beacons = 0;
            bool hazardRoof = false;
            bool vent = false;
            bool pipe = false;
            switch (type)
            {
                case RaidRoomType.PrimaryVault:
                    D = 10f; W = 10f; H = 7f; doorW = 3f; outerDoor = false; locked = true; beacons = 4; break;
                case RaidRoomType.SecondaryVault:
                    D = 8f; W = 8f; H = 5.5f; doorW = 3f; outerDoor = false; locked = true; beacons = 1; break;
                case RaidRoomType.Armory:
                    D = 7f; W = 12f; H = 4f; doorW = 3f; outerDoor = true; locked = true; break;
                case RaidRoomType.MotorPool:
                    D = 10f; W = 11f; H = 4.5f; doorW = 5f; outerDoor = true; locked = true; hazardRoof = true; vent = true; break;
                default:
                    D = 7f; W = 7f; H = 3f; doorW = 3f; outerDoor = true; locked = false; pipe = true; break;
            }
            doorH = Mathf.Min(H - 0.4f, type == RaidRoomType.MotorPool ? 3.6f : 3.2f);

            var skin = new GameObject("Skin_" + type);
            skin.transform.SetParent(bay, false);
            Transform t = skin.transform;
            float innerX = RoomCentreX - D * 0.5f;
            float outerX = RoomCentreX + D * 0.5f;
            Material wall = tm.wall;

            // Inner wall with the door opening; lintel above the door.
            float segLen = (W - doorW) * 0.5f;
            float segZ = doorW * 0.5f + segLen * 0.5f;
            float lintelH = H - doorH;
            WorldBuild.Box(t, "Inner Wall L", new Vector3(innerX, H * 0.5f, -segZ), new Vector3(T, H, segLen), 0f, wall, Layers.Wall);
            WorldBuild.Box(t, "Inner Wall R", new Vector3(innerX, H * 0.5f, segZ), new Vector3(T, H, segLen), 0f, wall, Layers.Wall);
            if (lintelH > 0.05f)
                WorldBuild.Box(t, "Inner Lintel", new Vector3(innerX, doorH + lintelH * 0.5f, 0f), new Vector3(T, lintelH, doorW), 0f, wall, Layers.Wall);

            // Outer wall: a second door for non-vault rooms, a solid wall for vaults.
            if (outerDoor)
            {
                WorldBuild.Box(t, "Outer Wall L", new Vector3(outerX, H * 0.5f, -segZ), new Vector3(T, H, segLen), 0f, wall, Layers.Wall);
                WorldBuild.Box(t, "Outer Wall R", new Vector3(outerX, H * 0.5f, segZ), new Vector3(T, H, segLen), 0f, wall, Layers.Wall);
                if (lintelH > 0.05f)
                    WorldBuild.Box(t, "Outer Lintel", new Vector3(outerX, doorH + lintelH * 0.5f, 0f), new Vector3(T, lintelH, doorW), 0f, wall, Layers.Wall);
            }
            else
            {
                WorldBuild.Box(t, "Outer Wall Solid", new Vector3(outerX, H * 0.5f, 0f), new Vector3(T, H, W), 0f, wall, Layers.Wall);
            }

            // Side walls.
            WorldBuild.Box(t, "Side Wall L", new Vector3(RoomCentreX, H * 0.5f, -(W * 0.5f - T * 0.5f)), new Vector3(D, H, T), 0f, wall, Layers.Wall);
            WorldBuild.Box(t, "Side Wall R", new Vector3(RoomCentreX, H * 0.5f, W * 0.5f - T * 0.5f), new Vector3(D, H, T), 0f, wall, Layers.Wall);

            // Door leaves (Door layer): locked rooms get hazard leaves; side rooms stay open.
            if (locked)
            {
                WorldBuild.Box(t, "Door Inner", new Vector3(innerX, doorH * 0.5f, 0f), new Vector3(T * 0.6f, doorH, doorW), 0f, hazardMat, Layers.Door);
                if (outerDoor)
                    WorldBuild.Box(t, "Door Outer", new Vector3(outerX, doorH * 0.5f, 0f), new Vector3(T * 0.6f, doorH, doorW), 0f, hazardMat, Layers.Door);
            }

            // Type lamp on the inner wall face (and the outer face when there is a door).
            float lampY = H - 0.55f;
            WorldBuild.Box(t, "Door Lamp Inner", new Vector3(innerX - T * 0.5f - 0.12f, lampY, 0f), new Vector3(0.20f, 0.5f, 1.8f), 0f, tm.lamp, Layers.Wall);
            if (outerDoor)
                WorldBuild.Box(t, "Door Lamp Outer", new Vector3(outerX + T * 0.5f + 0.12f, lampY, 0f), new Vector3(0.20f, 0.5f, 1.8f), 0f, tm.lamp, Layers.Wall);

            // Roof shape per type.
            if (hazardRoof)
            {
                WorldBuild.Box(t, "Hazard Roof", new Vector3(RoomCentreX, H + 0.15f, 0f), new Vector3(D + 0.5f, 0.3f, W + 0.5f), 0f, hazardMat, Layers.Wall);
                WorldBuild.Box(t, "Vent L", new Vector3(RoomCentreX + 1f, H + 0.6f, -2.5f), new Vector3(0.9f, 0.6f, 0.9f), 0f, frameMat, Layers.Debris);
                WorldBuild.Box(t, "Vent R", new Vector3(RoomCentreX - 1f, H + 0.6f, 2.5f), new Vector3(0.9f, 0.6f, 0.9f), 0f, frameMat, Layers.Debris);
            }
            else if (beacons > 0)
            {
                float over = beacons > 1 ? 0.5f : 0.4f;
                WorldBuild.Box(t, "Roof Cap", new Vector3(RoomCentreX, H + 0.2f, 0f), new Vector3(D + over * 2f, 0.4f, W + over * 2f), 0f, wall, Layers.Wall);
                if (beacons == 1)
                {
                    WorldBuild.Box(t, "Beacon", new Vector3(RoomCentreX, H + 0.65f, 0f), new Vector3(0.6f, 0.5f, 0.6f), 0f, tm.lamp, Layers.Debris);
                }
                else
                {
                    float bx = D * 0.5f + 0.15f;
                    float bz = W * 0.5f + 0.15f;
                    for (int k = 0; k < 4; k++)
                    {
                        float sx = (k < 2) ? 1f : -1f;
                        float sz = (k % 2 == 0) ? 1f : -1f;
                        WorldBuild.Box(t, "Beacon " + k, new Vector3(RoomCentreX + sx * bx, H + 0.65f, sz * bz), new Vector3(0.6f, 0.5f, 0.6f), 0f, tm.lamp, Layers.Debris);
                    }
                }
            }
            else
            {
                WorldBuild.Box(t, "Roof Slab", new Vector3(RoomCentreX, H + 0.15f, 0f), new Vector3(D + 0.6f, 0.3f, W + 0.6f), 0f, wall, Layers.Wall);
                if (pipe)
                    WorldBuild.Cyl(t, "Roof Pipe", new Vector3(RoomCentreX + 1.8f, H + 0.8f, -1.2f), 0.3f, 1.0f, 0f, frameMat, Layers.Debris);
                if (vent)
                    WorldBuild.Box(t, "Roof Mark", new Vector3(RoomCentreX, H + 0.32f, 0f), new Vector3(0.8f, 0.1f, W * 0.6f), 0f, tm.lamp, Layers.Debris);
            }

            // Trigger pads: room floor colour and the loot node (Interact layer).
            WorldBuild.Box(t, "Floor Pad", new Vector3(RoomCentreX, 0.03f, 0f), new Vector3(D + 0.6f, 0.06f, W + 0.6f), 0f, tm.pad, Layers.Interact, true, true);
            WorldBuild.Box(t, "Loot Node", new Vector3(RoomCentreX, 0.5f, 0f), new Vector3(1.4f, 1.0f, 1.4f), 0f, tm.loot, Layers.Interact, true, true);
        }

        // ----- Exfil pad -----

        static Transform BuildExfil(Transform parent, string name, float x, float z, Material padMat, Material lampMat, Material postMat, bool centre)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(x, 0f, z);
            // Sign post on the side toward the map centre so it stays clear of walls and rooms.
            float yaw = 0f;
            if (!centre)
            {
                float dx = -x, dz = -z;
                float len = Mathf.Sqrt(dx * dx + dz * dz);
                if (len > 1e-4f) yaw = -Mathf.Atan2(dz / len, dx / len) * Mathf.Rad2Deg;
            }
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            WorldBuild.Cyl(root.transform, "Pad", new Vector3(0f, 0.035f, 0f), ExfilRadius, 0.07f, 0f, padMat, Layers.Interact, true, true);
            for (int k = 0; k < 4; k++)
            {
                float a = (45f + k * 90f) * Mathf.Deg2Rad;
                WorldBuild.Box(root.transform, "Pad Mark " + k, new Vector3(Mathf.Cos(a) * 2.3f, 0.10f, Mathf.Sin(a) * 2.3f),
                    new Vector3(0.32f, 0.20f, 0.32f), 0f, lampMat, Layers.Interact, true, true);
            }
            WorldBuild.Box(root.transform, "Sign Post", new Vector3(2.7f, 0.9f, 0f), new Vector3(0.16f, 1.8f, 0.16f), 0f, postMat, Layers.Wall);
            WorldBuild.Box(root.transform, "Sign Lamp", new Vector3(2.7f, 1.95f, 0f), new Vector3(0.32f, 0.3f, 0.32f), 0f, lampMat, Layers.Interact, true, true);
            return root.transform;
        }

        // ----- Helpers -----

        static Vector3 Ring(float radius, float angleDeg)
        {
            float a = angleDeg * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
        }

        static float SpotAngle(float x, float z)
        {
            float a = Mathf.Atan2(z, x) * Mathf.Rad2Deg;
            return a < 0f ? a + 360f : a;
        }

        static double MinSpotGap(RaidSpotDef[] spots)
        {
            double min = double.MaxValue;
            for (int i = 0; i < spots.Length; i++)
            {
                for (int j = i + 1; j < spots.Length; j++)
                {
                    double dx = spots[i].x - spots[j].x;
                    double dz = spots[i].z - spots[j].z;
                    double d = Math.Sqrt(dx * dx + dz * dz);
                    if (d < min) min = d;
                }
            }
            return min;
        }

        static Color Dim(Color c, float k)
        {
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        }

        static Material Surf(string file, Color color, float metallic, float gloss, float panelScale, float panelLine, float panelTone, float grime, Color? emission = null)
        {
            return SableLookBuilder.Surface(file, color, metallic, gloss, panelScale, panelLine, panelTone, grime, emission);
        }

        static TypeMats MakeType(string prefix, Color c)
        {
            return new TypeMats
            {
                wall = Surf("Raid" + prefix + "WallMat.mat", Color.Lerp(SablePalette.HullPlate, c, 0.45f), 0.35f, 0.38f, 3f, 0.55f, 0.14f, 0.45f),
                lamp = Surf("Raid" + prefix + "LampMat.mat", Color.Lerp(c, Color.white, 0.10f), 0.10f, 0.35f, 1f, 0.55f, 0.10f, 0.10f, Dim(c, 1.8f)),
                pad = Surf("Raid" + prefix + "PadMat.mat", Dim(c, 0.32f), 0.20f, 0.30f, 4f, 0.55f, 0.12f, 0.35f, Dim(c, 0.25f)),
                loot = Surf("Raid" + prefix + "LootMat.mat", Dim(c, 0.80f), 0.30f, 0.45f, 0.8f, 0.55f, 0.14f, 0.25f, Dim(c, 0.70f)),
            };
        }

        // Builds Assets/Scenes/Depot.unity (the runtime greybox depot from the desktop raid slice) and
        // adds it to the build list. Run with -executeMethod Breachline.EditorTools.RaidSceneBuilder.CreateDepotScene.
        public static void CreateDepotScene()
        {
            // A real material asset in Resources: it pulls the Standard shader into the build so the greybox
            // blocks get colours in WebGL too (Shader.Find alone returns null in a build).
            if (!Directory.Exists("Assets/Resources")) Directory.CreateDirectory("Assets/Resources");
            var matPath = "Assets/Resources/GreyboxMat.mat";
            var greyboxShader = Shader.Find("Standard");
            if (greyboxShader == null) Debug.LogError("[Breachline] Standard shader not found");
            else
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(greyboxShader) { name = "GreyboxMat" };
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = greyboxShader;
                    EditorUtility.SetDirty(mat);
                }
            }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Depot");
            go.AddComponent<Breachline.Depot.DepotBootstrap>();
            var dir = "Assets/Scenes";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var path = dir + "/Depot.unity";
            EditorSceneManager.SaveScene(scene, path);
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(x => x.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[Breachline] Saved " + path);
        }

    }
}

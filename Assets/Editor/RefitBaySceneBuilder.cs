// Refit bay scene builder (Dec 30, 2026).
// Scene: Assets/Scenes/RefitBay.unity — the Refit bay walk-around from mech-kit.html remade in
// Unity with the Sable-Wake look: a depot bay with a mech pad and ring robot, a yard with a
// hauler, a pilot on foot, and the big bay mech walking from the hauler to the service pad.
// Conventions (AGENTS.md): built by this editor script only; solid parts use WorldBuild.Box/Cyl
// (mesh + collider in one call); visual dressing uses built-in primitives with no collider.
// Files: RefitBaySceneBuilder.cs (this: materials, Build, pilot, mech, ring, camera),
//        RefitBayYard.cs (bay shell, facade, yard walls, yard props, hauler, backdrop),
//        RefitBayKit.cs (primitive and text helpers).
// Rebuild: Breachline/Build Refit Bay Scene (or -executeMethod Breachline.EditorTools.RefitBaySceneBuilder.Build).
// Check: Breachline/Run Refit Bay Self Test (Assets/Editor/RefitBaySelfTest.cs).

using System.IO;
using Breachline.RefitBay;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static partial class RefitBaySceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/RefitBay.unity";

        // Scene materials (assets in Assets/Materials).
        static Material mFloor, mHull, mDark, mFrame, mWhite, mSteel, mMetal, mYellow, mVest, mRed, mBlue, mSuit;
        static Material mCyan, mWarm, mRedGlow, mAmber, mVisor, mGlass, mHazard, mConcrete;
        static Material mPaintYellow, mPaintWhite, mContBlue, mContRed, mContSteel, mDistance, mRust;

        struct PilotRefs { public Transform root, rig, legL, legR, armL, armR; }
        struct MechRefs { public Transform root, legL, legR; }
        struct RingRefs { public Transform trolley, saw; }

        [MenuItem("Breachline/Build Refit Bay Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            MakeMaterials();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Look: warm low sun, cool fill and rim, night fog, sky and grade from SableLookBuilder.
            Vector3 keyEuler = new Vector3(48f, -137f, 0f);
            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.0075f);
            SableLookBuilder.KeyLight(keyEuler, 1.45f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.28f);
            SableLookBuilder.RimLight(new Vector3(16f, 205f, 0f), 0.32f);

            var env = new GameObject("Environment").transform;
            var bay = new GameObject("Bay 01").transform;
            BuildBay(bay);
            var yard = new GameObject("Yard").transform;
            BuildYard(yard);
            BuildBackdrop(env);

            var ring = BuildRingRobot();
            var mech = BuildMech();
            BuildImportedMech();
            var pilot = BuildPilot();
            var cam = BuildCamera();

            // Practical lights.
            SableLookBuilder.PointLight(bay, "Bay Lamp Light A", new Vector3(-5f, 8.35f, 2f), SablePalette.PracticalWarm, 1.25f, 12f);
            SableLookBuilder.PointLight(bay, "Bay Lamp Light B", new Vector3(5f, 8.35f, 2f), SablePalette.PracticalWarm, 1.25f, 12f);
            SableLookBuilder.PointLight(bay, "Bay Lamp Light C", new Vector3(-5f, 8.35f, -3.2f), SablePalette.PracticalWarm, 1.05f, 11f);
            SableLookBuilder.PointLight(bay, "Bay Lamp Light D", new Vector3(5f, 8.35f, -3.2f), SablePalette.PracticalWarm, 1.05f, 11f);
            SableLookBuilder.PointLight(bay, "Ring Area Light", new Vector3(0f, 6.6f, 1.0f), SablePalette.PracticalCool, 0.65f, 13f);
            SableLookBuilder.PointLight(yard, "Facade Lamp Light", new Vector3(16f, 2.9f, 8.8f), SablePalette.PracticalWarm, 1.05f, 7f);
            SableLookBuilder.PointLight(yard, "Gate Lamp Light", new Vector3(0.6f, 3.5f, 31.2f), SablePalette.PracticalCool, 0.9f, 8f);
            SableLookBuilder.PointLight(yard, "East Mast Light", new Vector3(18.5f, 7.9f, 22.9f), SablePalette.PracticalCool, 0.95f, 16f);
            SableLookBuilder.PointLight(yard, "West Mast Light", new Vector3(-18.5f, 7.9f, 9.0f), SablePalette.PracticalCool, 0.85f, 14f);

            // Walk-around controller on the pilot root.
            var walk = pilot.root.gameObject.AddComponent<RefitBayWalk>();
            walk.rig = pilot.rig;
            walk.legL = pilot.legL;
            walk.legR = pilot.legR;
            walk.armL = pilot.armL;
            walk.armR = pilot.armR;
            walk.chaseCamera = cam;
            walk.mech = mech.root;
            walk.mechLegL = mech.legL;
            walk.mechLegR = mech.legR;
            walk.ringTrolley = ring.trolley;
            walk.ringSaw = ring.saw;
            walk.camBlockers = new Vector4[]
            {
                new Vector4(15.55f, 10.9f, 18.45f, 17.5f),    // container stack (east)
                new Vector4(-19.6f, 29.4f, -13.4f, 32.1f),    // container (north west)
                new Vector4(-18.05f, 14.5f, -15.75f, 15.9f),  // generator
                new Vector4(14.4f, 29.6f, 17.0f, 31.0f),      // dumpster
            };

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            int count = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;
            Debug.Log("[RefitBay] REFIT BAY SCENE BUILT " + ScenePath + " objects=" + count);
        }

        static void MakeMaterials()
        {
            mFloor = SableLookBuilder.Surface("RefitBayFloorMat.mat", Hex(0x2A323C), 0.35f, 0.44f, 2.2f, 0.55f, 0.14f, 0.45f);
            mHull = SableLookBuilder.Surface("RefitBayHullMat.mat", Hex(0x4A535C), 0.38f, 0.38f, 1.6f, 0.50f, 0.14f, 0.45f);
            mDark = SableLookBuilder.Surface("RefitBayDarkMat.mat", Hex(0x232A32), 0.40f, 0.36f, 2.0f, 0.50f, 0.14f, 0.40f);
            mFrame = SableLookBuilder.Surface("RefitBayFrameMat.mat", Hex(0x8E9AA5), 0.45f, 0.50f, 2.0f, 0.45f, 0.12f, 0.35f);
            mWhite = SableLookBuilder.Surface("RefitBayWhiteMat.mat", Hex(0xC9D3DB), 0.35f, 0.55f, 2.0f, 0.38f, 0.10f, 0.30f);
            mSteel = SableLookBuilder.Surface("RefitBaySteelMat.mat", Hex(0x6E7A86), 0.65f, 0.52f, 2.5f, 0.45f, 0.12f, 0.40f);
            mMetal = SableLookBuilder.Surface("RefitBayMetalMat.mat", Hex(0x56626E), 0.80f, 0.56f, 2.5f, 0.45f, 0.12f, 0.40f);
            mYellow = SableLookBuilder.Surface("RefitBayYellowMat.mat", Hex(0xD5A21F), 0.35f, 0.45f, 2.0f, 0.45f, 0.12f, 0.40f);
            mVest = SableLookBuilder.Surface("RefitBayVestMat.mat", Hex(0xF0B61C), 0.20f, 0.42f, 3.0f, 0.20f, 0.06f, 0.22f, new Color(0.10f, 0.07f, 0f));
            mRed = SableLookBuilder.Surface("RefitBayRedMat.mat", Hex(0x8E3B3B), 0.35f, 0.42f, 2.0f, 0.45f, 0.12f, 0.40f);
            mBlue = SableLookBuilder.Surface("RefitBayBlueMat.mat", Hex(0x3F6F8F), 0.35f, 0.42f, 2.0f, 0.45f, 0.12f, 0.40f);
            mSuit = SableLookBuilder.Surface("RefitBaySuitMat.mat", Hex(0x1E252C), 0.25f, 0.30f, 3.5f, 0.35f, 0.08f, 0.30f);
            mCyan = SableLookBuilder.Surface("RefitBayCyanMat.mat", new Color(0.05f, 0.16f, 0.20f), 0.10f, 0.60f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.TealGlow * 2.2f);
            mWarm = SableLookBuilder.Surface("RefitBayWarmMat.mat", new Color(0.20f, 0.14f, 0.06f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.LampGlow * 2.4f);
            mRedGlow = SableLookBuilder.Surface("RefitBayRedGlowMat.mat", new Color(0.25f, 0.05f, 0.03f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.SignalRed * 2.0f);
            mAmber = SableLookBuilder.Surface("RefitBayAmberMat.mat", new Color(0.25f, 0.16f, 0.04f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.SignalAmber * 2.2f);
            mVisor = SableLookBuilder.Surface("RefitBayVisorMat.mat", new Color(0.06f, 0.14f, 0.18f), 0.55f, 0.82f, 1f, 0.10f, 0.03f, 0.08f, SablePalette.TealGlow * 0.9f);
            mGlass = SableLookBuilder.Surface("RefitBayGlassMat.mat", new Color(0.12f, 0.18f, 0.22f), 0.55f, 0.85f, 1f, 0.10f, 0.03f, 0.08f, new Color(0.10f, 0.25f, 0.32f));
            mHazard = SableLookBuilder.Hazard("RefitBayHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);
            // Yard concrete and paint are mid-dark: the SableGrade pass lifts exposure and bloom.
            mConcrete = SableLookBuilder.Surface("RefitBayConcreteMat.mat", new Color(0.20f, 0.215f, 0.235f), 0.05f, 0.20f, 0.55f, 0.65f, 0.10f, 0.50f);
            mPaintYellow = SableLookBuilder.Surface("RefitBayPaintMat.mat", Hex(0xC2922A), 0.10f, 0.30f, 1f, 0.25f, 0.06f, 0.30f, SablePalette.HazardGlow * 0.35f);
            mPaintWhite = SableLookBuilder.Surface("RefitBayPaintWhiteMat.mat", Hex(0xB9C0C5), 0.10f, 0.30f, 1f, 0.25f, 0.06f, 0.35f);
            mContBlue = SableLookBuilder.Surface("RefitBayContainerBlueMat.mat", Hex(0x2A5670), 0.30f, 0.35f, 0.9f, 0.50f, 0.12f, 0.50f);
            mContRed = SableLookBuilder.Surface("RefitBayContainerRedMat.mat", Hex(0x7A2E28), 0.30f, 0.35f, 0.9f, 0.50f, 0.12f, 0.50f);
            mContSteel = SableLookBuilder.Surface("RefitBayContainerSteelMat.mat", Hex(0x5C6874), 0.45f, 0.40f, 0.9f, 0.50f, 0.12f, 0.50f);
            mDistance = SableLookBuilder.Surface("RefitBayDistanceMat.mat", Hex(0x10151C), 0.10f, 0.20f, 0.25f, 0.40f, 0.10f, 0.30f);
            mRust = SableLookBuilder.Surface("RefitBayRustMat.mat", Hex(0x7A4A2A), 0.30f, 0.28f, 1.4f, 0.50f, 0.14f, 0.55f);
        }

        // ------------------------------------------------------------------ camera

        static Camera BuildCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 360f;
            go.transform.position = new Vector3(7f, 5.8f, 24.1f);
            go.transform.rotation = Quaternion.LookRotation(new Vector3(7f, 1.95f, 12.6f) - go.transform.position, Vector3.up);
            SableLookBuilder.AddGrade(cam, SableLookBuilder.Grade());
            return cam;
        }

        // ------------------------------------------------------------------ pilot

        static PilotRefs BuildPilot()
        {
            var rootGo = new GameObject("Pilot");
            rootGo.layer = Layers.Character;
            rootGo.transform.position = new Vector3(7f, 0.08f, 12.6f);
            rootGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            var cc = rootGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;
            cc.skinWidth = 0.03f;
            cc.minMoveDistance = 0f;
            cc.slopeLimit = 45f;

            var rig = Empty(rootGo.transform, "Rig", Vector3.zero).transform;
            var legL = Empty(rig, "Leg L", new Vector3(-0.115f, 0.94f, 0f)).transform;
            var legR = Empty(rig, "Leg R", new Vector3(0.115f, 0.94f, 0f)).transform;
            var armL = Empty(rig, "Arm L", new Vector3(-0.295f, 1.45f, 0f)).transform;
            var armR = Empty(rig, "Arm R", new Vector3(0.295f, 1.45f, 0f)).transform;
            armL.localRotation = Quaternion.Euler(0f, 0f, -4.0f);
            armR.localRotation = Quaternion.Euler(0f, 0f, 4.0f);

            // Legs (pivot at the hip, y 0.94; ground at local y -0.94).
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Transform leg = i == 0 ? legL : legR;
                BoxB(leg, "Thigh", mSuit, 0f, -0.49f, 0f, 0.165f, 0.42f, 0.19f);
                BoxB(leg, "Cargo Pocket", mSteel, s * 0.092f, -0.44f, 0.02f, 0.035f, 0.16f, 0.13f);
                BoxB(leg, "Knee Pad", mSteel, 0f, -0.51f, 0.10f, 0.15f, 0.12f, 0.055f);
                BoxB(leg, "Thigh Strap", mDark, 0f, -0.37f, 0f, 0.17f, 0.035f, 0.20f);
                BoxB(leg, "Shin", mSuit, 0f, -0.88f, 0f, 0.14f, 0.40f, 0.16f);
                BoxB(leg, "Shin Guard", mSteel, 0f, -0.82f, 0.085f, 0.10f, 0.26f, 0.03f);
                BoxB(leg, "Boot", mDark, 0f, -0.94f, 0.035f, 0.17f, 0.13f, 0.29f);
                BoxB(leg, "Boot Toe", mSteel, 0f, -0.94f, 0.165f, 0.165f, 0.085f, 0.09f);
                BoxB(leg, "Boot Sole", mDark, 0f, -0.955f, 0.04f, 0.18f, 0.03f, 0.30f);
            }

            // Arms (pivot at the shoulder, y 1.45).
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Transform arm = i == 0 ? armL : armR;
                Ball(arm, "Shoulder Ball", mVest, new Vector3(0f, -0.02f, 0f), 0.095f);
                BoxB(arm, "Upper Sleeve", mVest, 0f, -0.36f, 0f, 0.115f, 0.28f, 0.125f);
                BoxB(arm, "Sleeve Band", mWhite, 0f, -0.30f, 0f, 0.122f, 0.035f, 0.132f);
                BoxB(arm, "Lower Sleeve", mVest, 0f, -0.66f, 0f, 0.10f, 0.30f, 0.11f);
                BoxB(arm, "Cuff", mDark, 0f, -0.61f, 0f, 0.118f, 0.06f, 0.128f);
                BoxB(arm, "Elbow Pad", mDark, 0f, -0.47f, -0.055f, 0.10f, 0.11f, 0.045f);
                BoxB(arm, "Glove", mDark, 0f, -0.72f, 0f, 0.10f, 0.15f, 0.105f);
                if (s < 0f)
                {
                    BoxB(arm, "Wrist Tool", mSteel, 0f, -0.66f, 0.055f, 0.10f, 0.14f, 0.055f);
                    BoxB(arm, "Wrist Tool Glow", mCyan, 0f, -0.61f, 0.086f, 0.035f, 0.035f, 0.012f);
                }
                else
                {
                    BoxB(arm, "Shoulder Patch", mSteel, 0.02f, -0.13f, 0f, 0.085f, 0.16f, 0.16f);
                }
            }

            // Body (rig frame, feet at y 0).
            BoxB(rig, "Pelvis", mSuit, 0f, 0.87f, 0f, 0.29f, 0.20f, 0.20f);
            BoxB(rig, "Belt", mDark, 0f, 1.05f, 0f, 0.315f, 0.08f, 0.225f);
            BoxB(rig, "Buckle", mYellow, 0f, 1.068f, 0.118f, 0.055f, 0.045f, 0.02f);
            BoxB(rig, "Pouch L", mDark, -0.155f, 1.02f, 0.05f, 0.06f, 0.12f, 0.09f);
            BoxB(rig, "Pouch R", mDark, 0.155f, 1.02f, 0.05f, 0.06f, 0.12f, 0.09f);
            BoxB(rig, "Holster", mDark, 0.168f, 0.85f, 0.02f, 0.045f, 0.21f, 0.10f);
            BoxB(rig, "Wrench", mSteel, 0.17f, 0.86f, 0.065f, 0.035f, 0.15f, 0.03f);
            BoxB(rig, "Torso", mVest, 0f, 1.09f, 0f, 0.36f, 0.40f, 0.215f);
            BoxB(rig, "Chest Panel", mDark, 0f, 1.20f, 0.112f, 0.20f, 0.18f, 0.025f);
            BoxB(rig, "Status LED A", mCyan, -0.055f, 1.27f, 0.128f, 0.022f, 0.05f, 0.02f);
            BoxB(rig, "Status LED B", mRedGlow, 0f, 1.27f, 0.128f, 0.022f, 0.05f, 0.02f);
            BoxB(rig, "Status LED C", mAmber, 0.055f, 1.27f, 0.128f, 0.022f, 0.05f, 0.02f);
            BoxB(rig, "Reflective Band A", mWhite, 0f, 1.255f, 0f, 0.366f, 0.05f, 0.222f);
            BoxB(rig, "Reflective Band B", mWhite, 0f, 1.385f, 0f, 0.366f, 0.05f, 0.222f);
            BoxB(rig, "Chest Pocket", mSuit, 0.06f, 1.14f, 0.115f, 0.09f, 0.07f, 0.02f);
            BoxB(rig, "Strap L", mDark, -0.115f, 1.44f, 0f, 0.055f, 0.065f, 0.24f);
            BoxB(rig, "Strap R", mDark, 0.115f, 1.44f, 0f, 0.055f, 0.065f, 0.24f);
            BoxB(rig, "Collar", mDark, 0f, 1.47f, 0f, 0.435f, 0.07f, 0.33f);
            Cyl(rig, "Collar Ring", mVest, new Vector3(0f, 1.545f, 0.06f), 0.085f, 0.05f, 'y');
            BoxB(rig, "Collar Light", mAmber, 0f, 1.495f, 0.17f, 0.03f, 0.02f, 0.025f);
            Cyl(rig, "Neck Seal", mSteel, new Vector3(0f, 1.58f, 0f), 0.07f, 0.07f, 'y');
            BoxB(rig, "Oxygen Hose", mDark, 0f, 1.19f, -0.134f, 0.04f, 0.32f, 0.04f);
            BoxB(rig, "Backpack", mDark, 0f, 1.14f, -0.19f, 0.29f, 0.34f, 0.15f);
            Cyl(rig, "Back Tank", mYellow, new Vector3(0f, 1.50f, -0.19f), 0.06f, 0.20f, 'y');
            BoxB(rig, "Back Vent", mSteel, 0f, 1.22f, -0.27f, 0.20f, 0.08f, 0.02f);
            BoxB(rig, "Side Pouch", mSteel, -0.17f, 1.15f, -0.04f, 0.045f, 0.12f, 0.10f);

            // Helmet.
            BoxB(rig, "Helmet Shell", mWhite, 0f, 1.56f, 0.015f, 0.33f, 0.235f, 0.30f);
            BoxB(rig, "Helmet Crest", mYellow, 0f, 1.735f, 0.01f, 0.075f, 0.04f, 0.26f);
            BoxB(rig, "Helmet Brow", mYellow, 0f, 1.555f, 0.165f, 0.30f, 0.045f, 0.03f);
            BoxB(rig, "Visor Housing", mDark, 0f, 1.565f, 0.165f, 0.295f, 0.16f, 0.03f);
            BoxB(rig, "Visor Glass", mVisor, 0f, 1.595f, 0.185f, 0.275f, 0.08f, 0.02f);
            BoxB(rig, "Cheek Vent L", mSteel, -0.157f, 1.60f, 0.07f, 0.025f, 0.09f, 0.11f);
            BoxB(rig, "Cheek Vent R", mSteel, 0.157f, 1.60f, 0.07f, 0.025f, 0.09f, 0.11f);
            BoxB(rig, "Jaw Guard", mSteel, 0f, 1.48f, 0.115f, 0.20f, 0.07f, 0.06f);
            Cyl(rig, "Ear Pod L", mSteel, new Vector3(-0.175f, 1.66f, 0.02f), 0.055f, 0.065f, 'x');
            Cyl(rig, "Ear Pod R", mSteel, new Vector3(0.175f, 1.66f, 0.02f), 0.055f, 0.065f, 'x');
            Cyl(rig, "Ear Glow L", mCyan, new Vector3(-0.208f, 1.66f, 0.02f), 0.022f, 0.015f, 'x');
            Cyl(rig, "Ear Glow R", mCyan, new Vector3(0.208f, 1.66f, 0.02f), 0.022f, 0.015f, 'x');
            BoxB(rig, "Antenna", mDark, 0.13f, 1.79f, -0.05f, 0.014f, 0.19f, 0.014f);
            BoxB(rig, "Antenna Tip", mRedGlow, 0.13f, 1.98f, -0.05f, 0.024f, 0.04f, 0.024f);
            BoxB(rig, "Helmet Lamp", mAmber, 0.12f, 1.71f, 0.16f, 0.035f, 0.035f, 0.02f);

            return new PilotRefs { root = rootGo.transform, rig = rig, legL = legL, legR = legR, armL = armL, armR = armR };
        }

        // ------------------------------------------------------------------ bay mech

        static MechRefs BuildMech()
        {
            var rootGo = new GameObject("Bay Mech");
            rootGo.transform.position = new Vector3(4.6f, 0f, 14f);
            rootGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            var rig = Empty(rootGo.transform, "Mech Rig", Vector3.zero).transform;
            var legL = Empty(rig, "Mech Leg L", new Vector3(-0.86f, 2.75f, 0f)).transform;
            var legR = Empty(rig, "Mech Leg R", new Vector3(0.86f, 2.75f, 0f)).transform;
            BuildMechLeg(legL, -1f);
            BuildMechLeg(legR, 1f);
            BuildMechBody(rig);
            return new MechRefs { root = rootGo.transform, legL = legL, legR = legR };
        }

        // Imported Mech Forge GLB mech (MECH_VANGUARD_01) used as a display model.
        // Loaded from the imported GLB assets in Assets/MechForgeCheck/Models/.
        static void BuildImportedMech()
        {
            const string glbPath = "Assets/MechForgeCheck/Models/MECH_VANGUARD_01.glb";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
            if (prefab == null)
            {
                Debug.LogWarning("[RefitBay] Imported mech GLB not found at " + glbPath);
                return;
            }
            GameObject go = Object.Instantiate(prefab);
            go.name = "Imported Mech (GLB)";
            go.transform.SetPositionAndRotation(new Vector3(-4.6f, 0f, 14f), Quaternion.Euler(0f, 180f, 0f));
            // Mark as display only (no collider).
            foreach (var col in go.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);
        }

        // Leg local frame: hip pivot at (0, 0, 0); ground is local y -2.75.
        static void BuildMechLeg(Transform leg, float s)
        {
            Cyl(leg, "Hip Drum", mMetal, new Vector3(s * 0.12f, 0f, 0f), 0.30f, 0.50f, 'x');
            BoxB(leg, "Thigh", mFrame, 0f, -1.32f, -0.02f, 0.64f, 1.06f, 0.70f);
            BoxB(leg, "Thigh Plate", mWhite, 0f, -1.20f, 0.36f, 0.50f, 0.80f, 0.08f);
            BoxB(leg, "Thigh Vent", mDark, s * 0.34f, -1.05f, -0.05f, 0.06f, 0.45f, 0.36f);
            BoxB(leg, "Thigh Cable", mDark, s * 0.22f, -1.15f, -0.40f, 0.08f, 0.62f, 0.08f);
            Cyl(leg, "Knee Drum", mMetal, new Vector3(0f, -1.42f, 0.06f), 0.30f, 0.70f, 'x');
            BoxB(leg, "Knee Guard", mFrame, 0f, -1.66f, 0.38f, 0.62f, 0.48f, 0.26f);
            BoxB(leg, "Knee Hazard", mHazard, 0f, -1.70f, 0.52f, 0.54f, 0.14f, 0.04f);
            BoxB(leg, "Shin", mFrame, 0f, -2.42f, 0f, 0.74f, 1.04f, 0.80f);
            BoxB(leg, "Shin Plate", mWhite, 0f, -2.30f, 0.42f, 0.56f, 0.76f, 0.08f);
            BoxB(leg, "Shin Hazard", mHazard, 0f, -2.40f, 0f, 0.76f, 0.11f, 0.82f);
            for (int i = 0; i < 3; i++)
                BoxB(leg, "Shin Vent", mDark, 0f, -2.30f + i * 0.16f, -0.42f, 0.44f, 0.07f, 0.06f);
            BoxB(leg, "Calf Pack", mDark, 0f, -2.35f, -0.46f, 0.52f, 0.62f, 0.16f);
            BoxB(leg, "Calf Glow", mCyan, 0f, -1.95f, -0.55f, 0.30f, 0.04f, 0.02f);
            BoxB(leg, "Ankle", mMetal, 0f, -2.72f, 0.04f, 0.46f, 0.24f, 0.50f);
            BoxB(leg, "Foot Sole", mDark, 0f, -2.75f, 0.24f, 0.98f, 0.16f, 1.56f);
            BoxB(leg, "Foot Toe", mFrame, 0f, -2.60f, 0.86f, 0.88f, 0.30f, 0.46f);
            BoxB(leg, "Toe Cap", mHazard, 0f, -2.60f, 1.03f, 0.86f, 0.24f, 0.07f);
            BoxB(leg, "Instep", mFrame, 0f, -2.60f, 0.22f, 0.82f, 0.36f, 0.70f);
            BoxB(leg, "Heel", mDark, 0f, -2.60f, -0.42f, 0.70f, 0.26f, 0.36f);
        }

        static void BuildMechBody(Transform rig)
        {
            // Pelvis and belt.
            BoxB(rig, "Pelvis", mDark, 0f, 2.60f, -0.02f, 1.72f, 0.72f, 1.10f);
            BoxB(rig, "Pelvis Plate", mFrame, 0f, 2.68f, 0.52f, 1.10f, 0.56f, 0.14f);
            BoxB(rig, "Pelvis Hazard", mHazard, 0f, 3.26f, -0.02f, 1.80f, 0.16f, 1.16f);
            BoxB(rig, "Pelvis Clip L", mWhite, -0.72f, 2.74f, 0.50f, 0.26f, 0.42f, 0.16f);
            BoxB(rig, "Pelvis Clip R", mWhite, 0.72f, 2.74f, 0.50f, 0.26f, 0.42f, 0.16f);
            Cyl(rig, "Waist Joint", mMetal, new Vector3(0f, 3.42f, -0.04f), 0.62f, 0.36f, 'y');

            // Torso.
            BoxB(rig, "Torso", mFrame, 0f, 3.36f, -0.06f, 2.30f, 1.42f, 1.50f);
            BoxB(rig, "Chest Plate", mWhite, 0f, 3.50f, 0.70f, 1.80f, 0.86f, 0.18f);
            BoxB(rig, "Chest Hazard", mHazard, 0f, 4.37f, -0.06f, 2.34f, 0.16f, 1.54f);
            BoxB(rig, "Chest Vent L", mDark, -0.62f, 3.44f, 0.80f, 0.42f, 0.16f, 0.06f);
            BoxB(rig, "Chest Vent R", mDark, 0.62f, 3.44f, 0.80f, 0.42f, 0.16f, 0.06f);
            BoxB(rig, "Chest Lamp", mAmber, -0.72f, 4.16f, 0.80f, 0.16f, 0.08f, 0.04f);
            BoxB(rig, "Chest Lamp B", mRedGlow, 0.72f, 4.16f, 0.80f, 0.16f, 0.08f, 0.04f);
            for (int i = 0; i < 3; i++)
            {
                float y = 3.52f + i * 0.28f;
                BoxB(rig, "Torso Rib L", mDark, -1.17f, y, -0.10f, 0.08f, 0.14f, 1.10f);
                BoxB(rig, "Torso Rib R", mDark, 1.17f, y, -0.10f, 0.08f, 0.14f, 1.10f);
            }

            // Cockpit head module.
            BoxB(rig, "Cockpit Block", mDark, 0f, 4.60f, 0.22f, 0.98f, 0.68f, 1.00f);
            BoxB(rig, "Cockpit Visor Frame", mFrame, 0f, 4.74f, 0.72f, 0.78f, 0.40f, 0.10f);
            BoxB(rig, "Cockpit Visor", mVisor, 0f, 4.80f, 0.78f, 0.62f, 0.24f, 0.05f);
            BoxB(rig, "Cockpit Roof", mWhite, 0f, 5.28f, 0.14f, 0.86f, 0.14f, 0.92f);
            BoxB(rig, "Cockpit Hazard", mHazard, 0f, 5.42f, 0.14f, 0.90f, 0.10f, 0.96f);
            Cyl(rig, "Cockpit Antenna L", mMetal, new Vector3(-0.34f, 5.86f, -0.10f), 0.035f, 0.90f, 'y');
            Cyl(rig, "Cockpit Antenna R", mMetal, new Vector3(0.34f, 5.70f, -0.10f), 0.03f, 0.60f, 'y');
            BoxB(rig, "Antenna Beacon", mRedGlow, -0.34f, 6.30f, -0.10f, 0.08f, 0.08f, 0.08f);

            // Shoulder pads and arms.
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Cyl(rig, "Shoulder Mount", mMetal, new Vector3(s * 1.14f, 4.20f, -0.05f), 0.36f, 0.36f, 'x');
                BoxB(rig, "Shoulder Pad", mFrame, s * 1.50f, 4.02f, -0.04f, 1.10f, 0.98f, 1.52f);
                BoxB(rig, "Shoulder Top", mWhite, s * 1.50f, 4.98f, -0.04f, 0.94f, 0.20f, 1.30f);
                BoxB(rig, "Shoulder Hazard", mHazard, s * 1.50f, 4.02f, -0.04f, 1.12f, 0.18f, 1.55f);
                BoxB(rig, "Shoulder Trim", mDark, s * 1.50f, 4.42f, 0.74f, 0.70f, 0.34f, 0.06f);
                BoxB(rig, "Upper Arm", mDark, s * 1.56f, 2.94f, -0.04f, 0.56f, 1.06f, 0.62f);
                Cyl(rig, "Elbow", mMetal, new Vector3(s * 1.56f, 2.86f, -0.04f), 0.27f, 0.58f, 'x');
                BoxB(rig, "Forearm", mFrame, s * 1.56f, 1.82f, -0.04f, 0.64f, 1.02f, 0.72f);
                BoxB(rig, "Forearm Plate", mWhite, s * 1.56f, 1.96f, 0.34f, 0.46f, 0.72f, 0.08f);
                BoxB(rig, "Forearm Hazard", mHazard, s * 1.56f, 1.84f, -0.04f, 0.66f, 0.14f, 0.74f);
                Cyl(rig, "Wrist", mMetal, new Vector3(s * 1.56f, 1.80f, -0.04f), 0.22f, 0.36f, 'y');
                BoxB(rig, "Fist", mDark, s * 1.56f, 1.26f, -0.04f, 0.56f, 0.46f, 0.62f);
                BoxB(rig, "Knuckle", mFrame, s * 1.56f, 1.26f, 0.30f, 0.50f, 0.22f, 0.10f);
            }

            // Left arm tower shield (faces forward).
            BoxB(rig, "Tower Shield", mFrame, -1.62f, 1.05f, 0.62f, 1.05f, 2.20f, 0.20f);
            BoxB(rig, "Shield Plate", mWhite, -1.62f, 1.45f, 0.74f, 0.82f, 1.45f, 0.06f);
            BoxB(rig, "Shield Hazard", mHazard, -1.62f, 1.05f, 0.73f, 1.07f, 0.23f, 0.22f);
            BoxB(rig, "Shield Emblem", mCyan, -1.62f, 2.55f, 0.77f, 0.50f, 0.20f, 0.03f);
            BoxB(rig, "Shield Brace", mDark, -1.62f, 2.30f, 0.50f, 0.22f, 0.22f, 0.14f);

            // Backpack and power pack.
            BoxB(rig, "Backpack", mDark, 0f, 3.46f, -1.02f, 1.56f, 1.20f, 0.52f);
            BoxB(rig, "Backpack Hazard", mHazard, 0f, 4.05f, -1.02f, 1.60f, 0.14f, 0.56f);
            Cyl(rig, "Exhaust L", mMetal, new Vector3(-0.50f, 4.98f, -1.02f), 0.14f, 0.92f, 'y');
            Cyl(rig, "Exhaust R", mMetal, new Vector3(0.50f, 4.98f, -1.02f), 0.14f, 0.92f, 'y');
            BoxB(rig, "Exhaust Glow L", mCyan, -0.50f, 5.40f, -1.02f, 0.20f, 0.10f, 0.20f);
            BoxB(rig, "Exhaust Glow R", mCyan, 0.50f, 5.40f, -1.02f, 0.20f, 0.10f, 0.20f);
            Cyl(rig, "Power Drum L", mFrame, new Vector3(-0.42f, 3.92f, -1.34f), 0.30f, 0.72f, 'x');
            Cyl(rig, "Power Drum R", mFrame, new Vector3(0.42f, 3.92f, -1.34f), 0.30f, 0.72f, 'x');
            Cyl(rig, "Power Drum Glow L", mCyan, new Vector3(-0.42f, 3.92f, -1.64f), 0.10f, 0.06f, 'z');
            Cyl(rig, "Power Drum Glow R", mCyan, new Vector3(0.42f, 3.92f, -1.64f), 0.10f, 0.06f, 'z');

            // Right shoulder launcher pod.
            BoxB(rig, "Launcher Pod", mFrame, 0.86f, 5.05f, -0.62f, 0.78f, 0.86f, 1.20f);
            BoxB(rig, "Launcher Hazard", mHazard, 0.86f, 5.05f, -0.62f, 0.80f, 0.16f, 1.22f);
            BoxB(rig, "Launcher Cap", mWhite, 0.86f, 5.86f, -0.62f, 0.82f, 0.10f, 1.24f);
            for (int i = 0; i < 4; i++)
            {
                float lx = 0.60f + (i % 2) * 0.34f;
                float ly = 5.26f + (i / 2) * 0.30f;
                Cyl(rig, "Tube", mDark, new Vector3(lx, ly, -0.02f), 0.11f, 0.12f, 'z');
                Cyl(rig, "Tube Glow", mAmber, new Vector3(lx, ly, 0.045f), 0.055f, 0.03f, 'z');
            }

            // Left shoulder sensor mast.
            Cyl(rig, "Sensor Mast", mMetal, new Vector3(-1.42f, 5.56f, -0.20f), 0.05f, 0.86f, 'y');
            BoxB(rig, "Sensor Head", mDark, -1.42f, 5.96f, -0.20f, 0.30f, 0.18f, 0.34f);
            BoxB(rig, "Sensor Eye", mCyan, -1.42f, 6.00f, -0.03f, 0.16f, 0.08f, 0.04f);
        }

        // ------------------------------------------------------------------ ring robot

        static RingRefs BuildRingRobot()
        {
            var rootGo = new GameObject("Ring Robot");
            var root = rootGo.transform;
            const float cy = 8.35f, cz = 1.0f, R = 4.9f;
            int n = 40;
            float seg = 2f * Mathf.PI * R / n;
            for (int i = 0; i < n; i++)
            {
                float a = (i + 0.5f) / n * Mathf.PI * 2f;
                float x = Mathf.Cos(a) * R, z = cz + Mathf.Sin(a) * R;
                float yaw = -a * Mathf.Rad2Deg;
                BoxC(root, "Ring Track", mMetal, new Vector3(x, cy, z), new Vector3(0.34f, 0.30f, seg + 0.05f), yaw);
                BoxC(root, "Ring Guide", mCyan, new Vector3(x, cy + 0.19f, z), new Vector3(0.09f, 0.06f, seg - 0.14f), yaw);
            }
            // Roof beams and hangers.
            BoxC(root, "Roof Beam A", mDark, new Vector3(0f, cy + 1.14f, -3.9f), new Vector3(20.8f, 0.24f, 0.36f));
            BoxC(root, "Roof Beam B", mDark, new Vector3(0f, cy + 1.14f, 5.9f), new Vector3(20.8f, 0.24f, 0.36f));
            for (int i = 0; i < 4; i++)
            {
                float a = (45f + i * 90f) * Mathf.Deg2Rad;
                Cyl(root, "Hanger", mMetal, new Vector3(Mathf.Cos(a) * R, cy + 0.63f, cz + Mathf.Sin(a) * R), 0.05f, 0.96f, 'y');
            }
            // Track drive motors.
            for (int i = 0; i < 2; i++)
            {
                float a = (i == 0 ? 90f : 270f) * Mathf.Deg2Rad;
                float x = Mathf.Cos(a) * R, z = cz + Mathf.Sin(a) * R;
                BoxC(root, "Drive Motor", mMetal, new Vector3(x, cy + 0.44f, z), new Vector3(0.56f, 0.42f, 0.72f), 90f - a * Mathf.Rad2Deg);
                BoxC(root, "Drive Lamp", mAmber, new Vector3(x - Mathf.Sin(a) * 0.38f, cy + 0.44f, z + Mathf.Cos(a) * 0.38f), new Vector3(0.14f, 0.08f, 0.06f), 90f - a * Mathf.Rad2Deg);
            }

            // Trolley at the home angle. Local frame: +x = arm spread, +z = travel.
            float ha = 23f * Mathf.Deg2Rad;
            var trolley = Empty(root, "Ring Trolley", new Vector3(Mathf.Cos(ha) * R, cy, cz + Mathf.Sin(ha) * R)).transform;
            trolley.localRotation = Quaternion.Euler(0f, 90f - 23f, 0f);
            BoxB(trolley, "Trolley Body", mFrame, 0f, 0.30f, 0f, 1.06f, 0.44f, 0.92f);
            BoxB(trolley, "Trolley Roof", mDark, 0f, 0.74f, 0f, 0.86f, 0.14f, 0.72f);
            BoxB(trolley, "Trolley Hazard A", mHazard, 0f, 0.34f, 0.47f, 0.80f, 0.16f, 0.04f);
            BoxB(trolley, "Trolley Hazard B", mHazard, 0f, 0.34f, -0.47f, 0.80f, 0.16f, 0.04f);
            BoxB(trolley, "Trolley Screen", mCyan, 0f, 0.46f, 0.475f, 0.26f, 0.12f, 0.03f);
            Cyl(trolley, "Trolley Wheel L", mMetal, new Vector3(-0.38f, 0.17f, 0f), 0.13f, 0.12f, 'x');
            Cyl(trolley, "Trolley Wheel R", mMetal, new Vector3(0.38f, 0.17f, 0f), 0.13f, 0.12f, 'x');
            BoxB(trolley, "Clamp A", mDark, -0.54f, -0.02f, 0f, 0.10f, 0.20f, 0.52f);
            BoxB(trolley, "Clamp B", mDark, 0.54f, -0.02f, 0f, 0.10f, 0.20f, 0.52f);

            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -0.46f : 0.46f;
                BoxB(trolley, "Hanger Leg", mHazard, s, -0.05f, 0f, 0.22f, 0.36f, 0.30f);
                BoxB(trolley, "Upper Arm", mSteel, s, -1.85f, 0f, 0.20f, 1.60f, 0.22f);
                BoxB(trolley, "Arm Stripe", mHazard, s, -1.70f, 0.115f, 0.10f, 1.10f, 0.025f);
                Ball(trolley, "Elbow", mMetal, new Vector3(s, -1.95f, 0.18f), 0.19f);
                BoxB(trolley, "Forearm", mFrame, s, -3.15f, 0.26f, 0.16f, 1.20f, 0.18f);
                BoxB(trolley, "Forearm Strip", mCyan, s, -3.05f, 0.36f, 0.07f, 0.90f, 0.03f);
                Cyl(trolley, "Wrist", mMetal, new Vector3(s, -3.24f, 0.26f), 0.10f, 0.16f, 'y');
            }

            // Left arm: gripper.
            BoxB(trolley, "Claw Head", mDark, -0.46f, -3.50f, 0.26f, 0.36f, 0.26f, 0.30f);
            BoxB(trolley, "Claw Finger A", mSteel, -0.57f, -3.74f, 0.26f, 0.07f, 0.30f, 0.12f);
            BoxB(trolley, "Claw Finger B", mSteel, -0.35f, -3.74f, 0.26f, 0.07f, 0.30f, 0.12f);

            // Right arm: saw head with spinning disc.
            BoxB(trolley, "Saw Head", mDark, 0.46f, -3.48f, 0.26f, 0.42f, 0.26f, 0.34f);
            BoxB(trolley, "Saw Guard", mFrame, 0.46f, -3.42f, 0.30f, 0.54f, 0.12f, 0.48f);
            var saw = Cyl(trolley, "Saw Disc", mSteel, new Vector3(0.46f, -3.74f, 0.30f), 0.44f, 0.07f, 'z');
            Cyl(trolley, "Saw Hub", mMetal, new Vector3(0.46f, -3.74f, 0.30f), 0.10f, 0.10f, 'z');

            return new RingRefs { trolley = trolley, saw = saw.transform };
        }
    }
}

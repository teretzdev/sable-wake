// Ironhold ring scene builder (Dec 30, 2026).
// Scene: Assets/Scenes/IronholdRing.unity - the Mecha Depot ring level from WorldSmith map item 54
// and docs/reference/ironhold-3d-ring, built in code with the Sable-Wake look:
// 10 rooms (9 rect + 1 round bay hall), 8 doors, 1 hall and the entrance stairs, 18 Ironhold kit
// mechs, 10 zone lights, 12 camera presets and a first-person walk controller.
// Data: Assets/StreamingAssets/data/ironhold-ring.json (all numbers in world metres).
// Conventions (AGENTS.md): built by this editor script only; solid blocks use WorldBuild.Box/Cyl
// (mesh + collider in one call); visual dressing uses built-in primitives with no collider.
// Files: IronholdRingSceneBuilder.cs (this: materials, Build, rooms, corridors, exterior, mechs,
//        lights, cameras, walk), IronholdRingProps.cs (zone props), IronholdRingKit.cs (primitive
//        and text helpers), IronholdRingData.cs (JSON loader).
// Rebuild: Breachline/Build Ironhold Ring Scene.
// Check: Breachline/Run Ironhold Ring Self Test (Assets/Editor/IronholdRingSelfTest.cs).

using System.Collections.Generic;
using System.IO;
using Breachline.Garage;
using Breachline.Ironhold;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static partial class IronholdRingSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/IronholdRing.unity";

        // Scene materials (assets in Assets/Materials).
        static Material mWall, mFrame, mSteel, mDark, mDeck, mCrate, mCrateB, mConcrete, mRock, mHazard, mHazardRed,
            mWarm, mCool, mRed, mSignal, mRedPaint, mWhitePaint, mGlass, mAccent, mFloorCorr;
        static Material[] mFloorZ = new Material[11];
        static Material[] mTrimZ = new Material[11];

        [MenuItem("Breachline/Build Ironhold Ring Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Materials");
            AssetDatabase.Refresh();
            var L = IronholdRingData.Load();
            MakeMaterials(L);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Look: warm low sun, cool fill and rim, night fog, sky and grade from SableLookBuilder.
            Vector3 keyEuler = new Vector3(46f, -40f, 0f);
            SableLookBuilder.ApplyEnvironment(SableLookBuilder.Sky(keyEuler), 0.0075f);
            SableLookBuilder.KeyLight(keyEuler, 1.35f);
            SableLookBuilder.FillLight(new Vector3(28f, 150f, 0f), 0.26f);
            SableLookBuilder.RimLight(new Vector3(16f, 205f, 0f), 0.28f);

            var roomsRoot = Empty(null, "Rooms", Vector3.zero).transform;
            var corridors = Empty(null, "Corridors", Vector3.zero).transform;
            var mechsRoot = Empty(null, "Mechs", Vector3.zero).transform;
            var lightsRoot = Empty(null, "Lights", Vector3.zero).transform;
            var exterior = Empty(null, "Exterior", Vector3.zero).transform;

            foreach (var r in L.rooms) BuildRoom(roomsRoot, L, r);
            foreach (var c in L.connections)
            {
                if (c.kind == "stairs") BuildStairs(exterior, L, c);
                else BuildCorridor(corridors, L, c);
            }
            BuildExterior(exterior);
            int built = BuildMechs(mechsRoot, L);
            BuildLights(lightsRoot, L);
            BuildWalkAndCameras(L);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            int count = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;
            Debug.Log("[IronholdRing] IRONHOLD RING SCENE BUILT " + ScenePath + " objects=" + count + " rooms=" + L.rooms.Count
                + " connections=" + L.connections.Count + " mechs=" + built + "/" + L.mechs.Count + " cams=" + L.cams.Count);
        }

        static void MakeMaterials(IronholdRingData.Level L)
        {
            mWall = SableLookBuilder.Surface("IronholdRingWallMat.mat", Hex(0x39414B), 0.35f, 0.36f, 1.6f, 0.52f, 0.15f, 0.45f);
            mFrame = SableLookBuilder.Surface("IronholdRingFrameMat.mat", Hex(0x8E9AA5), 0.45f, 0.50f, 2.0f, 0.45f, 0.12f, 0.35f);
            mSteel = SableLookBuilder.Surface("IronholdRingSteelMat.mat", Hex(0x6E7A86), 0.65f, 0.52f, 2.5f, 0.45f, 0.12f, 0.40f);
            mDark = SableLookBuilder.Surface("IronholdRingDarkMat.mat", Hex(0x232A32), 0.40f, 0.36f, 2.0f, 0.50f, 0.14f, 0.40f);
            mDeck = SableLookBuilder.Surface("IronholdRingDeckMat.mat", Hex(0x4A535C), 0.40f, 0.40f, 2.0f, 0.50f, 0.14f, 0.45f);
            mCrate = SableLookBuilder.Surface("IronholdRingCrateMat.mat", Hex(0x7A4A2A), 0.25f, 0.28f, 1.2f, 0.55f, 0.18f, 0.55f);
            mCrateB = SableLookBuilder.Surface("IronholdRingCrateSteelMat.mat", Hex(0x55616C), 0.45f, 0.40f, 2.0f, 0.50f, 0.14f, 0.45f);
            mConcrete = SableLookBuilder.Surface("IronholdRingConcreteMat.mat", new Color(0.20f, 0.215f, 0.235f), 0.05f, 0.20f, 0.55f, 0.65f, 0.10f, 0.50f);
            mRock = SableLookBuilder.Surface("IronholdRingRockMat.mat", new Color(0.16f, 0.15f, 0.14f), 0.02f, 0.12f, 0.4f, 0.5f, 0.12f, 0.55f);
            mFloorCorr = SableLookBuilder.Surface("IronholdRingFloorCorridorMat.mat", Hex(0x262E37), 0.32f, 0.38f, 2.4f, 0.58f, 0.14f, 0.50f);
            mHazard = SableLookBuilder.Hazard("IronholdRingHazardMat.mat", SablePalette.SignalOrange, new Color(0.06f, 0.065f, 0.07f), SablePalette.HazardGlow * 2.0f, 1.4f);
            mHazardRed = SableLookBuilder.Hazard("IronholdRingHazardRedMat.mat", SablePalette.SignalRed, new Color(0.07f, 0.05f, 0.05f), SablePalette.SignalRed * 1.2f, 1.4f);
            mWarm = SableLookBuilder.Surface("IronholdRingLampWarmMat.mat", new Color(0.20f, 0.14f, 0.06f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.LampGlow * 2.4f);
            mCool = SableLookBuilder.Surface("IronholdRingLampCoolMat.mat", new Color(0.06f, 0.14f, 0.18f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.PracticalCool * 1.8f);
            mRed = SableLookBuilder.Surface("IronholdRingRedGlowMat.mat", new Color(0.25f, 0.05f, 0.03f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.SignalRed * 2.0f);
            mSignal = SableLookBuilder.Surface("IronholdRingSignalMat.mat", new Color(0.25f, 0.16f, 0.04f), 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, SablePalette.SignalAmber * 2.2f);
            mRedPaint = SableLookBuilder.Surface("IronholdRingRedPaintMat.mat", Hex(0x7E2F2F), 0.30f, 0.40f, 1.8f, 0.48f, 0.14f, 0.40f);
            mWhitePaint = SableLookBuilder.Surface("IronholdRingWhitePaintMat.mat", Hex(0xB9C0C5), 0.30f, 0.40f, 2.0f, 0.40f, 0.10f, 0.35f);
            mGlass = GlassMat();
            mAccent = mHazard;
            foreach (var r in L.rooms)
            {
                if (r.num < 1 || r.num > 10) continue;
                mFloorZ[r.num] = SableLookBuilder.Surface("IronholdRingFloorZ" + r.num + "Mat.mat", Color.Lerp(Hex(0x1C232B), r.color, 0.22f), 0.30f, 0.36f, 2.2f, 0.58f, 0.14f, 0.50f);
                Color baseC = new Color(r.color.r * 0.22f + 0.02f, r.color.g * 0.22f + 0.02f, r.color.b * 0.22f + 0.02f, 1f);
                mTrimZ[r.num] = SableLookBuilder.Surface("IronholdRingTrimZ" + r.num + "Mat.mat", baseC, 0.10f, 0.50f, 1f, 0.15f, 0.05f, 0.10f, r.color * 1.9f);
            }
        }

        // ------------------------------------------------------------------ rooms

        static void BuildRoom(Transform roomsRoot, IronholdRingData.Level L, IronholdRingData.RoomDef r)
        {
            var g = Empty(roomsRoot, "Zone " + r.num.ToString("00") + " " + r.id, Vector3.zero).transform;
            float T = L.wallThickness;
            if (r.shape == "circle")
            {
                float rw = r.radius;
                Ground(g, "Zone Floor " + r.id, new Vector3(r.cx, -0.1f, r.cz), new Vector3(2f * (rw + T) + 0.4f, 0.2f, 2f * (rw + T) + 0.4f), mFloorZ[r.num]);
                BuildRingWalls(g, L, r);
                int n = 32; float rr = rw - 0.9f; float seg = 2f * Mathf.PI * rr / n;
                for (int i = 0; i < n; i++)
                {
                    float a = (i + 0.5f) / n * 360f; float t = a * Mathf.Deg2Rad;
                    BoxC(g, "Zone Trim " + r.id, mTrimZ[r.num], new Vector3(r.cx + Mathf.Cos(t) * rr, 0.02f, r.cz + Mathf.Sin(t) * rr), new Vector3(0.16f, 0.04f, seg - 0.2f), -a);
                }
                float tz = 8f;
                float tl = 2f * Mathf.Sqrt(Mathf.Max(1f, rw * rw - tz * tz)) - 2.2f;
                for (int s = -1; s <= 1; s += 2)
                {
                    BoxC(g, "Zone Truss " + r.id, mFrame, new Vector3(r.cx, 5.82f, r.cz + s * tz), new Vector3(tl, 0.24f, 0.3f));
                    BoxC(g, "Zone Lamp " + r.id, mWarm, new Vector3(r.cx, 5.6f, r.cz + s * tz), new Vector3(3.2f, 0.12f, 0.42f));
                }
            }
            else
            {
                Ground(g, "Zone Floor " + r.id, new Vector3(r.cx, -0.1f, r.cz), new Vector3(2f * r.halfX + 2f * T + 0.4f, 0.2f, 2f * r.halfZ + 2f * T + 0.4f), mFloorZ[r.num]);
                BuildRectWalls(g, L, r);
                float ix = r.halfX - 0.8f, iz = r.halfZ - 0.8f;
                BoxC(g, "Zone Trim " + r.id + " N", mTrimZ[r.num], new Vector3(r.cx, 0.02f, r.cz + iz), new Vector3(2f * ix, 0.04f, 0.16f));
                BoxC(g, "Zone Trim " + r.id + " S", mTrimZ[r.num], new Vector3(r.cx, 0.02f, r.cz - iz), new Vector3(2f * ix, 0.04f, 0.16f));
                BoxC(g, "Zone Trim " + r.id + " E", mTrimZ[r.num], new Vector3(r.cx + ix, 0.02f, r.cz), new Vector3(0.16f, 0.04f, 2f * iz));
                BoxC(g, "Zone Trim " + r.id + " W", mTrimZ[r.num], new Vector3(r.cx - ix, 0.02f, r.cz), new Vector3(0.16f, 0.04f, 2f * iz));
                float tz = Mathf.Min(9f, r.halfZ * 0.55f);
                float tl = 2f * r.halfX - T - 0.8f;
                for (int s = -1; s <= 1; s += 2)
                {
                    BoxC(g, "Zone Truss " + r.id, mFrame, new Vector3(r.cx, 5.82f, r.cz + s * tz), new Vector3(tl, 0.24f, 0.3f));
                    BoxC(g, "Zone Lamp " + r.id, mWarm, new Vector3(r.cx, 5.6f, r.cz + s * tz), new Vector3(Mathf.Min(3.2f, tl * 0.4f), 0.12f, 0.42f));
                }
            }
            Color tc = Color.Lerp(r.color, Color.white, 0.35f); tc.a = 1f;
            Text3D(g, "Zone Sign " + r.id, r.num.ToString("00") + "  " + r.name, new Vector3(r.cx, 5.45f, r.cz), 0.8f, tc);
            BuildZoneProps(g, r);
        }

        static void BuildRectWalls(Transform g, IronholdRingData.Level L, IronholdRingData.RoomDef r)
        {
            float T = L.wallThickness;
            string[] sideNames = { "N", "S", "E", "W" };
            for (int s = 0; s < 4; s++)
            {
                bool alongX = s < 2;
                float side = s == 0 ? r.cz + r.halfZ : s == 1 ? r.cz - r.halfZ : s == 2 ? r.cx + r.halfX : r.cx - r.halfX;
                float a0 = alongX ? r.cx - r.halfX - T : r.cz - r.halfZ;
                float a1 = alongX ? r.cx + r.halfX + T : r.cz + r.halfZ;
                var gaps = new List<Vector2>();
                foreach (var c in L.connections)
                {
                    float near0 = alongX ? c.z0 : c.x0, near1 = alongX ? c.z1 : c.x1;
                    float span0 = alongX ? c.x0 : c.z0, span1 = alongX ? c.x1 : c.z1;
                    if (side < near0 - 0.02f || side > near1 + 0.02f) continue;
                    float g0 = Mathf.Max(span0, a0), g1 = Mathf.Min(span1, a1);
                    if (g1 - g0 > 0.6f) gaps.Add(new Vector2(g0, g1));
                }
                gaps.Sort((p, q) => p.x.CompareTo(q.x));
                float cur = a0;
                int seg = 0;
                foreach (var gap in gaps)
                {
                    float start = Mathf.Max(gap.x, cur);
                    if (start - cur > 0.05f) RectWallBlock(g, "Zone Wall " + r.id + " " + sideNames[s] + " " + seg, alongX, side, cur, start, 0f, L.wallHeight, mWall, T);
                    RectWallBlock(g, "Zone Header " + r.id + " " + sideNames[s] + " " + seg, alongX, side, start, gap.y, L.doorHeaderY, L.wallHeight, mFrame, T);
                    cur = Mathf.Max(cur, gap.y);
                    seg++;
                }
                if (a1 - cur > 0.05f) RectWallBlock(g, "Zone Wall " + r.id + " " + sideNames[s] + " " + seg, alongX, side, cur, a1, 0f, L.wallHeight, mWall, T);
            }
        }

        static void RectWallBlock(Transform g, string name, bool alongX, float side, float aStart, float aEnd, float y0, float y1, Material mat, float t)
        {
            float len = aEnd - aStart; float mid = (aEnd + aStart) * 0.5f; float yc = (y0 + y1) * 0.5f;
            if (alongX) Wall(g, name, new Vector3(mid, yc, side), new Vector3(len, y1 - y0, t), mat);
            else Wall(g, name, new Vector3(side, yc, mid), new Vector3(len, y1 - y0, t), mat, 0f);
        }

        // Round bay hall walls: 72 arc segments (5 degrees) with openings at the corridors that touch it.
        static void BuildRingWalls(Transform g, IronholdRingData.Level L, IronholdRingData.RoomDef r)
        {
            float T = L.wallThickness;
            float R = r.radius + T * 0.5f;
            var openAng = new List<float>();
            var openHalf = new List<float>();
            foreach (var c in L.connections)
            {
                float px = Mathf.Clamp(r.cx, c.x0, c.x1), pz = Mathf.Clamp(r.cz, c.z0, c.z1);
                float dx = px - r.cx, dz = pz - r.cz;
                float dist = Mathf.Sqrt(dx * dx + dz * dz);
                if (dist < 0.01f || dist > r.radius + 3f) continue;
                float w = Mathf.Min(c.x1 - c.x0, c.z1 - c.z0);
                openAng.Add(Mathf.Atan2(dz, dx) * Mathf.Rad2Deg);
                openHalf.Add(Mathf.Atan2(w * 0.5f + 0.25f, r.radius) * Mathf.Rad2Deg);
            }
            int segs = 72; float step = 360f / segs;
            float arcLen = 2f * R * Mathf.Sin(step * 0.5f * Mathf.Deg2Rad) + 0.06f;
            for (int i = 0; i < segs; i++)
            {
                float a = (i + 0.5f) * step;
                bool open = false;
                for (int k = 0; k < openAng.Count; k++)
                    if (Mathf.Abs(Mathf.DeltaAngle(a, openAng[k])) <= openHalf[k] + 1.5f) { open = true; break; }
                if (open) continue;
                float t = a * Mathf.Deg2Rad;
                Wall(g, "Zone Wall " + r.id + " Arc", new Vector3(r.cx + Mathf.Cos(t) * R, L.wallHeight * 0.5f, r.cz + Mathf.Sin(t) * R),
                    new Vector3(T, L.wallHeight, arcLen), mWall, -a);
            }
        }

        // ------------------------------------------------------------------ corridors

        static float WallPlaneX(IronholdRingData.RoomDef r, float z, float sign)
        {
            if (r.shape == "circle")
            {
                float dz = z - r.cz; float sq = r.radius * r.radius - dz * dz;
                return r.cx + sign * Mathf.Sqrt(Mathf.Max(0f, sq));
            }
            return r.cx + sign * r.halfX;
        }

        static float WallPlaneZ(IronholdRingData.RoomDef r, float x, float sign)
        {
            if (r.shape == "circle")
            {
                float dx = x - r.cx; float sq = r.radius * r.radius - dx * dx;
                return r.cz + sign * Mathf.Sqrt(Mathf.Max(0f, sq));
            }
            return r.cz + sign * r.halfZ;
        }

        static void BuildCorridor(Transform group, IronholdRingData.Level L, IronholdRingData.ConnDef c)
        {
            var g = Empty(group, "Corridor " + c.id, Vector3.zero).transform;
            var A = L.FindRoom(c.from); var B = L.FindRoom(c.to);
            if (A == null || B == null) { Debug.LogWarning("[IronholdRing] corridor room missing for " + c.id); return; }
            bool alongX = (c.x1 - c.x0) >= (c.z1 - c.z0);
            float w = alongX ? (c.z1 - c.z0) : (c.x1 - c.x0);
            float mid = alongX ? (c.z0 + c.z1) * 0.5f : (c.x0 + c.x1) * 0.5f;
            float pa, pb;
            if (alongX)
            {
                float sA = B.cx > A.cx ? 1f : -1f;
                pa = WallPlaneX(A, mid, sA); pb = WallPlaneX(B, mid, -sA);
            }
            else
            {
                float sA = B.cz > A.cz ? 1f : -1f;
                pa = WallPlaneZ(A, mid, sA); pb = WallPlaneZ(B, mid, -sA);
            }
            float start = Mathf.Min(pa, pb), end = Mathf.Max(pa, pb);
            if (end - start < 1f || end - start > 30f) Debug.LogWarning("[IronholdRing] corridor span odd for " + c.id + ": " + start + ".." + end);
            float len = end - start, midA = (start + end) * 0.5f;
            float Hc = L.doorHeaderY, Th = L.wallThickness;
            if (alongX) Ground(g, "Corridor Floor " + c.id, new Vector3(midA, -0.1f, mid), new Vector3(len + Th * 2f, 0.2f, w + Th * 2f), mFloorCorr);
            else Ground(g, "Corridor Floor " + c.id, new Vector3(mid, -0.1f, midA), new Vector3(w + Th * 2f, 0.2f, len + Th * 2f), mFloorCorr);
            for (int s = -1; s <= 1; s += 2)
            {
                float off = s * (w * 0.5f + Th * 0.5f);
                Vector3 centre, size;
                if (alongX) { centre = new Vector3(midA, Hc * 0.5f, mid + off); size = new Vector3(len + Th, Hc, Th); }
                else { centre = new Vector3(mid + off, Hc * 0.5f, midA); size = new Vector3(Th, Hc, len + Th); }
                Wall(g, "Corridor Jamb " + c.id + (s < 0 ? " L" : " R"), centre, size, mWall);
                float inner = off - s * (Th * 0.5f);
                Vector3 capC, capSize, trimC, trimSize;
                if (alongX)
                {
                    capC = new Vector3(midA, Hc + 0.06f, centre.z); capSize = new Vector3(len + Th + 0.1f, 0.12f, Th + 0.08f);
                    trimC = new Vector3(midA, 4.85f, mid + inner); trimSize = new Vector3(len - 0.2f, 0.14f, 0.05f);
                }
                else
                {
                    capC = new Vector3(centre.x, Hc + 0.06f, midA); capSize = new Vector3(Th + 0.08f, 0.12f, len + Th + 0.1f);
                    trimC = new Vector3(mid + inner, 4.85f, midA); trimSize = new Vector3(0.05f, 0.14f, len - 0.2f);
                }
                BoxC(g, "Corridor Cap " + c.id, mSteel, capC, capSize);
                Prim(PrimitiveType.Cube, g, "Corridor Trim " + c.id, trimC, trimSize, mAccent, Vector3.zero, false);
            }
            for (int e = 0; e < 2; e++)
            {
                float p = e == 0 ? start : end;
                Vector3 cpos, csize;
                if (alongX) { cpos = new Vector3(p, Hc + 0.25f, mid); csize = new Vector3(Th * 1.2f, 0.5f, w); }
                else { cpos = new Vector3(mid, Hc + 0.25f, p); csize = new Vector3(w, 0.5f, Th * 1.2f); }
                Wall(g, "Corridor Lintel " + c.id + (e == 0 ? " Start" : " End"), cpos, csize, mFrame);
            }
            Vector3 gpos = alongX ? new Vector3(midA, 0.012f, mid) : new Vector3(mid, 0.012f, midA);
            Vector3 gsize = alongX ? new Vector3(len - 0.6f, 0.024f, 0.14f) : new Vector3(0.14f, 0.024f, len - 0.6f);
            Prim(PrimitiveType.Cube, g, "Corridor Guide " + c.id, gpos, gsize, mAccent, Vector3.zero, false);
        }

        // Entrance stairs: 5 steps down from the pit floor (y 0) to the exterior ground (y -0.55).
        static void BuildStairs(Transform exterior, IronholdRingData.Level L, IronholdRingData.ConnDef c)
        {
            float T = L.wallThickness;
            var g = Empty(exterior, "Entrance Stairs", Vector3.zero).transform;
            float w = c.x1 - c.x0; float cx = (c.x0 + c.x1) * 0.5f;
            int steps = Mathf.Max(1, L.stairSteps);
            float drop = L.stairDrop / steps; float run = L.stairRun;
            float topZ = Mathf.Min(c.z0, c.z1); float dirZ = (c.z1 - c.z0) >= 0f ? 1f : -1f;
            float lenS = Mathf.Abs(c.z1 - c.z0);
            for (int i = 0; i < steps; i++)
            {
                float top = -(i + 1) * drop;
                float zc = topZ + dirZ * (i + 0.5f) * run;
                Ground(g, "Stair Step " + (i + 1), new Vector3(cx, top - 0.1f, zc), new Vector3(w, 0.2f, run + 0.02f), mConcrete);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                float x = cx + s * (w * 0.5f + T * 0.5f);
                Wall(g, "Stair Wall " + (s < 0 ? "L" : "R"), new Vector3(x, 2.4f, topZ + dirZ * (lenS * 0.5f + 0.25f)), new Vector3(T, 6.0f, lenS + 0.5f), mWall);
            }
        }

        // ------------------------------------------------------------------ exterior

        static void BuildExterior(Transform exterior)
        {
            var g = Empty(exterior, "Yard", Vector3.zero).transform;
            Ground(g, "Exterior Ground", new Vector3(0f, -0.65f, 46.5f), new Vector3(70f, 0.2f, 33f), mConcrete);
            Wall(g, "Exterior Wall W", new Vector3(-35f, 2.4f, 46.5f), new Vector3(0.6f, 6f, 33f), mWall);
            Wall(g, "Exterior Wall E", new Vector3(35f, 2.4f, 46.5f), new Vector3(0.6f, 6f, 33f), mWall);
            Wall(g, "Exterior Wall S", new Vector3(0f, 2.4f, 63f), new Vector3(70f, 6f, 0.6f), mWall);

            float[] rx = { -14f, -26f, 13f, 27f, -22f, 20f, -8f, 29f };
            float[] rz = { 39f, 44f, 42f, 41f, 55f, 57f, 58f, 52f };
            float[] rr = { 1.1f, 1.7f, 0.9f, 1.4f, 1.9f, 1.2f, 1.5f, 1.0f };
            for (int i = 0; i < rx.Length; i++)
            {
                float rr2 = rr[i];
                Prim(PrimitiveType.Sphere, g, "Rock " + i, new Vector3(rx[i], -0.55f + rr2 * 0.35f, rz[i]), new Vector3(rr2 * 2f, rr2 * 1.5f, rr2 * 2f), mRock, new Vector3(0f, i * 37f, 0f));
            }

            float[] mx = { -16f, 16f, -25f, 25f };
            float[] mz = { 36f, 36f, 50f, 50f };
            for (int i = 0; i < mx.Length; i++)
            {
                Drum(g, "Mast Pole " + i, new Vector3(mx[i], 2.95f, mz[i]), 0.14f, 7f, mSteel);
                BoxC(g, "Mast Head " + i, mCool, new Vector3(mx[i], 6.55f, mz[i]), new Vector3(0.9f, 0.18f, 0.45f));
                SableLookBuilder.PointLight(g, "Mast Light " + i, new Vector3(mx[i], 6.3f, mz[i]), SablePalette.PracticalCool, 1.1f, 16f);
            }
            CrateStack(g, "Exterior Crate A", -9f, 32.5f, 10f, 3);
            CrateStack(g, "Exterior Crate B", 10f, 33.5f, -12f, 4);
            Text3D(g, "Depot Sign", "IRONHOLD MECHANIC DEPOT", new Vector3(0f, 5.65f, 20f + 0.245f), 0.42f, new Color(1f, 0.86f, 0.55f, 1f), 180f);
        }

        // ------------------------------------------------------------------ mechs

        static int BuildMechs(Transform mechsRoot, IronholdRingData.Level L)
        {
            var kit = IronholdKit.EnsureLoaded();
            if (kit == null) { Debug.LogError("[IronholdRing] IronholdKit failed to load"); return 0; }
            var mats = new Dictionary<string, Material>();
            foreach (var kv in kit.MatColors)
            {
                string mn = kv.Key; Color c = kv.Value;
                Color em = Color.black;
                if (kit.EmissiveColors.TryGetValue(mn, out Color e)) em = e * (kit.emissionBoost > 0f ? kit.emissionBoost : 1.6f);
                mats[mn] = SableLookBuilder.Surface("IronholdRingMechMat_" + mn + ".mat", new Color(c.r, c.g, c.b, 1f), 0.45f, 0.50f, 2.4f, 0.45f, 0.12f, 0.35f, em);
            }
            int built = 0;
            foreach (var m in L.mechs)
            {
                var spec = kit.SpecByKey(m.spec);
                if (spec == null) { Debug.LogWarning("[IronholdRing] kit spec missing: " + m.spec + " (" + m.name + ")"); continue; }
                var go = kit.Build(spec, 1f, mechsRoot, m.name);
                if (go == null) { Debug.LogWarning("[IronholdRing] mech build failed: " + m.name); continue; }
                var mf = go.GetComponent<MeshFilter>();
                Bounds b = mf.sharedMesh.bounds;
                float s = b.size.y > 0.01f ? m.height / b.size.y : 1f;
                go.transform.localScale = Vector3.one * s;
                go.transform.localRotation = Quaternion.Euler(0f, m.yaw, 0f);
                go.transform.localPosition = new Vector3(m.x, m.baseY - b.min.y * s, m.z);
                var mr = go.GetComponent<MeshRenderer>();
                var sm = mr.sharedMaterials;
                for (int i = 0; i < sm.Length; i++)
                {
                    if (sm[i] == null || !sm[i].name.StartsWith("Ironhold_")) continue;
                    string mn = sm[i].name.Substring("Ironhold_".Length);
                    if (mats.TryGetValue(mn, out var own)) sm[i] = own;
                    else Debug.LogWarning("[IronholdRing] no material for kit mat " + mn);
                }
                mr.sharedMaterials = sm;
                bool gallery = m.name.Contains("(GALLERY)");
                if (m.baseY > 0.05f)
                {
                    float dw = gallery ? 4.4f : 3.4f, dd = gallery ? 4.6f : 3.4f;
                    Ground(mechsRoot, "Mech Deck " + m.name, new Vector3(m.x, m.baseY * 0.5f, m.z), new Vector3(dw, m.baseY, dd), mDeck);
                }
                if (gallery)
                {
                    float ch = m.height + 0.9f;
                    Prim(PrimitiveType.Cube, mechsRoot, "Display Case " + m.name, new Vector3(m.x, m.baseY + ch * 0.5f, m.z), new Vector3(4.3f, ch, 4.5f), mGlass, Vector3.zero, false);
                    for (int k = 0; k < 4; k++)
                    {
                        float px = m.x + (k % 2 == 0 ? -2.15f : 2.15f), pz = m.z + (k < 2 ? -2.25f : 2.25f);
                        BoxB(mechsRoot, "Case Post " + m.name, mFrame, px, m.baseY, pz, 0.14f, ch, 0.14f);
                    }
                    BoxB(mechsRoot, "Case Top " + m.name, mFrame, m.x, m.baseY + ch, m.z, 4.44f, 0.16f, 4.64f);
                }
                float labelY = gallery ? m.baseY + m.height + 1.25f : m.baseY + m.height + 0.5f;
                Text3D(mechsRoot, "Nameplate " + m.name, m.name, new Vector3(m.x, labelY, m.z), 0.42f, new Color(1f, 0.93f, 0.78f, 1f));
                built++;
            }
            return built;
        }

        // ------------------------------------------------------------------ lights

        static void BuildLights(Transform lightsRoot, IronholdRingData.Level L)
        {
            foreach (var li in L.lights)
                SableLookBuilder.PointLight(lightsRoot, "Zone Light " + li.zone, new Vector3(li.x, li.y, li.z), li.color, 2.4f * li.weight, 32f);
            foreach (var r in L.rooms)
            {
                float fx = Mathf.Min(12.5f, r.halfX * 0.55f), fz = Mathf.Min(11f, r.halfZ * 0.55f);
                Color fill = Color.Lerp(r.color, SablePalette.PracticalCool, 0.5f); fill.a = 1f;
                SableLookBuilder.PointLight(lightsRoot, "Fill " + r.id + " A", new Vector3(r.cx + fx, 4.4f, r.cz + fz), fill, 1.0f, 20f);
                SableLookBuilder.PointLight(lightsRoot, "Fill " + r.id + " B", new Vector3(r.cx - fx, 4.4f, r.cz - fz), fill, 1.0f, 20f);
            }
        }

        // ------------------------------------------------------------------ walk and cameras

        static void BuildWalkAndCameras(IronholdRingData.Level L)
        {
            var rootGo = new GameObject("Ring Walk");
            rootGo.layer = Layers.Character;
            rootGo.transform.position = new Vector3(L.spawn.x, L.spawn.y + 0.05f, L.spawn.z);
            rootGo.transform.rotation = Quaternion.Euler(0f, L.spawn.yaw, 0f);
            var cc = rootGo.AddComponent<CharacterController>();
            cc.height = L.walk.height; cc.radius = L.walk.radius; cc.center = new Vector3(0f, L.walk.height * 0.5f, 0f);
            cc.stepOffset = 0.25f; cc.skinWidth = 0.04f; cc.slopeLimit = 45f; cc.minMoveDistance = 0f;

            var grade = SableLookBuilder.Grade();
            var camGo = new GameObject("Walk Camera");
            camGo.transform.SetParent(rootGo.transform, false);
            camGo.transform.localPosition = new Vector3(0f, L.walk.eye, 0f);
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 72f; cam.nearClipPlane = 0.08f; cam.farClipPlane = 600f;
            camGo.AddComponent<AudioListener>();
            SableLookBuilder.AddGrade(cam, grade);

            var preGo = new GameObject("Preset Camera");
            var pre = preGo.AddComponent<Camera>();
            pre.fieldOfView = 40f; pre.nearClipPlane = 0.3f; pre.farClipPlane = 900f;
            SableLookBuilder.AddGrade(pre, grade);
            if (L.cams.Count > 0)
            {
                var c0 = L.cams[0];
                preGo.transform.position = new Vector3(c0.x, c0.y, c0.z);
                Vector3 d = new Vector3(c0.lx - c0.x, c0.ly - c0.y, c0.lz - c0.z);
                if (d.sqrMagnitude > 0.001f) preGo.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
                pre.fieldOfView = c0.fov;
            }
            pre.enabled = false;

            var walk = rootGo.AddComponent<IronholdRingWalk>();
            walk.walkSpeed = L.walk.speed; walk.runSpeed = L.walk.runSpeed; walk.eyeHeight = L.walk.eye;
            walk.walkCamera = cam; walk.presetCamera = pre;
            int nc = L.cams.Count;
            walk.presetPos = new Vector3[nc]; walk.presetLook = new Vector3[nc]; walk.presetFov = new float[nc]; walk.presetLabels = new string[nc];
            for (int i = 0; i < nc; i++)
            {
                var c = L.cams[i];
                walk.presetPos[i] = new Vector3(c.x, c.y, c.z);
                walk.presetLook[i] = new Vector3(c.lx, c.ly, c.lz);
                walk.presetFov[i] = c.fov;
                walk.presetLabels[i] = c.label;
            }
            int nr = L.rooms.Count;
            walk.zoneNames = new string[nr]; walk.zonePoints = new Vector3[nr]; walk.zoneReach = new float[nr];
            for (int i = 0; i < nr; i++)
            {
                var r = L.rooms[i];
                walk.zoneNames[i] = r.name;
                walk.zonePoints[i] = new Vector3(r.cx, 0f, r.cz);
                walk.zoneReach[i] = r.shape == "circle" ? r.radius : Mathf.Sqrt(r.halfX * r.halfX + r.halfZ * r.halfZ);
            }
        }
    }
}

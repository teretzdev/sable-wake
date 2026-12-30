// Zone props for the Ironhold ring scene builder. Layout follows the ring reference
// (docs/reference/ironhold-3d-ring/build-ring3d.mjs): crate stacks, shelves, benches, consoles,
// kiosks, gantry cranes, target dummies, weapon racks, vault cage, loader arm, belt ring,
// red arena blast doors and practice lane stripes. Large props use WorldBuild solids (Wall or
// Ground layer); small dressing uses primitives with no collider.
// Part of Breachline.EditorTools.IronholdRingSceneBuilder.

using UnityEngine;

namespace Breachline.EditorTools
{
    public static partial class IronholdRingSceneBuilder
    {
        // World position from a local offset (lx along local x, lz along local z) turned by yaw.
        static Vector3 At(float x, float z, float yaw, float lx, float lz)
        {
            float r = yaw * Mathf.Deg2Rad;
            return new Vector3(x + lx * Mathf.Cos(r) + lz * Mathf.Sin(r), 0f, z - lx * Mathf.Sin(r) + lz * Mathf.Cos(r));
        }

        static void PlaceCrate(Transform p, string name, float x, float z, float yaw, float lx, float lz, float yBase, float w, float h, float d, Material mat)
        {
            Vector3 c = At(x, z, yaw, lx, lz);
            Wall(p, name, new Vector3(c.x, yBase + h * 0.5f, c.z), new Vector3(w, h, d), mat, yaw);
            BoxB(p, name + " Band", mSteel, c.x, yBase + h * 0.72f, c.z, w + 0.03f, 0.09f, d + 0.03f, yaw);
        }

        // Crate stack: solid crates on the Wall layer, two or three layers.
        static void CrateStack(Transform p, string name, float x, float z, float yaw, int seed)
        {
            bool even = seed % 2 == 0;
            PlaceCrate(p, name + " A", x, z, yaw, 0f, 0f, 0f, 1.5f, 1.3f, 1.5f, even ? mCrate : mCrateB);
            PlaceCrate(p, name + " B", x, z, yaw, 1.65f, 0.15f, 0f, 1.15f, 1.05f, 1.15f, even ? mCrateB : mCrate);
            PlaceCrate(p, name + " C", x, z, yaw, 0.45f, 0.10f, 1.3f, 1.05f, 0.9f, 0.95f, mCrateB);
            if (even) PlaceCrate(p, name + " D", x, z, yaw, 1.65f, 0.15f, 1.05f, 0.8f, 0.75f, 0.8f, mCrate);
        }

        // Shelf unit: solid frame with boards and stock boxes on the front (+z face).
        static void Shelf(Transform p, string name, float x, float z, float yaw)
        {
            Wall(p, name, new Vector3(x, 1.2f, z), new Vector3(3.2f, 2.4f, 0.7f), mFrame, yaw);
            for (int i = 0; i < 3; i++)
            {
                Vector3 c = At(x, z, yaw, 0f, 0.38f);
                BoxC(p, name + " Board " + i, mSteel, new Vector3(c.x, 0.55f + i * 0.65f, c.z), new Vector3(3.0f, 0.07f, 0.06f), yaw);
                Vector3 s = At(x, z, yaw, -1.0f + i * 1.0f, 0.36f);
                BoxC(p, name + " Stock " + i, i == 1 ? mCrateB : mCrate, new Vector3(s.x, 0.30f + (i % 2) * 0.65f + 0.31f, s.z), new Vector3(0.72f, 0.62f, 0.26f), yaw);
            }
            BoxC(p, name + " Top", mSignal, new Vector3(x, 2.43f, z), new Vector3(3.22f, 0.06f, 0.72f), yaw);
        }

        static void Bench(Transform p, string name, float x, float z, float yaw, float w = 2.8f)
        {
            Wall(p, name, new Vector3(x, 0.45f, z), new Vector3(w, 0.9f, 0.8f), mDeck, yaw);
            BoxC(p, name + " Top", mSteel, new Vector3(x, 0.94f, z), new Vector3(w + 0.12f, 0.06f, 0.9f), yaw);
            Vector3 c = At(x, z, yaw, w * 0.28f, 0f);
            BoxB(p, name + " Vice", mHazard, c.x, 0.97f, c.z, 0.28f, 0.22f, 0.22f, yaw);
        }

        static void Console(Transform p, string name, float x, float z, float yaw, Material accent)
        {
            Wall(p, name, new Vector3(x, 0.5f, z), new Vector3(1.7f, 1.0f, 0.65f), mDark, yaw);
            Vector3 c = At(x, z, yaw, 0f, 0.22f);
            Prim(PrimitiveType.Cube, p, name + " Screen", new Vector3(c.x, 1.26f, c.z), new Vector3(1.5f, 0.55f, 0.1f), accent, new Vector3(-24f, yaw, 0f), false);
            Vector3 s = At(x, z, yaw, 0f, 0.34f);
            BoxC(p, name + " Strip", mSteel, new Vector3(s.x, 0.92f, s.z), new Vector3(1.6f, 0.05f, 0.03f), yaw);
        }

        static void Kiosk(Transform p, string name, float x, float z, float yaw, Material accent)
        {
            Wall(p, name, new Vector3(x, 1.1f, z), new Vector3(1.3f, 2.2f, 0.6f), mDark, yaw);
            Vector3 c = At(x, z, yaw, 0f, 0.32f);
            BoxC(p, name + " Screen", accent, new Vector3(c.x, 1.55f, c.z), new Vector3(0.95f, 0.6f, 0.04f), yaw);
            BoxC(p, name + " Cap", mFrame, new Vector3(x, 2.24f, z), new Vector3(1.4f, 0.1f, 0.7f), yaw);
        }

        // Red arena blast door panel on a wall face (decorative, sits on the wall).
        static void BlastDoor(Transform p, string name, float x, float z, float yaw, float w, float h)
        {
            BoxC(p, name, mRedPaint, new Vector3(x, h * 0.5f, z), new Vector3(w, h, 0.3f), yaw);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 r = At(x, z, yaw, s * w * 0.3f, 0.17f);
                BoxC(p, name + " Rib", mDark, new Vector3(r.x, h * 0.55f, r.z), new Vector3(0.34f, h * 0.85f, 0.08f), yaw);
            }
            Vector3 hz = At(x, z, yaw, 0f, 0.18f);
            BoxC(p, name + " Hazard", mHazardRed, new Vector3(hz.x, 0.38f, hz.z), new Vector3(w + 0.1f, 0.7f, 0.08f), yaw);
            Vector3 tp = At(x, z, yaw, 0f, 0.17f);
            BoxC(p, name + " Header", mFrame, new Vector3(tp.x, h + 0.18f, tp.z), new Vector3(w + 0.5f, 0.36f, 0.42f), yaw);
            BoxC(p, name + " Light", mRed, new Vector3(tp.x, h * 0.82f, tp.z), new Vector3(w * 0.5f, 0.12f, 0.08f), yaw);
        }

        // Target dummy: decorative, no collider.
        static void Dummy(Transform p, string name, float x, float z, float yaw)
        {
            BoxB(p, name + " Base", mDark, x, 0.01f, z, 0.7f, 0.12f, 0.7f, yaw);
            Cyl(p, name + " Post", mSteel, new Vector3(x, 0.76f, z), 0.07f, 1.4f, 'y');
            BoxB(p, name + " Torso", mCrateB, x, 0.95f, z, 0.72f, 0.95f, 0.32f, yaw);
            Ball(p, name + " Head", mSteel, new Vector3(x, 2.1f, z), 0.2f);
            Vector3 f = At(x, z, yaw, 0f, 0.18f);
            BoxC(p, name + " Plate", mHazardRed, new Vector3(f.x, 1.42f, f.z), new Vector3(0.5f, 0.5f, 0.06f), yaw);
        }

        static void WeaponRack(Transform p, string name, float x, float z, float yaw)
        {
            Wall(p, name, new Vector3(x, 1.1f, z), new Vector3(2.8f, 2.2f, 0.45f), mDark, yaw);
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = At(x, z, yaw, -0.96f + i * 0.64f, 0.27f);
                BoxC(p, name + " Rifle " + i, mSteel, new Vector3(a.x, 1.25f, a.z), new Vector3(0.16f, 1.15f, 0.1f), yaw);
                BoxC(p, name + " Grip " + i, mFrame, new Vector3(a.x, 0.95f, a.z), new Vector3(0.3f, 0.12f, 0.14f), yaw);
            }
            BoxC(p, name + " Trim", mSignal, new Vector3(x, 2.22f, z), new Vector3(2.85f, 0.06f, 0.5f), yaw);
        }

        // Vault cage: solid dark walls, bars, vault door and red glow on the front (west) face.
        static void VaultCage(Transform p, string name, float cx, float cz, float w, float d)
        {
            float h = 4.2f;
            Wall(p, name + " Wall E", new Vector3(cx + w * 0.5f, h * 0.5f, cz), new Vector3(0.3f, h, d), mDark);
            Wall(p, name + " Wall N", new Vector3(cx, h * 0.5f, cz + d * 0.5f), new Vector3(w, h, 0.3f), mDark);
            Wall(p, name + " Wall S", new Vector3(cx, h * 0.5f, cz - d * 0.5f), new Vector3(w, h, 0.3f), mDark);
            Wall(p, name + " Front", new Vector3(cx - w * 0.5f, h * 0.5f, cz), new Vector3(0.22f, h, d), mFrame);
            int bars = 16;
            for (int i = 0; i <= bars; i++)
            {
                float bz = cz - d * 0.5f + i * (d / bars);
                if (Mathf.Abs(bz - cz) < 1.35f) continue;
                Cyl(p, name + " Bar " + i, mSteel, new Vector3(cx - w * 0.5f - 0.14f, h * 0.5f, bz), 0.05f, h, 'y');
            }
            BoxC(p, name + " Vault Door", mDark, new Vector3(cx - w * 0.5f - 0.17f, 1.7f, cz), new Vector3(0.14f, 3.2f, 2.4f));
            BoxC(p, name + " Vault Glow", mRed, new Vector3(cx - w * 0.5f - 0.25f, 3.0f, cz), new Vector3(0.05f, 0.14f, 1.7f));
            BoxC(p, name + " Vault Wheel", mSteel, new Vector3(cx - w * 0.5f - 0.25f, 1.7f, cz), new Vector3(0.07f, 0.9f, 0.9f));
            BoxC(p, name + " Frame Top", mSignal, new Vector3(cx - w * 0.5f - 0.14f, h - 0.16f, cz), new Vector3(0.1f, 0.12f, d * 0.8f));
        }

        // Loader arm: solid base, decorative arm above.
        static void LoaderArm(Transform p, string name, float x, float z, float yaw)
        {
            Wall(p, name + " Base", new Vector3(x, 0.3f, z), new Vector3(1.5f, 0.6f, 1.5f), mDark, yaw);
            Cyl(p, name + " Turret", mFrame, new Vector3(x, 0.85f, z), 0.45f, 0.5f, 'y');
            Vector3 a = At(x, z, yaw, 0f, 0.5f);
            Prim(PrimitiveType.Cube, p, name + " Arm 1", new Vector3(a.x, 2.0f, a.z), new Vector3(0.34f, 2.4f, 0.38f), mHazard, new Vector3(24f, yaw, 0f));
            Vector3 b = At(x, z, yaw, 0f, 2.3f);
            Prim(PrimitiveType.Cube, p, name + " Arm 2", new Vector3(b.x, 2.9f, b.z), new Vector3(0.28f, 2.0f, 0.32f), mSteel, new Vector3(-38f, yaw, 0f));
            Vector3 c = At(x, z, yaw, 0f, 3.15f);
            BoxC(p, name + " Clamp", mHazard, new Vector3(c.x, 2.15f, c.z), new Vector3(0.7f, 0.55f, 0.6f), yaw);
        }

        // Gantry crane across a hall: two solid legs, top beam along z, trolley, cable and hook.
        static void GantryCrane(Transform p, string name, float x, float z, float span, Material accent)
        {
            float half = span * 0.5f;
            Wall(p, name + " Leg A", new Vector3(x, 2.75f, z - half), new Vector3(0.65f, 5.5f, 0.65f), mFrame);
            Wall(p, name + " Leg B", new Vector3(x, 2.75f, z + half), new Vector3(0.65f, 5.5f, 0.65f), mFrame);
            BoxB(p, name + " Foot A", mHazard, x, 0f, z - half, 1.1f, 0.25f, 1.1f);
            BoxB(p, name + " Foot B", mHazard, x, 0f, z + half, 1.1f, 0.25f, 1.1f);
            BoxC(p, name + " Beam", mSteel, new Vector3(x, 5.52f, z), new Vector3(0.5f, 0.55f, span + 0.8f));
            BoxC(p, name + " Beam Trim", accent, new Vector3(x, 5.83f, z), new Vector3(0.16f, 0.06f, span + 0.4f));
            BoxC(p, name + " Trolley", mHazard, new Vector3(x, 5.05f, z + 2.5f), new Vector3(0.9f, 0.45f, 0.9f));
            Cyl(p, name + " Cable", mDark, new Vector3(x, 4.25f, z + 2.5f), 0.04f, 1.3f, 'y');
            BoxC(p, name + " Hook", mFrame, new Vector3(x, 3.5f, z + 2.5f), new Vector3(0.55f, 0.42f, 0.3f));
            BoxC(p, name + " Hook Glow", mWarm, new Vector3(x, 3.5f, z + 2.33f), new Vector3(0.2f, 0.12f, 0.05f));
        }

        // Belt transport ring: flat decorative segments round the bay hall.
        static void BeltRing(Transform p, string name, Vector3 c, float radius)
        {
            int n = 32;
            float seg = 2f * Mathf.PI * radius / n;
            for (int i = 0; i < n; i++)
            {
                float a = (i + 0.5f) / n * 360f;
                float t = a * Mathf.Deg2Rad;
                var pos = new Vector3(c.x + Mathf.Cos(t) * radius, 0.07f, c.z + Mathf.Sin(t) * radius);
                BoxC(p, name + " Belt", i % 4 == 0 ? mHazard : mDark, pos, new Vector3(1.0f, 0.14f, seg + 0.05f), -a);
                if (i % 4 == 0)
                {
                    var lp = new Vector3(c.x + Mathf.Cos(t) * (radius + 0.72f), 0.15f, c.z + Mathf.Sin(t) * (radius + 0.72f));
                    BoxC(p, name + " Guide", mCool, lp, new Vector3(0.16f, 0.08f, 0.55f), -a);
                }
            }
        }

        // Flat hazard strips round a square pad on the floor.
        static void PadStrips(Transform p, string name, float x, float z, float size, Material mat)
        {
            float h = size * 0.5f;
            BoxC(p, name + " N", mat, new Vector3(x, 0.03f, z + h), new Vector3(size + 0.24f, 0.05f, 0.24f));
            BoxC(p, name + " S", mat, new Vector3(x, 0.03f, z - h), new Vector3(size + 0.24f, 0.05f, 0.24f));
            BoxC(p, name + " E", mat, new Vector3(x + h, 0.03f, z), new Vector3(0.24f, 0.05f, size + 0.24f));
            BoxC(p, name + " W", mat, new Vector3(x - h, 0.03f, z), new Vector3(0.24f, 0.05f, size + 0.24f));
        }

        // Zone prop layout by room id.
        static void BuildZoneProps(Transform g, IronholdRingData.RoomDef r)
        {
            Material acc = mTrimZ[r.num];
            switch (r.id)
            {
                case "pit":
                    CrateStack(g, "Pit Crate A", -16f, -14f, 8f, 1);
                    CrateStack(g, "Pit Crate B", 16f, -14.5f, -10f, 2);
                    CrateStack(g, "Pit Crate C", -16.2f, 14.5f, 18f, 3);
                    CrateStack(g, "Pit Crate D", 16f, 14.2f, -6f, 4);
                    Console(g, "Pit Console A", -11f, 18.6f, 180f, acc);
                    Console(g, "Pit Console B", 11f, 18.6f, 180f, acc);
                    Kiosk(g, "Pit Kiosk A", -8f, 16.6f, 180f, acc);
                    Kiosk(g, "Pit Kiosk B", 8f, 16.6f, 180f, acc);
                    PadStrips(g, "Pit Pad Champion", -6.4f, 0.4f, 6.2f, mHazard);
                    PadStrips(g, "Pit Pad Challenger", 6.4f, -0.4f, 6.2f, mHazard);
                    break;

                case "ring":
                    BeltRing(g, "Bay Belt", new Vector3(2.5f, 0f, -47.5f), 11.8f);
                    for (int i = 0; i < 5; i++)
                    {
                        float a = new float[] { 0f, 45f, 135f, 225f, 315f }[i];
                        float t = a * Mathf.Deg2Rad;
                        Vector3 pos = new Vector3(2.5f + Mathf.Cos(t) * 12.2f, 0.03f, -47.5f + Mathf.Sin(t) * 12.2f);
                        BoxC(g, "Bay Marker " + i, mHazard, pos, new Vector3(9.6f, 0.05f, 0.32f), -a);
                    }
                    float[] ca = { 70f, 110f, 250f, 290f };
                    for (int i = 0; i < ca.Length; i++)
                    {
                        float t = ca[i] * Mathf.Deg2Rad;
                        CrateStack(g, "Ring Crate " + i, 2.5f + Mathf.Cos(t) * 19.6f, -47.5f + Mathf.Sin(t) * 19.6f, -ca[i], 10 + i);
                    }
                    break;

                case "arena":
                    BlastDoor(g, "Arena Door N1", 35f, 14.7f, 0f, 8f, 5.0f);
                    BlastDoor(g, "Arena Door N2", 60f, 14.7f, 0f, 8f, 5.0f);
                    BlastDoor(g, "Arena Door S1", 35f, -14.7f, 0f, 8f, 5.0f);
                    BlastDoor(g, "Arena Door S2", 60f, -14.7f, 0f, 8f, 5.0f);
                    CrateStack(g, "Arena Crate A", 40f, -9f, 12f, 5);
                    CrateStack(g, "Arena Crate B", 55f, 9f, -8f, 6);
                    CrateStack(g, "Arena Crate C", 40f, 9.5f, 20f, 7);
                    CrateStack(g, "Arena Crate D", 55.5f, -9.5f, -14f, 8);
                    Console(g, "Arena Console A", 47.5f, 13.4f, 180f, acc);
                    Console(g, "Arena Console B", 47.5f, -13.4f, 0f, acc);
                    break;

                case "gallery":
                    Bench(g, "Gallery Bench A", -44f, 6.2f, 0f);
                    Bench(g, "Gallery Bench B", -37f, 6.2f, 0f);
                    Kiosk(g, "Gallery Kiosk A", -27.4f, -8.6f, 90f, acc);
                    Kiosk(g, "Gallery Kiosk B", -52.6f, -8.6f, -90f, acc);
                    Console(g, "Gallery Console", -40f, 13.5f, 180f, acc);
                    BoxC(g, "Gallery Carpet", mRedPaint, new Vector3(-40f, 0.03f, 1.2f), new Vector3(20f, 0.04f, 3.0f));
                    break;

                case "construction":
                    Shelf(g, "Construction Shelf A", 42f, -31.3f, 180f);
                    Shelf(g, "Construction Shelf B", 54f, -31.3f, 180f);
                    Shelf(g, "Construction Shelf C", 62f, -31.3f, 180f);
                    CrateStack(g, "Construction Crate A", 34.5f, -39f, 10f, 9);
                    CrateStack(g, "Construction Crate B", 66.5f, -62f, -12f, 10);
                    CrateStack(g, "Construction Crate C", 68f, -40f, 22f, 11);
                    CrateStack(g, "Construction Crate D", 43.5f, -67f, -4f, 12);
                    Bench(g, "Construction Bench A", 44f, -36.5f, 0f);
                    Bench(g, "Construction Bench B", 61f, -37f, 0f);
                    Console(g, "Construction Console A", 33.5f, -65f, 0f, acc);
                    Console(g, "Construction Console B", 70f, -65f, 0f, acc);
                    break;

                case "maintenance":
                    Shelf(g, "Maintenance Shelf A", -53.3f, -60f, 90f);
                    Shelf(g, "Maintenance Shelf B", -53.3f, -48f, 90f);
                    Shelf(g, "Maintenance Shelf C", -53.3f, -36f, 90f);
                    CrateStack(g, "Maintenance Crate A", -48f, -28.5f, 8f, 13);
                    CrateStack(g, "Maintenance Crate B", -32f, -29.5f, -14f, 14);
                    CrateStack(g, "Maintenance Crate C", -49f, -66f, 4f, 15);
                    CrateStack(g, "Maintenance Crate D", -31f, -65.5f, 16f, 16);
                    Bench(g, "Maintenance Bench", -47f, -42f, 0f);
                    LoaderArm(g, "Maintenance Loader", -46f, -32f, 0f);
                    Kiosk(g, "Maintenance Kiosk", -29.5f, -34f, 90f, acc);
                    Console(g, "Maintenance Console", -31f, -45f, 90f, acc);
                    break;

                case "staging":
                    GantryCrane(g, "Crane A", 84f, 2.5f, 30f, acc);
                    GantryCrane(g, "Crane B", 95f, 2.5f, 30f, acc);
                    GantryCrane(g, "Crane C", 106f, 2.5f, 30f, acc);
                    CrateStack(g, "Staging Crate A", 79.5f, -9f, 6f, 17);
                    CrateStack(g, "Staging Crate B", 111f, -9f, -10f, 18);
                    CrateStack(g, "Staging Crate C", 112f, 13.5f, 14f, 19);
                    CrateStack(g, "Staging Crate D", 79.5f, 13f, -8f, 20);
                    Bench(g, "Staging Bench A", 92f, -12f, 0f);
                    Bench(g, "Staging Bench B", 104f, -12f, 0f);
                    PadStrips(g, "Staging Pad A", 87.5f, 6.1f, 6.2f, mHazard);
                    PadStrips(g, "Staging Pad B", 101f, 5.9f, 6.2f, mHazard);
                    break;

                case "practice":
                    for (int i = 0; i < 4; i++)
                    {
                        float lz = new float[] { -9f, -4.5f, 4.5f, 9f }[i];
                        BoxC(g, "Lane Stripe " + i, mWhitePaint, new Vector3(-84f, 0.03f, lz), new Vector3(30f, 0.04f, 0.16f));
                    }
                    BoxC(g, "Lane Start Line", mHazard, new Vector3(-98f, 0.03f, 0f), new Vector3(0.3f, 0.05f, 22.5f));
                    Dummy(g, "Dummy A", -72f, -9f, 90f);
                    Dummy(g, "Dummy B", -72f, -4.5f, 90f);
                    Dummy(g, "Dummy C", -72f, 4.5f, 90f);
                    Dummy(g, "Dummy D", -72f, 9f, 90f);
                    Dummy(g, "Dummy E", -66f, -9f, 90f);
                    Dummy(g, "Dummy F", -66f, 9f, 90f);
                    Bench(g, "Practice Bench A", -64f, 12.6f, 0f);
                    Bench(g, "Practice Bench B", -64f, -12.6f, 0f);
                    CrateStack(g, "Practice Crate A", -101f, 12f, 8f, 21);
                    CrateStack(g, "Practice Crate B", -101f, -11.5f, -8f, 22);
                    PadStrips(g, "Practice Pad", -88.1f, 0f, 6.2f, mHazard);
                    break;

                case "armory":
                    VaultCage(g, "Vault Cage", 113f, -47.5f, 9f, 9f);
                    WeaponRack(g, "Rack A", 90f, -59.3f, 0f);
                    WeaponRack(g, "Rack B", 94.5f, -59.3f, 0f);
                    WeaponRack(g, "Rack C", 99f, -59.3f, 0f);
                    Bench(g, "Armory Bench A", 89f, -40f, 0f);
                    Bench(g, "Armory Bench B", 89f, -55f, 0f);
                    Console(g, "Armory Console A", 103f, -36.6f, 180f, acc);
                    Console(g, "Armory Console B", 108f, -36.6f, 180f, acc);
                    LoaderArm(g, "Armory Loader", 86f, -56f, -20f);
                    CrateStack(g, "Armory Crate A", 119.5f, -37.5f, 6f, 23);
                    CrateStack(g, "Armory Crate B", 121f, -57f, -6f, 24);
                    CrateStack(g, "Armory Crate C", 104f, -57f, 12f, 25);
                    break;

                case "warehouse":
                    Shelf(g, "Warehouse Shelf A", -94f, -60f, 90f);
                    Shelf(g, "Warehouse Shelf B", -94f, -48f, 90f);
                    Shelf(g, "Warehouse Shelf C", -94f, -36f, 90f);
                    Shelf(g, "Warehouse Shelf D", -86.5f, -58f, 90f);
                    Shelf(g, "Warehouse Shelf E", -86.5f, -44f, 90f);
                    Shelf(g, "Warehouse Shelf F", -76f, -58f, 90f);
                    Shelf(g, "Warehouse Shelf G", -76f, -44f, 90f);
                    CrateStack(g, "Warehouse Crate A", -70f, -62f, 8f, 26);
                    CrateStack(g, "Warehouse Crate B", -69f, -36f, -8f, 27);
                    CrateStack(g, "Warehouse Crate C", -95f, -66f, 12f, 28);
                    CrateStack(g, "Warehouse Crate D", -72f, -29f, -14f, 29);
                    CrateStack(g, "Warehouse Crate E", -69f, -49f, 4f, 30);
                    Console(g, "Warehouse Console", -67.2f, -55f, 90f, acc);
                    break;
            }
        }
    }
}

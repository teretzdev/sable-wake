// Town overworld landmarks, gates and zone key crystals.

using Breachline.Core;
using UnityEngine;

namespace Breachline.UnityRuntime
{
    public sealed partial class TownScreen
    {
        private void BuildPlaces(ZonePalette pal, Zone zone)
        {
            BuildVault(pal, zone);
            BuildTower(pal, zone);
            BuildGlasshouse(pal, zone);
            BuildMarket(pal, zone);
            BuildShop(pal, zone);
            BuildDocks(pal, zone);
            BuildHarbor(pal, zone);
            BuildHinge(pal, zone);
            BuildGates(pal);
            BuildKeyPickups();
        }

        private static Poi Lm(string name) => WorldData.LandmarkPos[name];

        private void BuildVault(ZonePalette pal, Zone zone)
        {
            var p = Lm("vault");
            float x = (float)p.X, z = (float)p.Z;
            Color stone = Pal.Hex(zone == Zone.Modern ? "#9a9283" : zone == Zone.Scifi ? "#243a55" : "#6e6653");
            Color trim = Pal.Hex(pal.Accent);
            Prim.Box("VaultBody", _root, new Vector3(x, 3.2f, z), new Vector3(6.4f, 6.4f, 6.4f), stone);
            Prim.Box("VaultRoof", _root, new Vector3(x, 6.6f, z), new Vector3(7.0f, 0.4f, 7.0f), Shade(stone, 0.75f));
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Prim.Cyl("VaultColumn", _root, new Vector3(x + sx * 3.0f, 3.3f, z + sz * 3.0f), 0.36f, 6.6f, Shade(stone, 1.15f));
            // Door faces east toward gate B02.
            Prim.Box("VaultDoor", _root, new Vector3(x + 3.24f, 2.2f, z), new Vector3(0.2f, 3.4f, 2.0f), Pal.Hex("#1b2026"), 0f, 0.1f);
            Prim.Box("VaultDoorGlow", _root, new Vector3(x + 3.36f, 2.2f, z), new Vector3(0.1f, 2.6f, 0.3f), trim, 0f, 0.9f);
            Prim.Box("VaultStep1", _root, new Vector3(x + 3.7f, 0.12f, z), new Vector3(0.9f, 0.24f, 3.0f), Shade(stone, 0.9f));
            Prim.Box("VaultStep2", _root, new Vector3(x + 4.3f, 0.06f, z), new Vector3(0.7f, 0.12f, 3.4f), Shade(stone, 0.85f));
            Prim.Cyl("VaultLantern", _root, new Vector3(x + 3.1f, 4.6f, z), 0.3f, 0.5f, trim, 1.1f);
        }

        private void BuildTower(ZonePalette pal, Zone zone)
        {
            var p = Lm("tower");
            float x = (float)p.X, z = (float)p.Z;
            Color body = Pal.Hex(zone == Zone.Modern ? "#6d7680" : zone == Zone.Scifi ? "#1e3552" : "#7a6a52");
            Color trim = Pal.Hex(pal.Accent);
            Prim.Box("TowerBase", _root, new Vector3(x, 2.0f, z), new Vector3(6.2f, 4.0f, 6.2f), Shade(body, 0.85f));
            Prim.Cyl("TowerShaft", _root, new Vector3(x, 11.0f, z), 2.2f, 14.0f, body);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Prim.Box("TowerRib", _root, new Vector3(x + sx * 2.55f, 10.5f, z + sz * 2.55f), new Vector3(0.5f, 17f, 0.5f), Shade(body, 1.15f));
            Prim.Cyl("TowerGallery", _root, new Vector3(x, 18.0f, z), 3.0f, 1.1f, Shade(body, 0.7f));
            Prim.Cyl("TowerSpire", _root, new Vector3(x, 20.4f, z), 1.2f, 3.4f, Shade(body, 1.2f));
            Prim.Cyl("TowerOrb", _root, new Vector3(x, 22.4f, z), 0.55f, 0.8f, trim, 1.4f);
            // Front portico on the south side.
            Prim.Box("TowerPortico", _root, new Vector3(x, 2.4f, z - 3.6f), new Vector3(3.6f, 0.4f, 1.6f), Shade(body, 1.2f));
            Prim.Cyl("TowerColL", _root, new Vector3(x - 1.4f, 2.0f, z - 4.1f), 0.24f, 4.0f, Shade(body, 1.25f));
            Prim.Cyl("TowerColR", _root, new Vector3(x + 1.4f, 2.0f, z - 4.1f), 0.24f, 4.0f, Shade(body, 1.25f));
            Prim.Box("TowerDoor", _root, new Vector3(x, 1.5f, z - 3.1f), new Vector3(1.6f, 3.0f, 0.2f), Pal.Hex("#141a20"));
        }

        private void BuildGlasshouse(ZonePalette pal, Zone zone)
        {
            var p = Lm("glasshouse");
            float x = (float)p.X, z = (float)p.Z;
            Color glass = Pal.Hex(zone == Zone.Fantasy ? "#5fa86a" : "#6fb0a0");
            Color frame = Pal.Hex(zone == Zone.Fantasy ? "#d0b060" : "#8a949c");
            Prim.Cyl("GlassBase", _root, new Vector3(x, 0.5f, z), 4.8f, 1.0f, Pal.Hex("#8a8474"));
            Prim.Cyl("GlassDome1", _root, new Vector3(x, 2.2f, z), 4.2f, 2.4f, glass, 0f, 0.9f);
            Prim.Cyl("GlassDome2", _root, new Vector3(x, 4.4f, z), 2.8f, 1.8f, Shade(glass, 1.1f), 0.15f, 0.9f);
            Prim.Cyl("GlassCap", _root, new Vector3(x, 5.75f, z), 1.4f, 0.9f, frame);
            Prim.Box("GlassRibA", _root, new Vector3(x, 2.3f, z), new Vector3(8.6f, 0.14f, 0.14f), frame);
            Prim.Box("GlassRibB", _root, new Vector3(x, 2.3f, z), new Vector3(0.14f, 0.14f, 8.6f), frame);
            Prim.Box("GlassRibC", _root, new Vector3(x, 3.6f, z), new Vector3(6.6f, 0.14f, 0.14f), frame);
            Prim.Box("GlassRibD", _root, new Vector3(x, 3.6f, z), new Vector3(0.14f, 0.14f, 6.6f), frame);
            Prim.Cyl("GlassFinial", _root, new Vector3(x, 6.6f, z), 0.32f, 0.6f, Pal.Hex(pal.Accent), 1.2f);
            // Flower beds around the dome.
            Color[] flowers = { Pal.Hex("#e07a5f"), Pal.Hex("#f0c96a"), Pal.Hex("#d98ad8"), Pal.Hex("#7fc7e8") };
            for (int i = 0; i < 8; i++)
            {
                double ang = i / 8.0 * System.Math.PI * 2;
                float fx = x + (float)System.Math.Cos(ang) * 5.6f;
                float fz = z + (float)System.Math.Sin(ang) * 5.6f;
                Prim.Cyl("Bed", _root, new Vector3(fx, 0.18f, fz), 0.55f, 0.3f, Pal.Hex("#4a3a28"));
                Prim.Cyl("Bush", _root, new Vector3(fx, 0.55f, fz), 0.42f, 0.45f, Pal.Hex("#3f7a3c"));
                Prim.Cyl("Bloom", _root, new Vector3(fx + 0.15f, 0.82f, fz), 0.16f, 0.16f, flowers[i % flowers.Length], 0.3f);
            }
        }

        private void BuildMarket(ZonePalette pal, Zone zone)
        {
            var p = Lm("market");
            float x = (float)p.X, z = (float)p.Z;
            Color wood = Pal.Hex(zone == Zone.Fantasy ? "#6b4a2c" : "#6e5a44");
            Color[] canvas = { Pal.Hex("#b5443a"), Pal.Hex("#3f7ea8"), Pal.Hex("#5f9a4a") };
            Color[] goods = { Pal.Hex("#f0c96a"), Pal.Hex("#e07a5f"), Pal.Hex("#7fc7e8"), Pal.Hex("#c08ae0") };
            float[][] spans =
            {
                new[] { -2.5f, 0.2f, 0f }, new[] { 2.5f, 0.4f, 0f }, new[] { 0f, 2.2f, 0f },
            };
            for (int i = 0; i < spans.Length; i++)
            {
                float sx = x + spans[i][0], sz = z + spans[i][1];
                Prim.Box("StallTable", _root, new Vector3(sx, 0.52f, sz), new Vector3(2.2f, 0.14f, 1.4f), wood);
                Prim.Box("StallCloth", _root, new Vector3(sx, 0.62f, sz), new Vector3(2.24f, 0.06f, 1.44f), Pal.Hex("#d8cfba"));
                for (int cx = -1; cx <= 1; cx += 2)
                    for (int cz = -1; cz <= 1; cz += 2)
                        Prim.Box("StallPost", _root, new Vector3(sx + cx * 1.0f, 1.35f, sz + cz * 0.62f), new Vector3(0.12f, 2.5f, 0.12f), Shade(wood, 0.8f));
                Prim.Box("StallCanopy", _root, new Vector3(sx, 2.55f, sz), new Vector3(2.5f, 0.14f, 1.75f), canvas[i % canvas.Length]);
                for (int g = 0; g < 4; g++)
                    Prim.Box("StallGoods", _root, new Vector3(sx - 0.72f + g * 0.48f, 0.78f, sz + (g % 2 == 0 ? 0.18f : -0.2f)), new Vector3(0.3f, 0.26f, 0.3f), goods[(g + i) % goods.Length], 25f);
                Prim.Box("StallSign", _root, new Vector3(sx, 3.0f, sz), new Vector3(1.5f, 0.4f, 0.1f), Pal.Hex(pal.Accent), 0f, zone == Zone.Scifi ? 0.9f : 0.25f);
                Prim.Cyl("StallLantern", _root, new Vector3(sx, 2.2f, sz - 0.95f), 0.14f, 0.26f, Pal.Hex("#ffcf70"), 1.2f);
            }
        }

        private void BuildShop(ZonePalette pal, Zone zone)
        {
            var p = Lm("shop");
            float x = (float)p.X, z = (float)p.Z;
            Color body = Pal.Hex(zone == Zone.Modern ? "#8a6a4a" : zone == Zone.Scifi ? "#1c2c46" : "#6a4a2a");
            Color roof = Shade(body, 0.62f);
            Color sign = Pal.Hex(pal.ShopFill);
            Prim.Box("ShopBody", _root, new Vector3(x, 2.3f, z), new Vector3(4.4f, 4.6f, 3.6f), body);
            Prim.Box("ShopRoof", _root, new Vector3(x, 4.75f, z), new Vector3(4.9f, 0.3f, 4.1f), roof);
            Prim.Box("ShopChimney", _root, new Vector3(x + 1.4f, 5.3f, z + 0.6f), new Vector3(0.55f, 1.0f, 0.55f), roof);
            // Front faces south (toward the start of the road).
            Prim.Box("ShopDoor", _root, new Vector3(x, 1.3f, z - 1.82f), new Vector3(1.4f, 2.6f, 0.12f), Pal.Hex("#161a1e"));
            Prim.Box("ShopSign", _root, new Vector3(x, 3.55f, z - 1.86f), new Vector3(3.4f, 0.72f, 0.14f), sign, 0f, zone == Zone.Modern ? 0.35f : 0.95f);
            Prim.Box("AwningA", _root, new Vector3(x - 1.15f, 2.95f, z - 2.3f), new Vector3(2.3f, 0.14f, 1.0f), sign);
            Prim.Box("AwningB", _root, new Vector3(x + 1.15f, 2.95f, z - 2.3f), new Vector3(2.3f, 0.14f, 1.0f), Pal.Hex("#efe6d2"));
            var lampGo = new GameObject("ShopLamp");
            lampGo.transform.SetParent(_root, false);
            lampGo.transform.localPosition = new Vector3(x, 3.4f, z - 3.3f);
            var lamp = lampGo.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = Pal.Hex("#ffd9a0");
            lamp.range = 11f;
            lamp.intensity = 1.8f;
            lamp.shadows = LightShadows.None;
        }

        private void BuildDocks(ZonePalette pal, Zone zone)
        {
            var p = Lm("docks");
            float x = (float)p.X, z = (float)p.Z;
            Color plank = Pal.Hex(zone == Zone.Fantasy ? "#7a5a36" : "#6f5d48");
            float[] pierX = { x - 3.2f, x, x + 3.2f };
            foreach (float px in pierX)
            {
                float pz = 13.65f;
                Prim.Box("Pier", _root, new Vector3(px, 0.12f, pz), new Vector3(1.9f, 0.16f, 9.6f), plank);
                for (int i = 0; i < 4; i++)
                {
                    float pz2 = 9.3f + i * 3.0f;
                    Prim.Cyl("PierPostL", _root, new Vector3(px - 0.85f, 0.45f, pz2), 0.13f, 0.9f, Shade(plank, 0.6f));
                    Prim.Cyl("PierPostR", _root, new Vector3(px + 0.85f, 0.45f, pz2), 0.13f, 0.9f, Shade(plank, 0.6f));
                }
            }
            // Crates and barrels on the quay.
            Prim.Box("DockCrateA", _root, new Vector3(x - 3.6f, 0.55f, 16.6f), new Vector3(1.1f, 1.1f, 1.1f), Pal.Hex("#6b5334"), 12f);
            Prim.Box("DockCrateB", _root, new Vector3(x - 2.4f, 0.45f, 17.3f), new Vector3(0.9f, 0.9f, 0.9f), Pal.Hex("#5a462c"), -18f);
            Prim.Cyl("DockBarrel", _root, new Vector3(x + 3.8f, 0.55f, 16.8f), 0.45f, 1.1f, Pal.Hex("#4a5a6a"));
            // Moored boats in the river.
            Color hull = Pal.Hex(zone == Zone.Fantasy ? "#7a3f2a" : "#3f5a72");
            float[] bx = { x - 2.2f, x + 1.8f, x + 5.2f };
            float[] bz = { 6.4f, 5.2f, 6.9f };
            for (int i = 0; i < bx.Length; i++)
            {
                Prim.Box("BoatHull", _root, new Vector3(bx[i], 0.16f, bz[i]), new Vector3(1.3f, 0.42f, 2.8f), hull, i * 12f);
                Prim.Box("BoatDeck", _root, new Vector3(bx[i], 0.38f, bz[i]), new Vector3(1.0f, 0.1f, 2.3f), Shade(hull, 1.5f), i * 12f);
                Prim.Cyl("BoatMast", _root, new Vector3(bx[i], 1.1f, bz[i]), 0.07f, 1.5f, Pal.Hex("#d8cfba"));
            }
            // Crane on the quay.
            Prim.Box("CraneMast", _root, new Vector3(x + 5.0f, 2.6f, 18.0f), new Vector3(0.35f, 5.2f, 0.35f), Pal.Hex("#cfa12a"));
            Prim.Box("CraneArm", _root, new Vector3(x + 3.4f, 5.0f, 18.0f), new Vector3(3.6f, 0.3f, 0.3f), Pal.Hex("#cfa12a"));
            Prim.Cyl("CraneCable", _root, new Vector3(x + 1.9f, 4.2f, 18.0f), 0.04f, 1.6f, Pal.Hex("#1a1a1a"));
            Prim.Box("CraneLoad", _root, new Vector3(x + 1.9f, 3.2f, 18.0f), new Vector3(0.9f, 0.7f, 0.9f), Pal.Hex("#d8a13a"));
            Prim.Cyl("Buoy", _root, new Vector3(x + 7.0f, 0.2f, 3.6f), 0.35f, 0.45f, Pal.Hex("#d84a3a"), 0.2f);
        }

        private void BuildHarbor(ZonePalette pal, Zone zone)
        {
            var p = Lm("harbor");
            float x = (float)p.X, z = (float)p.Z;
            Color light = Pal.Hex("#e8e2d4");
            Color red = Pal.Hex("#b5443a");
            Prim.Cyl("HarborBase", _root, new Vector3(x, 0.35f, z), 2.4f, 0.7f, Pal.Hex("#8a8474"));
            Prim.Cyl("HarborTower1", _root, new Vector3(x, 2.2f, z), 1.55f, 3.0f, light);
            Prim.Cyl("HarborTower2", _root, new Vector3(x, 5.2f, z), 1.35f, 3.0f, red);
            Prim.Cyl("HarborTower3", _root, new Vector3(x, 8.2f, z), 1.15f, 3.0f, light);
            Prim.Cyl("HarborLampRoom", _root, new Vector3(x, 9.9f, z), 1.3f, 1.2f, Pal.Hex("#ffe08a"), 1.4f);
            Prim.Cyl("HarborCap", _root, new Vector3(x, 10.8f, z), 1.5f, 0.5f, Pal.Hex("#3a2f28"));
            var lampGo = new GameObject("HarborLight");
            lampGo.transform.SetParent(_root, false);
            lampGo.transform.localPosition = new Vector3(x, 10.0f, z);
            var lamp = lampGo.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = Pal.Hex("#ffe08a");
            lamp.range = 22f;
            lamp.intensity = 2.2f;
            lamp.shadows = LightShadows.None;
            // Keeper hut on the point.
            Prim.Box("HarborHut", _root, new Vector3(x + 4.2f, 1.4f, z + 2.0f), new Vector3(3.2f, 2.8f, 2.8f), Pal.Hex(zone == Zone.Fantasy ? "#6a4a2a" : "#7a7f86"));
            Prim.Box("HarborHutRoof", _root, new Vector3(x + 4.2f, 2.95f, z + 2.0f), new Vector3(3.6f, 0.3f, 3.2f), Pal.Hex("#3a2f28"));
            // Channel buoys in the bay.
            for (int i = 0; i < 4; i++)
                Prim.Cyl("ChannelBuoy", _root, new Vector3(57.5f + i * 1.8f, 0.18f, 9.5f + (i % 2) * 2.2f), 0.32f, 0.4f, Pal.Hex(i % 2 == 0 ? "#e05a4a" : "#5fd0a0"), 0.25f);
            // Low rocks along the bay edge.
            for (int i = 0; i < 6; i++)
                Prim.Box("BayRock", _root, new Vector3(52.0f + (i % 2) * 0.7f, 0.25f, 10.0f + i * 3.4f), new Vector3(1.0f + (i % 3) * 0.3f, 0.55f, 0.9f), Pal.Hex("#5a5a58"), i * 23f);
        }

        private void BuildHinge(ZonePalette pal, Zone zone)
        {
            var p = WorldData.HingeFront;
            float x = (float)p.X, z = (float)p.Z;
            Prim.Box("HingeBody", _root, new Vector3(x, 2.8f, z), new Vector3((float)WorldData.HingeW, (float)WorldData.HingeH, (float)WorldData.HingeD), Pal.Hex("#3b2c24"));
            Prim.Box("HingeRoof", _root, new Vector3(x, 5.75f, z), new Vector3((float)WorldData.HingeW + 0.5f, 0.3f, (float)WorldData.HingeD + 0.5f), Pal.Hex("#211713"));
            Prim.Box("HingeDoor", _root, new Vector3((float)WorldData.HingeStaffDoor.X, 1.35f, z + (float)WorldData.HingeD * 0.5f + 0.05f), new Vector3(1.3f, 2.7f, 0.14f), Pal.Hex("#101010"));
            Prim.Box("HingeSign", _root, new Vector3(x, 4.4f, z + (float)WorldData.HingeD * 0.5f + 0.08f), new Vector3(3.2f, 0.55f, 0.12f), Pal.Hex("#b08a4a"), 0f, 0.5f);
            Prim.Cyl("HingeLamp", _root, new Vector3((float)WorldData.HingeStaffDoor.X, 3.4f, z + (float)WorldData.HingeD * 0.5f + 0.35f), 0.18f, 0.3f, Pal.Hex("#ffb45c"), 1.1f);
        }

        private void BuildGates(ZonePalette pal)
        {
            var s = _game.Town;
            foreach (var g in TownData.Gates)
            {
                if (!TownRules.GateLinked(s, g)) continue;
                var p = WorldData.GatePos[g.Id];
                float x = (float)p.X, z = (float)p.Z;
                Color post = Pal.Hex(pal.Accent);
                Prim.Box("GatePostL", _root, new Vector3(x - 1.1f, 1.7f, z), new Vector3(0.38f, 3.4f, 0.38f), post);
                Prim.Box("GatePostR", _root, new Vector3(x + 1.1f, 1.7f, z), new Vector3(0.38f, 3.4f, 0.38f), post);
                Prim.Box("GateBeam", _root, new Vector3(x, 3.5f, z), new Vector3(2.9f, 0.42f, 0.5f), post);
                Prim.Cyl("GatePad", _root, new Vector3(x, 0.07f, z), 1.25f, 0.06f, Pal.Hex(pal.TimedFill));
                var beacon = Prim.Cyl("GateBeacon_" + g.Id, _root, new Vector3(x, 4.05f, z), 0.4f, 0.7f, Pal.Accent, 1.0f);
                _gateBeacons[g.Id] = beacon.GetComponent<Renderer>();
            }
        }

        private void BuildKeyPickups()
        {
            var s = _game.Town;
            foreach (var p in WorldData.KeyPickups)
            {
                if (s.KeysTaken.Contains(p.Id)) continue;
                bool active = p.Zone == s.Zone;
                Color c = Pal.Hex(p.Color);
                Prim.Cyl("KeyBase", _root, new Vector3((float)p.X, 0.15f, (float)p.Z), 0.55f, 0.3f, Shade(c, 0.5f), active ? 0.3f : 0.05f);
                var node = new GameObject("KeyCrystal_" + p.Id);
                node.transform.SetParent(_root, false);
                Prim.Box("Crystal", node.transform, Vector3.zero, new Vector3(0.38f, 0.95f, 0.38f), c, 45f, active ? 1.4f : 0.25f);
                node.transform.localPosition = new Vector3((float)p.X, 0.95f, (float)p.Z);
                _pickupNodes[p.Id] = node.transform;
                _pickupDefs.Add(p);
            }
        }
    }
}

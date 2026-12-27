// Town world map data: port of src/data/world.ts (map pixels -> 3D world units, buildings, trees, walk rules).

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public sealed class Poi
    {
        public double X, Z;
        public Poi(double x, double z) { X = x; Z = z; }
    }

    public struct WorldRect
    {
        public double X1, X2, Z1, Z2;
    }

    public sealed class BuildingDef
    {
        public double X, Z, W, D, H;
        public string District;
        public string Kind; // tower | block | shed | house
    }

    public sealed class TreeDef
    {
        public double X, Z, S;
    }

    public sealed class RoadStrip
    {
        public double X1, Z1, X2, Z2, W;
    }

    public sealed class RoadRing
    {
        public double Cx, Cz, Rx, Rz, W;
    }

    public sealed class KeyPickupDef
    {
        public string Id, Name, Source, Color;
        public Zone Zone;
        public double X, Z;
    }

    public sealed class DistrictSpec
    {
        public double Cell, HMin, HMax, Density, Pad;
        public string Kind;
    }

    public static class WorldData
    {
        public const double Scale = 0.1;
        public const double Cx = 800;
        public const double Cy = 560;
        public static double Wx(double mapX) => (mapX - Cx) * Scale;
        public static double Wz(double mapY) => (mapY - Cy) * Scale;

        public static WorldRect DistrictRect(string id)
        {
            foreach (var d in TownData.Districts)
            {
                if (d.Id != id) continue;
                return new WorldRect
                {
                    X1 = Wx(d.Rect.X),
                    X2 = Wx(d.Rect.X + d.Rect.W),
                    Z1 = Wz(d.Rect.Y),
                    Z2 = Wz(d.Rect.Y + d.Rect.H),
                };
            }
            throw new ArgumentException("Unknown district " + id);
        }

        public static readonly Dictionary<string, Poi> LandmarkPos = new Dictionary<string, Poi>
        {
            { "bridge", new Poi(Wx(786), Wz(594)) },
            { "vault", new Poi(Wx(265), Wz(340)) },
            { "tower", new Poi(Wx(645), Wz(334)) },
            { "glasshouse", new Poi(Wx(265), Wz(826)) },
            { "market", new Poi(Wx(841), Wz(792)) },
            { "shop", new Poi(Wx(TownData.ShopPos[0]), Wz(TownData.ShopPos[1])) },
            { "docks", new Poi(Wx(1196), Wz(746)) },
            { "harbor", new Poi(Wx(1340), Wz(830)) },
        };

        public static readonly Poi Spawn = new Poi(Wx(TownData.StartPos[0]), Wz(TownData.StartPos[1]));

        // The Hinge (planning/13-evil-lab.md)
        public static readonly Poi HingeFront = new Poi(Wx(985), Wz(462));
        public static readonly double HingeW = 6.2, HingeH = 5.6, HingeD = 4.2;
        public static readonly Poi HingeStaffDoor = new Poi(HingeFront.X + 1.95, HingeFront.Z + HingeD / 2 + 0.06);
        public static readonly Poi HingeStand = new Poi(HingeStaffDoor.X, HingeFront.Z + HingeD / 2 + 2.1);

        public static readonly Dictionary<string, Poi> GatePos = BuildGatePos();

        private static Dictionary<string, Poi> BuildGatePos()
        {
            var d = new Dictionary<string, Poi>();
            foreach (var g in TownData.Gates) d[g.Id] = new Poi(Wx(g.Pos[0]), Wz(g.Pos[1]));
            return d;
        }

        public static readonly WorldRect BridgeWorld = new WorldRect
        {
            X1 = Wx(TownData.Bridge.X),
            X2 = Wx(TownData.Bridge.X + TownData.Bridge.W),
            Z1 = Wz(TownData.Bridge.Y),
            Z2 = Wz(TownData.Bridge.Y + TownData.Bridge.H),
        };
        public const double BridgeY = 0.22;

        public static readonly RoadStrip[] RoadStrips =
        {
            new RoadStrip { X1 = -1.4, Z1 = -36.2, X2 = -1.4, Z2 = -3.9, W = 1.9 }, // Bridge Street north
            new RoadStrip { X1 = -1.4, Z1 = 10.6, X2 = -1.4, Z2 = 32.6, W = 1.9 },   // Bridge Street south
            new RoadStrip { X1 = 25.0, Z1 = -40.2, X2 = 25.0, Z2 = -3.9, W = 1.7 },   // Gear Street
            new RoadStrip { X1 = -68.8, Z1 = -10.8, X2 = -33.8, Z2 = -10.8, W = 1.7 }, // Ledger Lane
            new RoadStrip { X1 = -20.0, Z1 = -7.4, X2 = -4.0, Z2 = -7.4, W = 1.6 },   // Clockyard
            new RoadStrip { X1 = -68.8, Z1 = 33.6, X2 = -11.0, Z2 = 33.6, W = 1.7 },  // Hearth Lane
            new RoadStrip { X1 = 21.8, Z1 = 28.2, X2 = 51.8, Z2 = 28.8, W = 1.6 },    // Salt Row
            new RoadStrip { X1 = 53.0, Z1 = 30.2, X2 = 74.0, Z2 = 30.2, W = 1.6 },    // Beacon Walk
        };

        public static readonly RoadRing[] RoadRings =
        {
            new RoadRing { Cx = -5.2, Cz = -20.4, Rx = 26.2, Rz = 18.0, W = 1.9 },
            new RoadRing { Cx = -4.0, Cz = 24.8, Rx = 28.5, Rz = 15.4, W = 1.9 },
        };

        public static readonly Vec2[] WaterBay = BuildWaterBay();
        private static Vec2[] BuildWaterBay()
        {
            var pts = new Vec2[TownData.BayPoly.Length];
            for (int i = 0; i < pts.Length; i++) pts[i] = new Vec2(Wx(TownData.BayPoly[i][0]), Wz(TownData.BayPoly[i][1]));
            return pts;
        }

        public static readonly Vec2[] WaterRiver =
        {
            new Vec2(Wx(40), Wz(536)), new Vec2(Wx(1320), Wz(536)), new Vec2(Wx(1320), Wz(648)), new Vec2(Wx(40), Wz(648)),
        };

        public static readonly KeyPickupDef[] KeyPickups =
        {
            new KeyPickupDef { Id = "keycard", Name = "Modern key card", Zone = Zone.Modern, X = Wx(308), Z = Wz(368), Source = "Vault security office", Color = "#4fb3e8" },
            new KeyPickupDef { Id = "cipher", Name = "Sci-fi cipher", Zone = Zone.Scifi, X = Wx(666), Z = Wz(382), Source = "Tower data core", Color = "#ff4fd8" },
            new KeyPickupDef { Id = "rune", Name = "Fantasy rune", Zone = Zone.Fantasy, X = Wx(940), Z = Wz(858), Source = "Guild ledger at the Market", Color = "#f0c96a" },
        };

        private sealed class KeepOut
        {
            public double X, Z, R;
            public KeepOut(double x, double z, double r) { X = x; Z = z; R = r; }
        }

        private static List<KeepOut> BuildKeepOut()
        {
            var list = new List<KeepOut>
            {
                new KeepOut(LandmarkPos["vault"].X, LandmarkPos["vault"].Z, 3.4),
                new KeepOut(LandmarkPos["tower"].X, LandmarkPos["tower"].Z, 5.2),
                new KeepOut(LandmarkPos["glasshouse"].X, LandmarkPos["glasshouse"].Z, 4.2),
                new KeepOut(LandmarkPos["market"].X, LandmarkPos["market"].Z, 3.2),
                new KeepOut(LandmarkPos["shop"].X, LandmarkPos["shop"].Z, 2.9),
                new KeepOut(LandmarkPos["docks"].X + 3, LandmarkPos["docks"].Z, 3.2),
                new KeepOut(LandmarkPos["harbor"].X, LandmarkPos["harbor"].Z, 2.6),
                new KeepOut(HingeFront.X, HingeFront.Z + 0.6, 5.6),
            };
            foreach (var g in TownData.Gates) list.Add(new KeepOut(GatePos[g.Id].X, GatePos[g.Id].Z, 2.0));
            foreach (var p in KeyPickups) list.Add(new KeepOut(p.X, p.Z, 1.8));
            return list;
        }

        private static readonly Dictionary<string, DistrictSpec> Specs = new Dictionary<string, DistrictSpec>
        {
            { "vault-quarter", new DistrictSpec { Cell = 4.6, HMin = 4.6, HMax = 8.2, Kind = "block", Density = 0.78, Pad = 1.3 } },
            { "spire-heights", new DistrictSpec { Cell = 4.1, HMin = 6.0, HMax = 12.5, Kind = "tower", Density = 0.76, Pad = 1.3 } },
            { "foundry-row", new DistrictSpec { Cell = 5.4, HMin = 2.6, HMax = 4.6, Kind = "shed", Density = 0.8, Pad = 1.3 } },
            { "glasshouse-green", new DistrictSpec { Cell = 4.4, HMin = 2.6, HMax = 4.4, Kind = "house", Density = 0.38, Pad = 1.7 } },
            { "the-rows", new DistrictSpec { Cell = 3.6, HMin = 3.2, HMax = 5.6, Kind = "house", Density = 0.84, Pad = 1.3 } },
            { "market-row", new DistrictSpec { Cell = 4.0, HMin = 3.4, HMax = 5.6, Kind = "house", Density = 0.66, Pad = 1.3 } },
            { "docklands", new DistrictSpec { Cell = 4.8, HMin = 2.8, HMax = 5.0, Kind = "shed", Density = 0.66, Pad = 1.3 } },
        };

        private static bool RectHitsCircle(double x, double z, double w, double d, double cx, double cz, double r)
        {
            double nx = Math.Max(x - w / 2, Math.Min(cx, x + w / 2));
            double nz = Math.Max(z - d / 2, Math.Min(cz, z + d / 2));
            return (nx - cx) * (nx - cx) + (nz - cz) * (nz - cz) < r * r;
        }

        private static readonly double[][] RingSampleOffsets =
        {
            new double[] { -1, -1 }, new double[] { 1, -1 }, new double[] { -1, 1 }, new double[] { 1, 1 }, new double[] { 0, 0 },
        };

        private static bool RectHitsRoad(double x, double z, double w, double d)
        {
            double hw = w / 2 + 0.55;
            double hd = d / 2 + 0.55;
            foreach (var s in RoadStrips)
            {
                double minX = Math.Min(s.X1, s.X2) - s.W / 2;
                double maxX = Math.Max(s.X1, s.X2) + s.W / 2;
                double minZ = Math.Min(s.Z1, s.Z2) - s.W / 2;
                double maxZ = Math.Max(s.Z1, s.Z2) + s.W / 2;
                if (x + hw > minX && x - hw < maxX && z + hd > minZ && z - hd < maxZ) return true;
            }
            foreach (var r in RoadRings)
            {
                double band = Math.Max(0.1, (r.W / 2 + 0.75) / ((r.Rx + r.Rz) / 2));
                foreach (var off in RingSampleOffsets)
                {
                    double px = x + off[0] * w / 2;
                    double pz = z + off[1] * d / 2;
                    double rr = Math.Sqrt(Math.Pow((px - r.Cx) / r.Rx, 2) + Math.Pow((pz - r.Cz) / r.Rz, 2));
                    if (rr > 1 - band && rr < 1 + band) return true;
                }
            }
            return false;
        }

        public static BuildingDef[] Buildings { get; private set; }
        public static TreeDef[] Trees { get; private set; }
        private static List<KeepOut> _keepOut;

        static WorldData()
        {
            _keepOut = BuildKeepOut();
            Buildings = MakeBuildings();
            Trees = MakeTrees();
        }

        private static BuildingDef[] MakeBuildings()
        {
            var rng = new RaidData.Mulberry32(20261220);
            var list = new List<BuildingDef>();
            foreach (var d in TownData.Districts)
            {
                if (!Specs.TryGetValue(d.Id, out var spec)) continue;
                var r = DistrictRect(d.Id);
                double cols = Math.Floor((r.X2 - r.X1 - spec.Pad * 2) / spec.Cell);
                double rows = Math.Floor((r.Z2 - r.Z1 - spec.Pad * 2) / spec.Cell);
                double ox = r.X1 + spec.Pad + (r.X2 - r.X1 - spec.Pad * 2 - cols * spec.Cell) / 2;
                double oz = r.Z1 + spec.Pad + (r.Z2 - r.Z1 - spec.Pad * 2 - rows * spec.Cell) / 2;
                for (int i = 0; i < cols; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        double roll = rng.Next();
                        double rw = rng.Next();
                        double rd = rng.Next();
                        double rh = rng.Next();
                        if (roll > spec.Density) continue;
                        double w = spec.Cell * (0.56 + rw * 0.2);
                        double dd = spec.Cell * (0.56 + rd * 0.2);
                        double x = ox + (i + 0.5) * spec.Cell + (rw - 0.5) * 0.5;
                        double z = oz + (j + 0.5) * spec.Cell + (rd - 0.5) * 0.5;
                        bool keepOut = false;
                        foreach (var k in _keepOut)
                        {
                            if (RectHitsCircle(x, z, w, dd, k.X, k.Z, k.R)) { keepOut = true; break; }
                        }
                        if (keepOut) continue;
                        if (RectHitsRoad(x, z, w, dd)) continue;
                        double h;
                        if (spec.Kind == "tower")
                        {
                            double distC = Math.Sqrt(Math.Pow(x - LandmarkPos["tower"].X, 2) + Math.Pow(z - LandmarkPos["tower"].Z, 2));
                            double centerBoost = Math.Max(0, 1 - distC / 20) * 3.5;
                            h = spec.HMin + rh * (spec.HMax - spec.HMin) + centerBoost;
                        }
                        else
                        {
                            h = spec.HMin + rh * (spec.HMax - spec.HMin);
                        }
                        list.Add(new BuildingDef { X = x, Z = z, W = w, D = dd, H = h, District = d.Id, Kind = spec.Kind });
                    }
                }
            }
            return list.ToArray();
        }

        private static TreeDef[] MakeTrees()
        {
            var rng = new RaidData.Mulberry32(7771);
            var r = DistrictRect("glasshouse-green");
            var list = new List<TreeDef>();
            int guard = 0;
            while (list.Count < 20 && guard++ < 400)
            {
                double x = r.X1 + 1.5 + rng.Next() * (r.X2 - r.X1 - 3);
                double z = r.Z1 + 1.5 + rng.Next() * (r.Z2 - r.Z1 - 3);
                var g = LandmarkPos["glasshouse"];
                if (Math.Sqrt(Math.Pow(x - g.X, 2) + Math.Pow(z - g.Z, 2)) < 4.8) continue;
                if (Math.Sqrt(Math.Pow(x - LandmarkPos["shop"].X, 2) + Math.Pow(z - LandmarkPos["shop"].Z, 2)) < 3) continue;
                bool hitsBuilding = false;
                foreach (var b in Buildings)
                {
                    if (Math.Abs(x - b.X) < b.W / 2 + 0.8 && Math.Abs(z - b.Z) < b.D / 2 + 0.8) { hitsBuilding = true; break; }
                }
                if (hitsBuilding) continue;
                bool tooClose = false;
                foreach (var t in list)
                {
                    if (Math.Sqrt(Math.Pow(x - t.X, 2) + Math.Pow(z - t.Z, 2)) < 2.2) { tooClose = true; break; }
                }
                if (tooClose) continue;
                list.Add(new TreeDef { X = x, Z = z, S = 0.8 + rng.Next() * 0.55 });
            }
            return list.ToArray();
        }

        private static bool PointInPoly(double px, double py, double[][] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                double xi = poly[i][0], yi = poly[i][1];
                double xj = poly[j][0], yj = poly[j][1];
                if ((yi > py) != (yj > py) && px < ((xj - xi) * (py - yi)) / (yj - yi) + xi) inside = !inside;
            }
            return inside;
        }

        // Walk rules in world space: stay on land, do not walk on water, except Old Bridge.
        public static bool OnLand(double x, double z)
        {
            double mx = x / Scale + Cx;
            double mz = z / Scale + Cy;
            if (mx < 58 || mx > 1548 || mz < 104 || mz > 1030) return false;
            bool onBridge = x > BridgeWorld.X1 - 0.25 && x < BridgeWorld.X2 + 0.25;
            if (!onBridge && z > -2.55 && z < 8.95) return false;
            if (!onBridge && mx > 1290 && PointInPoly(mx, mz, TownData.BayPoly)) return false;
            return true;
        }

        public static bool HitsBuilding(double x, double z, double r)
        {
            if (x > HingeFront.X - HingeW / 2 - r && x < HingeFront.X + HingeW / 2 + r &&
                z > HingeFront.Z - HingeD / 2 - r && z < HingeFront.Z + HingeD / 2 + r) return true;
            foreach (var b in Buildings)
            {
                if (x > b.X - b.W / 2 - r && x < b.X + b.W / 2 + r && z > b.Z - b.D / 2 - r && z < b.Z + b.D / 2 + r) return true;
            }
            return false;
        }

        public static bool CanStand(double x, double z, double r = 0.5) => OnLand(x, z) && !HitsBuilding(x, z, r);

        // Camera wall test for the town: buildings, the Hinge front and the Tower block the camera
        // only below their roof, so a high camera can look over low roofs.
        public static bool CameraBlocked(double x, double z, double y, double r = 0.35)
        {
            if (y < HingeH && x > HingeFront.X - HingeW / 2 - r && x < HingeFront.X + HingeW / 2 + r &&
                z > HingeFront.Z - HingeD / 2 - r && z < HingeFront.Z + HingeD / 2 + r) return true;
            if (LandmarkPos.TryGetValue("tower", out var tw))
            {
                if (y < 8.8 && Math.Abs(x - tw.X) < 1.95 + r && Math.Abs(z - tw.Z) < 1.95 + r) return true;
                if (y < 14.2 && Math.Abs(x - tw.X) < 1.35 + r && Math.Abs(z - tw.Z) < 1.35 + r) return true;
            }
            foreach (var b in Buildings)
            {
                if (y >= b.H) continue;
                if (x > b.X - b.W / 2 - r && x < b.X + b.W / 2 + r && z > b.Z - b.D / 2 - r && z < b.Z + b.D / 2 + r) return true;
            }
            return false;
        }

        public static double GroundHeight(double x, double z)
        {
            if (x > BridgeWorld.X1 && x < BridgeWorld.X2 && z > BridgeWorld.Z1 && z < BridgeWorld.Z2) return BridgeY;
            return 0;
        }
    }
}

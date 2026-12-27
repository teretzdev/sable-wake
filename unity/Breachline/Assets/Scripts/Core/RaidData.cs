// Raid data: port of src/data/raid.ts. Engine-free (no UnityEngine) so dotnet tests can run it.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public static class RaidProps
    {
        // Players and teams
        public const int PlayersFirstTest = 4;
        public const int PlayersLater = 8;
        public const int HumansPerSession = 6;
        public const int GuestsMaxPerSession = 5;
        public const int TeamsPerSession = 2;
        public const int TeamSize = 3;
        public const bool FriendlyFireOptional = true;
        public const bool FriendlyFireInsideTeamDefault = false;
        public const bool FriendlyFireBetweenTeamsDefault = true;
        public const int MechLimitFirstTest = 1;
        public const int MechLimitAt8Players = 2;
        public const double SpawnProtectionSeconds = 10;
        public const double DisconnectedGraceSeconds = 60;

        // Raid timing (seconds)
        public const double RaidSecondsFirstTest = 5 * 60;
        public const double RaidSecondsLaterMin = 12 * 60;
        public const double RaidSecondsLaterMax = 15 * 60;
        public const double HeavyExitOpensAtSeconds = 2 * 60;
        public const double StormClosesHeavyExitBeforeEndSeconds = 60;
        public const double CrawlerClosesAfterOwnerLeavesSeconds = 60;
        public const double DeathBodyStaysSeconds = 60;

        // Interactions (seconds)
        public const double PickupSeconds = 1;
        public const double WideGateSeconds = 3;
        public const double StartOldMechaSeconds = 30;
        public const double BoardMechaSeconds = 2;
        public const double CallSmallExitSeconds = 10;
        public const double CallHeavyExitSeconds = 25;
        public const double RevivePartnerSeconds = 15;

        // Bags
        public const int BagSmallOnFoot = 10;
        public const int BagHeavyInMecha = 4;

        // Map
        public const double MapSizeMeters = 120;
        public const double MaxSightLineMeters = 40;
        public const double SpawnMinDistanceMeters = 15;
        public const int CommonLootBoxes = 60;
        public const int RareLootBoxes = 12;
        public const int HeavyLootSpots = 8;
        public const int FuelCells = 3;
        public const int OldMechas = 1;
        public const int EnemyAi = 24;
        public const int EnemyAiActiveAtOnce = 12;

        // Noise and enemy AI
        public const double AiSmallRadius = 0.45;
        public const double AiBigRadius = 1.2;
        public const double AiSmallPatrolSpeed = 1.9;
        public const double AiBigPatrolSpeed = 1.35;
        public const double AiSmallChaseSpeed = 4.7;
        public const double AiBigChaseSpeed = 3.45;
        public const double AiSmallChaseSpeedMecha = 2.4; // guess: a scout cannot keep up with a 3.2 m/s mecha
        public const double AiBigChaseSpeedMecha = 2.0; // guess
        public const double AiSightFootMeters = 12;
        public const double AiSightMechaMeters = 15;
        public const double AiCatchRadiusFoot = 1.15;
        public const double AiCatchRadiusMecha = 2.1;
        public const double AiChaseLoseSeconds = 3.5;
        public const double AiWaitSeconds = 2.4;
        public const double AiBigWaitSeconds = 4.5;
        public const double NoisePickup = 5;
        public const double NoiseBoard = 5;
        public const double NoiseSmallExit = 6;
        public const double NoiseHeavyExit = 22;
        public const double NoiseStartOld = 34;
        public const double NoiseMechaMove = 14;
        public const double NoiseLifeSeconds = 1.5;
        public const double NoiseCallPulseSeconds = 4;
        public const int SmallExits = 2;
        public const int HeavyExits = 1;
        public const int SpawnPointsFoot = 6;
        public const int SpawnPointsMecha = 2;

        // Movement and reach
        public const double FootSpeed = 6.5;
        public const double MechaSpeed = 3.2;
        public const double FootRadius = 0.45;
        public const double MechaRadius = 1.5;
        public const double LootPickupRadius = 2.4;
        public const double BoardMechaRadius = 4.2;
        public const double OldMechaRadius = 4.6;
        public const double SmallExitCallRadius = 2.8;
        public const double HeavyExitCallRadius = 5.5;
    }

    public static class RaidData
    {
        public const double ReactorX = 27, ReactorZ = 23;
        public const double OldMechaX = 29, OldMechaZ = -22, OldMechaRot = 0;

        public static readonly RaidGoalDef[] Goals =
        {
            new RaidGoalDef { Id = RaidGoalId.Rare, Key = "rare", Name = "Find 2 rare parts", Desc = "Bring 2 rare parts out of the depot." },
            new RaidGoalDef { Id = RaidGoalId.Heavy, Key = "heavy", Name = "Haul 2 heavy items", Desc = "Bring 2 heavy parts or fuel cells out in a mecha." },
            new RaidGoalDef { Id = RaidGoalId.Fuel, Key = "fuel", Name = "Take 1 fuel cell", Desc = "Pull a fuel cell from the reactor and extract with it." },
            new RaidGoalDef { Id = RaidGoalId.Old, Key = "old", Name = "Take the old mecha", Desc = "Start the old mecha in the old bay, board it and extract." },
            new RaidGoalDef { Id = RaidGoalId.Extract, Key = "extract", Name = "Extract with any loot", Desc = "Get out with at least one loot item." },
        };

        private static RaidWallDef W(double x1, double z1, double x2, double z2, WallTone tone = WallTone.Depot, double h = -1)
            => new RaidWallDef { X1 = x1, Z1 = z1, X2 = x2, Z2 = z2, Tone = tone, H = h < 0 ? (tone == WallTone.Room ? 3.2 : 5) : h };

        public static readonly RaidWallDef[] Walls =
        {
            // Outer compound walls (gaps: north vent x 24.9..27.3, south gate x -3.5..3.5, west gate z -9..-3)
            W(-38, -36, 24.9, -36),
            W(27.3, -36, 38, -36),
            W(-38, 36, -3.5, 36),
            W(3.5, 36, 38, 36),
            W(-38, -36, -38, -9),
            W(-38, -3, -38, 36),
            W(38, -36, 38, 36),

            // Hangar row divider on x -18 (gates at z -26, -6, 12) and the hangar south wall
            W(-18, -36, -18, -29),
            W(-18, -23, -18, -9),
            W(-18, -3, -18, 9),
            W(-18, 15, -18, 22),
            W(-38, 22, -18, 22),
            // Bays split at z -16 and z 4
            W(-38, -16, -18, -16),
            W(-38, 4, -18, 4),

            // Old mech bay: x 18..38, z -36..-8 (wide gate opening z -24..-20)
            W(18, -36, 18, -24),
            W(18, -20, 18, -8),
            W(18, -8, 38, -8),

            // Reactor room: x 16..38, z 10..36 (wide gate opening z 21..25)
            W(16, 10, 16, 21),
            W(16, 25, 16, 36),
            W(16, 10, 38, 10),

            // Small room A: x -36..-29, z 24..31 (doorway on x -29, z 26.5..28.5)
            W(-36, 24, -29, 24, WallTone.Room),
            W(-36, 31, -29, 31, WallTone.Room),
            W(-36, 24, -36, 31, WallTone.Room),
            W(-29, 24, -29, 26.5, WallTone.Room),
            W(-29, 28.5, -29, 31, WallTone.Room),

            // Small room B: x -26..-19, z 25..32 (doorway on x -19, z 27.5..29.5)
            W(-26, 25, -19, 25, WallTone.Room),
            W(-26, 32, -19, 32, WallTone.Room),
            W(-26, 25, -26, 32, WallTone.Room),
            W(-19, 25, -19, 27.5, WallTone.Room),
            W(-19, 29.5, -19, 32, WallTone.Room),
        };

        public static readonly RaidDoorDef[] Doors =
        {
            new RaidDoorDef { X = -29, Z = 27.5, Along = "z", Width = 2, Tone = WallTone.Room },
            new RaidDoorDef { X = -19, Z = 28.5, Along = "z", Width = 2, Tone = WallTone.Room },
        };

        public static readonly RaidGateDef[] Gates =
        {
            new RaidGateDef { X = 0, Z = 36, Along = "x", Width = 7 },       // south wide gate
            new RaidGateDef { X = -38, Z = -6, Along = "z", Width = 6 },     // west wide gate
            new RaidGateDef { X = -18, Z = -26, Along = "z", Width = 6 },    // hangar bay 1 gate
            new RaidGateDef { X = -18, Z = -6, Along = "z", Width = 6 },     // hangar bay 2 gate
            new RaidGateDef { X = -18, Z = 12, Along = "z", Width = 6 },     // hangar bay 3 gate
            new RaidGateDef { X = 18, Z = -22, Along = "z", Width = 4 },     // old mech bay gate
            new RaidGateDef { X = 16, Z = 23, Along = "z", Width = 4 },      // reactor room gate
        };

        public static readonly RaidVentDef[] Vents = { new RaidVentDef { X = 26.1, Z1 = -45, Z2 = -29 } };

        public static readonly RaidExitDef[] Exits =
        {
            new RaidExitDef { Id = "small1", Kind = RaidExitKind.Small, Name = "Small Exit West", X = -46, Z = 52 },
            new RaidExitDef { Id = "small2", Kind = RaidExitKind.Small, Name = "Small Exit East", X = 46, Z = 52 },
            new RaidExitDef { Id = "heavy", Kind = RaidExitKind.Heavy, Name = "Heavy Exit", X = 0, Z = 50 },
        };

        public static readonly RaidSpawnDef[] SpawnsFoot =
        {
            new RaidSpawnDef { X = 16, Z = -50 },
            new RaidSpawnDef { X = -50, Z = -46 },
            new RaidSpawnDef { X = -16, Z = -50 },
            new RaidSpawnDef { X = 50, Z = -46 },
            new RaidSpawnDef { X = 50, Z = 26 },
            new RaidSpawnDef { X = -50, Z = 26 },
        };

        public static readonly RaidSpawnDef[] SpawnsMecha =
        {
            new RaidSpawnDef { X = 34, Z = 48 },
            new RaidSpawnDef { X = -34, Z = 48 },
        };

        private static RaidCoverDef C(CoverKind kind, double x, double z, double rot, double w, double d, double h)
            => new RaidCoverDef { Kind = kind, X = x, Z = z, Rot = rot, W = w, D = d, H = h };

        public static readonly RaidCoverDef[] Cover =
        {
            // Outer yard
            C(CoverKind.Tower, -52, -52, 0, 4.8, 4.8, 8),
            C(CoverKind.Tower, 52, -52, 0, 4.8, 4.8, 8),
            C(CoverKind.Tower, -52, 52, 0, 4.8, 4.8, 8),
            C(CoverKind.Tower, 52, 52, 0, 4.8, 4.8, 8),
            C(CoverKind.Crates, 20, -48, 0.3, 3, 3, 3),
            C(CoverKind.Crates, -20, -48, -0.2, 3, 3, 3),
            C(CoverKind.Crates, -48, -40, 0.4, 3, 3, 3),
            C(CoverKind.Crates, 48, -40, -0.35, 3, 3, 3),
            C(CoverKind.Crates, 48, 22, 0.2, 3, 3, 3),
            C(CoverKind.Crates, -48, 22, -0.25, 3, 3, 3),
            C(CoverKind.Tank, 16, 44, 0, 5, 2.2, 2.4),
            C(CoverKind.Tank, -16, 44, 0, 5, 2.2, 2.4),
            C(CoverKind.Tank, 46, -16, Math.PI / 2, 5, 2.2, 2.4),
            C(CoverKind.Tank, -46, -16, Math.PI / 2, 5, 2.2, 2.4),
            C(CoverKind.BrokenWall, 8, 44, 0.15, 4, 0.8, 2.6),
            C(CoverKind.BrokenWall, -8, 44, -0.15, 4, 0.8, 2.6),
            C(CoverKind.BrokenWall, 4, -47, 0.3, 4, 0.8, 2.6),
            C(CoverKind.Pipe, 40, 30, 0.3, 7, 1.2, 1.1),
            C(CoverKind.Pipe, -40, 30, -0.3, 7, 1.2, 1.1),

            // Central yard and east pocket
            C(CoverKind.Crates, 7, 28, 0.3, 3, 3, 3),
            C(CoverKind.Crates, -8, 30, -0.2, 3, 3, 3),
            C(CoverKind.Crates, 8, 8, 0.4, 3, 3, 3),
            C(CoverKind.Crates, -7, 2, -0.3, 3, 3, 3),
            C(CoverKind.Crates, 9, -12, 0.25, 3, 3, 3),
            C(CoverKind.Crates, -8, -18, -0.15, 3, 3, 3),
            C(CoverKind.Crates, 5, -28, 0.35, 3, 3, 3),
            C(CoverKind.Crates, -9, -32, -0.4, 3, 3, 3),
            C(CoverKind.Crates, 30, -1, 0.3, 3, 3, 3),
            C(CoverKind.Crates, 31, 5, -0.25, 3, 3, 3),
            C(CoverKind.Tank, -12, 16, 0, 5, 2.2, 2.4),
            C(CoverKind.Tank, 12, -2, Math.PI / 2, 5, 2.2, 2.4),
            C(CoverKind.Tank, 22, -5, 0, 5, 2.2, 2.4),
            C(CoverKind.BrokenWall, 4, 16, 0.4, 4, 0.8, 2.6),
            C(CoverKind.BrokenWall, -6, -8, -0.3, 4, 0.8, 2.6),
            C(CoverKind.BrokenWall, -10, 22, 0.2, 4, 0.8, 2.6),
            C(CoverKind.Pipe, 6, -20, 0.2, 7, 1.2, 1.1),
            C(CoverKind.Pipe, 24, 6, Math.PI / 2, 7, 1.2, 1.1),
            C(CoverKind.Catwalk, 13, 12, 0, 7, 2.2, 3),
            C(CoverKind.Ramp, 8.6, 12, 0, 3.2, 2.2, 1.6),

            // Hangar row
            C(CoverKind.Dummy, -29, -31, 0.2, 2.4, 2.4, 0),
            C(CoverKind.Dummy, -29, -12, -0.3, 2.4, 2.4, 0),
            C(CoverKind.Dummy, -29, 17, 0.15, 2.4, 2.4, 0),
            C(CoverKind.Crates, -24, -33, 0.3, 3, 3, 3),
            C(CoverKind.Crates, -33, -23, -0.25, 3, 3, 3),
            C(CoverKind.Crates, -24, -13, 0.2, 3, 3, 3),
            C(CoverKind.Crates, -33, 1, 0.3, 3, 3, 3),
            C(CoverKind.Crates, -24, 8, 0.25, 3, 3, 3),
            C(CoverKind.Crates, -33, 19.5, -0.3, 3, 3, 3),
            C(CoverKind.Tank, -23, 2, 0, 5, 2.2, 2.4),
            C(CoverKind.Tank, -22, 18.5, Math.PI / 2, 5, 2.2, 2.4),
            C(CoverKind.BrokenWall, -23, -22, 0.3, 4, 0.8, 2.6),
            C(CoverKind.Pipe, -25, -18, 0, 7, 1.2, 1.1),

            // Reactor room
            C(CoverKind.Crates, 19, 14, 0.3, 3, 3, 3),
            C(CoverKind.Crates, 35, 34, -0.25, 3, 3, 3),
            C(CoverKind.Tank, 34, 13, 0, 5, 2.2, 2.4),
            C(CoverKind.Pipe, 20, 31, 1.2, 7, 1.2, 1.1),

            // Old mech bay
            C(CoverKind.Crates, 34, -11, 0.3, 3, 3, 3),
            C(CoverKind.Crates, 21, -33, -0.2, 3, 3, 3),
            C(CoverKind.Tank, 35, -31, 0, 5, 2.2, 2.4),
            C(CoverKind.BrokenWall, 33, -16, 0.5, 4, 0.8, 2.6),
            C(CoverKind.Pipe, 21, -15, Math.PI / 2, 7, 1.2, 1.1),
        };

        public static readonly RaidZoneDef[] Zones =
        {
            new RaidZoneDef { Id = RaidZoneId.Vent, Name = "Vent", Rects = new[] { new Rect(24.9, -45, 27.3, -29) } },
            new RaidZoneDef { Id = RaidZoneId.Rooms, Name = "Small Rooms", Rects = new[] { new Rect(-36, 24, -29, 31), new Rect(-26, 25, -19, 32) } },
            new RaidZoneDef { Id = RaidZoneId.Reactor, Name = "Reactor Room", Rects = new[] { new Rect(16, 10, 38, 36) } },
            new RaidZoneDef { Id = RaidZoneId.OldBay, Name = "Old Mech Bay", Rects = new[] { new Rect(18, -36, 38, -8) } },
            new RaidZoneDef { Id = RaidZoneId.Hangars, Name = "Hangar Row", Rects = new[] { new Rect(-38, -36, -18, 22) } },
            new RaidZoneDef { Id = RaidZoneId.Yard, Name = "Central Yard", Rects = new[] { new Rect(-18, -36, 38, 36) } },
            new RaidZoneDef { Id = RaidZoneId.Outer, Name = "Outer Yard", Rects = new[] { new Rect(-60, -60, 60, 60) } },
        };

        public static readonly Dictionary<LootKind, LootMeta> LootMeta = new Dictionary<LootKind, LootMeta>
        {
            { LootKind.Common, new LootMeta { Name = "Common Part", HeavyBag = false, Colour = "#e8c547" } },
            { LootKind.Rare, new LootMeta { Name = "Rare Part", HeavyBag = false, Colour = "#f08a2a" } },
            { LootKind.Heavy, new LootMeta { Name = "Heavy Part", HeavyBag = true, Colour = "#e05a2a" } },
            { LootKind.Fuel, new LootMeta { Name = "Fuel Cell", HeavyBag = true, Colour = "#ffffff" } },
        };

        public static RaidBlocker[] Blockers { get; private set; }
        public static RaidLootDef[] Loot { get; private set; }
        public static RaidAiSpawnDef[] AiSpawns { get; private set; }
        private static bool _oldMechaBlockerOn = true;

        static RaidData()
        {
            BuildBlockers();
            Loot = GenerateLoot();
            AiSpawns = BuildAiSpawns();
        }

        private static void BuildBlockers()
        {
            var list = new List<RaidBlocker>();
            foreach (var w in Walls)
            {
                double t = w.Tone == WallTone.Room ? 0.4 : 0.8;
                if (w.Z1 == w.Z2)
                    list.Add(new RaidBlocker { X = (w.X1 + w.X2) / 2, Z = w.Z1, Hw = Math.Abs(w.X2 - w.X1) / 2, Hd = t / 2, Rot = 0, H = w.H });
                else
                    list.Add(new RaidBlocker { X = w.X1, Z = (w.Z1 + w.Z2) / 2, Hw = t / 2, Hd = Math.Abs(w.Z2 - w.Z1) / 2, Rot = 0, H = w.H });
            }
            // Vent side walls
            list.Add(RectBlocker(24.9, -45, 25.2, -29, false, 2.2));
            list.Add(RectBlocker(27.0, -45, 27.3, -29, false, 2.2));
            // Reactor core
            list.Add(new RaidBlocker { X = ReactorX, Z = ReactorZ, Hw = 1.3, Hd = 1.3, Rot = 0, H = 5 });
            // Old mecha dummy (toggled off while the old mecha is driven)
            list.Add(new RaidBlocker { X = OldMechaX, Z = OldMechaZ, Hw = 1.2, Hd = 1.2, Rot = 0, H = 3.6, Id = "oldmecha" });
            // Blocking cover
            foreach (var c in Cover)
            {
                bool blocks = c.Kind != CoverKind.Catwalk && c.Kind != CoverKind.Ramp;
                if (!blocks) continue;
                list.Add(new RaidBlocker { X = c.X, Z = c.Z, Hw = c.W / 2, Hd = c.D / 2, Rot = c.Rot, H = c.H });
            }
            // Foot-only blockers: the vent tunnel and the two small doorways
            list.Add(RectBlocker(24.9, -45, 27.3, -29, true, 2.2));
            list.Add(RectBlocker(-29.6, 26.5, -28.4, 28.5, true, 3.2));
            list.Add(RectBlocker(-19.6, 27.5, -18.4, 29.5, true, 3.2));
            Blockers = list.ToArray();
        }

        private static RaidBlocker RectBlocker(double x1, double z1, double x2, double z2, bool mechaOnly = false, double h = 99)
            => new RaidBlocker { X = (x1 + x2) / 2, Z = (z1 + z2) / 2, Hw = Math.Abs(x2 - x1) / 2, Hd = Math.Abs(z2 - z1) / 2, Rot = 0, H = h, MechaOnly = mechaOnly };

        public static void SetOldMechaBlocker(bool on)
        {
            _oldMechaBlockerOn = on;
        }

        public static bool RaidBlocked(double x, double z, double r, MoveMode mode)
        {
            double limit = RaidProps.MapSizeMeters / 2 - 0.5 - r;
            if (Math.Abs(x) > limit || Math.Abs(z) > limit) return true;
            foreach (var b in Blockers)
            {
                if (b.MechaOnly && mode != MoveMode.Mecha) continue;
                if (b.Id == "oldmecha" && !_oldMechaBlockerOn) continue;
                double dx = x - b.X;
                double dz = z - b.Z;
                double c = Math.Cos(b.Rot);
                double s = Math.Sin(b.Rot);
                double lx = dx * c - dz * s;
                double lz = dx * s + dz * c;
                double qx = Math.Max(Math.Abs(lx) - b.Hw, 0);
                double qz = Math.Max(Math.Abs(lz) - b.Hd, 0);
                if (qx * qx + qz * qz < r * r) return true;
            }
            return false;
        }

        // Camera test: keep the camera in front of a wall or a tall prop, but let it look over a
        // low crate, tank or pipe when the camera ray is above its top. The camera uses the foot line.
        public static bool RaidCameraBlocked(double x, double z, double y, double r = 0.45)
        {
            foreach (var b in Blockers)
            {
                if (b.MechaOnly) continue;
                if (b.Id == "oldmecha" && !_oldMechaBlockerOn) continue;
                if (y > b.H) continue;
                double dx = x - b.X;
                double dz = z - b.Z;
                double c = Math.Cos(b.Rot);
                double s = Math.Sin(b.Rot);
                double lx = dx * c - dz * s;
                double lz = dx * s + dz * c;
                double qx = Math.Max(Math.Abs(lx) - b.Hw, 0);
                double qz = Math.Max(Math.Abs(lz) - b.Hd, 0);
                if (qx * qx + qz * qz < r * r) return true;
            }
            return false;
        }

        public static RaidZoneId RaidZoneAt(double x, double z)
        {
            foreach (var zn in Zones)
                foreach (var r in zn.Rects)
                    if (x >= r.X1 && x <= r.X2 && z >= r.Z1 && z <= r.Z2) return zn.Id;
            return RaidZoneId.Outer;
        }

        public static string RaidZoneName(RaidZoneId id)
        {
            foreach (var z in Zones) if (z.Id == id) return z.Name;
            return "Outer Yard";
        }

        public static RaidGoalDef GoalDef(RaidGoalId id)
        {
            foreach (var g in Goals) if (g.Id == id) return g;
            return Goals[0];
        }

        // ---- Loot (same seeded random as src/data/raid.ts) ----

        public sealed class Mulberry32
        {
            private uint _a;
            public Mulberry32(uint seed) { _a = seed; }
            public double Next()
            {
                unchecked
                {
                    _a += 0x6d2b79f5u;
                    uint t0 = _a;
                    uint t = (uint)((int)(t0 ^ (t0 >> 15)) * (int)(t0 | 1u));
                    t ^= t + (uint)((int)(t ^ (t >> 7)) * (int)(t | 61u));
                    return (t ^ (t >> 14)) / 4294967296.0;
                }
            }
        }

        private static double JsRound(double v) => Math.Floor(v + 0.5);

        private struct LootPlanRow
        {
            public RaidZoneId Area;
            public LootKind Kind;
            public int Count;
            public LootPlanRow(RaidZoneId a, LootKind k, int c) { Area = a; Kind = k; Count = c; }
        }

        private static readonly LootPlanRow[] LootPlan =
        {
            new LootPlanRow(RaidZoneId.Outer, LootKind.Common, 20),
            new LootPlanRow(RaidZoneId.Yard, LootKind.Common, 14),
            new LootPlanRow(RaidZoneId.Hangars, LootKind.Common, 9),
            new LootPlanRow(RaidZoneId.Rooms, LootKind.Common, 6),
            new LootPlanRow(RaidZoneId.OldBay, LootKind.Common, 6),
            new LootPlanRow(RaidZoneId.Reactor, LootKind.Common, 3),
            new LootPlanRow(RaidZoneId.Vent, LootKind.Common, 2),
            new LootPlanRow(RaidZoneId.Hangars, LootKind.Rare, 6),
            new LootPlanRow(RaidZoneId.OldBay, LootKind.Rare, 2),
            new LootPlanRow(RaidZoneId.Reactor, LootKind.Rare, 3),
            new LootPlanRow(RaidZoneId.Rooms, LootKind.Rare, 1),
            new LootPlanRow(RaidZoneId.Yard, LootKind.Heavy, 2),
            new LootPlanRow(RaidZoneId.Hangars, LootKind.Heavy, 3),
            new LootPlanRow(RaidZoneId.Reactor, LootKind.Heavy, 3),
            new LootPlanRow(RaidZoneId.Reactor, LootKind.Fuel, 3),
        };

        private static RaidLootDef[] GenerateLoot()
        {
            var rnd = new Mulberry32(20261224);
            var outList = new List<RaidLootDef>();
            var counters = new Dictionary<LootKind, int> { { LootKind.Common, 0 }, { LootKind.Rare, 0 }, { LootKind.Heavy, 0 }, { LootKind.Fuel, 0 } };
            var spawns = new List<RaidSpawnDef>();
            spawns.AddRange(SpawnsFoot);
            spawns.AddRange(SpawnsMecha);

            bool SpotOk(double x, double z)
            {
                if (Math.Abs(x) > 57 || Math.Abs(z) > 57) return false;
                if (RaidBlocked(x, z, 0.6, MoveMode.Foot)) return false;
                if (Math.Sqrt((x - OldMechaX) * (x - OldMechaX) + (z - OldMechaZ) * (z - OldMechaZ)) < 3.6) return false;
                foreach (var e in Exits)
                    if (Math.Sqrt((x - e.X) * (x - e.X) + (z - e.Z) * (z - e.Z)) < 6) return false;
                foreach (var s in spawns)
                    if (Math.Sqrt((x - s.X) * (x - s.X) + (z - s.Z) * (z - s.Z)) < 4) return false;
                foreach (var l in outList)
                    if (Math.Sqrt((x - l.X) * (x - l.X) + (z - l.Z) * (z - l.Z)) < 2.6) return false;
                return true;
            }

            foreach (var plan in LootPlan)
            {
                int placed = 0;
                for (int tries = 0; tries < 20000 && placed < plan.Count; tries++)
                {
                    double x, z;
                    if (plan.Area == RaidZoneId.Vent)
                    {
                        x = 25.8 + rnd.Next() * 0.6;
                        z = -44 + rnd.Next() * 14;
                    }
                    else if (plan.Kind == LootKind.Fuel)
                    {
                        double a = rnd.Next() * Math.PI * 2;
                        double r = 4.8 + rnd.Next() * 2.8;
                        x = ReactorX + Math.Cos(a) * r;
                        z = ReactorZ + Math.Sin(a) * r;
                        if (RaidZoneAt(x, z) != RaidZoneId.Reactor) continue;
                    }
                    else
                    {
                        Rect[] rects = null;
                        foreach (var zn in Zones) if (zn.Id == plan.Area) rects = zn.Rects;
                        var r = rects[(int)Math.Floor(rnd.Next() * rects.Length)];
                        double inset = plan.Area == RaidZoneId.Outer ? 2 : 0.9;
                        x = r.X1 + inset + rnd.Next() * Math.Max(0.1, r.X2 - r.X1 - inset * 2);
                        z = r.Z1 + inset + rnd.Next() * Math.Max(0.1, r.Z2 - r.Z1 - inset * 2);
                        if (RaidZoneAt(x, z) != plan.Area) continue;
                    }
                    if (!SpotOk(x, z)) continue;
                    counters[plan.Kind]++;
                    string kindKey = LootKey(plan.Kind);
                    outList.Add(new RaidLootDef
                    {
                        Id = kindKey + "-" + counters[plan.Kind].ToString("00"),
                        Kind = plan.Kind,
                        X = JsRound(x * 100) / 100,
                        Z = JsRound(z * 100) / 100,
                    });
                    placed++;
                }
            }
            return outList.ToArray();
        }

        public static string LootKey(LootKind k) => k switch
        {
            LootKind.Common => "common",
            LootKind.Rare => "rare",
            LootKind.Heavy => "heavy",
            _ => "fuel",
        };

        private static RaidAiSpawnDef Ai(string id, RaidAiSize size, RaidZoneId zone, double x, double z, params double[][] route)
        {
            var pts = new Vec2[route.Length];
            for (int i = 0; i < route.Length; i++) pts[i] = new Vec2(route[i][0], route[i][1]);
            return new RaidAiSpawnDef { Id = id, Size = size, Zone = zone, X = x, Z = z, Route = pts };
        }

        private static RaidAiSpawnDef[] BuildAiSpawns()
        {
            // 24 agents, 12 active at once. Routes stay out of spawns and the vent; one small guard is in each small
            // room and one big guard is in the old bay.
            return new[]
            {
                // Outer yard (5) and small rooms (2) — same order as src/data/raid.ts
                Ai("ai-25", RaidAiSize.Small, RaidZoneId.Rooms, -32.5, 27.5, new[] { -32.5, 27.5 }, new[] { -30.5, 26.0 }, new[] { -33.5, 29.5 }),
                Ai("ai-02", RaidAiSize.Big, RaidZoneId.Outer, 50, -20, new[] { 50.0, -20.0 }, new[] { 50.0, -10.0 }, new[] { 54.0, -16.0 }),
                Ai("ai-03", RaidAiSize.Small, RaidZoneId.Outer, -4, 53, new[] { -4.0, 53.0 }, new[] { 6.0, 53.0 }, new[] { 0.0, 56.0 }),
                Ai("ai-26", RaidAiSize.Small, RaidZoneId.Rooms, -22.5, 28.5, new[] { -22.5, 28.5 }, new[] { -20.5, 27.0 }, new[] { -23.5, 30.5 }),
                Ai("ai-05", RaidAiSize.Small, RaidZoneId.Outer, 8, 48, new[] { 8.0, 48.0 }, new[] { -6.0, 48.0 }),
                Ai("ai-06", RaidAiSize.Big, RaidZoneId.Outer, 46, -6, new[] { 46.0, -6.0 }, new[] { 42.0, -2.0 }, new[] { 44.0, -10.0 }),
                Ai("ai-24", RaidAiSize.Small, RaidZoneId.Outer, 0, 44, new[] { 0.0, 44.0 }, new[] { 4.0, 54.0 }, new[] { -4.0, 50.0 }),
                // Central yard and east pocket (9)
                Ai("ai-07", RaidAiSize.Small, RaidZoneId.Yard, 0, -30, new[] { 0.0, -30.0 }, new[] { 0.0, -24.0 }, new[] { -10.0, -24.0 }),
                Ai("ai-08", RaidAiSize.Big, RaidZoneId.Yard, -10, 12, new[] { -10.0, 12.0 }, new[] { -4.0, 10.0 }, new[] { -10.0, 6.0 }),
                Ai("ai-09", RaidAiSize.Small, RaidZoneId.Yard, 13, -10, new[] { 13.0, -10.0 }, new[] { 4.0, -8.0 }, new[] { 14.0, -16.0 }),
                Ai("ai-10", RaidAiSize.Big, RaidZoneId.Yard, 22, 0, new[] { 22.0, 0.0 }, new[] { 26.0, 4.0 }, new[] { 20.0, 6.0 }),
                Ai("ai-11", RaidAiSize.Big, RaidZoneId.Yard, -4, 24, new[] { -4.0, 24.0 }, new[] { 2.0, 22.0 }, new[] { 2.0, 28.0 }),
                Ai("ai-12", RaidAiSize.Big, RaidZoneId.Yard, -2, -18, new[] { -2.0, -18.0 }, new[] { 4.0, -14.0 }, new[] { -4.0, -12.0 }),
                Ai("ai-21", RaidAiSize.Small, RaidZoneId.Yard, 14, 28, new[] { 14.0, 28.0 }, new[] { 10.0, 30.0 }, new[] { 16.0, 26.0 }),
                Ai("ai-22", RaidAiSize.Small, RaidZoneId.Yard, 8, 4, new[] { 8.0, 4.0 }, new[] { 14.0, 2.0 }, new[] { 4.0, 6.0 }),
                Ai("ai-23", RaidAiSize.Small, RaidZoneId.Yard, -12, -4, new[] { -12.0, -4.0 }, new[] { -8.0, -2.0 }, new[] { -14.0, 2.0 }),
                // Hangar row (4)
                Ai("ai-13", RaidAiSize.Small, RaidZoneId.Hangars, -27, -27, new[] { -27.0, -27.0 }, new[] { -32.0, -28.0 }, new[] { -34.0, -18.0 }),
                Ai("ai-14", RaidAiSize.Big, RaidZoneId.Hangars, -27, -8, new[] { -27.0, -8.0 }, new[] { -34.0, -8.0 }, new[] { -27.0, -4.0 }),
                Ai("ai-15", RaidAiSize.Big, RaidZoneId.Hangars, -28, 13, new[] { -28.0, 13.0 }, new[] { -26.0, 13.0 }, new[] { -26.0, 16.0 }),
                Ai("ai-16", RaidAiSize.Small, RaidZoneId.Hangars, -24, 13, new[] { -24.0, 13.0 }, new[] { -20.0, 13.0 }, new[] { -24.0, 18.0 }),
                // Reactor room (3)
                Ai("ai-17", RaidAiSize.Big, RaidZoneId.Reactor, 22, 18, new[] { 22.0, 18.0 }, new[] { 26.0, 18.0 }, new[] { 22.0, 23.0 }),
                Ai("ai-18", RaidAiSize.Big, RaidZoneId.Reactor, 20, 22, new[] { 20.0, 22.0 }, new[] { 22.0, 18.0 }, new[] { 20.0, 26.0 }),
                Ai("ai-19", RaidAiSize.Small, RaidZoneId.Reactor, 25, 15, new[] { 25.0, 15.0 }, new[] { 26.0, 15.0 }, new[] { 25.0, 19.0 }),
                // Old mech bay (1) — behind the tank in the south-east corner, so the old mecha start stays safe
                Ai("ai-20", RaidAiSize.Big, RaidZoneId.OldBay, 34, -34, new[] { 34.0, -34.0 }, new[] { 35.5, -33.5 }, new[] { 36.0, -34.0 }),
            };
        }
    }
}

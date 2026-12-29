// Raid map definitions for the seven Sable-Wake raid maps (T23).
// Source: planning/Maps.md, planning/Raid.md, SCRAPYARD_CIRCUIT_RAID_DESIGN.md section 6 and Step 12.
// Plain C#, no UnityEngine types. Shared tables stay in Breachline.Rules.RaidRules.

using System;
using System.Collections.Generic;
using Breachline.Rules;

namespace Breachline.Raid
{
    /// <summary>One of the seven raid maps: floor, spot pool, enemies and trait flags.</summary>
    public class RaidMapDef
    {
        public string key;
        public string name;
        public int floorWidth = 90;
        public int floorDepth = 90;
        public int spots = 12;          // candidate room spots
        public int armorySpots = 8;     // spots that allow an armory
        public int motorPoolSpots = 6;  // spots that allow a motor pool

        public int raiders;
        public int goblins;
        public int klowns;
        public int creatures;
        public int turrets;
        public int bosses;
        public int traderStalls;

        public bool fortified;       // Raiders Base: 2 armories always
        public bool crowded;         // Cyberpunk City: vaults >= 30 m apart; hot exfil at 10:00
        public bool rareParts;       // Mad Scientist's Lab: secondary vault main roll is always a Rare mech part
        public bool lowRisk;         // Goblin Town: standard exfil 01:30-16:00; 2 side rooms are trader stalls
        public bool bossVault;       // Dungeon: boss in the primary vault room; container locked until it dies
        public bool klownTwist;      // Klown Funhouse: at 06:00 standard and quiet close, hot opens

        public double minVaultDistance = RaidMapRules.MinVaultDistance;
        public int looseCrates = 10;
        public int raiderSpawns = RaidMapRules.RaiderCount;

        public int EnemyCount => raiders + goblins + klowns + creatures + turrets + bosses;
    }

    /// <summary>A fixed enemy position for a map (kind and floor point).</summary>
    public class RaidSpawn
    {
        public EnemyKind kind;
        public double x;
        public double z;

        public RaidSpawn(EnemyKind kind, double x, double z)
        {
            this.kind = kind;
            this.x = x;
            this.z = z;
        }
    }

    public static class RaidMaps
    {
        public const double KlownTwistSeconds = 360;          // 06:00
        public const double Variant3HotOpenSeconds = 900;     // 15:00
        public const double CyberpunkHotOpenSeconds = 600;    // 10:00
        public const double GoblinStandardOpenSeconds = 90;   // 01:30
        public const double GoblinStandardCloseSeconds = 960; // 16:00

        // Spawn anchors: 12 points on a 43 m ring at 30 degree steps. The 6 farthest from the
        // primary vault door are the raider spawns (nearest stays 50 m or more away from every
        // spot, inner ring included; Step 12 test).
        public const double SpawnAnchorRadius = 43;
        public const int SpawnAnchorCount = 12;
        public const double TurretRadiusNear = 20;
        public const double TurretRadiusFar = 22;

        public static readonly RaidMapDef MechaDepot = new RaidMapDef
        {
            key = "mecha-depot", name = "Mecha Depot",
            floorWidth = 90, floorDepth = 90, spots = 12, armorySpots = 8, motorPoolSpots = 6,
            raiders = 6,
        };

        public static readonly RaidMapDef RaidersBase = new RaidMapDef
        {
            key = "raiders-base", name = "Raiders Base",
            floorWidth = 90, floorDepth = 90, spots = 14, armorySpots = 10, motorPoolSpots = 7,
            raiders = 8, turrets = 4, fortified = true,
        };

        public static readonly RaidMapDef CyberpunkCity = new RaidMapDef
        {
            key = "cyberpunk-city", name = "Cyberpunk City",
            floorWidth = 120, floorDepth = 90, spots = 18, armorySpots = 12, motorPoolSpots = 9,
            raiders = 10, turrets = 2, crowded = true,
            minVaultDistance = RaidMapRules.CyberpunkMinVaultDistance,
        };

        public static readonly RaidMapDef MadScientistLab = new RaidMapDef
        {
            key = "mad-scientist-lab", name = "Mad Scientist's Lab",
            floorWidth = 90, floorDepth = 90, spots = 12, armorySpots = 8, motorPoolSpots = 6,
            raiders = 4, creatures = 4, rareParts = true,
        };

        public static readonly RaidMapDef GoblinTown = new RaidMapDef
        {
            key = "goblin-town", name = "Goblin Town",
            floorWidth = 90, floorDepth = 90, spots = 14, armorySpots = 10, motorPoolSpots = 6,
            goblins = 10, lowRisk = true, traderStalls = 2,
        };

        public static readonly RaidMapDef Dungeon = new RaidMapDef
        {
            key = "dungeon", name = "Dungeon",
            floorWidth = 90, floorDepth = 120, spots = 16, armorySpots = 11, motorPoolSpots = 8,
            creatures = 6, bosses = 1, bossVault = true,
        };

        // 10 spots on a 36 m ring: three vaults can sit 72 degrees apart (chord 42.3 m), so the
        // normal 40 m vault gap also holds for variant 2 on this map (checked in RaidMapSelfTest).
        public static readonly RaidMapDef KlownFunhouse = new RaidMapDef
        {
            key = "klown-playground", name = "Klown Playground + Funhouse",
            floorWidth = 90, floorDepth = 90, spots = 10, armorySpots = 7, motorPoolSpots = 5,
            klowns = 6, klownTwist = true,
        };

        public static readonly RaidMapDef[] All =
        {
            MechaDepot, RaidersBase, CyberpunkCity, MadScientistLab, GoblinTown, Dungeon, KlownFunhouse,
        };

        public static RaidMapDef Get(string key)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].key == key) return All[i];
            return null;
        }

        // ----- Trait numbers and exfil times -----

        public static double StandardOpenTime(RaidMapDef map)
        {
            return map != null && map.lowRisk ? GoblinStandardOpenSeconds : RaidRules.StandardOpenSeconds;
        }

        public static double StandardCloseTime(RaidMapDef map)
        {
            double close = map != null && map.lowRisk ? GoblinStandardCloseSeconds : RaidRules.StandardCloseSeconds;
            if (map != null && map.klownTwist && close > KlownTwistSeconds) close = KlownTwistSeconds;
            return close;
        }

        /// <summary>Hot exfil opens at 12:00; Cyberpunk City at 10:00; Klown Funhouse at 06:00; variant 3 at 15:00.</summary>
        public static double HotOpenTime(RaidMapDef map, int variant)
        {
            if (variant == 3) return Variant3HotOpenSeconds;
            if (map == null) return RaidRules.HotOpenSeconds;
            if (map.crowded) return CyberpunkHotOpenSeconds;
            if (map.klownTwist) return KlownTwistSeconds;
            return RaidRules.HotOpenSeconds;
        }

        /// <summary>Exfil open state with map traits and variants. Variant 3 wins over every map trait.</summary>
        public static bool ExfilOpen(RaidMapDef map, ExfilType type, double time, bool primaryVaultOpened, int variant)
        {
            if (time < 0 || time >= RaidRules.RaidSeconds) return false;
            switch (type)
            {
                case ExfilType.Standard:
                    return time >= StandardOpenTime(map) && time < StandardCloseTime(map);
                case ExfilType.Quiet:
                    if (map != null && map.klownTwist) return time < KlownTwistSeconds;
                    return true;
                default:
                    if (variant == 3) return time >= Variant3HotOpenSeconds;
                    if (primaryVaultOpened) return true;
                    return time >= HotOpenTime(map, variant);
            }
        }

        /// <summary>True on the raid where the Klown twist closes the standard and quiet exfils.</summary>
        public static bool ExfilClosedByTwist(RaidMapDef map, double time)
        {
            return map != null && map.klownTwist && time >= KlownTwistSeconds && time < RaidRules.RaidSeconds;
        }

        /// <summary>Briefing trait line. Empty for no trait.</summary>
        public static string TraitLine(RaidMapDef map, int variant)
        {
            if (map == null) return "";
            string trait = "";
            if (map.fortified) trait = "Fortified: 2 armories always";
            else if (map.crowded) trait = "Crowded: vaults 30 m apart; hot exfil 10:00";
            else if (map.rareParts) trait = "Rare parts: secondary vault main roll is a Rare mech part";
            else if (map.lowRisk) trait = "Low risk: standard exfil 01:30-16:00; 2 trader stalls";
            else if (map.bossVault) trait = "Boss: boss in the primary vault room; container locked until it dies";
            else if (map.klownTwist) trait = "Twist: at 06:00 standard and quiet close, hot opens";
            if (variant == 1) return trait.Length > 0 ? trait + " / Variant 1: 2 armories, 0 motor pools" : "Variant 1: 2 armories, 0 motor pools";
            if (variant == 2) return trait.Length > 0 ? trait + " / Variant 2: 2 secondary vaults" : "Variant 2: 2 secondary vaults";
            if (variant == 3) return trait.Length > 0 ? trait + " / Variant 3: 2 motor pools; hot exfil at 15:00" : "Variant 3: 2 motor pools; hot exfil at 15:00";
            return trait;
        }

        // ----- Candidate spots and enemy spawn points -----

        /// <summary>
        /// Candidate room spots on one ring (like the Mecha Depot spots in raid-maps.json).
        /// Every pair is at least 15 m apart (RaidMapRules.MinSpotSpacing) and every spot is
        /// inside its floor with a 1 m margin. Armory allowed spots are the first armorySpots
        /// spots; motor pool allowed spots are the first motorPoolSpots spots; vaults and side
        /// rooms can use any spot.
        /// </summary>
        public static MapSpot[] Spots(RaidMapDef map)
        {
            int n = map != null ? map.spots : 12;
            double radius;
            switch (n)
            {
                case 10: radius = 36; break;   // chord 22.2 m
                case 12: radius = 36; break;   // chord 18.6 m (same ring as raid-maps.json)
                case 14: radius = 36; break;   // chord 16.0 m
                case 16: radius = 39; break;   // chord 15.2 m
                default: radius = 43.5; break; // 18 spots, chord 15.1 m
            }
            var list = new MapSpot[n];
            for (int i = 0; i < n; i++)
            {
                double a = i * (2 * Math.PI / n);
                list[i] = new MapSpot(i, Math.Round(Math.Cos(a) * radius, 3), Math.Round(Math.Sin(a) * radius, 3));
            }
            return list;
        }

        /// <summary>12 enemy spawn anchors on a 43 m ring at 30 degree steps (starting at 15 degrees).</summary>
        public static MapSpot[] SpawnAnchors()
        {
            var list = new MapSpot[SpawnAnchorCount];
            for (int i = 0; i < SpawnAnchorCount; i++)
            {
                double a = (15 + i * (360.0 / SpawnAnchorCount)) * Math.PI / 180.0;
                list[i] = new MapSpot(i, Math.Round(Math.Cos(a) * SpawnAnchorRadius, 3), Math.Round(Math.Sin(a) * SpawnAnchorRadius, 3));
            }
            return list;
        }

        /// <summary>Fixed enemy positions for a map. The Dungeon boss spawns in the vault room, so it has no fixed point.</summary>
        public static List<RaidSpawn> EnemySpawns(RaidMapDef map)
        {
            var list = new List<RaidSpawn>();
            if (map == null) return list;
            MapSpot[] anchors = SpawnAnchors();
            int at = 0;
            for (int i = 0; i < map.raiders; i++) AddAtAnchor(list, EnemyKind.Raider, anchors, ref at);
            for (int i = 0; i < map.goblins; i++) AddAtAnchor(list, EnemyKind.Goblin, anchors, ref at);
            for (int i = 0; i < map.klowns; i++) AddAtAnchor(list, EnemyKind.Klown, anchors, ref at);
            for (int i = 0; i < map.creatures; i++) AddAtAnchor(list, EnemyKind.Creature, anchors, ref at);

            if (map.turrets > 0)
            {
                double radius = map.turrets >= 4 ? TurretRadiusNear : TurretRadiusFar;
                double start = map.turrets >= 4 ? 45 : 90;
                double step = 360.0 / map.turrets;
                for (int i = 0; i < map.turrets; i++)
                {
                    double a = (start + i * step) * Math.PI / 180.0;
                    list.Add(new RaidSpawn(EnemyKind.Turret, Math.Round(Math.Cos(a) * radius, 3), Math.Round(Math.Sin(a) * radius, 3)));
                }
            }
            // The boss spawns in the primary vault room when its door opens (Step 12).
            return list;
        }

        static void AddAtAnchor(List<RaidSpawn> list, EnemyKind kind, MapSpot[] anchors, ref int at)
        {
            MapSpot anchor = anchors[at % anchors.Length];
            at++;
            list.Add(new RaidSpawn(kind, anchor.x, anchor.z));
        }

        // ----- Mission roll with map traits and variants -----

        /// <summary>
        /// Roll the rooms and raider spawns for a map. variant: 0 = none (5 in 6), 1 = 2 armories / 0 motor pools,
        /// 2 = 2 secondary vaults (three vaults at least minVaultDistance apart, side rooms 1-3),
        /// 3 = 2 motor pools (hot exfil only at 15:00; handled by ExfilOpen).
        /// </summary>
        public static MissionRoll RollMap(RaidMapDef map, Rng rng, int variant = 0)
        {
            if (map == null || rng == null) return null;
            MapSpot[] spots = Spots(map);
            MapSpot[] anchors = SpawnAnchors();
            if (!RaidMapRules.SpotsValid(spots)) return null;

            double minDist = map.minVaultDistance;
            int raiders = map.raiderSpawns > 0 ? map.raiderSpawns : RaidMapRules.RaiderCount;

            for (int attempt = 0; attempt < 400; attempt++)
            {
                // Primary vault: must have room for the other vault(s) and 6 spawn anchors 50 m away or more.
                int primary = -1;
                List<int> secondaryCandidates = null;
                for (int probe = 0; probe < 60; probe++)
                {
                    int p = rng.Range(0, spots.Length);
                    List<int> cands = FarSpots(spots, p, minDist);
                    if (cands.Count < (variant == 2 ? 2 : 1)) continue;
                    int farAnchors = 0;
                    for (int a = 0; a < anchors.Length; a++)
                        if (RaidMapRules.Distance(spots[p], anchors[a]) >= RaidMapRules.RaiderSpawnMinDistance - 1e-9) farAnchors++;
                    if (farAnchors < raiders) continue;
                    primary = p;
                    secondaryCandidates = cands;
                    break;
                }
                if (primary < 0) continue;

                var roll = new MissionRoll { primarySpot = primary };
                var used = new HashSet<int> { primary };

                if (variant == 2)
                {
                    // Two secondary vaults; all three vaults at least minDist apart.
                    bool foundPair = false;
                    int s1 = -1, s2 = -1;
                    for (int probe = 0; probe < 32 && !foundPair; probe++)
                    {
                        int a = secondaryCandidates[rng.Range(0, secondaryCandidates.Count)];
                        var second = new List<int>();
                        for (int i = 0; i < secondaryCandidates.Count; i++)
                        {
                            int b = secondaryCandidates[i];
                            if (b == a) continue;
                            if (RaidMapRules.Distance(spots[a], spots[b]) >= minDist - 1e-9) second.Add(b);
                        }
                        if (second.Count == 0) continue;
                        s1 = a;
                        s2 = second[rng.Range(0, second.Count)];
                        foundPair = true;
                    }
                    if (!foundPair) continue;
                    roll.secondarySpots.Add(s1);
                    roll.secondarySpots.Add(s2);
                    used.Add(s1);
                    used.Add(s2);
                }
                else
                {
                    int secondary = secondaryCandidates[rng.Range(0, secondaryCandidates.Count)];
                    roll.secondarySpots.Add(secondary);
                    used.Add(secondary);
                }

                int armories = (map.fortified || variant == 1) ? 2 : (rng.Chance(0.5) ? 1 : 2);
                int motorPools = variant == 1 ? 0 : variant == 3 ? 2 : (rng.Chance(0.5) ? 1 : 2);
                int sideRooms = variant == 2 ? rng.Range(1, 4) : rng.Range(2, 5); // 1-3 or 2-4

                if (!PickAllowed(roll.armorySpots, spots, used, rng, armories, map.armorySpots)) continue;
                if (!PickAllowed(roll.motorPoolSpots, spots, used, rng, motorPools, map.motorPoolSpots)) continue;
                if (!PickAllowed(roll.sideRoomSpots, spots, used, rng, sideRooms, spots.Length)) continue;

                // Raider spawns: the 6 anchors farthest from the primary vault door.
                var anchorOrder = new List<int>();
                for (int a = 0; a < anchors.Length; a++) anchorOrder.Add(a);
                anchorOrder.Sort((a, b) => RaidMapRules.Distance(spots[primary], anchors[b])
                    .CompareTo(RaidMapRules.Distance(spots[primary], anchors[a])));
                for (int i = 0; i < raiders && i < anchorOrder.Count; i++) roll.raiderSpawns.Add(anchorOrder[i]);
                return roll;
            }
            return null;
        }

        static List<int> FarSpots(MapSpot[] spots, int from, double minDist)
        {
            var list = new List<int>();
            for (int i = 0; i < spots.Length; i++)
            {
                if (i == from) continue;
                if (RaidMapRules.Distance(spots[from], spots[i]) >= minDist - 1e-9) list.Add(i);
            }
            return list;
        }

        /// <summary>Pick count free spots, each with an index below allowedCount.</summary>
        static bool PickAllowed(List<int> target, MapSpot[] spots, HashSet<int> used, Rng rng, int count, int allowedCount)
        {
            if (count <= 0) return true;
            var free = new List<int>();
            for (int i = 0; i < spots.Length && i < allowedCount; i++)
                if (!used.Contains(i)) free.Add(i);
            if (free.Count < count) return false;
            for (int k = 0; k < count; k++)
            {
                int pick = rng.Range(0, free.Count);
                int id = free[pick];
                free.RemoveAt(pick);
                used.Add(id);
                target.Add(id);
            }
            return true;
        }
    }
}

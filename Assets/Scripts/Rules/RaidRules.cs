// Raid rules: 18:00 raid clock, exfil windows, channel holds, cards, room holds, alarm, map roll, enemies.
// Source: planning/Raid.md, planning/Maps.md, planning/LootTables.md. Plain C#, no UnityEngine types.

using System;
using System.Collections.Generic;

namespace Breachline.Rules
{
    public enum ExfilType { Standard, Quiet, Hot }

    public enum CardType { PrimaryVault, SecondaryVault, Armory, MotorPool }

    public enum RaidRoomType { PrimaryVault, SecondaryVault, Armory, MotorPool, SideRoom }

    public enum EnemyKind { Raider, Goblin, Klown, Creature, Turret, Boss }

    public class EnemyDef
    {
        public EnemyKind kind;
        public string name;
        public int health;
        public double speed;              // m/s
        public double attackDamage;       // damage per hit (turret, boss)
        public double damagePerSecond;    // continuous contact damage (raider, goblin, klown, creature)
        public double range;              // metres
        public double intervalSeconds;    // seconds between hits (turret, boss)
        public double turnDegreesPerSecond; // turret only
    }

    public class MapSpot
    {
        public int index;
        public double x;
        public double z;

        public MapSpot(int index, double x, double z)
        {
            this.index = index;
            this.x = x;
            this.z = z;
        }
    }

    public class MissionRoll
    {
        public int primarySpot;
        public List<int> secondarySpots = new List<int>();
        public List<int> armorySpots = new List<int>();
        public List<int> motorPoolSpots = new List<int>();
        public List<int> sideRoomSpots = new List<int>();
        public List<int> raiderSpawns = new List<int>();
    }

    public static class RaidRules
    {
        // Clock (seconds from raid start)
        public const double RaidSeconds = 1080;           // 18:00
        public const double StandardOpenSeconds = 180;    // 03:00
        public const double HotOpenSeconds = 720;         // 12:00
        public const double StandardCloseSeconds = 900;   // 15:00
        public const double LastCallSeconds = 960;        // 16:00

        // Exfil holds
        public const double StandardChannelSeconds = 10;
        public const double QuietChannelSeconds = 15;
        public const double HotChannelSeconds = 10;

        // Cards and entry
        public const int EntryFuelCells = 1;              // one fuel cell per raid, not refunded
        public const int MaxBringInCards = 2;
        public const int CardSlots = 1;
        public const int CardTypeCount = 4;

        // Primary vault alarm
        public const double AlarmBannerSeconds = 4;
        public const double AlarmMarkerSeconds = 30;

        // Room hold times
        public const double PrimaryVaultHoldSeconds = 20;
        public const double SecondaryVaultHoldSeconds = 5;
        public const double ArmoryHoldSeconds = 8;
        public const double MotorPoolHoldSeconds = 15;
        public const double SideRoomHoldMinSeconds = 3;
        public const double SideRoomHoldMaxSeconds = 5;

        // Enemy alert rule
        public const double SightRange = 25;
        public const double ShotNoiseRange = 25;

        // Heavy mech parts slow raid movement by 8% each
        public const double HeavyPartSlowPerPart = 0.08;

        public static bool ExfilOpen(ExfilType type, double time, bool primaryVaultOpened)
        {
            if (time < 0 || time >= RaidSeconds) return false;
            switch (type)
            {
                case ExfilType.Standard:
                    return time >= StandardOpenSeconds && time < StandardCloseSeconds;
                case ExfilType.Quiet:
                    return true;
                case ExfilType.Hot:
                    return primaryVaultOpened || time >= HotOpenSeconds;
                default:
                    return false;
            }
        }

        public static double ChannelSeconds(ExfilType type)
        {
            switch (type)
            {
                case ExfilType.Quiet: return QuietChannelSeconds;
                default: return StandardChannelSeconds;
            }
        }

        public static double RoomHoldSeconds(RaidRoomType room)
        {
            switch (room)
            {
                case RaidRoomType.PrimaryVault: return PrimaryVaultHoldSeconds;
                case RaidRoomType.SecondaryVault: return SecondaryVaultHoldSeconds;
                case RaidRoomType.Armory: return ArmoryHoldSeconds;
                case RaidRoomType.MotorPool: return MotorPoolHoldSeconds;
                default: return SideRoomHoldMinSeconds;
            }
        }

        public static double RollSideRoomHold(Rng rng)
        {
            return rng == null ? SideRoomHoldMinSeconds : rng.Range(3, 6);
        }

        public static string CardKey(CardType type)
        {
            switch (type)
            {
                case CardType.PrimaryVault: return "primary-vault-card";
                case CardType.SecondaryVault: return "secondary-vault-card";
                case CardType.Armory: return "armory-card";
                default: return "motor-pool-card";
            }
        }

        public static bool TryParseCard(string key, out CardType type)
        {
            type = CardType.Armory;
            if (key == "primary-vault-card") { type = CardType.PrimaryVault; return true; }
            if (key == "secondary-vault-card") { type = CardType.SecondaryVault; return true; }
            if (key == "armory-card") { type = CardType.Armory; return true; }
            if (key == "motor-pool-card") { type = CardType.MotorPool; return true; }
            return false;
        }

        public static bool IsOpenRoom(RaidRoomType room) => room == RaidRoomType.SideRoom;

        /// <summary>Card for a locked room. Side rooms need no card.</summary>
        public static bool TryCardForRoom(RaidRoomType room, out CardType card)
        {
            switch (room)
            {
                case RaidRoomType.PrimaryVault: card = CardType.PrimaryVault; return true;
                case RaidRoomType.SecondaryVault: card = CardType.SecondaryVault; return true;
                case RaidRoomType.Armory: card = CardType.Armory; return true;
                case RaidRoomType.MotorPool: card = CardType.MotorPool; return true;
                default: card = CardType.Armory; return false;
            }
        }

        public static bool CanOpenRoom(RaidRoomType room, IEnumerable<CardType> carriedCards)
        {
            if (IsOpenRoom(room)) return true;
            if (!TryCardForRoom(room, out CardType needed) || carriedCards == null) return false;
            foreach (CardType c in carriedCards) if (c == needed) return true;
            return false;
        }

        /// <summary>Open a door: a locked room uses one matching card. Side rooms need no card.</summary>
        public static bool TryOpenRoom(RaidRoomType room, List<CardType> carriedCards)
        {
            if (IsOpenRoom(room)) return true;
            if (!TryCardForRoom(room, out CardType needed) || carriedCards == null) return false;
            int at = carriedCards.IndexOf(needed);
            if (at < 0) return false;
            carriedCards.RemoveAt(at);
            return true;
        }

        /// <summary>Raid move speed with heavy parts: -8% per heavy part.</summary>
        public static double MoveSpeedMultiplier(int heavyParts)
        {
            if (heavyParts <= 0) return 1.0;
            double multiplier = 1.0 - HeavyPartSlowPerPart * heavyParts;
            return multiplier < 0 ? 0 : multiplier;
        }

        public static EnemyDef Enemy(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Raider:
                    return new EnemyDef { kind = kind, name = "Raider", health = 60, speed = 3, damagePerSecond = 10, range = 2 };
                case EnemyKind.Goblin:
                    return new EnemyDef { kind = kind, name = "Goblin", health = 60, speed = 3, damagePerSecond = 10, range = 2 };
                case EnemyKind.Klown:
                    return new EnemyDef { kind = kind, name = "Klown", health = 60, speed = 4, damagePerSecond = 10, range = 2 };
                case EnemyKind.Creature:
                    return new EnemyDef { kind = kind, name = "Creature", health = 90, speed = 4, damagePerSecond = 10, range = 2 };
                case EnemyKind.Turret:
                    return new EnemyDef { kind = kind, name = "Turret", health = 40, speed = 0, attackDamage = 10, intervalSeconds = 0.8, range = 20, turnDegreesPerSecond = 90 };
                default:
                    return new EnemyDef { kind = EnemyKind.Boss, name = "Boss", health = 500, speed = 4, attackDamage = 20, intervalSeconds = 1.5, range = 3 };
            }
        }
    }

    public class RaidClock
    {
        public double time;

        public double TimeLeft => Math.Max(0, RaidRules.RaidSeconds - time);
        public bool Ended => time >= RaidRules.RaidSeconds;
        public bool StandardOpen => RaidRules.ExfilOpen(ExfilType.Standard, time, false);
        public bool QuietOpen => RaidRules.ExfilOpen(ExfilType.Quiet, time, false);
        public bool HotOpen(bool primaryVaultOpened) => RaidRules.ExfilOpen(ExfilType.Hot, time, primaryVaultOpened);
        public bool LastCall => time >= RaidRules.LastCallSeconds && time < RaidRules.RaidSeconds;

        public void Tick(double dt)
        {
            if (Ended || dt <= 0) return;
            time += dt;
            if (time > RaidRules.RaidSeconds) time = RaidRules.RaidSeconds;
        }
    }

    /// <summary>Exfil channel: 10 s standard/hot, 15 s quiet. Damage or leaving resets the hold.</summary>
    public class ExfilChannel
    {
        public ExfilType type;
        public bool active;
        public double progress;

        public void Start(ExfilType type)
        {
            this.type = type;
            active = true;
            progress = 0;
        }

        public void Stop()
        {
            active = false;
            progress = 0;
        }

        /// <summary>Returns true when the hold completes on this call.</summary>
        public bool Tick(double dt, bool inside, bool damaged, bool exfilOpen)
        {
            if (!active) return false;
            if (!inside || damaged || !exfilOpen)
            {
                progress = 0;
                return false;
            }
            if (dt > 0) progress += dt;
            if (progress >= RaidRules.ChannelSeconds(type) - 1e-9)
            {
                active = false;
                return true;
            }
            return false;
        }
    }

    /// <summary>Primary vault alarm: fires once on door open: 4 s banner, 30 s marker, container spawns.</summary>
    public class RaidAlarm
    {
        public bool fired;
        public bool containerSpawned;
        public double bannerLeft;
        public double markerLeft;

        public bool Open(RaidRoomType room)
        {
            if (fired || room != RaidRoomType.PrimaryVault) return false;
            fired = true;
            containerSpawned = true;
            bannerLeft = RaidRules.AlarmBannerSeconds;
            markerLeft = RaidRules.AlarmMarkerSeconds;
            return true;
        }

        public void Tick(double dt)
        {
            if (dt <= 0) return;
            bannerLeft = Math.Max(0, bannerLeft - dt);
            markerLeft = Math.Max(0, markerLeft - dt);
        }
    }

    public static class RaidMapRules
    {
        public const int MechaDepotSpots = 12;
        public const double MinSpotSpacing = 15;
        public const double MinVaultDistance = 40;
        public const double CyberpunkMinVaultDistance = 30;
        public const int RaiderCount = 6;
        public const double RaiderSpawnMinDistance = 50;

        public static double Distance(MapSpot a, MapSpot b)
        {
            if (a == null || b == null) return 0;
            double dx = a.x - b.x;
            double dz = a.z - b.z;
            return Math.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>Candidate spots must be at least 15 m apart.</summary>
        public static bool SpotsValid(IList<MapSpot> spots, double minSpacing = MinSpotSpacing)
        {
            if (spots == null || spots.Count == 0) return false;
            for (int i = 0; i < spots.Count; i++)
                for (int j = i + 1; j < spots.Count; j++)
                    if (Distance(spots[i], spots[j]) < minSpacing - 1e-9) return false;
            return true;
        }

        /// <summary>
        /// Roll the mission on Mecha Depot: 1 primary vault, 1 secondary vault at least 40 m apart
        /// (30 m on Cyberpunk City), 1-2 armories (50/50), 1-2 motor pools (50/50), 2-4 side rooms
        /// (equal odds), no spot twice. Raider spawns are the 6 spots farthest from the primary.
        /// </summary>
        public static MissionRoll Roll(IList<MapSpot> spots, Rng rng, double minVaultDistance = MinVaultDistance)
        {
            if (spots == null || spots.Count < 10 || rng == null) return null;
            if (!SpotsValid(spots)) return null;

            int primary = -1;
            List<int> secondaryCandidates = null;
            for (int attempt = 0; attempt < 100; attempt++)
            {
                int p = rng.Range(0, spots.Count);
                var cands = new List<int>();
                int farSpots = 0;
                for (int i = 0; i < spots.Count; i++)
                {
                    if (i == p) continue;
                    double d = Distance(spots[p], spots[i]);
                    if (d >= minVaultDistance - 1e-9) cands.Add(i);
                    if (d >= RaiderSpawnMinDistance - 1e-9) farSpots++;
                }
                if (cands.Count > 0 && farSpots >= RaiderCount)
                {
                    primary = p;
                    secondaryCandidates = cands;
                    break;
                }
            }
            if (primary < 0) return null;

            var roll = new MissionRoll { primarySpot = primary };
            var used = new HashSet<int> { primary };

            int secondary = secondaryCandidates[rng.Range(0, secondaryCandidates.Count)];
            roll.secondarySpots.Add(secondary);
            used.Add(secondary);

            int armories = rng.Chance(0.5) ? 1 : 2;
            int motorPools = rng.Chance(0.5) ? 1 : 2;
            int sideRooms = rng.Range(2, 5); // 2, 3 or 4 with equal odds

            PickSpots(roll.armorySpots, spots, used, rng, armories);
            PickSpots(roll.motorPoolSpots, spots, used, rng, motorPools);
            PickSpots(roll.sideRoomSpots, spots, used, rng, sideRooms);

            var rest = new List<int>();
            for (int i = 0; i < spots.Count; i++) if (i != primary) rest.Add(i);
            rest.Sort((a, b) => Distance(spots[primary], spots[b]).CompareTo(Distance(spots[primary], spots[a])));
            int spawnCount = Math.Min(RaiderCount, rest.Count);
            for (int i = 0; i < spawnCount; i++) roll.raiderSpawns.Add(rest[i]);

            return roll;
        }

        static void PickSpots(List<int> target, IList<MapSpot> spots, HashSet<int> used, Rng rng, int count)
        {
            var free = new List<int>();
            for (int i = 0; i < spots.Count; i++) if (!used.Contains(i)) free.Add(i);
            if (count > free.Count) count = free.Count;
            for (int k = 0; k < count; k++)
            {
                int pick = rng.Range(0, free.Count);
                int id = free[pick];
                free.RemoveAt(pick);
                used.Add(id);
                target.Add(id);
            }
        }
    }
}

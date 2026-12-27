// Junkyard rules: node rolls, salvage hold, crusher, run clock, exit truck, scavengers.
// Source: planning/Junkyard.md, planning/LootTables.md. Plain C#, no UnityEngine types.

using System;

namespace Breachline.Rules
{
    public enum JunkyardSectionType { Common, Deep, Wreck }

    public enum NodeRewardKind { Scrap, FuelCell, RepairKit, Part }

    public enum SalvageResult { InProgress, Done, Cancelled, BagFull }

    public enum JunkyardEnd { None, Escaped, Crusher, Timeout }

    public class JunkyardOutcome
    {
        public NodeRewardKind kind;
        public double chance;
        public int scrapMin;
        public int scrapMax;
        public int fuelCells;
        public int repairKits;
        public PartTier partTier;
    }

    public class NodeReward
    {
        public NodeRewardKind kind;
        public int scrap;
        public int fuelCells;
        public int repairKits;
        public PartTier partTier;
    }

    public static class JunkyardRules
    {
        // Layout
        public const int SectionCount = 6;
        public const int NodesPerSection = 8;
        public const int TotalNodes = SectionCount * NodesPerSection;
        public static readonly double[] SectionX = { 10, 35, 60, 85, 110, 135 };
        public const int ScavengerSections = 4; // sections 3 to 6
        public const int ScavengersPerSection = 2;
        public const int Scavengers = 8;

        // Run clock and exit
        public const double RunSeconds = 600;          // 10:00
        public const double WarningSeconds = 60;       // 60-second warning
        public const double ExitHoldSeconds = 5;       // hold 5 s at the truck

        // Salvage
        public const double SalvageSeconds = 2.5;
        public const double SalvageCancelMove = 0.5;   // metres
        public const int SalvageSlots = 2;
        public const int WreckSalvageSlots = 4;
        public const string BagFullMessage = "Bag full";

        // Player on foot
        public const int PlayerHealth = 100;
        public const double PlayerSpeed = 5;
        public const int PistolDamage = 20;
        public const double PistolShotsPerSecond = 2;
        public const double PistolRange = 30;

        // Scavengers
        public const int ScavengerHealth = 60;
        public const double ScavengerSpeed = 3;
        public const double ScavengerDamagePerSecond = 10;
        public const double ScavengerRange = 2;

        // Crusher
        public const double CrusherCycleSeconds = 90;
        public const double CrusherWarningSeconds = 10;
        public const double CrusherSlamSeconds = 3;

        // Node tables (chances are weights out of 1.00)
        public static readonly JunkyardOutcome[] CommonTable =
        {
            new JunkyardOutcome { kind = NodeRewardKind.Scrap, chance = 0.55, scrapMin = 100, scrapMax = 200 },
            new JunkyardOutcome { kind = NodeRewardKind.Part, chance = 0.20, partTier = PartTier.Common },
            new JunkyardOutcome { kind = NodeRewardKind.FuelCell, chance = 0.20, fuelCells = 1 },
            new JunkyardOutcome { kind = NodeRewardKind.Scrap, chance = 0.05, scrapMin = 50, scrapMax = 50 },
        };

        public static readonly JunkyardOutcome[] DeepTable =
        {
            new JunkyardOutcome { kind = NodeRewardKind.Scrap, chance = 0.45, scrapMin = 200, scrapMax = 350 },
            new JunkyardOutcome { kind = NodeRewardKind.Part, chance = 0.25, partTier = PartTier.Uncommon },
            new JunkyardOutcome { kind = NodeRewardKind.FuelCell, chance = 0.20, fuelCells = 2 },
            new JunkyardOutcome { kind = NodeRewardKind.RepairKit, chance = 0.05, repairKits = 1 },
            new JunkyardOutcome { kind = NodeRewardKind.Scrap, chance = 0.05, scrapMin = 50, scrapMax = 50 },
        };

        public static readonly JunkyardOutcome[] WreckTable =
        {
            new JunkyardOutcome { kind = NodeRewardKind.Scrap, chance = 0.37, scrapMin = 300, scrapMax = 500 },
            new JunkyardOutcome { kind = NodeRewardKind.Part, chance = 0.35, partTier = PartTier.Uncommon },
            new JunkyardOutcome { kind = NodeRewardKind.Part, chance = 0.08, partTier = PartTier.Rare },
            new JunkyardOutcome { kind = NodeRewardKind.FuelCell, chance = 0.20, fuelCells = 2 },
        };

        /// <summary>Section number is 1..6: 1-3 common, 4-5 deep, 6 wreck.</summary>
        public static JunkyardSectionType SectionType(int section)
        {
            if (section <= 3) return JunkyardSectionType.Common;
            if (section <= 5) return JunkyardSectionType.Deep;
            return JunkyardSectionType.Wreck;
        }

        public static JunkyardOutcome[] TableFor(JunkyardSectionType type)
        {
            switch (type)
            {
                case JunkyardSectionType.Common: return CommonTable;
                case JunkyardSectionType.Deep: return DeepTable;
                default: return WreckTable;
            }
        }

        public static double TotalChance(JunkyardOutcome[] table)
        {
            double total = 0;
            if (table == null) return 0;
            for (int i = 0; i < table.Length; i++) total += table[i].chance;
            return total;
        }

        public static int SalvageSlotsFor(JunkyardSectionType type)
        {
            return type == JunkyardSectionType.Wreck ? WreckSalvageSlots : SalvageSlots;
        }

        /// <summary>Pistol hits needed to kill an enemy (60 HP, 20 damage per shot: 3 hits).</summary>
        public static int ShotsToKill(int health, int damage)
        {
            if (damage <= 0 || health <= 0) return 0;
            return (health + damage - 1) / damage;
        }

        public static NodeReward RollNode(JunkyardSectionType type, Rng rng)
        {
            if (rng == null) return null;
            JunkyardOutcome[] table = TableFor(type);
            double[] weights = new double[table.Length];
            for (int i = 0; i < table.Length; i++) weights[i] = table[i].chance;
            int index = rng.Weighted(weights);
            if (index < 0) return null;
            JunkyardOutcome o = table[index];
            var result = new NodeReward
            {
                kind = o.kind,
                fuelCells = o.fuelCells,
                repairKits = o.repairKits,
                partTier = o.partTier,
                scrap = 0,
            };
            if (o.kind == NodeRewardKind.Scrap)
                result.scrap = o.scrapMin == o.scrapMax ? o.scrapMin : rng.Range(o.scrapMin, o.scrapMax + 1);
            return result;
        }
    }

    /// <summary>Hold-F salvage progress: 2.5 s hold, cancel on release or move, bag full check.</summary>
    public class SalvageHold
    {
        public bool active;
        public double progress;
        public int slotsNeeded;

        public void Start(int slotsNeeded)
        {
            active = true;
            progress = 0;
            this.slotsNeeded = slotsNeeded;
        }

        /// <summary>Call each frame with the hold key state, the move check result and the bag.</summary>
        public SalvageResult Tick(double dt, bool holding, bool movedTooFar, Bag bag)
        {
            if (!active) return SalvageResult.Cancelled;
            if (!holding || movedTooFar)
            {
                Reset();
                return SalvageResult.Cancelled;
            }
            if (bag == null || !bag.HasRoom(slotsNeeded))
            {
                Reset();
                return SalvageResult.BagFull;
            }
            if (dt > 0) progress += dt;
            if (progress >= JunkyardRules.SalvageSeconds - 1e-9)
            {
                bool added = bag.Add(slotsNeeded);
                Reset();
                return added ? SalvageResult.Done : SalvageResult.BagFull;
            }
            return SalvageResult.InProgress;
        }

        void Reset()
        {
            active = false;
            progress = 0;
        }
    }

    /// <summary>Crusher sweep: each section takes 90 s: 10 s warning, 3 s slam; sections 1 to 6 in order.</summary>
    public static class CrusherRules
    {
        public const double CycleSeconds = JunkyardRules.CrusherCycleSeconds;
        public const double WarningSeconds = JunkyardRules.CrusherWarningSeconds;
        public const double SlamSeconds = JunkyardRules.CrusherSlamSeconds;

        public static double CycleTime(double runTime)
        {
            double t = runTime % CycleSeconds;
            return t < 0 ? t + CycleSeconds : t;
        }

        /// <summary>Section 1..6 that the crusher is over at this run time.</summary>
        public static int SectionAt(double runTime)
        {
            int sweep = (int)Math.Floor(runTime / CycleSeconds);
            int section = sweep % JunkyardRules.SectionCount;
            if (section < 0) section += JunkyardRules.SectionCount;
            return section + 1;
        }

        public static bool IsWarning(double runTime)
        {
            return CycleTime(runTime) >= CycleSeconds - WarningSeconds - 1e-9;
        }

        public static bool IsSlam(double runTime)
        {
            return CycleTime(runTime) >= CycleSeconds - SlamSeconds - 1e-9;
        }

        public static bool Kills(int playerSection, double runTime, bool onSectionPad)
        {
            return onSectionPad && playerSection == SectionAt(runTime) && IsSlam(runTime);
        }
    }

    /// <summary>Junkyard run state: 10:00 clock, 60 s warning, 5 s exit hold, haul lost on timeout or crusher.</summary>
    public class JunkyardRun
    {
        public double time;
        public double exitProgress;
        public JunkyardEnd end;

        public bool Ended => end != JunkyardEnd.None;
        public double SecondsLeft => Math.Max(0, JunkyardRules.RunSeconds - time);
        public bool Warning => !Ended && SecondsLeft <= JunkyardRules.WarningSeconds;

        public void Tick(double dt)
        {
            if (Ended || dt <= 0) return;
            time += dt;
            if (time >= JunkyardRules.RunSeconds)
            {
                time = JunkyardRules.RunSeconds;
                end = JunkyardEnd.Timeout;
            }
        }

        /// <summary>Hold the exit key. Returns true when the run escapes on this call.</summary>
        public bool HoldExit(double dt, bool holding)
        {
            if (Ended) return end == JunkyardEnd.Escaped;
            if (!holding)
            {
                exitProgress = 0;
                return false;
            }
            if (dt > 0) exitProgress += dt;
            if (exitProgress >= JunkyardRules.ExitHoldSeconds - 1e-9)
            {
                end = JunkyardEnd.Escaped;
                return true;
            }
            return false;
        }

        /// <summary>Check the crusher slam. Returns true when the slam ends the run.</summary>
        public bool OnCrusherSlam(int playerSection, bool onSectionPad)
        {
            if (Ended) return end == JunkyardEnd.Crusher;
            if (CrusherRules.Kills(playerSection, time, onSectionPad))
            {
                end = JunkyardEnd.Crusher;
                return true;
            }
            return false;
        }

        public void End(JunkyardEnd reason)
        {
            if (!Ended && reason != JunkyardEnd.None) end = reason;
        }
    }
}

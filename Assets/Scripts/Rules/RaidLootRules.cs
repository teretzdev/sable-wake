// Raid loot tables. Source: planning/LootTables.md, planning/Raid.md. Plain C#, no UnityEngine types.

using System;

namespace Breachline.Rules
{
    public class LootEntry
    {
        public string id;
        public double chance; // weight out of 100 for the tables in this file

        public LootEntry(string id, double chance)
        {
            this.id = id;
            this.chance = chance;
        }
    }

    public class LootTable
    {
        public string id;
        public LootEntry[] entries;

        public LootTable(string id, LootEntry[] entries)
        {
            this.id = id;
            this.entries = entries ?? new LootEntry[0];
        }

        public double TotalChance
        {
            get
            {
                double total = 0;
                for (int i = 0; i < entries.Length; i++) total += entries[i].chance;
                return total;
            }
        }

        public double ChanceOf(string entryId)
        {
            for (int i = 0; i < entries.Length; i++) if (entries[i].id == entryId) return entries[i].chance;
            return 0;
        }

        public LootEntry Roll(Rng rng)
        {
            if (rng == null || entries.Length == 0) return null;
            double[] weights = new double[entries.Length];
            for (int i = 0; i < entries.Length; i++) weights[i] = entries[i].chance;
            int index = rng.Weighted(weights);
            return index < 0 ? null : entries[index];
        }
    }

    public static class RaidLootRules
    {
        public const int PrimaryBonusRolls = 2;
        public const int SecondaryFillRolls = 2;
        public const int PrimaryScrapMin = 300;
        public const int PrimaryScrapMax = 600;
        public const int SecondaryScrapMin = 150;
        public const int SecondaryScrapMax = 300;

        public static readonly LootTable PrimaryTop = new LootTable("primary-top", new LootEntry[]
        {
            new LootEntry("blueprint", 30),
            new LootEntry("epic-core-chassis", 35),
            new LootEntry("epic-personal-weapon", 20),
            new LootEntry("primary-card", 15),
        });

        public static readonly LootTable PrimaryBonus = new LootTable("primary-bonus", new LootEntry[]
        {
            new LootEntry("rare-mech-part", 30),
            new LootEntry("rare-personal-weapon", 25),
            new LootEntry("rare-gear", 15),
            new LootEntry("primary-card", 5),
            new LootEntry("secondary-card", 10),
            new LootEntry("scrap", 15),
        });

        public static readonly LootTable SecondaryMain = new LootTable("secondary-main", new LootEntry[]
        {
            new LootEntry("rare-mech-part", 35),
            new LootEntry("rare-weapon", 30),
            new LootEntry("rare-gear", 20),
            new LootEntry("secondary-card", 15),
        });

        public static readonly LootTable SecondaryFill = new LootTable("secondary-fill", new LootEntry[]
        {
            new LootEntry("uncommon-gear", 30),
            new LootEntry("uncommon-weapon", 25),
            new LootEntry("fuel-cell", 15),
            new LootEntry("secondary-card", 10),
            new LootEntry("scrap", 20),
        });

        // Blueprint sub-rolls: rare/epic share
        public const double BlueprintTopRareShare = 0.50;   // primary vault top item
        public const double OfficeSafeRareShare = 0.75;     // office safe
        public const double OfficeSafeBlueprintChance = 0.05;

        // Armory (Phase B placeholder): 1 Armor Plate U, 2 Armory cards, 50-100 scrap
        public const int ArmoryPlaceholderScrapMin = 50;
        public const int ArmoryPlaceholderScrapMax = 100;
        public const int ArmoryPlaceholderArmorCount = 1;
        public const int ArmoryPlaceholderCardCount = 2;

        // Motor Pool (Phase B placeholder): part U 55 / R 40 / E 5, 1 fuel, 50-150 scrap
        public const int MotorPoolPlaceholderScrapMin = 50;
        public const int MotorPoolPlaceholderScrapMax = 150;
        public const double MotorPoolPlaceholderUncommon = 0.55;
        public const double MotorPoolPlaceholderRare = 0.40;
        public const double MotorPoolPlaceholderEpic = 0.05;

        // Side Room (Phase B placeholder): 50-150 scrap, 20% chance of any card
        public const int SideRoomPlaceholderScrapMin = 50;
        public const int SideRoomPlaceholderScrapMax = 150;
        public const double SideRoomPlaceholderCardChance = 0.20;

        // Full tables (Phase C) card and part rolls
        public static readonly LootTable ArmoryCardRoll = new LootTable("armory-card", new LootEntry[]
        {
            new LootEntry("armory-card", 60),
            new LootEntry("secondary-vault-card", 30),
            new LootEntry("motor-pool-card", 10),
        });

        public static readonly LootTable MotorPoolCardRoll = new LootTable("motor-pool-card", new LootEntry[]
        {
            new LootEntry("motor-pool-card", 50),
            new LootEntry("armory-card", 30),
            new LootEntry("secondary-vault-card", 20),
        });

        public static readonly LootTable MotorPoolPartRoll = new LootTable("motor-pool-part", new LootEntry[]
        {
            new LootEntry("uncommon", 55),
            new LootEntry("rare", 40),
            new LootEntry("epic", 5),
        });

        // Side room full tables (scrap ranges and chances)
        public const int ToolShedScrapMin = 100, ToolShedScrapMax = 250;
        public const double ToolShedRepairKitChance = 0.40, ToolShedArmoryCardChance = 0.10;
        public const int FuelStoreFuelCells = 2, FuelStoreScrapMin = 50, FuelStoreScrapMax = 100;
        public const double FuelStoreMotorPoolCardChance = 0.15;
        public const double SupplyCacheMedkitUncommonChance = 0.30, SupplyCacheSecondaryCardChance = 0.15;
        public const int OfficeSafeScrapMin = 150, OfficeSafeScrapMax = 350;
        public const double OfficeSafeCardChance = 0.25;
        public const double LooseCrateCardChance = 0.03;

        public static int RollPrimaryScrap(Rng rng) => rng.Range(PrimaryScrapMin, PrimaryScrapMax + 1);
        public static int RollSecondaryScrap(Rng rng) => rng.Range(SecondaryScrapMin, SecondaryScrapMax + 1);

        /// <summary>Roll a blueprint tier for a vault top item or office safe.</summary>
        public static PartTier RollBlueprintTier(Rng rng, double rareShare)
        {
            return rng.Chance(rareShare) ? PartTier.Rare : PartTier.Epic;
        }
    }
}

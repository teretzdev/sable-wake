// Raid loot tables (Phase B): primary and secondary vault tables, blueprint tier share,
// scrap ranges and Phase B placeholders. Full Phase C tables belong to T31.
// Source: planning/LootTables.md, planning/Raid.md. Plain C#, no UnityEngine types.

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

        // Primary vault top item blueprint: Rare 50% / Epic 50%.
        public const double BlueprintTopRareShare = 0.50;

        // Armory (Phase B placeholder): 1 Armor Plate U, 2 Armory cards, 50-100 scrap.
        public const int ArmoryPlaceholderScrapMin = 50;
        public const int ArmoryPlaceholderScrapMax = 100;
        public const int ArmoryPlaceholderArmorCount = 1;
        public const int ArmoryPlaceholderCardCount = 2;

        // Motor Pool (Phase B placeholder): part U 55 / R 40 / E 5, 1 fuel, 50-150 scrap.
        public const int MotorPoolPlaceholderScrapMin = 50;
        public const int MotorPoolPlaceholderScrapMax = 150;
        public const double MotorPoolPlaceholderUncommon = 0.55;
        public const double MotorPoolPlaceholderRare = 0.40;
        public const double MotorPoolPlaceholderEpic = 0.05;

        // Side Room (Phase B placeholder): 50-150 scrap, 20% chance of any card.
        public const int SideRoomPlaceholderScrapMin = 50;
        public const int SideRoomPlaceholderScrapMax = 150;
        public const double SideRoomPlaceholderCardChance = 0.20;

        // Loose crates (Phase C, design doc section 4.2): 10 per map at fixed spots.
        // 30-80 scrap, 30% Ammo C, 15% common gear, 3% any card.
        public const int LooseCratesPerMap = 10;
        public const int CrateScrapMin = 30;
        public const int CrateScrapMax = 80;
        public const double CrateAmmoChance = 0.30;
        public const double CrateCommonGearChance = 0.15;
        public const double CrateCardChance = 0.03;
        // Common gear roll (tool sheds and crates): Armor Plate C 50%; else Scope / Suppressor / Grip C equal.
        public const double CommonGearArmorPlateShare = 0.50;

        public static int RollPrimaryScrap(Rng rng) => rng.Range(PrimaryScrapMin, PrimaryScrapMax + 1);
        public static int RollSecondaryScrap(Rng rng) => rng.Range(SecondaryScrapMin, SecondaryScrapMax + 1);

        /// <summary>Roll a blueprint tier for the vault top item (Rare share 50/50).</summary>
        public static PartTier RollBlueprintTier(Rng rng, double rareShare)
        {
            return rng.Chance(rareShare) ? PartTier.Rare : PartTier.Epic;
        }
    }
}

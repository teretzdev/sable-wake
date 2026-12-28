// Headless check for the Sable-Wake design data in Assets/StreamingAssets/data (T01).
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.DataSelfTest.Run -logFile Temp/data-selftest.log
// Prints DATA ALL PASS and exits 0 when every check passes. Exits 1 on a failure.
// Covers parts (6 slots x 4 tiers), 6 mech weapons, 4 leagues, junkyard node tables, raid loot
// tables, blueprints, 4 card types, 12 Mecha Depot spots, 7 raid maps and save defaults.
// Also checks that the JSON tables agree with the C# rules in Assets/Scripts/Rules.
// WebGL uses SableData.LoadRoutine (UnityWebRequest) instead of SableData.Load; this test is editor-only.

using System;
using System.Collections.Generic;
using System.IO;
using Breachline.Data;
using Breachline.Rules;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class DataSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(double a, double b) => Math.Abs(a - b) < 0.001;

        static double Sum(LootEntryDef[] entries)
        {
            double total = 0;
            if (entries == null) return -1;
            foreach (LootEntryDef e in entries) total += e.chance;
            return total;
        }

        static bool HasEntry(LootEntryDef[] entries, string id, double chance)
        {
            if (entries == null) return false;
            foreach (LootEntryDef e in entries) if (e.id == id && Near(e.chance, chance)) return true;
            return false;
        }

        static bool OutcomeOk(JunkyardOutcomeDef o, string kind, double chance, int scrapMin, int scrapMax, int fuelCells, int repairKits, string partTier)
        {
            return o != null && o.kind == kind && Near(o.chance, chance) && o.scrapMin == scrapMin && o.scrapMax == scrapMax
                && o.fuelCells == fuelCells && o.repairKits == repairKits && o.partTier == partTier;
        }

        static NodeRewardKind RuleKind(string kind)
        {
            switch (kind)
            {
                case "scrap": return NodeRewardKind.Scrap;
                case "part": return NodeRewardKind.Part;
                case "fuelCell": return NodeRewardKind.FuelCell;
                default: return NodeRewardKind.RepairKit;
            }
        }

        static bool TableMatchesRules(JunkyardTableDef table, JunkyardOutcome[] ruleTable)
        {
            if (table == null || table.outcomes == null || ruleTable == null || table.outcomes.Length != ruleTable.Length) return false;
            for (int i = 0; i < ruleTable.Length; i++)
            {
                JunkyardOutcomeDef o = table.outcomes[i];
                JunkyardOutcome r = ruleTable[i];
                if (o == null || !Near(o.chance, r.chance)) return false;
                if (RuleKind(o.kind) != r.kind) return false;
                if (o.kind == "scrap" && (o.scrapMin != r.scrapMin || o.scrapMax != r.scrapMax)) return false;
                if (o.kind == "fuelCell" && o.fuelCells != r.fuelCells) return false;
                if (o.kind == "repairKit" && o.repairKits != r.repairKits) return false;
                if (o.kind == "part")
                {
                    if (!PartRules.TryParseTier(o.partTier, out PartTier tier) || tier != r.partTier) return false;
                }
            }
            return true;
        }

        static bool TableMatchesRules(LootEntryDef[] defs, double sum, LootTable ruleTable)
        {
            if (defs == null || ruleTable == null) return false;
            if (defs.Length != ruleTable.entries.Length || !Near(Sum(defs), sum)) return false;
            foreach (LootEntry e in ruleTable.entries) if (!HasEntry(defs, e.id, e.chance)) return false;
            return true;
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                string dir = SableData.DefaultDir;
                bool filesOk = true;
                foreach (string name in SableData.FileNames)
                    if (!File.Exists(Path.Combine(dir, name))) filesOk = false;
                Check("data files: all 9 Sable-Wake JSON files exist", filesOk && SableData.FileNames.Length == 9, "dir=" + dir);

                SableData.Load();
                Check("load: SableData.Load reads all 9 files and sets Loaded",
                    SableData.Loaded && SableData.Parts != null && SableData.Weapons != null && SableData.Leagues != null
                    && SableData.Junkyard != null && SableData.LootTables != null && SableData.Blueprints != null
                    && SableData.Cards != null && SableData.RaidMaps != null && SableData.SaveDefaults != null);
                SableData.Load(dir);
                Check("load: a second Load gives the same data", SableData.Loaded && SableData.Parts.parts.Length == 24);

                var parts = SableData.Parts;
                var weapons = SableData.Weapons;
                var leagues = SableData.Leagues;
                var junkyard = SableData.Junkyard;
                var loot = SableData.LootTables;
                var blueprints = SableData.Blueprints;
                var cards = SableData.Cards;
                var maps = SableData.RaidMaps;
                var save = SableData.SaveDefaults;

                Debug.Log("[DataSelfTest] parts: slots=" + parts.slots.Length + " tiers=" + parts.tiers.Length + " parts=" + parts.parts.Length);
                Debug.Log("[DataSelfTest] weapons: mech=" + weapons.mechWeapons.Length + " phaseA=" + weapons.phaseAFamilies.Length);
                Debug.Log("[DataSelfTest] leagues: " + leagues.leagues.Length + " prizePartKinds=" + leagues.prizePartKinds);
                Debug.Log("[DataSelfTest] junkyard tables=" + junkyard.tables.Length + " loot vaults=" + loot.vaults.Length);
                Debug.Log("[DataSelfTest] blueprints sources=" + blueprints.sources.Length + " bench=" + blueprints.bench.Length + " cards=" + cards.cards.Length);
                Debug.Log("[DataSelfTest] raid maps=" + maps.maps.Length + " mechaDepotSpots=" + maps.mechaDepotSpots.Length);

                // ----- parts.json (Garage.md 1.2-1.4, Mechanics_and_Parts.md 3.2) -----
                Check("parts: 6 slots chassis, core, legs, arms, weaponL, weaponR",
                    parts.slots.Length == 6 && parts.slots[0].key == "chassis" && parts.slots[1].key == "core"
                    && parts.slots[2].key == "legs" && parts.slots[3].key == "arms"
                    && parts.slots[4].key == "weaponL" && parts.slots[5].key == "weaponR");
                Check("parts: 4 tiers with rating 2/3/5/8",
                    parts.tiers.Length == 4 && parts.tiers[0].key == "common" && parts.tiers[0].rating == 2
                    && parts.tiers[1].key == "uncommon" && parts.tiers[1].rating == 3
                    && parts.tiers[2].key == "rare" && parts.tiers[2].rating == 5
                    && parts.tiers[3].key == "epic" && parts.tiers[3].rating == 8);
                Check("parts: tier stats health 1000/1250/1600/2000, energy 60/80/110/150, speed 5/6/7/8, punch 40/60/90/130",
                    parts.tiers[0].health == 1000 && parts.tiers[1].health == 1250 && parts.tiers[2].health == 1600 && parts.tiers[3].health == 2000
                    && parts.tiers[0].energy == 60 && parts.tiers[1].energy == 80 && parts.tiers[2].energy == 110 && parts.tiers[3].energy == 150
                    && parts.tiers[0].speed == 5 && parts.tiers[1].speed == 6 && parts.tiers[2].speed == 7 && parts.tiers[3].speed == 8
                    && parts.tiers[0].punch == 40 && parts.tiers[1].punch == 60 && parts.tiers[2].punch == 90 && parts.tiers[3].punch == 130);
                Check("parts: weapon multiplier x1.0/x1.2/x1.45/x1.8",
                    Near(parts.tiers[0].weaponMultiplier, 1.0) && Near(parts.tiers[1].weaponMultiplier, 1.2)
                    && Near(parts.tiers[2].weaponMultiplier, 1.45) && Near(parts.tiers[3].weaponMultiplier, 1.8));
                Check("parts: 24 part entries = 4 slots x 4 tiers + 2 weapon families x 4 tiers", parts.parts.Length == 24);
                bool partsOk = true, idsOk = true;
                var seenIds = new HashSet<string>();
                foreach (PartEntry p in parts.parts)
                {
                    if (!seenIds.Add(p.id)) idsOk = false;
                    TierDef tier = SableData.Tier(p.tier);
                    if (tier == null || p.rating != tier.rating || string.IsNullOrEmpty(p.name)) partsOk = false;
                    if (p.slot == "weapon")
                    {
                        if (SableData.Weapon(p.weapon) == null || p.id != p.weapon + ":" + p.tier) partsOk = false;
                    }
                    else if (SableData.Slot(p.slot) == null || p.weapon != "" || p.id != p.slot + ":" + p.tier) partsOk = false;
                }
                Check("parts: ids unique and well formed (slot:tier, family:tier)", idsOk && partsOk);
                int slotPartCount = 0, weaponPartCount = 0;
                bool gridOk = true;
                foreach (SlotDef slot in parts.slots)
                {
                    if (slot.key == "weaponL" || slot.key == "weaponR") continue;
                    foreach (TierDef tier in parts.tiers)
                    {
                        PartEntry p = SableData.Part(slot.key + ":" + tier.key);
                        if (p == null) gridOk = false; else slotPartCount++;
                    }
                }
                foreach (string family in weapons.phaseAFamilies)
                    foreach (TierDef tier in parts.tiers)
                    {
                        PartEntry p = SableData.Part(family + ":" + tier.key);
                        if (p == null) gridOk = false; else weaponPartCount++;
                    }
                Check("parts: 6 slots x 4 tiers are all filled (16 slot parts + 8 Phase A weapon parts)",
                    gridOk && slotPartCount == 16 && weaponPartCount == 8 && slotPartCount + weaponPartCount == 24);
                Check("parts: Champion's Chassis is Epic, rating 8, health 2200, id chassis:champion",
                    parts.championChassis.id == "chassis:champion" && parts.championChassis.slot == "chassis"
                    && parts.championChassis.tier == "epic" && parts.championChassis.rating == 8
                    && parts.championChassis.health == 2200);
                Check("parts: bench costs Uncommon 200, Rare 250, Epic 500 (blueprint for Rare and Epic)",
                    parts.benchCosts.Length == 4
                    && SableData.BenchCost("uncommon").scrap == 200 && !SableData.BenchCost("uncommon").needsBlueprint
                    && SableData.BenchCost("rare").scrap == 250 && SableData.BenchCost("rare").needsBlueprint
                    && SableData.BenchCost("epic").scrap == 500 && SableData.BenchCost("epic").needsBlueprint);

                // ----- weapons.json (Arena.md 1.3) -----
                Check("weapons: 6 mech weapons with names",
                    weapons.mechWeapons.Length == 6 && weapons.mechWeapons[0].key == "machine-gun" && weapons.mechWeapons[0].name == "Machine Gun"
                    && weapons.mechWeapons[1].key == "autocannon" && weapons.mechWeapons[2].key == "scatter-cannon"
                    && weapons.mechWeapons[3].key == "plasma-repeater" && weapons.mechWeapons[4].key == "rocket-pod"
                    && weapons.mechWeapons[5].key == "rail-cannon" && weapons.mechWeapons[5].name == "Rail Cannon");
                Check("weapons: Machine Gun 12 / 8 per s / 25 m / heat 3",
                    WeaponOk(SableData.Weapon("machine-gun"), "Machine Gun", 12, 1, 8, 25, 3, 0));
                Check("weapons: Autocannon 30 / 2 per s / 45 m / heat 9",
                    WeaponOk(SableData.Weapon("autocannon"), "Autocannon", 30, 1, 2, 45, 9, 0));
                Check("weapons: Scatter Cannon 18 x 5 pellets / 0.8 per s / 15 m / heat 22",
                    WeaponOk(SableData.Weapon("scatter-cannon"), "Scatter Cannon", 18, 5, 0.8, 15, 22, 0));
                Check("weapons: Plasma Repeater 45 / 1.2 per s / 35 m / heat 15",
                    WeaponOk(SableData.Weapon("plasma-repeater"), "Plasma Repeater", 45, 1, 1.2, 35, 15, 0));
                Check("weapons: Rocket Pod 80 + 4 m splash / 0.5 per s / 60 m / heat 25",
                    WeaponOk(SableData.Weapon("rocket-pod"), "Rocket Pod", 80, 1, 0.5, 60, 25, 4));
                Check("weapons: Rail Cannon 180 / 0.4 per s / 90 m / heat 40",
                    WeaponOk(SableData.Weapon("rail-cannon"), "Rail Cannon", 180, 1, 0.4, 90, 40, 0));
                Check("weapons: Phase A families are Machine Gun and Scatter Cannon",
                    weapons.phaseAFamilies.Length == 2 && weapons.phaseAFamilies[0] == "machine-gun" && weapons.phaseAFamilies[1] == "scatter-cannon");

                // ----- leagues.json (Game Design Document 3.1, Arena.md) -----
                Check("leagues: 4 leagues Junkyard Bouts, Circuit, Prime Circuit, Championship",
                    leagues.leagues.Length == 4 && leagues.leagues[0].name == "Junkyard Bouts" && leagues.leagues[1].name == "Circuit"
                    && leagues.leagues[2].name == "Prime Circuit" && leagues.leagues[3].name == "Championship");
                Check("leagues: rating gates 0 / 18 / 28 / 40",
                    leagues.leagues[0].minRating == 0 && leagues.leagues[1].minRating == 18
                    && leagues.leagues[2].minRating == 28 && leagues.leagues[3].minRating == 40);
                Check("leagues: prize scrap 150-300, 400-700, 900-1500, 2000-3000",
                    leagues.leagues[0].prizeMin == 150 && leagues.leagues[0].prizeMax == 300
                    && leagues.leagues[1].prizeMin == 400 && leagues.leagues[1].prizeMax == 700
                    && leagues.leagues[2].prizeMin == 900 && leagues.leagues[2].prizeMax == 1500
                    && leagues.leagues[3].prizeMin == 2000 && leagues.leagues[3].prizeMax == 3000);
                Check("leagues: wagers 50/100/200/500 and repair 60/120/220/350",
                    leagues.leagues[0].wager == 50 && leagues.leagues[1].wager == 100 && leagues.leagues[2].wager == 200 && leagues.leagues[3].wager == 500
                    && leagues.leagues[0].repairCost == 60 && leagues.leagues[1].repairCost == 120
                    && leagues.leagues[2].repairCost == 220 && leagues.leagues[3].repairCost == 350);
                Check("leagues: blueprint chance 5/15/35/60%, Rare/Rare/Epic/Epic",
                    Near(leagues.leagues[0].blueprintChance, 0.05) && Near(leagues.leagues[1].blueprintChance, 0.15)
                    && Near(leagues.leagues[2].blueprintChance, 0.35) && Near(leagues.leagues[3].blueprintChance, 0.60)
                    && leagues.leagues[0].blueprintTier == "rare" && leagues.leagues[1].blueprintTier == "rare"
                    && leagues.leagues[2].blueprintTier == "epic" && leagues.leagues[3].blueprintTier == "epic");
                Check("leagues: prize part tiers C/U, R, E, E; Champion's Chassis on Championship only",
                    leagues.leagues[0].prizeTierMin == "common" && leagues.leagues[0].prizeTierMax == "uncommon"
                    && leagues.leagues[1].prizeTierMin == "rare" && leagues.leagues[1].prizeTierMax == "rare"
                    && leagues.leagues[2].prizeTierMin == "epic" && leagues.leagues[2].prizeTierMax == "epic"
                    && leagues.leagues[3].prizeTierMin == "epic" && leagues.leagues[3].prizeTierMax == "epic"
                    && !leagues.leagues[0].championChassis && !leagues.leagues[1].championChassis
                    && !leagues.leagues[2].championChassis && leagues.leagues[3].championChassis);
                Check("leagues: 5 prize part kinds", leagues.prizePartKinds == 5);

                // ----- junkyard.json (Junkyard.md 1.3, LootTables.md 1) -----
                Check("junkyard: 3 node tables common, deep, wreck",
                    junkyard.tables.Length == 3 && junkyard.tables[0].kind == "common" && junkyard.tables[1].kind == "deep"
                    && junkyard.tables[2].kind == "wreck"
                    && junkyard.tables[0].sections == "1-3" && junkyard.tables[1].sections == "4-5" && junkyard.tables[2].sections == "6");
                var common = SableData.JunkyardTable("common");
                Check("junkyard common: 55% 100-200 scrap, 20% common part, 20% 1 fuel cell, 5% 50 scrap",
                    common.outcomes.Length == 4
                    && OutcomeOk(common.outcomes[0], "scrap", 0.55, 100, 200, 0, 0, "")
                    && OutcomeOk(common.outcomes[1], "part", 0.20, 0, 0, 0, 0, "common")
                    && OutcomeOk(common.outcomes[2], "fuelCell", 0.20, 0, 0, 1, 0, "")
                    && OutcomeOk(common.outcomes[3], "scrap", 0.05, 50, 50, 0, 0, ""));
                var deep = SableData.JunkyardTable("deep");
                Check("junkyard deep: 45% 200-350 scrap, 25% uncommon part, 20% 2 fuel, 5% repair kit, 5% 50 scrap",
                    deep.outcomes.Length == 5
                    && OutcomeOk(deep.outcomes[0], "scrap", 0.45, 200, 350, 0, 0, "")
                    && OutcomeOk(deep.outcomes[1], "part", 0.25, 0, 0, 0, 0, "uncommon")
                    && OutcomeOk(deep.outcomes[2], "fuelCell", 0.20, 0, 0, 2, 0, "")
                    && OutcomeOk(deep.outcomes[3], "repairKit", 0.05, 0, 0, 0, 1, "")
                    && OutcomeOk(deep.outcomes[4], "scrap", 0.05, 50, 50, 0, 0, ""));
                var wreck = SableData.JunkyardTable("wreck");
                Check("junkyard wreck: 37% 300-500 scrap, 35% uncommon part, 8% rare part, 20% 2 fuel cells",
                    wreck.outcomes.Length == 4
                    && OutcomeOk(wreck.outcomes[0], "scrap", 0.37, 300, 500, 0, 0, "")
                    && OutcomeOk(wreck.outcomes[1], "part", 0.35, 0, 0, 0, 0, "uncommon")
                    && OutcomeOk(wreck.outcomes[2], "part", 0.08, 0, 0, 0, 0, "rare")
                    && OutcomeOk(wreck.outcomes[3], "fuelCell", 0.20, 0, 0, 2, 0, ""));
                bool sumsOne = true;
                foreach (JunkyardTableDef t in junkyard.tables)
                {
                    double total = 0;
                    foreach (JunkyardOutcomeDef o in t.outcomes) total += o.chance;
                    if (!Near(total, 1.0)) sumsOne = false;
                }
                Check("junkyard: each node table adds up to 100%", sumsOne);

                // ----- loot-tables.json (Raid.md 2, Phase B) -----
                Check("loot: 2 vault tables primary and secondary",
                    loot.vaults.Length == 2 && loot.vaults[0].id == "primary" && loot.vaults[1].id == "secondary");
                var primary = SableData.LootVault("primary");
                Check("loot primary top: 1 roll, Blueprint 30% (Rare 50 / Epic 50), Epic Core/Chassis 35%, Epic personal weapon 20%, Primary Vault Card 15%",
                    primary.topRolls == 1 && primary.bonusRolls == 2 && primary.top.Length == 4 && Near(Sum(primary.top), 100)
                    && HasEntry(primary.top, "blueprint", 30) && BlueprintRareShare(primary.top, "blueprint", 0.50)
                    && HasEntry(primary.top, "epic-core-chassis", 35) && HasEntry(primary.top, "epic-personal-weapon", 20)
                    && HasEntry(primary.top, "primary-card", 15));
                Check("loot primary bonus: 2 rolls, 6 entries adding to 100%",
                    primary.bonus.Length == 6 && Near(Sum(primary.bonus), 100)
                    && HasEntry(primary.bonus, "rare-mech-part", 30) && HasEntry(primary.bonus, "rare-personal-weapon", 25)
                    && HasEntry(primary.bonus, "rare-gear", 15) && HasEntry(primary.bonus, "primary-card", 5)
                    && HasEntry(primary.bonus, "secondary-card", 10) && HasEntry(primary.bonus, "scrap", 15));
                Check("loot primary scrap 300-600", primary.scrapMin == 300 && primary.scrapMax == 600);
                var secondary = SableData.LootVault("secondary");
                Check("loot secondary main: 1 roll, Rare mech part 35%, Rare weapon 30%, Rare gear 20%, Secondary Vault Card 15%",
                    secondary.fillRolls == 2 && secondary.main.Length == 4 && Near(Sum(secondary.main), 100)
                    && HasEntry(secondary.main, "rare-mech-part", 35) && HasEntry(secondary.main, "rare-weapon", 30)
                    && HasEntry(secondary.main, "rare-gear", 20) && HasEntry(secondary.main, "secondary-card", 15));
                Check("loot secondary fill: 2 rolls, 5 entries adding to 100%",
                    secondary.fill.Length == 5 && Near(Sum(secondary.fill), 100)
                    && HasEntry(secondary.fill, "uncommon-gear", 30) && HasEntry(secondary.fill, "uncommon-weapon", 25)
                    && HasEntry(secondary.fill, "fuel-cell", 15) && HasEntry(secondary.fill, "secondary-card", 10)
                    && HasEntry(secondary.fill, "scrap", 20));
                Check("loot secondary scrap 150-300", secondary.scrapMin == 150 && secondary.scrapMax == 300);
                Check("loot placeholders: armory 50-100 scrap + 1 Armor Plate U + 2 Armory cards",
                    loot.armoryPlaceholder.scrapMin == 50 && loot.armoryPlaceholder.scrapMax == 100
                    && loot.armoryPlaceholder.items.Length == 3 && loot.armoryPlaceholder.items[0] == "armor-plate-uncommon"
                    && loot.armoryPlaceholder.items[1] == "armory-card" && loot.armoryPlaceholder.items[2] == "armory-card");
                Check("loot placeholders: motor pool 50-150 scrap, part U 55 / R 40 / E 5, 1 fuel cell",
                    loot.motorPoolPlaceholder.scrapMin == 50 && loot.motorPoolPlaceholder.scrapMax == 150
                    && Near(loot.motorPoolPlaceholder.partUncommon, 0.55) && Near(loot.motorPoolPlaceholder.partRare, 0.40)
                    && Near(loot.motorPoolPlaceholder.partEpic, 0.05) && loot.motorPoolPlaceholder.fuelCells == 1);
                Check("loot placeholders: side room 50-150 scrap, 20% card",
                    loot.sideRoomPlaceholder.scrapMin == 50 && loot.sideRoomPlaceholder.scrapMax == 150
                    && Near(loot.sideRoomPlaceholder.cardChance, 0.20));

                // ----- blueprints.json (Blueprints.md 1, LootTables.md) -----
                Check("blueprints: tiers Rare and Epic, 5 kinds, carry 1 slot",
                    blueprints.tierKeys.Length == 2 && blueprints.tierKeys[0] == "rare" && blueprints.tierKeys[1] == "epic"
                    && blueprints.kinds.Length == 5 && blueprints.carrySlots == 1);
                Check("blueprints: bench Uncommon 200 (no blueprint), Rare 250, Epic 500",
                    blueprints.bench.Length == 3
                    && blueprints.bench[0].tier == "uncommon" && blueprints.bench[0].scrap == 200 && !blueprints.bench[0].needsBlueprint
                    && blueprints.bench[1].tier == "rare" && blueprints.bench[1].scrap == 250 && blueprints.bench[1].needsBlueprint
                    && blueprints.bench[2].tier == "epic" && blueprints.bench[2].scrap == 500 && blueprints.bench[2].needsBlueprint);
                Check("blueprints: 6 sources with chances 30/5/5/15/35/60%",
                    blueprints.sources.Length == 6
                    && SourceOk(SableData.BlueprintSource("primary-vault-top"), 0.30, 0.50, 0.50)
                    && SourceOk(SableData.BlueprintSource("office-safe"), 0.05, 0.75, 0.25)
                    && SourceOk(SableData.BlueprintSource("arena-junkyard-bouts"), 0.05, 1.0, 0.0)
                    && SourceOk(SableData.BlueprintSource("arena-circuit"), 0.15, 1.0, 0.0)
                    && SourceOk(SableData.BlueprintSource("arena-prime-circuit"), 0.35, 0.0, 1.0)
                    && SourceOk(SableData.BlueprintSource("arena-championship"), 0.60, 0.0, 1.0));

                // ----- cards.json (Raid.md 1.3) -----
                Check("cards: 4 card types in rule key order",
                    cards.cards.Length == 4
                    && cards.cards[0].key == "primary-vault-card" && cards.cards[0].name == "Primary Vault Card"
                    && cards.cards[1].key == "secondary-vault-card" && cards.cards[2].key == "armory-card"
                    && cards.cards[3].key == "motor-pool-card" && cards.cards[3].name == "Motor Pool Card");
                Check("cards: bring-in cap 2, 1 slot per card, each card has drops and risk",
                    cards.bringInCap == 2 && cards.cardSlots == 1);
                bool cardTextOk = true;
                foreach (CardDef c in cards.cards)
                    if (string.IsNullOrEmpty(c.drops) || string.IsNullOrEmpty(c.room) || string.IsNullOrEmpty(c.risk)) cardTextOk = false;
                Check("cards: all cards name a room, drops and risk", cardTextOk);

                // ----- raid-maps.json (Maps.md 1) -----
                Check("maps: 7 raid maps in doc order",
                    maps.maps.Length == 7 && maps.maps[0].key == "mecha-depot" && maps.maps[1].key == "raiders-base"
                    && maps.maps[2].key == "cyberpunk-city" && maps.maps[3].key == "mad-scientist-lab"
                    && maps.maps[4].key == "goblin-town" && maps.maps[5].key == "dungeon" && maps.maps[6].key == "klown-playground");
                Check("maps: Mecha Depot 90x90, 12 spots, 8 armory, 6 motor pool, 6 raiders, trait None",
                    MapOk(SableData.Map("mecha-depot"), "Mecha Depot", 90, 90, 12, 8, 6, "6 raiders", "None"));
                Check("maps: Raiders Base 90x90, 14/10/7, 8 raiders + 4 turrets, Fortified",
                    MapOk(SableData.Map("raiders-base"), "Raiders Base", 90, 90, 14, 10, 7, "8 raiders, 4 turrets", "Fortified"));
                Check("maps: Cyberpunk City 120x90, 18/12/9, 10 raiders + 2 turrets, vaults >=30 m",
                    MapOk(SableData.Map("cyberpunk-city"), "Cyberpunk City", 120, 90, 18, 12, 9, "10 raiders, 2 turrets", "Crowded: vaults >=30 m apart; hot exfil at 10:00"));
                Check("maps: Mad Scientist's Lab 90x90, 12/8/6, 4 raiders + 4 creatures, rare parts",
                    MapOk(SableData.Map("mad-scientist-lab"), "Mad Scientist's Lab", 90, 90, 12, 8, 6, "4 raiders, 4 creatures", "Rare parts: secondary vault always rare mech part"));
                Check("maps: Goblin Town 90x90, 14/10/6, 10 goblins, exfil 01:30-16:00 + trader stalls",
                    MapOk(SableData.Map("goblin-town"), "Goblin Town", 90, 90, 14, 10, 6, "10 goblins", "Low risk: standard exfil 01:30-16:00; 2 side rooms trader stalls"));
                Check("maps: Dungeon 90x120, 16/11/8, 6 creatures + 1 boss, boss in vault",
                    MapOk(SableData.Map("dungeon"), "Dungeon", 90, 120, 16, 11, 8, "6 creatures, 1 boss", "Boss in vault; container locked until boss dies"));
                Check("maps: Klown Playground + Funhouse 90x90, 10/7/5, 6 klowns, 06:00 exfil twist",
                    MapOk(SableData.Map("klown-playground"), "Klown Playground + Funhouse", 90, 90, 10, 7, 5, "6 klowns", "At 06:00 standard/quiet exfil close, hot exfil opens"));

                // ----- 12 Mecha Depot spots -----
                Check("spots: 12 Mecha Depot candidate spots, index 0..11", maps.mechaDepotSpots.Length == 12 && SpotsIndexed(maps.mechaDepotSpots));
                var spotList = new List<MapSpot>();
                foreach (RaidSpotDef s in maps.mechaDepotSpots) spotList.Add(new MapSpot(s.index, s.x, s.z));
                Check("spots: at least 15 m apart", maps.minSpotSpacing == 15 && RaidMapRules.SpotsValid(spotList));
                bool inFloor = true, farOk = true;
                foreach (RaidSpotDef s in maps.mechaDepotSpots)
                {
                    if (Math.Abs(s.x) > 45 || Math.Abs(s.z) > 45) inFloor = false;
                    int farCount = 0;
                    double farVault = 0;
                    foreach (RaidSpotDef o in maps.mechaDepotSpots)
                    {
                        if (o == s) continue;
                        double d = Math.Sqrt((s.x - o.x) * (s.x - o.x) + (s.z - o.z) * (s.z - o.z));
                        if (d >= 50 - 1e-9) farCount++;
                        if (d > farVault) farVault = d;
                    }
                    if (farCount < 6 || farVault < 40) farOk = false;
                }
                Check("spots: all inside the 90x90 floor; each spot has 6 spots >=50 m away and one >=40 m away", inFloor && farOk);
                Check("spots: raid map constants match Maps.md (spacing 15, vault 40, cyberpunk 30, 6 raiders at >=50 m)",
                    Near(maps.minSpotSpacing, 15) && Near(maps.vaultMinDistance, 40) && Near(maps.cyberpunkVaultMinDistance, 30)
                    && maps.raiderSpawns == 6 && Near(maps.raiderSpawnMinDistance, 50));

                bool rollsOk = true;
                for (int i = 0; i < 100; i++)
                {
                    MissionRoll roll = RaidMapRules.Roll(spotList, new Rng(i + 1));
                    if (roll == null) { rollsOk = false; continue; }
                    if (roll.primarySpot < 0 || roll.primarySpot >= 12) rollsOk = false;
                    if (roll.secondarySpots.Count != 1) rollsOk = false;
                    if (roll.armorySpots.Count < 1 || roll.armorySpots.Count > 2) rollsOk = false;
                    if (roll.motorPoolSpots.Count < 1 || roll.motorPoolSpots.Count > 2) rollsOk = false;
                    if (roll.sideRoomSpots.Count < 2 || roll.sideRoomSpots.Count > 4) rollsOk = false;
                    if (roll.raiderSpawns.Count != 6) rollsOk = false;
                    var used = new HashSet<int> { roll.primarySpot };
                    foreach (int id in roll.secondarySpots)
                    {
                        if (!used.Add(id)) rollsOk = false;
                        else if (RaidMapRules.Distance(spotList[roll.primarySpot], spotList[id]) < 40 - 1e-9) rollsOk = false;
                    }
                    foreach (int id in roll.armorySpots) if (!used.Add(id)) rollsOk = false;
                    foreach (int id in roll.motorPoolSpots) if (!used.Add(id)) rollsOk = false;
                    foreach (int id in roll.sideRoomSpots) if (!used.Add(id)) rollsOk = false;
                    // Raider spawns may share a room spot; they must be 6 different spots at least 50 m from the primary.
                    var spawnSeen = new HashSet<int>();
                    foreach (int id in roll.raiderSpawns)
                    {
                        if (id == roll.primarySpot || !spawnSeen.Add(id)) rollsOk = false;
                        if (RaidMapRules.Distance(spotList[roll.primarySpot], spotList[id]) < 50 - 1e-9) rollsOk = false;
                    }
                }
                Check("spots: 100 mission rolls on the loaded spots follow the Raid.md map rules", rollsOk);

                // ----- save-defaults.json (SaveSystem.md 2, 4) -----
                Check("save defaults: saveVersion 1, starter rating 12, 2 fuel cells, 0 scrap, 0 kits, not wrecked",
                    save.saveVersion == 1 && save.starterRating == 12 && save.fuelCells == 2 && save.scrap == 0
                    && save.repairKits == 0 && !save.wrecked);
                Check("save defaults: 6 starter equipped ids in Chassis..WeaponR order",
                    save.equipped.Length == 6 && save.equipped[0] == "chassis:common" && save.equipped[1] == "core:common"
                    && save.equipped[2] == "legs:common" && save.equipped[3] == "arms:common"
                    && save.equipped[4] == "weaponL:machine-gun" && save.equipped[5] == "weaponR:scatter-cannon");
                bool equipParseOk = true;
                foreach (string id in save.equipped)
                    if (!PartRules.TryParsePart(id, out _)) equipParseOk = false;
                Check("save defaults: every equipped id parses with PartRules and gives rating 12",
                    equipParseOk && Mech.FromEquipped(save.equipped).Rating == save.starterRating && Mech.FromEquipped(save.equipped).IsFull);
                Check("save defaults: empty stash parts, cards, blueprints; starter gear Pistol C + Armor Plate C; loadout empty",
                    save.stash.parts != null && save.stash.parts.Length == 0 && save.stash.cards != null && save.stash.cards.Length == 0
                    && save.stash.blueprints != null && save.stash.blueprints.Length == 0 && save.stash.gear != null
                    && save.stash.gear.Length == 2 && save.stash.gear[0] == "pistol" && save.stash.gear[1] == "armor-plate-c"
                    && string.IsNullOrEmpty(save.stash.loadout));

                // ----- Data agrees with the C# rules (Assets/Scripts/Rules) -----
                bool tiersMatch = true;
                foreach (TierDef t in parts.tiers)
                {
                    if (!PartRules.TryParseTier(t.key, out PartTier tier)) { tiersMatch = false; continue; }
                    if (PartRules.TierRating(tier) != t.rating || PartRules.Health(tier) != t.health || PartRules.Energy(tier) != t.energy
                        || PartRules.Speed(tier) != t.speed || PartRules.Punch(tier) != t.punch
                        || !Near(PartRules.WeaponMultiplier(tier), t.weaponMultiplier)) tiersMatch = false;
                }
                Check("rules match: part tiers and stats match PartRules", tiersMatch);

                bool weaponsMatch = true;
                foreach (MechWeaponDef w in weapons.mechWeapons)
                {
                    if (!WeaponCatalog.TryParseKey(w.key, out WeaponFamily family)) { weaponsMatch = false; continue; }
                    WeaponDef r = WeaponCatalog.Get(family);
                    if (r == null || r.name != w.name || !Near(r.damage, w.damage) || r.pellets != w.pellets || !Near(r.rate, w.rate)
                        || !Near(r.range, w.range) || r.heatPerShot != w.heatPerShot || !Near(r.splashRadius, w.splashRadius)) weaponsMatch = false;
                }
                Check("rules match: 6 mech weapons match WeaponCatalog", weaponsMatch && weapons.mechWeapons.Length == WeaponCatalog.All.Length);

                bool leaguesMatch = leagues.leagues.Length == ArenaRules.Leagues.Length;
                for (int i = 0; leaguesMatch && i < ArenaRules.Leagues.Length; i++)
                {
                    LeagueDataDef d = leagues.leagues[i];
                    LeagueDef r = ArenaRules.Leagues[i];
                    if (d.name != r.name || d.minRating != r.minRating || d.prizeMin != r.prizeMin || d.prizeMax != r.prizeMax
                        || d.wager != r.wager || d.repairCost != r.repairCost || !Near(d.blueprintChance, r.blueprintChance)
                        || d.championChassis != r.championChassis) leaguesMatch = false;
                    if (!PartRules.TryParseTier(d.blueprintTier, out PartTier bpTier) || bpTier != (r.epicBlueprint ? PartTier.Epic : PartTier.Rare)) leaguesMatch = false;
                    if (!PartRules.TryParseTier(d.prizeTierMin, out PartTier minTier) || minTier != r.prizeTierMin) leaguesMatch = false;
                    if (!PartRules.TryParseTier(d.prizeTierMax, out PartTier maxTier) || maxTier != r.prizeTierMax) leaguesMatch = false;
                }
                Check("rules match: 4 leagues match ArenaRules.Leagues", leaguesMatch);

                Check("rules match: junkyard node tables match JunkyardRules",
                    TableMatchesRules(common, JunkyardRules.CommonTable) && TableMatchesRules(deep, JunkyardRules.DeepTable)
                    && TableMatchesRules(wreck, JunkyardRules.WreckTable));
                Check("rules match: loot vault tables match RaidLootRules",
                    TableMatchesRules(primary.top, 100, RaidLootRules.PrimaryTop)
                    && TableMatchesRules(primary.bonus, 100, RaidLootRules.PrimaryBonus)
                    && TableMatchesRules(secondary.main, 100, RaidLootRules.SecondaryMain)
                    && TableMatchesRules(secondary.fill, 100, RaidLootRules.SecondaryFill));
                Check("rules match: loot scrap ranges and Phase B placeholders match RaidLootRules",
                    primary.scrapMin == RaidLootRules.PrimaryScrapMin && primary.scrapMax == RaidLootRules.PrimaryScrapMax
                    && secondary.scrapMin == RaidLootRules.SecondaryScrapMin && secondary.scrapMax == RaidLootRules.SecondaryScrapMax
                    && loot.armoryPlaceholder.scrapMin == RaidLootRules.ArmoryPlaceholderScrapMin
                    && loot.armoryPlaceholder.scrapMax == RaidLootRules.ArmoryPlaceholderScrapMax
                    && loot.armoryPlaceholder.items.Length == RaidLootRules.ArmoryPlaceholderArmorCount + RaidLootRules.ArmoryPlaceholderCardCount
                    && loot.motorPoolPlaceholder.scrapMin == RaidLootRules.MotorPoolPlaceholderScrapMin
                    && loot.motorPoolPlaceholder.scrapMax == RaidLootRules.MotorPoolPlaceholderScrapMax
                    && Near(loot.motorPoolPlaceholder.partUncommon, RaidLootRules.MotorPoolPlaceholderUncommon)
                    && Near(loot.motorPoolPlaceholder.partRare, RaidLootRules.MotorPoolPlaceholderRare)
                    && Near(loot.motorPoolPlaceholder.partEpic, RaidLootRules.MotorPoolPlaceholderEpic)
                    && loot.sideRoomPlaceholder.scrapMin == RaidLootRules.SideRoomPlaceholderScrapMin
                    && loot.sideRoomPlaceholder.scrapMax == RaidLootRules.SideRoomPlaceholderScrapMax
                    && Near(loot.sideRoomPlaceholder.cardChance, RaidLootRules.SideRoomPlaceholderCardChance));
                Check("rules match: bench costs match GarageRules (200/250/500)",
                    SableData.BenchCost("uncommon").scrap == GarageRules.BenchUncommonCost
                    && SableData.BenchCost("rare").scrap == GarageRules.BenchRareCost
                    && SableData.BenchCost("epic").scrap == GarageRules.BenchEpicCost
                    && blueprints.bench[1].scrap == GarageRules.BenchRareCost && blueprints.bench[2].scrap == GarageRules.BenchEpicCost);
                Check("rules match: blueprint arena sources match league blueprint chances",
                    Near(SableData.BlueprintSource("arena-junkyard-bouts").chance, ArenaRules.Leagues[0].blueprintChance)
                    && Near(SableData.BlueprintSource("arena-circuit").chance, ArenaRules.Leagues[1].blueprintChance)
                    && Near(SableData.BlueprintSource("arena-prime-circuit").chance, ArenaRules.Leagues[2].blueprintChance)
                    && Near(SableData.BlueprintSource("arena-championship").chance, ArenaRules.Leagues[3].blueprintChance));
                bool cardKeysOk = cards.cards.Length == RaidRules.CardTypeCount;
                for (int i = 0; cardKeysOk && i < RaidRules.CardTypeCount; i++)
                    if (cards.cards[i].key != RaidRules.CardKey((CardType)i)) cardKeysOk = false;
                Check("rules match: 4 card keys match RaidRules, cap 2 and 1 slot",
                    cardKeysOk && cards.bringInCap == RaidRules.MaxBringInCards && cards.cardSlots == RaidRules.CardSlots);
                Check("rules match: raid map constants match RaidMapRules",
                    Near(maps.minSpotSpacing, RaidMapRules.MinSpotSpacing) && Near(maps.vaultMinDistance, RaidMapRules.MinVaultDistance)
                    && Near(maps.cyberpunkVaultMinDistance, RaidMapRules.CyberpunkMinVaultDistance)
                    && maps.raiderSpawns == RaidMapRules.RaiderCount && Near(maps.raiderSpawnMinDistance, RaidMapRules.RaiderSpawnMinDistance)
                    && maps.mechaDepotSpots.Length == RaidMapRules.MechaDepotSpots);

                SaveData starter = SaveRules.NewGame();
                Check("rules match: save defaults match SaveRules.NewGame",
                    save.saveVersion == SaveRules.SaveVersion && save.fuelCells == starter.fuelCells
                    && save.scrap == starter.scrap && save.repairKits == starter.repairKits && save.wrecked == starter.wrecked
                    && save.equipped.Length == starter.equipped.Length && save.equipped.Length == SaveRules.StarterEquipped.Length);
                bool equipSame = true;
                for (int i = 0; i < starter.equipped.Length; i++)
                    if (save.equipped[i] != starter.equipped[i]) equipSame = false;
                Check("rules match: starter equipped ids equal SaveRules.NewGame", equipSame);
                bool gearSame = save.stash.gear != null && starter.stash.gear != null
                    && save.stash.gear.Length == starter.stash.gear.Count && save.stash.gear.Length == SaveRules.StarterGear.Length;
                for (int i = 0; gearSame && i < save.stash.gear.Length; i++)
                    if (save.stash.gear[i] != starter.stash.gear[i]) gearSame = false;
                Check("rules match: starter gear ids equal SaveRules.NewGame (Pistol C + Armor Plate C)", gearSame);

                // ----- Lookup helpers -----
                Check("lookups: Slot, Tier, Part, BenchCost, Weapon, League, JunkyardTable, LootVault, BlueprintSource, Card, Map",
                    SableData.Slot("weaponR") != null && SableData.Tier("rare") != null && SableData.Part("core:epic") != null
                    && SableData.BenchCost("rare") != null && SableData.Weapon("rail-cannon") != null
                    && SableData.League("circuit") != null && SableData.JunkyardTable("deep") != null
                    && SableData.LootVault("primary") != null && SableData.BlueprintSource("office-safe") != null
                    && SableData.Card("armory-card") != null && SableData.Map("dungeon") != null
                    && SableData.Part("nope") == null && SableData.Map(null) == null);
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "DATA ALL PASS" : failed + " DATA FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        static bool BlueprintRareShare(LootEntryDef[] entries, string id, double share)
        {
            foreach (LootEntryDef e in entries) if (e.id == id && Near(e.rareShare, share)) return true;
            return false;
        }

        static bool SourceOk(BlueprintSourceDef s, double chance, double rareShare, double epicShare)
        {
            return s != null && Near(s.chance, chance) && Near(s.rareShare, rareShare) && Near(s.epicShare, epicShare);
        }

        static bool WeaponOk(MechWeaponDef w, string name, double damage, int pellets, double rate, double range, int heat, double splash)
        {
            return w != null && w.name == name && Near(w.damage, damage) && w.pellets == pellets && Near(w.rate, rate)
                && Near(w.range, range) && w.heatPerShot == heat && Near(w.splashRadius, splash);
        }

        static bool MapOk(RaidMapDef m, string name, int width, int depth, int spots, int armory, int motorPool, string enemies, string trait)
        {
            return m != null && m.name == name && m.floorWidth == width && m.floorDepth == depth && m.spots == spots
                && m.armorySpots == armory && m.motorPoolSpots == motorPool && m.enemies == enemies && m.trait == trait;
        }

        static bool SpotsIndexed(RaidSpotDef[] spots)
        {
            for (int i = 0; i < spots.Length; i++) if (spots[i].index != i) return false;
            return true;
        }
    }
}

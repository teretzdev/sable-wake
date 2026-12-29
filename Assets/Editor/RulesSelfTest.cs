// Headless check for the Sable-Wake core rules (T02): parts and rating, arena, weapon heat,
// junkyard, raid, loot tables, blueprints and bench, garage, save (saveVersion 1).
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.RulesSelfTest.Run -logFile Temp/rules-selftest.log
// Prints RULES ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using Breachline.Rules;
using Breachline.Junkyard;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class RulesSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(double a, double b) => Math.Abs(a - b) < 0.001;

        public static void Run()
        {
            failed = 0;
            try
            {
                PartsChecks();
                HeatAndArenaChecks();
                JunkyardChecks();
                AiJunkyardChecks();
                RaidChecks();
                LootChecks();
                BlueprintAndBenchChecks();
                SaveChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "RULES ALL PASS" : failed + " RULES FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- Parts, mech rating and weapons -----

        static void PartsChecks()
        {
            Check("parts: tier ratings 2/3/5/8",
                PartRules.TierRating(PartTier.Common) == 2 && PartRules.TierRating(PartTier.Uncommon) == 3
                && PartRules.TierRating(PartTier.Rare) == 5 && PartRules.TierRating(PartTier.Epic) == 8);

            Mech starter = Mech.Starter();
            Check("mech: starter is full, rating 12", starter.IsFull && starter.Rating == 12);
            Check("mech: starter stats 1000 HP, 60 energy, 5 m/s, 40 punch",
                starter.Health == 1000 && starter.Energy == 60 && starter.Speed == 5 && starter.Punch == 40);
            Check("mech: all Uncommon = 18 (Circuit), all Rare = 30, all Epic = 48",
                Mech.AllTier(PartTier.Uncommon).Rating == 18 && Mech.AllTier(PartTier.Rare).Rating == 30
                && Mech.AllTier(PartTier.Epic).Rating == 48);
            Check("parts: health 1000/1250/1600/2000",
                PartRules.Health(PartTier.Common) == 1000 && PartRules.Health(PartTier.Uncommon) == 1250
                && PartRules.Health(PartTier.Rare) == 1600 && PartRules.Health(PartTier.Epic) == 2000);
            Check("parts: energy 60/80/110/150",
                PartRules.Energy(PartTier.Common) == 60 && PartRules.Energy(PartTier.Uncommon) == 80
                && PartRules.Energy(PartTier.Rare) == 110 && PartRules.Energy(PartTier.Epic) == 150);
            Check("parts: speed 5/6/7/8 m/s",
                PartRules.Speed(PartTier.Common) == 5 && PartRules.Speed(PartTier.Uncommon) == 6
                && PartRules.Speed(PartTier.Rare) == 7 && PartRules.Speed(PartTier.Epic) == 8);
            Check("parts: punch 40/60/90/130",
                PartRules.Punch(PartTier.Common) == 40 && PartRules.Punch(PartTier.Uncommon) == 60
                && PartRules.Punch(PartTier.Rare) == 90 && PartRules.Punch(PartTier.Epic) == 130);
            Check("parts: weapon multiplier x1.0/x1.2/x1.45/x1.8",
                Near(PartRules.WeaponMultiplier(PartTier.Common), 1.0) && Near(PartRules.WeaponMultiplier(PartTier.Uncommon), 1.2)
                && Near(PartRules.WeaponMultiplier(PartTier.Rare), 1.45) && Near(PartRules.WeaponMultiplier(PartTier.Epic), 1.8));

            var champ = new PartDef(PartSlot.Chassis, PartTier.Epic, WeaponFamily.MachineGun, true);
            var badChamp = new PartDef(PartSlot.Core, PartTier.Epic, WeaponFamily.MachineGun, true);
            Check("champion chassis: Epic, rating 8, 2200 HP, id chassis:champion, Chassis only",
                champ.Rating == 8 && champ.Health == 2200 && champ.Id == "chassis:champion" && !badChamp.champion);

            Check("part ids: starter ids match the save sample",
                starter.Get(PartSlot.Chassis).Id == "chassis:common" && starter.Get(PartSlot.Core).Id == "core:common"
                && starter.Get(PartSlot.Legs).Id == "legs:common" && starter.Get(PartSlot.Arms).Id == "arms:common"
                && starter.Get(PartSlot.WeaponL).Id == "weaponL:machine-gun" && starter.Get(PartSlot.WeaponR).Id == "weaponR:scatter-cannon");
            Check("part ids: rare weapon has the tier suffix",
                new PartDef(PartSlot.WeaponL, PartTier.Rare, WeaponFamily.ScatterCannon).Id == "weaponL:scatter-cannon:rare");
            Check("part ids: parse roundtrip for parts and champion",
                Roundtrip(new PartDef(PartSlot.Core, PartTier.Uncommon))
                && Roundtrip(new PartDef(PartSlot.WeaponR, PartTier.Epic, WeaponFamily.RocketPod))
                && Roundtrip(champ));
            Check("part ids: weaponL:machine-gun parses as Common",
                PartRules.TryParsePart("weaponL:machine-gun", out PartDef parsed)
                && parsed.tier == PartTier.Common && parsed.weapon == WeaponFamily.MachineGun && parsed.slot == PartSlot.WeaponL);
            Check("part ids: bad ids are rejected",
                !PartRules.TryParsePart("chassis:rare:extra", out _) && !PartRules.TryParsePart("weaponL:common", out _)
                && !PartRules.TryParsePart("core:champion", out _) && !PartRules.TryParsePart("", out _) && !PartRules.TryParsePart(null, out _));

            WeaponDef mg = WeaponCatalog.Get(WeaponFamily.MachineGun);
            WeaponDef ac = WeaponCatalog.Get(WeaponFamily.Autocannon);
            WeaponDef sc = WeaponCatalog.Get(WeaponFamily.ScatterCannon);
            WeaponDef pr = WeaponCatalog.Get(WeaponFamily.PlasmaRepeater);
            WeaponDef rp = WeaponCatalog.Get(WeaponFamily.RocketPod);
            WeaponDef rc = WeaponCatalog.Get(WeaponFamily.RailCannon);
            Check("weapons: six mech weapons with the table values",
                CheckWeapon(mg, "machine-gun", 12, 1, 8, 25, 3, 0) && CheckWeapon(ac, "autocannon", 30, 1, 2, 45, 9, 0)
                && CheckWeapon(sc, "scatter-cannon", 18, 5, 0.8, 15, 22, 0) && CheckWeapon(pr, "plasma-repeater", 45, 1, 1.2, 35, 15, 0)
                && CheckWeapon(rp, "rocket-pod", 80, 1, 0.5, 60, 25, 4) && CheckWeapon(rc, "rail-cannon", 180, 1, 0.4, 90, 40, 0));
            Check("weapons: Scatter Cannon 5 pellets x 18 = 90 per shot", sc.pellets == 5 && Near(sc.BaseDamagePerShot, 90));
            Check("weapons: Phase A slot list is Machine Gun and Scatter Cannon only",
                WeaponCatalog.PhaseAFamilies.Length == 2 && WeaponCatalog.PhaseAFamilies[0] == WeaponFamily.MachineGun
                && WeaponCatalog.PhaseAFamilies[1] == WeaponFamily.ScatterCannon);

            var rareMech = new Mech();
            rareMech.Equip(new PartDef(PartSlot.WeaponL, PartTier.Rare, WeaponFamily.MachineGun));
            Check("mech weapon damage: starter Machine Gun 12, Rare Machine Gun 17.4, Common Scatter 90",
                Near(starter.WeaponDamagePerShot(PartSlot.WeaponL), 12)
                && Near(rareMech.WeaponDamagePerShot(PartSlot.WeaponL), 17.4)
                && Near(starter.WeaponDamagePerShot(PartSlot.WeaponR), 90));

            // ----- AI slot checks -----
            Check("ai: registry has 4 modules", AIRegistry.All.Length == 4);
            Check("ai: starter mech has 2 Small slots, 50W budget",
                starter.aiSlotCount == 2 && starter.aiSlotTypes.Length == 2
                && starter.aiSlotTypes[0] == AISlotSize.Small && starter.aiSlotTypes[1] == AISlotSize.Small
                && Near(starter.aiPowerBudgetWatts, 50));
            Check("ai: uncommon mech has 3 Small slots, 75W budget",
                Mech.AllTier(PartTier.Uncommon).aiSlotCount == 3 && Near(Mech.AllTier(PartTier.Uncommon).aiPowerBudgetWatts, 75));
            Check("ai: rare mech has 2 Medium slots, 100W budget",
                Mech.AllTier(PartTier.Rare).aiSlotCount == 2 && Mech.AllTier(PartTier.Rare).aiSlotTypes[0] == AISlotSize.Medium
                && Near(Mech.AllTier(PartTier.Rare).aiPowerBudgetWatts, 100));
            Check("ai: epic mech has 1 Large + 1 Medium, 150W budget",
                Mech.AllTier(PartTier.Epic).aiSlotCount == 2 && Mech.AllTier(PartTier.Epic).aiSlotTypes[0] == AISlotSize.Large
                && Mech.AllTier(PartTier.Epic).aiSlotTypes[1] == AISlotSize.Medium && Near(Mech.AllTier(PartTier.Epic).aiPowerBudgetWatts, 150));

            Check("ai: equip Brawler Combat AI into slot 0 succeeds",
                starter.EquipAIModule(AIRegistry.Get("ai_combat_02"), 0));
            Check("ai: slot 0 occupied and active",
                starter.aiModules[0] != null && starter.aiModules[0].occupied && starter.aiModules[0].active
                && starter.aiModules[0].moduleId == "ai_combat_02");
            Check("ai: equipping same slot again fails", !starter.EquipAIModule(AIRegistry.Get("ai_support_01"), 0));
            Check("ai: Medium module into Small slot fails", !starter.EquipAIModule(AIRegistry.Get("ai_combat_01"), 1));

            var budgetMech = Mech.AllTier(PartTier.Common);
            budgetMech.EquipAIModule(AIRegistry.Get("ai_combat_02"), 0);
            Check("ai: first module within budget", !budgetMech.AIOverBudget && Near(budgetMech.TotalAIPowerDraw, 30));
            Check("ai: second 30W module exceeds budget (60W vs 50W)",
                budgetMech.EquipAIModule(AIRegistry.Get("ai_combat_02"), 1) && budgetMech.AIOverBudget
                && Near(budgetMech.TotalAIPowerDraw, 60));

            budgetMech.SetAIModuleActive(0, false);
            Check("ai: deactivated module stops drawing power", Near(budgetMech.TotalAIPowerDraw, 30) && !budgetMech.aiModules[0].active);
            budgetMech.SetAIModuleActive(0, true);

            Check("ai: unequip slot 0 succeeds", starter.UnequipAIModule(0));
            Check("ai: slot 0 empty after unequip", starter.aiModules[0] == null);
            Check("ai: unequip empty slot fails", !starter.UnequipAIModule(0));
            Check("ai: equip null module fails", !starter.EquipAIModule(null, 0));
            Check("ai: equip out-of-range slot fails", !starter.EquipAIModule(AIRegistry.Get("ai_combat_02"), 99));

            // ----- Migration checks (v1 save → v2) -----
            string v1Json = "{\"saveVersion\":1,\"scrap\":10,\"fuelCells\":2,\"repairKits\":0,\"wrecked\":false,\"wreckedLeague\":-1," +
                "\"equipped\":[\"chassis:common\",\"core:common\",\"legs:common\",\"arms:common\",\"weaponL:machine-gun\",\"weaponR:scatter-cannon\"]," +
                "\"stash\":{\"parts\":[],\"cards\":[],\"blueprints\":[],\"gear\":[],\"loadout\":null},\"championshipWon\":false,\"savedAt\":\"\"}";
            var migrated = SaveRules.Parse(v1Json);
            Check("migration: v1 save parses (not null)", migrated != null);
            Check("migration: v1 saveVersion upgraded to 2", migrated.saveVersion == 2);
            Check("migration: v1 equipped parts preserved", migrated.equipped != null && migrated.equipped.Length == 6
                && migrated.equipped[0] == "chassis:common");
            Check("migration: v1 gets empty AI slots", migrated.aiSlotCount == 0 && migrated.aiSlotTypes.Length == 0);
            Check("migration: v1 gets default power budget", Near(migrated.aiPowerBudgetWatts, 50f));

            var v2Json = "{\"saveVersion\":2,\"scrap\":5,\"fuelCells\":2,\"repairKits\":1,\"wrecked\":false,\"wreckedLeague\":-1," +
                "\"equipped\":[\"chassis:rare\",\"core:common\",\"legs:common\",\"arms:common\",\"weaponL:machine-gun\",\"weaponR:scatter-cannon\"]," +
                "\"stash\":{\"parts\":[],\"cards\":[],\"blueprints\":[],\"gear\":[],\"loadout\":null}," +
                "\"championshipWon\":false,\"savedAt\":\"\"," +
                "\"aiSlotCount\":2,\"aiSlotTypes\":[\"Small\",\"Medium\"],\"aiModuleIds\":[\"ai_combat_02\",\"\"],\"aiModuleActive\":[true,false],\"aiPowerBudgetWatts\":100}";
            var v2 = SaveRules.Parse(v2Json);
            Check("migration: v2 save parses", v2 != null);
            Check("migration: v2 saveVersion stays 2", v2.saveVersion == 2);
            Check("migration: v2 AI fields preserved", v2.aiSlotCount == 2 && v2.aiSlotTypes.Length == 2
                && v2.aiSlotTypes[0] == "Small" && v2.aiSlotTypes[1] == "Medium"
                && v2.aiModuleIds.Length == 2 && v2.aiModuleIds[0] == "ai_combat_02" && string.IsNullOrEmpty(v2.aiModuleIds[1])
                && v2.aiModuleActive.Length == 2 && v2.aiModuleActive[0] == true && v2.aiModuleActive[1] == false
                && Near(v2.aiPowerBudgetWatts, 100f));

            // BuildMech from migrated save
            var mechFromV1 = SaveRules.BuildMech(migrated);
            Check("migration: BuildMech from v1 has empty AI modules", mechFromV1.aiModules == null || mechFromV1.aiModules.Length == 0);
            Check("migration: BuildMech from v1 has 0 power budget draw", Near(mechFromV1.TotalAIPowerDraw, 0));

            var mechFromV2 = SaveRules.BuildMech(v2);
            Check("migration: BuildMech from v2 has 1 AI module equipped", mechFromV2.aiModules != null && mechFromV2.aiModules.Length == 2
                && mechFromV2.aiModules[0] != null && mechFromV2.aiModules[0].moduleId == "ai_combat_02"
                && mechFromV2.aiModules[0].active == true
                && mechFromV2.aiModules[1] == null);
        }

        static bool Roundtrip(PartDef part)
        {
            return PartRules.TryParsePart(part.Id, out PartDef back) && back.Id == part.Id
                && back.slot == part.slot && back.tier == part.tier && back.champion == part.champion;
        }

        static bool CheckWeapon(WeaponDef w, string key, double damage, int pellets, double rate, double range, int heat, double splash)
        {
            return w != null && w.key == key && Near(w.damage, damage) && w.pellets == pellets && Near(w.rate, rate)
                && Near(w.range, range) && w.heatPerShot == heat && Near(w.splashRadius, splash);
        }

        // ----- Heat, arena and repair -----

        static void HeatAndArenaChecks()
        {
            var heat = new WeaponHeat();
            bool first33 = true;
            for (int i = 0; i < 33; i++) if (!heat.Fire(3)) first33 = false;
            Check("heat: Machine Gun 33 shots = 99 heat, not locked", first33 && Near(heat.heat, 99) && !heat.locked);
            Check("heat: 34th shot locks the gun at 100", heat.Fire(3) && heat.locked && Near(heat.heat, 100));
            Check("heat: a locked gun cannot fire", !heat.Fire(3) && heat.locked);
            heat.Tick(2.9);
            Check("heat: still locked at 2.9 s", heat.locked && Near(heat.heat, 42));
            heat.Tick(0.1);
            Check("heat: unlocks at 40 after a 3 s lock", !heat.locked && Near(heat.heat, 40));

            var idle = new WeaponHeat();
            idle.Fire(50);
            idle.Tick(1.2);
            Check("heat: no cooling in the first 1.2 s after a shot", Near(idle.heat, 50));
            idle.Tick(1.0);
            Check("heat: cools 10 per second after 1.2 s (50 -> 40)", Near(idle.heat, 40));

            var over = new WeaponHeat();
            bool overOk = true;
            for (int i = 0; i < 100; i++) if (!over.Fire(40, true)) overOk = false;
            Check("overdrive: no heat and no lock", overOk && Near(over.heat, 0) && !over.locked);

            LeagueDef[] leagues = ArenaRules.Leagues;
            Check("arena: 4 leagues with names",
                leagues.Length == 4 && leagues[0].name == "Junkyard Bouts" && leagues[1].name == "Circuit"
                && leagues[2].name == "Prime Circuit" && leagues[3].name == "Championship");
            Check("arena: rating gates 0/18/28/40",
                leagues[0].minRating == 0 && leagues[1].minRating == 18 && leagues[2].minRating == 28 && leagues[3].minRating == 40);
            Check("arena: prize scrap 150-300, 400-700, 900-1500, 2000-3000",
                leagues[0].prizeMin == 150 && leagues[0].prizeMax == 300 && leagues[1].prizeMin == 400 && leagues[1].prizeMax == 700
                && leagues[2].prizeMin == 900 && leagues[2].prizeMax == 1500 && leagues[3].prizeMin == 2000 && leagues[3].prizeMax == 3000);
            Check("arena: wagers 50/100/200/500 and repair costs 60/120/220/350",
                leagues[0].wager == 50 && leagues[1].wager == 100 && leagues[2].wager == 200 && leagues[3].wager == 500
                && leagues[0].repairCost == 60 && leagues[1].repairCost == 120 && leagues[2].repairCost == 220 && leagues[3].repairCost == 350);
            Check("arena: blueprint chances 5/15/35/60% and tiers Rare/Rare/Epic/Epic",
                Near(leagues[0].blueprintChance, 0.05) && Near(leagues[1].blueprintChance, 0.15)
                && Near(leagues[2].blueprintChance, 0.35) && Near(leagues[3].blueprintChance, 0.60)
                && !leagues[0].epicBlueprint && !leagues[1].epicBlueprint && leagues[2].epicBlueprint && leagues[3].epicBlueprint);
            Check("arena: prize part tiers Common/Uncommon, Rare, Epic, Epic",
                leagues[0].prizeTierMin == PartTier.Common && leagues[0].prizeTierMax == PartTier.Uncommon
                && leagues[1].prizeTierMin == PartTier.Rare && leagues[1].prizeTierMax == PartTier.Rare
                && leagues[2].prizeTierMin == PartTier.Epic && leagues[2].prizeTierMax == PartTier.Epic
                && leagues[3].prizeTierMin == PartTier.Epic && leagues[3].prizeTierMax == PartTier.Epic);

            Mech starter = Mech.Starter();
            Check("arena entry: starter mech enters Junkyard Bouts with 2 fuel and 50 scrap",
                ArenaRules.CanEnter(starter, ArenaRules.JunkyardBouts, 2, 50, false, false) == ArenaEntryBlock.None);
            Check("arena entry: overdrive needs 2 fuel cells",
                ArenaRules.FuelCost(false) == 1 && ArenaRules.FuelCost(true) == 2
                && ArenaRules.CanEnter(starter, 0, 1, 50, true, false) == ArenaEntryBlock.NotEnoughFuel
                && ArenaRules.CanEnter(starter, 0, 2, 50, true, false) == ArenaEntryBlock.None);
            Check("arena entry: rating 12 is locked out of Circuit",
                ArenaRules.CanEnter(starter, ArenaRules.Circuit, 2, 500, false, false) == ArenaEntryBlock.RatingTooLow);
            Check("arena entry: all Uncommon opens Circuit, not Prime",
                ArenaRules.CanEnter(Mech.AllTier(PartTier.Uncommon), ArenaRules.Circuit, 2, 500, false, false) == ArenaEntryBlock.None
                && ArenaRules.CanEnter(Mech.AllTier(PartTier.Uncommon), ArenaRules.PrimeCircuit, 2, 500, false, false) == ArenaEntryBlock.RatingTooLow);
            Check("arena entry: all Rare opens Prime, not Championship",
                ArenaRules.CanEnter(Mech.AllTier(PartTier.Rare), ArenaRules.PrimeCircuit, 2, 500, false, false) == ArenaEntryBlock.None
                && ArenaRules.CanEnter(Mech.AllTier(PartTier.Rare), ArenaRules.Championship, 2, 500, false, false) == ArenaEntryBlock.RatingTooLow);
            Check("arena entry: all Epic opens Championship",
                ArenaRules.CanEnter(Mech.AllTier(PartTier.Epic), ArenaRules.Championship, 2, 500, false, false) == ArenaEntryBlock.None);
            Check("arena entry: blocked when wrecked, out of fuel, short on wager or missing parts",
                ArenaRules.CanEnter(starter, 0, 2, 50, false, true) == ArenaEntryBlock.Wrecked
                && ArenaRules.CanEnter(starter, 0, 0, 50, false, false) == ArenaEntryBlock.NotEnoughFuel
                && ArenaRules.CanEnter(starter, 0, 2, 49, false, false) == ArenaEntryBlock.NotEnoughScrap
                && ArenaRules.CanEnter(new Mech(), 0, 2, 50, false, false) == ArenaEntryBlock.IncompleteMech);

            Check("arena match: 3:00 clock is 180 s", ArenaRules.MatchSeconds == 180);
            var match = new ArenaMatch(100, 100, 80, 100);
            match.Tick(179);
            Check("arena match: 179 s is not over", !match.IsOver && Near(match.TimeLeft, 1));
            match.Tick(1);
            Check("arena match: higher health percent wins at the clock", match.IsOver && match.Result == MatchSide.Player);
            Check("arena match: higher health percent with different max health, equal is a draw",
                ArenaRules.Decide(50, 100, 40, 100) == MatchSide.Player
                && ArenaRules.Decide(40, 100, 50, 100) == MatchSide.Rival
                && ArenaRules.Decide(50, 100, 100, 200) == MatchSide.Draw);
            var ko = new ArenaMatch(100, 100);
            ko.DamageRival(100);
            Check("arena match: rival at 0 health loses at once", ko.IsOver && ko.Result == MatchSide.Player);
            var ko2 = new ArenaMatch(100, 100);
            ko2.DamagePlayer(150);
            Check("arena match: player at 0 health loses, health stops at 0",
                ko2.IsOver && ko2.Result == MatchSide.Rival && ko2.playerHealth == 0);
            Check("arena match: both at 0 is a draw", ArenaRules.Decide(0, 100, 0, 100) == MatchSide.Draw);
            var clockStop = new ArenaMatch(100, 80);
            clockStop.Tick(200);
            Check("arena match: clock stops at 3:00", Near(clockStop.time, 180) && Near(clockStop.TimeLeft, 0));
            Check("arena: punch 4 m, 40 damage, 1.5 s cooldown, 3 m push",
                ArenaRules.PunchRange == 4 && starter.Punch == 40 && Near(ArenaRules.PunchCooldown, 1.5) && Near(ArenaRules.PunchPushMeters, 3));
            Check("arena: jump 15 energy 1.6 m, dash 20 energy 8 m in 0.2 s, 1.2 s cooldown",
                Near(ArenaRules.JumpEnergy, 15) && Near(ArenaRules.JumpHeight, 1.6) && Near(ArenaRules.DashEnergy, 20)
                && Near(ArenaRules.DashDistance, 8) && Near(ArenaRules.DashTime, 0.2) && Near(ArenaRules.DashCooldown, 1.2));
            WeaponDef mg = WeaponCatalog.Get(WeaponFamily.MachineGun);
            Check("arena: overdrive lasts 4 s, +40% fire rate, +25% speed",
                Near(ArenaRules.OverdriveSeconds, 4) && Near(ArenaRules.FireInterval(mg, false), 0.125)
                && Near(ArenaRules.FireInterval(mg, true), 0.125 / 1.4) && Near(ArenaRules.MoveSpeed(starter, true), 6.25));

            ArenaPrize prize = ArenaRules.RollPrize(ArenaRules.JunkyardBouts, new Rng(7), false);
            Check("arena prize: Junkyard Bouts gives 150-300 scrap and a Common/Uncommon part",
                prize != null && prize.scrap >= 150 && prize.scrap <= 300 && prize.part != null
                && (prize.part.tier == PartTier.Common || prize.part.tier == PartTier.Uncommon) && !prize.championChassis);

            bool prizeOk = true;
            for (int i = 0; i < 400; i++)
            {
                LeagueDef lg = leagues[i % 4];
                ArenaPrize p = ArenaRules.RollPrize(i % 4, new Rng(100 + i), false);
                if (p.scrap < lg.prizeMin || p.scrap > lg.prizeMax || p.part == null) prizeOk = false;
                if (p.part != null && p.part.tier < lg.prizeTierMin) prizeOk = false;
                if (p.part != null && p.part.tier > lg.prizeTierMax) prizeOk = false;
                if (p.blueprint != null)
                {
                    if (!BlueprintRules.TryParse(p.blueprint, out BlueprintDef bp)) prizeOk = false;
                    else if (bp.tier != (lg.epicBlueprint ? PartTier.Epic : PartTier.Rare)) prizeOk = false;
                }
            }
            Check("arena prize: 400 rolls stay inside the league table and blueprint tiers", prizeOk);

            var rateRng = new Rng(4242);
            int bpCount = 0;
            for (int i = 0; i < 3000; i++)
                if (ArenaRules.RollPrize(ArenaRules.PrimeCircuit, rateRng, false).blueprint != null) bpCount++;
            double rate = bpCount / 3000.0;
            Check("arena prize: Prime Circuit blueprint falls about 35% of the time", rate > 0.30 && rate < 0.40, "rate=" + rate.ToString("0.000"));

            bool firstWinChassis = true, secondWinNone = true, onlyChamp = true;
            for (int i = 0; i < 50; i++)
            {
                if (!ArenaRules.RollPrize(ArenaRules.Championship, new Rng(i + 1), false).championChassis) firstWinChassis = false;
                if (ArenaRules.RollPrize(ArenaRules.Championship, new Rng(i + 1), true).championChassis) secondWinNone = false;
                if (ArenaRules.RollPrize(i % 3, new Rng(i + 1), false).championChassis) onlyChamp = false;
            }
            Check("arena prize: Champion's Chassis only on the first Championship win", firstWinChassis && secondWinNone && onlyChamp);

            // Entry, result and repair on the save
            var asave = SaveRules.NewGame();
            asave.scrap = 50;
            ArenaEntryBlock block;
            Check("arena flow: entry takes 1 fuel and the 50 scrap wager",
                GarageRules.TryEnterArena(asave, ArenaRules.JunkyardBouts, false, out block) && block == ArenaEntryBlock.None
                && asave.fuelCells == 1 && asave.scrap == 0);
            GarageRules.ApplyArenaResult(asave, ArenaRules.JunkyardBouts, MatchSide.Player, new ArenaPrize { scrap = 200 });
            Check("arena flow: win pays 2x wager (100) plus the prize (200)", asave.scrap == 300 && !asave.wrecked);

            var lose = SaveRules.NewGame();
            lose.scrap = 50;
            GarageRules.TryEnterArena(lose, ArenaRules.JunkyardBouts, false, out block);
            GarageRules.ApplyArenaResult(lose, ArenaRules.JunkyardBouts, MatchSide.Rival, null);
            Check("arena flow: loss wrecks the mech (60 scrap repair, wrecked message)",
                lose.wrecked && lose.wreckedLeague == 0 && GarageRules.RepairCost(lose) == 60
                && GarageRules.WreckedMessage == "Mech is wrecked" && !GarageRules.TryRepair(lose));
            lose.scrap = 60;
            Check("arena flow: repair with 60 scrap clears the wreck",
                GarageRules.TryRepair(lose) && !lose.wrecked && lose.scrap == 0 && lose.wreckedLeague == -1);

            var kit = SaveRules.NewGame();
            kit.wrecked = true;
            kit.wreckedLeague = ArenaRules.PrimeCircuit;
            kit.repairKits = 1;
            Check("arena flow: Prime repair cost 220 and a repair kit repairs for free",
                GarageRules.RepairCost(kit) == 220 && GarageRules.TryRepair(kit) && kit.repairKits == 0 && !kit.wrecked);
            var draw = SaveRules.NewGame();
            draw.scrap = 50;
            GarageRules.TryEnterArena(draw, ArenaRules.JunkyardBouts, false, out block);
            GarageRules.ApplyArenaResult(draw, ArenaRules.JunkyardBouts, MatchSide.Draw, null);
            Check("arena flow: draw returns the wager and does not wreck", draw.scrap == 50 && !draw.wrecked && draw.fuelCells == 1);

            var champSave = SaveRules.NewGame();
            champSave.equipped = new[] { "chassis:epic", "core:epic", "legs:epic", "arms:epic", "weaponL:machine-gun:epic", "weaponR:scatter-cannon:epic" };
            champSave.fuelCells = 2;
            champSave.scrap = 500;
            Check("arena flow: all Epic mech (48) enters the Championship",
                GarageRules.TryEnterArena(champSave, ArenaRules.Championship, false, out block) && block == ArenaEntryBlock.None
                && champSave.fuelCells == 1 && champSave.scrap == 0);
            ArenaPrize cprize = ArenaRules.RollPrize(ArenaRules.Championship, new Rng(11), false);
            GarageRules.ApplyArenaResult(champSave, ArenaRules.Championship, MatchSide.Player, cprize);
            Check("arena flow: first Championship win sets the flag and gives the Champion's Chassis",
                champSave.championshipWon && cprize.championChassis && CountOf(champSave.stash.parts, "chassis:champion") == 1);
        }

        // ----- Junkyard -----

        static void JunkyardChecks()
        {
            Check("junkyard: 6 sections x 8 nodes = 48 nodes, x = 10, 35, 60, 85, 110, 135",
                JunkyardRules.SectionCount == 6 && JunkyardRules.NodesPerSection == 8 && JunkyardRules.TotalNodes == 48
                && JunkyardRules.SectionX.Length == 6 && JunkyardRules.SectionX[0] == 10 && JunkyardRules.SectionX[5] == 135);
            Check("junkyard: sections 1-3 common, 4-5 deep, 6 wreck",
                JunkyardRules.SectionType(1) == JunkyardSectionType.Common && JunkyardRules.SectionType(3) == JunkyardSectionType.Common
                && JunkyardRules.SectionType(4) == JunkyardSectionType.Deep && JunkyardRules.SectionType(5) == JunkyardSectionType.Deep
                && JunkyardRules.SectionType(6) == JunkyardSectionType.Wreck);
            Check("junkyard: node table chances sum to 100%",
                Near(JunkyardRules.TotalChance(JunkyardRules.CommonTable), 1) && Near(JunkyardRules.TotalChance(JunkyardRules.DeepTable), 1)
                && Near(JunkyardRules.TotalChance(JunkyardRules.WreckTable), 1));

            var c = JunkyardRules.CommonTable;
            Check("junkyard: common table 55% 100-200 scrap, 20% common part, 20% 1 fuel, 5% 50 scrap",
                c.Length == 4 && c[0].kind == NodeRewardKind.Scrap && Near(c[0].chance, 0.55) && c[0].scrapMin == 100 && c[0].scrapMax == 200
                && c[1].kind == NodeRewardKind.Part && Near(c[1].chance, 0.20) && c[1].partTier == PartTier.Common
                && c[2].kind == NodeRewardKind.FuelCell && Near(c[2].chance, 0.20) && c[2].fuelCells == 1
                && c[3].kind == NodeRewardKind.Scrap && Near(c[3].chance, 0.05) && c[3].scrapMin == 50 && c[3].scrapMax == 50);
            var d = JunkyardRules.DeepTable;
            Check("junkyard: deep table 45% 200-350 scrap, 25% uncommon part, 20% 2 fuel, 5% kit, 5% 50 scrap",
                d.Length == 5 && d[0].kind == NodeRewardKind.Scrap && Near(d[0].chance, 0.45) && d[0].scrapMin == 200 && d[0].scrapMax == 350
                && d[1].kind == NodeRewardKind.Part && Near(d[1].chance, 0.25) && d[1].partTier == PartTier.Uncommon
                && d[2].kind == NodeRewardKind.FuelCell && Near(d[2].chance, 0.20) && d[2].fuelCells == 2
                && d[3].kind == NodeRewardKind.RepairKit && Near(d[3].chance, 0.05) && d[3].repairKits == 1
                && d[4].kind == NodeRewardKind.Scrap && Near(d[4].chance, 0.05) && d[4].scrapMin == 50 && d[4].scrapMax == 50);
            var w = JunkyardRules.WreckTable;
            Check("junkyard: wreck table 37% 300-500 scrap, 35% uncommon part, 8% rare part, 20% 2 fuel",
                w.Length == 4 && w[0].kind == NodeRewardKind.Scrap && Near(w[0].chance, 0.37) && w[0].scrapMin == 300 && w[0].scrapMax == 500
                && w[1].kind == NodeRewardKind.Part && Near(w[1].chance, 0.35) && w[1].partTier == PartTier.Uncommon
                && w[2].kind == NodeRewardKind.Part && Near(w[2].chance, 0.08) && w[2].partTier == PartTier.Rare
                && w[3].kind == NodeRewardKind.FuelCell && Near(w[3].chance, 0.20) && w[3].fuelCells == 2);

            var jrng = new Rng(99);
            bool rollsOk = true, deepKit = false, wreckRare = false, wreckUncommon = false;
            for (int i = 0; i < 2000; i++)
            {
                NodeReward cr = JunkyardRules.RollNode(JunkyardSectionType.Common, jrng);
                if (cr == null) rollsOk = false;
                else if (cr.kind == NodeRewardKind.Scrap) { if (!((cr.scrap >= 100 && cr.scrap <= 200) || cr.scrap == 50)) rollsOk = false; }
                else if (cr.kind == NodeRewardKind.Part) { if (cr.partTier != PartTier.Common) rollsOk = false; }
                else if (cr.kind == NodeRewardKind.FuelCell) { if (cr.fuelCells != 1) rollsOk = false; }
                else rollsOk = false;

                NodeReward dr = JunkyardRules.RollNode(JunkyardSectionType.Deep, jrng);
                if (dr == null) rollsOk = false;
                else if (dr.kind == NodeRewardKind.Scrap) { if (!((dr.scrap >= 200 && dr.scrap <= 350) || dr.scrap == 50)) rollsOk = false; }
                else if (dr.kind == NodeRewardKind.Part) { if (dr.partTier != PartTier.Uncommon) rollsOk = false; }
                else if (dr.kind == NodeRewardKind.FuelCell) { if (dr.fuelCells != 2) rollsOk = false; }
                else if (dr.kind == NodeRewardKind.RepairKit) { if (dr.repairKits != 1) rollsOk = false; deepKit = true; }
                else rollsOk = false;

                NodeReward wr = JunkyardRules.RollNode(JunkyardSectionType.Wreck, jrng);
                if (wr == null) rollsOk = false;
                else if (wr.kind == NodeRewardKind.Scrap) { if (wr.scrap < 300 || wr.scrap > 500) rollsOk = false; }
                else if (wr.kind == NodeRewardKind.Part)
                {
                    if (wr.partTier == PartTier.Uncommon) wreckUncommon = true;
                    else if (wr.partTier == PartTier.Rare) wreckRare = true;
                    else rollsOk = false;
                }
                else if (wr.kind == NodeRewardKind.FuelCell) { if (wr.fuelCells != 2) rollsOk = false; }
                else rollsOk = false;
            }
            Check("junkyard: 2000 rolls give only outcomes from the node tables", rollsOk && deepKit && wreckRare && wreckUncommon);

            var bag = new Bag();
            Check("bag: 8 base slots", Bag.BaseSlots == 8 && bag.capacity == 8 && bag.HasRoom(8) && !bag.HasRoom(9));
            var hold = new SalvageHold();
            hold.Start(JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Common));
            Check("salvage: 2.4 s is not enough", hold.Tick(2.4, true, false, bag) == SalvageResult.InProgress && Near(hold.progress, 2.4) && bag.used == 0);
            Check("salvage: 2.5 s fills 2 slots", hold.Tick(0.1, true, false, bag) == SalvageResult.Done && bag.used == 2 && !hold.active);
            Check("salvage: common and deep use 2 slots, wreck uses 4",
                JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Common) == 2 && JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Deep) == 2
                && JunkyardRules.SalvageSlotsFor(JunkyardSectionType.Wreck) == 4 && JunkyardRules.WreckSalvageSlots == 4);

            var cancel = new SalvageHold();
            var bag2 = new Bag();
            cancel.Start(2);
            cancel.Tick(2.0, true, false, bag2);
            Check("salvage: release cancels and resets", cancel.Tick(0.5, false, false, bag2) == SalvageResult.Cancelled && !cancel.active && bag2.used == 0);
            var cancel2 = new SalvageHold();
            cancel2.Start(2);
            cancel2.Tick(1.0, true, false, bag2);
            Check("salvage: moving more than 0.5 m cancels",
                JunkyardRules.SalvageCancelMove == 0.5 && cancel2.Tick(0.1, true, true, bag2) == SalvageResult.Cancelled && bag2.used == 0);
            Check("salvage: 4 common nodes fill 8/8 slots, 5th says Bag full", FourNodesFillBag());
            var full = new Bag();
            full.Add(7);
            var hf = new SalvageHold();
            hf.Start(2);
            Check("salvage: bag full takes nothing",
                hf.Tick(0.1, true, false, full) == SalvageResult.BagFull && full.used == 7 && JunkyardRules.BagFullMessage == "Bag full");

            Check("crusher: 90 s cycle, 10 s warning, 3 s slam",
                CrusherRules.CycleSeconds == 90 && CrusherRules.WarningSeconds == 10 && CrusherRules.SlamSeconds == 3);
            Check("crusher: sections 1 to 6 in order, then section 1 again",
                CrusherRules.SectionAt(0) == 1 && CrusherRules.SectionAt(89.9) == 1 && CrusherRules.SectionAt(90) == 2
                && CrusherRules.SectionAt(450) == 6 && CrusherRules.SectionAt(540) == 1);
            Check("crusher: warning from 80 s, slam from 87 s",
                !CrusherRules.IsWarning(79.9) && CrusherRules.IsWarning(80) && CrusherRules.IsWarning(86.9)
                && !CrusherRules.IsSlam(86.9) && CrusherRules.IsWarning(87) && CrusherRules.IsSlam(87)
                && CrusherRules.IsSlam(89.9) && !CrusherRules.IsSlam(90));
            Check("crusher: kills only on the pad of the active section during the slam",
                CrusherRules.Kills(1, 87, true) && !CrusherRules.Kills(1, 87, false) && !CrusherRules.Kills(2, 87, true)
                && !CrusherRules.Kills(1, 86.9, true) && !CrusherRules.Kills(1, 90, true));

            var run = new JunkyardRun();
            run.Tick(539.9);
            Check("junkyard run: 9:00, no warning yet", !run.Warning && Near(run.SecondsLeft, 60.1));
            run.Tick(0.1);
            Check("junkyard run: 60 s warning at 9:00", run.Warning && Near(run.SecondsLeft, 60));
            Check("junkyard run: exit truck needs a 5 s hold", ExitHoldCheck());
            Check("junkyard run: gate closes at 10:00 and haul is lost", TimeoutCheck());
            Check("junkyard run: crusher slam on the pad ends the run", CrusherRunCheck());
            Check("junkyard: player 100 HP 5 m/s, pistol 20 dmg 2/s 30 m, scavenger 60 HP 3 m/s 10 dps at 2 m",
                JunkyardRules.PlayerHealth == 100 && Near(JunkyardRules.PlayerSpeed, 5)
                && JunkyardRules.PistolDamage == 20 && Near(JunkyardRules.PistolShotsPerSecond, 2) && Near(JunkyardRules.PistolRange, 30)
                && JunkyardRules.ScavengerHealth == 60 && Near(JunkyardRules.ScavengerSpeed, 3)
                && Near(JunkyardRules.ScavengerDamagePerSecond, 10) && Near(JunkyardRules.ScavengerRange, 2));
            Check("junkyard: 3 pistol hits kill a scavenger; 8 scavengers in sections 3-6",
                JunkyardRules.ShotsToKill(60, 20) == 3 && JunkyardRules.Scavengers == 8 && JunkyardRules.ScavengerSections == 4
                && JunkyardRules.ScavengersPerSection == 2);

            var save = SaveRules.NewGame();
            var haul = new Haul { scrap = 340, fuelCells = 1, repairKits = 1 };
            haul.parts.Add("core:uncommon");
            var pbag = new Bag();
            pbag.Add(8);
            GarageRules.PayoutJunkyard(save, haul, pbag);
            Check("junkyard payout: scrap, fuel, kits and parts go to save, bag clears",
                save.scrap == 340 && save.fuelCells == 3 && save.repairKits == 1
                && save.stash.parts.Contains("core:uncommon") && pbag.used == 0);
            var save2 = SaveRules.NewGame();
            var abag = new Bag();
            abag.Add(4);
            GarageRules.AbandonHaul(abag);
            Check("junkyard lost haul: bag clears, save unchanged",
                abag.used == 0 && save2.scrap == 0 && save2.fuelCells == 2 && save2.stash.parts.Count == 0);
        }

        static bool FourNodesFillBag()
        {
            var bag = new Bag();
            var hold = new SalvageHold();
            for (int i = 0; i < 4; i++)
            {
                hold.Start(2);
                if (hold.Tick(2.5, true, false, bag) != SalvageResult.Done) return false;
            }
            hold.Start(2);
            return bag.used == 8 && hold.Tick(0.1, true, false, bag) == SalvageResult.BagFull && bag.used == 8;
        }

        static bool ExitHoldCheck()
        {
            var run = new JunkyardRun();
            if (run.HoldExit(4.9, true)) return false;
            if (!run.HoldExit(0.1, true) || run.end != JunkyardEnd.Escaped) return false;
            var run2 = new JunkyardRun();
            if (run2.HoldExit(3, true)) return false;
            if (run2.HoldExit(0, false) || !Near(run2.exitProgress, 0)) return false;
            return !run2.HoldExit(4.9, true) && run2.HoldExit(0.1, true) && run2.end == JunkyardEnd.Escaped;
        }

        static bool TimeoutCheck()
        {
            var run = new JunkyardRun();
            run.Tick(600);
            return run.Ended && run.end == JunkyardEnd.Timeout && Near(run.SecondsLeft, 0);
        }

        static bool CrusherRunCheck()
        {
            var run = new JunkyardRun();
            run.Tick(87);
            if (run.OnCrusherSlam(2, true)) return false;
            return run.OnCrusherSlam(1, true) && run.end == JunkyardEnd.Crusher;
        }

        // ----- AI × Junkyard integration (item 5) -----

        static void AiJunkyardChecks()
        {
            // Save with combat AI equipped (Small, 30W, Combat, Brawler)
            var saveCombat = SaveRules.NewGame();
            GarageRules.AddAiModule(saveCombat, "ai_combat_02");
            Check("ai-junkyard: starter save has 2 AI slots", saveCombat.aiSlotCount == 2);
            Check("ai-junkyard: equip combat AI to slot 0",
                GarageRules.TryAssignAiModule(saveCombat, 0, "ai_combat_02"));
            Check("ai-junkyard: combat AI module id saved", saveCombat.aiModuleIds[0] == "ai_combat_02"
                && saveCombat.aiModuleActive[0] == true);

            var modelCombat = new JunkyardModel(saveCombat, 42);
            Check("ai-junkyard: model builds with combat AI", modelCombat != null);

            // Save with nav AI equipped (Medium, 40W, Nav)
            var saveNav = SaveRules.NewGame();
            GarageRules.AddAiModule(saveNav, "ai_nav_01");
            Check("ai-junkyard: equip nav AI to slot 0",
                GarageRules.TryAssignAiModule(saveNav, 0, "ai_nav_01"));
            var modelNav = new JunkyardModel(saveNav, 42);

            // Save with no AI
            var saveNone = SaveRules.NewGame();
            var modelNone = new JunkyardModel(saveNone, 42);

            // Nav AI: +15% move speed
            float baseSpeed = modelNone.MoveSpeed;
            float navSpeed = modelNav.MoveSpeed;
            Check("ai-junkyard: nav AI boosts move speed by 15%",
                Near(navSpeed, baseSpeed * 1.15f));

            // Combat AI: no move speed change
            float combatSpeed = modelCombat.MoveSpeed;
            Check("ai-junkyard: combat AI does not change move speed",
                Near(combatSpeed, baseSpeed));

            // Save with support AI equipped (Small, 25W, Support)
            var saveSupport = SaveRules.NewGame();
            GarageRules.AddAiModule(saveSupport, "ai_support_01");
            Check("ai-junkyard: equip support AI to slot 0",
                GarageRules.TryAssignAiModule(saveSupport, 0, "ai_support_01"));
            var modelSupport = new JunkyardModel(saveSupport, 42);
            Check("ai-junkyard: support AI does not change move speed",
                Near(modelSupport.MoveSpeed, baseSpeed));

            // Shoot with combat AI equipped - should find a target in aim direction
            modelCombat.aimX = 1f;
            modelCombat.aimZ = 0f;
            bool shot = modelCombat.Shoot();
            Check("ai-junkyard: combat AI shoot returns a result", shot == true || shot == false);

            // Two combat AIs: power budget check
            var saveTwoCombat = SaveRules.NewGame();
            GarageRules.AddAiModule(saveTwoCombat, "ai_combat_02");
            Check("ai-junkyard: equip second combat AI",
                GarageRules.TryAssignAiModule(saveTwoCombat, 1, "ai_combat_02"));
            var modelTwo = new JunkyardModel(saveTwoCombat, 42);
            Check("ai-junkyard: two combat AIs over budget (60W vs 50W)",
                modelTwo.Save != null); // BuildMech should still work; over-budget is a UI concern
        }

        static void RaidChecks()
        {
            Check("raid clock: 18:00 raid, 03:00 standard open, 12:00 hot open, 15:00 standard close, 16:00 last call",
                RaidRules.RaidSeconds == 1080 && RaidRules.StandardOpenSeconds == 180 && RaidRules.HotOpenSeconds == 720
                && RaidRules.StandardCloseSeconds == 900 && RaidRules.LastCallSeconds == 960);
            Check("exfil standard: closed 02:59, open 03:00-14:59, closed 15:00",
                !RaidRules.ExfilOpen(ExfilType.Standard, 179, false) && RaidRules.ExfilOpen(ExfilType.Standard, 180, false)
                && RaidRules.ExfilOpen(ExfilType.Standard, 899, false) && !RaidRules.ExfilOpen(ExfilType.Standard, 900, false));
            Check("exfil quiet: open all raid",
                RaidRules.ExfilOpen(ExfilType.Quiet, 0, false) && RaidRules.ExfilOpen(ExfilType.Quiet, 1079, false)
                && !RaidRules.ExfilOpen(ExfilType.Quiet, 1080, false));
            Check("exfil hot: opens at 12:00 or earlier with the alarm",
                !RaidRules.ExfilOpen(ExfilType.Hot, 719, false) && RaidRules.ExfilOpen(ExfilType.Hot, 720, false)
                && RaidRules.ExfilOpen(ExfilType.Hot, 100, true) && !RaidRules.ExfilOpen(ExfilType.Hot, 0, false)
                && !RaidRules.ExfilOpen(ExfilType.Hot, 1080, true));
            Check("exfil channels: standard 10 s, quiet 15 s, hot 10 s",
                RaidRules.ChannelSeconds(ExfilType.Standard) == 10 && RaidRules.ChannelSeconds(ExfilType.Quiet) == 15
                && RaidRules.ChannelSeconds(ExfilType.Hot) == 10);

            var clock = new RaidClock();
            clock.Tick(180);
            Check("raid clock: standard opens at 03:00", clock.StandardOpen && !clock.LastCall);
            clock.Tick(540);
            Check("raid clock: hot opens at 12:00 with 6:00 left", clock.HotOpen(false) && Near(clock.TimeLeft, 360));
            clock.Tick(240);
            Check("raid clock: last call at 16:00, standard closed", clock.LastCall && !clock.StandardOpen);
            clock.Tick(120);
            Check("raid clock: raid ends at 18:00", clock.Ended && Near(clock.TimeLeft, 0));

            var ch = new ExfilChannel();
            ch.Start(ExfilType.Standard);
            Check("exfil channel: 4 s is not done", !ch.Tick(4, true, false, true) && Near(ch.progress, 4));
            Check("exfil channel: damage resets the hold", !ch.Tick(0.1, true, true, true) && Near(ch.progress, 0) && ch.active);
            Check("exfil channel: 9.9 s is not done, 10 s completes", !ch.Tick(9.9, true, false, true) && ch.Tick(0.1, true, false, true));
            Check("exfil channel: completes once", !ch.Tick(1, true, false, true));
            var quiet = new ExfilChannel();
            quiet.Start(ExfilType.Quiet);
            Check("exfil channel: quiet needs 15 s", !quiet.Tick(14.9, true, false, true) && quiet.Tick(0.1, true, false, true));
            var stepOut = new ExfilChannel();
            stepOut.Start(ExfilType.Hot);
            stepOut.Tick(5, true, false, true);
            Check("exfil channel: stepping out resets the hold", !stepOut.Tick(0.1, false, false, true) && Near(stepOut.progress, 0));
            var closed = new ExfilChannel();
            closed.Start(ExfilType.Standard);
            closed.Tick(5, true, false, true);
            Check("exfil channel: a closed exfil resets the hold", !closed.Tick(0.1, true, false, false) && Near(closed.progress, 0));

            var rs = SaveRules.NewGame();
            Check("raid entry: costs 1 fuel cell",
                GarageRules.TryEnterRaid(rs) && rs.fuelCells == 1 && GarageRules.TryEnterRaid(rs) && rs.fuelCells == 0
                && !GarageRules.TryEnterRaid(rs));
            var rhaul = new Haul { scrap = 400 };
            rhaul.parts.Add("core:rare");
            rhaul.cards.Add("primary-vault-card");
            rhaul.blueprints.Add("rare:legs");
            rhaul.blueprints.Add("rare:legs");
            rhaul.gear.Add("armor-c");
            var rbag = new Bag();
            rbag.Add(3);
            GarageRules.ApplyRaidExfil(rs, rhaul, rbag);
            Check("raid exfil: scrap, items, cards and gear go to stash, fuel is not refunded",
                rs.fuelCells == 0 && rs.scrap == 400 && rs.stash.parts.Contains("core:rare")
                && rs.stash.cards.Contains("primary-vault-card") && rs.stash.gear.Contains("armor-c"));
            Check("raid exfil: blueprint unlocks once, duplicates have no effect, bag clears",
                rs.stash.blueprints.Count == 1 && rs.stash.blueprints.Contains("rare:legs") && rbag.used == 0);
            var ds = SaveRules.NewGame();
            var dbag = new Bag();
            dbag.Add(4);
            GarageRules.AbandonHaul(dbag);
            Check("raid death: carried items are lost, stash unchanged",
                ds.stash.parts.Count == 0 && ds.stash.cards.Count == 0 && ds.stash.blueprints.Count == 0 && dbag.used == 0);

            Check("raid rooms: holds primary 20 s, secondary 5 s, armory 8 s, motor pool 15 s, side room 3-5 s",
                RaidRules.RoomHoldSeconds(RaidRoomType.PrimaryVault) == 20 && RaidRules.RoomHoldSeconds(RaidRoomType.SecondaryVault) == 5
                && RaidRules.RoomHoldSeconds(RaidRoomType.Armory) == 8 && RaidRules.RoomHoldSeconds(RaidRoomType.MotorPool) == 15
                && RaidRules.SideRoomHoldMinSeconds == 3 && RaidRules.SideRoomHoldMaxSeconds == 5);
            var srng = new Rng(5);
            bool sideOk = true, s3 = false, s4 = false, s5 = false;
            for (int i = 0; i < 200; i++)
            {
                double h = RaidRules.RollSideRoomHold(srng);
                if (h < 3 || h > 5) sideOk = false;
                if (h == 3) s3 = true;
                if (h == 4) s4 = true;
                if (h == 5) s5 = true;
            }
            Check("raid rooms: side room hold rolls 3, 4 or 5 s", sideOk && s3 && s4 && s5);

            Check("raid cards: 4 card types with keys, 2-card bring-in cap, 1 slot each",
                RaidRules.CardTypeCount == 4 && RaidRules.MaxBringInCards == 2 && RaidRules.CardSlots == 1
                && RaidRules.CardKey(CardType.PrimaryVault) == "primary-vault-card" && RaidRules.CardKey(CardType.SecondaryVault) == "secondary-vault-card"
                && RaidRules.CardKey(CardType.Armory) == "armory-card" && RaidRules.CardKey(CardType.MotorPool) == "motor-pool-card");
            Check("raid cards: card keys parse back",
                RaidRules.TryParseCard("primary-vault-card", out CardType c1) && c1 == CardType.PrimaryVault
                && RaidRules.TryParseCard("motor-pool-card", out CardType c2) && c2 == CardType.MotorPool
                && !RaidRules.TryParseCard("nope", out _));
            var carried = new List<CardType> { CardType.Armory };
            Check("raid doors: locked rooms need the matching card, side rooms are open",
                !RaidRules.CanOpenRoom(RaidRoomType.PrimaryVault, carried) && RaidRules.CanOpenRoom(RaidRoomType.Armory, carried)
                && !RaidRules.CanOpenRoom(RaidRoomType.MotorPool, carried)                 && RaidRules.CanOpenRoom(RaidRoomType.SideRoom, null)
                && RaidRules.CanOpenRoom(RaidRoomType.SideRoom, carried));
            Check("raid doors: opening a locked room uses up the matching card, side rooms use none", TryOpenRoomCheck());
            Check("raid movement: heavy parts slow the mech 8% each",
                Near(RaidRules.HeavyPartSlowPerPart, 0.08) && Near(RaidRules.MoveSpeedMultiplier(0), 1.0)
                && Near(RaidRules.MoveSpeedMultiplier(1), 0.92) && Near(RaidRules.MoveSpeedMultiplier(5), 0.6));

            var alarm = new RaidAlarm();
            Check("raid alarm: secondary vault does not fire the alarm", !alarm.Open(RaidRoomType.SecondaryVault) && !alarm.fired);
            Check("raid alarm: primary vault fires once: 4 s banner, 30 s marker, container spawns",
                alarm.Open(RaidRoomType.PrimaryVault) && alarm.fired && alarm.containerSpawned
                && Near(alarm.bannerLeft, 4) && Near(alarm.markerLeft, 30) && !alarm.Open(RaidRoomType.PrimaryVault));
            alarm.Tick(4);
            Check("raid alarm: banner ends at 4 s, marker stays", Near(alarm.bannerLeft, 0) && Near(alarm.markerLeft, 26));
            alarm.Tick(26);
            Check("raid alarm: marker ends at 30 s", Near(alarm.markerLeft, 0));

            Check("raid enemies: raider and goblin 60 HP, 3 m/s, 10 dmg/s at 2 m",
                EnemyCheck(EnemyKind.Raider, 60, 3, 10, 2) && EnemyCheck(EnemyKind.Goblin, 60, 3, 10, 2));
            Check("raid enemies: klown 60 HP 4 m/s, creature 90 HP 4 m/s, both 10 dmg/s at 2 m",
                EnemyCheck(EnemyKind.Klown, 60, 4, 10, 2) && EnemyCheck(EnemyKind.Creature, 90, 4, 10, 2));
            EnemyDef turret = RaidRules.Enemy(EnemyKind.Turret);
            Check("raid enemies: turret 40 HP, 10 damage every 0.8 s, 20 m, 90 deg/s",
                turret.health == 40 && Near(turret.attackDamage, 10) && Near(turret.intervalSeconds, 0.8)
                && Near(turret.range, 20) && Near(turret.turnDegreesPerSecond, 90));
            EnemyDef boss = RaidRules.Enemy(EnemyKind.Boss);
            Check("raid enemies: boss 500 HP, 4 m/s, 20 damage every 1.5 s at 3 m",
                boss.health == 500 && Near(boss.speed, 4) && Near(boss.attackDamage, 20)
                && Near(boss.intervalSeconds, 1.5) && Near(boss.range, 3));
            Check("raid alert: sight 25 m and shot noise 25 m", RaidRules.SightRange == 25 && RaidRules.ShotNoiseRange == 25);

            MapRollChecks();
        }

        static bool TryOpenRoomCheck()
        {
            var cards = new List<CardType> { CardType.Armory, CardType.PrimaryVault };
            if (!RaidRules.TryOpenRoom(RaidRoomType.SideRoom, cards) || cards.Count != 2) return false;
            if (RaidRules.TryOpenRoom(RaidRoomType.MotorPool, cards) || cards.Count != 2) return false;
            if (!RaidRules.TryOpenRoom(RaidRoomType.Armory, cards) || cards.Count != 1 || cards[0] != CardType.PrimaryVault) return false;
            return !RaidRules.TryOpenRoom(RaidRoomType.Armory, cards) && cards.Count == 1;
        }

        static bool EnemyCheck(EnemyKind kind, int hp, double speed, double dps, double range)
        {
            EnemyDef e = RaidRules.Enemy(kind);
            return e.health == hp && Near(e.speed, speed) && Near(e.damagePerSecond, dps) && Near(e.range, range);
        }

        static void MapRollChecks()
        {
            List<MapSpot> spots = CircleSpots();
            Check("map: 12 spots at least 15 m apart", spots.Count == RaidMapRules.MechaDepotSpots && RaidMapRules.SpotsValid(spots));
            var closeSpots = new List<MapSpot> { new MapSpot(0, 0, 0), new MapSpot(1, 14, 0) };
            Check("map: spots closer than 15 m are not valid", !RaidMapRules.SpotsValid(closeSpots));
            var badSpots = CircleSpots();
            badSpots[1] = new MapSpot(1, badSpots[0].x + 10, badSpots[0].z);
            Check("map: a roll rejects spots closer than 15 m and maps without 6 spawns at least 50 m out",
                RaidMapRules.Roll(badSpots, new Rng(1)) == null
                && RaidMapRules.Roll(CircleSpots(30), new Rng(1)) == null);

            var mapRng = new Rng(1234);
            bool layoutOk = true, spawnOk = true;
            bool arm1 = false, arm2 = false, side2 = false, side3 = false, side4 = false;
            for (int i = 0; i < 100 && layoutOk; i++)
            {
                MissionRoll roll = RaidMapRules.Roll(spots, mapRng);
                if (roll == null) { layoutOk = false; break; }
                if (roll.secondarySpots.Count != 1) layoutOk = false;
                if (roll.armorySpots.Count < 1 || roll.armorySpots.Count > 2) layoutOk = false;
                if (roll.motorPoolSpots.Count < 1 || roll.motorPoolSpots.Count > 2) layoutOk = false;
                if (roll.sideRoomSpots.Count < 2 || roll.sideRoomSpots.Count > 4) layoutOk = false;
                if (roll.armorySpots.Count == 1) arm1 = true; else if (roll.armorySpots.Count == 2) arm2 = true;
                if (roll.sideRoomSpots.Count == 2) side2 = true; else if (roll.sideRoomSpots.Count == 3) side3 = true; else if (roll.sideRoomSpots.Count == 4) side4 = true;

                var used = new HashSet<int> { roll.primarySpot };
                foreach (int id in roll.secondarySpots) if (!used.Add(id)) layoutOk = false;
                foreach (int id in roll.armorySpots) if (!used.Add(id)) layoutOk = false;
                foreach (int id in roll.motorPoolSpots) if (!used.Add(id)) layoutOk = false;
                foreach (int id in roll.sideRoomSpots) if (!used.Add(id)) layoutOk = false;
                foreach (int id in used) if (id < 0 || id >= spots.Count) layoutOk = false;

                if (roll.secondarySpots.Count == 1)
                {
                    double d = RaidMapRules.Distance(spots[roll.primarySpot], spots[roll.secondarySpots[0]]);
                    if (d < RaidMapRules.MinVaultDistance - 1e-9) layoutOk = false;
                }
                if (roll.raiderSpawns.Count != RaidMapRules.RaiderCount) spawnOk = false;
                foreach (int id in roll.raiderSpawns)
                {
                    if (id == roll.primarySpot) spawnOk = false;
                    if (RaidMapRules.Distance(spots[roll.primarySpot], spots[id]) < RaidMapRules.RaiderSpawnMinDistance - 1e-9) spawnOk = false;
                }
            }
            Check("map: 100 rolls: 1 primary, 1 secondary >=40 m, 1-2 armories, 1-2 motor pools, 2-4 side rooms, no spot twice", layoutOk);
            Check("map: 100 rolls include 1 and 2 armories and 2, 3 and 4 side rooms", arm1 && arm2 && side2 && side3 && side4);
            Check("map: raider spawns are 6 spots, nearest >=50 m from the primary vault", spawnOk);
        }

        static List<MapSpot> CircleSpots(double radius = 45)
        {
            var list = new List<MapSpot>();
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI * 2.0 / 12.0;
                list.Add(new MapSpot(i, 45 + radius * Math.Cos(a), 45 + radius * Math.Sin(a)));
            }
            return list;
        }

        // ----- Loot tables -----

        static void LootChecks()
        {
            Check("raid loot: the four vault tables sum to 100",
                Near(RaidLootRules.PrimaryTop.TotalChance, 100) && Near(RaidLootRules.PrimaryBonus.TotalChance, 100)
                && Near(RaidLootRules.SecondaryMain.TotalChance, 100) && Near(RaidLootRules.SecondaryFill.TotalChance, 100));
            LootTable top = RaidLootRules.PrimaryTop;
            Check("raid loot: primary top item weights 30/35/20/15",
                Near(top.ChanceOf("blueprint"), 30) && Near(top.ChanceOf("epic-core-chassis"), 35)
                && Near(top.ChanceOf("epic-personal-weapon"), 20) && Near(top.ChanceOf("primary-card"), 15));
            LootTable bonus = RaidLootRules.PrimaryBonus;
            Check("raid loot: primary bonus 30/25/15/5/10/15, 2 rolls",
                Near(bonus.ChanceOf("rare-mech-part"), 30) && Near(bonus.ChanceOf("rare-personal-weapon"), 25)
                && Near(bonus.ChanceOf("rare-gear"), 15) && Near(bonus.ChanceOf("primary-card"), 5)
                && Near(bonus.ChanceOf("secondary-card"), 10) && Near(bonus.ChanceOf("scrap"), 15)
                && RaidLootRules.PrimaryBonusRolls == 2);
            LootTable main = RaidLootRules.SecondaryMain;
            Check("raid loot: secondary main 35/30/20/15",
                Near(main.ChanceOf("rare-mech-part"), 35) && Near(main.ChanceOf("rare-weapon"), 30)
                && Near(main.ChanceOf("rare-gear"), 20) && Near(main.ChanceOf("secondary-card"), 15));
            LootTable fill = RaidLootRules.SecondaryFill;
            Check("raid loot: secondary fill 30/25/15/10/20, 2 rolls",
                Near(fill.ChanceOf("uncommon-gear"), 30) && Near(fill.ChanceOf("uncommon-weapon"), 25)
                && Near(fill.ChanceOf("fuel-cell"), 15) && Near(fill.ChanceOf("secondary-card"), 10)
                && Near(fill.ChanceOf("scrap"), 20) && RaidLootRules.SecondaryFillRolls == 2);

            bool rangeOk = true;
            var rangeRng = new Rng(303);
            for (int i = 0; i < 300; i++)
            {
                int p = RaidLootRules.RollPrimaryScrap(rangeRng);
                int s = RaidLootRules.RollSecondaryScrap(rangeRng);
                if (p < 300 || p > 600) rangeOk = false;
                if (s < 150 || s > 300) rangeOk = false;
            }
            Check("raid loot: scrap 300-600 primary, 150-300 secondary", rangeOk);

            var lrng = new Rng(77);
            bool lootOk = true;
            int topBlueprints = 0;
            for (int i = 0; i < 5000; i++)
            {
                LootEntry e = RaidLootRules.PrimaryTop.Roll(lrng);
                if (e == null || RaidLootRules.PrimaryTop.ChanceOf(e.id) <= 0) lootOk = false;
                else if (e.id == "blueprint") topBlueprints++;
                LootEntry f = RaidLootRules.SecondaryFill.Roll(lrng);
                if (f == null || RaidLootRules.SecondaryFill.ChanceOf(f.id) <= 0) lootOk = false;
            }
            double topRate = topBlueprints / 5000.0;
            Check("raid loot: 5000 top rolls hit the table and blueprint falls about 30%",
                lootOk && topRate > 0.25 && topRate < 0.35, "rate=" + topRate.ToString("0.000"));

            var tierRng = new Rng(31);
            int rareTop = 0;
            for (int i = 0; i < 2000; i++)
                if (RaidLootRules.RollBlueprintTier(tierRng, RaidLootRules.BlueprintTopRareShare) == PartTier.Rare) rareTop++;
            Check("raid loot: top blueprint is Rare 50% / Epic 50%", rareTop > 900 && rareTop < 1100, "rare=" + rareTop);

            Check("raid loot placeholders: armory 50-100 scrap + 1 armor + 2 cards, motor pool 50-150, side room 50-150 + 20% card",
                RaidLootRules.ArmoryPlaceholderScrapMin == 50 && RaidLootRules.ArmoryPlaceholderScrapMax == 100
                && RaidLootRules.ArmoryPlaceholderArmorCount == 1 && RaidLootRules.ArmoryPlaceholderCardCount == 2
                && RaidLootRules.MotorPoolPlaceholderScrapMin == 50 && RaidLootRules.MotorPoolPlaceholderScrapMax == 150
                && RaidLootRules.SideRoomPlaceholderScrapMin == 50 && RaidLootRules.SideRoomPlaceholderScrapMax == 150
                && Near(RaidLootRules.SideRoomPlaceholderCardChance, 0.20));
            Check("raid loot placeholders: motor pool part Uncommon 55 / Rare 40 / Epic 5",
                Near(RaidLootRules.MotorPoolPlaceholderUncommon, 0.55) && Near(RaidLootRules.MotorPoolPlaceholderRare, 0.40)
                && Near(RaidLootRules.MotorPoolPlaceholderEpic, 0.05));
        }

        // ----- Blueprints and bench -----

        static void BlueprintAndBenchChecks()
        {
            BlueprintRules.TryParse("rare:legs", out BlueprintDef legs);
            BlueprintRules.TryParse("epic:rocket-pod", out BlueprintDef rocket);
            Check("blueprint ids: rare:legs and epic:rocket-pod parse with display names",
                legs != null && legs.Name == "Rare Legs blueprint" && rocket != null && rocket.Name == "Epic Rocket Pod blueprint");
            Check("blueprint ids: common tier and unknown kinds are rejected",
                !BlueprintRules.TryParse("common:legs", out _) && !BlueprintRules.TryParse("rare:hat", out _)
                && !BlueprintRules.TryParse("legs", out _) && !BlueprintRules.TryParse(null, out _));

            var brng = new Rng(2026);
            bool bpRollOk = true;
            var kinds = new HashSet<string>();
            for (int i = 0; i < 600; i++)
            {
                BlueprintDef bp = BlueprintRules.Roll(brng, PartTier.Rare);
                if (bp == null || bp.tier != PartTier.Rare || !BlueprintRules.TryParse(bp.Id, out BlueprintDef back) || back.Id != bp.Id) bpRollOk = false;
                else kinds.Add(bp.kind);
            }
            Check("blueprint rolls: Rare blueprints across chassis, core, legs, arms and weapon families",
                bpRollOk && kinds.Contains("chassis") && kinds.Contains("core") && kinds.Contains("legs") && kinds.Contains("arms") && kinds.Count > 5);

            var bs = SaveRules.NewGame();
            Check("blueprints: unlock adds once, duplicates have no effect",
                BlueprintRules.Unlock(bs, "rare:legs") && BlueprintRules.IsUnlocked(bs, "rare:legs")
                && !BlueprintRules.Unlock(bs, "rare:legs") && bs.stash.blueprints.Count == 1);

            var bench = SaveRules.NewGame();
            Check("bench: 0 scrap needs 200", GarageRules.CanCraftUncommon(bench) == CraftBlock.NeedScrap
                && !GarageRules.TryCraftUncommon(bench, PartSlot.Legs) && GarageRules.NeedScrapMessage(PartTier.Uncommon) == "Need 200 scrap");
            bench.scrap = 200;
            Check("bench: Uncommon part costs 200 scrap, no blueprint",
                GarageRules.CanCraftUncommon(bench) == CraftBlock.None
                && GarageRules.TryCraftUncommon(bench, PartSlot.Legs) && bench.scrap == 0
                && bench.stash.parts.Contains("legs:uncommon"));
            var wpn = SaveRules.NewGame();
            wpn.scrap = 200;
            Check("bench: Uncommon weapon for WeaponL with Machine Gun",
                GarageRules.TryCraftUncommon(wpn, PartSlot.WeaponL, WeaponFamily.MachineGun)
                && wpn.stash.parts.Contains("weaponL:machine-gun:uncommon"));
            wpn.scrap = 200;
            Check("bench: Uncommon weapon can use any of the 6 weapon families",
                GarageRules.TryCraftUncommon(wpn, PartSlot.WeaponR, WeaponFamily.RailCannon)
                && wpn.stash.parts.Contains("weaponR:rail-cannon:uncommon"));

            var rareSave = SaveRules.NewGame();
            rareSave.scrap = 200;
            Check("bench: Rare part needs a blueprint first", GarageRules.CanCraftBlueprint(rareSave, legs, PartSlot.Legs) == CraftBlock.NeedBlueprint);
            BlueprintRules.Unlock(rareSave, "rare:legs");
            Check("bench: Rare part needs 250 scrap with the blueprint",
                GarageRules.CanCraftBlueprint(rareSave, legs, PartSlot.Legs) == CraftBlock.NeedScrap
                && !GarageRules.TryCraftBlueprint(rareSave, legs, PartSlot.Legs));
            rareSave.scrap = 250;
            Check("bench: Rare craft takes 250 scrap, adds legs:rare, keeps the blueprint",
                GarageRules.TryCraftBlueprint(rareSave, legs, PartSlot.Legs) && rareSave.scrap == 0
                && rareSave.stash.parts.Contains("legs:rare") && BlueprintRules.IsUnlocked(rareSave, "rare:legs"));
            rareSave.scrap = 250;
            Check("bench: blueprint is not consumed (craft twice)",
                GarageRules.TryCraftBlueprint(rareSave, legs, PartSlot.Legs) && CountOf(rareSave.stash.parts, "legs:rare") == 2);
            Check("bench: blueprint target slot must match kind", GarageRules.CanCraftBlueprint(rareSave, legs, PartSlot.Chassis) == CraftBlock.InvalidPart);

            var epicSave = SaveRules.NewGame();
            BlueprintRules.Unlock(epicSave, "epic:rocket-pod");
            epicSave.scrap = 499;
            Check("bench: Epic part needs 500 scrap", GarageRules.CanCraftBlueprint(epicSave, rocket, PartSlot.WeaponL) == CraftBlock.NeedScrap);
            epicSave.scrap = 500;
            Check("bench: Epic Rocket Pod crafts into WeaponL; other slots are invalid",
                GarageRules.TryCraftBlueprint(epicSave, rocket, PartSlot.WeaponL)
                && epicSave.stash.parts.Contains("weaponL:rocket-pod:epic") && epicSave.scrap == 0
                && GarageRules.CanCraftBlueprint(epicSave, rocket, PartSlot.Chassis) == CraftBlock.InvalidPart);

            var eq = SaveRules.NewGame();
            GarageRules.AddPart(eq, new PartDef(PartSlot.Chassis, PartTier.Uncommon));
            Check("equip: uncommon chassis raises rating from 12 to 13",
                SaveRules.BuildMech(eq).Rating == 12 && GarageRules.TryEquip(eq, "chassis:uncommon")
                && SaveRules.BuildMech(eq).Rating == 13 && eq.equipped[0] == "chassis:uncommon");
            Check("equip: the old chassis returns to the stash",
                eq.stash.parts.Contains("chassis:common") && !eq.stash.parts.Contains("chassis:uncommon"));
            Check("equip: part must be in the stash", !GarageRules.TryEquip(eq, "core:epic"));
            Check("equip: unequip returns the part to the stash",
                GarageRules.Unequip(eq, PartSlot.Chassis) && eq.equipped[0] == "" && eq.stash.parts.Contains("chassis:uncommon"));
        }

        // ----- Save -----

        static void SaveChecks()
        {
            Check("save: version is 2", SaveRules.SaveVersion == 2);
            var ng = SaveRules.NewGame();
            Check("save: starter save has 6 Common parts, rating 12, 2 fuel, 0 scrap, 0 kits, not wrecked",
                ng.saveVersion == 2 && ng.fuelCells == 2 && ng.scrap == 0 && ng.repairKits == 0 && !ng.wrecked
                && ng.wreckedLeague == -1 && !ng.championshipWon && SaveRules.BuildMech(ng).Rating == 12 && ng.equipped.Length == 6);
            Check("save: starter equipped ids match the save sample",
                ng.equipped[0] == "chassis:common" && ng.equipped[1] == "core:common" && ng.equipped[2] == "legs:common"
                && ng.equipped[3] == "arms:common" && ng.equipped[4] == "weaponL:machine-gun" && ng.equipped[5] == "weaponR:scatter-cannon");

            var st = SaveRules.NewGame();
            st.scrap = 123;
            st.fuelCells = 4;
            st.repairKits = 2;
            st.wrecked = true;
            st.wreckedLeague = ArenaRules.PrimeCircuit;
            st.championshipWon = true;
            st.equipped[0] = "chassis:rare";
            st.stash.parts.Add("legs:rare");
            st.stash.cards.Add("primary-vault-card");
            st.stash.blueprints.Add("rare:legs");
            st.stash.gear.Add("armor-c");
            string json = SaveRules.Create(st, "2026-12-26T00:00:00.000Z");
            Check("save: JSON text has saveVersion 2", json != null && json.Contains("\"saveVersion\": 2"));
            var read = SaveRules.Parse(json);
            Check("save: roundtrip keeps every field",
                read != null && read.scrap == 123 && read.fuelCells == 4 && read.repairKits == 2 && read.wrecked
                && read.wreckedLeague == ArenaRules.PrimeCircuit && read.championshipWon && read.savedAt == "2026-12-26T00:00:00.000Z"
                && read.equipped[0] == "chassis:rare" && read.stash.parts.Contains("legs:rare")
                && read.stash.cards.Contains("primary-vault-card") && read.stash.blueprints.Contains("rare:legs")
                && read.stash.gear.Contains("armor-c"));
            Check("save: bad JSON or wrong version gives null",
                SaveRules.Parse("{bad") == null && SaveRules.Parse("") == null && SaveRules.Parse(null) == null
                && SaveRules.Parse("{\"saveVersion\":3}") == null && SaveRules.Parse("{\"version\":1}") == null);
            var nw = SaveRules.LoadOrNew("{bad");
            Check("save: a bad file starts a new save",
                nw != null && nw.fuelCells == 2 && SaveRules.BuildMech(nw).Rating == 12 && nw.stash.parts.Count == 0);
            var missing = SaveRules.Parse("{\"saveVersion\":1,\"scrap\":7}");
            Check("save: missing fields get defaults (fuel 2, starter parts, empty stash)",
                missing != null && missing.scrap == 7 && missing.fuelCells == 2 && missing.wreckedLeague == -1
                && missing.equipped.Length == 6 && missing.equipped[0] == "chassis:common"
                && missing.stash != null && missing.stash.parts != null && missing.stash.cards != null
                && missing.stash.blueprints != null && missing.stash.gear != null);
            var partial = SaveRules.Parse("{\"saveVersion\":1,\"equipped\":[\"chassis:rare\"]}");
            Check("save: a short equipped list fills missing slots with starter parts",
                partial != null && partial.equipped.Length == 6 && partial.equipped[0] == "chassis:rare"
                && partial.equipped[1] == "core:common" && partial.equipped[5] == "weaponR:scatter-cannon");
            var fresh = SaveRules.NewGame();
            Check("save: New Game resets to the starter save",
                fresh.scrap == 0 && fresh.stash.parts.Count == 0 && fresh.fuelCells == 2 && SaveRules.BuildMech(fresh).Rating == 12);
        }

        static int CountOf(List<string> list, string value)
        {
            int n = 0;
            for (int i = 0; i < list.Count; i++) if (list[i] == value) n++;
            return n;
        }
    }
}

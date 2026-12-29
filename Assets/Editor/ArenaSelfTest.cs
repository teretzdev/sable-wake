// Headless arena checks (T13): entry rules, movement numbers, heat lock, weapons, punch,
// prize, wager and repair. Rules only; no scene objects. Run from the Unity CLI:
//   NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.ArenaSelfTest.Run

using Breachline.Arena;
using Breachline.Rules;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class ArenaSelfTest
    {
        static int pass;
        static int fail;

        static void Check(bool ok, string name)
        {
            if (ok) pass++;
            else { fail++; Debug.LogError("[ArenaSelfTest] FAIL " + name); }
        }

        public static void Run()
        {
            pass = 0;
            fail = 0;

            // ----- Part ratings and league gates -----
            Check(PartRules.TierRating(PartTier.Common) == 2, "Common rating 2");
            Check(PartRules.TierRating(PartTier.Uncommon) == 3, "Uncommon rating 3");
            Check(PartRules.TierRating(PartTier.Rare) == 5, "Rare rating 5");
            Check(PartRules.TierRating(PartTier.Epic) == 8, "Epic rating 8");
            Check(Mech.Starter().Rating == 12, "starter rating 12");
            Check(Mech.AllTier(PartTier.Uncommon).Rating == 18, "all Uncommon 18");
            Check(Mech.AllTier(PartTier.Rare).Rating == 30, "all Rare 30");
            Check(Mech.AllTier(PartTier.Epic).Rating == 48, "all Epic 48");

            // ----- Entry -----
            Mech starter = Mech.Starter();
            Check(ArenaRules.CanEnter(starter, 0, 2, 50, false, false) == ArenaEntryBlock.None, "entry ok");
            Check(ArenaRules.CanEnter(starter, 0, 1, 50, false, false) == ArenaEntryBlock.None, "entry 1 fuel");
            Check(ArenaRules.CanEnter(starter, 0, 0, 50, false, false) == ArenaEntryBlock.NotEnoughFuel, "no fuel blocks");
            Check(ArenaRules.CanEnter(starter, 0, 2, 0, false, false) == ArenaEntryBlock.NotEnoughScrap, "no wager scrap blocks");
            Check(ArenaRules.CanEnter(starter, 0, 2, 0, false, false, false) == ArenaEntryBlock.None, "no wager entry at 0 scrap");
            Check(ArenaRules.CanEnter(starter, 0, 0, 0, false, false, false) == ArenaEntryBlock.NotEnoughFuel, "no wager still needs fuel");
            Check(ArenaRules.CanEnter(Mech.AllTier(PartTier.Epic), 3, 2, 0, false, false, false) == ArenaEntryBlock.None, "no wager Championship at 0 scrap");
            Check(ArenaRules.CanEnter(starter, 0, 2, 100, false, true) == ArenaEntryBlock.Wrecked, "wrecked blocks");
            Check(ArenaRules.CanEnter(starter, 1, 2, 1000, false, false) == ArenaEntryBlock.RatingTooLow, "Circuit locks rating 12");
            Check(ArenaRules.CanEnter(Mech.AllTier(PartTier.Uncommon), 1, 2, 1000, false, false) == ArenaEntryBlock.None, "Circuit opens at 18");
            Check(ArenaRules.FuelCost(false) == 1 && ArenaRules.FuelCost(true) == 2, "entry fuel 1 or 2");

            // ----- Heat: Machine Gun locks on shot 34, full lock lasts 3 s -----
            WeaponDef mg = WeaponCatalog.Get(WeaponFamily.MachineGun);
            WeaponDef sc = WeaponCatalog.Get(WeaponFamily.ScatterCannon);
            Check(ArenaCombat.ShotsToLock(mg) == 34, "MG locks on shot 34");
            Check(ArenaCombat.ShotsToLock(sc) == 5, "Scatter locks on shot 5");
            var heat = new WeaponHeat();
            for (int i = 0; i < 33; i++) heat.Fire(mg.heatPerShot);
            Check(!heat.locked, "MG not locked at 33 shots");
            heat.Fire(mg.heatPerShot);
            Check(heat.locked, "MG locked at 34 shots");
            Check(!heat.Fire(mg.heatPerShot), "locked gun cannot fire");
            heat.Tick(2.99);
            Check(heat.locked, "still locked at 2.99 s");
            heat.Tick(0.02);
            Check(!heat.locked && heat.heat <= 40.01, "unlocks at 40 after 3 s");
            Check(ArenaCombat.LockSeconds() == 3.0, "lock time 3 s");

            // ----- Weapons at range -----
            Check(ArenaCombat.ShotDamage(sc, PartTier.Common, 5) == 90, "Scatter 90 at 5 m");
            Check(ArenaCombat.ShotDamage(sc, PartTier.Common, 20) == 0, "Scatter 0 at 20 m");
            Check(ArenaCombat.ShotDamage(mg, PartTier.Common, 25) == 12, "MG 12 at 25 m");
            Check(ArenaCombat.ShotDamage(mg, PartTier.Common, 26) == 0, "MG 0 past 25 m");
            Check(ArenaCombat.ShotDamage(mg, PartTier.Epic, 10) == 12 * 1.8, "Epic MG x1.8");

            // ----- Movement -----
            Check(ArenaCombat.CanJump(15), "jump needs 15 energy");
            Check(!ArenaCombat.CanJump(14.9), "jump blocked under 15");
            Check(ArenaCombat.CanDash(20, 0), "dash needs 20 energy");
            Check(!ArenaCombat.CanDash(20, 0.1), "dash blocked on cooldown");
            Check(Mathf.Abs(ArenaCombat.JumpUpSpeed(20) - 8f) < 0.01f, "jump speed 8 m/s");
            Check(Mathf.Abs((float)ArenaCombat.DashSpeed() - 40f) < 0.01f, "dash 40 m/s = 8 m in 0.2 s");
            Check(ArenaRules.DashCooldown == 1.2, "dash cooldown 1.2 s");
            Check(ArenaRules.MoveSpeed(Mech.Starter(), false) == 5, "Common legs 5 m/s");
            Check(ArenaRules.MoveSpeed(Mech.AllTier(PartTier.Epic), false) == 8, "Epic legs 8 m/s");
            Check(ArenaRules.MoveSpeed(Mech.AllTier(PartTier.Common), true) == 6.25, "overdrive +25% speed");

            // ----- Punch -----
            Check(ArenaCombat.PunchInRange(4.0), "punch hits at 4 m");
            Check(!ArenaCombat.PunchInRange(4.01), "punch misses past 4 m");
            Check(ArenaRules.PunchCooldown == 1.5, "punch cooldown 1.5 s");
            Check(ArenaRules.PunchPushMeters == 3, "punch push 3 m");
            Check(Mech.Starter().Punch == 40, "Common arms punch 40");

            // ----- Clock and result -----
            var match = new Rules.ArenaMatch(1000, 1000);
            Check(!match.IsOver && match.TimeLeft == 180, "3:00 clock");
            match.Tick(180);
            Check(match.Result == MatchSide.Draw, "equal health at 0:00 is a draw");
            var matchLead = new Rules.ArenaMatch(1000, 1000);
            matchLead.DamageRival(10);
            matchLead.Tick(180);
            Check(matchLead.Result == MatchSide.Player, "higher health at 0:00 wins");
            var m2 = new Rules.ArenaMatch(1000, 1000);
            m2.DamagePlayer(1000);
            Check(m2.Result == MatchSide.Rival && m2.playerHealth == 0, "0 health loses");

            // ----- Prize, wager, repair -----
            var save = SaveRules.NewGame();
            save.scrap = 500;
            save.fuelCells = 2;
            Check(GarageRules.TryEnterArena(save, 0, false, out ArenaEntryBlock b) && b == ArenaEntryBlock.None, "enter takes fuel and wager");
            Check(save.fuelCells == 1 && save.scrap == 450, "fuel -1, wager 50 taken");

            var rng = new Rng(12345);
            ArenaPrize prize = ArenaRules.RollPrize(0, rng, false);
            Check(prize.scrap >= 150 && prize.scrap <= 300, "Junkyard Bouts prize 150-300 scrap");
            Check(prize.part != null && (prize.part.tier == PartTier.Common || prize.part.tier == PartTier.Uncommon), "prize part Common or Uncommon");
            int before = save.scrap;
            GarageRules.ApplyArenaResult(save, 0, MatchSide.Player, prize);
            Check(save.scrap == before + 100 + prize.scrap, "win pays 2x wager + prize");
            Check(!save.wrecked, "win does not wreck");

            var saveLose = SaveRules.NewGame();
            saveLose.scrap = 50;
            saveLose.fuelCells = 255;
            saveLose.fuelCells = 1;
            GarageRules.TryEnterArena(saveLose, 0, false, out b);
            GarageRules.ApplyArenaResult(saveLose, 0, MatchSide.Rival, null);
            Check(saveLose.wrecked && saveLose.wreckedLeague == 0, "loss wrecks the mech");
            Check(GarageRules.RepairCost(saveLose) == 60, "repair cost 60");
            Check(!GarageRules.TryRepair(saveLose), "no scrap: repair blocked");
            saveLose.scrap = 100;
            Check(GarageRules.TryRepair(saveLose) && !saveLose.wrecked && saveLose.scrap == 40, "repair takes 60 scrap");
            var saveDraw = SaveRules.NewGame();
            saveDraw.scrap = 50;
            saveDraw.fuelCells = 1;
            GarageRules.TryEnterArena(saveDraw, 0, false, out b);
            Check(saveDraw.scrap == 0, "wager taken at load");
            GarageRules.ApplyArenaResult(saveDraw, 0, MatchSide.Draw, null);
            Check(saveDraw.scrap == 50 && !saveDraw.wrecked, "draw returns the stake, no wreck");

            // No wager: 0 scrap entry, win pays the prize only, draw returns nothing, loss still wrecks.
            var saveNoWager = SaveRules.NewGame();
            Check(GarageRules.TryEnterArena(saveNoWager, 0, false, out b, false) && b == ArenaEntryBlock.None, "no wager enter at 0 scrap");
            Check(saveNoWager.fuelCells == 1 && saveNoWager.scrap == 0, "no wager takes fuel only");
            ArenaPrize prizeNoWager = ArenaRules.RollPrize(0, new Rng(12345), false);
            GarageRules.ApplyArenaResult(saveNoWager, 0, MatchSide.Player, prizeNoWager, false);
            Check(saveNoWager.scrap == prizeNoWager.scrap, "no wager win pays the prize only");
            var drawNoWager = SaveRules.NewGame();
            GarageRules.TryEnterArena(drawNoWager, 0, false, out b, false);
            GarageRules.ApplyArenaResult(drawNoWager, 0, MatchSide.Draw, null, false);
            Check(drawNoWager.scrap == 0 && !drawNoWager.wrecked, "no wager draw returns nothing, no wreck");
            var loseNoWager = SaveRules.NewGame();
            GarageRules.TryEnterArena(loseNoWager, 0, false, out b, false);
            GarageRules.ApplyArenaResult(loseNoWager, 0, MatchSide.Rival, null, false);
            Check(loseNoWager.wrecked && loseNoWager.scrap == 0, "no wager loss wrecks, no stake lost");
            Check(!GarageRules.TryEnterArena(loseNoWager, 0, false, out b, false) && b == ArenaEntryBlock.Wrecked, "no wager still blocked while wrecked");
            ArenaSession.WagerOn = false;
            ArenaSession.Clear();
            Check(ArenaSession.WagerOn && !ArenaSession.HasEntry, "ArenaSession.Clear resets the wager choice to on");

            // ----- Rival roster and skills -----
            Check(RivalRoster.All.Length == 13, "13 rivals");
            RivalDefinition rust = RivalRoster.Find("Rustfang");
            Check(rust != null && rust.style == RivalStyle.Brawler && rust.rating == 12, "Rustfang Brawler rating 12");
            Check(RivalBrain.Skill(0).aimErrorDegrees == 8 && RivalBrain.Skill(0).reactionDelay == 0.8, "Junkyard Bouts skill");
            Check(RivalBrain.Skill(3).aimErrorDegrees == 1 && RivalBrain.Skill(3).usesOverdrive, "Championship skill");

            Debug.Log("[ArenaSelfTest] " + (fail == 0 ? "ARENA ALL PASS" : "ARENA FAIL") + " pass=" + pass + " fail=" + fail);
        }
    }
}

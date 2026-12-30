// Headless check for T30-T34 content: rivals and rival brain, personal weapons and gear,
// loadout, trader stall, blueprint crafting and messages.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.ContentSelfTest.Run -logFile Temp/content-selftest.log
// Prints CONTENT ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using Breachline.Arena;
using Breachline.Data;
using Breachline.Garage;
using Breachline.Raid;
using Breachline.Rules;
using Breachline.UI;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class ContentSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                RivalChecks();
                BrainChecks();
                PartChecks();
                TraderChecks();
                CraftChecks();
                LoadoutChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "CONTENT ALL PASS" : failed + " CONTENT FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        static void RivalChecks()
        {
            Check("rivals: 13 pilots", RivalRoster.All.Length == 13);
            string[] expectPerLeague = { "Rustfang,Grease Trap,Soot King", "Volt Hound,Cinder Jack,Pylon", "Longspur,Gutter,Mudslinger", "Big Mama,Ironjaw,Deadeye,Static" };
            for (int lg = 0; lg < 4; lg++)
            {
                List<RivalDefinition> list = RivalRoster.ForLeague(lg);
                string names = "";
                for (int i = 0; i < list.Count; i++) names += (i > 0 ? "," : "") + list[i].name;
                Check("rivals: league " + lg + " names", names == expectPerLeague[lg], names);
                for (int i = 0; i < list.Count; i++)
                {
                    RivalDefinition r = list[i];
                    Mech m = r.BuildMech();
                    Check("rivals: " + r.name + " rating " + r.rating + " and full mech", m.IsFull && m.Rating == r.rating);
                    Check("rivals: " + r.name + " league " + r.league, r.league == lg);
                }
            }
            Check("rivals: unique names", RivalRoster.Find("Volt Hound") != null && RivalRoster.Find("Nope") == null);
            Check("rivals: Volt Hound Skirmisher, Plasma + MG", RivalRoster.Find("Volt Hound").style == RivalStyle.Skirmisher
                && RivalRoster.Find("Volt Hound").weaponL == WeaponFamily.PlasmaRepeater && RivalRoster.Find("Volt Hound").weaponR == WeaponFamily.MachineGun);
            Check("rivals: Big Mama Bombardier, Rocket + Plasma", RivalRoster.Find("Big Mama").style == RivalStyle.Bombardier
                && RivalRoster.Find("Big Mama").weaponL == WeaponFamily.RocketPod && RivalRoster.Find("Big Mama").weaponR == WeaponFamily.PlasmaRepeater);
            Check("rivals: Longspur Sniper, Rail + Autocannon", RivalRoster.Find("Longspur").style == RivalStyle.Sniper
                && RivalRoster.Find("Longspur").weaponL == WeaponFamily.RailCannon && RivalRoster.Find("Longspur").weaponR == WeaponFamily.Autocannon);

            Check("skill: reaction 0.8/0.55/0.35/0.25", Near(RivalBrain.Skill(0).reactionDelay, 0.8) && Near(RivalBrain.Skill(1).reactionDelay, 0.55)
                && Near(RivalBrain.Skill(2).reactionDelay, 0.35) && Near(RivalBrain.Skill(3).reactionDelay, 0.25));
            Check("skill: aim error 8/4/2/1", Near(RivalBrain.Skill(0).aimErrorDegrees, 8) && Near(RivalBrain.Skill(1).aimErrorDegrees, 4)
                && Near(RivalBrain.Skill(2).aimErrorDegrees, 2) && Near(RivalBrain.Skill(3).aimErrorDegrees, 1));
            Check("skill: heat stop 100/85/80/75", Near(RivalBrain.Skill(0).heatStopPercent, 100) && Near(RivalBrain.Skill(1).heatStopPercent, 85)
                && Near(RivalBrain.Skill(2).heatStopPercent, 80) && Near(RivalBrain.Skill(3).heatStopPercent, 75));
            Check("skill: only Prime+ dodges, only Championship baits/predicts/overdrive",
                !RivalBrain.Skill(1).dodgesHeavyShots && RivalBrain.Skill(2).dodgesHeavyShots && RivalBrain.Skill(3).dodgesHeavyShots
                && !RivalBrain.Skill(2).baitsOverheat && RivalBrain.Skill(3).baitsOverheat
                && !RivalBrain.Skill(2).predictsDash && RivalBrain.Skill(3).predictsDash
                && !RivalBrain.Skill(2).usesOverdrive && RivalBrain.Skill(3).usesOverdrive);
        }

        static bool Near(double a, double b) => Math.Abs(a - b) < 0.001;

        static RivalView View(double dist, bool los = true)
        {
            return new RivalView { playerX = dist, playerZ = 0, playerHealth = 1000, playerMaxHealth = 1000, hasLineOfSight = los, sightLine = 80 };
        }

        static void BrainChecks()
        {
            var rng = new Rng(7);
            // Brawler runs straight in and never strafes.
            RivalDefinition Rust = RivalRoster.Find("Rustfang");
            RivalState st = RivalBrain.MakeState(Rust);
            var brain = new RivalBrainState();
            RivalDecision d = RivalBrain.Decide(st, View(20), Rust, RivalBrain.Skill(0), brain, 0.2, rng);
            Check("brain: brawler moves toward the player", d.moveX > 0.9 && Math.Abs(d.moveZ) < 0.01, "move=" + d.moveX.ToString("0.00") + "," + d.moveZ.ToString("0.00"));

            // Skirmisher holds 25-35, backs off under 20, dashes away under 12.
            RivalDefinition Volt = RivalRoster.Find("Volt Hound");
            st = RivalBrain.MakeState(Volt);
            brain = new RivalBrainState();
            d = RivalBrain.Decide(st, View(11), Volt, RivalBrain.Skill(1), brain, 0.2, rng);
            Check("brain: skirmisher dashes away under 12 m", d.dash && d.dashX < -0.5 && st.energy == 60, "dash=" + d.dash + " energy=" + st.energy);
            d = RivalBrain.Decide(st, View(15), Volt, RivalBrain.Skill(1), brain, 0.2, rng);
            Check("brain: skirmisher backs off under 20 m", d.moveX < 0, "moveX=" + d.moveX.ToString("0.00"));
            d = RivalBrain.Decide(st, View(30), Volt, RivalBrain.Skill(1), brain, 0.2, rng);
            Check("brain: skirmisher circles at 30 m", Math.Abs(d.moveX) < 0.2 && Math.Abs(d.moveZ) > 0.9, "move=" + d.moveX.ToString("0.00") + "," + d.moveZ.ToString("0.00"));

            // Sniper only fires with line of sight and backs off under 25.
            RivalDefinition Long = RivalRoster.Find("Longspur");
            st = RivalBrain.MakeState(Long);
            brain = new RivalBrainState();
            d = RivalBrain.Decide(st, View(60, false), Long, RivalBrain.Skill(2), brain, 0.2, rng);
            Check("brain: sniper holds fire without sight", !d.fireL && !d.fireR);
            d = RivalBrain.Decide(st, View(60, true), Long, RivalBrain.Skill(2), brain, 0.2, rng);
            Check("brain: sniper fires with sight at 60 m", d.fireL);
            d = RivalBrain.Decide(st, View(20, true), Long, RivalBrain.Skill(2), brain, 0.2, rng);
            Check("brain: sniper backs off under 25 m", d.moveX < 0);

            // Bombardier does not fire rockets under 20 m.
            RivalDefinition Big = RivalRoster.Find("Big Mama");
            st = RivalBrain.MakeState(Big);
            brain = new RivalBrainState();
            d = RivalBrain.Decide(st, View(15, true), Big, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: bombardier holds rockets under 20 m", !d.fireL);
            d = RivalBrain.Decide(st, View(40, true), Big, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: bombardier fires rockets at 40 m", d.fireL);

            // Circuit heat care: stop at 85%.
            RivalDefinition PylonR = RivalRoster.Find("Pylon");
            st = RivalBrain.MakeState(PylonR);
            brain = new RivalBrainState();
            d = RivalBrain.Decide(st, View(60, true), PylonR, RivalBrain.Skill(1), brain, 0.2, rng);
            Check("brain: circuit rival fires at heat 0", d.fireL);
            st.left.heat.heat = 85;
            d = RivalBrain.Decide(st, View(60, true), PylonR, RivalBrain.Skill(1), brain, 0.2, rng);
            Check("brain: circuit rival stops at 85% heat", !d.fireL);

            // Prime dodges a heavy shot after the reaction delay (0.35 s).
            RivalDefinition Long2 = RivalRoster.Find("Longspur");
            st = RivalBrain.MakeState(Long2);
            brain = new RivalBrainState();
            RivalView heavy = View(50, true);
            heavy.playerHeavyShotIncoming = true;
            d = RivalBrain.Decide(st, heavy, Long2, RivalBrain.Skill(2), brain, 0.2, rng);
            Check("brain: prime rival does not dodge before the reaction delay", !d.dash && !d.jump);
            d = RivalBrain.Decide(st, heavy, Long2, RivalBrain.Skill(2), brain, 0.2, rng);
            d = RivalBrain.Decide(st, heavy, Long2, RivalBrain.Skill(2), brain, 0.2, rng);
            Check("brain: prime rival dodges after the reaction delay", d.dash || d.jump);

            // Championship: overdrive at 50% HP (once), bait overheat at 20 m, predict dash.
            RivalDefinition Static = RivalRoster.Find("Static");
            st = RivalBrain.MakeState(Static);
            brain = new RivalBrainState();
            st.health = st.maxHealth * 0.5;
            d = RivalBrain.Decide(st, View(30, true), Static, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: championship overdrive at 50% HP once", d.useOverdrive && brain.overdriveUsed);
            d = RivalBrain.Decide(st, View(30, true), Static, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: championship overdrive only once", !d.useOverdrive);
            st = RivalBrain.MakeState(Static);
            brain = new RivalBrainState();
            RivalView baitView = View(15, true);
            baitView.playerGunHeat = 85;
            baitView.playerGunLocked = false;
            d = RivalBrain.Decide(st, baitView, Static, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: championship baits overheat at 20 m", d.holdFire && !d.fireL && !d.fireR);
            baitView.playerGunLocked = true;
            d = RivalBrain.Decide(st, baitView, Static, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: championship fires once the player gun locks", !d.holdFire);
            RivalView dashView = View(30, true);
            dashView.playerIsDashing = true;
            dashView.playerVx = 10; dashView.playerVz = 0;
            d = RivalBrain.Decide(st, dashView, Static, RivalBrain.Skill(3), brain, 0.2, rng);
            Check("brain: championship predicts dash by 0.3 s", Near(d.leadX, 3.0));

            // Punch at 4 m with the 1.5 s cooldown.
            st = RivalBrain.MakeState(Rust);
            brain = new RivalBrainState();
            d = RivalBrain.Decide(st, View(4), Rust, RivalBrain.Skill(0), brain, 0.2, rng);
            Check("brain: punch at 4 m", d.punch);
            d = RivalBrain.Decide(st, View(4), Rust, RivalBrain.Skill(0), brain, 0.2, rng);
            Check("brain: punch cooldown 1.5 s", !d.punch);
        }

        static void PartChecks()
        {
            Check("weapons: 8 personal weapons", PersonalWeapons.All.Length == 8);
            PersonalWeaponDef pistol = PersonalWeapons.Find("pistol");
            Check("weapons: Pistol C 20/2 per s/30 m/12", pistol != null && pistol.tier == PartTier.Common && Near(pistol.damage, 20)
                && Near(pistol.rate, 2) && Near(pistol.range, 30) && pistol.magazine == 12);
            PersonalWeaponDef smg = PersonalWeapons.Find("smg");
            Check("weapons: SMG C 12/8 per s/20 m/30, 4 deg", smg != null && Near(smg.damage, 12) && Near(smg.rate, 8) && Near(smg.range, 20)
                && smg.magazine == 30 && Near(smg.spreadDegrees, 4));
            PersonalWeaponDef shot = PersonalWeapons.Find("shotgun");
            Check("weapons: Shotgun U 8 x 5/0.9 per s/12 m/6", shot != null && shot.pellets == 5 && Near(shot.DamagePerShot, 40)
                && Near(shot.rate, 0.9) && Near(shot.range, 12) && shot.magazine == 6 && shot.tier == PartTier.Uncommon);
            PersonalWeaponDef ar = PersonalWeapons.Find("assault-rifle");
            Check("weapons: Assault Rifle U 16/6 per s/35 m/30", ar != null && Near(ar.damage, 16) && Near(ar.rate, 6) && Near(ar.range, 35) && ar.magazine == 30);
            PersonalWeaponDef mark = PersonalWeapons.Find("marksman-rifle");
            Check("weapons: Marksman Rifle R 55/1.2 per s/60 m/10", mark != null && Near(mark.damage, 55) && Near(mark.range, 60) && mark.magazine == 10);
            PersonalWeaponDef rail = PersonalWeapons.Find("rail-rifle");
            Check("weapons: Rail Rifle R 120/0.35 per s/80 m/5, 1 s charge", rail != null && Near(rail.damage, 120) && Near(rail.chargeSeconds, 1.0) && Near(rail.range, 80));
            PersonalWeaponDef cutter = PersonalWeapons.Find("plasma-cutter");
            Check("weapons: Plasma Cutter E 70/1 per s/30 m/12, ball 40 m/s", cutter != null && Near(cutter.damage, 70) && Near(cutter.projectileSpeed, 40) && cutter.tier == PartTier.Epic);
            PersonalWeaponDef hammer = PersonalWeapons.Find("siege-hammer");
            Check("weapons: Siege Hammer E 180/0.7 per s/3 m, melee", hammer != null && Near(hammer.damage, 180) && hammer.melee && hammer.NoAmmo && Near(hammer.range, 3));

            GearDef[] armor = { GearCatalog.Find("armor-plate-c"), GearCatalog.Find("armor-plate-u"), GearCatalog.Find("armor-plate-r"), GearCatalog.Find("armor-plate-e") };
            Check("gear: armor HP 125/150/180/220", armor[0].armorHp == 125 && armor[1].armorHp == 150 && armor[2].armorHp == 180 && armor[3].armorHp == 220);
            GearDef[] rig = { GearCatalog.Find("backpack-rig-c"), GearCatalog.Find("backpack-rig-u"), GearCatalog.Find("backpack-rig-r") };
            Check("gear: rigs +2/+3/+4 bag slots", rig[0].rigSlots == 2 && rig[1].rigSlots == 3 && rig[2].rigSlots == 4 && rig[1].slot == GearSlot.Rig);
            GearDef[] scope = { GearCatalog.Find("scope-c"), GearCatalog.Find("scope-u"), GearCatalog.Find("scope-r") };
            GearDef[] grip = { GearCatalog.Find("grip-c"), GearCatalog.Find("grip-u"), GearCatalog.Find("grip-r") };
            GearDef[] sup = { GearCatalog.Find("suppressor-c"), GearCatalog.Find("suppressor-u"), GearCatalog.Find("suppressor-r") };
            Check("gear: scope range +20/35/50%", Near(scope[0].rangeBonus, 0.20) && Near(scope[1].rangeBonus, 0.35) && Near(scope[2].rangeBonus, 0.50));
            Check("gear: grip fire rate +10/15/20%", Near(grip[0].fireRateBonus, 0.10) && Near(grip[1].fireRateBonus, 0.15) && Near(grip[2].fireRateBonus, 0.20));
            Check("gear: suppressor heard 15/10/5 m", Near(sup[0].hearRange, 15) && Near(sup[1].hearRange, 10) && Near(sup[2].hearRange, 5));
            GearDef ammo = GearCatalog.Find("ammo-c");
            Check("gear: Ammo C +2 magazines", ammo != null && ammo.ammoMagazines == 2 && ammo.slots == 1);
            GearDef medC = GearCatalog.Find("medkit-c");
            GearDef medU = GearCatalog.Find("medkit-u");
            Check("gear: Medkit C/U heal 50/100 over 2 s", medC.healHp == 50 && medU.healHp == 100 && Near(medC.holdSeconds, 2));
            GearDef grenade = GearCatalog.Find("grenade-u");
            Check("gear: Grenade U 120 in 4 m, 3 s fuse, 20 m/s", grenade.grenadeDamage == 120 && Near(grenade.grenadeRadius, 4)
                && Near(grenade.grenadeFuse, 3) && Near(grenade.grenadeSpeed, 20));
            GearDef shield = GearCatalog.Find("shield-belt-r");
            Check("gear: Shield Belt R 50 shield, 6 s recharge", shield.shieldHp == 50 && Near(shield.shieldRecharge, 6));
            Check("gear: default gunfire heard range 25 m and bag base 8", Near(GearCatalog.DefaultHearRange, 25) && GearCatalog.BaseBag == 8);
            Check("gear: slot sizes card 1, gear 1, fuel 1, arms 2, core 2, personal weapon 2, chassis 3, legs 3",
                GearCatalog.SlotSize("card") == 1 && GearCatalog.SlotSize("gear") == 1 && GearCatalog.SlotSize("fuel") == 1
                && GearCatalog.SlotSize("arms") == 2 && GearCatalog.SlotSize("core") == 2 && GearCatalog.SlotSize("personal-weapon") == 2
                && GearCatalog.SlotSize("chassis") == 3 && GearCatalog.SlotSize("legs") == 3);
            Check("gear: 21 gear and attachment items", GearCatalog.Count == 21, "count=" + GearCatalog.Count);
        }

        static void TraderChecks()
        {
            var stall = new TraderStall();
            Check("trader: 11 items in stock", stall.items.Count == 11);
            Check("trader: card prices 100/150/250/500", stall.FindByName("Armory Card").price == 100 && stall.FindByName("Motor Pool Card").price == 150
                && stall.FindByName("Secondary Vault Card").price == 250 && stall.FindByName("Primary Vault Card").price == 500);
            Check("trader: fuel cell 250, stock 2", stall.Find("fuel-cell").price == 250 && stall.Find("fuel-cell").stock == 2);
            Check("trader: gear prices Plate C 100, Plate U 200, Belt R 350, Medkit C 100, Ammo C 50, Scope C 80",
                stall.Find("armor-plate-c").price == 100 && stall.Find("armor-plate-u").price == 200 && stall.Find("shield-belt-r").price == 350
                && stall.Find("medkit-c").price == 100 && stall.Find("ammo-c").price == 50 && stall.Find("scope-c").price == 80);

            var haul = new Haul { scrap = 0 };
            var bag = new Bag();
            string msg = stall.Buy("armory-card", haul, bag);
            Check("trader: no scrap -> Need 100 scrap", msg == "Need 100 scrap", msg);
            Check("trader: no scrap -> bag and stock unchanged", bag.used == 0 && !stall.Find("armory-card").SoldOut && haul.scrap == 0);

            haul.scrap = 1000;
            bag = new Bag();
            bag.used = 8;
            msg = stall.Buy("armory-card", haul, bag);
            Check("trader: bag full -> Bag full, no scrap taken", msg == "Bag full" && haul.scrap == 1000 && !stall.Find("armory-card").SoldOut && bag.used == 8);

            bag = new Bag();
            msg = stall.Buy("armory-card", haul, bag);
            Check("trader: buy Armory Card ok", msg == "" && haul.scrap == 900 && bag.used == 1 && haul.cards.Contains("armory-card")
                && stall.Find("armory-card").SoldOut);
            msg = stall.Buy("armory-card", haul, bag);
            Check("trader: sold-out item does nothing", msg == "" && haul.scrap == 900 && bag.used == 1 && haul.cards.Count == 1);

            msg = stall.Buy("fuel-cell", haul, bag);
            msg = stall.Buy("fuel-cell", haul, bag);
            Check("trader: 2 fuel cells at 250 each", haul.fuelCells == 2 && haul.scrap == 400 && stall.Find("fuel-cell").SoldOut && bag.used == 3);
            msg = stall.Buy("ammo-c", haul, bag);
            Check("trader: buy Ammo C 50 scrap, gear goes to bag", msg == "" && haul.scrap == 350 && haul.gear.Contains("ammo-c") && bag.used == 4);
        }

        static void CraftChecks()
        {
            SaveData save = SaveRules.NewGame();
            Check("craft: starter has no blueprints and no entries", CraftUI.BuildEntries(save).Count == 0);
            Check("craft: rare blueprint not unlocked -> Need blueprint",
                CraftUI.BlockMessage(GarageRules.CanCraftBlueprint(save, new BlueprintDef { tier = PartTier.Rare, kind = "legs" }, PartSlot.Legs), PartTier.Rare) == "Need blueprint");
            Check("craft: costs Uncommon 200, Rare 250, Epic 500",
                GarageRules.BenchCost(PartTier.Uncommon) == 200 && GarageRules.BenchCost(PartTier.Rare) == 250 && GarageRules.BenchCost(PartTier.Epic) == 500);
            Check("craft: messages Need 250 scrap, Need 500 scrap",
                CraftUI.BlockMessage(CraftBlock.NeedScrap, PartTier.Rare) == "Need 250 scrap"
                && CraftUI.BlockMessage(CraftBlock.NeedScrap, PartTier.Epic) == "Need 500 scrap");

            Check("craft: unlock rare:legs first time true, duplicate false",
                BlueprintRules.Unlock(save, "rare:legs") && !BlueprintRules.Unlock(save, "rare:legs"));
            List<CraftEntry> entries = CraftUI.BuildEntries(save);
            Check("craft: one entry for rare:legs, cost 250, Need 250 scrap at 0 scrap",
                entries.Count == 1 && entries[0].cost == 250 && entries[0].block == CraftBlock.NeedScrap && entries[0].reason == "Need 250 scrap" && entries[0].slot == PartSlot.Legs);
            save.scrap = 250;
            Check("craft: rare entry open at 250 scrap", CraftUI.BuildEntries(save)[0].block == CraftBlock.None);
            int before = save.stash.parts.Count;
            Check("craft: craft rare:legs ok", GarageRules.TryCraftBlueprint(save, new BlueprintDef { tier = PartTier.Rare, kind = "legs" }, PartSlot.Legs));
            Check("craft: part added, scrap 0, blueprint kept",
                save.scrap == 0 && save.stash.parts.Count == before + 1 && save.stash.parts.Contains("legs:rare")
                && BlueprintRules.IsUnlocked(save, "rare:legs"));
            save.scrap = 500;
            GarageRules.TryCraftBlueprint(save, new BlueprintDef { tier = PartTier.Rare, kind = "legs" }, PartSlot.Legs);
            GarageRules.TryCraftBlueprint(save, new BlueprintDef { tier = PartTier.Rare, kind = "legs" }, PartSlot.Legs);
            int legsCount = 0;
            for (int i = 0; i < save.stash.parts.Count; i++) if (save.stash.parts[i] == "legs:rare") legsCount++;
            Check("craft: crafting twice makes two parts, 500 scrap spent", legsCount == 2 && save.scrap == 0);

            BlueprintRules.Unlock(save, "epic:rocket-pod");
            entries = CraftUI.BuildEntries(save);
            int rocketRows = 0;
            for (int i = 0; i < entries.Count; i++) if (entries[i].blueprintId == "epic:rocket-pod") rocketRows++;
            Check("craft: weapon blueprint makes two rows (Weapon L and Weapon R), cost 500", rocketRows == 2 && entries[entries.Count - 1].cost == 500);
            Check("craft: weapon blueprint on a non-weapon slot is invalid",
                GarageRules.CanCraftBlueprint(save, new BlueprintDef { tier = PartTier.Epic, kind = "rocket-pod" }, PartSlot.Chassis) == CraftBlock.InvalidPart);
            Check("craft: weapon blueprint fits WeaponR",
                GarageRules.CanCraftBlueprint(save, new BlueprintDef { tier = PartTier.Epic, kind = "rocket-pod" }, PartSlot.WeaponR) == CraftBlock.NeedScrap);

            // Pick up a blueprint into the bag: 1 slot, lost on death, unlocked on exfil only.
            var bag = new Bag();
            var haul = new Haul();
            Check("craft: pick up rare:core blueprint fills 1 slot", CraftUI.PickUpBlueprint(haul, "rare:core", bag) && bag.used == 1 && haul.blueprints.Contains("rare:core"));
            Check("craft: duplicate blueprint pickup returns false", !CraftUI.PickUpBlueprint(haul, "rare:core", bag) && bag.used == 1);
            bag.used = 8;
            Check("craft: blueprint pickup needs a free slot", !CraftUI.PickUpBlueprint(haul, "rare:arms", bag) && bag.used == 8);
            Check("craft: blueprint in the bag is not unlocked before exfil", !BlueprintRules.IsUnlocked(save, "rare:core"));
            GarageRules.AbandonHaul(bag);
            Check("craft: death loses the blueprint", haul.blueprints.Contains("rare:core") && bag.used == 0);
            var bag2 = new Bag();
            var haul2 = new Haul();
            CraftUI.PickUpBlueprint(haul2, "rare:core", bag2);
            GarageRules.ApplyRaidExfil(save, haul2, bag2);
            Check("craft: exfil unlocks the blueprint and clears the bag", BlueprintRules.IsUnlocked(save, "rare:core") && bag2.used == 0);
        }

        static void LoadoutChecks()
        {
            SaveData save = SaveRules.NewGame();
            var model = new LoadoutModel(save);
            Check("loadout: New Game stash holds Pistol C + Armor Plate C and the default loadout is valid",
                save.stash.gear.Contains("pistol") && save.stash.gear.Contains("armor-plate-c")
                && model.loadout.weaponKey == "pistol" && model.loadout.armorKey == "armor-plate-c" && model.loadout.IsValid);
            Check("loadout: default HP 125 (Armor Plate C), bag 8, range x1, rate x1, heard 25",
                model.loadout.MaxHp == 125 && model.loadout.BagCapacity == 8 && Near(model.loadout.RangeMultiplier, 1.0)
                && Near(model.loadout.FireRateMultiplier, 1.0) && Near(model.loadout.HeardRange, 25));
            Check("loadout: no armor is base HP 100", Loadout.FromSaveString("weapon=pistol").MaxHp == 100);
            SaveData unarmed = SaveRules.NewGame();
            unarmed.stash.gear.Remove("pistol");
            Check("loadout: no weapon -> Pick a weapon", new LoadoutModel(unarmed).loadout.Validate() == "Pick a weapon");

            save.stash.gear.Add("backpack-rig-u");
            save.stash.gear.Add("scope-u");
            save.stash.gear.Add("ammo-c");
            save.stash.gear.Add("medkit-c");
            save.stash.gear.Add("shield-belt-r");
            save.stash.cards.Add("armory-card");
            save.stash.cards.Add("motor-pool-card");
            model = new LoadoutModel(save);
            Check("loadout: default picks Pistol C and Armor Plate C when owned", model.loadout.weaponKey == "pistol" && model.loadout.armorKey == "armor-plate-c");
            Check("loadout: Pistol + Armor Plate C -> HP 125, valid", model.loadout.MaxHp == 125 && model.loadout.IsValid);
            Check("loadout: select rig -> bag 11", model.SelectRig("backpack-rig-u") && model.loadout.BagCapacity == 11);
            Check("loadout: select Scope U -> range x1.35", model.SelectAttachment("scope-u") && Near(model.loadout.RangeMultiplier, 1.35));
            Check("loadout: card 1 ok, card 2 ok, card 3 blocked",
                model.ToggleCard(0, out string m1) && model.ToggleCard(1, out string m2) && model.loadout.cards.Count == 2);
            save.stash.cards.Add("primary-vault-card");
            Check("loadout: bring cap 2 cards", !model.ToggleCard(3, out string m3) && m3 == "Bring cards: up to 2" && model.loadout.cards.Count == 2);
            Check("loadout: toggle card off", model.ToggleCard(1, out _) && model.loadout.cards.Count == 1);
            Check("loadout: bring ammo and medkit", model.ToggleBring("ammo-c", out _) && model.ToggleBring("medkit-c", out _) && model.loadout.bring.Count == 2);
            Check("loadout: unowned weapon rejected", !model.SelectWeapon("siege-hammer"));

            model.SaveToStash();
            Check("loadout: save text round trip keeps loadout", !string.IsNullOrEmpty(save.stash.loadout)
                && Loadout.FromSaveString(save.stash.loadout).weaponKey == "pistol"
                && Loadout.FromSaveString(save.stash.loadout).cards.Count == 1
                && Loadout.FromSaveString(save.stash.loadout).rigKey == "backpack-rig-u");
            var model2 = new LoadoutModel(save);
            Check("loadout: reload from save keeps rig, scope, cards, bring",
                model2.loadout.rigKey == "backpack-rig-u" && model2.loadout.attachmentKey == "scope-u"
                && model2.loadout.cards.Count == 1 && model2.loadout.bring.Count == 2);
            Check("loadout: status line shows HP 125 BAG 11 RANGE x1.35", model2.Status().Contains("HP 125") && model2.Status().Contains("BAG 11") && model2.Status().Contains("RANGE x1.35"));

            Check("loadout: gear by tier -> arms 2, chassis 3, legs 3, mech weapon 2",
                GearCatalog.SlotSize("mech-weapon") == 2 && GearCatalog.SlotSize("arms") == 2 && GearCatalog.SlotSize("chassis") == 3 && GearCatalog.SlotSize("legs") == 3);
            Check("loadout: armor E gives 220 HP", GearCatalog.Find("armor-plate-e").armorHp == 220);
            Check("loadout: suppression takes gunfire heard to 10 m (U)",
                Loadout.FromSaveString("weapon=smg;attachment=suppressor-u").HeardRange == 10);
            Check("loadout: grip U gives rate x1.15", Near(Loadout.FromSaveString("weapon=smg;attachment=grip-u").FireRateMultiplier, 1.15));

            // The cards picked in the Loadout screen are the cards the raid brings in.
            var cardInv = new RaidInventory();
            int pickedCards = RaidBringIn.BringLoadoutCards(save, cardInv);
            Check("loadout: raid brings the picked Armory Card from the stash (1 card) and leaves the rest",
                pickedCards == 1 && cardInv.Cards().Count == 1 && !save.stash.cards.Contains("armory-card")
                && save.stash.cards.Contains("motor-pool-card"));

            // Raid start applies the armor HP and the rig bag slots, and the gear leaves the stash.
            SaveData full = SaveRules.NewGame();
            full.stash.gear.AddRange(new[] { "backpack-rig-r", "armor-plate-e", "medkit-c" });
            full.stash.loadout = "weapon=pistol;armor=armor-plate-e;rig=backpack-rig-r;bring=medkit-c";
            var fullInv = new RaidInventory();
            RaidStartState fullStart = RaidBringIn.BeginRaid(full, fullInv);
            Check("loadout: raid start applies Armor Plate E (220 HP) and Rig R (12 bag slots)",
                fullStart.maxHp == 220 && fullInv.bag.capacity == 12 && fullStart.gearBrought == 1
                && fullStart.weaponKey == "pistol" && fullStart.rigKey == "backpack-rig-r");
            Check("loadout: raid start takes Armor Plate E, Rig R, Medkit C and Pistol C out of the stash",
                !full.stash.gear.Contains("armor-plate-e") && !full.stash.gear.Contains("backpack-rig-r")
                && !full.stash.gear.Contains("medkit-c") && !full.stash.gear.Contains("pistol")
                && full.stash.gear.Contains("armor-plate-c"));
        }
    }
}

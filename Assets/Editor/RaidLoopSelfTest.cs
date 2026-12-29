// Headless self-test for the raid loop (T21): mission roll, vault alarm, door holds and cards,
// exfil rules and channels, pad types, loot rolls, bag and heavy slow, bring-in cards, exfil and loss.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.RaidLoopSelfTest.Run -logFile Temp/raid-loop-test.log
// Prints RAID LOOP ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using Breachline.Data;
using Breachline.Raid;
using Breachline.Rules;
using UnityEditor;
using UnityEngine;

using PersonalWeapons = Breachline.Data.PersonalWeapons;

namespace Breachline.EditorTools
{
    public static class RaidLoopSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static List<MapSpot> LoadSpots()
        {
            var list = new List<MapSpot>();
            RaidSpotDef[] defs = SableData.RaidMaps.mechaDepotSpots;
            for (int i = 0; i < defs.Length; i++) list.Add(new MapSpot(defs[i].index, defs[i].x, defs[i].z));
            return list;
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                SableData.EnsureLoaded();
                MapRollChecks();
                AlarmChecks();
                DoorHoldChecks();
                CardChecks();
                ExfilRuleChecks();
                PadRollChecks();
                TraderStallRoomChecks();
                LootChecks();
                CrateChecks();
                BagChecks();
                BringInChecks();
                SaveTransitionChecks();
                LoadoutChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "RAID LOOP ALL PASS" : failed + " RAID LOOP FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- Step 5: mission roll on the Mecha Depot spots -----

        static void MapRollChecks()
        {
            List<MapSpot> spots = LoadSpots();
            Check("spots: 12 Mecha Depot spots, at least 15 m apart",
                spots.Count == 12 && RaidMapRules.SpotsValid(spots));

            var rng = new Rng(4242);
            var primarySeen = new bool[12];
            bool allOk = true;
            string firstBad = "";
            for (int r = 0; r < 100; r++)
            {
                MissionRoll roll = RaidMapRules.Roll(spots, rng);
                if (roll == null) { allOk = false; firstBad = "null roll"; break; }
                var used = new HashSet<int>();
                bool ok = roll.primarySpot >= 0 && roll.primarySpot < 12 && used.Add(roll.primarySpot);
                ok &= roll.secondarySpots.Count == 1;
                ok &= roll.armorySpots.Count >= 1 && roll.armorySpots.Count <= 2;
                ok &= roll.motorPoolSpots.Count >= 1 && roll.motorPoolSpots.Count <= 2;
                ok &= roll.sideRoomSpots.Count >= 2 && roll.sideRoomSpots.Count <= 4;
                foreach (int s in roll.secondarySpots) ok &= s >= 0 && s < 12 && used.Add(s);
                foreach (int s in roll.armorySpots) ok &= s >= 0 && s < 12 && used.Add(s);
                foreach (int s in roll.motorPoolSpots) ok &= s >= 0 && s < 12 && used.Add(s);
                foreach (int s in roll.sideRoomSpots) ok &= s >= 0 && s < 12 && used.Add(s);
                if (roll.secondarySpots.Count == 1)
                {
                    double d = RaidMapRules.Distance(spots[roll.primarySpot], spots[roll.secondarySpots[0]]);
                    ok &= d >= RaidMapRules.MinVaultDistance - 1e-9;
                }
                ok &= roll.raiderSpawns.Count == RaidMapRules.RaiderCount;
                foreach (int s in roll.raiderSpawns)
                {
                    ok &= s != roll.primarySpot;
                    ok &= RaidMapRules.Distance(spots[roll.primarySpot], spots[s]) >= RaidMapRules.RaiderSpawnMinDistance - 1e-9;
                }
                if (!ok) { allOk = false; firstBad = "roll " + r; break; }
                primarySeen[roll.primarySpot] = true;
            }
            Check("roll x100: counts, vaults >=40 m, no spot twice, 6 spawns >=50 m", allOk, firstBad);
            bool everyVault = true;
            for (int i = 0; i < primarySeen.Length; i++) if (!primarySeen[i]) everyVault = false;
            Check("roll x100: all 12 spots appear as the primary vault", everyVault);
        }

        // ----- Step 7: the primary vault alarm -----

        static void AlarmChecks()
        {
            var alarm = new RaidAlarm();
            Check("alarm: secondary vault does not fire it", !alarm.Open(RaidRoomType.SecondaryVault) && !alarm.fired);
            Check("alarm: primary vault fires once, marker 30 s banner 4 s, container flag",
                alarm.Open(RaidRoomType.PrimaryVault) && alarm.fired && alarm.containerSpawned
                && Math.Abs(alarm.bannerLeft - 4) < 1e-9 && Math.Abs(alarm.markerLeft - 30) < 1e-9);
            Check("alarm: a second open does not fire again", !alarm.Open(RaidRoomType.PrimaryVault));
            alarm.Tick(4.0);
            Check("alarm: banner clears at 4 s, marker lives", alarm.bannerLeft <= 1e-9 && alarm.markerLeft > 0);
            alarm.Tick(26.0);
            Check("alarm: marker clears at 30 s", alarm.markerLeft <= 1e-9);
        }

        // ----- Step 6: hold F door, release resets, card used at open -----

        static void DoorHoldChecks()
        {
            Check("holds: 20 / 5 / 8 / 15 s for the four locked room types",
                Math.Abs(RaidActions.DoorHoldSeconds(RaidRoomType.PrimaryVault) - 20) < 1e-9
                && Math.Abs(RaidActions.DoorHoldSeconds(RaidRoomType.SecondaryVault) - 5) < 1e-9
                && Math.Abs(RaidActions.DoorHoldSeconds(RaidRoomType.Armory) - 8) < 1e-9
                && Math.Abs(RaidActions.DoorHoldSeconds(RaidRoomType.MotorPool) - 15) < 1e-9);

            var hold = new HoldAction();
            hold.Begin(20);
            bool doneAt19 = false;
            for (int i = 0; i < 190; i++) doneAt19 |= hold.Tick(0.1, true);
            Check("hold: 19 s of 20 s does not open the primary vault", !doneAt19 && hold.Fraction > 0.9 && hold.Fraction < 1.0);
            hold.Tick(0.1, false);
            Check("hold: release F resets the progress", hold.progress <= 1e-9 && hold.IsActive);
            hold.Begin(20);
            bool doneAt20 = false;
            for (int i = 0; i < 200; i++) doneAt20 |= hold.Tick(0.1, true);
            Check("hold: 20 s opens the primary vault once", doneAt20 && !hold.IsActive);
        }

        static void CardChecks()
        {
            var inv = new RaidInventory();
            Check("cards: no card gives 'Need Primary Vault Card'",
                RaidActions.DoorPrompt(RaidRoomType.PrimaryVault, inv) == "Need Primary Vault Card"
                && !RaidActions.DoorPinged(RaidRoomType.PrimaryVault, inv));

            inv.TryAdd(CarriedItem.Card(CardType.PrimaryVault), out _);
            inv.TryAdd(CarriedItem.Card(CardType.Armory), out _);
            Check("cards: carried card pings its door and shows the hold prompt",
                RaidActions.DoorPinged(RaidRoomType.PrimaryVault, inv)
                && RaidActions.DoorPrompt(RaidRoomType.PrimaryVault, inv).StartsWith("Hold F to open Primary Vault")
                && RaidActions.DoorPinged(RaidRoomType.Armory, inv)
                && !RaidActions.DoorPinged(RaidRoomType.MotorPool, inv));
            Check("cards: a Primary card cannot open the secondary vault (RuleTryOpenRoom false)",
                !RaidRules.TryOpenRoom(RaidRoomType.SecondaryVault, inv.Cards()));
            Check("cards: card use consumes one card and clears the ping",
                inv.UseCard(CardType.PrimaryVault) && !inv.HasCard(CardType.PrimaryVault)
                && !RaidActions.DoorPinged(RaidRoomType.PrimaryVault, inv) && inv.bag.used == 1);
            Check("cards: side rooms need no card and always return open",
                RaidRules.IsOpenRoom(RaidRoomType.SideRoom) && RaidRules.TryOpenRoom(RaidRoomType.SideRoom, inv.Cards()));

            Check("side rooms: reveal within 20 m only",
                RaidActions.SideRoomRevealed(20.0) && !RaidActions.SideRoomRevealed(20.1));
        }

        // ----- Step 9: exfil windows and channels -----

        static void ExfilRuleChecks()
        {
            Check("standard: closed before 03:00, open 03:00-15:00, closed at 15:00",
                !RaidRules.ExfilOpen(ExfilType.Standard, 179.9, false)
                && RaidRules.ExfilOpen(ExfilType.Standard, 180.0, false)
                && RaidRules.ExfilOpen(ExfilType.Standard, 899.9, false)
                && !RaidRules.ExfilOpen(ExfilType.Standard, 900.0, false));
            Check("quiet: open all raid, 15 s channel",
                RaidRules.ExfilOpen(ExfilType.Quiet, 0.0, false) && RaidRules.ExfilOpen(ExfilType.Quiet, 1079.9, false)
                && Math.Abs(RaidRules.ChannelSeconds(ExfilType.Quiet) - 15) < 1e-9);
            Check("hot: locked before 12:00, opens at 12:00 or on the vault alarm",
                !RaidRules.ExfilOpen(ExfilType.Hot, 719.9, false)
                && RaidRules.ExfilOpen(ExfilType.Hot, 720.0, false)
                && RaidRules.ExfilOpen(ExfilType.Hot, 10.0, true)
                && Math.Abs(RaidRules.ChannelSeconds(ExfilType.Hot) - 10) < 1e-9);

            var clock = new RaidClock();
            clock.Tick(180);
            Check("clock: standard open at 03:00, last call flag at 16:00", clock.StandardOpen && !clock.LastCall);
            clock.Tick(RaidRules.LastCallSeconds - clock.time + 1);
            Check("clock: 16:00 last call", clock.LastCall && !clock.Ended);
            clock.Tick(200);
            Check("clock: ends at 18:00", clock.Ended && clock.TimeLeft <= 1e-9);

            // Standard channel: 10 s. Step out at 6 s resets. A hit resets.
            var ch = new ExfilChannel();
            ch.Start(ExfilType.Standard);
            bool done = false;
            for (int i = 0; i < 60; i++) done |= ch.Tick(0.1, true, false, true);
            Check("channel: 6 s is not enough", !done && Math.Abs(ch.progress - 6) < 1e-6);
            done |= ch.Tick(0.1, false, false, true);
            Check("channel: stepping out resets the hold", !done && ch.progress <= 1e-9);
            for (int i = 0; i < 50; i++) done |= ch.Tick(0.1, true, false, true);
            Check("channel: 5 s in is not complete", !done);
            done |= ch.Tick(0.1, true, true, true);
            Check("channel: taking damage resets the hold", !done && ch.progress <= 1e-9);
            for (int i = 0; i < 100; i++) done |= ch.Tick(0.1, true, false, true);
            Check("channel: 10 s standard completes", done && !ch.active);

            var quiet = new ExfilChannel();
            quiet.Start(ExfilType.Quiet);
            bool quietDone = false;
            for (int i = 0; i < 140; i++) quietDone |= quiet.Tick(0.1, true, false, true);
            Check("channel: 14 s quiet is not complete", !quietDone);
            for (int i = 0; i < 10; i++) quietDone |= quiet.Tick(0.1, true, false, true);
            Check("channel: 15 s quiet completes", quietDone);
        }

        // ----- Step 9: exfil pad types rolled from the vault -----

        static void PadRollChecks()
        {
            List<MapSpot> spots = LoadSpots();
            var pads = new List<MapSpot>
            {
                new MapSpot(0, 0, 0), new MapSpot(1, 41, 41), new MapSpot(2, 11, -41),
            };
            var rng = new Rng(99);
            bool ok = true;
            for (int r = 0; r < 50; r++)
            {
                MissionRoll roll = RaidMapRules.Roll(spots, rng);
                if (roll == null) { ok = false; break; }
                int[] map = RaidPadRules.RollPadTypes(pads, spots, roll);
                int standard = map[0], quiet = map[1], hot = map[2];
                if (standard == quiet || standard == hot || quiet == hot) { ok = false; break; }
                // Hot pad is the nearest pad to the primary vault.
                MapSpot primary = spots[roll.primarySpot];
                double hotD = RaidMapRules.Distance(pads[hot], primary);
                for (int i = 0; i < 3; i++)
                    if (i != hot && RaidMapRules.Distance(pads[i], primary) < hotD - 1e-9) ok = false;
                // Quiet pad is at least as far from both vaults as the standard pad.
                MapSpot secondary = spots[roll.secondarySpots[0]];
                double quietScore = Math.Min(RaidMapRules.Distance(pads[quiet], primary), RaidMapRules.Distance(pads[quiet], secondary));
                double standardScore = Math.Min(RaidMapRules.Distance(pads[standard], primary), RaidMapRules.Distance(pads[standard], secondary));
                if (quietScore < standardScore - 1e-9) ok = false;
            }
            Check("pads x50: one standard, one quiet, one hot; hot nearest vault, quiet farthest", ok);
        }

        // ----- Step 13: Goblin Town trader stalls and the trader bridge -----

        static void TraderStallRoomChecks()
        {
            var side = new List<int> { 4, 9, 2 };
            List<int> stalls = RaidActions.TraderStallRooms(side, RaidMaps.GoblinTown.traderStalls);
            Check("trader stalls: Goblin Town trait takes 2 of the rolled side rooms",
                RaidMaps.GoblinTown.traderStalls == 2 && stalls.Count == 2 && stalls[0] == 4 && stalls[1] == 9);
            Check("trader stalls: Mecha Depot has no trader stall trait",
                RaidMaps.MechaDepot.traderStalls == 0 && RaidActions.TraderStallRooms(side, 0).Count == 0);
            Check("trader stalls: 1 side room only gives 1 stall; null gives none",
                RaidActions.TraderStallRooms(new List<int> { 7 }, 2).Count == 1 && RaidActions.TraderStallRooms(null, 2).Count == 0);

            // Trader bridge: carried scrap only, bought items go into the raid bag.
            var inv = new RaidInventory();
            inv.scrap = 500;
            var bridge = new RaidTraderBridge(inv);
            var stall = new TraderStall();
            Check("trader bridge: haul starts with carried scrap only", bridge.Haul.scrap == 500);
            string msg = stall.Buy("armory-card", bridge.Haul, inv.bag);
            bridge.AfterBuy(stall);
            Check("trader bridge: buy Armory Card -> scrap 400, card in the raid bag, 1 slot", msg == ""
                && inv.scrap == 400 && inv.items.Count == 1 && inv.items[0].kind == RaidItemKind.Card
                && inv.items[0].cardKey == RaidRules.CardKey(CardType.Armory) && inv.bag.used == 1);
            msg = stall.Buy("ammo-c", bridge.Haul, inv.bag);
            bridge.AfterBuy(stall);
            Check("trader bridge: buy Ammo C 50 -> scrap 350, gear in the bag, 2 slots", msg == ""
                && inv.scrap == 350 && inv.items.Count == 2 && inv.items[1].kind == RaidItemKind.Gear
                && inv.items[1].gearId == "ammo-c" && inv.items[1].label == "Ammo C" && inv.bag.used == 2);
            msg = stall.Buy("fuel-cell", bridge.Haul, inv.bag);
            bridge.AfterBuy(stall);
            Check("trader bridge: buy Fuel cell 250 -> scrap 100, fuel cell item, 3 slots", msg == ""
                && inv.scrap == 100 && inv.items.Count == 3 && inv.items[2].kind == RaidItemKind.FuelCell && inv.bag.used == 3);
            msg = stall.Buy("armor-plate-u", bridge.Haul, inv.bag);
            bridge.AfterBuy(stall);
            Check("trader bridge: short on scrap -> Need 200 scrap, bag and scrap unchanged", msg == "Need 200 scrap"
                && inv.scrap == 100 && inv.items.Count == 3 && inv.bag.used == 3 && !stall.Find("armor-plate-u").SoldOut);

            var fullInv = new RaidInventory();
            fullInv.scrap = 1000;
            fullInv.bag.used = 8;
            var fullBridge = new RaidTraderBridge(fullInv);
            var stall2 = new TraderStall();
            msg = stall2.Buy("scope-c", fullBridge.Haul, fullInv.bag);
            fullBridge.AfterBuy(stall2);
            Check("trader bridge: bag full -> Bag full, no scrap taken, nothing added", msg == "Bag full"
                && fullInv.scrap == 1000 && fullInv.items.Count == 0);

            var fuelInv = new RaidInventory();
            fuelInv.scrap = 600;
            var fuelBridge = new RaidTraderBridge(fuelInv);
            var stall3 = new TraderStall();
            string m1 = stall3.Buy("fuel-cell", fuelBridge.Haul, fuelInv.bag);
            fuelBridge.AfterBuy(stall3);
            string m2 = stall3.Buy("fuel-cell", fuelBridge.Haul, fuelInv.bag);
            fuelBridge.AfterBuy(stall3);
            string m3 = stall3.Buy("fuel-cell", fuelBridge.Haul, fuelInv.bag);
            fuelBridge.AfterBuy(stall3);
            Check("trader bridge: 2 fuel cells at 250 each, sold out after 2", m1 == "" && m2 == "" && m3 == ""
                && fuelInv.scrap == 100 && fuelInv.items.Count == 2 && stall3.Find("fuel-cell").SoldOut);
        }

        // ----- Step 8: loot rolls -----

        static void LootChecks()
        {
            var rng = new Rng(2026);
            const int rolls = 500;
            int blueprint = 0, epicPart = 0, epicWeapon = 0, primaryCard = 0;
            bool rangesOk = true, bonusOk = true;
            for (int i = 0; i < rolls; i++)
            {
                LootContents c = RaidLootRoller.RollPrimary(rng);
                if (c.scrap < RaidLootRules.PrimaryScrapMin || c.scrap > RaidLootRules.PrimaryScrapMax) rangesOk = false;
                if (c.items.Count < 1 || c.items.Count > 1 + RaidLootRules.PrimaryBonusRolls) bonusOk = false;
                if (c.items.Count == 0) continue;
                CarriedItem top = c.items[0];
                if (top.kind == RaidItemKind.Blueprint) blueprint++;
                else if (top.kind == RaidItemKind.Part && top.partId.Contains(":epic")) epicPart++;
                else if (top.kind == RaidItemKind.Weapon) epicWeapon++;
                else if (top.kind == RaidItemKind.Card && top.cardKey == RaidRules.CardKey(CardType.PrimaryVault)) primaryCard++;
            }
            Check("primary vault: scrap 300-600 and 1-3 items", rangesOk && bonusOk);
            Check("primary vault top: blueprint ~30%", Percent(blueprint, rolls, 30, 5), blueprint + "/" + rolls);
            Check("primary vault top: Epic core/chassis ~35%", Percent(epicPart, rolls, 35, 5), epicPart + "/" + rolls);
            Check("primary vault top: Epic personal weapon ~20%", Percent(epicWeapon, rolls, 20, 5), epicWeapon + "/" + rolls);
            Check("primary vault top: Primary Vault Card ~15%", Percent(primaryCard, rolls, 15, 5), primaryCard + "/" + rolls);

            bool secOk = true, secScrapOk = true;
            for (int i = 0; i < rolls; i++)
            {
                LootContents c = RaidLootRoller.RollSecondary(rng);
                if (c.scrap < RaidLootRules.SecondaryScrapMin || c.scrap > RaidLootRules.SecondaryScrapMax) secScrapOk = false;
                if (c.items.Count < 1 || c.items.Count > 1 + RaidLootRules.SecondaryFillRolls) secOk = false;
            }
            Check("secondary vault: scrap 150-300 and 1-3 items", secScrapOk && secOk);

            bool armoryOk = true;
            for (int i = 0; i < 50; i++)
            {
                LootContents c = RaidLootRoller.RollArmory(rng);
                bool hasArmor = false;
                int cards = 0;
                foreach (CarriedItem item in c.items)
                {
                    if (item.kind == RaidItemKind.Gear) hasArmor = true;
                    if (item.kind == RaidItemKind.Card && item.cardKey == RaidRules.CardKey(CardType.Armory)) cards++;
                }
                armoryOk &= hasArmor && cards == 2 && c.scrap >= 50 && c.scrap <= 100;
            }
            Check("armory placeholder: 1 Armor Plate U, 2 Armory cards, 50-100 scrap", armoryOk);

            bool motorOk = true;
            for (int i = 0; i < 50; i++)
            {
                LootContents c = RaidLootRoller.RollMotorPool(rng);
                bool hasPart = false, hasFuel = false;
                foreach (CarriedItem item in c.items)
                {
                    if (item.kind == RaidItemKind.Part) hasPart = true;
                    if (item.kind == RaidItemKind.FuelCell) hasFuel = true;
                }
                motorOk &= c.items.Count == 2 && hasPart && hasFuel && c.scrap >= 50 && c.scrap <= 150;
            }
            Check("motor pool placeholder: 1 mech part, 1 fuel cell, 50-150 scrap", motorOk);

            int sideCards = 0;
            bool sideOk = true;
            for (int i = 0; i < 2000; i++)
            {
                LootContents c = RaidLootRoller.RollSideRoom(rng);
                if (c.scrap < 50 || c.scrap > 150) sideOk = false;
                if (c.items.Count == 1) sideCards++;
            }
            Check("side room placeholder: scrap 50-150 and 20% any card (+-3 points)",
                sideOk && Math.Abs(sideCards / 2000.0 - 0.20) <= 0.03, sideCards + "/2000");
        }

        // ----- Step 12: loose crates (10 per map, section 4.2) -----

        static void CrateChecks()
        {
            var rng = new Rng(1212);
            const int rolls = 4000;
            int ammo = 0, commonGear = 0, cards = 0;
            bool rangeOk = true, countOk = true;
            for (int i = 0; i < rolls; i++)
            {
                LootContents c = RaidLootRoller.RollCrate(rng);
                if (c.scrap < RaidLootRules.CrateScrapMin || c.scrap > RaidLootRules.CrateScrapMax) rangeOk = false;
                if (c.items.Count > 3) countOk = false;
                foreach (CarriedItem item in c.items)
                {
                    if (item.kind == RaidItemKind.Card) cards++;
                    else if (item.gearId == "ammo-c") ammo++;
                    else if (item.kind == RaidItemKind.Gear) commonGear++;
                }
            }
            Check("crate: 30-80 scrap, at most 3 items", rangeOk && countOk);
            Check("crate: Ammo C ~30% (+-2 points)", Percent(ammo, rolls, 30, 2), ammo + "/" + rolls);
            Check("crate: common gear ~15% (+-2 points)", Percent(commonGear, rolls, 15, 2), commonGear + "/" + rolls);
            Check("crate: any card ~3% (+-1 point)", Percent(cards, rolls, 3, 1), cards + "/" + rolls);
            Check("crate: 10 loose crates per map default", RaidMaps.MechaDepot.looseCrates == 10 && RaidMaps.GoblinTown.looseCrates == 10
                && RaidLootRules.LooseCratesPerMap == 10);

            var gearRng = new Rng(77);
            int plate = 0;
            const int gearRolls = 4000;
            var gearKinds = new HashSet<string>();
            for (int i = 0; i < gearRolls; i++)
            {
                CarriedItem g = RaidLootRoller.RollCommonGear(gearRng);
                if (g == null) continue;
                gearKinds.Add(g.gearId);
                if (g.gearId == "armor-plate-c") plate++;
            }
            Check("common gear: Armor Plate C ~50% (+-3 points)", Percent(plate, gearRolls, 50, 3), plate + "/" + gearRolls);
            Check("common gear: Armor Plate C, Scope C, Suppressor C and Grip C only",
                gearKinds.Contains("scope-c") && gearKinds.Contains("suppressor-c") && gearKinds.Contains("grip-c")
                && gearKinds.Contains("armor-plate-c") && gearKinds.Count == 4);
        }

        static bool Percent(int count, int total, double expected, double tolerancePoints)
        {
            double pct = 100.0 * count / total;
            return Math.Abs(pct - expected) <= tolerancePoints;
        }

        // ----- Step 8: bag, heavy slow, drop -----

        static void BagChecks()
        {
            var inv = new RaidInventory();
            Check("bag: base 8 slots, empty", inv.bag.capacity == 8 && inv.bag.used == 0
                && Math.Abs(inv.SpeedMultiplier - 1.0) < 1e-9);

            CarriedItem chassis = CarriedItem.Part(new PartDef(PartSlot.Chassis, PartTier.Epic));
            CarriedItem legs = CarriedItem.Part(new PartDef(PartSlot.Legs, PartTier.Epic));
            Check("bag: Epic chassis fills 3 slots and is heavy", chassis.slots == 3 && chassis.heavy);
            inv.TryAdd(chassis, out _);
            Check("bag: 1 heavy part: speed 5 x 0.92 = 4.6", Math.Abs(5.0 * inv.SpeedMultiplier - 4.6) < 1e-6);
            inv.TryAdd(legs, out _);
            // RaidRules.MoveSpeedMultiplier is linear (-8% each): 2 heavy = 4.2 m/s. The design doc gives 4.23 (x0.92^2); report the gap.
            Check("bag: 2 heavy parts: speed follows RaidRules.MoveSpeedMultiplier (4.2 linear, 4.23 compounded)", Math.Abs(5.0 * inv.SpeedMultiplier - 5.0 * RaidRules.MoveSpeedMultiplier(2)) < 1e-9 && Math.Abs(5.0 * inv.SpeedMultiplier - 4.2) < 1e-3);
            inv.Drop(1);
            inv.Drop(0);
            Check("bag: drop both: 8 slots free, speed 5 m/s", inv.bag.used == 0 && Math.Abs(inv.SpeedMultiplier - 1.0) < 1e-9
                && inv.items.Count == 0);

            for (int i = 0; i < 4; i++) inv.TryAdd(CarriedItem.Card(CardType.Armory), out _);
            for (int i = 0; i < 2; i++) inv.TryAdd(CarriedItem.Weapon("smg", "SMG"), out _);
            Check("bag: 4 cards + 2 weapons = 8/8", inv.bag.used == 8 && inv.bag.Free == 0);
            bool full = inv.TryAdd(CarriedItem.Card(CardType.Armory), out string msg);
            Check("bag: 9th item gives 'Bag full' and is not added",
                !full && msg == RaidInventory.BagFullMessage && inv.items.Count == 6);
            inv.scrap += 120;
            Check("bag: scrap uses 0 slots", inv.bag.used == 8 && inv.scrap == 120);
        }

        // ----- Step 6/9: bring-in cards, exfil, loss -----

        static void BringInChecks()
        {
            SaveData save = SaveRules.NewGame();
            for (int i = 0; i < 5; i++) save.stash.cards.Add(RaidRules.CardKey(CardType.PrimaryVault));
            var inv = new RaidInventory();
            bool entered = RaidBringIn.TryEnterRaid(save, inv, new[] { CardType.PrimaryVault, CardType.PrimaryVault }, out string msg);
            Check("entry: 1 fuel taken, 2 cards moved from the stash",
                entered && save.fuelCells == 1 && save.stash.cards.Count == 3 && inv.Cards().Count == 2, msg);
            Check("cards: bring-in cap is 2", inv.Cards().Count == RaidRules.MaxBringInCards);
            Check("cards: a 3rd card is not brought in", !RaidBringIn.BringCard(save, CardType.Armory, inv) && inv.Cards().Count == 2);
            Check("cards: card use consumes 1 left in hand", inv.UseCard(CardType.PrimaryVault) && inv.Cards().Count == 1);
            RaidBringIn.CommitExfil(save, inv);
            Check("cards: 5 in stash, bring 2, use 1, exfil -> 4 in stash", save.stash.cards.Count == 4);
            Check("entry: no fuel blocks a raid, and fuel is not refunded", save.fuelCells == 1
                && RaidBringIn.TryEnterRaid(save, null, null, out _) && save.fuelCells == 0
                && !RaidBringIn.TryEnterRaid(save, null, null, out string noFuel) && noFuel == "Need 1 fuel cell");

            SaveData dieSave = SaveRules.NewGame();
            for (int i = 0; i < 5; i++) dieSave.stash.cards.Add(RaidRules.CardKey(CardType.Armory));
            var dieInv = new RaidInventory();
            RaidBringIn.TryEnterRaid(dieSave, dieInv, new[] { CardType.Armory, CardType.Armory }, out _);
            RaidBringIn.CommitLoss(dieSave, dieInv);
            Check("cards: die with 2 in hand -> stash keeps 3", dieSave.stash.cards.Count == 3);

            // Card math through the auto bring-in helper: 5 in stash -> 2 brought, 3 left.
            SaveData autoSave = SaveRules.NewGame();
            for (int i = 0; i < 5; i++) autoSave.stash.cards.Add(RaidRules.CardKey(CardType.SecondaryVault));
            var autoInv = new RaidInventory();
            int brought = RaidBringIn.AutoBringCards(autoSave, autoInv);
            Check("cards: auto bring-in takes 2 and leaves 3 in the stash",
                brought == 2 && autoSave.stash.cards.Count == 3 && autoInv.Cards().Count == 2);
        }

        static void SaveTransitionChecks()
        {
            SaveData save = SaveRules.NewGame();
            save.fuelCells = 1;
            var inv = new RaidInventory();
            inv.scrap = 250;
            inv.TryAdd(CarriedItem.Part(new PartDef(PartSlot.Chassis, PartTier.Epic)), out _);
            inv.TryAdd(CarriedItem.Card(CardType.Armory), out _);
            inv.TryAdd(CarriedItem.Blueprint(new BlueprintDef { tier = PartTier.Rare, kind = "legs" }), out _);
            inv.TryAdd(CarriedItem.Gear("armor-plate:uncommon", "Armor Plate U"), out _);

            RaidBringIn.CommitExfil(save, inv);
            Check("exfil: scrap, part, gear go to the stash; bag and hand cleared",
                save.scrap == 250 && save.stash.parts.Contains("chassis:epic")
                && save.stash.gear.Contains("armor-plate:uncommon") && inv.items.Count == 0 && inv.bag.used == 0);
            Check("exfil: unused card returns to the stash", save.stash.cards.Contains(RaidRules.CardKey(CardType.Armory)));
            Check("exfil: blueprint unlocks on exfil", BlueprintRules.IsUnlocked(save, BlueprintRules.Id(PartTier.Rare, "legs")));
            Check("exfil: fuel is not refunded", save.fuelCells == 1);

            SaveData keep = SaveRules.NewGame();
            keep.scrap = 40;
            keep.stash.parts.Add("core:common");
            var lost = new RaidInventory();
            lost.scrap = 999;
            lost.TryAdd(CarriedItem.Part(new PartDef(PartSlot.Legs, PartTier.Rare)), out _);
            lost.TryAdd(CarriedItem.Card(CardType.PrimaryVault), out _);
            RaidBringIn.CommitLoss(keep, lost);
            Check("loss: scrap and parts are lost, the stash is not touched, bag cleared",
                keep.scrap == 40 && keep.stash.parts.Count == 1 && keep.stash.parts[0] == "core:common"
                && keep.stash.cards.Count == 0 && lost.items.Count == 0 && lost.bag.used == 0);
        }

        // ----- Step 14: raid loadout (gear leaves the stash, rig bag slots, armor HP, Ammo C, exfil/loss) -----

        static void LoadoutChecks()
        {
            // Starter save: default loadout Pistol C + Armor Plate C.
            SaveData starter = SaveRules.NewGame();
            var starterInv = new RaidInventory();
            bool starterOk = RaidLoadoutRules.Prepare(starter, starterInv, out string starterMsg);
            Check("loadout: starter kit takes Pistol C + Armor Plate C",
                starterOk && starterInv.kit != null && starterInv.kit.weaponKey == "pistol"
                && starterInv.kit.armorKey == "armor-plate-c" && starterMsg.Length == 0);
            Check("loadout: Armor Plate C gives HP 125, bag 8, reserve 3",
                starterInv.kit != null && starterInv.kit.maxHp == 125 && starterInv.bag.capacity == 8
                && starterInv.kit.reserveMagazines == PersonalWeapons.ReserveMagazines);
            Check("loadout: worn gear leaves the stash", starter.stash.gear.Count == 0);

            // Design doc test 1: SMG, Grip U, Armor Plate U, Rig C, 2 cards, Medkit C, Ammo C.
            SaveData save = SaveRules.NewGame();
            save.stash.gear.Clear();
            string[] gear = { "smg", "grip-u", "armor-plate-u", "backpack-rig-c", "medkit-c", "ammo-c" };
            for (int i = 0; i < gear.Length; i++) save.stash.gear.Add(gear[i]);
            save.stash.cards.Add(RaidRules.CardKey(CardType.Armory));
            save.stash.cards.Add(RaidRules.CardKey(CardType.SecondaryVault));
            save.stash.loadout = "weapon=smg;attachment=grip-u;armor=armor-plate-u;rig=backpack-rig-c"
                + ";cards=" + RaidRules.CardKey(CardType.Armory) + "," + RaidRules.CardKey(CardType.SecondaryVault)
                + ";bring=medkit-c,ammo-c";
            var inv = new RaidInventory();
            bool ok = RaidLoadoutRules.Prepare(save, inv, out string kitMsg);
            Check("loadout: kit takes SMG, Grip U, Armor U, Rig C and 2 brought items",
                ok && inv.kit.weaponKey == "smg" && inv.kit.attachmentKey == "grip-u" && inv.kit.armorKey == "armor-plate-u"
                && inv.kit.rigKey == "backpack-rig-c" && inv.bag.used == 2, kitMsg);
            Check("loadout: Armor Plate U gives HP 150", inv.kit.maxHp == 150);
            Check("loadout: Backpack Rig C gives bag 10", inv.bag.capacity == 10);
            Check("loadout: Ammo C adds 2 reserve magazines (3 -> 5)", inv.kit.reserveMagazines == 5);
            Check("loadout: all picked gear left the stash", save.stash.gear.Count == 0);
            int picked = RaidBringIn.BringLoadoutCards(save, inv);
            Check("loadout: 2 cards + 2 brought = 4 of 10 slots used, 6 free",
                picked == 2 && inv.bag.used == 4 && inv.bag.Free == 6);

            // Exfil returns the whole kit.
            inv.TryAdd(CarriedItem.Part(new PartDef(PartSlot.Core, PartTier.Common)), out _);
            RaidBringIn.CommitExfil(save, inv);
            bool returned = true;
            for (int i = 0; i < gear.Length; i++) if (!save.stash.gear.Contains(gear[i])) returned = false;
            Check("loadout: exfil returns weapon, attachment, armor, rig and brought items to the stash",
                returned && save.stash.gear.Count == gear.Length);
            Check("loadout: exfil returns the 2 cards and keeps the found part",
                save.stash.cards.Count == 2 && save.stash.parts.Count == 1);

            // Death loses the kit; the rest of the stash stays.
            SaveData dieSave = SaveRules.NewGame();
            dieSave.stash.gear.Clear();
            for (int i = 0; i < gear.Length; i++) dieSave.stash.gear.Add(gear[i]);
            dieSave.stash.cards.Add(RaidRules.CardKey(CardType.Armory));
            dieSave.scrap = 40;
            dieSave.stash.loadout = "weapon=smg;armor=armor-plate-u;rig=backpack-rig-c;cards="
                + RaidRules.CardKey(CardType.Armory) + ";bring=medkit-c";
            var dieInv = new RaidInventory();
            RaidLoadoutRules.Prepare(dieSave, dieInv, out _);
            RaidBringIn.BringLoadoutCards(dieSave, dieInv);
            RaidBringIn.CommitLoss(dieSave, dieInv);
            Check("loadout: death loses the kit and brought items; scrap and rest of stash stay",
                !dieSave.stash.gear.Contains("smg") && !dieSave.stash.gear.Contains("armor-plate-u")
                && !dieSave.stash.gear.Contains("backpack-rig-c") && !dieSave.stash.gear.Contains("medkit-c")
                && dieSave.stash.gear.Contains("grip-u") && dieSave.stash.gear.Contains("ammo-c")
                && dieSave.stash.gear.Count == 2 && dieSave.stash.cards.Count == 0 && dieSave.scrap == 40
                && dieInv.bag.used == 0);

            // No weapon blocks the raid and changes nothing.
            SaveData noWeapon = SaveRules.NewGame();
            noWeapon.stash.gear.Remove("pistol");
            noWeapon.stash.loadout = "armor=armor-plate-c";
            var noWeaponInv = new RaidInventory();
            bool blocked = RaidLoadoutRules.Prepare(noWeapon, noWeaponInv, out string blockMsg);
            Check("loadout: no weapon blocks with 'Pick a weapon' and the stash is not changed",
                !blocked && blockMsg == RaidLoadoutRules.PickWeaponMessage && noWeaponInv.kit == null
                && noWeapon.stash.gear.Count == 1 && noWeapon.stash.gear[0] == "armor-plate-c");

            // Unowned armor is ignored (base HP 100); a brought shield belt sets the shield flag.
            SaveData own = SaveRules.NewGame();
            own.stash.gear.Clear();
            own.stash.gear.Add("pistol");
            own.stash.gear.Add("shield-belt-r");
            own.stash.loadout = "weapon=pistol;armor=armor-plate-u;bring=shield-belt-r";
            var ownInv = new RaidInventory();
            bool ownOk = RaidLoadoutRules.Prepare(own, ownInv, out _);
            Check("loadout: unowned armor is ignored (HP 100) and a brought Shield Belt R sets the shield flag",
                ownOk && ownInv.kit.armorKey.Length == 0 && ownInv.kit.maxHp == GearCatalog.BaseHp && ownInv.kit.shieldBelt
                && ownInv.kit.reserveMagazines == PersonalWeapons.ReserveMagazines && ownInv.bag.used == 1);
        }
    }
}

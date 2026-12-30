// Headless self-test for the raid loop (T21): mission roll, vault alarm, door holds and cards,
// exfil rules and channels, pad types, loot rolls, bag and heavy slow, bring-in cards, exfil and loss.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.RaidLoopSelfTest.Run -logFile Temp/raid-loop-test.log
// Prints RAID LOOP ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using Breachline.Data;
using Breachline.Garage;
using Breachline.Raid;
using Breachline.Rules;
using UnityEditor;
using UnityEngine;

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
                LoadoutStartChecks();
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

        // ----- Step 14: raid loadout at start (armor HP, rig bag slots, weapon in hand, brought gear leaves the stash) -----

        static void LoadoutStartChecks()
        {
            // Design test 1: SMG, Grip U, Armor Plate U, Backpack Rig C, 2 cards, 1 Medkit C, 1 Ammo C.
            SaveData save = SaveRules.NewGame(); // stash starts with Pistol C + Armor Plate C
            save.stash.gear.AddRange(new[] { "smg", "grip-u", "armor-plate-u", "backpack-rig-c", "medkit-c", "ammo-c", "medkit-u", "grip-c" });
            save.stash.cards.Add("armory-card");
            save.stash.cards.Add("primary-vault-card");
            var model = new LoadoutModel(save);
            model.SelectWeapon("smg");
            model.SelectAttachment("grip-u");
            model.SelectArmor("armor-plate-u");
            model.SelectRig("backpack-rig-c");
            model.ToggleCard(0, out _);   // Armory Card
            model.ToggleCard(3, out _);   // Primary Vault Card
            model.ToggleBring("medkit-c", out _);
            model.ToggleBring("ammo-c", out _);
            model.SaveToStash();

            var inv = new RaidInventory();
            RaidStartState start = RaidBringIn.BeginRaid(save, inv);
            Check("loadout start: Armor Plate U -> HP 150", start.maxHp == 150, "hp=" + start.maxHp);
            Check("loadout start: Backpack Rig C -> bag 10 slots, 4 used (2 cards + medkit + ammo), 6 free",
                start.bagCapacity == 10 && inv.bag.capacity == 10 && inv.bag.used == 4 && inv.bag.Free == 6,
                "cap=" + inv.bag.capacity + " used=" + inv.bag.used);
            Check("loadout start: SMG in hand with Grip U, reserve 5 (3 + Ammo C 2)",
                start.weaponKey == "smg" && start.attachmentKey == "grip-u" && start.reserveMags == 5,
                start.weaponKey + "/" + start.attachmentKey + "/" + start.reserveMags);
            Check("loadout start: worn gear, 2 cards and 2 brought items leave the stash",
                !save.stash.gear.Contains("smg") && !save.stash.gear.Contains("grip-u")
                && !save.stash.gear.Contains("armor-plate-u") && !save.stash.gear.Contains("backpack-rig-c")
                && !save.stash.gear.Contains("medkit-c") && !save.stash.gear.Contains("ammo-c")
                && save.stash.cards.Count == 0 && start.cardsBrought == 2,
                "gear=" + save.stash.gear.Count + " cards=" + save.stash.cards.Count);
            Check("loadout start: the rest of the stash stays (Pistol C, Armor Plate C, Medkit U, Grip C)",
                save.stash.gear.Count == 4 && save.stash.gear.Contains("pistol")
                && save.stash.gear.Contains("armor-plate-c") && save.stash.gear.Contains("medkit-u")
                && save.stash.gear.Contains("grip-c"));
            Check("loadout start: medkit-c and ammo-c are carried, 4 keys are equipped",
                start.gearBrought == 2 && start.carriedGear.Contains("medkit-c") && start.carriedGear.Contains("ammo-c")
                && inv.equipped.Count == 4);

            RaidBringIn.CommitExfil(save, inv);
            Check("loadout exfil: equipped and brought gear and the 2 unused cards return to the stash",
                save.stash.gear.Count == 10 && save.stash.cards.Count == 2
                && save.stash.gear.Contains("smg") && save.stash.gear.Contains("armor-plate-u")
                && inv.equipped.Count == 0 && inv.items.Count == 0 && inv.bag.used == 0,
                "gear=" + save.stash.gear.Count + " cards=" + save.stash.cards.Count);

            // Death: the equipped and brought gear is lost; the rest of the stash stays.
            SaveData die = SaveRules.NewGame();
            die.stash.gear.AddRange(new[] { "smg", "armor-plate-u", "backpack-rig-c", "medkit-c", "grip-c" });
            var dieModel = new LoadoutModel(die);
            dieModel.SelectWeapon("smg");
            dieModel.SelectArmor("armor-plate-u");
            dieModel.SelectRig("backpack-rig-c");
            dieModel.ToggleBring("medkit-c", out _);
            dieModel.SaveToStash();
            var dieInv = new RaidInventory();
            RaidBringIn.BeginRaid(die, dieInv);
            RaidBringIn.CommitLoss(die, dieInv);
            Check("loadout death: weapon, armor, rig and medkit are lost; Pistol C, Armor Plate C and Grip C stay",
                die.stash.gear.Count == 3 && die.stash.gear.Contains("pistol")
                && die.stash.gear.Contains("armor-plate-c") && die.stash.gear.Contains("grip-c"),
                "gear=" + die.stash.gear.Count);

            // New Game default: Pistol C + Armor Plate C, no rig, no brought gear.
            SaveData fresh = SaveRules.NewGame();
            fresh.stash.gear.Add("grip-c");
            var freshInv = new RaidInventory();
            RaidStartState freshStart = RaidBringIn.BeginRaid(fresh, freshInv);
            Check("loadout start: New Game default brings Pistol C + Armor Plate C -> HP 125, bag 8, reserve 3",
                freshStart.maxHp == 125 && freshStart.bagCapacity == 8 && freshInv.bag.capacity == 8
                && freshStart.weaponKey == "pistol" && freshStart.armorKey == "armor-plate-c" && freshStart.reserveMags == 3
                && fresh.stash.gear.Count == 1 && fresh.stash.gear[0] == "grip-c");

            var empty = new RaidStartState();
            Check("loadout start: no armor, no rig, no weapon -> HP 100, bag 8, nothing in hand",
                empty.maxHp == 100 && empty.bagCapacity == 8 && !empty.HasWeapon && empty.reserveMags == 0);

            // No weapon owned: nothing in hand, the armor still sets the HP.
            SaveData unarmed = SaveRules.NewGame();
            unarmed.stash.gear.Remove("pistol");
            var unarmedInv = new RaidInventory();
            RaidStartState unarmedStart = RaidBringIn.BeginRaid(unarmed, unarmedInv);
            Check("loadout start: no weapon owned -> nothing in hand, Armor Plate C still gives HP 125",
                !unarmedStart.HasWeapon && unarmedStart.weaponKey == "" && unarmedStart.reserveMags == 0
                && unarmedStart.maxHp == 125);

            // Melee weapon: no ammo, so Ammo C stays in the bag and reserve is 0.
            SaveData melee = SaveRules.NewGame();
            melee.stash.gear.AddRange(new[] { "siege-hammer", "ammo-c", "backpack-rig-c" });
            var meleeModel = new LoadoutModel(melee);
            meleeModel.SelectWeapon("siege-hammer");
            meleeModel.SelectRig("backpack-rig-c");
            meleeModel.ToggleBring("ammo-c", out _);
            meleeModel.SaveToStash();
            var meleeInv = new RaidInventory();
            RaidStartState meleeStart = RaidBringIn.BeginRaid(melee, meleeInv);
            Check("loadout start: Siege Hammer in hand, reserve 0, Ammo C still carried in the bag",
                meleeStart.weaponKey == "siege-hammer" && meleeStart.reserveMags == 0
                && meleeStart.carriedGear.Contains("ammo-c") && meleeInv.bag.used == 1 && meleeInv.bag.capacity == 10);
        }
    }
}

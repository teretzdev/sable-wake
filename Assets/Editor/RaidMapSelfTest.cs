// Headless check for the seven raid maps (T23) and the raid enemy and weapon rules (T22).
// Covers the Step 12 test list (maps table, vault distances, traits, variants, 100 rolls per map)
// and the Raid.md section 1.7 enemy stats, alert rule and attack timers.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.RaidMapSelfTest.Run -logFile Temp/raidmap-selftest.log
// Prints RAID MAPS ALL PASS and exits 0 when every check passes. Exits 1 on a failure.

using System;
using System.Collections.Generic;
using Breachline.Raid;
using Breachline.Rules;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class RaidMapSelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(double a, double b) => Math.Abs(a - b) < 1e-6;

        public static void Run()
        {
            failed = 0;
            try
            {
                TableChecks();
                SpotChecks();
                RollChecks();
                VariantChecks();
                TraitChecks();
                EnemyStatChecks();
                SpawnChecks();
                WeaponChecks();
                AiRuleChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "RAID MAPS ALL PASS" : failed + " RAID MAPS FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- Map table (planning/Maps.md section 1) -----

        static void TableChecks()
        {
            Check("maps: 7 definitions in table order", RaidMaps.All.Length == 7
                && RaidMaps.All[0] == RaidMaps.MechaDepot && RaidMaps.All[6] == RaidMaps.KlownFunhouse);
            Check("maps: Mecha Depot 12/8/6 90x90 6 raiders no trait",
                Matches(RaidMaps.MechaDepot, "Mecha Depot", 90, 90, 12, 8, 6, 6, 0, 0, 0, 0, 0, 0, ""));
            Check("maps: Raiders Base 14/10/7 90x90 8 raiders 4 turrets fortified",
                Matches(RaidMaps.RaidersBase, "Raiders Base", 90, 90, 14, 10, 7, 8, 0, 0, 0, 4, 0, 0, "Fortified"));
            Check("maps: Cyberpunk City 18/12/9 120x90 10 raiders 2 turrets crowded",
                Matches(RaidMaps.CyberpunkCity, "Cyberpunk City", 120, 90, 18, 12, 9, 10, 0, 0, 0, 2, 0, 0, "Crowded"));
            Check("maps: Mad Scientist's Lab 12/8/6 90x90 4 raiders 4 creatures rare parts",
                Matches(RaidMaps.MadScientistLab, "Mad Scientist's Lab", 90, 90, 12, 8, 6, 4, 0, 0, 4, 0, 0, 0, "Rare parts"));
            Check("maps: Goblin Town 14/10/6 90x90 10 goblins low risk 2 trader stalls",
                Matches(RaidMaps.GoblinTown, "Goblin Town", 90, 90, 14, 10, 6, 0, 10, 0, 0, 0, 0, 0, "Low risk")
                && RaidMaps.GoblinTown.traderStalls == 2);
            Check("maps: Dungeon 16/11/8 90x120 6 creatures 1 boss boss vault",
                Matches(RaidMaps.Dungeon, "Dungeon", 90, 120, 16, 11, 8, 0, 0, 0, 6, 0, 1, 0, "Boss")
                && RaidMaps.Dungeon.bossVault && RaidMaps.Dungeon.bosses == 1);
            Check("maps: Klown Playground + Funhouse 10/7/5 90x90 6 klowns twist",
                Matches(RaidMaps.KlownFunhouse, "Klown Playground + Funhouse", 90, 90, 10, 7, 5, 0, 0, 6, 0, 0, 0, 0, "Twist"));
            Check("maps: keys are unique", UniqueKeys());
            Check("maps: Cyberpunk vaults 30 m, all others 40 m",
                Near(RaidMaps.CyberpunkCity.minVaultDistance, 30) && Near(RaidMaps.KlownFunhouse.minVaultDistance, 40)
                && Near(RaidMaps.MechaDepot.minVaultDistance, 40) && Near(RaidMaps.Dungeon.minVaultDistance, 40));
        }

        static bool Matches(RaidMapDef m, string name, int w, int d, int spots, int armory, int motor,
            int raiders, int goblins, int klowns, int creatures, int turrets, int bosses, int trader,
            string traitWord)
        {
            if (m == null) return false;
            bool counts = m.name == name && m.floorWidth == w && m.floorDepth == d && m.spots == spots
                && m.armorySpots == armory && m.motorPoolSpots == motor && m.raiders == raiders
                && m.goblins == goblins && m.klowns == klowns && m.creatures == creatures
                && m.turrets == turrets && m.bosses == bosses && m.traderStalls == trader;
            return counts && RaidMaps.TraitLine(m, 0).StartsWith(traitWord, StringComparison.Ordinal);
        }

        static bool UniqueKeys()
        {
            var seen = new HashSet<string>();
            for (int i = 0; i < RaidMaps.All.Length; i++)
                if (!seen.Add(RaidMaps.All[i].key)) return false;
            return RaidMaps.Get("dungeon") == RaidMaps.Dungeon && RaidMaps.Get("nope") == null;
        }

        // ----- Spots: count, spacing, floor bounds -----

        static void SpotChecks()
        {
            for (int i = 0; i < RaidMaps.All.Length; i++)
            {
                RaidMapDef map = RaidMaps.All[i];
                MapSpot[] spots = RaidMaps.Spots(map);
                double minGap = MinGap(spots);
                bool inBounds = true;
                for (int s = 0; s < spots.Length; s++)
                    if (Math.Abs(spots[s].x) > map.floorWidth * 0.5 - 1 || Math.Abs(spots[s].z) > map.floorDepth * 0.5 - 1) inBounds = false;
                Check("spots " + map.name + ": count, >=15 m apart, inside floor",
                    spots.Length == map.spots && minGap >= 15 - 1e-9 && inBounds && RaidMapRules.SpotsValid(spots),
                    "gap=" + minGap.ToString("0.0"));
            }
            MapSpot[] anchors = RaidMaps.SpawnAnchors();
            Check("spawn anchors: 12 on the 43 m ring", anchors.Length == 12
                && Math.Abs(Math.Sqrt(anchors[0].x * anchors[0].x + anchors[0].z * anchors[0].z) - 43) < 0.01);
        }

        static double MinGap(MapSpot[] spots)
        {
            double min = double.MaxValue;
            for (int i = 0; i < spots.Length; i++)
                for (int j = i + 1; j < spots.Length; j++)
                    min = Math.Min(min, RaidMapRules.Distance(spots[i], spots[j]));
            return min;
        }

        // ----- 100 rolls per map, normal (variant 0) -----

        static void RollChecks()
        {
            for (int i = 0; i < RaidMaps.All.Length; i++)
            {
                RaidMapDef map = RaidMaps.All[i];
                MapSpot[] spots = RaidMaps.Spots(map);
                MapSpot[] anchors = RaidMaps.SpawnAnchors();
                var rng = new Rng(1000 + i * 97);
                int ok = 0;
                double worstVault = double.MaxValue;
                double nearestSpawn = double.MaxValue;
                int maxArm = 0, maxMotor = 0, maxSide = 0, minSide = 99;
                var primaries = new HashSet<int>();
                for (int r = 0; r < 100; r++)
                {
                    MissionRoll roll = RaidMaps.RollMap(map, rng, 0);
                    if (roll == null) continue;
                    if (!RollValid(map, spots, anchors, roll, 0, ref worstVault, ref nearestSpawn)) continue;
                    primaries.Add(roll.primarySpot);
                    maxArm = Math.Max(maxArm, roll.armorySpots.Count);
                    maxMotor = Math.Max(maxMotor, roll.motorPoolSpots.Count);
                    maxSide = Math.Max(maxSide, roll.sideRoomSpots.Count);
                    minSide = Math.Min(minSide, roll.sideRoomSpots.Count);
                    ok++;
                }
                Check("roll x100 " + map.name + ": every roll valid",
                    ok == 100, "ok=" + ok + " worstVault=" + worstVault.ToString("0.0") + " nearestSpawn=" + nearestSpawn.ToString("0.0"));
                Check("roll x100 " + map.name + ": vault gap >= " + map.minVaultDistance.ToString("0") + " m",
                    worstVault >= map.minVaultDistance - 1e-9);
                Check("roll x100 " + map.name + ": nearest raider spawn >= 50 m",
                    nearestSpawn >= RaidMapRules.RaiderSpawnMinDistance - 1e-9);
                Check("roll x100 " + map.name + ": counts 1-2 armories, 1-2 motor pools, 2-4 side rooms",
                    maxArm == 2 && maxMotor == 2 && maxSide == 4 && minSide == 2);
                Check("roll x100 " + map.name + ": every spot appears as a vault",
                    primaries.Count == spots.Length, "seen=" + primaries.Count + "/" + spots.Length);
            }
        }

        static bool RollValid(RaidMapDef map, MapSpot[] spots, MapSpot[] anchors, MissionRoll roll,
            int variant, ref double worstVault, ref double nearestSpawn)
        {
            var used = new HashSet<int>();
            if (roll.primarySpot < 0 || roll.primarySpot >= spots.Length || !used.Add(roll.primarySpot)) return false;
            if (roll.secondarySpots.Count != (variant == 2 ? 2 : 1)) return false;
            for (int i = 0; i < roll.secondarySpots.Count; i++)
            {
                int s = roll.secondarySpots[i];
                if (!used.Add(s)) return false;
                double d = RaidMapRules.Distance(spots[roll.primarySpot], spots[s]);
                if (d < map.minVaultDistance - 1e-9) return false;
                worstVault = Math.Min(worstVault, d);
                for (int k = 0; k < i; k++)
                {
                    double dd = RaidMapRules.Distance(spots[s], spots[roll.secondarySpots[k]]);
                    if (dd < map.minVaultDistance - 1e-9) return false;
                    worstVault = Math.Min(worstVault, dd);
                }
            }
            for (int i = 0; i < roll.armorySpots.Count; i++)
            {
                int s = roll.armorySpots[i];
                if (!used.Add(s) || s >= map.armorySpots) return false;
            }
            for (int i = 0; i < roll.motorPoolSpots.Count; i++)
            {
                int s = roll.motorPoolSpots[i];
                if (!used.Add(s) || s >= map.motorPoolSpots) return false;
            }
            for (int i = 0; i < roll.sideRoomSpots.Count; i++)
                if (!used.Add(roll.sideRoomSpots[i])) return false;

            bool fortified = map.fortified;
            int arm = roll.armorySpots.Count, motor = roll.motorPoolSpots.Count, side = roll.sideRoomSpots.Count;
            if (variant == 1) { if (arm != 2 || motor != 0 || side < 2 || side > 4) return false; }
            else if (variant == 2) { if (arm < 1 || arm > 2 || motor < 1 || motor > 2 || side < 1 || side > 3) return false; }
            else if (variant == 3) { if (arm < 1 || arm > 2 || motor != 2 || side < 2 || side > 4) return false; }
            else
            {
                if (arm < 1 || arm > 2 || motor < 1 || motor > 2 || side < 2 || side > 4) return false;
                if (fortified && arm != 2) return false;
            }

            if (roll.raiderSpawns.Count != map.raiderSpawns) return false;
            var seen = new HashSet<int>();
            for (int i = 0; i < roll.raiderSpawns.Count; i++)
            {
                int a = roll.raiderSpawns[i];
                if (a < 0 || a >= anchors.Length || !seen.Add(a)) return false;
                double d = RaidMapRules.Distance(spots[roll.primarySpot], anchors[a]);
                if (d < RaidMapRules.RaiderSpawnMinDistance - 1e-9) return false;
                nearestSpawn = Math.Min(nearestSpawn, d);
            }
            return true;
        }

        // ----- Variants 1-3 -----

        static void VariantChecks()
        {
            for (int i = 0; i < RaidMaps.All.Length; i++)
            {
                RaidMapDef map = RaidMaps.All[i];
                MapSpot[] spots = RaidMaps.Spots(map);
                MapSpot[] anchors = RaidMaps.SpawnAnchors();
                for (int variant = 1; variant <= 3; variant++)
                {
                    var rng = new Rng(5000 + i * 31 + variant);
                    int ok = 0;
                    double worstVault = double.MaxValue, nearestSpawn = double.MaxValue;
                    for (int r = 0; r < 40; r++)
                    {
                        MissionRoll roll = RaidMaps.RollMap(map, rng, variant);
                        if (roll != null && RollValid(map, spots, anchors, roll, variant, ref worstVault, ref nearestSpawn)) ok++;
                    }
                    Check("variant " + variant + " " + map.name + ": 40 of 40 valid", ok == 40, "ok=" + ok);
                }
            }
        }

        // ----- Trait and exfil times -----

        static void TraitChecks()
        {
            RaidMapDef depot = RaidMaps.MechaDepot;
            Check("exfil depot: standard 03:00-15:00, quiet all raid, hot 12:00",
                !RaidMaps.ExfilOpen(depot, ExfilType.Standard, 179, false, 0)
                && RaidMaps.ExfilOpen(depot, ExfilType.Standard, 180, false, 0)
                && RaidMaps.ExfilOpen(depot, ExfilType.Standard, 899, false, 0)
                && !RaidMaps.ExfilOpen(depot, ExfilType.Standard, 900, false, 0)
                && RaidMaps.ExfilOpen(depot, ExfilType.Quiet, 5, false, 0)
                && !RaidMaps.ExfilOpen(depot, ExfilType.Hot, 719, false, 0)
                && RaidMaps.ExfilOpen(depot, ExfilType.Hot, 720, false, 0)
                && RaidMaps.ExfilOpen(depot, ExfilType.Hot, 10, true, 0));

            RaidMapDef cp = RaidMaps.CyberpunkCity;
            Check("exfil Cyberpunk: hot opens at 10:00 (600 s)",
                !RaidMaps.ExfilOpen(cp, ExfilType.Hot, 599, false, 0)
                && RaidMaps.ExfilOpen(cp, ExfilType.Hot, 600, false, 0));

            RaidMapDef gob = RaidMaps.GoblinTown;
            Check("exfil Goblin Town: standard 01:30-16:00",
                !RaidMaps.ExfilOpen(gob, ExfilType.Standard, 89, false, 0)
                && RaidMaps.ExfilOpen(gob, ExfilType.Standard, 90, false, 0)
                && RaidMaps.ExfilOpen(gob, ExfilType.Standard, 959, false, 0)
                && !RaidMaps.ExfilOpen(gob, ExfilType.Standard, 960, false, 0));

            RaidMapDef klown = RaidMaps.KlownFunhouse;
            Check("exfil Klown: at 06:00 standard and quiet close, hot opens",
                RaidMaps.ExfilOpen(klown, ExfilType.Standard, 359, false, 0)
                && RaidMaps.ExfilOpen(klown, ExfilType.Quiet, 359, false, 0)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Standard, 360, false, 0)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Quiet, 360, false, 0)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Hot, 359, false, 0)
                && RaidMaps.ExfilOpen(klown, ExfilType.Hot, 360, false, 0)
                && RaidMaps.ExfilOpen(klown, ExfilType.Hot, 120, true, 0)
                && RaidMaps.ExfilClosedByTwist(klown, 400) && !RaidMaps.ExfilClosedByTwist(klown, 300));

            Check("variant 3: hot only at 15:00, ignores vault alarm and map traits",
                !RaidMaps.ExfilOpen(depot, ExfilType.Hot, 899, true, 3)
                && RaidMaps.ExfilOpen(depot, ExfilType.Hot, 900, false, 3)
                && !RaidMaps.ExfilOpen(cp, ExfilType.Hot, 600, true, 3)
                && RaidMaps.ExfilOpen(cp, ExfilType.Hot, 900, false, 3)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Hot, 360, true, 3)
                && RaidMaps.ExfilOpen(klown, ExfilType.Hot, 900, false, 3)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Standard, 360, false, 3)
                && !RaidMaps.ExfilOpen(klown, ExfilType.Quiet, 360, false, 3)
                && RaidMaps.ExfilOpen(depot, ExfilType.Standard, 200, false, 3));

            Check("trait lines name each trait and variant",
                RaidMaps.TraitLine(depot, 0) == "" && RaidMaps.TraitLine(RaidMaps.RaidersBase, 0).Contains("Fortified")
                && RaidMaps.TraitLine(cp, 0).Contains("Crowded") && RaidMaps.TraitLine(RaidMaps.MadScientistLab, 0).Contains("Rare parts")
                && RaidMaps.TraitLine(gob, 0).Contains("Low risk") && RaidMaps.TraitLine(RaidMaps.Dungeon, 0).Contains("Boss")
                && RaidMaps.TraitLine(klown, 0).Contains("Twist") && RaidMaps.TraitLine(depot, 1).Contains("Variant 1")
                && RaidMaps.TraitLine(depot, 2).Contains("Variant 2") && RaidMaps.TraitLine(depot, 3).Contains("Variant 3"));
        }

        // ----- Enemy stats (Raid.md section 1.7) -----

        static void EnemyStatChecks()
        {
            EnemyDef raider = RaidRules.Enemy(EnemyKind.Raider);
            EnemyDef goblin = RaidRules.Enemy(EnemyKind.Goblin);
            EnemyDef klown = RaidRules.Enemy(EnemyKind.Klown);
            EnemyDef creature = RaidRules.Enemy(EnemyKind.Creature);
            EnemyDef turret = RaidRules.Enemy(EnemyKind.Turret);
            EnemyDef boss = RaidRules.Enemy(EnemyKind.Boss);
            Check("enemy stats: raider 60 HP 3 m/s 10/s at 2 m",
                raider.health == 60 && Near(raider.speed, 3) && Near(raider.damagePerSecond, 10) && Near(raider.range, 2));
            Check("enemy stats: goblin 60 HP 3 m/s 10/s at 2 m",
                goblin.health == 60 && Near(goblin.speed, 3) && Near(goblin.damagePerSecond, 10) && Near(goblin.range, 2));
            Check("enemy stats: klown 60 HP 4 m/s 10/s at 2 m",
                klown.health == 60 && Near(klown.speed, 4) && Near(klown.damagePerSecond, 10) && Near(klown.range, 2));
            Check("enemy stats: creature 90 HP 4 m/s 10/s at 2 m",
                creature.health == 90 && Near(creature.speed, 4) && Near(creature.damagePerSecond, 10) && Near(creature.range, 2));
            Check("enemy stats: turret 40 HP 20 m 10 every 0.8 s 90 deg/s",
                turret.health == 40 && Near(turret.range, 20) && Near(turret.attackDamage, 10)
                && Near(turret.intervalSeconds, 0.8) && Near(turret.turnDegreesPerSecond, 90));
            Check("enemy stats: boss 500 HP 4 m/s 20 every 1.5 s at 3 m",
                boss.health == 500 && Near(boss.speed, 4) && Near(boss.attackDamage, 20)
                && Near(boss.intervalSeconds, 1.5) && Near(boss.range, 3));
        }

        static void SpawnChecks()
        {
            for (int i = 0; i < RaidMaps.All.Length; i++)
            {
                RaidMapDef map = RaidMaps.All[i];
                List<RaidSpawn> spawns = RaidMaps.EnemySpawns(map);
                int r = 0, g = 0, k = 0, c = 0, t = 0;
                bool inBounds = true;
                for (int s = 0; s < spawns.Count; s++)
                {
                    switch (spawns[s].kind)
                    {
                        case EnemyKind.Raider: r++; break;
                        case EnemyKind.Goblin: g++; break;
                        case EnemyKind.Klown: k++; break;
                        case EnemyKind.Creature: c++; break;
                        case EnemyKind.Turret: t++; break;
                    }
                    if (Math.Abs(spawns[s].x) > map.floorWidth * 0.5 - 1 || Math.Abs(spawns[s].z) > map.floorDepth * 0.5 - 1) inBounds = false;
                }
                Check("spawns " + map.name + ": kinds match the table, boss is not fixed",
                    r == map.raiders && g == map.goblins && k == map.klowns && c == map.creatures
                    && t == map.turrets && spawns.Count == map.EnemyCount - map.bosses && inBounds);
            }
        }

        // ----- Personal weapons and ammo state (section 7.5) -----

        static void WeaponChecks()
        {
            Check("weapons: 8 personal weapons", PersonalWeapons.All.Length == 8);
            Check("weapons: pistol 20 dmg 2/s 30 m 12",
                PersonalWeapons.Pistol.damage == 20 && Near(PersonalWeapons.Pistol.rate, 2)
                && Near(PersonalWeapons.Pistol.range, 30) && PersonalWeapons.Pistol.magazine == 12);
            Check("weapons: shotgun 8 x 5 at 0.9/s 12 m 6",
                PersonalWeapons.Shotgun.damage == 8 && PersonalWeapons.Shotgun.pellets == 5
                && Near(PersonalWeapons.Shotgun.rate, 0.9) && Near(PersonalWeapons.Shotgun.range, 12)
                && PersonalWeapons.Shotgun.magazine == 6);
            Check("weapons: rail rifle 120 dmg 0.35/s 80 m charge 1.0 s",
                PersonalWeapons.RailRifle.damage == 120 && Near(PersonalWeapons.RailRifle.rate, 0.35)
                && Near(PersonalWeapons.RailRifle.range, 80) && Near(PersonalWeapons.RailRifle.chargeSeconds, 1.0));
            Check("weapons: siege hammer melee 180 dmg 3 m no ammo",
                PersonalWeapons.SiegeHammer.melee && PersonalWeapons.SiegeHammer.damage == 180
                && Near(PersonalWeapons.SiegeHammer.range, 3) && PersonalWeapons.SiegeHammer.magazine == 0);
            Check("weapons: damage per shot, range and pellet cap",
                Near(PersonalWeapons.DamagePerShot(PersonalWeapons.Shotgun), 40)
                && Near(PersonalWeapons.HitDamage(PersonalWeapons.Shotgun, 5, 5), 40)
                && Near(PersonalWeapons.HitDamage(PersonalWeapons.Shotgun, 20, 5), 0)
                && Near(PersonalWeapons.HitDamage(PersonalWeapons.Pistol, 10, 3), 20));
            Check("weapons: junkyard pistol 20 dmg 2/s 30 m unlimited",
                PersonalWeapons.JunkyardPistol.unlimitedAmmo && PersonalWeapons.JunkyardPistol.damage == 20
                && Near(PersonalWeapons.JunkyardPistol.rate, 2) && Near(PersonalWeapons.JunkyardPistol.range, 30));

            var st = new PersonalWeaponState(PersonalWeapons.Pistol);
            Check("weapon state: pistol 12 in mag, 3 reserve mags",
                st.magazine == 12 && st.reserveMags == 3 && st.ReserveRounds == 36);
            Check("weapon state: rate limit 2 shots per second",
                st.TryFire() && !st.TryFire() && st.magazine == 11);
            st.Tick(0.5);
            Check("weapon state: fires again after 0.5 s", st.TryFire() && st.magazine == 10);

            var empty = new PersonalWeaponState(PersonalWeapons.Pistol);
            for (int i = 0; i < 12; i++) { empty.Tick(1); empty.TryFire(); }
            Check("weapon state: empty mag blocks fire", empty.magazine == 0 && !empty.CanFire && !empty.TryFire());
            Check("weapon state: reload starts, takes 1.5 s, uses one reserve mag",
                empty.StartReload() && empty.reloading && !empty.CanFire);
            empty.Tick(1.4);
            Check("weapon state: still reloading at 1.4 s", empty.reloading && empty.magazine == 0);
            empty.Tick(0.1);
            Check("weapon state: reload done at 1.5 s, mag 12, reserve 2",
                !empty.reloading && empty.magazine == 12 && empty.reserveMags == 2);

            var low = new PersonalWeaponState(PersonalWeapons.Pistol);
            low.magazine = 3;
            low.reserveMags = 0;
            Check("weapon state: no reserve mag -> no reload", !low.StartReload());

            var ammo = new PersonalWeaponState(PersonalWeapons.Pistol);
            ammo.AddAmmo();
            Check("weapon state: Ammo C adds 2 reserve mags", ammo.reserveMags == 5);

            var smg = new PersonalWeaponState(PersonalWeapons.Smg);
            for (int i = 0; i < 8; i++) { smg.Tick(1); smg.TryFire(); }
            Check("weapon state: SMG 8 shots per second, mag 30", smg.magazine == 22);

            var hammer = new PersonalWeaponState(PersonalWeapons.SiegeHammer);
            Check("weapon state: melee hammer fires unlimited swings",
                hammer.CanFire && hammer.TryFire() && hammer.magazine == 0 && hammer.reserveMags == 0);

            var junk = new PersonalWeaponState(PersonalWeapons.JunkyardPistol);
            for (int i = 0; i < 50; i++) { junk.Tick(1); junk.TryFire(); }
            junk.Tick(1);
            Check("weapon state: junkyard pistol never runs out", junk.CanFire && junk.TryFire() && !junk.StartReload());
        }

        // ----- Enemy alert rule, timers and movement -----

        static void AiRuleChecks()
        {
            EnemyDef raider = RaidRules.Enemy(EnemyKind.Raider);
            EnemyDef turret = RaidRules.Enemy(EnemyKind.Turret);
            EnemyDef klown = RaidRules.Enemy(EnemyKind.Klown);
            EnemyDef boss = RaidRules.Enemy(EnemyKind.Boss);

            Check("ai: raider sees at 25 m with line of sight, not at 26 m",
                RaidAiRules.Alerted(raider, 25, true, false) && !RaidAiRules.Alerted(raider, 26, true, false)
                && !RaidAiRules.Alerted(raider, 10, false, false));
            Check("ai: raider hears a shot within 25 m, not at 30 m",
                RaidAiRules.Alerted(raider, 20, false, true) && !RaidAiRules.Alerted(raider, 30, false, true)
                && RaidAiRules.HearsShot(raider, 25) && !RaidAiRules.HearsShot(raider, 25.1));
            Check("ai: turret uses 20 m line of sight only, no hearing",
                RaidAiRules.Alerted(turret, 19, true, false) && !RaidAiRules.Alerted(turret, 19, false, true)
                && !RaidAiRules.Alerted(turret, 21, true, true) && !RaidAiRules.HearsShot(turret, 5));
            Check("ai: klown and boss chase from raid start",
                RaidAiRules.Alerted(klown, 200, false, false) && RaidAiRules.Alerted(boss, 200, false, false)
                && RaidAiRules.ChasesFromStart(EnemyKind.Klown) && RaidAiRules.ChasesFromStart(EnemyKind.Boss)
                && !RaidAiRules.ChasesFromStart(EnemyKind.Raider));

            Check("ai: contact damage 10 per second inside 2 m",
                Near(RaidAiRules.ContactDamage(raider, 2, 0.1), 1.0)
                && Near(RaidAiRules.ContactDamage(raider, 3, 0.1), 0)
                && Near(RaidAiRules.ContactDamage(klown, 1.5, 2.0), 20));

            double cd = 0;
            Check("ai: turret fires 10 damage every 0.8 s inside 20 m with LOS",
                Near(RaidAiRules.TurretTick(turret, 10, true, ref cd, 0.1), 10)
                && Near(cd, 0.8)
                && Near(RaidAiRules.TurretTick(turret, 10, true, ref cd, 0.4), 0)
                && Near(RaidAiRules.TurretTick(turret, 10, true, ref cd, 0.4), 10)
                && Near(RaidAiRules.TurretTick(turret, 10, false, ref cd, 1.0), 0)
                && Near(RaidAiRules.TurretTick(turret, 25, true, ref cd, 1.0), 0));

            double bcd = 0;
            Check("ai: boss hits 20 every 1.5 s inside 3 m",
                Near(RaidAiRules.BossTick(boss, 3, ref bcd, 1.0), 20)
                && Near(RaidAiRules.BossTick(boss, 3, ref bcd, 1.0), 0)
                && Near(RaidAiRules.BossTick(boss, 3, ref bcd, 0.5), 20)
                && Near(RaidAiRules.BossTick(boss, 4, ref bcd, 2.0), 0));

            double x = 0, z = 0;
            RaidAiRules.StepToward(ref x, ref z, 30, 0, 3, 1.7, 1.0);
            Check("ai: raider closes 3 m in 1 s and stops at attack range",
                Near(x, 3) && Near(z, 0));
            RaidAiRules.StepToward(ref x, ref z, 30, 0, 3, 1.7, 10.0);
            Check("ai: approach stops at stop distance", Near(x, 28.3));
        }
    }
}

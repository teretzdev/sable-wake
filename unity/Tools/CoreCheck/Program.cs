// Checks the C# core port against the TypeScript fixture (fixtures/ts-fixture.json)
// and runs rule scenarios for the raid slice, camp and town data.
// Run: dotnet run --project unity/Tools/CoreCheck

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Breachline.Core;

namespace Breachline.CoreCheck
{
    public static class Program
    {
        private static int _pass;
        private static readonly List<string> Fails = new List<string>();

        public static int Main()
        {
            var fixturePath = Path.Combine(AppContext.BaseDirectory, "fixtures", "ts-fixture.json");
            if (!File.Exists(fixturePath))
            {
                Console.Error.WriteLine("Missing fixture: " + fixturePath);
                return 2;
            }
            var fixture = MiniJson.ParseObject(File.ReadAllText(fixturePath));

            CompareGroup("raid", fixture.GetObj("raid"), ActualRaid());
            CompareGroup("world", fixture.GetObj("world"), ActualWorld());
            CompareGroup("clock", fixture.GetObj("clock"), ActualClock(fixture.GetObj("clock")));
            CompareGroup("jobs", fixture.GetObj("jobs"), ActualJobs());
            CompareGroup("camp", fixture.GetObj("camp"), ActualCamp(fixture.GetObj("camp")));
            CompareGroup("rules", fixture.GetObj("rules"), ActualRules(fixture.GetObj("rules")));
            CompareGroup("law", fixture.GetObj("law"), ActualLaw());
            // Clock gateStatus is compared directly (fixture carries the gates and times).
            CheckGateStatus(fixture.GetObj("clock"));

            ScenarioRaidTimer();
            ScenarioBags();
            ScenarioOldMechaAndCamp();
            ScenarioSpawnSafety();
            ScenarioOldBayGuard();
            ScenarioGoalsReachable();
            ScenarioCatchWarning();
            ScenarioCampBuild();
            ScenarioMiscRules();
            ScenarioTownAndShop();
            ScenarioTownLaw();
            ScenarioCameraAndWeather();

            Console.WriteLine();
            Console.WriteLine($"Passed: {_pass}  Failed: {Fails.Count}");
            foreach (var f in Fails) Console.WriteLine("FAIL: " + f);
            return Fails.Count == 0 ? 0 : 1;
        }

        // ----- actual data builders -----

        private static string KindKey(LootKind k) => RaidData.LootKey(k);
        private static string SizeKey(RaidAiSize s) => s == RaidAiSize.Big ? "big" : "small";
        private static string ModeKey(MoveMode m) => m == MoveMode.Foot ? "foot" : "mecha";
        private static string ZoneKey(RaidZoneId z) => z switch
        {
            RaidZoneId.Vent => "vent",
            RaidZoneId.Rooms => "rooms",
            RaidZoneId.Reactor => "reactor",
            RaidZoneId.OldBay => "oldbay",
            RaidZoneId.Hangars => "hangars",
            RaidZoneId.Yard => "yard",
            _ => "outer",
        };

        private static Dictionary<string, object> ActualRaid()
        {
            double[] samplePoints = { 0, 0, -3, 5, 26.1, -35, 26.1, -20, -29, 27.5, -19, 28.5, 27, 23, 29, -22, 0, 36, 16, -50, 34, 48, 38, 0, 37.2, 0, 16, 36, -38, -6, -50, -46, 45, 45, 18.5, -22, 16, 23, -32, 27, -22, 28, 20, -10, -30, -30, 10, -40, 26, -44 };
            var blocked = new List<object>();
            for (int i = 0; i < samplePoints.Length; i += 2)
            {
                double x = samplePoints[i], z = samplePoints[i + 1];
                foreach (double r in new[] { 0.45, 1.5 })
                    foreach (var mode in new[] { MoveMode.Foot, MoveMode.Mecha })
                        blocked.Add(new List<object> { x, z, r, ModeKey(mode), RaidData.RaidBlocked(x, z, r, mode) });
            }
            var zones = new List<object>();
            for (int i = 0; i < samplePoints.Length; i += 2)
                zones.Add(new List<object> { samplePoints[i], samplePoints[i + 1], ZoneKey(RaidData.RaidZoneAt(samplePoints[i], samplePoints[i + 1])) });

            var loot = new List<object>();
            foreach (var l in RaidData.Loot) loot.Add(new List<object> { l.Id, KindKey(l.Kind), l.X, l.Z });
            var counts = new Dictionary<string, object> { { "common", 0.0 }, { "rare", 0.0 }, { "heavy", 0.0 }, { "fuel", 0.0 } };
            foreach (var l in RaidData.Loot) counts[KindKey(l.Kind)] = (double)counts[KindKey(l.Kind)] + 1;
            var ai = new List<object>();
            foreach (var a in RaidData.AiSpawns) ai.Add(new List<object> { a.Id, SizeKey(a.Size), a.X, a.Z, (double)a.Route.Length });
            double[][] camSamples =
            {
                new double[] { 40, 30, 0.8 }, new double[] { 40, 30, 2 }, new double[] { 7, 28, 1.5 }, new double[] { 7, 28, 4 },
                new double[] { 10, 36, 2 }, new double[] { 10, 36, 6 }, new double[] { 52, 52, 2 }, new double[] { 52, 52, 9 },
                new double[] { 29, -22, 2 }, new double[] { 29, -22, 4 }, new double[] { 26.1, -40, 1 }, new double[] { 0, 0, 1.5 },
            };
            var camBlocked = new List<object>();
            foreach (var s in camSamples)
                camBlocked.Add(new List<object> { s[0], s[1], s[2], RaidData.RaidCameraBlocked(s[0], s[1], s[2]) });

            return new Dictionary<string, object>
            {
                { "lootCount", (double)RaidData.Loot.Length },
                { "lootCounts", counts },
                { "loot", loot },
                { "blockerCount", (double)RaidData.Blockers.Length },
                { "wallCount", (double)RaidData.Walls.Length },
                { "coverCount", (double)RaidData.Cover.Length },
                { "aiCount", (double)RaidData.AiSpawns.Length },
                { "blocked", blocked },
                { "camBlocked", camBlocked },
                { "zones", zones },
                { "aiSpawns", ai },
            };
        }

        private static double R4(double v) => Math.Round(v * 10000) / 10000;

        private static Dictionary<string, object> ActualWorld()
        {
            double[][] canStandSamples =
            {
                new double[] { 0, 0 }, new double[] { 0, 5 }, new double[] { 0, 9 }, new double[] { 0, 11 }, new double[] { -2.5, 7.5 },
                new double[] { -30, -30 }, new double[] { 30, 30 }, new double[] { -53.5, 31.4 }, new double[] { -49.5, -18 },
                new double[] { 20, -20 }, new double[] { WorldData.Wx(786), WorldData.Wz(594) }, new double[] { 45, -45 }, new double[] { -45, 45 },
                new double[] { 50, 30 }, new double[] { 4.1, 27 },
            };
            var cs = new List<object>();
            foreach (var s in canStandSamples) cs.Add(new List<object> { s[0], s[1], WorldData.CanStand(s[0], s[1]) });
            double bSum = 0, tSum = 0;
            foreach (var b in WorldData.Buildings) bSum += b.X + b.Z + b.W + b.D + b.H;
            foreach (var t in WorldData.Trees) tSum += t.X + t.Z + t.S;
            var b0 = WorldData.Buildings[0];
            return new Dictionary<string, object>
            {
                { "buildingCount", (double)WorldData.Buildings.Length },
                { "buildingSum", R4(bSum) },
                { "firstBuilding", new List<object> { R4(b0.X), R4(b0.Z), R4(b0.W), R4(b0.H) } },
                { "treeCount", (double)WorldData.Trees.Length },
                { "treeSum", R4(tSum) },
                { "canStandSamples", cs },
            };
        }

        private static Dictionary<string, object> ActualClock(Dictionary<string, object> expected)
        {
            // Mirror the input lists from the fixture so the port is checked on the same values.
            double[] mmssIn = expected.GetArr("mmss").Select(v => J.Num(v)).ToArray();
            // The fixture stores mmss as outputs; recover inputs by index.
            double[] mmssInputs = { 0, 0.5, 1, 1.75, 4.75, 1.75, 0.016, 299.983 };
            double[] dayInputs = { 0, 12.5, 35.99, 36, 71.5 };
            double[] darkInputs = { 0, 35.99, 36, 50 };
            double[] stormInputs = { 0, 30, 39, 70 };
            var stormAt = new List<object>();
            foreach (var zn in new[] { Zone.Modern, Zone.Scifi, Zone.Fantasy })
                foreach (double e in new[] { 0, 33.99, 34, 35, 39.99, 40, 45.99, 46, 51.99, 52, 70 })
                    stormAt.Add(new List<object> { zn == Zone.Modern ? "modern" : zn == Zone.Scifi ? "scifi" : "fantasy", e, Clock.StormWindowAt(zn, e) });
            return new Dictionary<string, object>
            {
                { "mmss", mmssInputs.Select(m => (object)Clock.FormatMMSS(m)).ToList() },
                { "dayClock", dayInputs.Select(m => (object)Clock.FormatDayClock(m)).ToList() },
                { "dark", darkInputs.Select(m => (object)Clock.IsDark(m)).ToList() },
                { "nextStorm", stormInputs.Select(m => (object)Clock.NextStormWindow(m)).ToList() },
                { "stormAt", stormAt },
            };
        }

        private static Dictionary<string, object> ActualJobs()
        {
            return new Dictionary<string, object>
            {
                { "rank", new[] { 0, 2, 3, 7, 8 }.Select(n => (object)(double)JobsData.RankForJobs(n)).ToList() },
                { "modernDay1", JobsData.GetJobs(Zone.Modern, 1).Select(j => (object)new List<object> { j.Id, j.GateId, (double)j.Reward }).ToList() },
                { "modernDay2", JobsData.GetJobs(Zone.Modern, 2).Select(j => (object)j.Id).ToList() },
            };
        }

        private static Dictionary<string, object> ActualCamp(Dictionary<string, object> expected)
        {
            return new Dictionary<string, object>
            {
                { "canBuildFresh", Camp.CampCanBuild(Camp.CreateCampState()) },
                { "crewMax", (double)Camp.CampCrewMax() },
            };
        }

        private static Dictionary<string, object> ActualLaw()
        {
            return new Dictionary<string, object>
            {
                { "max", (double)Heat.HeatMax },
                { "chaseAt", (double)Heat.HeatChaseAt },
                { "warrantAt", (double)Heat.HeatWarrantAt },
                { "warrantGameHours", (double)Heat.WarrantGameHours },
                { "warrantMinutes", Heat.WarrantMinutes },
                { "coolMinutes", Heat.HeatCoolMinutes },
                { "stealKey", (double)Heat.HeatStealKey },
                { "unstableCross", (double)Heat.HeatUnstableCross },
                { "timedCross", (double)Heat.HeatTimedCross },
                { "handoff", (double)Heat.HeatHandoff },
                { "catchRadius", Heat.GuardCatchRadius },
                { "safeRadius", Heat.ShopSafeRadius },
                { "speed", Heat.GuardSpeed },
                { "patrolSpeed", Heat.GuardPatrolSpeed },
                { "linger", Heat.GuardLingerSeconds },
                { "fineRate", Heat.HeatFineRate },
                { "downedSeconds", Clock.DownedSeconds },
                { "maxHealth", Clock.MaxHealth },
                { "hazardDps", Clock.HazardDps },
                { "hazardRadius", Clock.HazardRadius },
                { "fallLoss", Clock.FallCurrencyLoss },
                { "nav", NavSamples() },
            };
        }

        // Guard paths: [fromX, fromZ, toX, toZ, path points]. Same samples as scripts/export-unity-core-fixture.mjs.
        private static List<object> NavSamples()
        {
            var shop = WorldData.LandmarkPos["shop"];
            double[][] samples =
            {
                new double[] { 2.42, 15.19, -0.2, -8.6 },
                new double[] { 2.5, 13, 2.5, 22 },
                new double[] { -30, -30, 30, 30 },
                new double[] { 0, 5, shop.X, shop.Z + 3 },
                new double[] { -45, 0, 45, 0 },
                new double[] { 10, 30, 10, 30 },
            };
            var list = new List<object>();
            foreach (var s in samples)
            {
                var path = new List<object>();
                foreach (var p in TownNav.FindPath(s[0], s[1], s[2], s[3])) path.Add(new List<object> { p.X, p.Z });
                list.Add(new List<object> { s[0], s[1], s[2], s[3], path });
            }
            return list;
        }

        private static List<object> ActionTuple(RaidAction a)
            => a == null ? null : new List<object> { KindText(a.Kind), a.Key, a.Label, a.Seconds, a.Blocked };

        private static string KindText(RaidActionKind k) => k switch
        {
            RaidActionKind.Pickup => "pickup",
            RaidActionKind.StartOld => "startOld",
            RaidActionKind.BoardOld => "boardOld",
            RaidActionKind.BoardParked => "boardParked",
            RaidActionKind.Leave => "leave",
            RaidActionKind.SmallExit => "smallExit",
            _ => "heavyExit",
        };

        private static Dictionary<string, object> ActualRules(Dictionary<string, object> expected)
        {
            double[] times = { 0, 119.9, 120, 239.9, 240, 299.9 };
            var heavy = new List<object>();
            foreach (double t in times)
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                rs.Time = t;
                var st = RaidRules.HeavyExitStateOf(rs);
                heavy.Add(new List<object> { t, st == HeavyExitState.Closed ? "closed" : st == HeavyExitState.Open ? "open" : "storm", RaidRules.RaidPhaseLabel(rs) });
            }
            var common = RaidData.Loot.First(l => l.Kind == LootKind.Common);
            var fuel = RaidData.Loot.First(l => l.Kind == LootKind.Fuel);
            var rsFoot = RaidRules.CreateRaidState(MoveMode.Foot);
            var rsMecha = RaidRules.CreateRaidState(MoveMode.Mecha);
            return new Dictionary<string, object>
            {
                { "heavyExit", heavy },
                { "actionLootFoot", ActionTuple(RaidRules.RaidActionAt(rsFoot, common.X, common.Z)) },
                { "actionFuelFoot", ActionTuple(RaidRules.RaidActionAt(rsFoot, fuel.X, fuel.Z)) },
                { "actionHeavyClosed", ActionTuple(RaidRules.RaidActionAt(rsMecha, 0, 50)) },
                { "actionOldStart", ActionTuple(RaidRules.RaidActionAt(rsFoot, 29, -22)) },
            };
        }

        private static void CheckGateStatus(Dictionary<string, object> clockExpected)
        {
            var gates = clockExpected.GetArr("gateStatus");
            foreach (var go in gates)
            {
                var g = J.Obj(go);
                string id = g.GetStr("id");
                GateDef gate = TownData.GateById(id);
                var ats = g.GetArr("at");
                double[] times = { 0, 0.5, 1.4, 5.9, 6, 12, 19.5, 24 };
                for (int i = 0; i < ats.Count && i < times.Length; i++)
                {
                    var exp = J.Arr(ats[i]);
                    var st = Clock.GateStatusOf(gate, times[i]);
                    var act = new List<object> { st.Open, R4(st.Remaining), R4(st.NextIn) };
                    if (!DeepEqual(exp, act, out string msg))
                    {
                        Fails.Add($"clock.gateStatus[{id}]@{times[i]}: {msg}");
                    }
                    else _pass++;
                }
            }
        }

        private static void CompareGroup(string name, Dictionary<string, object> expected, Dictionary<string, object> actual)
        {
            foreach (var kv in expected)
            {
                if (name == "clock" && kv.Key == "gateStatus") continue; // checked by CheckGateStatus
                if (!actual.TryGetValue(kv.Key, out var act))
                {
                    Fails.Add(name + "." + kv.Key + ": missing in C#");
                    continue;
                }
                if (DeepEqual(kv.Value, act, out string msg)) _pass++;
                else Fails.Add(name + "." + kv.Key + ": " + msg);
            }
        }

        private static bool DeepEqual(object a, object b, out string msg)
        {
            msg = "";
            if (a == null || b == null)
            {
                if (a == null && b == null) return true;
                msg = $"null mismatch ({a ?? "null"} vs {b ?? "null"})";
                return false;
            }
            if (a is double da && b is double db)
            {
                if (Math.Abs(da - db) <= 1e-5) return true;
                msg = $"number {da} vs {db}";
                return false;
            }
            if (a is string sa && b is string sb)
            {
                if (sa == sb) return true;
                msg = $"string '{sa}' vs '{sb}'";
                return false;
            }
            if (a is bool ba && b is bool bb)
            {
                if (ba == bb) return true;
                msg = $"bool {ba} vs {bb}";
                return false;
            }
            if (a is List<object> la && b is List<object> lb)
            {
                if (la.Count != lb.Count)
                {
                    msg = $"list length {la.Count} vs {lb.Count}";
                    return false;
                }
                for (int i = 0; i < la.Count; i++)
                    if (!DeepEqual(la[i], lb[i], out string m)) { msg = $"[{i}] {m}"; return false; }
                return true;
            }
            if (a is Dictionary<string, object> oa && b is Dictionary<string, object> ob)
            {
                if (oa.Count != ob.Count)
                {
                    msg = $"object keys {oa.Count} vs {ob.Count}";
                    return false;
                }
                foreach (var kv in oa)
                {
                    if (!ob.TryGetValue(kv.Key, out var bv)) { msg = $"missing key {kv.Key}"; return false; }
                    if (!DeepEqual(kv.Value, bv, out string m)) { msg = kv.Key + ": " + m; return false; }
                }
                return true;
            }
            msg = $"type mismatch ({a.GetType().Name} vs {b.GetType().Name})";
            return false;
        }

        private static void Expect(bool ok, string name)
        {
            if (ok) _pass++;
            else Fails.Add(name);
        }

        // ----- scenario checks -----

        private static void ScenarioRaidTimer()
        {
            var rs = RaidRules.CreateRaidState(MoveMode.Foot);
            rs.Time = 299.9;
            RaidRules.TickRaid(rs, 0.2);
            Expect(rs.Phase == RaidPhase.Lost && rs.LostReason == RaidLostReason.Timer && rs.Time == 300, "timer: lost at 300 s");
            Expect(RaidRules.RaidPhaseLabel(rs) == "LOST", "timer: phase label LOST");
            Expect(rs.Result != null && rs.Result.KeptSmall.Count == 0 && rs.Result.KeptHeavy.Count == 0, "timer: empty result");
        }

        private static void ScenarioBags()
        {
            var rs = RaidRules.CreateRaidState(MoveMode.Foot);
            var common = RaidData.Loot.First(l => l.Kind == LootKind.Common);
            var heavy = RaidData.Loot.First(l => l.Kind == LootKind.Heavy);
            var fuel = RaidData.Loot.First(l => l.Kind == LootKind.Fuel);
            Expect(!RaidRules.RaidTakeLoot(rs, heavy.Id), "bags: foot cannot pick heavy");
            Expect(RaidRules.RaidTakeLoot(rs, common.Id), "bags: foot picks common");
            Expect(rs.Taken.Contains(common.Id) && rs.Small.Count == 1, "bags: common in small bag");
            Expect(!RaidRules.RaidTakeLoot(rs, common.Id), "bags: loot taken once");
            // small bag cap 10
            foreach (var l in RaidData.Loot.Where(l => l.Kind == LootKind.Common || l.Kind == LootKind.Rare).Skip(1).Take(20))
                RaidRules.RaidTakeLoot(rs, l.Id);
            Expect(rs.Small.Count == RaidProps.BagSmallOnFoot, "bags: small bag cap 10");

            var rm = RaidRules.CreateRaidState(MoveMode.Mecha);
            var common2 = RaidData.Loot.First(l => l.Kind == LootKind.Common);
            Expect(!RaidRules.RaidTakeLoot(rm, common2.Id), "bags: mecha cannot pick small");
            Expect(RaidRules.RaidTakeLoot(rm, fuel.Id), "bags: mecha picks fuel");
            int heavyTaken = 1; // the fuel cell above
            foreach (var l in RaidData.Loot.Where(l => l.Kind == LootKind.Heavy || l.Kind == LootKind.Fuel))
                if (RaidRules.RaidTakeLoot(rm, l.Id)) heavyTaken++;
            Expect(rm.Heavy.Count == RaidProps.BagHeavyInMecha && heavyTaken == RaidProps.BagHeavyInMecha, "bags: heavy bag cap 4");
        }

        private static void ScenarioOldMechaAndCamp()
        {
            var rs = RaidRules.CreateRaidState(MoveMode.Foot, RaidGoalId.Old);
            rs.Ai.Clear(); // isolate rules as in the browser rule run
            Expect(RaidRules.RaidActionAt(rs, 29, -22).Kind == RaidActionKind.StartOld, "old: start action in old bay");
            Expect(RaidRules.RaidStartOld(rs) && rs.OldStarted, "old: starts");
            Expect(RaidRules.RaidActionAt(rs, 29, -22).Kind == RaidActionKind.BoardOld, "old: board action after start");
            Expect(RaidRules.RaidBoardOld(rs) && rs.Mode == MoveMode.Mecha && rs.MechaKind == MechaKind.Old, "old: board sets old mecha");
            RaidState rsClosed = RaidRules.CreateRaidState(MoveMode.Mecha, RaidGoalId.Old);
            Expect(RaidRules.HeavyExitStateOf(rsClosed) == HeavyExitState.Closed, "old: heavy exit closed at start");
            Expect(RaidRules.RaidActionAt(rsClosed, 0, 50).Blocked != null, "old: heavy exit blocked before 2:00");
            rsClosed.Time = 119;
            Expect(RaidRules.RaidActionAt(rsClosed, 0, 50).Blocked == "Heavy Exit opens in 00:01", "old: heavy exit opens in label");
            rsClosed.Time = 120;
            Expect(RaidRules.RaidActionAt(rsClosed, 0, 50).Blocked == null, "old: heavy exit open at 2:00");
            rsClosed.Time = 240;
            Expect(RaidRules.RaidActionAt(rsClosed, 0, 50).Blocked == "Heavy Exit is closed by the storm", "old: heavy exit closed by storm at 4:00");
            Expect(!RaidRules.RaidEscape(rsClosed, "small1"), "old: mecha cannot take small exit");

            rs.Time = 150;
            Expect(RaidRules.RaidLeaveMecha(rs, 10, 10, 0) && rs.Parked.Kind == ParkedMechaKind.Old && rs.Mode == MoveMode.Foot, "old: leave parks old mecha");
            Expect(RaidRules.RaidBoardParked(rs) && rs.MechaKind == MechaKind.Old, "old: re-board parked old mecha");
            Expect(RaidRules.RaidEscape(rs, "heavy"), "old: escape out heavy exit");
            Expect(rs.Result.Mecha == MechaKind.Old && RaidRules.RaidGoalState(rs).Done, "old: escape keeps old mecha and goal done");

            var camp = Camp.CreateCampState();
            camp.Mechas = 0;
            camp.Stash[LootKind.Common] = 2;
            var rep = Camp.CampCommitRaid(camp, rs);
            Expect(rep.Outcome == "escaped" && rep.OldMechasGained && camp.OldMechas == 1, "camp: old mecha gained");
            Expect(camp.Stash[LootKind.Common] == 2 && camp.Escapes == 1 && camp.Raids == 1, "camp: stash and counts");
            Expect(Camp.CampCanStart(camp, MoveMode.Mecha), "camp: old mecha usable for mecha loadout");

            var lost = RaidRules.CreateRaidState(MoveMode.Mecha);
            lost.Ai.Clear();
            lost.Phase = RaidPhase.Lost;
            lost.LostReason = RaidLostReason.Caught;
            lost.Result = new RaidResult();
            var camp2 = Camp.CreateCampState();
            var rep2 = Camp.CampCommitRaid(camp2, lost);
            Expect(rep2.Outcome == "lost" && rep2.LostMecha && camp2.Mechas == 0 && camp2.Escapes == 0, "camp: caught loses brought mecha");
            camp2.Loadout = MoveMode.Mecha;
            Camp.CampNormalizeLoadout(camp2);
            Expect(camp2.Loadout == MoveMode.Foot, "camp: loadout falls back to foot");
        }

        private static void ScenarioSpawnSafety()
        {
            // Idle at every spawn for 22 s: guards must not catch a resting player (fix batch 1).
            foreach (var sp in RaidData.SpawnsFoot)
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                var ctx = new RaidTickContext { X = sp.X, Z = sp.Z, Moving = false };
                for (int i = 0; i < 440 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                Expect(rs.Phase == RaidPhase.Active, $"spawn: foot ({sp.X},{sp.Z}) idle 22 s not caught");
            }
            foreach (var sp in RaidData.SpawnsMecha)
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Mecha);
                var ctx = new RaidTickContext { X = sp.X, Z = sp.Z, Moving = false };
                for (int i = 0; i < 440 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                Expect(rs.Phase == RaidPhase.Active, $"spawn: mecha ({sp.X},{sp.Z}) idle 22 s not caught");
            }
            // Old mecha start hold with guards on: 35 s standing at the old bay spot stays active (fix batch 1).
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                var ctx = new RaidTickContext { X = 29, Z = -22, Moving = false };
                for (int i = 0; i < 700 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                Expect(rs.Phase == RaidPhase.Active, "old bay: standing at old mecha 35 s with guards on not caught");
            }
        }

        private static void ScenarioOldBayGuard()
        {
            // The old mech bay has a guard again (ai-20, big) while the old mecha start stays possible.
            var guardDef = RaidData.AiSpawns.FirstOrDefault(a => a.Id == "ai-20");
            Expect(guardDef != null && guardDef.Zone == RaidZoneId.OldBay, "old bay: ai-20 is in the old mech bay");
            Expect(RaidData.AiSpawns.Any(a => a.Zone == RaidZoneId.OldBay), "old bay: has a guard");
            if (guardDef != null)
            {
                bool walkable = !RaidData.RaidBlocked(guardDef.X, guardDef.Z, RaidProps.AiBigRadius, MoveMode.Mecha);
                foreach (var p in guardDef.Route)
                    if (RaidData.RaidBlocked(p.X, p.Z, RaidProps.AiBigRadius, MoveMode.Mecha)) walkable = false;
                Expect(walkable, "old bay: guard route is clear for a big guard");
            }

            // Hold E at any stand spot around the old mecha for 32 s (30 s start + 2 s board): not caught.
            int spots = 0, fails = 0;
            for (int a = 0; a < 360; a += 15)
            {
                foreach (double rad in new[] { 2.0, 2.4, 2.8 })
                {
                    double ang = a * Math.PI / 180;
                    double px = RaidData.OldMechaX + Math.Cos(ang) * rad;
                    double pz = RaidData.OldMechaZ + Math.Sin(ang) * rad;
                    if (RaidData.RaidBlocked(px, pz, RaidProps.FootRadius, MoveMode.Foot)) continue;
                    spots++;
                    var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                    var ctx = new RaidTickContext { X = px, Z = pz, Moving = false };
                    for (int i = 0; i < 640 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                    if (rs.Phase != RaidPhase.Active) fails++;
                }
            }
            Expect(spots > 20 && fails == 0, $"old bay: old mecha start hold safe at all {spots} stand spots (caught at {fails})");

            // Start from the west side, board and drive out through the wide gate. The alarm noise reaches
            // the old bay guard, but the tank hides the old mecha until it leaves the bay.
            {
                double px = 26.6, pz = -22.0;
                var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                var ctx = new RaidTickContext { X = px, Z = pz, Moving = false };
                for (int i = 0; i < 600 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                bool started = RaidRules.RaidStartOld(rs);
                RaidRules.RaidEmitNoise(rs, px, pz, RaidNoiseKind.StartOld);
                var bayGuard = rs.Ai.FirstOrDefault(a => a.Id == "ai-20");
                bool heard = bayGuard != null && bayGuard.State == RaidAiState.Investigate;
                for (int i = 0; i < 40 && rs.Phase == RaidPhase.Active; i++) RaidRules.TickRaid(rs, 0.05, ctx);
                bool boarded = RaidRules.RaidBoardOld(rs);
                RaidData.SetOldMechaBlocker(false);
                bool guardWarned = false;
                for (int i = 0; i < 300 && rs.Phase == RaidPhase.Active && px > 17; i++)
                {
                    double nx = Math.Max(17, px - RaidProps.MechaSpeed * 0.05);
                    bool moved = false;
                    if (!RaidData.RaidBlocked(nx, pz, RaidProps.MechaRadius, MoveMode.Mecha)) { px = nx; moved = true; }
                    ctx = new RaidTickContext { X = px, Z = pz, Moving = moved };
                    RaidRules.TickRaid(rs, 0.05, ctx);
                    if (rs.CatchWarningId == "ai-20") guardWarned = true;
                }
                RaidData.SetOldMechaBlocker(true);
                Expect(started && boarded, "old bay: old mecha starts and boards with the old bay guard on");
                Expect(heard, "old bay: guard hears the old mecha alarm");
                Expect(rs.Phase == RaidPhase.Active && px <= 17.01 && !guardWarned,
                    $"old bay: old mecha leaves the bay before the guard catches it (px {px:0.0}, warned {guardWarned})");
            }

            // The old bay guard catches a player who walks into its sight.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot);
                rs.SpawnProtection = 0;
                var ctx = new RaidTickContext { X = 30, Z = -34, Moving = false };
                bool warned = false;
                for (int i = 0; i < 200 && rs.Phase == RaidPhase.Active; i++)
                {
                    RaidRules.TickRaid(rs, 0.05, ctx);
                    if (rs.CatchWarningId != null) warned = true;
                }
                Expect(warned && rs.Phase == RaidPhase.Lost && rs.LostReason == RaidLostReason.Caught, "old bay: guard catches an intruder in the bay");
            }
        }

        // Walks or drives a player along real routes with the same blockers, speeds, hold times and AI as the game.
        private sealed class RaidPilot
        {
            public readonly RaidState Rs;
            public double X, Z;
            public const double Dt = 0.05;
            public RaidPilot(RaidState rs, double x, double z) { Rs = rs; X = x; Z = z; }
            private double Radius => Rs.Mode == MoveMode.Foot ? RaidProps.FootRadius : RaidProps.MechaRadius;
            private double Speed => Rs.Mode == MoveMode.Foot ? RaidProps.FootSpeed : RaidProps.MechaSpeed;

            public void Tick(bool moving)
            {
                RaidRules.TickRaid(Rs, Dt, new RaidTickContext { X = X, Z = Z, Moving = moving });
            }

            public bool Go(double tx, double tz, double stop = 0.8, int maxSteps = 3000)
            {
                double[] offsets = { 0, 0.3, -0.3, 0.6, -0.6, 0.9, -0.9, 1.2, -1.2, 1.5, -1.5, 1.9, -1.9, 2.4, -2.4, Math.PI };
                for (int i = 0; i < maxSteps; i++)
                {
                    if (Rs.Phase != RaidPhase.Active) return false;
                    double dx = tx - X, dz = tz - Z;
                    double dist = Math.Sqrt(dx * dx + dz * dz);
                    if (dist <= stop) { Tick(false); return true; }
                    double stepLen = Math.Min(dist, Speed * Dt);
                    double baseA = Math.Atan2(dx, dz);
                    bool moved = false;
                    double bestD = dist, bx = X, bz = Z;
                    foreach (double off in offsets)
                    {
                        double a = baseA + off;
                        double nx = X + Math.Sin(a) * stepLen, nz = Z + Math.Cos(a) * stepLen;
                        if (RaidData.RaidBlocked(nx, nz, Radius, Rs.Mode)) continue;
                        double nd = Math.Sqrt((tx - nx) * (tx - nx) + (tz - nz) * (tz - nz));
                        if (nd < bestD - 1e-6) { bestD = nd; bx = nx; bz = nz; moved = true; }
                    }
                    if (moved) { X = bx; Z = bz; }
                    Tick(moved);
                    if (!moved) { Console.WriteLine($"pilot stuck at {X:0.0},{Z:0.0} -> {tx:0.0},{tz:0.0} mode {Rs.Mode} phase {Rs.Phase}"); return false; }
                }
                return false;
            }

            public bool Path(params double[] pts)
            {
                for (int i = 0; i + 1 < pts.Length; i += 2)
                    if (!Go(pts[i], pts[i + 1], 1.0)) return false;
                return true;
            }

            public bool WaitUntil(double t)
            {
                while (Rs.Phase == RaidPhase.Active && Rs.Time < t - 1e-9) Tick(false);
                return Rs.Phase == RaidPhase.Active;
            }

            // Hold E at the current point for the shown action, then do what the game does at the end of the hold.
            public bool Use(string what, RaidActionKind expect, string target = null)
            {
                var act = RaidRules.RaidActionAt(Rs, X, Z);
                if (act == null) { Console.WriteLine($"pilot {what}: no action at {X:0.0},{Z:0.0}"); return false; }
                if (act.Blocked != null) { Console.WriteLine($"pilot {what}: blocked {act.Kind} at {X:0.0},{Z:0.0}: {act.Blocked}"); return false; }
                if (act.Kind != expect || (target != null && act.TargetId != target))
                {
                    Console.WriteLine($"pilot {what}: got {act.Kind} {act.TargetId} at {X:0.0},{Z:0.0}, wanted {expect} {target}");
                    return false;
                }
                int n = (int)Math.Ceiling(act.Seconds / Dt - 1e-9);
                for (int i = 0; i < n && Rs.Phase == RaidPhase.Active; i++) Tick(false);
                if (Rs.Phase != RaidPhase.Active) { Console.WriteLine($"pilot {what}: raid ended ({Rs.Phase}, {Rs.LostReason}) at {Rs.Time:0.0} s"); return false; }
                switch (act.Kind)
                {
                    case RaidActionKind.Pickup:
                        if (!RaidRules.RaidTakeLoot(Rs, act.TargetId)) { Console.WriteLine($"pilot {what}: take {act.TargetId} failed"); return false; }
                        break;
                    case RaidActionKind.StartOld:
                        if (!RaidRules.RaidStartOld(Rs)) return false;
                        RaidRules.RaidEmitNoise(Rs, X, Z, RaidNoiseKind.StartOld);
                        break;
                    case RaidActionKind.BoardOld:
                        if (!RaidRules.RaidBoardOld(Rs)) return false;
                        RaidData.SetOldMechaBlocker(false);
                        break;
                    case RaidActionKind.BoardParked:
                        if (!RaidRules.RaidBoardParked(Rs)) return false;
                        RaidData.SetOldMechaBlocker(false);
                        break;
                    case RaidActionKind.Leave:
                        if (!RaidRules.RaidLeaveMecha(Rs, X, Z, 0)) return false;
                        RaidData.SetOldMechaBlocker(true);
                        break;
                    case RaidActionKind.SmallExit:
                    case RaidActionKind.HeavyExit:
                        if (!RaidRules.RaidEscape(Rs, act.Key)) { Console.WriteLine($"pilot {what}: escape {act.Key} failed"); return false; }
                        break;
                }
                return true;
            }
        }

        private sealed class RaidGoal
        {
            public bool Ok;
            public string Label;
            public RaidState Rs;
            public RaidPilot Pilot;
        }

        private static void ScenarioGoalsReachable()
        {
            // Every camp goal must be reachable with all 24 guards on. The pilot walks or drives real routes with
            // the same blockers, speeds, hold times and alarms as the game.
            foreach (var g in RunGoals())
            {
                var rs = g.Rs;
                bool escaped = rs.Phase == RaidPhase.Escaped;
                bool goal = RaidRules.RaidGoalState(rs).Done;
                bool mechaOk = g.Label != "old" || (rs.Result != null && rs.Result.Mecha == MechaKind.Old);
                Expect(g.Ok && escaped && goal && mechaOk,
                    $"goal {g.Label}: reached with guards on (ok {g.Ok}, escaped {escaped}, goal {goal}, t {rs.Time:0.0}, at {g.Pilot.X:0.0},{g.Pilot.Z:0.0})");
            }
            // Foot balance: a guard chasing a mecha is slower than the mecha can drive (3.2 m/s).
            Expect(RaidProps.AiSmallChaseSpeedMecha < RaidProps.MechaSpeed && RaidProps.AiBigChaseSpeedMecha < RaidProps.MechaSpeed,
                "balance: mecha chase speeds stay below mecha speed");
            Expect(RaidProps.AiSmallChaseSpeed < RaidProps.FootSpeed && RaidProps.AiBigChaseSpeed < RaidProps.FootSpeed,
                "balance: foot chase speeds stay below foot speed");
        }

        private static List<RaidGoal> RunGoals()
        {
            var list = new List<RaidGoal>();
            double fx = RaidData.SpawnsFoot[0].X, fz = RaidData.SpawnsFoot[0].Z;
            double mx = RaidData.SpawnsMecha[0].X, mz = RaidData.SpawnsMecha[0].Z;

            // 1. Extract with any loot (on foot): east path to a common part, call the east small exit.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot, RaidGoalId.Extract);
                var p = new RaidPilot(rs, fx, fz);
                bool ok = p.Path(40, -50, 41, -30, 41, -16, 41, -6, 44, 26, 44, 42)
                    && p.Go(38.78, 50.8, 0.6) && p.Use("common", RaidActionKind.Pickup, "common-10")
                    && p.Go(46, 52, 0.8) && p.Use("small exit", RaidActionKind.SmallExit, "small2");
                list.Add(new RaidGoal { Ok = ok, Label = "extract", Rs = rs, Pilot = p });
            }

            // 2. Find 2 rare parts (on foot): old bay through the vent, two rare parts, back out and east small exit.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot, RaidGoalId.Rare);
                var p = new RaidPilot(rs, fx, fz);
                bool ok = p.Path(26.1, -46, 26.1, -40, 26.1, -30)
                    && p.Go(24.43, -13.41, 0.6) && p.Use("rare 1", RaidActionKind.Pickup, "rare-08")
                    && p.Go(30.6, -16.74, 0.6) && p.Use("rare 2", RaidActionKind.Pickup, "rare-07")
                    && p.Path(26.1, -29, 26.1, -45, 40, -50, 41, -30, 41, -16, 41, -6, 44, 26, 44, 42)
                    && p.Go(46, 52, 0.8) && p.Use("small exit", RaidActionKind.SmallExit, "small2");
                list.Add(new RaidGoal { Ok = ok, Label = "rare", Rs = rs, Pilot = p });
            }

            // 3. Take 1 fuel cell (mecha): south gate, reactor room, fuel cell, heavy exit after 2:00.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Mecha, RaidGoalId.Fuel);
                var p = new RaidPilot(rs, mx, mz);
                bool ok = p.Path(22, 40, 10, 39.5, 0, 40, 0, 30, 10, 24, 16, 23, 22, 22)
                    && p.Go(27, 19, 1.2) && p.Go(32.05, 20.95, 2.2) && p.Use("fuel cell", RaidActionKind.Pickup, "fuel-01")
                    && p.Path(22, 22, 16, 23, 10, 24, 0, 30, 0, 40, 0, 50)
                    && p.WaitUntil(RaidProps.HeavyExitOpensAtSeconds + 0.1) && p.Use("heavy exit", RaidActionKind.HeavyExit, "heavy");
                list.Add(new RaidGoal { Ok = ok, Label = "fuel", Rs = rs, Pilot = p });
            }

            // 4. Haul 2 heavy items (mecha): two heavy reactor items, then the heavy exit after 2:00.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Mecha, RaidGoalId.Heavy);
                var p = new RaidPilot(rs, mx, mz);
                bool ok = p.Path(22, 40, 10, 39.5, 0, 40, 0, 30, 10, 24, 16, 23, 21, 20)
                    && p.Go(27.12, 16.48, 2.0) && p.Use("heavy part", RaidActionKind.Pickup, "heavy-08")
                    && p.Go(32.05, 20.95, 2.2) && p.Use("fuel cell", RaidActionKind.Pickup, "fuel-01")
                    && p.Path(27, 19, 22, 22, 16, 23, 10, 24, 0, 30, 0, 40, 0, 50)
                    && p.WaitUntil(RaidProps.HeavyExitOpensAtSeconds + 0.1) && p.Use("heavy exit", RaidActionKind.HeavyExit, "heavy");
                list.Add(new RaidGoal { Ok = ok, Label = "heavy", Rs = rs, Pilot = p });
            }

            // 5. Take the old mecha (foot start): vent to the old bay, start 30 s, board, drive to the heavy exit.
            {
                var rs = RaidRules.CreateRaidState(MoveMode.Foot, RaidGoalId.Old);
                var p = new RaidPilot(rs, fx, fz);
                bool ok;
                try
                {
                    ok = p.Path(26.1, -46, 26.1, -40, 26.1, -30)
                        && p.Go(30.8, -24.2, 0.5) && p.Use("start old mecha", RaidActionKind.StartOld)
                        && p.Use("board old mecha", RaidActionKind.BoardOld)
                        && p.Path(20, -22, 10, -22, 0, -28, 0, -10, 0, 10, 0, 30, 0, 40, 0, 50)
                        && p.WaitUntil(RaidProps.HeavyExitOpensAtSeconds + 0.1) && p.Use("heavy exit", RaidActionKind.HeavyExit, "heavy");
                }
                finally { RaidData.SetOldMechaBlocker(true); }
                list.Add(new RaidGoal { Ok = ok, Label = "old", Rs = rs, Pilot = p });
            }
            return list;
        }

        private static void ScenarioCatchWarning()
        {
            var rs = RaidRules.CreateRaidState(MoveMode.Foot);
            rs.SpawnProtection = 0;
            // Put the player right next to a big guard in the open yard.
            var ctx = new RaidTickContext { X = -10, Z = 11.5, Moving = false };
            bool sawWarning = false;
            double warnTime = -1, lostTime = -1;
            for (int i = 0; i < 200 && rs.Phase == RaidPhase.Active; i++)
            {
                RaidRules.TickRaid(rs, 0.05, ctx);
                if (rs.CatchWarningId != null && !sawWarning) { sawWarning = true; warnTime = rs.Time; }
                if (rs.Phase == RaidPhase.Lost) { lostTime = rs.Time; break; }
            }
            Expect(sawWarning, "catch: warning shown before catch");
            Expect(rs.Phase == RaidPhase.Lost && rs.LostReason == RaidLostReason.Caught, "catch: caught after warning");
            Expect(sawWarning && rs.Phase == RaidPhase.Lost && (lostTime - warnTime) >= 1.45 && (lostTime - warnTime) <= 2.2,
                $"catch: warning lasts about 1.5 s (was {(lostTime - warnTime):0.00} s)");
        }

        private static void ScenarioCampBuild()
        {
            var camp = Camp.CreateCampState();
            Expect(!Camp.CampCanBuild(camp) && !Camp.CampBuildMecha(camp), "camp: cannot build without parts");
            camp.Stash[LootKind.Common] = 4;
            camp.Stash[LootKind.Rare] = 2;
            Expect(Camp.CampCanBuild(camp) && Camp.CampBuildMecha(camp), "camp: build with 4 common + 2 rare");
            Expect(camp.Mechas == 2 && camp.Stash[LootKind.Common] == 0 && camp.Stash[LootKind.Rare] == 0, "camp: build cost and result");
            var camp2 = Camp.CreateCampState();
            camp2.Loadout = MoveMode.Mecha;
            Expect(Camp.CampCanStart(camp2, MoveMode.Mecha), "camp: start mecha with 1 mecha");
            var parsed = Camp.ParseCampState(new Dictionary<string, object>
            {
                { "stash", new Dictionary<string, object> { { "common", 3.0 }, { "rare", 1.5 }, { "bad", 9.0 } } },
                { "mechas", 2.9 }, { "oldMechas", 1.0 }, { "raids", 4.0 }, { "escapes", 2.0 },
                { "goal", "old" }, { "loadout", "mecha" }, { "crawlerMode", "friend" },
            });
            Expect(parsed != null && parsed.Stash[LootKind.Common] == 3 && parsed.Stash[LootKind.Rare] == 1 && parsed.Mechas == 2 &&
                   parsed.Goal == RaidGoalId.Old && parsed.Loadout == MoveMode.Mecha && parsed.CrawlerMode == CrawlerMode.Friend,
                   "camp: parse good blob");
            Expect(Camp.ParseCampState("nope") == null && Camp.ParseCampState(null) == null, "camp: parse rejects bad blob");
        }

        private static void ScenarioMiscRules()
        {
            // Inventory
            var bag = new List<Stack>();
            for (int i = 0; i < 8; i++) Expect(Inventory.AddItem(bag, "item-" + i), "inventory: add slot " + i);
            Expect(!Inventory.AddItem(bag, "item-8"), "inventory: bag full at 8 slots");
            Expect(Inventory.AddItem(bag, "item-0") && Inventory.CountItem(bag, "item-0") == 2, "inventory: stack existing");
            Expect(Inventory.RemoveItem(bag, "item-0") && Inventory.CountItem(bag, "item-0") == 1, "inventory: remove one");
            Expect(!Inventory.RemoveItem(bag, "missing") && !Inventory.AddItem(bag, "copper-wire"), "inventory: full bag rejects new item");
            Expect(Inventory.RemoveItem(bag, "item-1") && Inventory.AddItem(bag, "copper-wire"), "inventory: add after free slot");

            // Heat
            Expect(Heat.HeatTitle(0) == "Calm" && Heat.HeatTitle(3) == "Wanted" && Heat.HeatTitle(5) == "Crackdown" && Heat.HeatTitle(9) == "Crackdown", "heat: titles");
            Expect(Heat.ClampHeat(-2) == 0 && Heat.ClampHeat(9) == 5, "heat: clamp");
            Expect(Heat.PatrolCount(true) == 1 && Heat.PatrolCount(false) == 2, "heat: patrol count");

            // Shop rules
            Expect(ShopRules.ZoneKeyGateFor(Zone.Modern).Id == "B02" && ShopRules.ZoneKeyGateFor(Zone.Scifi).Id == "B05" && ShopRules.ZoneKeyGateFor(Zone.Fantasy).Id == "B06", "shop: key gates");
            Expect(ShopsData.IsSmallItem("copper-wire") && !ShopsData.IsSmallItem("phase-band") && ShopsData.IsSmallItem("medkit"), "shop: small items");
            Expect(ShopsData.MoneyLabel(Zone.Modern, 10) == "$10" && ShopsData.MoneyLabel(Zone.Scifi, 10) == "10 chips", "shop: money labels");
            Expect(ShopsData.Items.Length == 24 && ShopsData.ItemById("keycard") != null && ShopsData.ItemById("nope") == null, "shop: items");

            // Lock
            var ls = new DialLockState();
            Expect(LockRules.SocketsFilled(ls) == 0 && !LockRules.SocketsLoaded(ls) && LockRules.KeysTurned(ls) == 0, "lock: fresh");
            foreach (var sock in LabData.LockSockets) ls.Sockets[sock.Zone] = true;
            ls.Keys[Zone.Modern] = true; ls.Keys[Zone.Scifi] = true; ls.Keys[Zone.Fantasy] = true;
            ls.LockCooldownUntil = 5; ls.Elapsed = 2;
            Expect(LockRules.SocketsFilled(ls) == 3 && LockRules.SocketsLoaded(ls) && LockRules.KeysTurned(ls) == 3 && LockRules.LockCooldownLeft(ls) == 3, "lock: filled and cooldown");

            // Capers
            var cp = new CaperProgress();
            Expect(CaperRules.CurrentCaper(cp).Id == "borrowed-thunder" && !CaperRules.CaperAllDone(cp), "capers: current");
            foreach (var j in CaperRules.CurrentCaper(cp).Jobs) cp.CaperJobs[j.Zone] = true;
            Expect(CaperRules.CaperAllDone(cp) && CaperRules.JobsDoneCount(cp) == 3, "capers: all done");
            Expect(CaperRules.NextCaperBlockReason(cp).Contains("Kestrel static voucher"), "capers: next block reason");
            cp.Voucher = true;
            Expect(CaperRules.NextCaperBlockReason(cp).Contains("copper wire"), "capers: needs wire");
            Inventory.AddItem(cp.Bag, "copper-wire");
            Expect(CaperRules.NextCaperBlockReason(cp).Contains("storm charge"), "capers: needs storm charge");
            cp.Jars = 1;
            Expect(CaperRules.NextCaperBlockReason(cp) == null, "capers: ready for next");

            // Vat
            var vp = new VatProgress();
            Expect(Vat.State(vp) == VatState.Idle, "vat: idle");
            vp.VatReadyAt = 12; vp.Elapsed = 5;
            Expect(Vat.State(vp) == VatState.Busy, "vat: busy");
            vp.Elapsed = 12;
            Expect(Vat.State(vp) == VatState.Ready, "vat: ready");
            vp.Colossus = true;
            Expect(Vat.State(vp) == VatState.Born, "vat: born");

            // Save
            Expect(Save.TryParseSave("{\"saveVersion\":1,\"savedAt\":\"2026-12-25T00:00:00Z\",\"state\":{\"a\":1}}", out var st, out _) && st != null, "save: v1 accepted");
            Expect(!Save.TryParseSave("{\"saveVersion\":2,\"state\":{}}", out _, out _) && !Save.TryParseSave("not json", out _, out _), "save: bad save rejected");

            // Lab walk rules
            Expect(!LabData.MapRoomWalkable(LabData.MapOrigin.X, LabData.MapOrigin.Z) && LabData.MapRoomWalkable(LabData.MapOrigin.X + 4, LabData.MapOrigin.Z), "lab: map room walk");
            Expect(LabData.TheatreWalkable(LabData.TheatreOrigin.X, LabData.TheatreOrigin.Z + 2), "lab: theatre walk");

            // Clock bug checks (planning/28 A)
            Expect(Clock.FormatMMSS(4.75) == "04:45" && Clock.FormatMMSS(1.75) == "01:45" && Clock.FormatMMSS(0) == "00:00", "clock: mm:ss labels");
            Expect(Clock.FormatDayClock(35.99) == "35:59", "clock: day clock");
            Expect(Math.Abs(WorldData.Spawn.X + 1.4) < 1e-9 && Math.Abs(WorldData.Spawn.Z + 9.8) < 1e-9, "world: spawn at Hinge front");
            Expect(TownData.Gates.Length == 9 && TownData.Districts.Length == 8 && ShopsData.Shops.Count == 3, "town: table sizes");
        }

        private static void ScenarioTownAndShop()
        {
            // Start state matches the web game (150 local money each, clock 30:00, bag empty).
            var s = new TownState();
            Expect(s.Zone == Zone.Modern && s.Currencies[Zone.Modern] == 150 && s.Currencies[Zone.Scifi] == 150 && s.Currencies[Zone.Fantasy] == 150,
                "town: start money 150 each");
            Expect(Math.Abs(s.Elapsed - 30) < 1e-9 && s.Day == 1 && s.Bag.Count == 0, "town: start clock and bag");

            // Stock: buy, rank lock, bag full.
            Expect(TownRules.BuyItem(s, "phase-watch") && s.Currencies[Zone.Modern] == 90 && Inventory.CountItem(s.Bag, "phase-watch") == 1, "shop: buy phase watch");
            Expect(!TownRules.BuyItem(s, "filter-mask") && s.Currencies[Zone.Modern] == 90, "shop: rank 3 ward locked at rank 1");
            Expect(!TownRules.BuyItem(s, "keycard") && s.Currencies[Zone.Modern] == 90, "shop: gate keys are not sold");
            // Fill all 8 bag slots, then check that a new item is refused but a stack still works.
            var full = new TownState();
            string[] ids = { "phase-band", "phase-watch", "medkit", "copper-wire", "keycard-copy", "filter-mask", "anchor-modern", "coolant-cell" };
            foreach (var id in ids) Inventory.AddItem(full.Bag, id);
            int beforeMoney = full.Currencies[Zone.Modern];
            Expect(!TownRules.BuyItem(full, "keycard") && full.Currencies[Zone.Modern] == beforeMoney, "shop: bad item does not charge");
            Expect(!Inventory.AddItem(full.Bag, "shield-cell") && full.Bag.Count == 8, "shop: new item refused at 8 slots");
            Expect(TownRules.BuyItem(full, "phase-watch") && Inventory.CountItem(full.Bag, "phase-watch") == 2 && full.Currencies[Zone.Modern] == 90, "shop: stack still fits in a full bag");

            // Key pickup, key gate, stabilizer, crossing and key cooldown (R11, R13, R15).
            var t = new TownState();
            Expect(!TownRules.TakeKey(t, "cipher"), "town: other layer key rejected");
            Expect(TownRules.TakeKey(t, "keycard") && t.KeysTaken.Contains("keycard") && Inventory.CountItem(t.Bag, "keycard") == 1, "town: take keycard");
            Expect(t.Heat[Zone.Modern] == 2, "town: key theft raises heat");
            GateDef b02 = TownData.GateById("B02");
            Expect(TownRules.HasGateKey(t, b02) && TownRules.CrossBlockReason(t, b02).Contains("stabilizer"), "gate: keyed gate needs stabilizer");
            t.Currencies[Zone.Modern] += 200;
            Expect(TownRules.BuyItem(t, "phase-band") && TownRules.CrossBlockReason(t, b02) == null, "gate: keyed gate ready with key and stabilizer");
            Zone? arrived = TownRules.CompleteCrossing(t, b02);
            Expect(arrived == Zone.Fantasy && t.Zone == Zone.Fantasy, "gate: B02 crosses Modern to Fantasy");
            Expect(TownRules.KeyCooldownLeft(t, b02) > 9.9 && TownRules.CrossBlockReason(t, b02).Contains("recharging"), "gate: key recharges 10 min after use");
            TownRules.Tick(t, 10.5);
            Expect(TownRules.KeyCooldownLeft(t, b02) == 0, "gate: key ready after recharge");

            // Timed gate, job completion and rank up.
            var j = new TownState();
            j.Elapsed = 36.2; // B01 opens at 36.0 for 1.5 min
            Inventory.AddItem(j.Bag, "phase-band");
            GateDef b01 = TownData.GateById("B01");
            Expect(TownRules.GateReadinessAt(j, b01).Open, "gate: B01 open in its window");
            var job = JobsData.GetJobs(Zone.Modern, 1)[0];
            Expect(job.GateId == "B01" && TownRules.TakeJob(j, job.Id) && j.ActiveJob[Zone.Modern] == job.Id, "job: take job");
            Expect(TownRules.CompleteCrossing(j, b01) == Zone.Scifi && j.Zone == Zone.Scifi, "gate: B01 crosses Modern to Sci-fi");
            Expect(j.JobsDone[Zone.Modern] == 1 && j.Currencies[Zone.Modern] == 150 + job.Reward + 0 && j.CompletedJobIds.Contains(job.Id) && string.IsNullOrEmpty(j.ActiveJob[Zone.Modern]),
                "job: crossing the job gate pays and clears it");
            var rankState = new TownState();
            rankState.JobsDone[Zone.Modern] = 3;
            Expect(TownRules.RankOf(rankState, Zone.Modern) == 2, "shop: 3 jobs reach rank 2");
            Expect(TownRules.BuyKeyHint(rankState) && rankState.KeyHintLevel[Zone.Modern] == 1 && rankState.Currencies[Zone.Modern] == 125, "shop: rank 2 key hint");
            Expect(TownRules.BuyGateHint(rankState) && rankState.GateHint[Zone.Modern].Length > 0 && rankState.Currencies[Zone.Modern] == 100, "shop: rank 2 gate hint");
            Expect(TownRules.TakeJob(rankState, JobsData.GetJobs(Zone.Modern, 1)[2].Id) && !TownRules.TakeJob(rankState, JobsData.GetJobs(Zone.Modern, 1)[1].Id), "job: one active job per shop");
            Expect(TownRules.DropJob(rankState) && string.IsNullOrEmpty(rankState.ActiveJob[Zone.Modern]), "job: drop job");

            // Rank 3 key recharge service.
            var r3 = new TownState();
            r3.JobsDone[Zone.Modern] = 8;
            r3.Currencies[Zone.Modern] = 150;
            r3.KeyReadyAt["keycard"] = r3.Elapsed + 5;
            Expect(TownRules.RankOf(r3, Zone.Modern) == 3 && TownRules.RechargeKeyNow(r3), "shop: rank 3 recharge key");
            Expect(r3.Currencies[Zone.Modern] == 50 && TownRules.KeyCooldownLeft(r3, b02) == 0, "shop: recharge costs 100 and clears cooldown");

            // Sell other-layer resource, exchange, cover, tonic, wait.
            var trade = new TownState();
            Expect(TownRules.BuyItem(trade, "copper-wire") && trade.Currencies[Zone.Modern] == 140, "shop: buy local resource for 10");
            trade.Zone = Zone.Fantasy;
            Expect(TownRules.SellResource(trade, "copper-wire") && trade.Currencies[Zone.Fantasy] == 170 && Inventory.CountItem(trade.Bag, "copper-wire") == 0, "shop: sell other-layer resource for 20");
            Expect(!TownRules.SellResource(trade, "phase-watch"), "shop: cannot sell non-resource");
            trade.Currencies[Zone.Modern] = 50;
            Expect(TownRules.Exchange(trade, Zone.Modern, Zone.Scifi) && trade.Currencies[Zone.Modern] == 0 && trade.Currencies[Zone.Scifi] == 195, "shop: exchange 50 for 45 (10% fee)");
            Expect(!TownRules.Exchange(trade, Zone.Modern, Zone.Scifi) && trade.Currencies[Zone.Modern] == 0, "shop: exchange needs 50");
            trade.Suspicion[Zone.Fantasy] = 2;
            trade.Currencies[Zone.Fantasy] = 100;
            Expect(TownRules.CharityDay(trade, true) && trade.Suspicion[Zone.Fantasy] == 1 && trade.Currencies[Zone.Fantasy] == 40, "shop: charity day with money lowers suspicion");
            trade.TonicRecipe = true;
            trade.TonicBottles = 3;
            trade.Currencies[Zone.Fantasy] = 50;
            Expect(TownRules.SellTonic(trade) && trade.TonicBottles == 2 && trade.TonicDoses == 1 && trade.Currencies[Zone.Fantasy] == 70, "shop: sell one tonic bottle for 20");
            Expect(TownRules.BrewTonic(trade) && trade.TonicBottles == 5 && trade.Currencies[Zone.Fantasy] == 40, "shop: brew 3 bottles for 30");
            Expect(TownRules.CharityDay(trade, false) && trade.TonicBottles == 2 && trade.Suspicion[Zone.Fantasy] == 0, "shop: charity day with 3 tonic bottles");
            var wait = new TownState();
            Expect(TownRules.WaitAtShop(wait, true) && Math.Abs(wait.Elapsed - 34) < 1e-9, "shop: wait to next storm window");
            Expect(TownRules.WaitAtShop(wait, false) && Math.Abs(wait.Elapsed - 36) < 1e-9, "shop: wait to next dusk");
            var day = new TownState();
            day.Elapsed = 71.5;
            Expect(TownRules.TakeJob(day, JobsData.GetJobs(Zone.Modern, 1)[0].Id), "day: take job before midnight");
            TownRules.Tick(day, 1.0);
            Expect(day.Day == 2 && string.IsNullOrEmpty(day.ActiveJob[Zone.Modern]), "day: new day turns the job board over");

            // Save round trip.
            var saveState = new TownState();
            TownRules.BuyItem(saveState, "phase-watch");
            TownRules.TakeKey(saveState, "keycard");
            TownRules.TakeJob(saveState, JobsData.GetJobs(Zone.Modern, 1)[1].Id);
            saveState.Suspicion[Zone.Scifi] = 3;
            saveState.TonicRecipe = true;
            saveState.TonicBottles = 2;
            string raw = "{\"saveVersion\":1,\"savedAt\":\"2026-12-27T00:00:00Z\",\"state\":" + saveState.ToStateJson() + "}";
            bool ok = Save.TryParseSave(raw, out var st, out _) && TownState.Parse(st) != null;
            var back = ok ? TownState.Parse(st) : null;
            Expect(ok && back.Zone == Zone.Modern && back.Currencies[Zone.Modern] == 90 && Inventory.CountItem(back.Bag, "phase-watch") == 1 &&
                   Inventory.CountItem(back.Bag, "keycard") == 1 && back.KeysTaken.Contains("keycard") && back.Heat[Zone.Modern] == 2 &&
                   back.ActiveJob[Zone.Modern] == JobsData.GetJobs(Zone.Modern, 1)[1].Id && back.Suspicion[Zone.Scifi] == 3 &&
                   back.TonicRecipe && back.TonicBottles == 2 && back.Day == 1, "town: save round trip");
            Expect(TownState.Parse("nope") == null && TownState.Parse(null) == null, "town: parse rejects bad blob");
        }

        // Town law with guards on: patrols, chases, warrant, hazard damage and the downed state.
        private static void ScenarioTownLaw()
        {
            var shop = WorldData.LandmarkPos["shop"];
            double shopDoorX = shop.X, shopDoorZ = shop.Z + TownLaw.ShopWakeZOffset;

            // R8: two patrol routes in all three zones; guards start at the first route point.
            var s = new TownState();
            foreach (var z in Zones.Order)
            {
                var units = TownLaw.GuardsFor(s, z);
                Expect(units.Length == 2 &&
                       Math.Abs(units[0].X - TownLaw.PatrolRoutes[0][0].X) < 1e-9 && Math.Abs(units[0].Z - TownLaw.PatrolRoutes[0][0].Z) < 1e-9 &&
                       Math.Abs(units[1].X - TownLaw.PatrolRoutes[1][0].X) < 1e-9 && Math.Abs(units[1].Z - TownLaw.PatrolRoutes[1][0].Z) < 1e-9,
                       "law: two guards start on the routes in " + Zones.Key(z));
            }

            // Patrol moves by day; at night (R29) one unit is active and the other is hidden.
            double x = 0, zp = 5;
            var g = TownLaw.GuardsFor(s, Zone.Modern);
            double g0x = g[0].X, g0z = g[0].Z;
            var r = TownLaw.Tick(s, ref x, ref zp, 1.0);
            Expect(Math.Abs(g[0].X - g0x) + Math.Abs(g[0].Z - g0z) > 0.1 && g[0].Active && g[1].Active, "law: patrol moves by day, both units active");
            Expect(s.ChaseZone.Length == 0 && s.Heat[Zone.Modern] == 0 && !r.ChaseStarted, "law: no chase at calm heat");
            var n = new TownState { Elapsed = 40 };
            double nx = 0, nz = 5;
            TownLaw.Tick(n, ref nx, ref nz, 0.5);
            var ng = TownLaw.GuardsFor(n, Zone.Modern);
            Expect(ng[0].Active && !ng[1].Active, "law: one guard active at night (R29)");
            Expect(TownLaw.IsSafeSpot(s, shopDoorX, shopDoorZ, false) && TownLaw.IsSafeSpot(s, 999, 999, true) &&
                   !TownLaw.IsSafeSpot(s, 0, 5, false), "law: the shop and its doorstep are a safe spot (R22)");

            // Heat 3 (Wanted): a chase starts, the nearest guard runs at the player and catches him.
            var c = new TownState { Elapsed = 30 };
            TownRules.AddHeat(c, Zone.Modern, 3, "test");
            Expect(c.Heat[Zone.Modern] == 3 && !TownLaw.WarrantActive(c) && c.LastMessage.Contains("start a chase"), "law: heat 3 is Wanted, no warrant yet");
            double cx = 0, cz = 5;
            var cg = TownLaw.GuardsFor(c, Zone.Modern);
            cg[0].X = 0; cg[0].Z = 9; // 4 m from the player, both points on open ground
            cg[1].X = 30; cg[1].Z = 30;
            bool caught = false, started = false, alerted = false;
            for (int i = 0; i < 200 && !caught; i++)
            {
                var rr = TownLaw.Tick(c, ref cx, ref cz, 0.05);
                started |= rr.ChaseStarted;
                alerted |= cg[0].Alert;
                caught = rr.Caught;
                if (c.ChaseZone.Length == 0 && !caught) break;
            }
            Expect(started && alerted && caught, "law: chase starts at heat 3 with the nearest guard and catches the player");
            Expect(caught && c.Heat[Zone.Modern] == 2 && c.Currencies[Zone.Modern] == 120, "law: caught, heat −1 and 20% fine");
            Expect(Math.Abs(cx - shopDoorX) < 1e-9 && Math.Abs(cz - shopDoorZ) < 1e-9 && c.ChaseZone.Length == 0 && !cg[0].Alert,
                   "law: caught player is put at the shop door and the chase ends");
            Expect(c.LastMessage.Contains("Caught by the City Police") && c.LastMessage.Contains("$30"), "law: caught message with the fine");

            // R22: a safe shop pauses a chase; the guard rests and gives up after 8 s.
            var p = new TownState { Elapsed = 30 };
            TownRules.AddHeat(p, Zone.Modern, 3, "test");
            double px = 0, pz = 5;
            var pg = TownLaw.GuardsFor(p, Zone.Modern);
            pg[0].X = 0; pg[0].Z = 9;
            pg[1].X = 30; pg[1].Z = 30;
            TownLaw.Tick(p, ref px, ref pz, 0.05);
            Expect(p.ChaseZone == "modern" && pg[0].Alert, "law: chase starts in the open");
            px = shopDoorX; pz = shopDoorZ; // step into the shop's safe spot
            TownLaw.Tick(p, ref px, ref pz, 1.0);
            Expect(p.ChaseZone == "modern" && p.ChaseLinger > 0.9 && pg[0].Alert, "law: chase pauses in the safe spot");
            double holdX = pg[0].X, holdZ = pg[0].Z;
            for (int i = 0; i < 6; i++) TownLaw.Tick(p, ref px, ref pz, 1.0);
            Expect(p.ChaseZone == "modern" && pg[0].Alert && Math.Abs(pg[0].X - holdX) < 1e-9 && Math.Abs(pg[0].Z - holdZ) < 1e-9,
                   "law: guard rests outside the safe spot while the chase pauses");
            TownLaw.Tick(p, ref px, ref pz, 1.0);
            Expect(p.ChaseZone.Length == 0 && p.LastMessage.Contains("gives up") && !pg[0].Alert, "law: chase gives up after 8 s at the shop");

            // Leaving the zone ends the chase (R8).
            var l = new TownState { Elapsed = 30 };
            l.ChaseZone = "scifi"; l.ChaseGuard = 0;
            double lx = 0, lz = 5;
            var lr = TownLaw.Tick(l, ref lx, ref lz, 0.05);
            Expect(lr.ChaseEnded && l.ChaseZone.Length == 0 && l.LastMessage.Contains("You left NEON GRID"), "law: leaving the zone ends the chase");

            // Heat cools 1 level per 4 minutes in the open; it pauses in a safe spot, downed, and during a chase.
            var h = new TownState { Elapsed = 30 };
            h.Heat[Zone.Modern] = 2; h.Heat[Zone.Scifi] = 2;
            TownLaw.TickHeat(h, 0, 5, 4.0, false);
            Expect(h.Heat[Zone.Modern] == 1 && h.Heat[Zone.Scifi] == 1, "law: heat cools 1 per 4 minutes");
            var hs = new TownState { Elapsed = 30 };
            hs.Heat[Zone.Modern] = 2; hs.Heat[Zone.Scifi] = 2;
            TownLaw.TickHeat(hs, shopDoorX, shopDoorZ, 4.0, false);
            Expect(hs.Heat[Zone.Modern] == 2 && hs.Heat[Zone.Scifi] == 1, "law: heat cooling pauses in the safe spot (current zone only)");
            var hd = new TownState { Elapsed = 30 };
            hd.Heat[Zone.Modern] = 2; hd.DownedLeft = 5;
            TownLaw.TickHeat(hd, 0, 5, 4.0, false);
            Expect(hd.Heat[Zone.Modern] == 2, "law: heat cooling pauses while downed");
            var hc = new TownState { Elapsed = 30 };
            hc.Heat[Zone.Modern] = 2; hc.ChaseZone = "modern";
            TownLaw.TickHeat(hc, 0, 5, 4.0, false);
            Expect(hc.Heat[Zone.Modern] == 2, "law: heat cooling pauses during a chase");

            // Heat 5 (Crackdown): a cross-zone warrant for 8 game hours, then it expires.
            var w = new TownState { Elapsed = 30 };
            TownLaw.AddHeat(w, Zone.Modern, 5, "test");
            Expect(w.Heat[Zone.Modern] == 5 && TownLaw.WarrantActive(w) && Math.Abs(w.WarrantUntil - (30 + Heat.WarrantMinutes)) < 1e-9,
                   "law: heat 5 posts a warrant for 8 game hours");
            Expect(w.LastMessage.Contains("Cross-zone warrant posted"), "law: warrant message");
            w.Elapsed = w.WarrantUntil + 0.5;
            TownLaw.TickHeat(w, shopDoorX, shopDoorZ, 0.05, false);
            Expect(!TownLaw.WarrantActive(w) && w.WarrantUntil == 0 && w.LastMessage.Contains("expired"), "law: warrant expires after 8 game hours");

            // R19: no chase starts while downed.
            var dn = new TownState { Elapsed = 30, DownedLeft = 10 };
            TownRules.AddHeat(dn, Zone.Modern, 5, "test");
            double dnx = 0, dnz = 5;
            TownLaw.Tick(dn, ref dnx, ref dnz, 0.1);
            Expect(dn.ChaseZone.Length == 0 && dn.DownedLeft > 9.8, "law: no chase starts while downed");

            // R16/R19/R20: unstable gate B09 (glass dust) in Modern without its ward.
            GateDef b09 = TownData.GateById("B09");
            var hp = WorldData.GatePos["B09"];
            Expect(b09 != null && b09.Kind == "unstable" && b09.HazardZone == Zone.Modern, "hazard: B09 glass dust sits in Modern");
            var hz = new TownState { Elapsed = 30 };
            Inventory.AddItem(hz.Bag, "phase-watch");
            double hx = hp.X, hzz = hp.Z;
            var hr = TownLaw.Tick(hz, ref hx, ref hzz, 1.0);
            Expect(hr.HazardNew && hr.Hazard == b09 && Math.Abs(hz.Health - 90) < 1e-9 && hz.HazardGate == "B09", "hazard: 10 health lost per second without the ward");
            Expect(hz.LastMessage.Contains("glass dust") && hz.LastMessage.Contains("10 health a second"), "hazard: warning message");
            bool wentDown = false;
            for (int i = 0; i < 20 && !wentDown; i++) wentDown = TownLaw.Tick(hz, ref hx, ref hzz, 1.0).WentDown;
            Expect(wentDown && hz.Health == 0 && hz.DownedLeft > 0 && hz.DownedLeft <= Clock.DownedSeconds, "hazard: at 0 health the player goes down (R19)");
            Expect(hz.LastMessage.Contains("downed by glass dust") && hz.LastMessage.Contains("30 s"), "hazard: downed message");
            var wr = TownLaw.Tick(hz, ref hx, ref hzz, 30.5);
            Expect(wr.Woke && hz.DownedLeft == 0 && hz.Health == Clock.MaxHealth, "downed: wakes after 30 s at full health");
            Expect(Math.Abs(hx - shopDoorX) < 1e-9 && Math.Abs(hzz - shopDoorZ) < 1e-9, "downed: wakes at the shop door");
            Expect(hz.Currencies[Zone.Modern] == 135 && Inventory.CountItem(hz.Bag, "phase-watch") == 1, "downed: lose 10% of zone money and keep the bag (R20)");
            Expect(hz.LastMessage.Contains("Lost $15") && hz.LastMessage.Contains("kept your bag"), "downed: wake message");

            // The ward blocks the hazard; the hazard hurts only in its own zone; no damage during a channel.
            var war = new TownState { Elapsed = 30 };
            Inventory.AddItem(war.Bag, "filter-mask");
            double wx = hp.X, wz = hp.Z;
            var wres = TownLaw.Tick(war, ref wx, ref wz, 1.0);
            Expect(wres.Hazard == null && war.Health == Clock.MaxHealth && TownLaw.HazardExposure(war, hp.X, hp.Z, false) == null, "hazard: the filter mask blocks glass dust");
            var other = new TownState { Elapsed = 30, Zone = Zone.Scifi };
            Expect(TownLaw.HazardExposure(other, hp.X, hp.Z, false) == null, "hazard: hurts only in its own zone");
            var chan = new TownState { Elapsed = 30 };
            double chx = hp.X, chz = hp.Z;
            var cres = TownLaw.Tick(chan, ref chx, ref chz, 1.0, false, true);
            Expect(cres.Hazard == null && chan.Health == Clock.MaxHealth && chan.DownedLeft == 0, "hazard: no damage during a gate channel (R13)");

            // Navigation (TownNav): guards plan a path around buildings. Before this a guard wedged at a
            // block corner (2.42, 15.19 in Modern) stalled on patrol and in a chase.
            var wg = new TownGuard { X = 2.42, Z = 15.19 };
            Expect(!WorldData.CanStand(wg.X, wg.Z, TownLaw.GuardRadius), "nav: the old stuck spot is inside a block margin");
            for (int i = 0; i < 100; i++) TownLaw.MoveGuard(wg, -0.2, -8.6, Heat.GuardPatrolSpeed, 0.05);
            double wdist = Math.Sqrt((wg.X + 0.2) * (wg.X + 0.2) + (wg.Z + 8.6) * (wg.Z + 8.6));
            Expect(WorldData.CanStand(wg.X, wg.Z, TownLaw.GuardRadius) && wdist < 17.0,
                   "nav: a wedged guard steps free and keeps walking toward the target");

            // Both patrol guards visit all three route points and never stand still for more than 1.5 s.
            var patrol = new TownState { Elapsed = 30 };
            double ptx = 60, ptz = -30; // the player waits far away; heat is 0, so no chase
            var put = TownLaw.GuardsFor(patrol, Zone.Modern);
            int[] seen0 = new int[3], seen1 = new int[3];
            double still = 0;
            for (int i = 0; i < 1800; i++)
            {
                double bx0 = put[0].X, bz0 = put[0].Z, bx1 = put[1].X, bz1 = put[1].Z;
                TownLaw.Tick(patrol, ref ptx, ref ptz, 0.1);
                bool moved = Math.Abs(put[0].X - bx0) + Math.Abs(put[0].Z - bz0) > 1e-9 || Math.Abs(put[1].X - bx1) + Math.Abs(put[1].Z - bz1) > 1e-9;
                still = moved ? 0 : still + 0.1;
                if (still > 1.5) break;
                seen0[put[0].Wp]++;
                seen1[put[1].Wp]++;
            }
            Expect(still <= 1.5 && seen0[0] > 0 && seen0[1] > 0 && seen0[2] > 0 && seen1[0] > 0 && seen1[1] > 0 && seen1[2] > 0,
                   "nav: both patrol guards visit all three route points without stalling");

            // A chase goes around a block: guard south of the block at (2.5, 13), player north at (2.5, 22).
            var chaseBlock = new TownState { Elapsed = 30 };
            TownRules.AddHeat(chaseBlock, Zone.Modern, 3, "test");
            double cbx = 2.5, cbz = 22;
            var cbguards = TownLaw.GuardsFor(chaseBlock, Zone.Modern);
            cbguards[0].X = 2.5; cbguards[0].Z = 13;
            cbguards[1].X = 60; cbguards[1].Z = -30;
            bool caughtAround = false;
            for (int i = 0; i < 300 && !caughtAround; i++) caughtAround = TownLaw.Tick(chaseBlock, ref cbx, ref cbz, 0.05).Caught;
            Expect(caughtAround && chaseBlock.Heat[Zone.Modern] == 2,
                   "nav: a chase walks around a block and catches the player on the far side");
        }

        private static void ScenarioCameraAndWeather()
        {
            // Raid camera: a wall stops the camera below its roof; a low pipe or crate does not
            // when the camera ray is above its top.
            Expect(RaidData.RaidCameraBlocked(10, 36, 2.0), "camera: a depot wall blocks a low camera ray");
            Expect(!RaidData.RaidCameraBlocked(10, 36, 6.0), "camera: a depot wall does not block a ray above its roof");
            Expect(RaidData.RaidCameraBlocked(7, 28, 1.5), "camera: a crate stack blocks a low camera ray");
            Expect(!RaidData.RaidCameraBlocked(7, 28, 4.0), "camera: a crate stack does not block a ray above it");
            Expect(RaidData.RaidCameraBlocked(40, 30, 0.8), "camera: a pipe blocks a ray below its top");
            Expect(!RaidData.RaidCameraBlocked(40, 30, 2.0), "camera: a pipe does not block a ray above it");
            RaidData.SetOldMechaBlocker(false);
            Expect(!RaidData.RaidCameraBlocked(29, -22, 2.0), "camera: the old mecha spot is clear once it is driven");
            RaidData.SetOldMechaBlocker(true);

            // Town camera: buildings, the Hinge front and the Tower block below their roofs.
            var b = WorldData.Buildings[0];
            for (int i = 0; i < WorldData.Buildings.Length; i++)
                if (WorldData.Buildings[i].H > 3.5) { b = WorldData.Buildings[i]; break; }
            Expect(WorldData.CameraBlocked(b.X, b.Z, 1.0), "camera: a town building blocks a low camera ray");
            Expect(!WorldData.CameraBlocked(b.X, b.Z, b.H + 0.5), "camera: a town building does not block a ray above its roof");
            Expect(WorldData.CameraBlocked(WorldData.HingeFront.X, WorldData.HingeFront.Z, 1.0), "camera: the Hinge front blocks a low ray");
            Expect(!WorldData.CameraBlocked(WorldData.HingeFront.X, WorldData.HingeFront.Z, WorldData.HingeH + 0.5), "camera: the Hinge front does not block above its roof");
            var tw = WorldData.LandmarkPos["tower"];
            Expect(WorldData.CameraBlocked(tw.X, tw.Z, 5.0) && !WorldData.CameraBlocked(tw.X, tw.Z, 15.0), "camera: the Tower blocks below its spire and not above it");

            // Storm windows: one 6-minute window per layer, never overlapping (13-evil-lab).
            Expect(Clock.StormWindowAt(Zone.Fantasy, 34) && !Clock.StormWindowAt(Zone.Fantasy, 33.99) && !Clock.StormWindowAt(Zone.Fantasy, 40), "weather: Fantasy storm window 34:00-40:00");
            Expect(Clock.StormWindowAt(Zone.Scifi, 40) && !Clock.StormWindowAt(Zone.Scifi, 39.99) && !Clock.StormWindowAt(Zone.Scifi, 46), "weather: Sci-fi storm window 40:00-46:00");
            Expect(Clock.StormWindowAt(Zone.Modern, 46) && !Clock.StormWindowAt(Zone.Modern, 45.99) && !Clock.StormWindowAt(Zone.Modern, 52), "weather: Modern storm window 46:00-52:00");
            bool overlap = false;
            for (double t = 0; t < Clock.DayMinutes; t += 0.25)
            {
                int open = 0;
                foreach (var zn in new[] { Zone.Modern, Zone.Scifi, Zone.Fantasy }) if (Clock.StormWindowAt(zn, t)) open++;
                if (open > 1) overlap = true;
            }
            Expect(!overlap, "weather: storm windows never overlap");
            Expect(Clock.StormWindowAt(Zone.Modern, 46 + Clock.DayMinutes) && Clock.StormWindowAt(Zone.Modern, 46 - Clock.DayMinutes), "weather: storm windows repeat each day");
        }
    }
}

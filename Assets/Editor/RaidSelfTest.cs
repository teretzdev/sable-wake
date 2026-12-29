// Headless self-test for the Unity raid move (build order step 6). It checks the loaded data and the ported
// raid and camp rules with the same cases as the Three.js rules test. No extra packages.
// Run: Unity.exe -batchmode -nographics -quit -projectPath <this project> -executeMethod Breachline.EditorTools.RaidSelfTest.Run -logFile -

using System;
using System.Collections.Generic;
using System.Linq;
using Breachline.Depot;
using UnityEditor;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class RaidSelfTest
    {
        private static int failed;

        private static void Check(string name, bool cond, string extra = "")
        {
            if (cond)
            {
                Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            }
            else
            {
                failed++;
                Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : ""));
            }
        }

        public static void Run()
        {
            failed = 0;
            try
            {
                RaidData.Load();
                RunAll();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            Debug.Log(failed == 0 ? "ALL PASS" : failed + " FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        private static void RunAll()
        {
            // Data counts match the Three.js game (exported by scripts/export-unity-data.ts).
            Check("60 common loot", RaidData.Loot.loot.Count(l => l.kind == "common") == 60);
            Check("12 rare loot", RaidData.Loot.loot.Count(l => l.kind == "rare") == 12);
            Check("8 heavy loot", RaidData.Loot.loot.Count(l => l.kind == "heavy") == 8);
            Check("3 fuel cells", RaidData.Loot.loot.Count(l => l.kind == "fuel") == 3);
            Check("24 enemy posts", RaidData.Loot.enemySpawns.Length == 24);
            Check("3 exits (2 small, 1 heavy)", RaidData.Map.exits.Length == 3 && RaidData.Map.exits.Count(e => e.kind == "small") == 2 && RaidData.Map.exits.Count(e => e.kind == "heavy") == 1);
            Check("spawns 6 foot + 2 mecha", RaidData.Map.spawnsFoot.Length == 6 && RaidData.Map.spawnsMecha.Length == 2);
            Check("walls and cover imported", RaidData.Map.walls.Length > 10 && RaidData.Map.cover.Length > 10, $"walls={RaidData.Map.walls.Length} cover={RaidData.Map.cover.Length}");
            Check("camp kits/goals", RaidData.Camp.kits.Length == 3 && RaidData.Camp.goals.Length == 3);
            Check("modes 3 / max humans 6 / team 3", RaidData.Net.modes.Length == 3 && RaidData.Net.maxHumans == 6 && RaidData.Net.teamSize == 3);
            Check("props imported", RaidData.Config.props.raidSecondsFirstTest == 300f && RaidData.Config.ai.mechaHp == 400f);

            // Clock and heavy exit
            var rs = RaidRules.Create(MoveMode.Foot);
            Check("heavy exit closed at start", RaidRules.HeavyExitState(rs) == "closed" && RaidRules.PhaseLabel(rs) == "RAID");
            rs.time = 120f;
            Check("heavy exit open at 2:00", RaidRules.HeavyExitState(rs) == "open");
            rs.time = 240f;
            Check("storm closes the heavy exit", RaidRules.HeavyExitState(rs) == "storm" && RaidRules.PhaseLabel(rs) == "STORM" && Math.Abs(RaidRules.SecondsLeft(rs) - 60f) < 0.001f);
            RaidRules.TickClock(rs, 61f);
            Check("timer at 0 loses the raid", rs.phase == RaidPhase.Lost && rs.lossReason == "time" && RaidRules.PhaseLabel(rs) == "LOST");

            // Contact damage
            var foot = RaidRules.Create(MoveMode.Foot);
            RaidRules.DamagePlayer(foot, 1f);
            Check("foot damage 100 -> 86", Math.Abs(foot.health - 86f) < 0.001f);
            RaidRules.DamagePlayer(foot, 10f);
            Check("0 health = downed", foot.phase == RaidPhase.Lost && foot.lossReason == "downed");
            var mecha = RaidRules.Create(MoveMode.Mecha);
            RaidRules.DamagePlayer(mecha, 1f);
            Check("mecha damage 400 -> 395", Math.Abs(mecha.health - 395f) < 0.001f);

            // Loot rules
            var lf = RaidRules.Create(MoveMode.Foot);
            var common = RaidData.Loot.loot.First(l => l.kind == "common").id;
            var heavy = RaidData.Loot.loot.First(l => l.kind == "heavy").id;
            var rare = RaidData.Loot.loot.First(l => l.kind == "rare").id;
            Check("foot takes common", RaidRules.TakeLoot(lf, common) && lf.small.Count == 1 && lf.taken.Contains(common));
            Check("taken lock: second take fails", !RaidRules.TakeLoot(lf, common));
            Check("foot refuses heavy loot", !RaidRules.TakeLoot(lf, heavy));
            var lm = RaidRules.Create(MoveMode.Mecha);
            Check("mecha refuses small loot", !RaidRules.TakeLoot(lm, rare));
            Check("mecha takes heavy loot", RaidRules.TakeLoot(lm, heavy) && lm.heavy.Count == 1);

            // Small bag fills at 10; Hauler has 12 slots and 90 health
            var bag = RaidRules.Create(MoveMode.Foot);
            var commons = RaidData.Loot.loot.Where(l => l.kind == "common").Take(11).ToList();
            for (var i = 0; i < 10; i++) RaidRules.TakeLoot(bag, commons[i].id);
            Check("small bag full at 10", bag.small.Count == 10 && !RaidRules.TakeLoot(bag, commons[10].id));
            var hauler = RaidRules.Create(MoveMode.Foot, "hauler");
            Check("Hauler kit: 12 slots, 90 hp", hauler.bagSmallMax == 12 && Math.Abs(hauler.maxHealth - 90f) < 0.001f);
            var bruiser = RaidRules.Create(MoveMode.Foot, "bruiser");
            Check("Bruiser kit: 120 hp", Math.Abs(bruiser.maxHealth - 120f) < 0.001f);

            // Old mecha: start, board, leave, board parked, escape
            var om = RaidRules.Create(MoveMode.Foot);
            Check("cannot board before start", !RaidRules.BoardOld(om));
            Check("start old mecha", RaidRules.StartOld(om) && !RaidRules.StartOld(om));
            Check("board old mecha", RaidRules.BoardOld(om) && om.mode == MoveMode.Mecha && om.mechaKind == MechaKind.Old && om.maxHealth == 400f);
            Check("leave mecha parks it", RaidRules.LeaveMecha(om, 30f, -22f, 0.5f) && om.mode == MoveMode.Foot && om.parked != null && om.parked.kind == ParkedKind.Old && !om.oldBoarded);
            Check("board parked mecha", RaidRules.BoardParked(om) && om.parked == null && om.mechaKind == MechaKind.Old);
            Check("heavy exit closed before 2:00", !RaidRules.Escape(om, "heavy"));
            om.time = 130f;
            RaidRules.TakeLoot(om, RaidData.Loot.loot.First(l => l.kind == "fuel").id);
            Check("escape in the old mecha through the heavy exit", RaidRules.Escape(om, "heavy") && om.phase == RaidPhase.Escaped && om.result.mecha == MechaKind.Old && om.result.keptHeavy.Count == 1 && RaidRules.ResultLine(om).Contains("the old mecha"));
            var sm = RaidRules.Create(MoveMode.Mecha);
            Check("small exit is foot only", !RaidRules.Escape(sm, "small1"));
            var sf = RaidRules.Create(MoveMode.Foot);
            Check("small exit on foot", RaidRules.Escape(sf, "small1") && sf.phase == RaidPhase.Escaped);

            // Guards, collision and hold-E actions (Depot scene wiring)
            var props = RaidData.Config.props;
            var ai = RaidData.Config.ai;
            var spawn = RaidData.Map.spawnsFoot[0];
            Check("foot spawn is walkable", !RaidRules.RaidBlocked(spawn.x, spawn.z, props.footRadius, MoveMode.Foot));
            var w0 = RaidData.Map.walls[0];
            Check("a wall blocks movement", RaidRules.RaidBlocked((w0.x1 + w0.x2) / 2f, w0.z1, props.footRadius, MoveMode.Foot));
            var ob = RaidData.Config.oldMecha;
            RaidRules.SetOldMechaBlocker(true);
            Check("old mecha blocks its bay spot on foot", RaidRules.RaidBlocked(ob.x, ob.z, props.footRadius, MoveMode.Foot));
            var gs = RaidRules.Create(MoveMode.Foot);
            Check("24 guards created at their posts", gs.enemies.Count == RaidData.Loot.enemySpawns.Length && gs.enemies.Count == 24);
            var e0 = gs.enemies[0];
            e0.active = true;
            RaidRules.RaidMakeNoise(gs, e0.x + 1f, e0.z, ai.pickupNoiseRadius + 4f, "pickup");
            Check("a close noise makes a guard chase", e0.state == "chase" && e0.lastSeenX == e0.x + 1f);
            var e1 = gs.enemies[1];
            e1.active = true;
            RaidRules.RaidMakeNoise(gs, e1.x + 10f, e1.z, 14f, "foot");
            Check("a far noise makes a guard investigate", e1.state == "investigate");
            var sawChase = false;
            var tookDamage = false;
            foreach (var sp in RaidData.Loot.enemySpawns)
            {
                if (RaidRules.RaidBlocked(sp.x + 1.5f, sp.z, props.footRadius, MoveMode.Foot)) continue;
                var st = RaidRules.Create(MoveMode.Foot);
                st.enemies.RemoveAll(e => e.id != sp.id);
                RaidRules.TickRaid(st, 0.1f, sp.x + 1.5f, sp.z, false);
                if (st.enemies[0].state != "chase") continue;
                sawChase = true;
                for (var i = 0; i < 30 && st.phase == RaidPhase.Active; i++) RaidRules.TickRaid(st, 0.1f, sp.x + 1.5f, sp.z, false);
                tookDamage = st.health < ai.footHp;
                break;
            }
            Check("a guard sees the player at close range and chases", sawChase);
            Check("a chasing guard hurts the player", tookDamage);
            var tk = RaidRules.Create(MoveMode.Foot);
            tk.time = props.raidSecondsFirstTest - 0.5f;
            RaidRules.TickRaid(tk, 1f, spawn.x, spawn.z, false);
            Check("tickRaid at 0 loses the raid with an empty result", tk.phase == RaidPhase.Lost && tk.lossReason == "time" && tk.result != null && tk.result.keptSmall.Count == 0);

            // Hold-E actions at points (the Unity view runs hold progress and calls these rules)
            var aSt = RaidRules.Create(MoveMode.Foot);
            var nearCommon = RaidData.Loot.loot.First(l => l.kind == "common");
            var act = RaidRules.RaidActionAt(aSt, nearCommon.x, nearCommon.z);
            Check("hold E at common loot: pick up (1 s)", act != null && act.kind == "pickup" && act.targetId == nearCommon.id && act.blocked == null && Math.Abs(act.seconds - props.pickupSeconds) < 0.001f);
            RaidRules.TakeLoot(aSt, nearCommon.id);
            act = RaidRules.RaidActionAt(aSt, nearCommon.x, nearCommon.z);
            Check("taken loot gives no pick-up action", act == null || act.targetId != nearCommon.id);
            var heavyBlocked = false;
            foreach (var hl in RaidData.Loot.loot.Where(l => l.kind == "heavy" || l.kind == "fuel"))
            {
                var hf = RaidRules.RaidActionAt(RaidRules.Create(MoveMode.Foot), hl.x, hl.z);
                if (hf != null && hf.kind == "pickup" && !string.IsNullOrEmpty(hf.blocked)
                    && (hf.targetId == hl.id && hf.blocked.Contains("too heavy"))) { heavyBlocked = true; break; }
            }
            Check("foot cannot pick up heavy loot (blocked reason shown)", heavyBlocked);

            var oSt = RaidRules.Create(MoveMode.Foot);
            act = RaidRules.RaidActionAt(oSt, ob.x, ob.z);
            Check("hold E at the old mecha: start it (30 s)", act != null && act.kind == "startOld" && Math.Abs(act.seconds - props.startOldMechaSeconds) < 0.001f);
            RaidRules.StartOld(oSt);
            act = RaidRules.RaidActionAt(oSt, ob.x, ob.z);
            Check("hold E after start: board the old mecha (2 s)", act != null && act.kind == "boardOld" && Math.Abs(act.seconds - props.boardMechaSeconds) < 0.001f);
            RaidRules.BoardOld(oSt);
            Check("old mecha bay spot is open once boarded", !RaidRules.RaidBlocked(ob.x, ob.z, props.footRadius, MoveMode.Foot));
            act = RaidRules.RaidActionAt(oSt, ob.x, ob.z);
            Check("in a mecha with no target: hold E leaves it", act != null && act.kind == "leave");
            RaidRules.LeaveMecha(oSt, ob.x + 6f, ob.z, 0f);
            act = RaidRules.RaidActionAt(oSt, ob.x + 6f, ob.z);
            Check("hold E at the parked old mecha: board it", act != null && act.kind == "boardOld");

            var sEx = RaidData.Map.exits.First(e => e.kind == "small");
            var hEx = RaidData.Map.exits.First(e => e.kind == "heavy");
            var ef = RaidRules.Create(MoveMode.Foot);
            act = RaidRules.RaidActionAt(ef, sEx.x, sEx.z);
            Check("hold E at a small exit on foot: call (10 s)", act != null && act.kind == "smallExit" && act.blocked == null && Math.Abs(act.seconds - props.callSmallExitSeconds) < 0.001f);
            act = RaidRules.RaidActionAt(ef, hEx.x, hEx.z);
            Check("heavy exit on foot: blocked with a hint", act != null && act.kind == "heavyExit" && !string.IsNullOrEmpty(act.blocked) && act.blocked.Contains("needs a mecha"));
            var em = RaidRules.Create(MoveMode.Mecha);
            act = RaidRules.RaidActionAt(em, hEx.x, hEx.z);
            Check("heavy exit call blocked before 2:00", act != null && act.kind == "heavyExit" && !string.IsNullOrEmpty(act.blocked) && act.blocked.Contains("opens in"));
            em.time = 130f;
            act = RaidRules.RaidActionAt(em, hEx.x, hEx.z);
            Check("hold E at the open heavy exit in a mecha: call (25 s)", act != null && act.kind == "heavyExit" && act.blocked == null && Math.Abs(act.seconds - props.callHeavyExitSeconds) < 0.001f);
            Check("escape after the hold at the heavy exit", RaidRules.Escape(em, hEx.id) && em.phase == RaidPhase.Escaped && em.result.mecha == MechaKind.Brought);

            // Camp: build mecha from parts, stash, goal, lost raid keeps nothing
            var camp = new CampState();
            Check("starter stash has 1 mecha", camp.stash.mecha == 1 && !RaidRules.CanBuildMecha(camp));
            camp.stash.heavy = 2;
            camp.stash.rare = 2;
            camp.stash.fuel = 1;
            Check("Garage builds a mecha from 2 heavy + 2 rare + 1 fuel", RaidRules.BuildMecha(camp) && camp.stash.mecha == 2 && camp.stash.heavy == 0 && camp.stash.rare == 0 && camp.stash.fuel == 0);
            Check("take mecha from the Garage", RaidRules.TakeMecha(camp) && camp.stash.mecha == 1);
            var res = new RaidResult { keptSmall = new List<string> { "rare", "rare", "common" }, keptHeavy = new List<string>(), mecha = MechaKind.None };
            camp.goal = "rare2";
            Check("escape settles into the stash and meets the goal", RaidRules.ApplyRaidResult(camp, true, res) && camp.stash.rare == 2 && camp.stash.common == 1 && camp.goalDone == 1 && camp.escaped == 1);
            var mechaBefore = camp.stash.mecha;
            Check("lost raid keeps nothing", !RaidRules.ApplyRaidResult(camp, false, res) && camp.stash.mecha == mechaBefore && camp.raids == 2);
        }
    }
}

// Headless self-test for the Unity raid move (build order step 6). It checks the loaded data and the ported
// raid and camp rules with the same cases as the Three.js rules test. No extra packages.
// Run: Unity.exe -batchmode -nographics -quit -projectPath <this project> -executeMethod Breachline.EditorTools.RaidSelfTest.Run -logFile -

using System;
using System.Collections.Generic;
using System.Linq;
using Breachline.Raid;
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

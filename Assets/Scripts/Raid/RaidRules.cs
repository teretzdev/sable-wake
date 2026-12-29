// Raid and camp rules for Unity: the same rules as src/game/raid.ts and src/game/camp.ts
// (build order step 6: planning/23-raid-basis.md, planning/21-unified-game-and-engine-plan.md).
// Pure C#; no UnityEngine types except the data classes from RaidData.

using System;
using System.Collections.Generic;

namespace Breachline.Depot
{
    public enum RaidPhase { Active, Escaped, Lost }
    public enum MoveMode { Foot, Mecha }
    public enum MechaKind { None, Brought, Old }
    public enum ParkedKind { Brought, Old }

    public class RaidResult
    {
        public List<string> keptSmall = new List<string>();
        public List<string> keptHeavy = new List<string>();
        public MechaKind mecha = MechaKind.None;
    }

    public class ParkedMecha
    {
        public float x;
        public float z;
        public float rot;
        public ParkedKind kind;
    }

    public class ExitCall
    {
        public string exitId = "";
        public float progress;
    }

    public class RaidState
    {
        public float time;
        public RaidPhase phase = RaidPhase.Active;
        public MoveMode mode = MoveMode.Foot;
        public MechaKind mechaKind = MechaKind.None;
        public int bagSmallMax;
        public float health;
        public float maxHealth;
        public string lossReason; // "time" | "downed" | null
        public List<string> small = new List<string>();
        public List<string> heavy = new List<string>();
        public HashSet<string> taken = new HashSet<string>();
        public bool oldStarted;
        public bool oldBoarded;
        public ParkedMecha parked;
        public ExitCall call;
        public RaidResult result;
        // Guards, noise and movement (RaidAi.cs)
        public List<RaidEnemy> enemies = new List<RaidEnemy>();
        public List<RaidNoise> noises = new List<RaidNoise>();
        public float stepTimer;
    }

    public class CampStash
    {
        public int common;
        public int rare;
        public int heavy;
        public int fuel;
        public int mecha;

        public CampStash Clone()
        {
            return new CampStash { common = common, rare = rare, heavy = heavy, fuel = fuel, mecha = mecha };
        }
    }

    public class CampState
    {
        public string kit = "scout";
        public string goal = "any";
        public CampStash stash = new CampStash { mecha = 1 };
        public int raids;
        public int escaped;
        public int goalDone;
    }

    public static partial class RaidRules
    {
        private static RaidPropsDef P => RaidData.Config.props;
        private static AiDef Ai => RaidData.Config.ai;

        public static RaidState Create(MoveMode mode, string kitId = null)
        {
            RaidData.EnsureLoaded();
            var footHp = Ai.footHp;
            var bagBonus = 0;
            if (kitId != null && RaidData.Camp != null)
            {
                foreach (var k in RaidData.Camp.kits)
                {
                    if (k.id != kitId) continue;
                    footHp = k.footHp;
                    bagBonus = k.bagSmallBonus;
                }
            }
            var maxHealth = mode == MoveMode.Mecha ? Ai.mechaHp : footHp;
            return new RaidState
            {
                time = 0,
                phase = RaidPhase.Active,
                mode = mode,
                mechaKind = mode == MoveMode.Mecha ? MechaKind.Brought : MechaKind.None,
                bagSmallMax = P.bagSmallOnFoot + bagBonus,
                health = maxHealth,
                maxHealth = maxHealth,
                lossReason = null,
                enemies = MakeEnemies(),
            };
        }

        public static float SecondsLeft(RaidState rs)
        {
            return Math.Max(0, P.raidSecondsFirstTest - rs.time);
        }

        /// <summary>"closed" before 2:00, "open" until the storm, "storm" in the last minute.</summary>
        public static string HeavyExitState(RaidState rs)
        {
            if (rs.time < P.heavyExitOpensAtSeconds) return "closed";
            if (rs.time < P.raidSecondsFirstTest - P.stormClosesHeavyExitBeforeEndSeconds) return "open";
            return "storm";
        }

        public static string PhaseLabel(RaidState rs)
        {
            if (rs.phase == RaidPhase.Escaped) return "OUT";
            if (rs.phase == RaidPhase.Lost) return "LOST";
            return HeavyExitState(rs) == "storm" ? "STORM" : "RAID";
        }

        /// <summary>Advance the raid clock. At 0 the raid is lost for the player still inside.</summary>
        public static void TickClock(RaidState rs, float dt)
        {
            if (rs.phase != RaidPhase.Active) return;
            rs.time += dt;
            if (rs.time >= P.raidSecondsFirstTest)
            {
                rs.time = P.raidSecondsFirstTest;
                if (rs.phase == RaidPhase.Active)
                {
                    rs.phase = RaidPhase.Lost;
                    rs.lossReason = "time";
                    rs.result = null;
                }
            }
        }

        /// <summary>Contact damage from a chasing guard. At 0 health the raid is lost (downed).</summary>
        public static void DamagePlayer(RaidState rs, float dt)
        {
            if (rs.phase != RaidPhase.Active) return;
            var dps = rs.mode == MoveMode.Mecha ? Ai.attackDpsMecha : Ai.attackDpsFoot;
            rs.health = Math.Max(0, rs.health - dps * dt);
            if (rs.health <= 0)
            {
                rs.phase = RaidPhase.Lost;
                rs.lossReason = "downed";
                rs.result = null;
            }
        }

        public static bool TakeLoot(RaidState rs, string lootId)
        {
            if (rs.phase != RaidPhase.Active || rs.taken.Contains(lootId)) return false;
            var loot = RaidData.LootById(lootId);
            if (loot == null) return false;
            var meta = RaidData.Meta(loot.kind);
            if (meta == null) return false;
            if (rs.mode == MoveMode.Mecha)
            {
                if (meta.bag != "heavy" || rs.heavy.Count >= P.bagHeavyInMecha) return false;
                rs.heavy.Add(loot.kind);
            }
            else
            {
                if (meta.bag != "small" || rs.small.Count >= rs.bagSmallMax) return false;
                rs.small.Add(loot.kind);
            }
            rs.taken.Add(lootId);
            return true;
        }

        public static bool StartOld(RaidState rs)
        {
            if (rs.phase != RaidPhase.Active || rs.oldStarted) return false;
            rs.oldStarted = true;
            return true;
        }

        public static bool BoardOld(RaidState rs)
        {
            if (rs.phase != RaidPhase.Active || rs.mode != MoveMode.Foot || !rs.oldStarted) return false;
            rs.parked = null;
            rs.mode = MoveMode.Mecha;
            rs.mechaKind = MechaKind.Old;
            rs.oldBoarded = true;
            rs.maxHealth = Ai.mechaHp;
            rs.health = Math.Min(rs.health, rs.maxHealth);
            SyncOldMechaBlocker(rs);
            return true;
        }

        public static bool BoardParked(RaidState rs)
        {
            if (rs.phase != RaidPhase.Active || rs.mode != MoveMode.Foot || rs.parked == null) return false;
            var kind = rs.parked.kind;
            rs.parked = null;
            rs.mode = MoveMode.Mecha;
            rs.mechaKind = kind == ParkedKind.Old ? MechaKind.Old : MechaKind.Brought;
            if (kind == ParkedKind.Old) rs.oldBoarded = true;
            rs.maxHealth = Ai.mechaHp;
            rs.health = Math.Min(rs.health, rs.maxHealth);
            SyncOldMechaBlocker(rs);
            return true;
        }

        public static bool LeaveMecha(RaidState rs, float x, float z, float rot)
        {
            if (rs.phase != RaidPhase.Active || rs.mode != MoveMode.Mecha || rs.mechaKind == MechaKind.None) return false;
            var kind = rs.mechaKind == MechaKind.Old ? ParkedKind.Old : ParkedKind.Brought;
            rs.parked = new ParkedMecha { x = x, z = z, rot = rot, kind = kind };
            if (kind == ParkedKind.Old) rs.oldBoarded = false;
            rs.mode = MoveMode.Foot;
            rs.mechaKind = MechaKind.None;
            rs.maxHealth = FootHpOf(rs);
            rs.health = Math.Min(rs.health, rs.maxHealth);
            SyncOldMechaBlocker(rs);
            return true;
        }

        private static float FootHpOf(RaidState rs)
        {
            // Foot health of the kit in use; the default foot health when the player has no kit.
            if (rs.bagSmallMax > P.bagSmallOnFoot) return 90f; // Hauler
            return rs.maxHealth > Ai.footHp && rs.maxHealth < Ai.mechaHp ? 120f : Ai.footHp;
        }

        public static bool Escape(RaidState rs, string exitId)
        {
            if (rs.phase != RaidPhase.Active) return false;
            var exit = RaidData.ExitById(exitId);
            if (exit == null) return false;
            if (exit.kind == "small" && rs.mode != MoveMode.Foot) return false;
            if (exit.kind == "heavy" && rs.mode != MoveMode.Mecha) return false;
            if (exit.kind == "heavy" && HeavyExitState(rs) != "open") return false;
            rs.phase = RaidPhase.Escaped;
            rs.call = null;
            var inMecha = rs.mode == MoveMode.Mecha;
            rs.result = new RaidResult
            {
                keptSmall = new List<string>(rs.small),
                keptHeavy = inMecha ? new List<string>(rs.heavy) : new List<string>(),
                mecha = inMecha ? rs.mechaKind : MechaKind.None,
            };
            return true;
        }

        public static string ResultLine(RaidState rs)
        {
            var r = rs.result;
            if (r == null) return "";
            var parts = new List<string>();
            parts.Add(r.keptSmall.Count + (r.keptSmall.Count == 1 ? " small item" : " small items"));
            if (r.keptHeavy.Count > 0 || r.mecha != MechaKind.None)
                parts.Add(r.keptHeavy.Count + (r.keptHeavy.Count == 1 ? " heavy item" : " heavy items"));
            if (r.mecha != MechaKind.None) parts.Add(r.mecha == MechaKind.Old ? "the old mecha" : "a mecha");
            return string.Join(" · ", parts);
        }

        // ----- Camp rules (same as src/game/camp.ts) -----

        public static bool CanBuildMecha(CampState camp)
        {
            return camp.stash.heavy >= 2 && camp.stash.rare >= 2 && camp.stash.fuel >= 1;
        }

        public static bool BuildMecha(CampState camp)
        {
            if (!CanBuildMecha(camp)) return false;
            camp.stash.heavy -= 2;
            camp.stash.rare -= 2;
            camp.stash.fuel -= 1;
            camp.stash.mecha += 1;
            return true;
        }

        public static bool TakeMecha(CampState camp)
        {
            if (camp.stash.mecha <= 0) return false;
            camp.stash.mecha -= 1;
            return true;
        }

        public static bool GoalMet(string goal, RaidResult result, bool escaped)
        {
            if (result == null || !escaped) return false;
            if (goal == "any") return result.keptSmall.Count + result.keptHeavy.Count > 0 || result.mecha != MechaKind.None;
            if (goal == "rare2")
            {
                var n = 0;
                foreach (var k in result.keptSmall)
                    if (k == "rare") n++;
                return n >= 2;
            }
            return result.mecha == MechaKind.Old;
        }

        /// <summary>Apply a finished raid to the camp. Returns true when the goal was met.</summary>
        public static bool ApplyRaidResult(CampState camp, bool escaped, RaidResult result)
        {
            camp.raids += 1;
            if (escaped && result != null)
            {
                camp.escaped += 1;
                foreach (var k in result.keptSmall) StashAdd(camp.stash, k);
                foreach (var k in result.keptHeavy) StashAdd(camp.stash, k);
                if (result.mecha != MechaKind.None) camp.stash.mecha += 1;
            }
            var ok = GoalMet(camp.goal, result, escaped);
            if (ok) camp.goalDone += 1;
            return ok;
        }

        private static void StashAdd(CampStash stash, string kind)
        {
            var meta = RaidData.Meta(kind);
            if (meta == null) return;
            if (meta.bag == "small")
            {
                if (kind == "rare") stash.rare += 1;
                else stash.common += 1;
            }
            else if (kind == "fuel") stash.fuel += 1;
            else stash.heavy += 1;
        }
    }
}

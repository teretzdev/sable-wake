// Camp, stash and Garage rules: port of src/game/camp.ts. Engine-free.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public enum CrawlerMode { Solo, Friend }

    public sealed class CampState
    {
        public Dictionary<LootKind, int> Stash = new Dictionary<LootKind, int>
        {
            { LootKind.Common, 0 }, { LootKind.Rare, 0 }, { LootKind.Heavy, 0 }, { LootKind.Fuel, 0 },
        };
        public int Mechas = 1;
        public int OldMechas = 0;
        public RaidGoalId Goal = RaidGoalId.Rare;
        public MoveMode Loadout = MoveMode.Foot;
        public CrawlerMode CrawlerMode = CrawlerMode.Solo;
        public int Raids = 0;
        public int Escapes = 0;
    }

    public sealed class CampCommitReport
    {
        public string Outcome; // "escaped" | "lost"
        public Dictionary<LootKind, int> Added = new Dictionary<LootKind, int>();
        public bool OldMechasGained;
        public bool LostMecha;
        public bool GoalDone;
        public string GoalName;
    }

    public static class Camp
    {
        public const int BuildCostCommon = 4;
        public const int BuildCostRare = 2;
        public static readonly LootKind[] LootKinds = { LootKind.Common, LootKind.Rare, LootKind.Heavy, LootKind.Fuel };

        public static CampState CreateCampState() => new CampState();

        public static bool CampCanBuild(CampState camp)
            => camp.Stash[LootKind.Common] >= BuildCostCommon && camp.Stash[LootKind.Rare] >= BuildCostRare;

        public static bool CampBuildMecha(CampState camp)
        {
            if (!CampCanBuild(camp)) return false;
            camp.Stash[LootKind.Common] -= BuildCostCommon;
            camp.Stash[LootKind.Rare] -= BuildCostRare;
            camp.Mechas += 1;
            return true;
        }

        public static bool CampCanStart(CampState camp, MoveMode mode)
            => mode == MoveMode.Foot || camp.Mechas + camp.OldMechas > 0;

        // A lost mecha must not leave the camp stuck on an unavailable mecha loadout.
        public static void CampNormalizeLoadout(CampState camp)
        {
            if (camp.Mechas + camp.OldMechas <= 0 && camp.Loadout == MoveMode.Mecha) camp.Loadout = MoveMode.Foot;
        }

        public static int CampCrewMax() => RaidProps.HumansPerSession;

        public static CampCommitReport CampCommitRaid(CampState camp, RaidState rs)
        {
            var added = new Dictionary<LootKind, int>
            {
                { LootKind.Common, 0 }, { LootKind.Rare, 0 }, { LootKind.Heavy, 0 }, { LootKind.Fuel, 0 },
            };
            bool oldMechasGained = false;
            bool lostMecha = false;
            var goal = RaidRules.RaidGoalState(rs);
            if (rs.Phase == RaidPhase.Escaped && rs.Result != null)
            {
                var kept = new List<LootKind>();
                kept.AddRange(rs.Result.KeptSmall);
                kept.AddRange(rs.Result.KeptHeavy);
                foreach (var k in kept)
                {
                    added[k] += 1;
                    camp.Stash[k] += 1;
                }
                if (rs.Result.Mecha == MechaKind.Old) oldMechasGained = true;
                if (rs.StartMode == MoveMode.Mecha && rs.Result.Mecha != MechaKind.Brought) lostMecha = true;
                camp.Escapes += 1;
            }
            else
            {
                if (rs.StartMode == MoveMode.Mecha) lostMecha = true;
            }
            if (oldMechasGained) camp.OldMechas += 1;
            if (lostMecha) camp.Mechas = Math.Max(0, camp.Mechas - 1);
            camp.Raids += 1;
            return new CampCommitReport
            {
                Outcome = rs.Phase == RaidPhase.Escaped ? "escaped" : "lost",
                Added = added,
                OldMechasGained = oldMechasGained,
                LostMecha = lostMecha,
                GoalDone = rs.Phase == RaidPhase.Escaped && goal.Done,
                GoalName = goal.Def.Name,
            };
        }

        // Validate a loaded camp object from a save (MiniJson shape). Unknown fields are ignored.
        public static CampState ParseCampState(object value)
        {
            if (!(value is Dictionary<string, object> v)) return null;
            var camp = CreateCampState();
            if (v.TryGetValue("stash", out var stashObj) && stashObj is Dictionary<string, object> stash)
            {
                foreach (var k in LootKinds)
                {
                    if (!stash.TryGetValue(RaidData.LootKey(k), out var sv) || !(sv is double n)) continue;
                    if (double.IsFinite(n) && n >= 0) camp.Stash[k] = (int)Math.Floor(n);
                }
            }
            static bool ReadCount(Dictionary<string, object> o, string key, out int val)
            {
                val = 0;
                if (!o.TryGetValue(key, out var raw) || !(raw is double n)) return false;
                if (!double.IsFinite(n) || n < 0) return false;
                val = (int)Math.Floor(n);
                return true;
            }
            if (ReadCount(v, "mechas", out int mechas)) camp.Mechas = mechas;
            if (ReadCount(v, "oldMechas", out int oldMechas)) camp.OldMechas = oldMechas;
            if (ReadCount(v, "raids", out int raids)) camp.Raids = raids;
            if (ReadCount(v, "escapes", out int escapes)) camp.Escapes = escapes;
            string goal = v.GetStr("goal");
            foreach (var g in RaidData.Goals)
            {
                if (g.Key == goal) { camp.Goal = g.Id; break; }
            }
            string loadout = v.GetStr("loadout");
            if (loadout == "foot") camp.Loadout = MoveMode.Foot;
            else if (loadout == "mecha") camp.Loadout = MoveMode.Mecha;
            string crawler = v.GetStr("crawlerMode");
            if (crawler == "solo") camp.CrawlerMode = CrawlerMode.Solo;
            else if (crawler == "friend") camp.CrawlerMode = CrawlerMode.Friend;
            return camp;
        }
    }
}

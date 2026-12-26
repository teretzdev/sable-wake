// Gate job board data: port of src/data/jobs.ts. Engine-free.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public sealed class JobDef
    {
        public string Id;
        public Zone Zone;
        public int Day;
        public string Kind; // timed | keyed | unstable
        public string GateId, GateName, Title, Desc;
        public int Reward;
    }

    public static class JobsData
    {
        public static readonly Dictionary<string, string> JobKindLabel = new Dictionary<string, string>
        {
            { "timed", "Timed" }, { "keyed", "Keyed" }, { "unstable", "Unstable" },
        };

        public static readonly Dictionary<string, int> JobReward = new Dictionary<string, int>
        {
            { "timed", 30 }, { "keyed", 40 }, { "unstable", 50 },
        };

        public const int Rank2Jobs = 3;
        public const int Rank3Jobs = 8;
        public static readonly Dictionary<int, string> RankTitles = new Dictionary<int, string>
        {
            { 1, "Known face" }, { 2, "Regular" }, { 3, "Trusted" },
        };

        public static int RankForJobs(int done)
        {
            if (done >= Rank3Jobs) return 3;
            if (done >= Rank2Jobs) return 2;
            return 1;
        }

        private sealed class JobSeed
        {
            public string GateId, Title, Desc;
            public JobSeed(string g, string t, string d) { GateId = g; Title = t; Desc = d; }
        }

        private static Dictionary<Zone, JobSeed[]> TimedSeeds() => new Dictionary<Zone, JobSeed[]>
        {
            { Zone.Modern, new[] { new JobSeed("B01", "Bridge courier", "Cross B01 Old Bridge while its timed window is open."), new JobSeed("B03", "Dock delivery", "Cross B03 The Docks while its timed window is open.") } },
            { Zone.Scifi, new[] { new JobSeed("B01", "Skybridge relay", "Cross B01 Old Bridge while its timed window is open."), new JobSeed("B10", "Beacon sync", "Cross B10 Harbor Light while its timed window is open.") } },
            { Zone.Fantasy, new[] { new JobSeed("B03", "Wharf errand", "Cross B03 The Docks while its timed window is open."), new JobSeed("B10", "Watchtower message", "Cross B10 Harbor Light while its timed window is open.") } },
        };

        private static readonly Dictionary<Zone, JobSeed> KeyedSeeds = new Dictionary<Zone, JobSeed>
        {
            { Zone.Modern, new JobSeed("B02", "Vault clearance", "Cross B02 The Vault with the Modern key card or a copy.") },
            { Zone.Scifi, new JobSeed("B05", "Server hall errand", "Cross B05 Undercroft server hall with the Sci-fi cipher or a copy.") },
            { Zone.Fantasy, new JobSeed("B06", "Pier 4 run", "Cross B06 Docks pier 4 with the Fantasy rune or a copy.") },
        };

        private static readonly Dictionary<Zone, JobSeed> UnstableSeeds = new Dictionary<Zone, JobSeed>
        {
            { Zone.Modern, new JobSeed("B09", "Old line sample", "Cross B09 Undercroft old line into Grayhaven. Hazard: glass dust on arrival.") },
            { Zone.Scifi, new JobSeed("B07", "Alley static run", "Cross B07 Market back alley into Neon Grid. Hazard: cold static on arrival.") },
            { Zone.Fantasy, new JobSeed("B08", "Glasshouse test", "Cross B08 The Glasshouse into Marrowhold. Hazard: rune heat on arrival.") },
        };

        private static JobDef MakeJob(Zone zone, int day, string kind, JobSeed seed)
        {
            var g = TownData.GateById(seed.GateId);
            return new JobDef
            {
                Id = Zones.Key(zone) + "-d" + day + "-" + kind,
                Zone = zone,
                Day = day,
                Kind = kind,
                GateId = seed.GateId,
                GateName = g != null ? g.Id + " " + g.Name : seed.GateId,
                Title = seed.Title,
                Desc = seed.Desc,
                Reward = JobReward[kind],
            };
        }

        // Three jobs at a time: one timed, one keyed, one unstable. The board turns over each game day.
        public static JobDef[] GetJobs(Zone zone, int day)
        {
            int d = Math.Max(1, day);
            var timedSeeds = TimedSeeds()[zone];
            var timed = timedSeeds[(d - 1) % timedSeeds.Length];
            return new[]
            {
                MakeJob(zone, d, "timed", timed),
                MakeJob(zone, d, "keyed", KeyedSeeds[zone]),
                MakeJob(zone, d, "unstable", UnstableSeeds[zone]),
            };
        }

        public static readonly Dictionary<Zone, string[]> KeyHints = new Dictionary<Zone, string[]>
        {
            { Zone.Modern, new[] { "North bank first: the Modern key card is in Vault Quarter.", "Look at the Vault (L4). The key card waits in the security office.", "Stand at the crystal in the Vault security office and press E to take the key card." } },
            { Zone.Scifi, new[] { "North of the river: the Sci-fi cipher is in Spire Heights.", "Look at Grand Central Tower (L2). The cipher waits at the data core.", "Stand at the crystal at the Tower data core and press E to take the cipher." } },
            { Zone.Fantasy, new[] { "South bank: the Fantasy rune is in Market Row.", "Look at the Market (L5). The rune waits at the Guild ledger.", "Stand at the crystal at the Guild ledger by the Market and press E to take the rune." } },
        };
    }
}

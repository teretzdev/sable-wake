// Hinge lab data: port of src/data/lab.ts. Engine-free.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public enum LabRoom { Map, Theatre }
    public enum CaperStage { Idle, Active, Done }

    public sealed class CaperJobDef
    {
        public Zone Zone;
        public string Place, Action, Where, Color;
        public double X, Z;
        public int Applause;
    }

    public sealed class CaperDef
    {
        public string Id, Title, Story, Tagline, MarkerTag, DoneLine, RewardLine;
        public int PlanApplause, FinishApplause, Charges;
        public CaperJobDef[] Jobs;
    }

    public sealed class BackDoorDef
    {
        public string Id, Tag, Place;
        public double X, Z;
    }

    public sealed class LockSocketDef
    {
        public Zone Zone;
        public string Item, Label, Color;
    }

    public static class LabData
    {
        public static readonly string[] DialMarks = { "modern", "scifi", "fantasy", "map", "theatre" };

        public static string RoomName(LabRoom room) => room == LabRoom.Map ? "Map Room" : "Theatre";
        public static bool IsLabRoom(string mark) => mark == "map" || mark == "theatre";

        public static readonly Vec2 MapOrigin = new Vec2(60, -230);
        public static readonly Vec2 TheatreOrigin = new Vec2(-60, -230);
        public static readonly Vec2 RoomStart = new Vec2(0, 5.8);
        public static readonly Vec2 RoomDoor = new Vec2(0, 8.36);
        public static readonly Vec2 RoomDoorInside = new Vec2(0, 6.4);

        public static Vec2 RoomOrigin(LabRoom room) => room == LabRoom.Map ? MapOrigin : TheatreOrigin;
        public static Vec2 RoomWorld(LabRoom room, double lx, double lz)
        {
            var o = RoomOrigin(room);
            return new Vec2(o.X + lx, o.Z + lz);
        }

        public static bool MapRoomWalkable(double x, double z)
        {
            double lx = x - MapOrigin.X;
            double lz = z - MapOrigin.Z;
            double r = Math.Sqrt(lx * lx + lz * lz);
            if (r > 8.15) return false;
            if (r < 2.95) return false;
            return true;
        }

        public static bool TheatreWalkable(double x, double z)
        {
            double lx = x - TheatreOrigin.X;
            double lz = z - TheatreOrigin.Z;
            if (Math.Abs(lx) > 7.3 || lz < -4.8 || lz > 7.7) return false;
            if (lx > 4.85 && lz > -3.9 && lz < 5.9) return false;
            if (Math.Sqrt((lx - 2.7) * (lx - 2.7) + (lz + 2.7) * (lz + 2.7)) < 0.9) return false;
            return true;
        }

        public const int ApplauseMax = 5;
        public static readonly string[] ApplauseTitles = { "", "Chuckle", "Cackle", "Peal", "Ovation", "The Marrow Laugh" };
        public const int JarCap = 3;
        public const int VatCharges = 2;
        public const int VatMinutes = 12;

        public const int SuspicionMax = 6;
        public const int CharityCost = 60;
        private static readonly string[] SuspicionTitles = { "Saint", "Saint", "Whispers", "Watched", "Warrant talk", "One step from a raid", "Raid!" };

        public static string SuspicionTitle(double n)
        {
            int i = Math.Max(0, Math.Min(SuspicionMax, (int)Math.Round(n)));
            return SuspicionTitles[i];
        }

        public static string ApplauseTitle(double n)
        {
            int i = Math.Max(0, Math.Min(ApplauseMax, (int)Math.Round(n)));
            return ApplauseTitles[i];
        }

        private static CaperJobDef J(Zone zone, string place, string action, string where, double x, double z, string color, int applause)
            => new CaperJobDef { Zone = zone, Place = place, Action = action, Where = where, X = x, Z = z, Color = color, Applause = applause };

        public static readonly CaperDef[] Capers =
        {
            new CaperDef
            {
                Id = "borrowed-thunder",
                Title = "The Borrowed Thunder",
                Story = "Borrow Sci-fi static on a clear Modern night and fire it into the Hinge storm-crown.",
                Tagline = "Caper 1 - three layer jobs, one borrowed storm",
                MarkerTag = "THE BORROWED THUNDER - THE HINGE",
                DoneLine = "DONE - the storm is caught. Wake the Colossus in the Theatre.",
                RewardLine = "Plan aloud +1 Applause - Bolt +2 storm charges - All 3 jobs +1 Applause",
                PlanApplause = 1, FinishApplause = 1, Charges = 2,
                Jobs = new[]
                {
                    J(Zone.Modern, "Modern - Foundry Row", "Throw the substation feed", "City substation behind the clinic", 18.5, -13.6, "#4fb3e8", 0),
                    J(Zone.Scifi, "Sci-fi - Docklands", "Sign for the static draw", "Docklands static yard", 38.6, 25.2, "#3fe6ff", 0),
                    J(Zone.Fantasy, "Fantasy - Foundry Row", "Bless the copper rod", "Old forge on Foundry Row", 13.8, -9.4, "#f0c96a", 1),
                },
            },
            new CaperDef
            {
                Id = "family-recipe",
                Title = "The Family Recipe",
                Story = "Price gap: each layer buys its cheap resource at 10. Steal Kestrel's three-part patent at Glasshouse Green and sell one Marrow Tonic in all three layers for 20.",
                Tagline = "Caper 2 - three layer jobs, one recipe sold in all three",
                MarkerTag = "THE FAMILY RECIPE - THE HINGE",
                DoneLine = "DONE - the tonic recipe and patent are yours. Sell Marrow Tonic at any shop.",
                RewardLine = "Plan aloud +1 Applause - Garden speech +1 Applause - All 3 jobs: tonic, patent, 2 back doors",
                PlanApplause = 1, FinishApplause = 0, Charges = 0,
                Jobs = new[]
                {
                    J(Zone.Modern, "Modern - Glasshouse Green", "Pour the Night Jar and cut Marrow Bloom", "City greenhouse and garden pavilion", -53.5, 31.4, "#4fb3e8", 1),
                    J(Zone.Scifi, "Sci-fi - Glasshouse Green", "Start the jammer and turn the bio-core crank", "The bio dome", -49.2, 25.7, "#3fe6ff", 0),
                    J(Zone.Fantasy, "Fantasy - Glasshouse Green", "Swap the relic vial and collect alms", "The enchanted grove", -57.2, 24.7, "#f0c96a", 0),
                },
            },
        };

        public static readonly BackDoorDef[] BackDoors =
        {
            new BackDoorDef { Id = "docks", Tag = "Docks", Place = "Docklands (L3)", X = 38.6, Z = 25.2 },
            new BackDoorDef { Id = "glasshouse-shed", Tag = "Glasshouse Shed", Place = "Glasshouse Green (L7)", X = -53.5, Z = 31.4 },
            new BackDoorDef { Id = "market-cellar", Tag = "Market Cellar", Place = "Market Row (L5)", X = 4.1, Z = 27.0 },
            new BackDoorDef { Id = "vault-tunnel", Tag = "Vault Tunnel", Place = "Vault Quarter (L4)", X = -49.5, Z = -18.0 },
            new BackDoorDef { Id = "tower-lift", Tag = "Tower Lift", Place = "Spire Heights (L2)", X = -10.5, Z = -22.5 },
            new BackDoorDef { Id = "harbor-lamp", Tag = "Harbor Lamp Room", Place = "Harbor Light Point (L8)", X = 50.0, Z = 30.0 },
            new BackDoorDef { Id = "undercroft-chapel", Tag = "Undercroft Chapel", Place = "The Undercroft (L6)", X = 2.5, Z = -6.5 },
            new BackDoorDef { Id = "old-bridge-alcove", Tag = "Old Bridge Alcove", Place = "Old Bridge (L1)", X = -2.5, Z = 7.5 },
        };

        public static BackDoorDef BackDoorById(string id)
        {
            foreach (var b in BackDoors) if (b.Id == id) return b;
            return null;
        }

        public const double LockWindowSeconds = 30;
        public const double LockCooldownMinutes = 2;
        public static readonly LockSocketDef[] LockSockets =
        {
            new LockSocketDef { Zone = Zone.Modern, Item = "copper-wire", Label = "Copper wire socket", Color = "#ffb347" },
            new LockSocketDef { Zone = Zone.Scifi, Item = "coolant-cell", Label = "Coolant cell socket", Color = "#3fe6ff" },
            new LockSocketDef { Zone = Zone.Fantasy, Item = "mana-dust", Label = "Mana dust socket", Color = "#f0c96a" },
        };
        public const string LockPlaque = "No one gets downstairs until all three agree on the same moment.";
    }
}

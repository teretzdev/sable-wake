// Small engine-free rule modules: inventory, heat, shop, lock, capers and vat.
// Port of src/game/inventory.ts, heat.ts, shop.ts, lock.ts, capers.ts, vat.ts.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public sealed class Stack
    {
        public string Id;
        public int Qty;
    }

    public static class Inventory
    {
        public const int BagSlots = 8;

        public static bool HasItemKind(List<Stack> bag, string kind, Func<string, string> kindOf)
        {
            foreach (var s in bag)
                if (s.Qty > 0 && kindOf(s.Id) == kind) return true;
            return false;
        }

        public static int CountItem(List<Stack> bag, string id)
        {
            foreach (var s in bag) if (s.Id == id) return s.Qty;
            return 0;
        }

        public static bool AddItem(List<Stack> bag, string id, int maxSlots = BagSlots)
        {
            foreach (var s in bag)
            {
                if (s.Id == id)
                {
                    s.Qty++;
                    return true;
                }
            }
            if (bag.Count >= maxSlots) return false;
            bag.Add(new Stack { Id = id, Qty = 1 });
            return true;
        }

        public static bool RemoveItem(List<Stack> bag, string id)
        {
            int idx = bag.FindIndex(s => s.Id == id);
            if (idx < 0) return false;
            bag[idx].Qty--;
            if (bag[idx].Qty <= 0) bag.RemoveAt(idx);
            return true;
        }
    }

    public static class Heat
    {
        public const int HeatMax = 5;
        public const int HeatChaseAt = 3;
        public const int HeatWarrantAt = 5;
        public const int WarrantGameHours = 8;
        public const int ClockHoursPerDay = 24;
        public const double ClockMinutesPerHour = 72.0 / ClockHoursPerDay;
        public const double WarrantMinutes = WarrantGameHours * ClockMinutesPerHour;
        public const double HeatCoolMinutes = 4;
        public const int HeatStealKey = 2;
        public const int HeatUnstableCross = 1;
        public const int HeatTimedCross = 1;
        public const int HeatHandoff = 1;
        public const double GuardCatchRadius = 1.8;
        public const double ShopSafeRadius = 3.0;
        public const double GuardSpeed = 5.2;
        public const double GuardPatrolSpeed = 2.6;
        public const double GuardLingerSeconds = 8;
        public const double HeatFineRate = 0.2;

        public static readonly string[] HeatTitles = { "Calm", "Noticed", "Watched", "Wanted", "Hunted", "Crackdown" };

        public static readonly Dictionary<Zone, string> LawNames = new Dictionary<Zone, string>
        {
            { Zone.Modern, "City Police" }, { Zone.Scifi, "Grid Security" }, { Zone.Fantasy, "Town Watch" },
        };

        public static string HeatTitle(double level)
            => HeatTitles[Math.Max(0, Math.Min(HeatMax, (int)Math.Floor(level)))];

        public static double ClampHeat(double level)
            => Math.Max(0, Math.Min(HeatMax, Math.Floor(level)));

        public static int PatrolCount(bool dark) => dark ? 1 : 2;
    }

    public static class ShopRules
    {
        public static readonly Dictionary<Zone, string> ZoneKeyGate = new Dictionary<Zone, string>
        {
            { Zone.Modern, "B02" }, { Zone.Scifi, "B05" }, { Zone.Fantasy, "B06" },
        };

        public static int ShopRankFor(int jobsDone) => JobsData.RankForJobs(jobsDone);

        public static GateDef ZoneKeyGateFor(Zone zone) => TownData.GateById(ZoneKeyGate[zone]);

        public static JobDef JobForDay(Zone zone, string id, int day)
        {
            foreach (var j in JobsData.GetJobs(zone, day)) if (j.Id == id) return j;
            return null;
        }
    }

    public sealed class DialLockState
    {
        public double Elapsed;
        public bool LockSolved;
        public double LockCooldownUntil;
        public readonly Dictionary<Zone, bool> Sockets = new Dictionary<Zone, bool>
        {
            { Zone.Modern, false }, { Zone.Scifi, false }, { Zone.Fantasy, false },
        };
        public readonly Dictionary<Zone, bool> Keys = new Dictionary<Zone, bool>
        {
            { Zone.Modern, false }, { Zone.Scifi, false }, { Zone.Fantasy, false },
        };
    }

    public static class LockRules
    {
        public static double LockCooldownLeft(DialLockState s) => Math.Max(0, s.LockCooldownUntil - s.Elapsed);

        public static int SocketsFilled(DialLockState s)
        {
            int n = 0;
            foreach (var sock in LabData.LockSockets) if (s.Sockets[sock.Zone]) n++;
            return n;
        }

        public static bool SocketsLoaded(DialLockState s) => SocketsFilled(s) == LabData.LockSockets.Length;

        public static int KeysTurned(DialLockState s)
        {
            int n = 0;
            foreach (var z in Zones.Order) if (s.Keys[z]) n++;
            return n;
        }
    }

    public sealed class CaperProgress
    {
        public CaperStage Caper = CaperStage.Idle;
        public int CaperIndex;
        public readonly Dictionary<Zone, bool> CaperJobs = new Dictionary<Zone, bool>
        {
            { Zone.Modern, false }, { Zone.Scifi, false }, { Zone.Fantasy, false },
        };
        public bool Voucher;
        public int Jars;
        public List<Stack> Bag = new List<Stack>();
    }

    public static class CaperRules
    {
        public static CaperDef CurrentCaper(CaperProgress p)
            => p.CaperIndex >= 0 && p.CaperIndex < LabData.Capers.Length ? LabData.Capers[p.CaperIndex] : LabData.Capers[0];

        public static CaperDef NextCaper(CaperProgress p)
            => p.CaperIndex + 1 < LabData.Capers.Length ? LabData.Capers[p.CaperIndex + 1] : null;

        public static int JobsDoneCount(CaperProgress p)
        {
            int n = 0;
            foreach (var j in CurrentCaper(p).Jobs) if (p.CaperJobs[j.Zone]) n++;
            return n;
        }

        public static bool CaperAllDone(CaperProgress p)
        {
            foreach (var j in CurrentCaper(p).Jobs) if (!p.CaperJobs[j.Zone]) return false;
            return true;
        }

        public static string NextCaperBlockReason(CaperProgress p)
        {
            var next = NextCaper(p);
            if (next == null) return null;
            if (next.Id == "family-recipe")
            {
                if (!p.Voucher) return "needs the Kestrel static voucher from Caper 1 (jammer part)";
                if (Inventory.CountItem(p.Bag, "copper-wire") < 1) return "needs copper wire (Modern shop, $10) for the jammer";
                if (p.Jars < 1) return "needs 1 storm charge in a jar to fill the Night Jar";
            }
            return null;
        }
    }

    public enum VatState { Idle, Busy, Ready, Born }

    public sealed class VatProgress
    {
        public bool Colossus;
        public double? VatReadyAt;
        public double Elapsed;
    }

    public static class Vat
    {
        public static VatState State(VatProgress p)
        {
            if (p.Colossus) return VatState.Born;
            if (p.VatReadyAt == null) return VatState.Idle;
            return p.VatReadyAt.Value > p.Elapsed ? VatState.Busy : VatState.Ready;
        }
    }
}

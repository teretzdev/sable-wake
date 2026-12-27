// Town and shop state and rules. Port of the town/shop logic in src/main.ts and src/ui/shop.ts.
// Engine-free: no UnityEngine types. Views read this state and call these methods.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Breachline.Core
{
    public sealed class TownGateReadiness
    {
        public bool Open;
        public bool Ready;
        public string Status = "";
    }

    public sealed class TownState
    {
        public Zone Zone = Zone.Modern;
        public double Elapsed = 30; // game minutes, same clock as the web game
        public int Day = 1;
        public Dictionary<Zone, int> Currencies = NewMap(150);
        public List<Stack> Bag = new List<Stack>();
        public Dictionary<Zone, int> JobsDone = NewMap(0);
        public Dictionary<Zone, string> ActiveJob = NewTextMap();
        public List<string> CompletedJobIds = new List<string>();
        public Dictionary<Zone, int> KeyHintLevel = NewMap(0);
        public Dictionary<Zone, string> GateHint = NewTextMap();
        public Dictionary<string, double> KeyReadyAt = new Dictionary<string, double>();
        public HashSet<string> KeysTaken = new HashSet<string>();
        public Dictionary<Zone, int> Suspicion = NewMap(0);
        public Dictionary<Zone, double> Heat = NewDoubleMap();
        // Town law state (not saved: guards reset to their patrol starts on load, like the web game).
        public double Health = Clock.MaxHealth;
        public double DownedLeft; // > 0 while downed (R19)
        public double WarrantUntil; // game minute when the cross-zone warrant ends (R8)
        public Dictionary<Zone, double> HeatCool = NewDoubleMap();
        public string ChaseZone = ""; // zone key of the active chase; empty when none
        public int ChaseGuard = -1;
        public double ChaseLinger;
        public string HazardGate = ""; // unstable gate whose hazard hurts now (R16)
        public Dictionary<Zone, TownGuard[]> Guards = new Dictionary<Zone, TownGuard[]>();
        public bool TonicRecipe;
        public int TonicBottles;
        public int TonicDoses;
        public bool TonicHummed;
        public string LastMessage = "";
        public readonly List<string> Log = new List<string>();

        private static Dictionary<Zone, int> NewMap(int value)
        {
            var d = new Dictionary<Zone, int>();
            foreach (var z in Zones.Order) d[z] = value;
            return d;
        }

        private static Dictionary<Zone, double> NewDoubleMap()
        {
            var d = new Dictionary<Zone, double>();
            foreach (var z in Zones.Order) d[z] = 0;
            return d;
        }

        private static Dictionary<Zone, string> NewTextMap()
        {
            var d = new Dictionary<Zone, string>();
            foreach (var z in Zones.Order) d[z] = "";
            return d;
        }

        // The state blob written inside the save file (same shape style as the web save state).
        public string ToStateJson()
        {
            var sb = new StringBuilder();
            sb.Append('{');
            sb.Append("\"zone\":\"").Append(Zones.Key(Zone)).Append("\",");
            sb.Append("\"elapsed\":").Append(Num(Elapsed)).Append(',');
            sb.Append("\"day\":").Append(Day).Append(',');
            sb.Append("\"currencies\":").Append(IntMapJson(Currencies)).Append(',');
            sb.Append("\"bag\":[");
            for (int i = 0; i < Bag.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append("{\"id\":\"").Append(Esc(Bag[i].Id)).Append("\",\"qty\":").Append(Bag[i].Qty).Append('}');
            }
            sb.Append("],");
            sb.Append("\"jobsDone\":").Append(IntMapJson(JobsDone)).Append(',');
            sb.Append("\"activeJob\":{");
            for (int i = 0; i < Zones.Order.Length; i++)
            {
                var z = Zones.Order[i];
                if (i > 0) sb.Append(',');
                string id = ActiveJob.TryGetValue(z, out var cur) ? cur : null;
                sb.Append('"').Append(Zones.Key(z)).Append("\":");
                sb.Append(string.IsNullOrEmpty(id) ? "null" : "\"" + Esc(id) + "\"");
            }
            sb.Append("},");
            sb.Append("\"completedJobIds\":[").Append(StrListJson(CompletedJobIds)).Append("],");
            sb.Append("\"keyHintLevel\":").Append(IntMapJson(KeyHintLevel)).Append(',');
            sb.Append("\"gateHint\":{");
            for (int i = 0; i < Zones.Order.Length; i++)
            {
                var z = Zones.Order[i];
                if (i > 0) sb.Append(',');
                string hint = GateHint.TryGetValue(z, out var cur) ? cur : "";
                sb.Append('"').Append(Zones.Key(z)).Append("\":\"").Append(Esc(hint ?? "")).Append("\"");
            }
            sb.Append("},");
            sb.Append("\"keyReadyAt\":{");
            bool firstKey = true;
            foreach (var kv in KeyReadyAt)
            {
                if (!firstKey) sb.Append(',');
                firstKey = false;
                sb.Append('"').Append(Esc(kv.Key)).Append("\":").Append(Num(kv.Value));
            }
            sb.Append("},");
            sb.Append("\"keysTaken\":[");
            bool firstTaken = true;
            foreach (var id in KeysTaken)
            {
                if (!firstTaken) sb.Append(',');
                firstTaken = false;
                sb.Append('"').Append(Esc(id)).Append('"');
            }
            sb.Append("],");
            sb.Append("\"suspicion\":").Append(IntMapJson(Suspicion)).Append(',');
            sb.Append("\"heat\":{");
            for (int i = 0; i < Zones.Order.Length; i++)
            {
                var z = Zones.Order[i];
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(Zones.Key(z)).Append("\":").Append(Num(Heat.TryGetValue(z, out var hv) ? hv : 0));
            }
            sb.Append("},");
            sb.Append("\"tonic\":{\"recipe\":").Append(TonicRecipe ? "true" : "false")
              .Append(",\"bottles\":").Append(TonicBottles)
              .Append(",\"doses\":").Append(TonicDoses)
              .Append(",\"hummed\":").Append(TonicHummed ? "true" : "false").Append("}}");
            return sb.ToString();
        }

        private static string IntMapJson(Dictionary<Zone, int> map)
        {
            var sb = new StringBuilder();
            sb.Append('{');
            for (int i = 0; i < Zones.Order.Length; i++)
            {
                var z = Zones.Order[i];
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(Zones.Key(z)).Append("\":").Append(map.TryGetValue(z, out var v) ? v : 0);
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static string StrListJson(List<string> list)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(Esc(list[i])).Append('"');
            }
            return sb.ToString();
        }

        private static string Num(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length + 4);
            foreach (char c in s)
            {
                if (c == '"') sb.Append("\\\"");
                else if (c == '\\') sb.Append("\\\\");
                else if (c == '\n') sb.Append("\\n");
                else if (c == '\r') sb.Append("\\r");
                else if (c == '\t') sb.Append("\\t");
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private static void ReadIntMap(Dictionary<string, object> o, Dictionary<Zone, int> map, int lo, int hi)
        {
            foreach (var z in Zones.Order)
            {
                int val = o.GetInt(Zones.Key(z), map[z]);
                map[z] = Math.Max(lo, Math.Min(hi, val));
            }
        }

        // Rebuild a town state from a parsed save state. Missing or bad fields keep defaults.
        public static TownState Parse(object value)
        {
            if (!(value is Dictionary<string, object> v)) return null;
            var s = new TownState();
            if (Zones.TryParse(v.GetStr("zone"), out var zone)) s.Zone = zone;
            double elapsed = v.GetNum("elapsed", 30);
            if (double.IsFinite(elapsed)) s.Elapsed = Math.Max(0, elapsed);
            s.Day = Math.Max(1, v.GetInt("day", Clock.DayNumber(s.Elapsed)));

            ReadIntMap(v.GetObj("currencies"), s.Currencies, 0, 100000000);
            ReadIntMap(v.GetObj("jobsDone"), s.JobsDone, 0, 100000000);
            ReadIntMap(v.GetObj("keyHintLevel"), s.KeyHintLevel, 0, 99);
            ReadIntMap(v.GetObj("suspicion"), s.Suspicion, 0, LabData.SuspicionMax);
            var heatObj = v.GetObj("heat");
            foreach (var z in Zones.Order) s.Heat[z] = Breachline.Core.Heat.ClampHeat(heatObj.GetNum(Zones.Key(z), 0));

            foreach (var item in v.GetArr("bag"))
            {
                if (!(item is Dictionary<string, object> o)) continue;
                string id = o.GetStr("id");
                int qty = o.GetInt("qty", 0);
                if (id.Length == 0 || qty <= 0) continue;
                s.Bag.Add(new Stack { Id = id, Qty = qty });
            }

            var active = v.GetObj("activeJob");
            foreach (var z in Zones.Order)
            {
                string id = active.GetStr(Zones.Key(z));
                s.ActiveJob[z] = id.Length > 0 ? id : null;
            }

            foreach (var o in v.GetArr("completedJobIds"))
            {
                string id = J.Str(o);
                if (id.Length > 0 && !s.CompletedJobIds.Contains(id)) s.CompletedJobIds.Add(id);
            }

            var hints = v.GetObj("gateHint");
            foreach (var z in Zones.Order) s.GateHint[z] = hints.GetStr(Zones.Key(z), "");

            var ready = v.GetObj("keyReadyAt");
            foreach (var kv in ready)
            {
                if (kv.Value is double n && double.IsFinite(n) && n >= 0) s.KeyReadyAt[kv.Key] = n;
            }

            foreach (var o in v.GetArr("keysTaken"))
            {
                string id = J.Str(o);
                if (id.Length > 0) s.KeysTaken.Add(id);
            }

            var tonic = v.GetObj("tonic");
            s.TonicRecipe = tonic.GetBool("recipe");
            s.TonicBottles = Math.Max(0, tonic.GetInt("bottles"));
            s.TonicDoses = Math.Max(0, tonic.GetInt("doses"));
            s.TonicHummed = tonic.GetBool("hummed");
            return s;
        }
    }

    public static class TownRules
    {
        public static void Message(TownState s, string text)
        {
            s.LastMessage = text ?? "";
            s.Log.Add(s.LastMessage);
            while (s.Log.Count > 12) s.Log.RemoveAt(0);
        }

        public static int RankOf(TownState s, Zone zone) => ShopRules.ShopRankFor(s.JobsDone[zone]);

        public static string ShopName(Zone zone) => ShopsData.Shops[zone].Name;

        // ----- Bag and gate checks -----

        public static bool HasItemId(TownState s, string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            return Inventory.CountItem(s.Bag, id) > 0;
        }

        // A key copy works as a spare key for the same gate (rank 2 stock).
        public static string GateKeyInBag(TownState s, GateDef g)
        {
            if (g.KeyItem == null) return null;
            if (HasItemId(s, g.KeyItem)) return g.KeyItem;
            if (ShopsData.KeyCopyForGate.TryGetValue(g.Id, out var copyId) && HasItemId(s, copyId)) return copyId;
            return null;
        }

        public static bool HasGateKey(TownState s, GateDef g) => GateKeyInBag(s, g) != null;

        public static string GateKeyName(TownState s, GateDef g)
        {
            string id = GateKeyInBag(s, g);
            if (id != null) return ShopsData.ItemById(id).Name;
            if (g.KeyItem != null && ShopsData.KeyKinds.TryGetValue(g.KeyItem, out var name)) return name;
            return "key";
        }

        public static string KeyName(GateDef g)
        {
            if (g.KeyItem != null && ShopsData.KeyKinds.TryGetValue(g.KeyItem, out var name)) return name;
            return "key";
        }

        public static string WardName(GateDef g)
        {
            if (g.Ward != null && ShopsData.WardKinds.TryGetValue(g.Ward, out var name)) return name;
            return "ward";
        }

        public static double KeyCooldownLeft(TownState s, GateDef g)
        {
            if (g == null || g.KeyItem == null) return 0;
            double ready = s.KeyReadyAt.TryGetValue(g.KeyItem, out var n) ? n : 0;
            return Math.Max(0, ready - s.Elapsed);
        }

        public static bool HasWard(TownState s, GateDef g)
        {
            if (g.Ward == null) return true;
            return HasItemId(s, g.Ward);
        }

        public static bool HasStabilizer(TownState s)
        {
            foreach (var st in s.Bag)
                if (st.Qty > 0)
                {
                    var item = ShopsData.ItemById(st.Id);
                    if (item != null && item.Kind == "stabilizer") return true;
                }
            return false;
        }

        public static string KeyWhere(GateDef g)
        {
            foreach (var p in WorldData.KeyPickups) if (p.Id == g.KeyItem) return p.Source;
            return "its landmark";
        }

        public static Zone GateOther(TownState s, GateDef g)
        {
            return g.Link[0] == s.Zone ? g.Link[1] : g.Link[0];
        }

        public static bool GateLinked(TownState s, GateDef g)
        {
            return g.Link[0] == s.Zone || g.Link[1] == s.Zone;
        }

        // Web gateReadiness (R11, R14, R15, R16).
        public static TownGateReadiness GateReadinessAt(TownState s, GateDef g)
        {
            if (g.Kind == "timed")
            {
                var st = Clock.GateStatusOf(g, s.Elapsed);
                return new TownGateReadiness
                {
                    Open = st.Open,
                    Ready = st.Open,
                    Status = st.Open ? "OPEN · " + Clock.FormatMMSS(st.Remaining) + " left" : "closed · next in " + Clock.FormatMMSS(st.NextIn),
                };
            }
            if (g.Kind == "keyed")
            {
                if (!HasGateKey(s, g))
                    return new TownGateReadiness { Open = false, Ready = false, Status = "sealed · needs " + KeyName(g) };
                double left = KeyCooldownLeft(s, g);
                if (left > 0)
                    return new TownGateReadiness { Open = false, Ready = false, Status = "key recharging · " + Clock.FormatMMSS(left) };
                return new TownGateReadiness { Open = true, Ready = true, Status = "READY · key: " + GateKeyName(s, g) };
            }
            if (g.Kind == "unstable")
            {
                if (!HasWard(s, g))
                    return new TownGateReadiness
                    {
                        Open = true,
                        Ready = false,
                        Status = "ALWAYS OPEN · hazard: " + g.Hazard + " · needs " + WardName(g) + " (" + Clock.HazardDps.ToString("0.#", CultureInfo.InvariantCulture) + " health/s)",
                    };
                return new TownGateReadiness { Open = true, Ready = true, Status = "ALWAYS OPEN · ward ready (" + g.Hazard + ")" };
            }
            return new TownGateReadiness { Open = false, Ready = false, Status = "crew gate · not in this build" };
        }

        // Web crossBlockReason: null when the player may start crossing.
        public static string CrossBlockReason(TownState s, GateDef g)
        {
            var r = GateReadinessAt(s, g);
            if (g.Kind == "timed" && !r.Open)
                return g.Id + " " + g.Name + " is closed. Next window in " + Clock.FormatMMSS(Clock.GateStatusOf(g, s.Elapsed).NextIn) + ".";
            if (g.Kind == "keyed" && !HasGateKey(s, g))
                return g.Id + " " + g.Name + " is sealed. You need the " + KeyName(g) + " (" + KeyWhere(g) + ").";
            if (g.Kind == "keyed" && KeyCooldownLeft(s, g) > 0)
                return g.Id + " " + g.Name + ": the " + GateKeyName(s, g) + " is recharging (" + Clock.FormatMMSS(KeyCooldownLeft(s, g)) + " left).";
            if (!HasStabilizer(s))
                return "You need a stabilizer to cross. Buy one at the Market shop (L5).";
            return null;
        }

        public static string PromptForGate(TownState s, GateDef g)
        {
            var r = GateReadinessAt(s, g);
            Zone other = GateOther(s, g);
            if (g.Kind == "timed" && !r.Open)
                return g.Id + " " + g.Name + " is closed — next window in " + Clock.FormatMMSS(Clock.GateStatusOf(g, s.Elapsed).NextIn);
            if (g.Kind == "keyed" && !HasGateKey(s, g))
                return g.Id + " " + g.Name + " is sealed — needs the " + KeyName(g) + " (" + KeyWhere(g) + ")";
            if (g.Kind == "keyed" && KeyCooldownLeft(s, g) > 0)
                return g.Id + " " + g.Name + " — " + GateKeyName(s, g) + " recharging (" + Clock.FormatMMSS(KeyCooldownLeft(s, g)) + " left)";
            if (!HasStabilizer(s))
                return g.Id + " " + g.Name + " is OPEN — you need a stabilizer (sold at the Market shop)";
            if (g.Kind == "unstable" && !HasWard(s, g))
                return "E — Cross " + g.Id + " " + g.Name + " → " + Zones.Title(other) + " (no " + WardName(g) + ": " + g.Hazard + " hurts on the far side)";
            string suffix = g.Kind == "timed"
                ? Clock.FormatMMSS(Clock.GateStatusOf(g, s.Elapsed).Remaining) + " left"
                : g.Kind == "keyed"
                    ? "key: " + KeyName(g) + " · recharges " + Clock.KeyRechargeMinutes.ToString("0", CultureInfo.InvariantCulture) + " min"
                    : g.Hazard + " blocked by " + WardName(g);
            return "E — Cross " + g.Id + " " + g.Name + " → " + Zones.Title(other) + " (" + suffix + ")";
        }

        // ----- Heat (R8: local heat, warrant, cooling and chases live in TownLaw) -----
        public static bool AddHeat(TownState s, Zone zone, double amount, string why)
        {
            return TownLaw.AddHeat(s, zone, amount, why);
        }

        public static bool AddSuspicion(TownState s, Zone zone, int delta, string why)
        {
            int before = s.Suspicion[zone];
            int after = Math.Max(0, Math.Min(LabData.SuspicionMax, before + delta));
            s.Suspicion[zone] = after;
            Message(s, "Suspicion " + Zones.Title(zone) + " " + before + " → " + after + " (" + LabData.SuspicionTitle(after) + "): " + why + ".");
            return after != before;
        }

        // ----- Clock and day turnover -----
        public static void Tick(TownState s, double dt)
        {
            if (dt <= 0) return;
            s.Elapsed += dt;
            SyncDay(s);
        }

        public static void SyncDay(TownState s)
        {
            int d = Clock.DayNumber(s.Elapsed);
            if (d == s.Day) return;
            s.Day = d;
            bool hadActive = false;
            foreach (var z in Zones.Order)
            {
                if (!string.IsNullOrEmpty(s.ActiveJob[z])) hadActive = true;
                s.ActiveJob[z] = null;
            }
            Message(s, "Day " + d + ": shop job boards turned over." + (hadActive ? " Your active job was dropped." : ""));
        }

        // ----- Key pickups in town (R15) -----
        public static bool TakeKey(TownState s, string keyId)
        {
            KeyPickupDef pickup = null;
            foreach (var p in WorldData.KeyPickups) if (p.Id == keyId) { pickup = p; break; }
            if (pickup == null || pickup.Zone != s.Zone || s.KeysTaken.Contains(keyId)) return false;
            if (!Inventory.AddItem(s.Bag, keyId))
            {
                Message(s, "Bag is full (8 slots).");
                return false;
            }
            s.KeysTaken.Add(keyId);
            string gate = keyId == "keycard" ? "B02" : keyId == "cipher" ? "B05" : "B06";
            Message(s, "Took the " + pickup.Name + " from the " + pickup.Source + " (opens " + gate + ").");
            AddHeat(s, s.Zone, Heat.HeatStealKey, "you took the zone key from its landmark");
            return true;
        }

        public static KeyPickupDef NearestKey(TownState s, double x, double z, double maxDist = 2.7)
        {
            KeyPickupDef best = null;
            double bestD = maxDist;
            foreach (var p in WorldData.KeyPickups)
            {
                if (p.Zone != s.Zone || s.KeysTaken.Contains(p.Id)) continue;
                double d = Math.Sqrt((x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z));
                if (d < bestD) { bestD = d; best = p; }
            }
            return best;
        }

        public static GateDef NearestGate(TownState s, double x, double z, double maxDist = 4.4)
        {
            GateDef best = null;
            double bestD = maxDist;
            foreach (var g in TownData.Gates)
            {
                if (!GateLinked(s, g)) continue;
                var p = WorldData.GatePos[g.Id];
                double d = Math.Sqrt((x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z));
                if (d < bestD) { bestD = d; best = g; }
            }
            return best;
        }

        public static bool IsNearShop(TownState s, double x, double z, double radius = 3.1)
        {
            var p = WorldData.LandmarkPos["shop"];
            return Math.Sqrt((x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z)) < radius;
        }

        // ----- Gate crossing (R11, R13, R14, R15, R16) -----
        public static void CompleteJobsForGate(TownState s, string gateId)
        {
            foreach (var z in Zones.Order)
            {
                string id = s.ActiveJob[z];
                if (string.IsNullOrEmpty(id)) continue;
                var job = ShopRules.JobForDay(z, id, s.Day);
                if (job == null || job.GateId != gateId) continue;
                s.ActiveJob[z] = null;
                if (!s.CompletedJobIds.Contains(id)) s.CompletedJobIds.Add(id);
                s.JobsDone[z]++;
                int before = ShopRules.ShopRankFor(s.JobsDone[z] - 1);
                int after = ShopRules.ShopRankFor(s.JobsDone[z]);
                s.Currencies[z] += job.Reward;
                Message(s, "Job done for " + ShopsData.Shops[z].Name + ": " + job.Title + ". Paid " + ShopsData.MoneyLabel(z, job.Reward) +
                    ". (" + s.JobsDone[z] + " job" + (s.JobsDone[z] == 1 ? "" : "s") + " done)");
                if (after > before)
                    Message(s, ShopsData.Shops[z].Name + ": Rank " + after + " — " + JobsData.RankTitles[after] + "! New stock and services are open.");
            }
        }

        // Finish a crossing after the 4 s channel. Returns the zone the player arrives in, or null if blocked.
        public static Zone? CompleteCrossing(TownState s, GateDef g)
        {
            if (g == null || CrossBlockReason(s, g) != null) return null;
            if (g.Kind == "keyed" && g.KeyItem != null)
            {
                s.KeyReadyAt[g.KeyItem] = s.Elapsed + Clock.KeyRechargeMinutes;
                Message(s, KeyName(g) + " used. It recharges in " + Clock.KeyRechargeMinutes.ToString("0", CultureInfo.InvariantCulture) + " min (R15).");
            }
            Zone from = s.Zone;
            Zone other = GateOther(s, g);
            s.Zone = other;
            Message(s, "You cross " + g.Id + " " + g.Name + ": " + Zones.Title(from) + " → " + Zones.Title(other) + ".");
            if (g.Kind == "unstable") AddHeat(s, other, Heat.HeatUnstableCross, "you crossed " + g.Id + " in the open");
            else if (g.Kind == "timed") AddHeat(s, other, Heat.HeatTimedCross, "you crossed " + g.Id + " in its public window");
            CompleteJobsForGate(s, g.Id);
            return other;
        }

        // ----- Shop actions -----

        public static bool BuyItem(TownState s, string id)
        {
            var item = ShopsData.ItemById(id);
            Zone zone = s.Zone;
            if (item == null || item.Kind == "key" || item.Zone != zone || item.Rank > RankOf(s, zone)) return false;
            if (s.Currencies[zone] < item.Price) return false;
            if (!Inventory.AddItem(s.Bag, id))
            {
                Message(s, "Bag is full (8 slots).");
                return false;
            }
            s.Currencies[zone] -= item.Price;
            Message(s, "Bought " + item.Name + " for " + ShopsData.MoneyLabel(zone, item.Price) + ".");
            return true;
        }

        public static bool SellResource(TownState s, string id)
        {
            var item = ShopsData.ItemById(id);
            Zone zone = s.Zone;
            if (item == null || item.Kind != "resource" || item.Zone == zone) return false;
            if (Inventory.CountItem(s.Bag, id) <= 0) return false;
            Inventory.RemoveItem(s.Bag, id);
            s.Currencies[zone] += ShopsData.SellResourcePrice;
            Message(s, "Sold 1 " + item.Name + " for " + ShopsData.MoneyLabel(zone, ShopsData.SellResourcePrice) + ".");
            return true;
        }

        public static bool Exchange(TownState s, Zone from, Zone to)
        {
            if (from == to || s.Currencies[from] < ShopsData.ExchangeAmount) return false;
            int outAmount = (int)Math.Floor(ShopsData.ExchangeAmount * (1 - ShopsData.ExchangeFee));
            s.Currencies[from] -= ShopsData.ExchangeAmount;
            s.Currencies[to] += outAmount;
            Message(s, "Exchanged " + ShopsData.ExchangeAmount + " " + ShopsData.Shops[from].Unit + " → " + outAmount + " " + ShopsData.Shops[to].Unit + ". Fee 10%.");
            return true;
        }

        public static bool TakeJob(TownState s, string id)
        {
            Zone zone = s.Zone;
            JobDef job = null;
            foreach (var j in JobsData.GetJobs(zone, s.Day)) if (j.Id == id) { job = j; break; }
            if (job == null || s.CompletedJobIds.Contains(id)) return false;
            if (!string.IsNullOrEmpty(s.ActiveJob[zone]))
            {
                Message(s, "You already have an active job from " + ShopName(zone) + ". Finish it or drop it first.");
                return false;
            }
            s.ActiveJob[zone] = id;
            Message(s, "Job taken (" + ShopName(zone) + "): " + job.Title + " — cross " + job.GateName + ". Pay " + ShopsData.MoneyLabel(zone, job.Reward) + ".");
            return true;
        }

        public static bool DropJob(TownState s)
        {
            Zone zone = s.Zone;
            string id = s.ActiveJob[zone];
            if (string.IsNullOrEmpty(id)) return false;
            var job = ShopRules.JobForDay(zone, id, s.Day);
            s.ActiveJob[zone] = null;
            Message(s, "Dropped job (" + ShopName(zone) + "): " + (job != null ? job.Title : "job") + ". It is still on the board today.");
            return true;
        }

        public static bool RechargeKeyNow(TownState s)
        {
            Zone zone = s.Zone;
            if (RankOf(s, zone) < 3) return false;
            var g = ShopRules.ZoneKeyGateFor(zone);
            if (g == null || g.KeyItem == null) return false;
            if (KeyCooldownLeft(s, g) <= 0)
            {
                Message(s, "No key is recharging at " + ShopName(zone) + ".");
                return false;
            }
            if (s.Currencies[zone] < ShopsData.KeyRechargePrice) return false;
            s.Currencies[zone] -= ShopsData.KeyRechargePrice;
            s.KeyReadyAt[g.KeyItem] = 0;
            Message(s, "Paid " + ShopsData.MoneyLabel(zone, ShopsData.KeyRechargePrice) + ": the " + KeyName(g) + " is charged again (Rank 3 service).");
            return true;
        }

        public static string NextTimedGateHint(TownState s, Zone zone)
        {
            GateDef openGate = null;
            double openLeft = double.MaxValue;
            GateDef nextGate = null;
            double nextIn = double.MaxValue;
            foreach (var g in TownData.Gates)
            {
                if (g.Kind != "timed" || (g.Link[0] != zone && g.Link[1] != zone)) continue;
                var st = Clock.GateStatusOf(g, s.Elapsed);
                if (st.Open && st.Remaining < openLeft) { openGate = g; openLeft = st.Remaining; }
                if (!st.Open && st.NextIn < nextIn) { nextGate = g; nextIn = st.NextIn; }
            }
            if (openGate != null) return openGate.Id + " " + openGate.Name + " is open now: " + Clock.FormatMMSS(openLeft) + " left.";
            if (nextGate == null) return "No timed gate in this zone.";
            return "Next timed gate here: " + nextGate.Id + " " + nextGate.Name + ", opens in " + Clock.FormatMMSS(nextIn) + ".";
        }

        public static bool BuyKeyHint(TownState s)
        {
            Zone zone = s.Zone;
            if (RankOf(s, zone) < 2) return false;
            var steps = JobsData.KeyHints[zone];
            int i = s.KeyHintLevel[zone];
            if (i >= steps.Length) return false;
            if (s.Currencies[zone] < ShopsData.HintPrice) return false;
            s.Currencies[zone] -= ShopsData.HintPrice;
            s.KeyHintLevel[zone] = i + 1;
            Message(s, "Hint (" + ShopsData.MoneyLabel(zone, ShopsData.HintPrice) + ") step " + (i + 1) + "/" + steps.Length + ": " + steps[i]);
            return true;
        }

        public static bool BuyGateHint(TownState s)
        {
            Zone zone = s.Zone;
            if (RankOf(s, zone) < 2) return false;
            if (s.Currencies[zone] < ShopsData.HintPrice) return false;
            s.Currencies[zone] -= ShopsData.HintPrice;
            string text = NextTimedGateHint(s, zone);
            s.GateHint[zone] = text;
            Message(s, "Hint (" + ShopsData.MoneyLabel(zone, ShopsData.HintPrice) + "): " + text);
            return true;
        }

        // pay: true = money, false = three tonic bottles.
        public static bool CharityDay(TownState s, bool payMoney)
        {
            Zone zone = s.Zone;
            if (s.Suspicion[zone] <= 0)
            {
                Message(s, "No Suspicion to lower in " + Zones.Title(zone) + ".");
                return false;
            }
            if (payMoney)
            {
                if (s.Currencies[zone] < LabData.CharityCost) return false;
                s.Currencies[zone] -= LabData.CharityCost;
                AddSuspicion(s, zone, -1, "charity day (" + ShopsData.MoneyLabel(zone, LabData.CharityCost) + ")");
            }
            else
            {
                if (!s.TonicRecipe || s.TonicBottles < ShopsData.TonicBatch) return false;
                s.TonicBottles -= ShopsData.TonicBatch;
                AddSuspicion(s, zone, -1, "charity day (" + ShopsData.TonicBatch + " Marrow Tonic bottles)");
            }
            return true;
        }

        public static bool BrewTonic(TownState s)
        {
            if (!s.TonicRecipe) return false;
            Zone zone = s.Zone;
            if (s.Currencies[zone] < ShopsData.TonicBatchCost) return false;
            s.Currencies[zone] -= ShopsData.TonicBatchCost;
            s.TonicBottles += ShopsData.TonicBatch;
            Message(s, "You bottle a Marrow Tonic batch: " + ShopsData.TonicBatch + " bottles for " + ShopsData.MoneyLabel(zone, ShopsData.TonicBatchCost) + ".");
            return true;
        }

        public static bool SellTonic(TownState s)
        {
            if (!s.TonicRecipe || s.TonicBottles <= 0) return false;
            Zone zone = s.Zone;
            s.TonicBottles -= 1;
            s.Currencies[zone] += ShopsData.TonicPrice;
            s.TonicDoses += 1;
            Message(s, "Sold 1 Marrow Tonic for " + ShopsData.MoneyLabel(zone, ShopsData.TonicPrice) + " (bottle " + s.TonicDoses + " sold or given).");
            if (s.TonicDoses >= ShopsData.TonicHumAt && !s.TonicHummed)
            {
                s.TonicHummed = true;
                Message(s, "The 10th bottle hums the Doctor's laugh. Auditor Halden Vex hears it through her Kestrel monitoring contract, which covers all three layers. (Caper 4 hook.)");
            }
            return true;
        }

        public static bool WaitAtShop(TownState s, bool toStorm)
        {
            double before = s.Elapsed;
            s.Elapsed = toStorm ? Clock.NextStormWindow(s.Elapsed) : Clock.NextDusk(s.Elapsed);
            double waited = s.Elapsed - before;
            SyncDay(s);
            Message(s, "You wait " + Math.Round(waited).ToString("0", CultureInfo.InvariantCulture) + " game minutes. Time is now " +
                Clock.FormatDayClock(s.Elapsed) + " (" + (Clock.IsDark(s.Elapsed) ? "dark" : "light") + ").");
            return true;
        }

        public static string NextRankText(TownState s, Zone zone)
        {
            int rank = RankOf(s, zone);
            int done = s.JobsDone[zone];
            if (rank == 1)
            {
                int n = Math.Max(0, JobsData.Rank2Jobs - done);
                return n + " more job" + (n == 1 ? "" : "s") + " to Rank 2 — " + JobsData.RankTitles[2];
            }
            if (rank == 2)
            {
                int n = Math.Max(0, JobsData.Rank3Jobs - done);
                return n + " more job" + (n == 1 ? "" : "s") + " to Rank 3 — " + JobsData.RankTitles[3] + " (or one crew-gate job)";
            }
            return "top rank at this shop";
        }

        public static List<ItemDef> StockFor(Zone zone)
        {
            var list = new List<ItemDef>();
            foreach (var item in ShopsData.Items)
                if (item.Zone == zone && item.Kind != "key") list.Add(item);
            list.Sort((a, b) =>
            {
                int ka = Array.IndexOf(ShopsData.KindOrder, a.Kind);
                int kb = Array.IndexOf(ShopsData.KindOrder, b.Kind);
                if (ka != kb) return ka.CompareTo(kb);
                return a.Price.CompareTo(b.Price);
            });
            return list;
        }
    }
}

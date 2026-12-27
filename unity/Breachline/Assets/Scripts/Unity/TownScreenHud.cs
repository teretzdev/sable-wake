// Town overworld HUD: layer header, wallet, rank, job, heat, minimap, log and the interaction prompt.

using Breachline.Core;
using UnityEngine;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed partial class TownScreen
    {
        public void OnGUI()
        {
            if (_root == null) return;
            var s = _game.Town;
            float w = Screen.width, h = Screen.height;
            var pal = Palettes.All[s.Zone];
            DrawTownHeader(s, pal);
            DrawTownMinimap(s, pal, new Rect(w - 270f, 16f, 254f, 254f));
            if (GuiKit.Btn(new Rect(w - 270f, 278f, 254f, 36f), "BACK TO CAMP", 14))
            {
                _game.ShowCamp();
                return;
            }
            GuiKit.Text(new Rect(w - 270f, 320f, 254f, 36f), "Shop: " + ShopsData.Shops[s.Zone].Name + " (marked on the map)", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            DrawTownLog(s, h);
            DrawTownPrompt(s, w, h);
        }

        private void DrawTownHeader(TownState s, ZonePalette pal)
        {
            var rr = new Rect(16f, 16f, 404f, 248f);
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.9f), Pal.Line);
            float x = rr.x + 16f, y = rr.y + 10f, tw = rr.width - 32f;
            GuiKit.Text(new Rect(x, y, tw, 34f), pal.Title, 28, Pal.Hex(pal.Accent), TextAnchor.UpperLeft, true);
            y += 34f;
            GuiKit.Text(new Rect(x, y, tw, 18f), pal.Subtitle, 12, Pal.TextDim);
            y += 22f;
            bool dark = pal.FixedNight || Clock.IsDark(s.Elapsed);
            bool storm = Clock.StormWindowAt(s.Zone, s.Elapsed);
            GuiKit.Text(new Rect(x, y, 200f, 26f), "Day " + s.Day + "  ·  " + Clock.FormatDayClock(s.Elapsed), 20, Pal.TextMain, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(rr.x + rr.width - 96f, y + 2f, 80f, 22f), storm ? "STORM" : dark ? "DARK" : "LIGHT", 15, storm ? Pal.Bad : dark ? Pal.Cyan : Pal.Accent, TextAnchor.UpperRight, true);
            y += 30f;
            int rank = TownRules.RankOf(s, s.Zone);
            GuiKit.Text(new Rect(x, y, 210f, 20f), "Wallet  " + ShopsData.MoneyLabel(s.Zone, s.Currencies[s.Zone]), 15, Pal.TextMain, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(rr.x + rr.width - 150f, y, 134f, 20f), "Bag " + s.Bag.Count + " / " + Inventory.BagSlots, 14, Pal.TextDim, TextAnchor.UpperRight);
            y += 22f;
            GuiKit.Text(new Rect(x, y, tw, 20f), "Rank " + rank + " — " + JobsData.RankTitles[rank] + "  ·  " + s.JobsDone[s.Zone] + " job" + (s.JobsDone[s.Zone] == 1 ? "" : "s") + " done", 13, Pal.TextDim);
            y += 21f;
            string jobLine = "Job: none — take one at the shop";
            string activeId = s.ActiveJob[s.Zone];
            if (!string.IsNullOrEmpty(activeId))
            {
                var job = ShopRules.JobForDay(s.Zone, activeId, s.Day);
                if (job != null) jobLine = "Job: " + job.Title + " → cross " + job.GateName + " (" + ShopsData.MoneyLabel(s.Zone, job.Reward) + ")";
            }
            GuiKit.Text(new Rect(x, y, tw, 20f), jobLine, 13, string.IsNullOrEmpty(activeId) ? Pal.TextDim : Pal.Cyan);
            y += 24f;
            // Health (R16 hazard damage, R19 downed, R20 wake at full health).
            bool isDowned = s.DownedLeft > 0;
            Color hpColor = isDowned ? Pal.Bad : s.Health <= 30 ? Pal.Warn : Pal.Good;
            GuiKit.Text(new Rect(x, y, 150f, 20f), "HEALTH — " + (isDowned ? "DOWNED" : System.Math.Ceiling(s.Health).ToString("0") + " / " + Clock.MaxHealth.ToString("0")), 13, hpColor, TextAnchor.UpperLeft, true);
            GuiKit.Bar(new Rect(x + 130f, y + 5f, 200f, 10f), (float)(s.Health / Clock.MaxHealth), hpColor, Pal.PanelLight);
            y += 22f;
            double heat = s.Heat.TryGetValue(s.Zone, out var hv) ? hv : 0;
            Color heatColor = heat >= 4 ? Pal.Bad : heat >= 3 ? Pal.Warn : Pal.TextDim;
            GuiKit.Text(new Rect(x, y, 150f, 20f), "HEAT — " + Heat.HeatTitle(heat), 13, heatColor, TextAnchor.UpperLeft, true);
            GuiKit.Bar(new Rect(x + 130f, y + 5f, 200f, 10f), (float)(heat / Heat.HeatMax), heatColor, Pal.PanelLight);
            y += 20f;
            // Warrant (R8) and chase (R8, R22) lines, or the law name and the bag.
            string lawLine;
            Color lawColor = Pal.TextDim;
            if (TownLaw.WarrantActive(s))
            {
                lawLine = "CROSS-ZONE WARRANT · " + Clock.FormatMMSS(System.Math.Max(0, s.WarrantUntil - s.Elapsed)) + " left";
                lawColor = Pal.Bad;
            }
            else if (s.ChaseZone == Zones.Key(s.Zone))
            {
                lawLine = "CHASE — the " + TownLaw.LawName(s.Zone) + " want you. Reach the shop or leave the layer (R8, R22).";
                lawColor = Pal.Bad;
            }
            else
            {
                lawLine = "Law: " + TownLaw.LawName(s.Zone) + "  ·  " + (s.Bag.Count > 0 ? BagLine(s) : "Bag empty");
            }
            GuiKit.Text(new Rect(x, y, tw, 34f), lawLine, 12, lawColor, TextAnchor.UpperLeft, false, true);
        }

        private static string BagLine(TownState s)
        {
            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < s.Bag.Count && i < 4; i++)
            {
                var it = ShopsData.ItemById(s.Bag[i].Id);
                string name = it != null ? it.Name : s.Bag[i].Id;
                parts.Add(s.Bag[i].Qty > 1 ? name + " ×" + s.Bag[i].Qty : name);
            }
            if (s.Bag.Count > 4) parts.Add("+" + (s.Bag.Count - 4) + " more");
            return string.Join(", ", parts.ToArray());
        }

        private void DrawTownMinimap(TownState s, ZonePalette pal, Rect r)
        {
            GuiKit.Panel(r, Pal.A(Pal.Panel, 0.9f), Pal.Line);
            float pad = 8f;
            float mw = r.width - pad * 2f;
            float mh = r.height - pad * 2f - 14f;
            float x0 = r.x + pad, y0 = r.y + pad;
            float SX(double mapX) => x0 + (float)(mapX / 1600.0) * mw;
            float SY(double mapY) => y0 + (float)(mapY / 1150.0) * mh;
            Rect MR(double mx, double my, double ww, double hh) => new Rect(SX(mx), SY(my), (float)(ww / 1600.0) * mw, (float)(hh / 1150.0) * mh);

            Color water = Pal.Hex(pal.WaterFill);
            Color waterEdge = Pal.Hex(pal.WaterEdge);
            foreach (var wr in new[] { MR(40, 536, 1280, 112), MR(1296, 60, 304, 1020) })
            {
                GuiKit.Fill(wr, water);
                GuiKit.Frame(wr, waterEdge, 1f);
            }
            for (int i = 0; i < TownData.Districts.Length; i++)
            {
                var d = TownData.Districts[i];
                var dr = MR(d.Rect.X, d.Rect.Y, d.Rect.W, d.Rect.H);
                GuiKit.Fill(dr, Pal.A(Pal.Hex(pal.DistrictFills[i % pal.DistrictFills.Length]), 0.9f));
                GuiKit.Frame(dr, Pal.Hex(pal.DistrictStroke), 1f);
            }
            GuiKit.Fill(MR(TownData.Bridge.X, TownData.Bridge.Y, TownData.Bridge.W, TownData.Bridge.H), Pal.Hex(pal.RoadFill));
            // Gates for this layer.
            foreach (var g in TownData.Gates)
            {
                if (!TownRules.GateLinked(s, g)) continue;
                float gx = SX(g.Badge != null ? g.Badge[0] : g.Pos[0]);
                float gy = SY(g.Badge != null ? g.Badge[1] : g.Pos[1]);
                Color gc = g.Kind == "timed" ? Pal.Hex(pal.TimedFill) : g.Kind == "keyed" ? Pal.Accent : Pal.Bad;
                GuiKit.Fill(new Rect(gx - 3f, gy - 3f, 6f, 6f), gc);
                GuiKit.Frame(new Rect(gx - 4f, gy - 4f, 8f, 8f), Pal.Bg);
            }
            // Shop.
            var shop = WorldData.LandmarkPos["shop"];
            float sx = SX(shop.X / WorldData.Scale + WorldData.Cx);
            float sy = SY(shop.Z / WorldData.Scale + WorldData.Cy);
            GuiKit.Fill(new Rect(sx - 4f, sy - 4f, 8f, 8f), Pal.Hex(pal.ShopFill));
            GuiKit.Frame(new Rect(sx - 5f, sy - 5f, 10f, 10f), Pal.Bg);
            // Keys in this layer.
            foreach (var kp in WorldData.KeyPickups)
            {
                if (kp.Zone != s.Zone || s.KeysTaken.Contains(kp.Id)) continue;
                float kx = SX(kp.X / WorldData.Scale + WorldData.Cx);
                float ky = SY(kp.Z / WorldData.Scale + WorldData.Cy);
                GuiKit.Fill(new Rect(kx - 2.5f, ky - 2.5f, 5f, 5f), Pal.Hex(kp.Color));
            }
            // Guards in this layer (R8): orange on patrol, red while chasing.
            var units = TownLaw.GuardsFor(s, s.Zone);
            for (int i = 0; i < units.Length; i++)
            {
                if (!units[i].Active) continue;
                float ux = SX(units[i].X / WorldData.Scale + WorldData.Cx);
                float uy = SY(units[i].Z / WorldData.Scale + WorldData.Cy);
                GuiKit.Fill(new Rect(ux - 3f, uy - 3f, 6f, 6f), units[i].Alert ? Pal.Bad : Pal.Warn);
                GuiKit.Frame(new Rect(ux - 4f, uy - 4f, 8f, 8f), Pal.Bg);
            }
            // Player.
            float px = SX(_x / WorldData.Scale + WorldData.Cx);
            float py = SY(_z / WorldData.Scale + WorldData.Cy);
            GuiKit.Fill(new Rect(px - 3.5f, py - 3.5f, 7f, 7f), Pal.Cyan);
            GuiKit.Frame(new Rect(px - 4.5f, py - 4.5f, 9f, 9f), Pal.Bg);
            GuiKit.Text(new Rect(r.x, r.y + r.height - 22f, r.width, 18f), "N ^ · square = shop · dot = gate · orange = guard", 11, Pal.TextDim, TextAnchor.UpperCenter);
        }

        private void DrawTownLog(TownState s, float h)
        {
            var rr = new Rect(16f, h - 148f, 600f, 132f);
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.9f), Pal.Line);
            GuiKit.Text(new Rect(rr.x + 14f, rr.y + 8f, 200f, 18f), "LOG", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(rr.x + rr.width - 254f, rr.y + 8f, 240f, 18f), "WASD move · ←/→ turn camera · E interact", 12, Pal.TextDim, TextAnchor.UpperRight);
            int count = s.Log.Count;
            int first = Mathf.Max(0, count - 4);
            float y = rr.y + 30f;
            if (count == 0)
            {
                GuiKit.Text(new Rect(rr.x + 14f, y, rr.width - 28f, 40f),
                    "You wake in Grayhaven. The breacher shop " + ShopsData.Shops[s.Zone].Name + " is across the bridge to the south. Gates connect the three layers.",
                    13, Pal.TextMain, TextAnchor.UpperLeft, false, true);
            }
            else
            {
                for (int i = first; i < count; i++)
                {
                    GuiKit.Text(new Rect(rr.x + 14f, y, rr.width - 28f, 20f), s.Log[i], 13, i == count - 1 ? Pal.TextMain : Pal.TextDim);
                    y += 21f;
                }
            }
        }

        private void DrawTownPrompt(TownState s, float w, float h)
        {
            // Downed (R19–R20): no teammate nearby; you wake at the shop after 30 s.
            if (s.DownedLeft > 0)
            {
                var dr = new Rect(w * 0.5f - 320f, h - 96f, 640f, 58f);
                GuiKit.Panel(dr, Pal.A(Pal.Hex("#1a0b0b"), 0.94f), Pal.Bad);
                GuiKit.Text(new Rect(dr.x + 10f, dr.y + 2f, dr.width - 20f, 26f),
                    "DOWNED — no teammate nearby. You wake at the shop in " + Mathf.Max(0f, (float)s.DownedLeft).ToString("0.0") + " s",
                    16, Pal.Bad, TextAnchor.MiddleCenter, true);
                GuiKit.Bar(new Rect(dr.x + 24f, dr.y + 38f, dr.width - 48f, 8f),
                    1f - (float)s.DownedLeft / (float)Clock.DownedSeconds, Pal.Bad, Pal.PanelLight);
                return;
            }
            // Hazard warning (R16): an unstable gate hurts without its ward.
            if (s.HazardGate.Length > 0)
            {
                GateDef hz = TownData.GateById(s.HazardGate);
                if (hz != null)
                {
                    var hr = new Rect(w * 0.5f - 320f, 78f, 640f, 40f);
                    GuiKit.Panel(hr, Pal.A(Pal.Hex("#2a1508"), 0.94f), Pal.Warn);
                    GuiKit.Text(new Rect(hr.x + 10f, hr.y, hr.width - 20f, hr.height),
                        "HAZARD: " + hz.Hazard + " — no " + TownRules.WardName(hz) + " · −" + Clock.HazardDps.ToString("0.#") + " health/s",
                        14, Pal.Warn, TextAnchor.MiddleCenter, true);
                }
            }
            var rr = new Rect(w * 0.5f - 320f, h - 84f, 640f, 46f);
            if (_channelGate != null)
            {
                GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.92f), Pal.Accent);
                GuiKit.Text(new Rect(rr.x, rr.y + 2f, rr.width, 24f),
                    "Crossing " + _channelGate.Id + " " + _channelGate.Name + " — stand still (" + Mathf.Max(0f, _channelLeft).ToString("0.0") + " s)",
                    16, Pal.TextMain, TextAnchor.MiddleCenter, true);
                GuiKit.Bar(new Rect(rr.x + 24f, rr.y + 31f, rr.width - 48f, 8f), 1f - _channelLeft / ChannelSeconds, Pal.Good, Pal.PanelLight);
                return;
            }
            string prompt = PromptText(s);
            if (prompt != null)
            {
                GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.92f), Pal.Accent);
                GuiKit.Text(new Rect(rr.x + 10f, rr.y, rr.width - 20f, rr.height), prompt, 15, Pal.TextMain, TextAnchor.MiddleCenter, true);
            }
            else
            {
                GuiKit.Text(new Rect(rr.x, rr.y + 10f, rr.width, 24f), "Walk to the shop, a key crystal or a gate", 14, Pal.TextDim, TextAnchor.MiddleCenter);
            }
        }
    }
}

// Shop screen IMGUI: header, wallet, tabs (Jobs, Stock, Hints, Services, Trade and Wait),
// row actions and the message footer. Port of src/ui/shop.ts in a tabbed layout.

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;
using Rect = UnityEngine.Rect;

namespace Breachline.UnityRuntime
{
    public sealed partial class ShopScreen
    {
        public void OnGUI()
        {
            if (_root == null) return;
            var s = _game.Town;
            float w = Screen.width, h = Screen.height;
            var pal = Palettes.All[s.Zone];
            var shop = ShopsData.Shops[s.Zone];
            int rank = TownRules.RankOf(s, s.Zone);

            float pw = w > 1060f ? Mathf.Min(840f, w - 380f) : w - 32f;
            var rr = new Rect(16f, 16f, pw, h - 32f);
            GuiKit.Panel(rr, Pal.A(Pal.Panel, 0.95f), Pal.Line);
            float x = rr.x + 16f, y = rr.y + 10f, tw = rr.width - 32f;

            GuiKit.Text(new Rect(x, y, tw - 160f, 18f), "BREACHER SHOP  ·  SAFE SPOT  ·  " + pal.Title, 12, Pal.Cyan, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(x, y + 16f, tw - 160f, 36f), shop.Name.ToUpper(), 28, Pal.Accent, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(x, y + 52f, tw - 160f, 20f), shop.Keeper + "  ·  " + shop.Front, 13, Pal.TextMain);
            GuiKit.Text(new Rect(x, y + 72f, tw - 160f, 18f), shop.Look + "  ·  Voice: " + shop.Voice, 12, Pal.TextDim);
            if (GuiKit.Btn(new Rect(rr.x + rr.width - 140f, rr.y + 12f, 124f, 38f), "BACK  (Esc)", 14))
            {
                _game.CloseShop();
                return;
            }
            y += 96f;
            GuiKit.Text(new Rect(x, y, tw, 20f),
                "Rank " + rank + " — " + JobsData.RankTitles[rank] + "  ·  " + s.JobsDone[s.Zone] + " job" + (s.JobsDone[s.Zone] == 1 ? "" : "s") + " done  ·  " + TownRules.NextRankText(s, s.Zone),
                13, Pal.TextMain, TextAnchor.UpperLeft, true);
            y += 24f;
            float wx = x;
            foreach (var z in Zones.Order)
            {
                bool cur = z == s.Zone;
                GuiKit.Text(new Rect(wx, y, 180f, 20f), Zones.Title(z) + ": " + ShopsData.MoneyLabel(z, s.Currencies[z]), 13, cur ? Pal.Accent : Pal.TextDim, TextAnchor.UpperLeft, cur);
                wx += 184f;
            }
            GuiKit.Text(new Rect(rr.x + rr.width - 170f, y, 154f, 20f), "Bag " + s.Bag.Count + " / " + Inventory.BagSlots, 13, Pal.TextDim, TextAnchor.UpperRight);
            y += 28f;

            // Tab bar.
            float tabW = (tw - 4f * 6f) / 5f;
            for (int i = 0; i < TabNames.Length; i++)
            {
                if (GuiKit.Btn(new Rect(x + i * (tabW + 6f), y, tabW, 32f), TabNames[i], 12, i == _tab)) _tab = i;
            }
            y += 42f;

            switch (_tab)
            {
                case 0: DrawJobsTab(s, shop, x, y, tw); break;
                case 1: DrawStockTab(s, rank, x, y, tw); break;
                case 2: DrawHintsTab(s, rank, x, y, tw); break;
                case 3: DrawServicesTab(s, rank, x, y, tw); break;
                default: DrawTradeTab(s, x, y, tw); break;
            }

            // Footer: last messages and bag contents.
            var fr = new Rect(rr.x + 12f, rr.y + rr.height - 84f, rr.width - 24f, 72f);
            GuiKit.Panel(fr, Pal.A(Pal.Bg, 0.85f), Pal.Line);
            string msg = s.Log.Count > 0 ? s.Log[s.Log.Count - 1] : "Buy, sell, take a job or ask for a hint.";
            GuiKit.Text(new Rect(fr.x + 12f, fr.y + 6f, fr.width - 24f, 38f), msg, 13, Pal.TextMain, TextAnchor.UpperLeft, false, true);
            GuiKit.Text(new Rect(fr.x + 12f, fr.y + 46f, fr.width - 24f, 18f), "Bag: " + (s.Bag.Count > 0 ? BagLine(s.Bag) : "empty (8 slots)"), 12, Pal.TextDim);
        }

        private static string BagLine(List<Stack> bag)
        {
            var parts = new List<string>();
            for (int i = 0; i < bag.Count && i < 7; i++)
            {
                var it = ShopsData.ItemById(bag[i].Id);
                string name = it != null ? it.Name : bag[i].Id;
                parts.Add(bag[i].Qty > 1 ? name + " ×" + bag[i].Qty : name);
            }
            if (bag.Count > 7) parts.Add("+" + (bag.Count - 7) + " more");
            return string.Join(", ", parts.ToArray());
        }

        // Runs a town rule and saves when it changed the state.
        private void Act(bool changed)
        {
            if (changed) _game.SaveTown();
        }

        private void DrawJobsTab(TownState s, ShopDef shop, float x, float y, float tw)
        {
            var jobs = JobsData.GetJobs(s.Zone, s.Day);
            float ry = y;
            foreach (var job in jobs)
            {
                bool active = s.ActiveJob[s.Zone] == job.Id;
                bool done = s.CompletedJobIds.Contains(job.Id);
                GuiKit.Panel(new Rect(x, ry, tw, 92f), Pal.A(Pal.PanelLight, 0.5f), active ? Pal.Cyan : Pal.Line);
                string kindLabel = JobsData.JobKindLabel.TryGetValue(job.Kind, out var kl) ? kl : job.Kind;
                GuiKit.Text(new Rect(x + 12f, ry + 6f, tw - 220f, 22f), job.Title + "   [" + kindLabel + "]" + (active ? "   ACTIVE" : ""), 15, Pal.TextMain, TextAnchor.UpperLeft, true);
                GuiKit.Text(new Rect(x + 12f, ry + 28f, tw - 220f, 34f), job.Desc, 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
                GuiKit.Text(new Rect(x + 12f, ry + 66f, tw - 220f, 20f), job.GateName + "  ·  paid in " + shop.Unit, 12, Pal.TextDim);
                GuiKit.Text(new Rect(x + tw - 208f, ry + 10f, 94f, 24f), ShopsData.MoneyLabel(s.Zone, job.Reward), 16, Pal.Accent, TextAnchor.UpperRight, true);
                float bx = x + tw - 112f, by = ry + 34f;
                if (done)
                    GuiKit.Text(new Rect(bx, by, 104f, 32f), "Done today", 12, Pal.Good, TextAnchor.MiddleCenter, true);
                else if (active)
                {
                    if (GuiKit.Btn(new Rect(bx, by, 104f, 32f), "Drop job", 13)) Act(TownRules.DropJob(s));
                }
                else if (!string.IsNullOrEmpty(s.ActiveJob[s.Zone]))
                    GuiKit.Text(new Rect(bx - 6f, by, 110f, 32f), "One job at a time", 11, Pal.TextDim, TextAnchor.MiddleCenter, true);
                else if (GuiKit.Btn(new Rect(bx, by, 104f, 32f), "Take job", 13, true)) Act(TownRules.TakeJob(s, job.Id));
                ry += 98f;
            }
            GuiKit.Text(new Rect(x, ry, tw, 34f), "Finish a job by crossing its gate. One job at a time per shop. Jobs turn over each game day.", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
        }

        private void DrawStockTab(TownState s, int rank, float x, float y, float tw)
        {
            var stock = TownRules.StockFor(s.Zone);
            float ry = y;
            foreach (var item in stock)
            {
                Stack stack = null;
                foreach (var b in s.Bag) if (b.Id == item.Id) { stack = b; break; }
                bool bagRoom = stack != null || s.Bag.Count < Inventory.BagSlots;
                bool rankOk = item.Rank <= rank;
                bool canBuy = rankOk && s.Currencies[s.Zone] >= item.Price && bagRoom;
                GuiKit.Panel(new Rect(x, ry, tw, 50f), Pal.A(Pal.PanelLight, 0.4f), Pal.Line);
                string kindLabel = ShopsData.KindLabel.TryGetValue(item.Kind, out var kl) ? kl : item.Kind;
                GuiKit.Text(new Rect(x + 12f, ry + 4f, tw - 210f, 20f), item.Name + "   [" + kindLabel + "]" + (stack != null ? "  ×" + stack.Qty : ""), 14, Pal.TextMain, TextAnchor.UpperLeft, true);
                GuiKit.Text(new Rect(x + 12f, ry + 25f, tw - 210f, 20f), item.Desc, 12, Pal.TextDim);
                GuiKit.Text(new Rect(x + tw - 200f, ry + 12f, 84f, 24f), ShopsData.MoneyLabel(s.Zone, item.Price), 15, Pal.Accent, TextAnchor.UpperRight, true);
                if (!rankOk)
                    GuiKit.Text(new Rect(x + tw - 106f, ry + 12f, 96f, 24f), "Rank " + item.Rank, 12, Pal.TextDim, TextAnchor.MiddleCenter, true);
                else if (GuiKit.Btn(new Rect(x + tw - 106f, ry + 9f, 96f, 30f), "Buy", 13, canBuy)) Act(TownRules.BuyItem(s, item.Id));
                ry += 54f;
            }
            GuiKit.Text(new Rect(x, ry + 2f, tw, 34f), "Base stock is unlimited (S5). Rank 2 — Regular: key copies and hints. Rank 3 — Trusted: zone ward, anchor and key recharge. No weapons in the shop.", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
        }

        private void DrawHintsTab(TownState s, int rank, float x, float y, float tw)
        {
            if (rank < 2)
            {
                GuiKit.Panel(new Rect(x, y, tw, 64f), Pal.A(Pal.PanelLight, 0.5f), Pal.Line);
                GuiKit.Text(new Rect(x + 14f, y + 8f, tw - 28f, 48f),
                    "Hints unlock at Rank 2 — Regular (finish " + JobsData.Rank2Jobs + " jobs at this shop).",
                    14, Pal.TextDim, TextAnchor.UpperLeft, false, true);
                return;
            }
            var steps = JobsData.KeyHints[s.Zone];
            int level = s.KeyHintLevel[s.Zone];
            float ry = y;
            for (int i = 0; i < level && i < steps.Length; i++)
            {
                GuiKit.Text(new Rect(x, ry, tw, 34f), "Key step " + (i + 1) + ": " + steps[i], 13, Pal.TextMain, TextAnchor.UpperLeft, false, true);
                ry += 36f;
            }
            ry += 8f;
            bool hintDone = level >= steps.Length;
            GuiKit.Panel(new Rect(x, ry, tw, 74f), Pal.A(Pal.PanelLight, 0.5f), Pal.Line);
            GuiKit.Text(new Rect(x + 12f, ry + 6f, tw - 210f, 20f), "Key hint (where your zone's key is)", 15, Pal.TextMain, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(x + 12f, ry + 28f, tw - 210f, 38f),
                hintDone ? "All key steps given." : "Gives step " + (level + 1) + " of " + steps.Length + ". One step only (S4).", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            GuiKit.Text(new Rect(x + tw - 208f, ry + 12f, 84f, 24f), ShopsData.MoneyLabel(s.Zone, ShopsData.HintPrice), 15, Pal.Accent, TextAnchor.UpperRight, true);
            bool keyEnabled = !hintDone && s.Currencies[s.Zone] >= ShopsData.HintPrice;
            if (GuiKit.Btn(new Rect(x + tw - 112f, ry + 20f, 102f, 32f), "Buy key hint", 12, keyEnabled)) Act(TownRules.BuyKeyHint(s));
            ry += 82f;
            string gateHint = s.GateHint[s.Zone];
            GuiKit.Panel(new Rect(x, ry, tw, 82f), Pal.A(Pal.PanelLight, 0.5f), Pal.Line);
            GuiKit.Text(new Rect(x + 12f, ry + 6f, tw - 210f, 20f), "Gate hint (when a gate opens)", 15, Pal.TextMain, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(x + 12f, ry + 28f, tw - 210f, 46f),
                string.IsNullOrEmpty(gateHint) ? "Tells you the next timed gate to open in this zone." : gateHint, 12, string.IsNullOrEmpty(gateHint) ? Pal.TextDim : Pal.Cyan, TextAnchor.UpperLeft, false, true);
            GuiKit.Text(new Rect(x + tw - 208f, ry + 12f, 84f, 24f), ShopsData.MoneyLabel(s.Zone, ShopsData.HintPrice), 15, Pal.Accent, TextAnchor.UpperRight, true);
            bool gateEnabled = s.Currencies[s.Zone] >= ShopsData.HintPrice;
            if (GuiKit.Btn(new Rect(x + tw - 112f, ry + 24f, 102f, 32f), "Buy gate hint", 12, gateEnabled)) Act(TownRules.BuyGateHint(s));
            ry += 92f;
            GuiKit.Text(new Rect(x, ry, tw, 34f), "Key steps point to the zone key at its landmark. Gate hints show the next timed window in this layer.", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
        }

        private void DrawServicesTab(TownState s, int rank, float x, float y, float tw)
        {
            float ry = y;
            var keyGate = ShopRules.ZoneKeyGateFor(s.Zone);
            string keyName = keyGate != null ? TownRules.KeyName(keyGate) : "zone key";
            double cooldown = TownRules.KeyCooldownLeft(s, keyGate);
            string desc;
            bool enabled;
            if (rank < 3)
            {
                desc = "Unlocks at Rank 3 — Trusted. Recharges the " + keyName + " at once.";
                enabled = false;
            }
            else if (cooldown > 0)
            {
                desc = "The " + keyName + " is recharging (" + Clock.FormatMMSS(cooldown) + "). Pay to charge it now.";
                enabled = s.Currencies[s.Zone] >= ShopsData.KeyRechargePrice;
            }
            else
            {
                desc = "The " + keyName + " is charged and ready.";
                enabled = false;
            }
            GuiKit.Text(new Rect(x, ry, tw, 20f), "SERVICES — RANK 3", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            ry += 24f;
            GuiKit.Panel(new Rect(x, ry, tw, 76f), Pal.A(Pal.PanelLight, 0.5f), Pal.Line);
            GuiKit.Text(new Rect(x + 12f, ry + 6f, tw - 210f, 20f), "Key recharge   [Service]", 15, Pal.TextMain, TextAnchor.UpperLeft, true);
            GuiKit.Text(new Rect(x + 12f, ry + 28f, tw - 210f, 42f), desc, 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            GuiKit.Text(new Rect(x + tw - 208f, ry + 12f, 84f, 24f), ShopsData.MoneyLabel(s.Zone, ShopsData.KeyRechargePrice), 15, Pal.Accent, TextAnchor.UpperRight, true);
            if (rank < 3) GuiKit.Text(new Rect(x + tw - 112f, ry + 24f, 102f, 24f), "Rank 3", 12, Pal.TextDim, TextAnchor.MiddleCenter, true);
            else if (GuiKit.Btn(new Rect(x + tw - 112f, ry + 22f, 102f, 32f), "Recharge now", 12, enabled)) Act(TownRules.RechargeKeyNow(s));
            ry += 92f;

            GuiKit.Text(new Rect(x, ry, tw, 20f), "SELL OTHER-ZONE RESOURCES", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            ry += 24f;
            bool any = false;
            foreach (var b in s.Bag)
            {
                var it = ShopsData.ItemById(b.Id);
                if (it == null || it.Kind != "resource" || it.Zone == s.Zone) continue;
                any = true;
                GuiKit.Panel(new Rect(x, ry, tw, 48f), Pal.A(Pal.PanelLight, 0.4f), Pal.Line);
                GuiKit.Text(new Rect(x + 12f, ry + 4f, tw - 200f, 20f), it.Name + " ×" + b.Qty, 14, Pal.TextMain, TextAnchor.UpperLeft, true);
                GuiKit.Text(new Rect(x + 12f, ry + 24f, tw - 200f, 20f), Zones.Title(it.Zone) + " resource. This shop pays double.", 12, Pal.TextDim);
                GuiKit.Text(new Rect(x + tw - 198f, ry + 12f, 84f, 24f), ShopsData.MoneyLabel(s.Zone, ShopsData.SellResourcePrice), 15, Pal.Accent, TextAnchor.UpperRight, true);
                if (GuiKit.Btn(new Rect(x + tw - 106f, ry + 8f, 96f, 30f), "Sell 1", 13)) Act(TownRules.SellResource(s, it.Id));
                ry += 54f;
            }
            if (!any)
                GuiKit.Text(new Rect(x, ry, tw, 36f), "No other-zone resources in your bag. Each shop pays 20 for them (R24).", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
        }

        private void DrawTradeTab(TownState s, float x, float y, float tw)
        {
            float ry = y;
            GuiKit.Text(new Rect(x, ry, tw, 20f), "EXCHANGE MONEY — 1:1, 10% FEE (R23)", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            ry += 24f;
            int outAmount = (int)System.Math.Floor(ShopsData.ExchangeAmount * (1 - ShopsData.ExchangeFee));
            float bw = (tw - 8f) / 2f;
            int slot = 0;
            foreach (var from in Zones.Order)
            {
                foreach (var to in Zones.Order)
                {
                    if (from == to) continue;
                    float bx = x + (slot % 2) * (bw + 8f);
                    float by = ry + (slot / 2) * 34f;
                    bool enabled = s.Currencies[from] >= ShopsData.ExchangeAmount;
                    string label = ShopsData.ExchangeAmount + " " + ShopsData.Shops[from].Unit + " → " + outAmount + " " + ShopsData.Shops[to].Unit;
                    if (GuiKit.Btn(new Rect(bx, by, bw, 30f), label, 12, enabled)) Act(TownRules.Exchange(s, from, to));
                    slot++;
                }
            }
            ry += 3 * 34f + 8f;

            // Cover — Suspicion in this layer.
            GuiKit.Text(new Rect(x, ry, tw, 20f), "COVER — SUSPICION IN THIS LAYER", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            ry += 22f;
            int sus = s.Suspicion[s.Zone];
            GuiKit.Text(new Rect(x, ry, tw, 34f),
                "Meter: " + sus + " / " + LabData.SuspicionMax + " — " + LabData.SuspicionTitle(sus) + ". A charity day spends " +
                ShopsData.MoneyLabel(s.Zone, LabData.CharityCost) + " or " + ShopsData.TonicBatch + " Marrow Tonic bottles to lower this layer by 1. At " +
                LabData.SuspicionMax + ", the Raid starts.",
                12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
            ry += 36f;
            bool moneyEnabled = sus > 0 && s.Currencies[s.Zone] >= LabData.CharityCost;
            if (GuiKit.Btn(new Rect(x, ry, bw, 32f), "Charity day — " + ShopsData.MoneyLabel(s.Zone, LabData.CharityCost), 12, moneyEnabled)) Act(TownRules.CharityDay(s, true));
            bool tonicCharity = sus > 0 && s.TonicRecipe && s.TonicBottles >= ShopsData.TonicBatch;
            if (GuiKit.Btn(new Rect(x + bw + 8f, ry, bw, 32f), "Charity day — " + ShopsData.TonicBatch + " tonic bottles", 12, tonicCharity)) Act(TownRules.CharityDay(s, false));
            ry += 40f;

            if (s.TonicRecipe)
            {
                GuiKit.Text(new Rect(x, ry, tw, 30f),
                    "Marrow Tonic: " + s.TonicBottles + " bottles held · " + s.TonicDoses + " sold or given (the " + ShopsData.TonicHumAt + "th hums). " +
                    (s.TonicHummed ? "The hum was heard." : "A batch of 3 costs " + ShopsData.TonicBatchCost + " to bottle."),
                    12, Pal.TextMain, TextAnchor.UpperLeft, false, true);
                ry += 32f;
                bool sellEnabled = s.TonicBottles > 0;
                if (GuiKit.Btn(new Rect(x, ry, bw, 32f), "Sell 1 — " + ShopsData.MoneyLabel(s.Zone, ShopsData.TonicPrice), 12, sellEnabled)) Act(TownRules.SellTonic(s));
                bool brewEnabled = s.Currencies[s.Zone] >= ShopsData.TonicBatchCost;
                if (GuiKit.Btn(new Rect(x + bw + 8f, ry, bw, 32f), "Brew " + ShopsData.TonicBatch + " — " + ShopsData.MoneyLabel(s.Zone, ShopsData.TonicBatchCost), 12, brewEnabled)) Act(TownRules.BrewTonic(s));
                ry += 40f;
            }

            // Wait at this safe spot.
            GuiKit.Text(new Rect(x, ry, tw, 20f), "WAIT AT THIS SAFE SPOT (R30)", 12, Pal.TextDim, TextAnchor.UpperLeft, true);
            ry += 22f;
            if (GuiKit.Btn(new Rect(x, ry, bw, 32f), "Wait to next storm window", 12)) Act(TownRules.WaitAtShop(s, true));
            if (GuiKit.Btn(new Rect(x + bw + 8f, ry, bw, 32f), "Wait to next dusk", 12)) Act(TownRules.WaitAtShop(s, false));
            ry += 40f;
            GuiKit.Text(new Rect(x, ry, tw, 34f), "Waiting skips time to the next storm window or dusk. The job board turns over each game day.", 12, Pal.TextDim, TextAnchor.UpperLeft, false, true);
        }
    }
}

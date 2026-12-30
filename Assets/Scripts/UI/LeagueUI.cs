// League and fight setup screen (T34): 4 leagues, rival pick or Random, wager, overdrive, entry
// and the repair button for the league that wrecked the mech.
// Source: planning/Arena.md, design doc sections 5.7, 5.8 and Step 11.
// The screen only checks and takes the entry costs; the caller loads the Arena scene through
// OnEnterArena(league, rivalName, wagerOn, overdrive). A rivalName of "" means Random.

using System;
using System.Collections.Generic;
using Breachline.Arena;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class LeagueUI : MonoBehaviour
    {
        public SaveData state;
        public Action<int, string, bool, bool> OnEnterArena;
        public Action OnBack;

        public int league = ArenaRules.JunkyardBouts;
        public string rivalName = "";
        public bool wagerOn = true;
        public bool overdrive;

        public Text headerText;
        public Text messageText;
        public Button[] leagueButtons = new Button[0];
        public Text[] leagueTexts = new Text[0];
        public Button[] rivalButtons = new Button[0];
        public Text[] rivalTexts = new Text[0];
        public Button wagerButton;
        public Button overdriveButton;
        public Button enterButton;
        public Button repairButton;
        public Button backButton;
        public Text enterText;
        public Text wagerText;
        public Text overdriveText;
        public Text repairText;
        public Text detailText;
        public SableMenu menu;

        bool built;

        void Awake()
        {
            if (state == null) state = SaveRules.NewGame();
            BuildUi();
            Refresh();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();
            Transform root = SableUi.MakeCanvas(transform, "League Canvas").transform;

            // Full-screen dim; it also takes the clicks so the Garage buttons behind the screen cannot be pressed.
            Color dim = SablePalette.UiPanel;
            dim.a = 0.62f;
            GameObject backdrop = SableUi.Panel(root, "Dim", Vector2.zero, SableUi.RefResolution, dim);
            backdrop.GetComponent<Image>().raycastTarget = true;

            GameObject top = SableUi.Panel(root, "TopBar", new Vector2(0f, -SableNav.BarHeight), new Vector2(1280f, 56f), SablePalette.UiBar);
            SableUi.Panel(top.transform, "Line", new Vector2(0f, -54f), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            headerText = SableUi.Label(top.transform, "Title", "ARENA // LEAGUES", 26, TextAnchor.MiddleLeft,
                new Vector2(24f, -6f), new Vector2(420f, 42f), SablePalette.SignalAmber, true);
            detailText = SableUi.Label(top.transform, "Stats", "", 20, TextAnchor.MiddleRight,
                new Vector2(700f, -8f), new Vector2(556f, 38f), SablePalette.UiText);

            // League list (left).
            GameObject left = SableUi.Panel(root, "Leagues", new Vector2(16f, -66f - SableNav.BarHeight), new Vector2(330f, 560f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            leagueButtons = new Button[ArenaRules.Leagues.Length];
            leagueTexts = new Text[ArenaRules.Leagues.Length];
            for (int i = 0; i < ArenaRules.Leagues.Length; i++)
            {
                int index = i;
                leagueButtons[i] = SableUi.Button(left.transform, "League" + i, ArenaRules.Leagues[i].name,
                    new Vector2(14f, -16f - i * 56f), new Vector2(302f, 46f), () => SelectLeague(index), out leagueTexts[i]);
            }
            repairButton = SableUi.Button(left.transform, "Repair", "Repair", new Vector2(14f, -252f), new Vector2(302f, 44f),
                TryRepair, out repairText, true);
            wagerButton = SableUi.Button(left.transform, "Wager", "Wager: league value", new Vector2(14f, -306f), new Vector2(302f, 44f),
                ToggleWager, out wagerText);
            overdriveButton = SableUi.Button(left.transform, "Overdrive", "Overdrive: off", new Vector2(14f, -360f), new Vector2(302f, 44f),
                ToggleOverdrive, out overdriveText);
            enterButton = SableUi.Button(left.transform, "Enter", "Enter (1 fuel cell)", new Vector2(14f, -420f), new Vector2(302f, 50f),
                TryEnter, out enterText, true);
            backButton = SableUi.Button(left.transform, "Back", "Back to Garage", new Vector2(14f, -480f), new Vector2(302f, 44f),
                () => { if (OnBack != null) OnBack(); }, out _);

            // Rival list (right).
            GameObject right = SableUi.Panel(root, "Rivals", new Vector2(360f, -66f - SableNav.BarHeight), new Vector2(300f, 560f),
                SablePalette.UiPanel, SablePalette.UiLine);
            SableUi.Label(right.transform, "RivalTitle", "RIVALS", 20, TextAnchor.MiddleLeft,
                new Vector2(14f, -12f), new Vector2(270f, 32f), SablePalette.UiText, true);
            rivalButtons = new Button[5];
            rivalTexts = new Text[5];
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                rivalButtons[i] = SableUi.Button(right.transform, "Rival" + i, "Random",
                    new Vector2(14f, -52f - i * 48f), new Vector2(272f, 40f), () => SelectRival(index), out rivalTexts[i]);
            }

            // Message bar.
            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -640f), new Vector2(1248f, 44f), SablePalette.UiBar);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(1220f, 36f), SablePalette.UiText);

            // The keyboard list is filled by Refresh, once the buttons are known.
            menu = SableMenu.Wire(gameObject, new Button[0], null);
        }

        public void SelectLeague(int index)
        {
            if (index < 0 || index >= ArenaRules.Leagues.Length) return;
            league = index;
            rivalName = "";
            Refresh();
        }

        public void SelectRival(int slot)
        {
            List<RivalDefinition> list = RivalRoster.ForLeague(league);
            if (slot <= 0 || slot > list.Count) rivalName = "";
            else rivalName = list[slot - 1].name;
            Refresh();
        }

        public void ToggleWager()
        {
            wagerOn = !wagerOn;
            Refresh();
        }

        public void ToggleOverdrive()
        {
            overdrive = !overdrive;
            Refresh();
        }

        public string EnterBlockMessage(ArenaEntryBlock block)
        {
            LeagueDef lg = ArenaRules.League(league);
            switch (block)
            {
                case ArenaEntryBlock.IncompleteMech: return "Mech needs all 6 parts";
                case ArenaEntryBlock.Wrecked: return "Mech is wrecked";
                case ArenaEntryBlock.RatingTooLow: return "LOCKED: need rating " + (lg != null ? lg.minRating : 0);
                case ArenaEntryBlock.NotEnoughFuel: return "Need " + ArenaRules.FuelCost(overdrive) + " fuel cell" + (overdrive ? "s" : "");
                case ArenaEntryBlock.NotEnoughScrap: return "Need " + (lg != null ? lg.wager : 0) + " scrap";
                default: return "Cannot enter";
            }
        }

        public void TryEnter()
        {
            // The wager choice goes into the entry: no-wager entry needs no scrap and takes no stake.
            if (GarageRules.TryEnterArena(state, league, overdrive, out ArenaEntryBlock block, wagerOn) == false)
            {
                messageText.text = EnterBlockMessage(block);
                Refresh();
                return;
            }
            LeagueDef lg = ArenaRules.League(league);
            string vs = string.IsNullOrEmpty(rivalName) ? "Random" : rivalName;
            messageText.text = "Enter " + lg.name + " vs " + vs + (wagerOn ? "" : " (no wager)");
            Refresh();
            if (OnEnterArena != null) OnEnterArena(league, rivalName, wagerOn, overdrive);
        }

        public void TryRepair()
        {
            if (!state.wrecked)
            {
                messageText.text = "Mech is not wrecked";
                Refresh();
                return;
            }
            int cost = GarageRules.RepairCost(state);
            messageText.text = GarageRules.TryRepair(state) ? "Mech repaired" : "Need " + cost + " scrap";
            Refresh();
        }

        public void Refresh()
        {
            if (!built) return;
            if (state == null) state = SaveRules.NewGame();
            Mech mech = SaveRules.BuildMech(state);
            if (detailText != null)
                detailText.text = "RATING " + mech.Rating + "   SCRAP " + state.scrap + "   FUEL " + state.fuelCells + "   KITS " + state.repairKits;
            if (headerText != null) headerText.text = "ARENA // " + ArenaRules.League(league).name.ToUpperInvariant();

            for (int i = 0; i < leagueButtons.Length; i++)
            {
                LeagueDef lg = ArenaRules.Leagues[i];
                bool locked = mech.Rating < lg.minRating;
                leagueTexts[i].text = locked ? lg.name + " LOCKED (" + lg.minRating + "+)" : lg.name;
                leagueTexts[i].color = locked ? SablePalette.UiTextDim : SablePalette.UiText;
            }

            List<RivalDefinition> rivals = RivalRoster.ForLeague(league);
            for (int i = 0; i < rivalButtons.Length; i++)
            {
                if (i == 0)
                {
                    rivalButtons[i].gameObject.SetActive(true);
                    rivalTexts[i].text = "Random" + (string.IsNullOrEmpty(rivalName) ? "  *" : "");
                }
                else if (i - 1 < rivals.Count)
                {
                    RivalDefinition r = rivals[i - 1];
                    rivalButtons[i].gameObject.SetActive(true);
                    rivalTexts[i].text = r.name + "  (" + r.style + ", " + r.rating + ")" + (rivalName == r.name ? "  *" : "");
                }
                else
                {
                    rivalButtons[i].gameObject.SetActive(false);
                }
            }

            LeagueDef cur = ArenaRules.League(league);
            wagerText.text = "Wager: " + (wagerOn ? cur.wager + " scrap" : "none (no stake)");
            overdriveText.text = "Overdrive: " + (overdrive ? "on (2 fuel)" : "off (1 fuel)");
            enterText.text = "Enter (" + ArenaRules.FuelCost(overdrive) + " fuel cell" + (overdrive ? "s" : "") + ")";

            ArenaEntryBlock block = ArenaRules.CanEnter(mech, league, state.fuelCells, state.scrap, overdrive, state.wrecked, wagerOn);
            bool canEnter = block == ArenaEntryBlock.None && OnEnterArena != null;
            enterButton.interactable = canEnter;
            enterText.color = canEnter ? SablePalette.UiText : SablePalette.UiTextDim;

            repairButton.gameObject.SetActive(state.wrecked);
            if (state.wrecked)
                repairText.text = state.repairKits > 0 ? "Repair (1 kit)" : "Repair: " + GarageRules.RepairCost(state) + " scrap";

            // Keyboard list: the usable controls in reading order (left column, then the rival list).
            var list = new List<Button>();
            for (int i = 0; i < leagueButtons.Length; i++) if (leagueButtons[i].interactable) list.Add(leagueButtons[i]);
            if (repairButton.gameObject.activeSelf) list.Add(repairButton);
            list.Add(wagerButton);
            list.Add(overdriveButton);
            if (enterButton.interactable) list.Add(enterButton);
            list.Add(backButton);
            for (int i = 0; i < rivalButtons.Length; i++)
                if (rivalButtons[i].gameObject.activeSelf) list.Add(rivalButtons[i]);
            if (menu != null) menu.SetButtons(list.ToArray(), true);
        }
    }
}

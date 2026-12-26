// Garage screen (planning/Garage.md). The whole uGUI screen is built from code at runtime.
// Scene objects: a GarageUI component and a BoxMechView reference (set by GarageSceneBuilder).
// Look: SableUi shared style (steel panels, amber accents, SablePalette colours, T41).
// Esc opens the pause menu (PauseMenu, T41); the test keys do nothing while it is open.

using System.Collections.Generic;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class GarageUI : MonoBehaviour
    {
        // Phase A test keys (Garage.md 1.11). T14 removes them at the end of Phase A.
        public const bool PhaseATestKeys = true;

        public GarageModel model;
        public BoxMechView mechView;

        // UI references (public for the editor self-test).
        public Text ratingText;
        public Text scrapText;
        public Text fuelText;
        public Text kitsText;
        public Text messageText;
        public Text benchMessageText;
        public Text benchPanelText;
        public Text stashEmptyText;
        public Button junkyardButton;
        public Button newGameButton;
        public Button benchButton;
        public Button repairButton;
        public GameObject benchPanel;
        public Button[] leagueButtons;
        public Text[] leagueTexts;
        public Button[] benchSlotButtons;
        public Text[] benchSlotTexts;
        public RectTransform stashList;
        public readonly List<Button> stashEquipButtons = new List<Button>();

        bool built;

        void Awake()
        {
            if (model == null) model = new GarageModel();
            if (mechView == null) mechView = Object.FindFirstObjectByType<BoxMechView>();
            BuildUi();
            Refresh();
        }

        void Update()
        {
            if (PauseMenu.IsPaused) return; // the pause menu owns the keyboard while it is open
            if (!PhaseATestKeys) return;
            if (Input.GetKeyDown(KeyCode.F1)) AddTestUncommonPart();
            else if (Input.GetKeyDown(KeyCode.F2)) AddTestScrap();
            else if (Input.GetKeyDown(KeyCode.F3)) AddTestFuel();
        }

        // ----- Build the screen from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;
            if (model == null) model = new GarageModel();
            EnsureEventSystem();

            Transform root = SableUi.MakeCanvas(transform, "Garage Canvas").transform;

            // Top bar: rating, scrap, fuel, kits and the screen name.
            GameObject topBar = SableUi.Panel(root, "TopBar", Vector2.zero, new Vector2(1280f, 58f), SablePalette.UiBar);
            SableUi.Panel(topBar.transform, "Line", new Vector2(0f, -56f), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            ratingText = SableUi.Label(topBar.transform, "Rating", "RATING 12", 26, TextAnchor.MiddleLeft,
                new Vector2(28f, -8f), new Vector2(240f, 42f), SablePalette.SignalAmber, true);
            scrapText = SableUi.Label(topBar.transform, "Scrap", "SCRAP 0", 22, TextAnchor.MiddleLeft,
                new Vector2(284f, -8f), new Vector2(190f, 42f), SablePalette.UiText);
            fuelText = SableUi.Label(topBar.transform, "Fuel", "FUEL 2", 22, TextAnchor.MiddleLeft,
                new Vector2(488f, -8f), new Vector2(190f, 42f), SablePalette.UiText);
            kitsText = SableUi.Label(topBar.transform, "Kits", "KITS 0", 22, TextAnchor.MiddleLeft,
                new Vector2(692f, -8f), new Vector2(190f, 42f), SablePalette.UiText);
            SableUi.Label(topBar.transform, "ScreenTitle", "GARAGE BAY // SABLE-WAKE", 16, TextAnchor.MiddleRight,
                new Vector2(950f, -8f), new Vector2(304f, 42f), SablePalette.UiTextDim);

            // Left column: run and league buttons, bench, repair, New Game.
            GameObject left = SableUi.Panel(root, "LeftPanel", new Vector2(16f, -72f), new Vector2(324f, 470f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            Transform col = left.transform;
            junkyardButton = SableUi.Button(col, "JunkyardRun", "Junkyard run", new Vector2(12f, -14f), new Vector2(300f, 44f),
                OnJunkyardRun, out Text junkyardLabel, true);
            junkyardLabel.color = SablePalette.SignalAmber;

            leagueButtons = new Button[ArenaRules.Leagues.Length];
            leagueTexts = new Text[ArenaRules.Leagues.Length];
            for (int i = 0; i < leagueButtons.Length; i++)
            {
                int index = i;
                leagueButtons[i] = SableUi.Button(col, "League" + i, ArenaRules.Leagues[i].name,
                    new Vector2(12f, -66f - i * 52f), new Vector2(300f, 44f), () => OnLeague(index), out leagueTexts[i]);
            }

            benchButton = SableUi.Button(col, "PartBench", "Part bench (200 scrap)", new Vector2(12f, -274f), new Vector2(300f, 44f),
                OnBench, out _);
            benchMessageText = SableUi.Label(col, "BenchMessage", "", 17, TextAnchor.MiddleLeft,
                new Vector2(16f, -320f), new Vector2(292f, 26f), SablePalette.SignalAmber);

            repairButton = SableUi.Button(col, "Repair", "Repair", new Vector2(12f, -354f), new Vector2(300f, 44f),
                OnRepair, out Text repairLabel);
            repairLabel.color = SablePalette.SignalOrange;
            repairButton.gameObject.SetActive(false);

            newGameButton = SableUi.Button(col, "NewGame", "New Game", new Vector2(12f, -406f), new Vector2(300f, 44f),
                OnNewGame, out _);

            // Right column: stash.
            GameObject stash = SableUi.Panel(root, "StashPanel", new Vector2(936f, -72f), new Vector2(332f, 470f),
                SablePalette.UiPanel, SablePalette.UiLine);
            SableUi.Label(stash.transform, "StashTitle", "STASH", 20, TextAnchor.MiddleLeft,
                new Vector2(16f, -12f), new Vector2(300f, 32f), SablePalette.UiText, true);
            stashEmptyText = SableUi.Label(stash.transform, "StashEmpty", "No spare parts", 18, TextAnchor.MiddleLeft,
                new Vector2(16f, -52f), new Vector2(300f, 30f), SablePalette.UiTextDim);
            stashList = SableUi.Rect("StashList", stash.transform, new Vector2(16f, -50f), new Vector2(300f, 400f));

            // Bottom message line.
            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -652f), new Vector2(1248f, 42f), SablePalette.UiBar);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(1220f, 34f), SablePalette.UiText);

            // Bench panel (on top, hidden until the Part bench button is pressed).
            benchPanel = SableUi.Panel(root, "BenchPanel", new Vector2(360f, -110f), new Vector2(520f, 400f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            benchPanelText = SableUi.Label(benchPanel.transform, "BenchTitle", "PART BENCH", 24, TextAnchor.MiddleLeft,
                new Vector2(22f, -14f), new Vector2(320f, 34f), SablePalette.UiText, true);
            SableUi.Label(benchPanel.transform, "BenchStatusText", "", 18, TextAnchor.MiddleLeft,
                new Vector2(22f, -50f), new Vector2(476f, 26f), SablePalette.SignalAmber);
            benchSlotButtons = new Button[GarageModel.BenchSlots.Length];
            benchSlotTexts = new Text[GarageModel.BenchSlots.Length];
            for (int i = 0; i < benchSlotButtons.Length; i++)
            {
                int index = i;
                benchSlotButtons[i] = SableUi.Button(benchPanel.transform, "BenchSlot" + i, GarageModel.BenchSlotLabel(GarageModel.BenchSlots[i]),
                    new Vector2(22f, -86f - i * 46f), new Vector2(476f, 40f), () => OnBenchSlot(index), out benchSlotTexts[i]);
            }
            benchPanel.SetActive(false);
        }

        // ----- Refresh from the model -----

        public void Refresh()
        {
            if (!built) return;
            if (model == null) model = new GarageModel();

            ratingText.text = "RATING " + model.Rating;
            scrapText.text = "SCRAP " + model.Scrap;
            fuelText.text = "FUEL " + model.FuelCells;
            kitsText.text = "KITS " + model.RepairKits;

            List<LeagueButton> leagues = model.LeagueButtons();
            for (int i = 0; i < leagueButtons.Length && i < leagues.Count; i++)
            {
                leagueButtons[i].interactable = leagues[i].enabled;
                leagueTexts[i].text = leagues[i].label;
                leagueTexts[i].color = leagues[i].enabled ? SablePalette.UiText : SablePalette.UiTextDim;
            }

            benchButton.interactable = model.BenchEnabled;
            benchButton.GetComponentInChildren<Text>().color = model.BenchEnabled ? SablePalette.UiText : SablePalette.UiTextDim;
            benchMessageText.text = model.BenchMessage;

            repairButton.gameObject.SetActive(model.ShowRepair);
            if (model.ShowRepair)
                repairButton.GetComponentInChildren<Text>().text = model.RepairLabel;

            Transform benchStatus = benchPanel.transform.Find("BenchStatusText");
            if (benchStatus != null) benchStatus.GetComponent<Text>().text = model.BenchMessage;
            for (int i = 0; i < benchSlotButtons.Length; i++)
            {
                benchSlotButtons[i].interactable = model.BenchEnabled;
                benchSlotTexts[i].color = model.BenchEnabled ? SablePalette.UiText : SablePalette.UiTextDim;
                benchSlotTexts[i].text = GarageModel.BenchSlotLabel(GarageModel.BenchSlots[i]) + " (" + GarageRules.BenchUncommonCost + " scrap)";
            }

            RebuildStash();

            if (mechView != null) mechView.Build(model.Mech);
        }

        void RebuildStash()
        {
            for (int i = stashList.childCount - 1; i >= 0; i--)
            {
                GameObject child = stashList.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
            stashEquipButtons.Clear();

            List<StashEntry> entries = model.StashEntries();
            stashEmptyText.gameObject.SetActive(entries.Count == 0);
            for (int i = 0; i < entries.Count; i++)
            {
                StashEntry entry = entries[i];
                var row = new GameObject("StashRow" + i, typeof(RectTransform));
                SableUi.Rect(row, stashList, new Vector2(0f, -i * 40f), new Vector2(300f, 34f));
                SableUi.Label(row.transform, "Label", entry.label, 17, TextAnchor.MiddleLeft,
                    new Vector2(2f, 0f), new Vector2(190f, 34f), SablePalette.UiText);
                string partId = entry.partId;
                Button b = SableUi.Button(row.transform, "Equip", "Equip", new Vector2(198f, -2f), new Vector2(98f, 30f),
                    () => OnEquip(partId), out _);
                stashEquipButtons.Add(b);
                SableUi.Block(row.transform, "RowLine", new Vector2(0f, -37f), new Vector2(300f, 1f), SablePalette.UiLine);
            }
        }

        // ----- Button actions -----

        public void OnJunkyardRun()
        {
            messageText.text = "Junkyard run is not built yet (T12).";
        }

        public void OnLeague(int index)
        {
            model.TryEnterLeague(index, false, out string msg);
            messageText.text = msg;
            Refresh();
        }

        public void OnBench()
        {
            benchPanel.SetActive(!benchPanel.activeSelf);
            Refresh();
        }

        public void OnBenchSlot(int index)
        {
            PartSlot slot = GarageModel.BenchSlots[index];
            if (model.TryCraftUncommon(slot))
                messageText.text = "Crafted " + GarageModel.BenchSlotLabel(slot) + " (Uncommon)";
            else
                messageText.text = model.BenchMessage;
            Refresh();
        }

        public void OnRepair()
        {
            if (model.TryRepair())
            {
                messageText.text = "Mech repaired";
            }
            else
            {
                messageText.text = model.RepairKits > 0 ? "Cannot repair" : "Need " + model.RepairCost + " scrap";
            }
            Refresh();
        }

        public void OnEquip(string partId)
        {
            messageText.text = model.TryEquip(partId) ? "Equipped " + partId : "Cannot equip that part";
            Refresh();
        }

        public void OnNewGame()
        {
            model.NewGame();
            benchPanel.SetActive(false);
            messageText.text = "New game";
            Refresh();
        }

        // ----- Phase A test keys (Garage.md 1.11) -----

        public PartDef AddTestUncommonPart()
        {
            PartDef part = model.AddTestUncommonPart();
            messageText.text = "F1: added " + GarageModel.PartLabel(part);
            Refresh();
            return part;
        }

        public void AddTestScrap()
        {
            model.AddScrap(100);
            messageText.text = "F2: +100 scrap";
            Refresh();
        }

        public void AddTestFuel()
        {
            model.AddFuel(1);
            messageText.text = "F3: +1 fuel cell";
            Refresh();
        }

        // ----- Helpers -----

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetParent(null, false);
        }
    }
}

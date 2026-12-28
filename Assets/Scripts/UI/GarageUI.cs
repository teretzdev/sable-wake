// Garage screen (planning/Garage.md). The whole uGUI screen is built from code at runtime.
// Scene objects: a GarageUI component and a BoxMechView reference (set by GarageSceneBuilder).
// Look: SableUi shared style (steel panels, amber accents, SablePalette colours, T41).
// Esc opens the pause menu (PauseMenu, T41). Keyboard: arrows / Tab move through the usable
// controls (nav bar shortcuts, Junkyard run, open leagues, bench, Repair, New Game, stash Equip
// buttons, bench slots while the bench panel is open), Enter chooses. New Game asks for confirm
// first (SableConfirm). The test keys and the menu do nothing while a menu, a confirm or the nav
// bar owns the keyboard.

using System.Collections.Generic;
using Breachline.Arena;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.Save;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class GarageUI : MonoBehaviour
    {
        // Phase A test keys (Garage.md 1.11). T14 removes them at the end of Phase A.
        public const bool PhaseATestKeys = true;
        public const string NewGameTitle = "Start a new game?";
        public const string NewGameBody = "Scrap, parts, fuel and stash reset to the starter mech.";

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
        public SableMenu menu;
        public SableConfirm confirm; // child of this object, built on first use

        bool built;

        void Awake()
        {
            if (model == null) model = new GarageModel(SaveStore.Load());
            if (mechView == null) mechView = Object.FindFirstObjectByType<BoxMechView>();
            BuildUi();
            Refresh();
        }

        void Start()
        {
            // The nav bar shows for this scene after Awake: put its buttons in the keyboard list now.
            RebuildMenu();
            // The Garage always opens with the focus on its first control, whatever screen came before.
            if (menu != null && junkyardButton != null)
            {
                SableUi.Select(junkyardButton.gameObject);
                menu.Sync();
            }
        }

        void OnEnable()
        {
            SableNav.ScreenMenuOwnsKeys = true; // this screen menu gives Tab to the nav bar buttons too
        }

        void OnDisable()
        {
            SableNav.ScreenMenuOwnsKeys = false;
        }

        void Update()
        {
            if (PauseMenu.IsPaused || SableConfirm.IsOpen || SableNav.Focused) return; // a menu owns the keyboard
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
            if (model == null) model = new GarageModel(SaveStore.Load());
            SableUi.EnsureEventSystem();

            Transform root = SableUi.MakeCanvas(transform, "Garage Canvas").transform;

            // Top bar: rating, scrap, fuel, kits and the screen name. It sits below the top nav bar.
            GameObject topBar = SableUi.Panel(root, "TopBar", new Vector2(0f, -SableNav.BarHeight), new Vector2(1280f, 58f), SablePalette.UiBar);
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
            GameObject left = SableUi.Panel(root, "LeftPanel", new Vector2(16f, -72f - SableNav.BarHeight), new Vector2(324f, 470f),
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
            GameObject stash = SableUi.Panel(root, "StashPanel", new Vector2(936f, -72f - SableNav.BarHeight), new Vector2(332f, 470f),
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
            benchPanel = SableUi.Panel(root, "BenchPanel", new Vector2(360f, -110f - SableNav.BarHeight), new Vector2(520f, 400f),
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

            // One keyboard list for the whole screen; Refresh fills it again as controls open or close.
            menu = SableMenu.Wire(gameObject, new[] { junkyardButton }, junkyardButton);
            RebuildMenu();
        }

        // ----- Refresh from the model -----

        public void Refresh()
        {
            if (!built) return;
            if (model == null) model = new GarageModel(SaveStore.Load());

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
            RebuildMenu();
        }

        // ----- Keyboard list -----

        /// <summary>
        /// Lists the controls a keyboard player can use right now: the nav bar shortcuts on screen,
        /// Junkyard run, open leagues, Part bench, Repair, New Game and the stash Equip buttons; while
        /// the bench panel is open, its slot buttons and the Part bench button (to close it). The
        /// selected control keeps the focus when it is still in the list.
        /// </summary>
        void RebuildMenu()
        {
            if (menu == null) return;
            var list = new List<Button>();
            SableNav nav = SableNav.Instance;
            if (nav != null && nav.canvas != null && nav.canvas.gameObject.activeSelf)
            {
                if (nav.menuButton != null && nav.menuButton.interactable) list.Add(nav.menuButton);
                if (nav.garageButton != null && nav.garageButton.interactable) list.Add(nav.garageButton);
                if (nav.junkyardButton != null && nav.junkyardButton.interactable) list.Add(nav.junkyardButton);
            }
            if (benchPanel != null && benchPanel.activeSelf)
            {
                for (int i = 0; i < benchSlotButtons.Length; i++)
                    if (benchSlotButtons[i] != null && benchSlotButtons[i].interactable) list.Add(benchSlotButtons[i]);
                if (benchButton != null) list.Add(benchButton);
            }
            else
            {
                if (junkyardButton != null) list.Add(junkyardButton);
                for (int i = 0; i < leagueButtons.Length; i++)
                    if (leagueButtons[i] != null && leagueButtons[i].interactable) list.Add(leagueButtons[i]);
                if (benchButton != null && benchButton.interactable) list.Add(benchButton);
                if (repairButton != null && repairButton.gameObject.activeSelf && repairButton.interactable) list.Add(repairButton);
                if (newGameButton != null && newGameButton.gameObject.activeSelf && newGameButton.interactable) list.Add(newGameButton);
                for (int i = 0; i < stashEquipButtons.Count; i++)
                    if (stashEquipButtons[i] != null) list.Add(stashEquipButtons[i]);
            }
            if (list.Count == 0) return;
            menu.SetButtons(list.ToArray(), true);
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
            SableUi.LoadScene(MainMenuUI.JunkyardSceneName);
        }

        public void OnLeague(int index)
        {
            if (model.TryEnterLeague(index, false, out string msg))
            {
                SaveStore.Save(model.State);
                // Entry paid: carry the league choice into the Arena scene.
                ArenaSession.League = index;
                ArenaSession.RivalIndex = -1;
                ArenaSession.Overdrive = false;
                ArenaSession.WagerOn = true; // quick entry uses the league wager
                ArenaSession.HasEntry = true;
                SableUi.LoadScene(ArenaSession.SceneName);
                return;
            }
            messageText.text = msg;
            Refresh();
        }

        void Persist()
        {
            SaveStore.Save(model.State);
        }

        public void OnBench()
        {
            bool open = !benchPanel.activeSelf;
            benchPanel.SetActive(open);
            Refresh();
            if (menu == null) return;
            Button target = null;
            if (open)
            {
                for (int i = 0; i < benchSlotButtons.Length; i++)
                    if (benchSlotButtons[i].interactable) { target = benchSlotButtons[i]; break; }
            }
            if (target == null) target = benchButton;
            if (target != null) SableUi.Select(target.gameObject);
            menu.Sync();
        }

        public void OnBenchSlot(int index)
        {
            PartSlot slot = GarageModel.BenchSlots[index];
            if (model.TryCraftUncommon(slot))
                messageText.text = "Crafted " + GarageModel.BenchSlotLabel(slot) + " (Uncommon)";
            else
                messageText.text = model.BenchMessage;
            Refresh();
            Persist();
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
            Persist();
        }

        public void OnEquip(string partId)
        {
            messageText.text = model.TryEquip(partId) ? "Equipped " + partId : "Cannot equip that part";
            Refresh();
            Persist();
        }

        public void OnNewGame()
        {
            if (SableConfirm.IsOpen) return;
            if (menu != null) menu.enabled = false;
            ConfirmDialog().Open(NewGameTitle, NewGameBody, "New Game", OnNewGameConfirm, OnNewGameCancel);
        }

        /// <summary>Resets the Garage to the starter mech (called after the New Game confirm).</summary>
        public void DoNewGame()
        {
            model.NewGame();
            benchPanel.SetActive(false);
            messageText.text = "New game";
            Refresh();
            Persist();
        }

        void OnNewGameConfirm()
        {
            if (menu != null) menu.enabled = true;
            DoNewGame();
            FocusNewGame();
        }

        void OnNewGameCancel()
        {
            if (menu != null) menu.enabled = true;
            FocusNewGame();
        }

        void FocusNewGame()
        {
            if (newGameButton == null) return;
            SableUi.Select(newGameButton.gameObject);
            if (menu != null) menu.Sync();
        }

        SableConfirm ConfirmDialog()
        {
            if (confirm == null)
            {
                var go = new GameObject("Confirm Dialog");
                go.transform.SetParent(transform, false);
                confirm = go.AddComponent<SableConfirm>();
                confirm.BuildUi();
            }
            return confirm;
        }

        // ----- Phase A test keys (Garage.md 1.11) -----

        public PartDef AddTestUncommonPart()
        {
            PartDef part = model.AddTestUncommonPart();
            messageText.text = "F1: added " + GarageModel.PartLabel(part);
            Refresh();
            Persist();
            return part;
        }

        public void AddTestScrap()
        {
            model.AddScrap(100);
            messageText.text = "F2: +100 scrap";
            Refresh();
            Persist();
        }

        public void AddTestFuel()
        {
            model.AddFuel(1);
            messageText.text = "F3: +1 fuel cell";
            Refresh();
            Persist();
        }

    }
}

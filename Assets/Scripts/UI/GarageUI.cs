// Garage screen (planning/Garage.md). The whole uGUI screen is built from code at runtime.
// Scene objects: a GarageUI component and a MoveenAttackRig reference (set by GarageSceneBuilder).
// The 3D bay shows the rigged Moveen "2 leg robot" for the picked Ironhold roster mech; the roster
// panel at the bottom centre steps through the 46 mechs with Prev / Next (decision row 82), and the
// attack panel above it steps through the shown mech's 10 looping attacks and plays or stops the
// loop on the robot rig (decision row 88; 46 x 10 = 460 attack loops).
// Look: SableUi shared style (steel panels, amber accents, SablePalette colours, T41).
// Esc opens the pause menu (PauseMenu, T41). Keyboard: arrows / Tab move through the usable
// controls (nav bar shortcuts, Junkyard run, Raid, open leagues, Loadout, bench, Craft, Repair,
// New Game, stash Equip buttons, bench slots while the bench panel is open), Enter chooses.
// New Game asks for confirm first (SableConfirm). The league buttons open LeagueUI (fight setup),
// Loadout opens LoadoutUI, Craft opens CraftUI; those screens sit over the Garage and the Garage
// menu is off while one is open. The raid button loads the Raid scene (the Raid scene charges the
// fuel cell and brings the loadout cards). The test keys and the menu do nothing while a screen,
// a confirm or the nav bar owns the keyboard.

using System.Collections.Generic;
using System.Globalization;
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
        public const string RaidSceneName = "Raid";

        public GarageModel model;
        public MoveenAttackRig robotRig;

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
        public Button raidButton;
        public Text raidText;
        public Button newGameButton;
        public Button benchButton;
        public Button loadoutButton;
        public Button craftButton;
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
        public LeagueUI leagueUi;    // fight setup screen, child of this object, built on first open
        public CraftUI craftUi;      // blueprint craft screen, child of this object, built on first open
        public LoadoutUI loadoutUi;  // raid loadout screen, child of this object, built on first open

        // Roster picker: 46 Ironhold roster mechs (decision row 82).
        public GameObject rosterPanel;
        public Button rosterPrevButton;
        public Button rosterNextButton;
        public Text rosterNameText;
        public Text rosterCounterText;
        public Text rosterRoleText;
        public Text rosterDetailText;
        public Text rosterDesignText;
        public int rosterIndex;

        // Attack loop panel: the 10 attack loops of the shown roster mech (460 loops in all).
        public GameObject attackPanel;
        public Button attackPrevButton;
        public Button attackNextButton;
        public Button attackPlayButton;
        public Text attackPlayLabel;
        public Text attackNameText;
        public Text attackCounterText;
        public Text attackInfoText;
        public int attackIndex;

        Canvas garageCanvas;
        GameObject overlayGo;        // the open content screen, or null
        Button overlayReturn;        // Garage button that gets the focus back when the screen closes
        bool built;
        RosterCatalog roster;
        bool rosterReady;

        void Awake()
        {
            if (model == null) model = new GarageModel(SaveStore.Load());
            if (robotRig == null) robotRig = Object.FindFirstObjectByType<MoveenAttackRig>();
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
            // The kit can finish loading after the screen is built (WebGL loads it with UnityWebRequest).
            if (rosterPanel != null && !rosterReady && IronholdKit.Loaded) RefreshRoster();
            if (robotRig != null && robotRig.IsPlaying) RefreshAttackInfo();
            if (PauseMenu.IsPaused || SableConfirm.IsOpen || SableNav.Focused || overlayGo != null) return; // a menu or screen owns the keyboard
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
            garageCanvas = root.GetComponent<Canvas>();

            // Top bar: rating, scrap, fuel, kits and the screen name. It sits below the top nav bar.
            // Floating status chip in the top-left corner (no wide bar).
            GameObject topBar = SableUi.Panel(root, "TopBar", new Vector2(16f, -(SableNav.BarHeight + 12f)), new Vector2(620f, 30f), SablePalette.UiBarFloating);
            SableUi.Panel(topBar.transform, "Line", new Vector2(0f, -28f), new Vector2(620f, 1f), SablePalette.SignalAmber);
            ratingText = SableUi.Label(topBar.transform, "Rating", "RATING 12", 16, TextAnchor.MiddleLeft,
                new Vector2(10f, -2f), new Vector2(72f, 26f), SablePalette.SignalAmber, true);
            scrapText = SableUi.Label(topBar.transform, "Scrap", "SCRAP 0", 13, TextAnchor.MiddleLeft,
                new Vector2(86f, -4f), new Vector2(72f, 24f), SablePalette.UiText);
            fuelText = SableUi.Label(topBar.transform, "Fuel", "FUEL 2", 13, TextAnchor.MiddleLeft,
                new Vector2(162f, -4f), new Vector2(62f, 24f), SablePalette.UiText);
            kitsText = SableUi.Label(topBar.transform, "Kits", "KITS 0", 13, TextAnchor.MiddleLeft,
                new Vector2(228f, -4f), new Vector2(62f, 24f), SablePalette.UiText);
            SableUi.Label(topBar.transform, "ScreenTitle", "GARAGE BAY // SABLE-WAKE", 11, TextAnchor.MiddleRight,
                new Vector2(300f, -4f), new Vector2(310f, 24f), SablePalette.UiTextDim);

            // Left column: run, raid, leagues, loadout, bench, craft, repair, New Game.
            GameObject left = SableUi.Panel(root, "LeftPanel", new Vector2(16f, -72f - SableNav.BarHeight), new Vector2(324f, 524f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            Transform col = left.transform;
            junkyardButton = SableUi.Button(col, "JunkyardRun", "Junkyard run", new Vector2(12f, -10f), new Vector2(300f, 40f),
                OnJunkyardRun, out Text junkyardLabel, true);
            junkyardLabel.color = SablePalette.SignalAmber;
            raidButton = SableUi.Button(col, "Raid", "Raid (1 fuel cell)", new Vector2(12f, -54f), new Vector2(300f, 40f),
                OnRaid, out raidText);

            leagueButtons = new Button[ArenaRules.Leagues.Length];
            leagueTexts = new Text[ArenaRules.Leagues.Length];
            for (int i = 0; i < leagueButtons.Length; i++)
            {
                int index = i;
                leagueButtons[i] = SableUi.Button(col, "League" + i, ArenaRules.Leagues[i].name,
                    new Vector2(12f, -98f - i * 44f), new Vector2(300f, 40f), () => OnLeague(index), out leagueTexts[i]);
            }

            loadoutButton = SableUi.Button(col, "Loadout", "Loadout", new Vector2(12f, -274f), new Vector2(300f, 40f),
                OnLoadout, out _);
            benchButton = SableUi.Button(col, "PartBench", "Part bench (200 scrap)", new Vector2(12f, -318f), new Vector2(300f, 40f),
                OnBench, out _);
            benchMessageText = SableUi.Label(col, "BenchMessage", "", 16, TextAnchor.MiddleLeft,
                new Vector2(16f, -360f), new Vector2(292f, 22f), SablePalette.SignalAmber);
            craftButton = SableUi.Button(col, "Craft", "Craft (blueprints)", new Vector2(12f, -384f), new Vector2(300f, 40f),
                OnCraft, out _);

            repairButton = SableUi.Button(col, "Repair", "Repair", new Vector2(12f, -428f), new Vector2(300f, 40f),
                OnRepair, out Text repairLabel);
            repairLabel.color = SablePalette.SignalOrange;
            repairButton.gameObject.SetActive(false);

            newGameButton = SableUi.Button(col, "NewGame", "New Game", new Vector2(12f, -472f), new Vector2(300f, 40f),
                OnNewGame, out _);

            // Right column: stash.
            GameObject stash = SableUi.Panel(root, "StashPanel", new Vector2(936f, -72f - SableNav.BarHeight), new Vector2(332f, 470f),
                SablePalette.UiPanelFloating, SablePalette.UiLine);
            SableUi.Label(stash.transform, "StashTitle", "STASH", 20, TextAnchor.MiddleLeft,
                new Vector2(16f, -12f), new Vector2(300f, 32f), SablePalette.UiText, true);
            stashEmptyText = SableUi.Label(stash.transform, "StashEmpty", "No spare parts", 18, TextAnchor.MiddleLeft,
                new Vector2(16f, -52f), new Vector2(300f, 30f), SablePalette.UiTextDim);
            stashList = SableUi.Rect("StashList", stash.transform, new Vector2(16f, -50f), new Vector2(300f, 400f));

            // Bottom message line.
            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -652f), new Vector2(1248f, 42f), SablePalette.UiBarFloating);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(1220f, 34f), SablePalette.UiText);

            // Attack loop panel just above the roster picker: steps through the 10 loops of the shown mech.
            attackPanel = SableUi.Panel(root, "AttackPanel", new Vector2(356f, -486f), new Vector2(560f, 58f),
                SablePalette.UiPanelFloating, SablePalette.SignalOrange);
            attackPrevButton = SableUi.Button(attackPanel.transform, "AttackPrev", "<", new Vector2(8f, -4f), new Vector2(36f, 30f),
                OnAttackPrev, out _);
            attackNextButton = SableUi.Button(attackPanel.transform, "AttackNext", ">", new Vector2(48f, -4f), new Vector2(36f, 30f),
                OnAttackNext, out _);
            attackNameText = SableUi.Label(attackPanel.transform, "AttackName", "ATTACK", 15, TextAnchor.MiddleLeft,
                new Vector2(92f, -4f), new Vector2(240f, 30f), SablePalette.SignalAmber, true);
            attackCounterText = SableUi.Label(attackPanel.transform, "AttackCounter", "ATTACK 01 / 10", 12, TextAnchor.MiddleRight,
                new Vector2(332f, -8f), new Vector2(118f, 24f), SablePalette.UiTextDim);
            attackPlayButton = SableUi.Button(attackPanel.transform, "AttackPlay", "PLAY LOOP", new Vector2(456f, -4f), new Vector2(96f, 30f),
                OnAttackPlay, out attackPlayLabel);
            attackInfoText = SableUi.Label(attackPanel.transform, "AttackInfo", "", 11, TextAnchor.MiddleLeft,
                new Vector2(12f, -35f), new Vector2(536f, 20f), SablePalette.UiTextDim);
            FitLine(attackInfoText, 9, 11);

            // Roster picker at the bottom centre: steps through the 46 Ironhold roster mechs.
            rosterPanel = SableUi.Panel(root, "RosterPanel", new Vector2(356f, -544f), new Vector2(560f, 96f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            rosterPrevButton = SableUi.Button(rosterPanel.transform, "RosterPrev", "<", new Vector2(8f, -7f), new Vector2(42f, 32f),
                OnRosterPrev, out _);
            rosterNameText = SableUi.Label(rosterPanel.transform, "RosterName", "MECH ROSTER", 20, TextAnchor.MiddleLeft,
                new Vector2(58f, -5f), new Vector2(290f, 34f), SablePalette.SignalAmber, true);
            rosterCounterText = SableUi.Label(rosterPanel.transform, "RosterCounter", "LOADING", 13, TextAnchor.MiddleRight,
                new Vector2(300f, -9f), new Vector2(190f, 26f), SablePalette.UiTextDim);
            rosterNextButton = SableUi.Button(rosterPanel.transform, "RosterNext", ">", new Vector2(510f, -7f), new Vector2(42f, 32f),
                OnRosterNext, out _);
            rosterRoleText = SableUi.Label(rosterPanel.transform, "RosterRole", "", 12, TextAnchor.MiddleLeft,
                new Vector2(12f, -41f), new Vector2(536f, 18f), SablePalette.UiText);
            rosterDetailText = SableUi.Label(rosterPanel.transform, "RosterDetail", "", 12, TextAnchor.MiddleLeft,
                new Vector2(12f, -59f), new Vector2(536f, 18f), SablePalette.UiTextDim);
            rosterDesignText = SableUi.Label(rosterPanel.transform, "RosterDesign", "", 11, TextAnchor.MiddleLeft,
                new Vector2(12f, -77f), new Vector2(536f, 17f), SablePalette.UiTextDim);
            // Long role, weapon and design lines (up to 96 characters) shrink a little to stay in the panel.
            FitLine(rosterRoleText, 10, 12);
            FitLine(rosterDetailText, 10, 12);
            FitLine(rosterDesignText, 9, 11);

            // Bench panel (on top, hidden until the Part bench button is pressed).
            benchPanel = SableUi.Panel(root, "BenchPanel", new Vector2(360f, -110f - SableNav.BarHeight), new Vector2(520f, 400f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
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

            // The Garage league buttons open the League screen, where the wager is picked: the stake is
            // not a gate here (wager: false). The gate is the rating, an unwrecked mech and 1 fuel cell.
            List<LeagueButton> leagues = model.LeagueButtons(false, false);
            for (int i = 0; i < leagueButtons.Length && i < leagues.Count; i++)
            {
                leagueButtons[i].interactable = leagues[i].enabled;
                leagueTexts[i].text = leagues[i].label;
                leagueTexts[i].color = leagues[i].enabled ? SablePalette.UiText : SablePalette.UiTextDim;
            }

            string raidBlock = model.RaidBlock();
            if (raidText != null)
                raidText.text = raidBlock.Length > 0
                    ? "Raid: " + raidBlock
                    : "Raid (" + RaidRules.EntryFuelCells + " fuel cell" + (RaidRules.EntryFuelCells == 1 ? "" : "s") + ")";
            if (raidButton != null) raidButton.interactable = raidBlock.Length == 0;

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

            RefreshRoster();
            RebuildMenu();
        }

        // ----- Roster picker (46 Ironhold roster mechs) -----

        static void FitLine(Text label, int minSize, int maxSize)
        {
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = minSize;
            label.resizeTextMaxSize = maxSize;
        }

        /// <summary>Catalog over the loaded kit; null until the kit has loaded.</summary>
        public RosterCatalog Roster
        {
            get
            {
                if (!IronholdKit.Loaded) return null;
                if (roster == null || !ReferenceEquals(roster.Kit, IronholdKit.Instance))
                    roster = new RosterCatalog(IronholdKit.Instance, rosterIndex);
                rosterIndex = roster.Index;
                return roster;
            }
        }

        /// <summary>The roster mech index on screen (0-based; wraps through all 46).</summary>
        public int RosterIndex => Roster != null ? Roster.Index : rosterIndex;

        void RefreshRoster()
        {
            if (rosterPanel == null) return;
            // In the Editor and desktop builds this loads the kit at once; on WebGL Update fills the
            // panel when the kit load finishes.
            if (!IronholdKit.Loaded && robotRig != null) robotRig.ShowRoster(rosterIndex);
            RosterCatalog r = Roster;
            if (r == null || !r.Ready)
            {
                rosterReady = false;
                rosterNameText.text = "MECH ROSTER";
                rosterCounterText.text = "LOADING";
                rosterRoleText.text = "";
                rosterDetailText.text = "";
                rosterDesignText.text = "";
                rosterPrevButton.interactable = false;
                rosterNextButton.interactable = false;
                RefreshAttack();
                return;
            }
            rosterReady = true;
            rosterIndex = r.Index;
            rosterNameText.text = r.Name;
            rosterCounterText.text = r.Counter;
            rosterRoleText.text = r.RoleLine;
            rosterDetailText.text = r.DetailLine;
            rosterDesignText.text = r.DesignLine;
            rosterPrevButton.interactable = r.Count > 1;
            rosterNextButton.interactable = r.Count > 1;
            if (robotRig != null)
            {
                // Show the robot for this roster mech only when the index changed: a plain Refresh
                // (F1/F2, equip, repair) keeps the running attack loop and the robot scale untouched.
                if (robotRig.ShownMech == null || robotRig.ShownIndex != r.Index)
                {
                    robotRig.ShowRoster(r.Index);
                    attackIndex = 0;
                }
            }
            RefreshAttack();
        }

        // ----- Attack loop panel (10 attacks per mech, 460 loops in all) -----

        /// <summary>Number of attack loops on the shown roster mech (0 until the kit loads).</summary>
        public int AttackOptions
        {
            get
            {
                RosterCatalog r = Roster;
                return r != null && r.Ready && r.Current != null ? r.Current.Attacks.Count : 0;
            }
        }

        int SafeAttackIndex
        {
            get
            {
                int n = AttackOptions;
                if (n <= 0) return 0;
                return ((attackIndex % n) + n) % n;
            }
        }

        /// <summary>The attack loop picked on the attack panel.</summary>
        public RosterAttack CurrentAttack
        {
            get
            {
                RosterCatalog r = Roster;
                if (r == null || !r.Ready || r.Current == null || r.Current.Attacks.Count == 0) return null;
                return r.Current.Attacks[SafeAttackIndex];
            }
        }

        /// <summary>Attack loop index on screen (0-based; wraps through the 10 loops of the mech).</summary>
        public int AttackIndex => SafeAttackIndex;

        /// <summary>Refresh the attack panel from the shown mech and the robot rig state.</summary>
        public void RefreshAttack()
        {
            if (attackPanel == null) return;
            int count = AttackOptions;
            attackIndex = SafeAttackIndex;
            bool ready = count > 0;
            attackPrevButton.interactable = ready && count > 1;
            attackNextButton.interactable = ready && count > 1;
            attackPlayButton.interactable = ready && robotRig != null;
            if (!ready)
            {
                attackNameText.text = "ATTACK";
                attackCounterText.text = "0 / 10";
                attackInfoText.text = "";
                if (attackPlayLabel != null) attackPlayLabel.text = "PLAY LOOP";
                return;
            }
            RosterAttack a = CurrentAttack;
            attackNameText.text = a != null ? a.Name.ToUpperInvariant() : "";
            attackCounterText.text = "ATTACK " + (attackIndex + 1).ToString("00", CultureInfo.InvariantCulture)
                + " / " + count.ToString("00", CultureInfo.InvariantCulture);
            RefreshAttackInfo();
        }

        void RefreshAttackInfo()
        {
            if (attackInfoText == null) return;
            RosterAttack a = CurrentAttack;
            if (a == null)
            {
                attackInfoText.text = "";
                return;
            }
            bool playing = robotRig != null && robotRig.IsPlaying;
            string line = a.Target + " · " + a.AbilityCategory + " · "
                + a.Damage.ToString("0.#", CultureInfo.InvariantCulture) + " dmg · reach "
                + a.Reach.ToString("0.#", CultureInfo.InvariantCulture) + " m · windup " + a.Windup
                + " / active " + a.Active + " / recover " + a.Recover + " f";
            if (playing)
                line = robotRig.PhaseName + " · HIT " + robotRig.HitCount + " · " + line;
            attackInfoText.text = line;
            if (attackPlayLabel != null) attackPlayLabel.text = playing ? "STOP" : "PLAY LOOP";
        }

        void StepAttack(int step)
        {
            int n = AttackOptions;
            if (n <= 0) return;
            bool wasPlaying = robotRig != null && robotRig.IsPlaying;
            attackIndex = (((attackIndex + step) % n) + n) % n;
            if (robotRig != null)
            {
                if (wasPlaying) robotRig.PlayAttack(attackIndex);
                else robotRig.SelectAttack(attackIndex);
            }
            RefreshAttack();
        }

        public void OnAttackPrev()
        {
            StepAttack(-1);
        }

        public void OnAttackNext()
        {
            StepAttack(1);
        }

        /// <summary>Start or stop the attack loop on the robot rig.</summary>
        public void OnAttackPlay()
        {
            if (AttackOptions <= 0) return;
            if (robotRig == null)
            {
                RefreshAttack();
                return;
            }
            attackIndex = SafeAttackIndex;
            if (robotRig.IsPlaying) robotRig.StopAttack();
            else robotRig.PlayAttack(attackIndex);
            RefreshAttack();
        }

        /// <summary>Show roster mech by index; wraps through all 46.</summary>
        public void SelectRoster(int index)
        {
            RosterCatalog r = Roster;
            if (r == null)
            {
                rosterIndex = index;
                return;
            }
            r.Select(index);
            rosterIndex = r.Index;
            RefreshRoster();
        }

        public void OnRosterPrev()
        {
            RosterCatalog r = Roster;
            if (r == null) return;
            r.Prev();
            rosterIndex = r.Index;
            RefreshRoster();
        }

        public void OnRosterNext()
        {
            RosterCatalog r = Roster;
            if (r == null) return;
            r.Next();
            rosterIndex = r.Index;
            RefreshRoster();
        }

        // ----- Keyboard list -----

        /// <summary>
        /// Lists the controls a keyboard player can use right now: the nav bar shortcuts on screen,
        /// Junkyard run, Raid, open leagues, Loadout, Part bench, Craft, roster Prev / Next, attack
        /// Prev / Next / Play, Repair, New Game and the stash Equip buttons; while the bench panel is
        /// open, its slot buttons and
        /// the Part bench button (to close it). Nothing is listed while a content screen is open. The
        /// selected control keeps the focus when it is still in the list.
        /// </summary>
        void RebuildMenu()
        {
            if (menu == null || overlayGo != null) return; // a content screen owns the keyboard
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
                if (raidButton != null && raidButton.interactable) list.Add(raidButton);
                for (int i = 0; i < leagueButtons.Length; i++)
                    if (leagueButtons[i] != null && leagueButtons[i].interactable) list.Add(leagueButtons[i]);
                if (loadoutButton != null) list.Add(loadoutButton);
                if (benchButton != null && benchButton.interactable) list.Add(benchButton);
                if (craftButton != null) list.Add(craftButton);
                if (rosterPrevButton != null && rosterPrevButton.interactable) list.Add(rosterPrevButton);
                if (rosterNextButton != null && rosterNextButton.interactable) list.Add(rosterNextButton);
                if (attackPrevButton != null && attackPrevButton.interactable) list.Add(attackPrevButton);
                if (attackNextButton != null && attackNextButton.interactable) list.Add(attackNextButton);
                if (attackPlayButton != null && attackPlayButton.interactable) list.Add(attackPlayButton);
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

        /// <summary>Start a raid: the Raid scene charges the fuel cell and brings the loadout cards at load.</summary>
        public void OnRaid()
        {
            if (overlayGo != null || SableConfirm.IsOpen) return;
            string block = model.RaidBlock();
            if (block.Length > 0)
            {
                messageText.text = block;
                Refresh();
                return;
            }
            SaveStore.Save(model.State);
            SableUi.LoadScene(RaidSceneName);
        }

        /// <summary>A league button opens the League screen (rival, wager, overdrive) for that league.</summary>
        public void OnLeague(int index)
        {
            if (overlayGo != null || SableConfirm.IsOpen) return;
            if (index < 0 || index >= ArenaRules.Leagues.Length) return;
            LeagueUI ui = EnsureLeagueUi();
            ui.state = model.State;
            ui.league = index;
            ui.rivalName = "";
            ui.wagerOn = true;
            ui.overdrive = false;
            OpenOverlay(ui.gameObject, leagueButtons[index]);
            ui.BuildUi(); // no-op in play mode (Awake built it); needed when an edit-mode self-test opens it
            ui.Refresh();
            SelectFirstButton(ui.gameObject);
        }

        /// <summary>Opens the raid loadout screen over the Garage.</summary>
        public void OnLoadout()
        {
            if (overlayGo != null || SableConfirm.IsOpen) return;
            LoadoutUI ui = EnsureLoadoutUi();
            ui.state = model.State;
            ui.model = new LoadoutModel(model.State);
            OpenOverlay(ui.gameObject, loadoutButton);
            ui.BuildUi();
            ui.messageText.text = "";
            ui.Refresh();
            SelectFirstButton(ui.gameObject);
        }

        /// <summary>Opens the blueprint craft screen over the Garage.</summary>
        public void OnCraft()
        {
            if (overlayGo != null || SableConfirm.IsOpen) return;
            CraftUI ui = EnsureCraftUi();
            ui.state = model.State;
            OpenOverlay(ui.gameObject, craftButton);
            ui.BuildUi();
            ui.messageText.text = "";
            ui.Refresh();
            SelectFirstButton(ui.gameObject);
        }

        // ----- Content screens over the Garage (League, Loadout, Craft) -----

        LeagueUI EnsureLeagueUi()
        {
            if (leagueUi != null) return leagueUi;
            var go = new GameObject("League Screen");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            leagueUi = go.AddComponent<LeagueUI>();
            leagueUi.OnEnterArena = OnEnterArenaFromLeague;
            leagueUi.OnBack = CloseOverlay;
            return leagueUi;
        }

        LoadoutUI EnsureLoadoutUi()
        {
            if (loadoutUi != null) return loadoutUi;
            var go = new GameObject("Loadout Screen");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            loadoutUi = go.AddComponent<LoadoutUI>();
            loadoutUi.onSaved = OnLoadoutSaved;
            loadoutUi.onClose = CloseOverlay;
            return loadoutUi;
        }

        CraftUI EnsureCraftUi()
        {
            if (craftUi != null) return craftUi;
            var go = new GameObject("Craft Screen");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            craftUi = go.AddComponent<CraftUI>();
            craftUi.onChanged = OnCraftChanged;
            craftUi.onClose = CloseOverlay;
            return craftUi;
        }

        /// <summary>League screen entry paid: carry the choice into the Arena scene.</summary>
        public void OnEnterArenaFromLeague(int league, string rivalName, bool wagerOn, bool overdrive)
        {
            SaveStore.Save(model.State);
            ArenaSession.League = league;
            ArenaSession.RivalIndex = RivalIndexByName(rivalName);
            ArenaSession.Overdrive = overdrive;
            ArenaSession.WagerOn = wagerOn;
            ArenaSession.HasEntry = true;
            SableUi.LoadScene(ArenaSession.SceneName);
        }

        /// <summary>Index in RivalRoster.All for a chosen rival name; "" (Random) gives -1.</summary>
        public static int RivalIndexByName(string rivalName)
        {
            if (string.IsNullOrEmpty(rivalName)) return -1;
            for (int i = 0; i < RivalRoster.All.Length; i++)
                if (RivalRoster.All[i].name == rivalName) return i;
            return -1;
        }

        void OnCraftChanged()
        {
            Refresh();
            Persist();
        }

        void OnLoadoutSaved()
        {
            Refresh();
            Persist();
        }

        void OpenOverlay(GameObject go, Button returnButton)
        {
            overlayGo = go;
            overlayReturn = returnButton;
            if (benchPanel != null) benchPanel.SetActive(false);
            if (menu != null) menu.enabled = false;
            LockGarageNavigation();
            SableUi.ClearSelection();
            go.SetActive(true);
        }

        /// <summary>Close the open content screen, refresh and save the Garage, and give the focus back.</summary>
        public void CloseOverlay()
        {
            if (overlayGo == null) return;
            if (overlayGo.activeSelf) overlayGo.SetActive(false);
            overlayGo = null;
            Refresh();
            Persist();
            if (menu != null) menu.enabled = true;
            if (overlayReturn != null && overlayReturn.gameObject.activeInHierarchy && overlayReturn.interactable)
                SableUi.Select(overlayReturn.gameObject);
            if (menu != null) menu.Sync();
        }

        static void SelectFirstButton(GameObject root)
        {
            if (root == null) return;
            Button[] buttons = root.GetComponentsInChildren<Button>(false);
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].interactable)
                {
                    SableUi.Select(buttons[i].gameObject);
                    return;
                }
        }

        /// <summary>Stops the hidden Garage buttons from taking arrow-key focus while a content screen is open.</summary>
        void LockGarageNavigation()
        {
            if (garageCanvas == null) return;
            Button[] buttons = garageCanvas.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null) continue;
                Navigation nav = buttons[i].navigation;
                nav.mode = Navigation.Mode.None;
                buttons[i].navigation = nav;
            }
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

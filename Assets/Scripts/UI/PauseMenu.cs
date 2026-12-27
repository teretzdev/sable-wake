// Pause menu (T41): one reusable, style-matched pause screen for every gameplay scene.
// It installs itself after each scene load (RuntimeInitializeOnLoadMethod) and stays across
// scene loads; it stays hidden in the main menu scene. Esc opens and closes it, Time.timeScale = 0
// freezes the game, and the buttons work with the keyboard (arrows / Tab move, Enter activates,
// Esc resumes) and with the mouse. Resume has the keyboard focus when the menu opens.
// Its canvas has sortingOrder 100, so it always draws above the Garage, Junkyard and nav bars.
// Restart shows only in a run (the Junkyard); it is hidden in the Garage. Restart, Main menu and
// Quit ask for confirm first (SableConfirm), because progress is not saved yet (T14).

using System;
using Breachline.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class PauseMenu : MonoBehaviour
    {
        public const string Title = "PAUSED";
        public const string HintText = "Esc: resume  ·  Arrows / Tab: move  ·  Enter: choose";
        public const int CanvasSortingOrder = 100;
        public const string RestartTitle = "Restart the run?";
        public const string RestartBody = "The run starts again. Loot in the bag is lost.";
        public const string LeaveTitle = "Leave to the main menu?";
        public const string LeaveRunBody = "The run ends. Loot in the bag is lost.";
        public const string LeaveGarageBody = "Scrap, parts and fuel are lost.";
        public const string QuitTitle = "Quit Sable-Wake?";
        public const string QuitBody = "Loot and progress are lost.";

        public static PauseMenu Instance { get; private set; }

        /// <summary>True while the game is paused. Gameplay controllers return early when this is true.</summary>
        public static bool IsPaused
        {
            get { return Instance != null && Instance.paused; }
        }

        // UI references (public for the editor self-test).
        public Canvas canvas;
        public Text titleText;
        public Text sceneText;
        public Text hintText;
        public Button resumeButton;
        public Button restartButton;
        public Button mainMenuButton;
        public Button quitButton;
        public SableMenu menu;
        public SableConfirm confirm; // child of this object, built on first use

        bool built;
        bool paused;
        Button confirmOpener;
        RectTransform panelRect;

        /// <summary>Creates the one persistent Pause Menu object after the first scene loads.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (Instance != null) return;
            var go = new GameObject("Pause Menu");
            go.AddComponent<PauseMenu>();
            DontDestroyOnLoad(go);
        }

        void Awake()
        {
            Instance = this;
            BuildUi();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
            if (paused) Resume();
        }

        void Update()
        {
            if (SceneManager.GetActiveScene().name == MainMenuUI.MenuScene) return;
            if (SableConfirm.IsOpen || SableNav.Focused || SableNav.EscapeHandledThisFrame) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Toggle();
        }

        /// <summary>Called by Unity when a scene finishes loading. Running scene changes always land unpaused.</summary>
        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Resume();
            if (canvas != null) canvas.gameObject.SetActive(false);
        }

        // ----- Build the screen from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();

            canvas = SableUi.MakeCanvas(transform, "Pause Canvas");
            canvas.sortingOrder = CanvasSortingOrder;
            Transform root = canvas.transform;

            // Full-screen dim; it also takes the clicks so the HUD behind it cannot be pressed.
            Color dim = SablePalette.UiPanel;
            dim.a = 0.62f;
            GameObject backdrop = SableUi.Panel(root, "Dim", Vector2.zero, SableUi.RefResolution, dim);
            backdrop.GetComponent<Image>().raycastTarget = true;

            GameObject panel = SableUi.Panel(root, "PausePanel", new Vector2(400f, -150f), new Vector2(480f, 430f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            Transform p = panel.transform;
            panelRect = panel.GetComponent<RectTransform>();

            titleText = SableUi.Label(p, "Title", Title, 40, TextAnchor.MiddleLeft,
                new Vector2(32f, -26f), new Vector2(416f, 52f), SablePalette.UiText, true);
            sceneText = SableUi.Label(p, "SceneName", "", 18, TextAnchor.MiddleLeft,
                new Vector2(32f, -80f), new Vector2(416f, 26f), SablePalette.UiTextDim);

            resumeButton = SableUi.Button(p, "ResumeButton", "Resume", new Vector2(32f, -122f), new Vector2(416f, 50f),
                OnResume, out _, true);
            restartButton = SableUi.Button(p, "RestartButton", "Restart", new Vector2(32f, -182f), new Vector2(416f, 50f),
                OnRestart, out _);
            mainMenuButton = SableUi.Button(p, "MainMenuButton", "Main menu", new Vector2(32f, -242f), new Vector2(416f, 50f),
                OnMainMenu, out _);
            quitButton = SableUi.Button(p, "QuitButton", "Quit", new Vector2(32f, -302f), new Vector2(416f, 50f),
                OnQuit, out _);

            hintText = SableUi.Label(p, "Hint", HintText, 15, TextAnchor.MiddleLeft,
                new Vector2(32f, -374f), new Vector2(416f, 24f), SablePalette.UiTextDim);

            // Building the pause menu at startup must not take the keyboard focus from the open screen:
            // put back the button that was selected before the menu was wired.
            var es = SableUi.ActiveEventSystem();
            GameObject selectedBefore = es != null ? es.currentSelectedGameObject : null;
            menu = SableMenu.Wire(panel, new[] { resumeButton, restartButton, mainMenuButton, quitButton }, resumeButton);
            canvas.gameObject.SetActive(false);
            if (selectedBefore != null) SableUi.Select(selectedBefore);
            else SableUi.ClearSelection();
            menu.Sync();
        }

        // ----- Pause and resume -----

        public void Toggle()
        {
            if (paused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (paused) return;
            if (!built) BuildUi();
            Instance = this;
            paused = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            string sceneName = SceneManager.GetActiveScene().name;
            sceneText.text = SceneLabel(sceneName);
            LayoutFor(ShowRestart(sceneName));
            canvas.gameObject.SetActive(true);
            SableUi.Select(resumeButton.gameObject);
            menu.Sync();
        }

        /// <summary>Restart is for runs only: it shows in the Junkyard and stays hidden in the Garage.</summary>
        public static bool ShowRestart(string sceneName)
        {
            return sceneName == MainMenuUI.JunkyardSceneName;
        }

        // Restart, Main menu and Quit sit in the first slots. Without Restart the rest moves up and the panel is shorter.
        void LayoutFor(bool showRestart)
        {
            restartButton.gameObject.SetActive(showRestart);
            Button[] active = showRestart
                ? new[] { resumeButton, restartButton, mainMenuButton, quitButton }
                : new[] { resumeButton, mainMenuButton, quitButton };
            menu.SetButtons(active, false);
            Move(mainMenuButton, showRestart ? -242f : -182f);
            Move(quitButton, showRestart ? -302f : -242f);
            Move(hintText, showRestart ? -374f : -314f);
            if (panelRect != null) panelRect.sizeDelta = new Vector2(480f, showRestart ? 430f : 360f);
        }

        static void Move(Component c, float y)
        {
            if (c == null) return;
            RectTransform rt = c.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
        }

        public void Resume()
        {
            if (!paused) return;
            paused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            if (canvas != null) canvas.gameObject.SetActive(false);
            SableUi.ClearSelection();
        }

        /// <summary>Short upper-case name of the paused scene for the menu subtitle.</summary>
        public static string SceneLabel(string sceneName)
        {
            if (sceneName == MainMenuUI.GarageSceneName) return "GARAGE BAY";
            if (sceneName == MainMenuUI.JunkyardSceneName) return "JUNKYARD RUN";
            return string.IsNullOrEmpty(sceneName) ? "" : sceneName.ToUpperInvariant();
        }

        // ----- Button actions -----

        public void OnResume()
        {
            Resume();
        }

        public void OnRestart()
        {
            string scene = SceneManager.GetActiveScene().name;
            Ask(RestartTitle, RestartBody, "Restart", () =>
            {
                Resume();
                SableUi.LoadScene(scene);
            }, restartButton);
        }

        public void OnMainMenu()
        {
            string scene = SceneManager.GetActiveScene().name;
            string body = scene == MainMenuUI.JunkyardSceneName ? LeaveRunBody : LeaveGarageBody;
            Ask(LeaveTitle, body, "Main menu", () =>
            {
                Resume();
                SableUi.LoadScene(MainMenuUI.MenuScene);
            }, mainMenuButton);
        }

        public void OnQuit()
        {
            Ask(QuitTitle, QuitBody, "Quit", () =>
            {
                Resume();
                SableUi.QuitGame();
            }, quitButton);
        }

        // ----- Confirm before an action that wipes progress -----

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

        // The pause menu takes no keys while the dialog shows; on cancel the focus returns to the button that opened it.
        void Ask(string title, string body, string confirmLabel, Action action, Button opener)
        {
            confirmOpener = opener;
            if (menu != null) menu.enabled = false;
            ConfirmDialog().Open(title, body, confirmLabel, () =>
            {
                if (menu != null) menu.enabled = true;
                confirmOpener = null;
                action();
            }, () =>
            {
                if (menu != null) menu.enabled = true;
                Button back = confirmOpener;
                confirmOpener = null;
                if (back != null && back.gameObject.activeInHierarchy) SableUi.Select(back.gameObject);
                if (menu != null) menu.Sync();
            });
        }
    }
}

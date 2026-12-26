// Pause menu (T41): one reusable, style-matched pause screen for every gameplay scene.
// It installs itself after each scene load (RuntimeInitializeOnLoadMethod) and stays across
// scene loads; it stays hidden in the main menu scene. Esc opens and closes it, Time.timeScale = 0
// freezes the game, and the buttons work with the keyboard (arrows / Tab move, Enter activates,
// Esc resumes) and with the mouse. Resume has the keyboard focus when the menu opens.
// Its canvas has sortingOrder 100, so it always draws above the Garage and Junkyard HUD canvases.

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

        bool built;
        bool paused;
        float previousTimeScale = 1f;
        bool listening;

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
            listening = true;
        }

        void OnDestroy()
        {
            if (listening) SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
            if (paused) RestoreTime();
        }

        void Update()
        {
            if (SceneManager.GetActiveScene().name == MainMenuUI.MenuScene) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Toggle();
        }

        /// <summary>Called by Unity when a scene finishes loading. Running scene changes always land unpaused.</summary>
        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (paused) Resume();
            if (canvas != null && canvas.gameObject.activeSelf) canvas.gameObject.SetActive(false);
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

            menu = SableMenu.Wire(panel, new[] { resumeButton, restartButton, mainMenuButton, quitButton }, resumeButton);
            canvas.gameObject.SetActive(false);
            SableUi.ClearSelection();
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
            previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            sceneText.text = SceneLabel(SceneManager.GetActiveScene().name);
            canvas.gameObject.SetActive(true);
            SableUi.Select(resumeButton.gameObject);
            if (menu != null) menu.Sync();
        }

        public void Resume()
        {
            if (!paused) return;
            paused = false;
            RestoreTime();
            if (canvas != null) canvas.gameObject.SetActive(false);
            SableUi.ClearSelection();
        }

        void RestoreTime()
        {
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            AudioListener.pause = false;
            previousTimeScale = 1f;
        }

        /// <summary>Short upper-case name of the paused scene for the menu subtitle.</summary>
        public static string SceneLabel(string sceneName)
        {
            if (sceneName == MainMenuUI.GarageSceneName) return "GARAGE BAY";
            if (sceneName == MainMenuUI.JunkyardSceneName) return "JUNKYARD RUN";
            if (sceneName == "Arena") return "ARENA MATCH";
            if (sceneName == MainMenuUI.MenuScene) return "MAIN MENU";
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
            Resume();
            SableUi.LoadScene(scene);
        }

        public void OnMainMenu()
        {
            Resume();
            SableUi.LoadScene(MainMenuUI.MenuScene);
        }

        public void OnQuit()
        {
            Resume();
            SableUi.QuitGame();
        }
    }
}

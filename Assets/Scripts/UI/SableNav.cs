// Top navigation bar (T41 follow-up): a slim bar at the very top of the screen on every gameplay
// scene with three buttons: Main menu, Garage and Junkyard. It installs itself after the first
// scene load (RuntimeInitializeOnLoadMethod), stays across scene loads and hides in the main menu
// scene. The current screen's button is disabled and amber; the other two load their scenes.
// Mouse: click a button. Keyboard: Tab focuses the bar, Left / Right (or Up / Down, A / D, W / S)
// move, Enter or Space activates, Esc leaves the bar and opens nothing that frame. In the Garage
// the Garage screen menu owns Tab and puts the bar's buttons in its own list
// (ScreenMenuOwnsKeys = true), so a keyboard user reaches them by tabbing up the screen.
// Leaving a run or the Garage asks for confirm first (SableConfirm): progress is not saved yet (T14).

using System;
using Breachline.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class SableNav : MonoBehaviour
    {
        public const float BarHeight = 40f;
        public const int CanvasSortingOrder = 50;
        public const string Title = "SABLE-WAKE";
        public const string HintText = "Tab: menu  ·  Enter: choose";
        public const string MenuLabel = "Main menu";
        public const string GarageLabel = "Garage";
        public const string JunkyardLabel = "Junkyard";
        public const string LeaveRunTitle = "Leave the run?";
        public const string LeaveRunBody = "The run ends. Loot in the bag is lost.";
        public const string LeaveGarageTitle = "Leave to the main menu?";
        public const string LeaveGarageBody = "Scrap, parts and fuel are lost.";

        public static SableNav Instance { get; private set; }

        /// <summary>True while the bar has the keyboard focus (not used when the screen menu owns the keys).</summary>
        public static bool Focused
        {
            get { return Instance != null && Instance.focused; }
        }

        /// <summary>Set by the Garage screen while it is shown: its menu includes the bar's buttons.</summary>
        public static bool ScreenMenuOwnsKeys;

        static int escapeFrame = -1;

        /// <summary>True in the frame the bar used Esc to leave the keyboard focus, so PauseMenu waits a frame.</summary>
        public static bool EscapeHandledThisFrame
        {
            get { return escapeFrame == Time.frameCount; }
        }

        // UI references (public for the editor self-test).
        public Canvas canvas;
        public Text hintText;
        public Button menuButton;
        public Button garageButton;
        public Button junkyardButton;

        bool inited;
        bool built;
        bool focused;
        bool visible;
        Button[] buttons = new Button[0];
        public SableConfirm confirm;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (Instance != null) return;
            var go = new GameObject("Sable Nav");
            go.AddComponent<SableNav>();
            DontDestroyOnLoad(go);
        }

        void Awake()
        {
            Init();
        }

        /// <summary>Sets up the bar once (also called by the editor self-test, where Awake does not run).</summary>
        public void Init()
        {
            if (inited) return;
            inited = true;
            Instance = this;
            BuildUi();
            SceneManager.sceneLoaded += OnSceneLoaded;
            RefreshCurrent();
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
        }

        // ----- Build the bar from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();

            canvas = SableUi.MakeCanvas(transform, "Nav Canvas");
            canvas.sortingOrder = CanvasSortingOrder;
            Transform root = canvas.transform;

            GameObject bar = SableUi.Panel(root, "NavBar", Vector2.zero, new Vector2(1280f, BarHeight), SablePalette.UiBarFloating);
            SableUi.Panel(bar.transform, "Line", new Vector2(0f, -(BarHeight - 2f)), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            SableUi.Label(bar.transform, "NavTitle", Title, 16, TextAnchor.MiddleLeft,
                new Vector2(16f, -2f), new Vector2(220f, 36f), SablePalette.SignalAmber, true);
            hintText = SableUi.Label(bar.transform, "NavHint", HintText, 14, TextAnchor.MiddleRight,
                new Vector2(520f, -2f), new Vector2(320f, 36f), SablePalette.UiTextDim);

            menuButton = SableUi.Button(bar.transform, "NavMainMenu", MenuLabel, new Vector2(866f, -6f), new Vector2(130f, 28f),
                OnMainMenu, out Text menuText);
            garageButton = SableUi.Button(bar.transform, "NavGarage", GarageLabel, new Vector2(1002f, -6f), new Vector2(130f, 28f),
                OnGarage, out Text garageText);
            junkyardButton = SableUi.Button(bar.transform, "NavJunkyard", JunkyardLabel, new Vector2(1138f, -6f), new Vector2(130f, 28f),
                OnJunkyard, out Text junkyardText);
            menuText.fontSize = 15;
            garageText.fontSize = 15;
            junkyardText.fontSize = 15;
            buttons = new[] { menuButton, garageButton, junkyardButton };

            canvas.gameObject.SetActive(false);
        }

        /// <summary>True when the bar shows in this scene (every scene but the main menu).</summary>
        public static bool HasBar(string sceneName)
        {
            return !string.IsNullOrEmpty(sceneName) && sceneName != MainMenuUI.MenuScene;
        }

        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            focused = false;
            RefreshCurrent();
        }

        /// <summary>Shows or hides the bar for the active scene and marks the current screen's button.</summary>
        public void RefreshCurrent()
        {
            if (!built) return;
            string active = SceneManager.GetActiveScene().name;
            visible = HasBar(active);
            if (canvas.gameObject.activeSelf != visible) canvas.gameObject.SetActive(visible);
            if (!visible) focused = false;
            SetCurrent(menuButton, active == MainMenuUI.MenuScene);
            SetCurrent(garageButton, active == MainMenuUI.GarageSceneName);
            SetCurrent(junkyardButton, active == MainMenuUI.JunkyardSceneName);
            // The bar handles its own arrow keys: stop the EventSystem from moving the focus a second
            // time. (The Garage screen menu sets explicit links while it is shown.)
            DetachNavigation(menuButton);
            DetachNavigation(garageButton);
            DetachNavigation(junkyardButton);
            if (!focused) ClearMarks();
        }

        static void DetachNavigation(Button button)
        {
            if (button == null) return;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        static void SetCurrent(Button button, bool current)
        {
            if (button == null) return;
            button.interactable = !current;
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.color = current ? SablePalette.SignalAmber : SablePalette.UiText;
        }

        // ----- Button actions -----

        public void OnMainMenu()
        {
            string active = SceneManager.GetActiveScene().name;
            if (active == MainMenuUI.MenuScene) return;
            if (active == MainMenuUI.GarageSceneName)
            {
                Ask(LeaveGarageTitle, LeaveGarageBody, MenuLabel, () => Go(MainMenuUI.MenuScene), menuButton);
                return;
            }
            if (active == MainMenuUI.JunkyardSceneName)
            {
                AskRunLeave(MainMenuUI.MenuScene, menuButton);
                return;
            }
            Go(MainMenuUI.MenuScene);
        }

        public void OnGarage()
        {
            string active = SceneManager.GetActiveScene().name;
            if (active == MainMenuUI.GarageSceneName) return;
            if (active == MainMenuUI.JunkyardSceneName)
            {
                AskRunLeave(MainMenuUI.GarageSceneName, garageButton);
                return;
            }
            Go(MainMenuUI.GarageSceneName);
        }

        public void OnJunkyard()
        {
            string active = SceneManager.GetActiveScene().name;
            if (active == MainMenuUI.JunkyardSceneName) return;
            Go(MainMenuUI.JunkyardSceneName);
        }

        void AskRunLeave(string targetScene, Button opener)
        {
            string label = targetScene == MainMenuUI.GarageSceneName ? GarageLabel : MenuLabel;
            Ask(LeaveRunTitle, LeaveRunBody, label, () => Go(targetScene), opener);
        }

        /// <summary>Opens a confirm dialog. The run clock stops while the dialog is open.</summary>
        public void Ask(string title, string body, string confirmLabel, Action action, Button opener = null)
        {
            focused = false;
            ClearMarks();
            bool stopTime = Time.timeScale != 0f;
            if (stopTime) Time.timeScale = 0f;
            ConfirmDialog().Open(title, body, confirmLabel,
                () => { RestoreTime(stopTime); action(); },
                () =>
                {
                    RestoreTime(stopTime);
                    if (opener == null || !opener.interactable || !visible) return;
                    if (ScreenMenuOwnsKeys)
                    {
                        SableUi.Select(opener.gameObject); // the screen menu draws the mark from the selection
                    }
                    else
                    {
                        focused = true;
                        SableUi.Select(opener.gameObject);
                        SyncMarks();
                    }
                });
        }

        static void RestoreTime(bool stopTime)
        {
            if (stopTime && !PauseMenu.IsPaused) Time.timeScale = 1f;
        }

        void Go(string sceneName)
        {
            focused = false;
            SableUi.ClearSelection();
            Time.timeScale = 1f;
            SableUi.LoadScene(sceneName);
        }

        SableConfirm ConfirmDialog()
        {
            if (confirm == null)
            {
                var go = new GameObject("Nav Confirm Dialog");
                go.transform.SetParent(transform, false);
                confirm = go.AddComponent<SableConfirm>();
                confirm.BuildUi();
            }
            return confirm;
        }

        // ----- Keyboard (scenes without a screen menu, such as the Junkyard) -----

        void Update()
        {
            if (!built || !visible || ScreenMenuOwnsKeys) return;
            if (PauseMenu.IsPaused || SableConfirm.IsOpen)
            {
                if (focused && PauseMenu.IsPaused) ClearFocus();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (focused) ClearFocus();
                else FocusFirst();
                return;
            }
            if (!focused) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ClearFocus();
                escapeFrame = Time.frameCount;
                return;
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.UpArrow)
                || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W))
            {
                MoveSelection(-1);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.DownArrow)
                || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S))
            {
                MoveSelection(1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                Activate();
            }
            SyncMarks();
        }

        /// <summary>Gives the keyboard focus to the first enabled bar button (Tab).</summary>
        public void FocusFirst()
        {
            if (!built || !visible || ScreenMenuOwnsKeys) return;
            Button first = FirstEnabled();
            if (first == null) return;
            focused = true;
            SableUi.Select(first.gameObject);
            SyncMarks();
        }

        /// <summary>Removes the keyboard focus from the bar and its amber marks.</summary>
        public void ClearFocus()
        {
            focused = false;
            ClearMarks();
            SableUi.ClearSelection();
        }

        /// <summary>Moves the keyboard focus by step enabled buttons, wrapping at both ends.</summary>
        public void MoveSelection(int step)
        {
            if (!focused || buttons.Length == 0) return;
            Button current = SelectedButton();
            int at = 0;
            for (int i = 0; i < buttons.Length; i++) if (buttons[i] == current) at = i;
            for (int k = 1; k <= buttons.Length; k++)
            {
                Button b = buttons[((at + step * k) % buttons.Length + buttons.Length) % buttons.Length];
                if (b == null || !b.interactable) continue;
                SableUi.Select(b.gameObject);
                SyncMarks();
                return;
            }
        }

        /// <summary>Presses the button that has the keyboard focus.</summary>
        public void Activate()
        {
            Button b = SelectedButton();
            if (b != null && b.interactable) b.onClick.Invoke();
        }

        Button FirstEnabled()
        {
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].interactable) return buttons[i];
            return null;
        }

        Button SelectedButton()
        {
            EventSystem es = SableUi.ActiveEventSystem();
            GameObject selected = es != null ? es.currentSelectedGameObject : null;
            if (selected == null) return null;
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].gameObject == selected) return buttons[i];
            return null;
        }

        void ClearMarks()
        {
            for (int i = 0; i < buttons.Length; i++) SableUi.MarkSelected(buttons[i], false);
        }

        void SyncMarks()
        {
            Button selected = focused ? SelectedButton() : null;
            for (int i = 0; i < buttons.Length; i++) SableUi.MarkSelected(buttons[i], buttons[i] == selected);
        }
    }
}

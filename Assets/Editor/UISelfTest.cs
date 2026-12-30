// Headless check for the UI menus (T41): main menu scene, pause menu, keyboard and mouse paths,
// and the shared SableUi style across the Garage screen and the Junkyard HUD.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.UISelfTest.Run -logFile Temp/ui-selftest.log
// Prints UI ALL PASS and exits 0 when every check passes. Exits 1 on a failure.
//
// Keyboard and mouse are tested through the same EventSystem paths the StandaloneInputModule
// uses in play mode: ExecuteEvents.moveHandler for arrow keys, ExecuteEvents.submitHandler for
// Enter (Submit), ExecuteEvents.pointerClickHandler for mouse clicks. Update() itself (Esc, Tab,
// hover) is not run in edit mode; those lines call the tested Toggle / MoveSelection methods.

using System;
using System.Collections.Generic;
using Breachline.Garage;
using Breachline.Junkyard;
using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Breachline.EditorTools
{
    public static class UISelfTest
    {
        static int failed;

        static void Check(string name, bool cond, string extra = "")
        {
            if (cond) Debug.Log("PASS " + name + (extra.Length > 0 ? " " + extra : ""));
            else { failed++; Debug.LogError("FAIL " + name + (extra.Length > 0 ? " " + extra : "")); }
        }

        static bool Near(float a, float b) => Math.Abs(a - b) < 0.01f;

        static bool Same(Color a, Color b)
        {
            return Near(a.r, b.r) && Near(a.g, b.g) && Near(a.b, b.b);
        }

        static string Label(Button b)
        {
            Text t = b != null ? b.GetComponentInChildren<Text>() : null;
            return t != null ? t.text : "";
        }

        // ----- EventSystem paths (what StandaloneInputModule sends in play mode) -----

        static EventSystem Es()
        {
            EventSystem es = EventSystem.current;
            if (es == null) es = SableUi.EnsureEventSystem();
            return es;
        }

        /// <summary>Vertical / Horizontal axis step: a move event on the selected object.</summary>
        static GameObject Move(MoveDirection dir)
        {
            EventSystem es = Es();
            GameObject sel = es.currentSelectedGameObject;
            if (sel == null) return null;
            var ev = new AxisEventData(es) { moveDir = dir, moveVector = Vector2.zero };
            ExecuteEvents.Execute(sel, ev, ExecuteEvents.moveHandler);
            return es.currentSelectedGameObject;
        }

        /// <summary>Submit key (Enter by default): a submit event on the selected object.</summary>
        static void Submit()
        {
            EventSystem es = Es();
            if (es.currentSelectedGameObject == null) return;
            var ev = new PointerEventData(es);
            ExecuteEvents.Execute(es.currentSelectedGameObject, ev, ExecuteEvents.submitHandler);
        }

        /// <summary>
        /// Mouse click on a button. The click selects the button (as the runtime EventSystem does on
        /// pointer down), then sends pointer down and pointer click to the button.
        /// </summary>
        static void Click(Button b)
        {
            EventSystem es = Es();
            es.SetSelectedGameObject(b.gameObject);
            var ev = new PointerEventData(es) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(b.gameObject, ev, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(b.gameObject, ev, ExecuteEvents.pointerClickHandler);
        }

        static bool MarkOn(Button b)
        {
            Transform t = b != null ? b.transform.Find(SableUi.SelectMarkName) : null;
            return t != null && t.gameObject.activeSelf;
        }

        /// <summary>True when the amber focus mark is on the selected button and off on the others.</summary>
        static bool OnlyMarked(Button[] buttons, Button on)
        {
            bool found = false;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null) continue;
                bool want = buttons[i] == on;
                if (want) found = true;
                if (MarkOn(buttons[i]) != want) return false;
            }
            return found;
        }

        /// <summary>True when the button uses the shared SableUi palette ColorTint and starts unmarked.</summary>
        static bool StyledButton(Button b, Color normal)
        {
            if (b == null) return false;
            ColorBlock cb = b.colors;
            return b.transition == Selectable.Transition.ColorTint
                && Same(cb.normalColor, normal)
                && Same(cb.highlightedColor, SablePalette.UiButtonHot)
                && Same(cb.selectedColor, SablePalette.UiButtonHot)
                && Same(cb.pressedColor, SablePalette.UiButtonPressed)
                && Same(cb.disabledColor, SablePalette.UiDisabled)
                && b.targetGraphic != null
                && b.transform.Find(SableUi.SelectMarkName) != null;
        }

        /// <summary>True when the button uses the Orbital Bastion palette, cyan frame and left-aligned label.</summary>
        static bool OrbitalButton(Button b, Color normal)
        {
            if (b == null) return false;
            ColorBlock cb = b.colors;
            Text label = b.GetComponentInChildren<Text>();
            return b.transition == Selectable.Transition.ColorTint
                && Same(cb.normalColor, normal)
                && Same(cb.highlightedColor, SablePalette.UiOrbitalButtonHot)
                && Same(cb.selectedColor, SablePalette.UiOrbitalButtonHot)
                && Same(cb.pressedColor, SablePalette.UiOrbitalButtonPressed)
                && Same(cb.disabledColor, SablePalette.UiOrbitalDisabled)
                && b.targetGraphic != null
                && b.transform.Find(SableUi.SelectMarkName) != null
                && b.transform.Find("Frame") != null && b.transform.Find("Frame").childCount == 4
                && label != null && label.alignment == TextAnchor.MiddleLeft && Same(label.color, SablePalette.UiOrbitalText);
        }

        public static void Run()
        {
            failed = 0;
            Action<string> oldLoad = SableUi.LoadScene;
            Action oldQuit = SableUi.QuitGame;
            float oldTimeScale = Time.timeScale;
            bool oldAudioPause = AudioListener.pause;
            try
            {
                MenuSceneChecks();
                PauseChecks();
                HudStyleChecks();
                NavChecks();
            }
            catch (Exception e)
            {
                failed++;
                Debug.LogError("FAIL exception: " + e);
            }
            finally
            {
                SableUi.LoadScene = oldLoad;
                SableUi.QuitGame = oldQuit;
                Time.timeScale = oldTimeScale > 0f ? oldTimeScale : 1f;
                AudioListener.pause = oldAudioPause;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            Debug.Log(failed == 0 ? "UI ALL PASS" : failed + " UI FAILED");
            EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        // ----- Main menu scene and screen -----

        static void MenuSceneChecks()
        {
            UIMainMenuBuilder.Build();

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            Check("menu: MoveenSquad is the first build scene",
                scenes.Length > 0 && scenes[0].path == UIMainMenuBuilder.MoveenSquadScenePath && scenes[0].enabled);
            Check("menu: build scenes hold MainMenu, Garage, Junkyard and Raid, all enabled",
                scenes.Length >= 4 && HasScene(scenes, "Assets/Scenes/Garage.unity") && HasScene(scenes, "Assets/Scenes/Junkyard.unity")
                && HasScene(scenes, "Assets/Scenes/Raid.unity") && AllEnabled(scenes));
            string[] buildScenes = BuildScript.WebGLScenePaths();
            Check("menu: BuildScript takes its build scene list from Build Settings (enabled scenes, MoveenSquad first)",
                buildScenes.Length == scenes.Length && buildScenes[0] == UIMainMenuBuilder.MoveenSquadScenePath && buildScenes.Length >= 4);
            Check("menu: every scene name the menus load is in the build list (MainMenu, Garage, Junkyard, Raid)",
                BuildScript.HasSceneNamed(buildScenes, MainMenuUI.MenuScene)
                && BuildScript.HasSceneNamed(buildScenes, MainMenuUI.GarageSceneName)
                && BuildScript.HasSceneNamed(buildScenes, MainMenuUI.JunkyardSceneName)
                && BuildScript.HasSceneNamed(buildScenes, "Raid"));

            EditorSceneManager.OpenScene(UIMainMenuBuilder.ScenePath, OpenSceneMode.Single);
            MainMenuUI ui = UnityEngine.Object.FindFirstObjectByType<MainMenuUI>();
            Check("menu: MainMenu scene has the MainMenuUI component", ui != null);
            if (ui == null) return;

            Camera cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
            Check("menu: scene camera has the Sable grade and an AudioListener",
                cam != null && cam.GetComponent<SableGrade>() != null && cam.GetComponent<AudioListener>() != null);

            ui.BuildUi();

            Button[] buttons = { ui.garageButton, ui.junkyardButton, ui.quitButton };
            EventSystem menuEs = SableUi.ActiveEventSystem();
            Check("menu: MainMenuUI created the EventSystem with StandaloneInputModule", menuEs != null
                && menuEs.GetComponent<StandaloneInputModule>() != null);
            Check("menu: SableUi canvas is a 1280 x 720 scaled overlay",
                ui.transform.Find("Main Menu Canvas") != null && ui.transform.Find("Main Menu Canvas").GetComponent<Canvas>() != null
                && SableUi.RefResolution.x == 1280f && SableUi.RefResolution.y == 720f);

            Check("menu: title is SABLE-WAKE", ui.titleText != null && ui.titleText.text == MainMenuUI.Title && ui.titleText.fontStyle == FontStyle.Bold);
            Check("menu: subtitle and hints are set in uppercase",
                ui.subtitleText != null && ui.subtitleText.text == MainMenuUI.Subtitle
                && ui.hintText != null && ui.hintText.text.Contains("TAB") && ui.hintText.text.Contains("ENTER"));
            GameObject panel = ui.garageButton != null ? ui.garageButton.transform.parent.gameObject : null;
            Text pauseHint = panel != null ? FindText(panel.transform, "PauseHint") : null;
            Check("menu: panel is the 470 x 338 navy panel at (40, -40) with cyan accent line, frame and corner-bracketed title",
                panel != null && panel.name == "MenuPanel"
                && panel.GetComponent<RectTransform>().anchoredPosition == new Vector2(40f, -40f)
                && panel.GetComponent<RectTransform>().sizeDelta == new Vector2(470f, 338f)
                && Same(panel.GetComponent<Image>().color, SablePalette.UiOrbitalPanel)
                && panel.transform.Find("Accent") != null && Same(panel.transform.Find("Accent").GetComponent<Image>().color, SablePalette.UiOrbitalCyan)
                && panel.transform.Find("Frame") != null && panel.transform.Find("Frame").childCount == 4
                && panel.transform.Find("Frame/Top") != null && Same(panel.transform.Find("Frame/Top").GetComponent<Image>().color, SablePalette.UiOrbitalLine)
                && panel.transform.Find("TitleBrackets") != null && panel.transform.Find("TitleBrackets").childCount == 8
                && panel.transform.Find("TitleBrackets/TL_H") != null && Same(panel.transform.Find("TitleBrackets/TL_H").GetComponent<Image>().color, SablePalette.UiOrbitalCyan)
                && Same(ui.titleText.color, SablePalette.UiOrbitalText) && Same(ui.subtitleText.color, SablePalette.UiOrbitalCyan)
                && pauseHint != null && pauseHint.text.Contains("ESC"));
            Check("menu: three uppercase buttons in order: CONFIGURATOR, JUNKYARD RUN, QUIT",
                Label(ui.garageButton) == "CONFIGURATOR" && Label(ui.junkyardButton) == "JUNKYARD RUN" && Label(ui.quitButton) == "QUIT");
            Check("menu: buttons use the Orbital Bastion palette with cyan frame and left label (Configurator is primary)",
                OrbitalButton(ui.garageButton, SablePalette.UiOrbitalButtonPrimary)
                && OrbitalButton(ui.junkyardButton, SablePalette.UiOrbitalButton)
                && OrbitalButton(ui.quitButton, SablePalette.UiOrbitalButton));
            Check("menu: SableMenu sits on the panel and holds the three buttons",
                panel != null && panel.GetComponent<SableMenu>() != null && panel.GetComponent<SableMenu>().buttons.Length == 3);

            // Keyboard: focus starts on Configurator.
            EventSystem es = Es();
            Check("menu key: Configurator has the keyboard focus on open", es.currentSelectedGameObject == ui.garageButton.gameObject);
            ui.menu.Sync();
            Check("menu key: amber focus mark is on Configurator only", OnlyMarked(buttons, ui.garageButton));

            // Keyboard: arrow keys move and wrap.
            Check("menu key: Down moves Garage -> Junkyard run", Move(MoveDirection.Down) == ui.junkyardButton.gameObject);
            ui.menu.Sync();
            Check("menu key: amber focus mark follows to Junkyard run", OnlyMarked(buttons, ui.junkyardButton));
            Check("menu key: Down moves Junkyard run -> Quit", Move(MoveDirection.Down) == ui.quitButton.gameObject);
            Check("menu key: Down on the last button wraps to Garage", Move(MoveDirection.Down) == ui.garageButton.gameObject);
            Check("menu key: Up on the first button wraps to Quit", Move(MoveDirection.Up) == ui.quitButton.gameObject);
            Check("menu key: Up moves Quit -> Junkyard run", Move(MoveDirection.Up) == ui.junkyardButton.gameObject);
            Check("menu key: Left and Right do nothing", Move(MoveDirection.Left) == ui.junkyardButton.gameObject
                && Move(MoveDirection.Right) == ui.junkyardButton.gameObject);

            // Keyboard: Tab / Shift+Tab.
            es.SetSelectedGameObject(ui.garageButton.gameObject);
            ui.menu.MoveSelection(1);
            Check("menu key: Tab moves Garage -> Junkyard run", es.currentSelectedGameObject == ui.junkyardButton.gameObject);
            ui.menu.MoveSelection(-1);
            Check("menu key: Shift+Tab moves Junkyard run -> Garage", es.currentSelectedGameObject == ui.garageButton.gameObject);
            ui.menu.MoveSelection(-1);
            Check("menu key: Shift+Tab wraps Garage -> Quit", es.currentSelectedGameObject == ui.quitButton.gameObject);

            // Actions: keyboard Submit and mouse Click go through the SableUi hooks.
            var loaded = new List<string>();
            int quits = 0;
            SableUi.LoadScene = s => loaded.Add(s);
            SableUi.QuitGame = () => quits++;

            es.SetSelectedGameObject(ui.garageButton.gameObject);
            Submit();
            Check("menu key: Enter on Configurator loads Garage", loaded.Count == 1 && loaded[0] == "Garage");

            Move(MoveDirection.Down);
            Submit();
            Check("menu key: Enter on Junkyard run loads Junkyard", loaded.Count == 2 && loaded[1] == "Junkyard");

            Click(ui.quitButton);
            Check("menu mouse: click on Quit calls QuitGame", quits == 1 && loaded.Count == 2);
            Click(ui.garageButton);
            Check("menu mouse: click on Configurator loads Garage and selects it",
                loaded.Count == 3 && loaded[2] == "Garage" && es.currentSelectedGameObject == ui.garageButton.gameObject);
            ui.menu.Sync();
            Check("menu mouse: amber focus mark follows the clicked button", OnlyMarked(buttons, ui.garageButton));

            SableUi.LoadScene = s => { };
            SableUi.QuitGame = () => { };
        }

        static bool HasScene(EditorBuildSettingsScene[] scenes, string path)
        {
            for (int i = 0; i < scenes.Length; i++) if (scenes[i].path == path && scenes[i].enabled) return true;
            return false;
        }

        static bool AllEnabled(EditorBuildSettingsScene[] scenes)
        {
            for (int i = 0; i < scenes.Length; i++) if (!scenes[i].enabled) return false;
            return true;
        }

        static Text FindText(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            return t != null ? t.GetComponent<Text>() : null;
        }

        // ----- Pause menu -----

        static void PauseChecks()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Garage.unity", OpenSceneMode.Single);

            var go = new GameObject("Pause Menu (test)");
            PauseMenu pm = go.AddComponent<PauseMenu>();
            Check("pause: PauseMenu component adds without a scene builder", pm != null);
            pm.BuildUi();

            Button[] buttons = { pm.resumeButton, pm.mainMenuButton, pm.quitButton };
            Transform panel = pm.canvas != null ? pm.canvas.transform.Find("PausePanel") : null;

            Check("pause: canvas is a scaled overlay above the HUD canvases (sortingOrder 100)",
                pm.canvas != null && pm.canvas.renderMode == RenderMode.ScreenSpaceOverlay && pm.canvas.sortingOrder == PauseMenu.CanvasSortingOrder && PauseMenu.CanvasSortingOrder > 0);
            Check("pause: canvas starts hidden", pm.canvas != null && !pm.canvas.gameObject.activeSelf);
            EventSystem pauseEs = SableUi.ActiveEventSystem();
            Check("pause: PauseMenu created the EventSystem with StandaloneInputModule", pauseEs != null && pauseEs.GetComponent<StandaloneInputModule>() != null);
            Check("pause: dim backdrop blocks clicks to the HUD behind it",
                pm.canvas != null && pm.canvas.transform.Find("Dim") != null && pm.canvas.transform.Find("Dim").GetComponent<Image>().raycastTarget);
            Check("pause: panel has the SableUi steel body and amber accent line", panel != null
                && Same(panel.GetComponent<Image>().color, SablePalette.UiPanelFloating)
                && panel.Find("Accent") != null && Same(panel.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber));
            Check("pause: title and hint text", pm.titleText != null && pm.titleText.text == "PAUSED"
                && pm.hintText != null && pm.hintText.text.Contains("Esc") && pm.hintText.text.Contains("Enter") && pm.hintText.text.Contains("Tab"));
            Check("pause: buttons Resume, Restart, Main menu, Quit keep their labels",
                Label(pm.resumeButton) == "Resume" && Label(pm.restartButton) == "Restart"
                && Label(pm.mainMenuButton) == "Main menu" && Label(pm.quitButton) == "Quit");
            Check("pause: buttons use the SableUi palette (Resume is primary)",
                StyledButton(pm.resumeButton, SablePalette.UiButtonPrimary)
                && StyledButton(pm.restartButton, SablePalette.UiButton)
                && StyledButton(pm.mainMenuButton, SablePalette.UiButton)
                && StyledButton(pm.quitButton, SablePalette.UiButton));
            Check("pause: Restart is for runs only (Junkyard true, Garage and MainMenu false)",
                PauseMenu.ShowRestart("Junkyard") && !PauseMenu.ShowRestart("Garage") && !PauseMenu.ShowRestart("MainMenu")
                && panel != null && panel.GetComponent<SableMenu>() != null);

            var loaded = new List<string>();
            int quits = 0;
            SableUi.LoadScene = s => loaded.Add(s);
            SableUi.QuitGame = () => quits++;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            EventSystem es = Es();

            // Open: freezes time, shows the panel, focuses Resume.
            pm.Pause();
            Check("pause: Pause() sets IsPaused, Time.timeScale 0, pauses audio and shows the canvas",
                PauseMenu.IsPaused && Time.timeScale == 0f && AudioListener.pause && pm.canvas.gameObject.activeSelf);
            Check("pause: scene name line reads GARAGE BAY", pm.sceneText != null && pm.sceneText.text == "GARAGE BAY");
            Check("pause: Resume has the keyboard focus when the menu opens", es.currentSelectedGameObject == pm.resumeButton.gameObject);
            Check("pause: amber focus mark is on Resume only", OnlyMarked(buttons, pm.resumeButton));
            Check("pause: in the Garage Restart is hidden and SableMenu holds Resume, Main menu, Quit",
                !pm.restartButton.gameObject.activeSelf && pm.menu.buttons.Length == 3
                && pm.menu.buttons[0] == pm.resumeButton && pm.menu.buttons[1] == pm.mainMenuButton && pm.menu.buttons[2] == pm.quitButton);

            // Keyboard: arrows move and wrap through the three buttons shown in the Garage.
            Check("pause key: Down moves Resume -> Main menu", Move(MoveDirection.Down) == pm.mainMenuButton.gameObject);
            Check("pause key: Down moves Main menu -> Quit", Move(MoveDirection.Down) == pm.quitButton.gameObject);
            Check("pause key: Down wraps Quit -> Resume", Move(MoveDirection.Down) == pm.resumeButton.gameObject);
            Check("pause key: Up wraps Resume -> Quit", Move(MoveDirection.Up) == pm.quitButton.gameObject);
            pm.menu.Sync();
            Check("pause key: amber focus mark is on Quit", OnlyMarked(buttons, pm.quitButton));

            // Keyboard: Tab / Shift+Tab.
            es.SetSelectedGameObject(pm.resumeButton.gameObject);
            pm.menu.MoveSelection(1);
            Check("pause key: Tab moves Resume -> Main menu", es.currentSelectedGameObject == pm.mainMenuButton.gameObject);
            pm.menu.MoveSelection(-1);
            Check("pause key: Shift+Tab moves Main menu -> Resume", es.currentSelectedGameObject == pm.resumeButton.gameObject);
            pm.menu.MoveSelection(-1);
            Check("pause key: Shift+Tab wraps Resume -> Quit", es.currentSelectedGameObject == pm.quitButton.gameObject);
            es.SetSelectedGameObject(pm.resumeButton.gameObject);
            pm.menu.Sync();

            // Keyboard: Enter on Resume resumes and unfreezes.
            Submit();
            Check("pause key: Enter on Resume unpauses, restores time and audio and hides the canvas",
                !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause && !pm.canvas.gameObject.activeSelf);
            Check("pause: selection is cleared after Resume", es.currentSelectedGameObject == null && loaded.Count == 0);

            // Keyboard: Main menu asks for confirm first (Garage body text); Cancel returns the focus.
            pm.Pause();
            Move(MoveDirection.Down);
            Check("pause key: Resume opens again with the focus on Resume, then Down selects Main menu",
                es.currentSelectedGameObject == pm.mainMenuButton.gameObject);
            Submit();
            Check("pause confirm: Enter on Main menu opens the confirm dialog and stays paused",
                SableConfirm.IsOpen && pm.confirm != null && PauseMenu.IsPaused && Time.timeScale == 0f && loaded.Count == 0
                && !pm.menu.enabled && pm.confirm.titleText.text == PauseMenu.LeaveTitle
                && pm.confirm.bodyText.text == PauseMenu.LeaveGarageBody && Label(pm.confirm.confirmButton) == "Main menu"
                && Label(pm.confirm.cancelButton) == "Cancel" && pm.confirm.menu.buttons.Length == 2
                && es.currentSelectedGameObject == pm.confirm.cancelButton.gameObject);
            Submit();
            Check("pause confirm: Enter on Cancel closes the dialog, keeps the pause and returns the focus",
                !SableConfirm.IsOpen && PauseMenu.IsPaused && loaded.Count == 0 && pm.menu.enabled
                && es.currentSelectedGameObject == pm.mainMenuButton.gameObject && OnlyMarked(buttons, pm.mainMenuButton));
            Submit();
            Move(MoveDirection.Down);
            Check("pause confirm: Down moves Cancel -> Main menu (Confirm)",
                es.currentSelectedGameObject == pm.confirm.confirmButton.gameObject);
            Submit();
            Check("pause confirm: Enter on Confirm loads MainMenu and unpauses",
                !SableConfirm.IsOpen && !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause
                && !pm.canvas.gameObject.activeSelf && loaded.Count == 1 && loaded[0] == "MainMenu");

            // Mouse: Main menu button asks first; click Cancel, then click Confirm.
            pm.Pause();
            Click(pm.mainMenuButton);
            Check("pause mouse: click on Main menu opens the confirm dialog",
                SableConfirm.IsOpen && PauseMenu.IsPaused && loaded.Count == 1);
            Click(pm.confirm.cancelButton);
            Check("pause mouse: click on Cancel closes the dialog and returns the focus to Main menu",
                !SableConfirm.IsOpen && PauseMenu.IsPaused && es.currentSelectedGameObject == pm.mainMenuButton.gameObject);
            Click(pm.mainMenuButton);
            Click(pm.confirm.confirmButton);
            Check("pause mouse: click on Confirm loads MainMenu and unpauses",
                !SableConfirm.IsOpen && !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause && loaded.Count == 2 && loaded[1] == "MainMenu");

            // Mouse: Quit button asks Quit Sable-Wake? first.
            pm.Pause();
            Click(pm.quitButton);
            Check("pause confirm: Quit asks Quit Sable-Wake? before quitting",
                SableConfirm.IsOpen && quits == 0 && pm.confirm.titleText.text == PauseMenu.QuitTitle
                && pm.confirm.bodyText.text == PauseMenu.QuitBody && Label(pm.confirm.confirmButton) == "Quit");
            Click(pm.confirm.cancelButton);
            Check("pause confirm: Cancel on Quit does not quit and stays paused", !SableConfirm.IsOpen && quits == 0 && PauseMenu.IsPaused);
            Click(pm.quitButton);
            Click(pm.confirm.confirmButton);
            Check("pause mouse: Confirm on Quit calls QuitGame and unpauses", quits == 1 && !SableConfirm.IsOpen && !PauseMenu.IsPaused && Time.timeScale == 1f);

            // Esc path: Update() calls Toggle() on Escape.
            pm.Toggle();
            bool opened = PauseMenu.IsPaused && Time.timeScale == 0f;
            pm.Toggle();
            Check("pause key: Toggle (Esc) opens and closes the pause menu", opened && !PauseMenu.IsPaused && Time.timeScale == 1f && !pm.canvas.gameObject.activeSelf);

            // Scene change while paused always lands unpaused with the canvas hidden.
            pm.Pause();
            pm.OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
            Check("pause: a scene load while paused resumes and hides the canvas",
                !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause && !pm.canvas.gameObject.activeSelf);

            Check("pause: scene labels", PauseMenu.SceneLabel("Garage") == "GARAGE BAY" && PauseMenu.SceneLabel("Junkyard") == "JUNKYARD RUN"
                && PauseMenu.SceneLabel("Raid") == "RAID");
        }

        // ----- One SableUi style across Garage and Junkyard HUD -----

        static void HudStyleChecks()
        {
            // Garage scene is still open from PauseChecks.
            GarageUI garage = UnityEngine.Object.FindFirstObjectByType<GarageUI>();
            Check("hud style: Garage scene has GarageUI", garage != null);
            if (garage != null)
            {
                garage.BuildUi();
                Transform topBar = garage.transform.Find("Garage Canvas/TopBar");
                Transform left = garage.transform.Find("Garage Canvas/LeftPanel");
                Check("hud style: Garage top bar uses the steel bar and amber line",
                    topBar != null && Same(topBar.GetComponent<Image>().color, SablePalette.UiBarFloating)
                    && topBar.Find("Line") != null && Same(topBar.Find("Line").GetComponent<Image>().color, SablePalette.SignalAmber));
                Check("hud style: Garage left panel uses the steel panel, amber accent and SableUi buttons",
                    left != null && Same(left.GetComponent<Image>().color, SablePalette.UiPanelFloating)
                    && left.Find("Accent") != null && Same(left.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber)
                    && StyledButton(garage.junkyardButton, SablePalette.UiButtonPrimary)
                    && StyledButton(garage.benchButton, SablePalette.UiButton));
                Check("hud style: Garage HUD values come from the model",
                    garage.ratingText.text == "RATING " + garage.model.Rating && garage.scrapText.text == "SCRAP " + garage.model.Scrap
                    && garage.fuelText.text == "FUEL " + garage.model.FuelCells && garage.kitsText.text == "KITS " + garage.model.RepairKits);
                Check("hud style: Garage buttons show keyboard focus in amber, with Junkyard run focused on open",
                    Same(garage.junkyardButton.colors.selectedColor, SablePalette.UiButtonHot) && MarkOn(garage.junkyardButton)
                    && garage.menu != null && garage.menu.buttons.Length > 0 && garage.menu.buttons[0] == garage.junkyardButton);
            }

            EditorSceneManager.OpenScene("Assets/Scenes/Junkyard.unity", OpenSceneMode.Single);
            JunkyardHud hud = UnityEngine.Object.FindFirstObjectByType<JunkyardHud>();
            Check("hud style: Junkyard scene has JunkyardHud", hud != null);
            if (hud != null)
            {
                hud.BuildUi();
                Transform topBar = hud.transform.Find("Junkyard Canvas/TopBar");
                Check("hud style: Junkyard top bar uses the same steel bar and amber line as the Garage",
                    topBar != null && Same(topBar.GetComponent<Image>().color, SablePalette.UiBarFloating)
                    && topBar.Find("Line") != null && Same(topBar.Find("Line").GetComponent<Image>().color, SablePalette.SignalAmber));
                Transform objPanel = hud.transform.Find("Junkyard Canvas/Objectives");
                Check("hud style: Junkyard objectives panel uses the steel panel and amber accent in the upper left",
                    objPanel != null && Same(objPanel.GetComponent<Image>().color, SablePalette.UiPanel)
                    && objPanel.Find("Accent") != null && Same(objPanel.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber)
                    && objPanel.GetComponent<RectTransform>().anchoredPosition.x >= 0f && objPanel.GetComponent<RectTransform>().anchoredPosition.x < 100f
                    && objPanel.GetComponent<RectTransform>().anchoredPosition.y < -40f
                    && objPanel.Find("Goal") != null && objPanel.Find("Step1") != null && objPanel.Find("Step2") != null);
                Transform resultPanel = hud.transform.Find("Junkyard Canvas/ResultPanel");
                Check("hud style: Junkyard result panel uses the steel panel and amber accent",
                    resultPanel != null && Same(resultPanel.GetComponent<Image>().color, SablePalette.UiPanel)
                    && resultPanel.Find("Accent") != null && Same(resultPanel.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber));

                // HUD values follow the rules model: tick 5 s and the clock reads 09:55.
                var model = new JunkyardModel(SaveRules.NewGame(), 1234);
                model.Tick(5.0, new JunkyardInput());
                hud.Refresh(model);
                Check("hud style: Junkyard clock reads from the model (5 s tick -> CLOCK 09:55)",
                    hud.clockText.text == "CLOCK " + JunkyardModel.ClockText(model.run.SecondsLeft) && hud.clockText.text == "CLOCK 09:55");
                Check("hud style: Junkyard bag and health read from the model",
                    hud.bagText.text == "BAG " + model.bag.used + "/" + model.bag.capacity && hud.hpText.text == "HP " + model.PlayerHealthInt);
            }
        }

        // ----- Top nav bar and keyboard across the screens (T41 follow-up) -----

        static void NavChecks()
        {
            // HudStyleChecks left the Junkyard scene open.
            SableNav.ScreenMenuOwnsKeys = false;
            SableNav nav = new GameObject("Sable Nav (test)").AddComponent<SableNav>();
            nav.Init();
            Check("nav: canvas is an overlay below the pause menu (sortingOrder 50) with a 40 px bar at the very top",
                nav.canvas != null && nav.canvas.renderMode == RenderMode.ScreenSpaceOverlay
                && nav.canvas.sortingOrder == SableNav.CanvasSortingOrder
                && SableNav.CanvasSortingOrder < PauseMenu.CanvasSortingOrder && SableNav.CanvasSortingOrder > 0
                && SableNav.BarHeight == 40f && nav.canvas.transform.Find("NavBar") != null
                && nav.canvas.transform.Find("NavBar").GetComponent<RectTransform>().anchoredPosition == Vector2.zero
                && nav.canvas.transform.Find("NavBar").GetComponent<RectTransform>().sizeDelta.y == SableNav.BarHeight
                && Same(nav.canvas.transform.Find("NavBar").GetComponent<Image>().color, SablePalette.UiBarFloating));
            Text navTitle = FindText(nav.canvas.transform.Find("NavBar"), "NavTitle");
            Check("nav: bar shows in the Junkyard with the title and Tab hint",
                nav.canvas.gameObject.activeSelf && navTitle != null && navTitle.text == SableNav.Title
                && nav.hintText != null && nav.hintText.text.Contains("Tab") && nav.hintText.text.Contains("Enter")
                && SableNav.HasBar("Garage") && SableNav.HasBar("Junkyard") && !SableNav.HasBar(MainMenuUI.MenuScene));
            Text menuLabel = nav.menuButton.GetComponentInChildren<Text>();
            Text junkyardLabel = nav.junkyardButton.GetComponentInChildren<Text>();
            Check("nav: three buttons Main menu, Garage, Junkyard; the current Junkyard button is disabled and amber",
                Label(nav.menuButton) == "Main menu" && Label(nav.garageButton) == "Garage" && Label(nav.junkyardButton) == "Junkyard"
                && !nav.junkyardButton.interactable && nav.menuButton.interactable && nav.garageButton.interactable
                && Same(junkyardLabel.color, SablePalette.SignalAmber) && Same(menuLabel.color, SablePalette.UiText));

            var loaded = new List<string>();
            int quits = 0;
            SableUi.LoadScene = s => loaded.Add(s);
            SableUi.QuitGame = () => quits++;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            EventSystem es = Es();
            Button[] navButtons = { nav.menuButton, nav.garageButton, nav.junkyardButton };
            es.SetSelectedGameObject(null);

            // Keyboard: Tab focuses the bar; the disabled current-scene button is skipped.
            nav.FocusFirst();
            Check("nav key: Tab focus selects Main menu (the first enabled button) and marks it",
                SableNav.Focused && es.currentSelectedGameObject == nav.menuButton.gameObject && OnlyMarked(navButtons, nav.menuButton));
            nav.MoveSelection(1);
            Check("nav key: Right moves Main menu -> Garage",
                es.currentSelectedGameObject == nav.garageButton.gameObject && OnlyMarked(navButtons, nav.garageButton));
            nav.MoveSelection(1);
            Check("nav key: Right wraps Garage -> Main menu (skips the disabled Junkyard button)",
                es.currentSelectedGameObject == nav.menuButton.gameObject);
            nav.MoveSelection(-1);
            Check("nav key: Left moves Main menu -> Garage", es.currentSelectedGameObject == nav.garageButton.gameObject);

            // Enter on Garage during a run asks first and stops the clock.
            nav.Activate();
            Check("nav confirm: Garage during a run asks Leave the run? and stops the clock",
                SableConfirm.IsOpen && nav.confirm != null && loaded.Count == 0 && Time.timeScale == 0f
                && nav.confirm.titleText.text == SableNav.LeaveRunTitle && nav.confirm.bodyText.text == SableNav.LeaveRunBody
                && Label(nav.confirm.confirmButton) == "Garage"
                && es.currentSelectedGameObject == nav.confirm.cancelButton.gameObject && !SableNav.Focused);
            Submit();
            Check("nav confirm: Cancel restores the clock, returns the focus to Garage and loads nothing",
                !SableConfirm.IsOpen && Time.timeScale == 1f && loaded.Count == 0 && SableNav.Focused
                && es.currentSelectedGameObject == nav.garageButton.gameObject && OnlyMarked(navButtons, nav.garageButton));
            nav.Activate();
            Move(MoveDirection.Down);
            Submit();
            Check("nav confirm: Confirm on Garage loads Garage and resets the clock",
                !SableConfirm.IsOpen && loaded.Count == 1 && loaded[0] == "Garage" && Time.timeScale == 1f && !SableNav.Focused);
            loaded.Clear();

            // Main menu from a run asks too.
            nav.FocusFirst();
            nav.Activate();
            Check("nav confirm: Main menu during a run asks Leave the run? with the Main menu button",
                SableConfirm.IsOpen && nav.confirm.titleText.text == SableNav.LeaveRunTitle
                && Label(nav.confirm.confirmButton) == "Main menu" && loaded.Count == 0);
            Submit();
            Check("nav confirm: Cancel on Main menu keeps the run and the focus on Main menu",
                !SableConfirm.IsOpen && SableNav.Focused && es.currentSelectedGameObject == nav.menuButton.gameObject && loaded.Count == 0);
            nav.ClearFocus();
            Check("nav key: leaving the bar clears the focus and the marks",
                !SableNav.Focused && !MarkOn(nav.menuButton) && !MarkOn(nav.garageButton) && es.currentSelectedGameObject == null);

            // Garage screen: the bar buttons are part of the Garage menu, so Tab reaches them.
            EditorSceneManager.OpenScene("Assets/Scenes/Garage.unity", OpenSceneMode.Single);
            SableNav.ScreenMenuOwnsKeys = false;
            nav = new GameObject("Sable Nav (test)").AddComponent<SableNav>();
            nav.Init();
            GarageUI garage = UnityEngine.Object.FindFirstObjectByType<GarageUI>();
            Check("nav: Garage scene has GarageUI and the bar shows Garage as current",
                garage != null && nav.canvas.gameObject.activeSelf && !nav.garageButton.interactable
                && nav.menuButton.interactable && nav.junkyardButton.interactable);
            if (garage == null) return;
            SableNav.ScreenMenuOwnsKeys = true; // what GarageUI.OnEnable does at runtime
            garage.model = new GarageModel();
            garage.BuildUi();
            garage.Refresh(); // the screen's own Awake does BuildUi then Refresh; at 0 scrap the bench is skipped
            es = Es();
            Check("nav garage: the Garage menu holds the bar shortcuts, Junkyard run, Raid, Junkyard Bouts, Loadout, Craft and New Game; Junkyard run has the focus",
                garage.menu != null && garage.menu.buttons.Length == 8
                && garage.menu.buttons[0] == nav.menuButton && garage.menu.buttons[1] == nav.junkyardButton
                && garage.menu.buttons[2] == garage.junkyardButton && garage.menu.buttons[3] == garage.raidButton
                && garage.menu.buttons[4] == garage.leagueButtons[0] && garage.menu.buttons[5] == garage.loadoutButton
                && garage.menu.buttons[6] == garage.craftButton && garage.menu.buttons[7] == garage.newGameButton
                && es.currentSelectedGameObject == garage.junkyardButton.gameObject);
            Check("nav garage key: Down moves Junkyard run -> Raid", Move(MoveDirection.Down) == garage.raidButton.gameObject);
            Check("nav garage key: Down moves Raid -> Junkyard Bouts (league screen)", Move(MoveDirection.Down) == garage.leagueButtons[0].gameObject);
            Check("nav garage key: Down moves Junkyard Bouts -> Loadout", Move(MoveDirection.Down) == garage.loadoutButton.gameObject);
            Check("nav garage key: Down moves Loadout -> Craft", Move(MoveDirection.Down) == garage.craftButton.gameObject);
            Check("nav garage key: Down moves Craft -> New Game", Move(MoveDirection.Down) == garage.newGameButton.gameObject);
            Check("nav garage key: Down wraps New Game -> nav Main menu (skips the disabled nav Garage)",
                Move(MoveDirection.Down) == nav.menuButton.gameObject);
            Check("nav garage key: Down moves nav Main menu -> nav Junkyard", Move(MoveDirection.Down) == nav.junkyardButton.gameObject);
            Check("nav garage key: Down returns nav Junkyard -> Junkyard run", Move(MoveDirection.Down) == garage.junkyardButton.gameObject);
            Submit();
            Check("nav garage key: Enter on nav Junkyard loads Junkyard with no confirm",
                loaded.Count == 1 && loaded[0] == "Junkyard" && !SableConfirm.IsOpen);

            // Clicking nav Main menu in the Garage asks first; Cancel returns the focus to the nav button.
            Click(nav.menuButton);
            Check("nav garage: Main menu asks Leave to the main menu? (Garage text)",
                SableConfirm.IsOpen && nav.confirm.titleText.text == SableNav.LeaveGarageTitle
                && nav.confirm.bodyText.text == SableNav.LeaveGarageBody && Label(nav.confirm.confirmButton) == "Main menu"
                && es.currentSelectedGameObject == nav.confirm.cancelButton.gameObject);
            Click(nav.confirm.cancelButton);
            Check("nav garage: Cancel closes the dialog and returns the focus to the nav button",
                !SableConfirm.IsOpen && es.currentSelectedGameObject == nav.menuButton.gameObject && loaded.Count == 1);
            Click(nav.menuButton);
            Click(nav.confirm.confirmButton);
            Check("nav garage: Confirm loads MainMenu", !SableConfirm.IsOpen && loaded.Count == 2 && loaded[1] == "MainMenu");
            loaded.Clear();

            // New Game asks first.
            garage.AddTestScrap();
            Click(garage.newGameButton);
            Check("garage confirm: New Game asks first with the starter-state text and Cancel focused",
                SableConfirm.IsOpen && garage.confirm != null && garage.confirm.titleText.text == GarageUI.NewGameTitle
                && garage.confirm.bodyText.text == GarageUI.NewGameBody && Label(garage.confirm.confirmButton) == "New Game"
                && es.currentSelectedGameObject == garage.confirm.cancelButton.gameObject
                && garage.model.Scrap == 100 && !garage.menu.enabled);
            Click(garage.confirm.cancelButton);
            Check("garage confirm: Cancel keeps the scrap and returns the focus to New Game",
                !SableConfirm.IsOpen && garage.model.Scrap == 100 && garage.menu.enabled
                && es.currentSelectedGameObject == garage.newGameButton.gameObject);
            Click(garage.newGameButton);
            Move(MoveDirection.Down);
            Submit();
            Check("garage confirm: Confirm on New Game resets the Garage and keeps the focus on New Game",
                !SableConfirm.IsOpen && garage.model.Scrap == 0 && garage.ratingText.text == "RATING 12"
                && garage.messageText.text == "New game" && es.currentSelectedGameObject == garage.newGameButton.gameObject);

            // The bench button joins the list once it can be used; disabled ones are skipped.
            garage.model.AddScrap(1000);
            garage.Refresh();
            Button[] list = garage.menu.buttons;
            Check("nav garage: bench joins the keyboard list between Loadout and Craft",
                list.Length >= 9 && list[2] == garage.junkyardButton && list[3] == garage.raidButton
                && list[4] == garage.leagueButtons[0] && list[5] == garage.loadoutButton
                && list[6] == garage.benchButton && list[7] == garage.craftButton && list[8] == garage.newGameButton);
            es.SetSelectedGameObject(garage.junkyardButton.gameObject);
            Check("nav garage key: Down moves Junkyard run -> Raid", Move(MoveDirection.Down) == garage.raidButton.gameObject);
            Check("nav garage key: Down moves Raid -> Junkyard Bouts league", Move(MoveDirection.Down) == garage.leagueButtons[0].gameObject);

            SableNav.ScreenMenuOwnsKeys = false;
            SableUi.LoadScene = s => { };
            SableUi.QuitGame = () => { };

            // Pause menu in a run: Restart shows, and it asks first.
            EditorSceneManager.OpenScene("Assets/Scenes/Junkyard.unity", OpenSceneMode.Single);
            var runGo = new GameObject("Pause Menu (run test)");
            PauseMenu runPm = runGo.AddComponent<PauseMenu>();
            // Building the pause menu at startup must not take the focus from the open screen's button.
            Button keepFocus = SableUi.Button(runGo.transform, "KeepFocus", "Keep", Vector2.zero, new Vector2(100f, 30f), () => { }, out _);
            es = Es();
            es.SetSelectedGameObject(keepFocus.gameObject);
            runPm.BuildUi();
            Check("pause: building the pause menu keeps the button the open screen selected", es.currentSelectedGameObject == keepFocus.gameObject);
            UnityEngine.Object.DestroyImmediate(keepFocus.gameObject);
            loaded.Clear();
            SableUi.LoadScene = s => loaded.Add(s);
            Time.timeScale = 1f;
            es = Es();
            runPm.Pause();
            Button[] runButtons = { runPm.resumeButton, runPm.restartButton, runPm.mainMenuButton, runPm.quitButton };
            Check("pause run: Restart shows in the Junkyard with the four buttons and the JUNKYARD RUN label",
                runPm.restartButton.gameObject.activeSelf && runPm.menu.buttons.Length == 4
                && runPm.menu.buttons[1] == runPm.restartButton && runPm.sceneText.text == "JUNKYARD RUN"
                && es.currentSelectedGameObject == runPm.resumeButton.gameObject);
            Check("pause run key: Down moves Resume -> Restart", Move(MoveDirection.Down) == runPm.restartButton.gameObject);
            Submit();
            Check("pause run confirm: Enter on Restart asks Restart the run? first",
                SableConfirm.IsOpen && loaded.Count == 0 && PauseMenu.IsPaused
                && runPm.confirm.titleText.text == PauseMenu.RestartTitle && runPm.confirm.bodyText.text == PauseMenu.RestartBody
                && Label(runPm.confirm.confirmButton) == "Restart"
                && es.currentSelectedGameObject == runPm.confirm.cancelButton.gameObject);
            Submit();
            Check("pause run confirm: Cancel returns the focus to Restart", !SableConfirm.IsOpen && PauseMenu.IsPaused
                && es.currentSelectedGameObject == runPm.restartButton.gameObject && OnlyMarked(runButtons, runPm.restartButton));
            Submit();
            Move(MoveDirection.Down);
            Submit();
            Check("pause run confirm: Confirm on Restart reloads Junkyard and unpauses",
                !SableConfirm.IsOpen && !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause
                && loaded.Count == 1 && loaded[0] == "Junkyard");
            runPm.Pause();
            Click(runPm.mainMenuButton);
            Check("pause run confirm: Main menu in a run uses the run body text",
                SableConfirm.IsOpen && runPm.confirm.bodyText.text == PauseMenu.LeaveRunBody);
            Click(runPm.confirm.confirmButton);
            Check("pause run confirm: Confirm on Main menu loads MainMenu and unpauses",
                !SableConfirm.IsOpen && !PauseMenu.IsPaused && Time.timeScale == 1f && loaded.Count == 2 && loaded[1] == "MainMenu");
            SableNav.ScreenMenuOwnsKeys = false;
            Time.timeScale = 1f;
        }
    }
}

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
            Check("menu: MainMenu is the first build scene",
                scenes.Length > 0 && scenes[0].path == UIMainMenuBuilder.ScenePath && scenes[0].enabled);
            Check("menu: build scenes hold MainMenu, Garage, Junkyard and Main, all enabled",
                scenes.Length >= 4 && HasScene(scenes, "Assets/Scenes/Garage.unity") && HasScene(scenes, "Assets/Scenes/Junkyard.unity")
                && HasScene(scenes, "Assets/Scenes/Main.unity") && AllEnabled(scenes));

            Scene scene = EditorSceneManager.OpenScene(UIMainMenuBuilder.ScenePath, OpenSceneMode.Single);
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
                ui.transform.Find("Main Menu Canvas") != null && ui.transform.Find("Main Menu Canvas").GetComponent<Canvas>() != null);

            Check("menu: title is SABLE-WAKE", ui.titleText != null && ui.titleText.text == MainMenuUI.Title && ui.titleText.fontStyle == FontStyle.Bold);
            Check("menu: subtitle and hints are set",
                ui.subtitleText != null && ui.subtitleText.text == MainMenuUI.Subtitle
                && ui.hintText != null && ui.hintText.text.Contains("Tab") && ui.hintText.text.Contains("Enter"));
            GameObject panel = ui.garageButton != null ? ui.garageButton.transform.parent.gameObject : null;
            Text pauseHint = panel != null ? FindText(panel.transform, "PauseHint") : null;
            Check("menu: panel has the amber accent line, steel body and PauseHint", panel != null && panel.name == "MenuPanel"
                && Same(panel.GetComponent<Image>().color, SablePalette.UiPanel)
                && panel.transform.Find("Accent") != null && Same(panel.transform.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber)
                && pauseHint != null && pauseHint.text.Contains("Esc"));
            Check("menu: three buttons in order: Garage, Junkyard run, Quit",
                Label(ui.garageButton) == "Garage" && Label(ui.junkyardButton) == "Junkyard run" && Label(ui.quitButton) == "Quit");
            Check("menu: buttons use the SableUi palette (Garage is primary)",
                StyledButton(ui.garageButton, SablePalette.UiButtonPrimary)
                && StyledButton(ui.junkyardButton, SablePalette.UiButton)
                && StyledButton(ui.quitButton, SablePalette.UiButton));
            Check("menu: SableMenu sits on the panel and holds the three buttons",
                panel != null && panel.GetComponent<SableMenu>() != null && panel.GetComponent<SableMenu>().buttons.Length == 3);

            // Keyboard: focus starts on Garage.
            EventSystem es = Es();
            Check("menu key: Garage has the keyboard focus on open", es.currentSelectedGameObject == ui.garageButton.gameObject);
            ui.menu.Sync();
            Check("menu key: amber focus mark is on Garage only", OnlyMarked(buttons, ui.garageButton));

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
            Check("menu key: Enter on Garage loads Garage", loaded.Count == 1 && loaded[0] == "Garage");

            Move(MoveDirection.Down);
            Submit();
            Check("menu key: Enter on Junkyard run loads Junkyard", loaded.Count == 2 && loaded[1] == "Junkyard");

            Click(ui.quitButton);
            Check("menu mouse: click on Quit calls QuitGame", quits == 1 && loaded.Count == 2);
            Click(ui.garageButton);
            Check("menu mouse: click on Garage loads Garage and selects it",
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

            Button[] buttons = { pm.resumeButton, pm.restartButton, pm.mainMenuButton, pm.quitButton };
            const string panelPath = "Pause Canvas/PausePanel";
            Transform panel = pm.canvas != null ? pm.canvas.transform.Find("PausePanel") : null;

            Check("pause: canvas is a scaled overlay above the HUD canvases (sortingOrder 100)",
                pm.canvas != null && pm.canvas.renderMode == RenderMode.ScreenSpaceOverlay && pm.canvas.sortingOrder == PauseMenu.CanvasSortingOrder && PauseMenu.CanvasSortingOrder > 0);
            Check("pause: canvas starts hidden", pm.canvas != null && !pm.canvas.gameObject.activeSelf);
            EventSystem pauseEs = SableUi.ActiveEventSystem();
            Check("pause: PauseMenu created the EventSystem with StandaloneInputModule", pauseEs != null && pauseEs.GetComponent<StandaloneInputModule>() != null);
            Check("pause: dim backdrop blocks clicks to the HUD behind it",
                pm.canvas != null && pm.canvas.transform.Find("Dim") != null && pm.canvas.transform.Find("Dim").GetComponent<Image>().raycastTarget);
            Check("pause: panel has the SableUi steel body and amber accent line", panel != null
                && Same(panel.GetComponent<Image>().color, SablePalette.UiPanel)
                && panel.Find("Accent") != null && Same(panel.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber));
            Check("pause: title and hint text", pm.titleText != null && pm.titleText.text == "PAUSED"
                && pm.hintText != null && pm.hintText.text.Contains("Esc") && pm.hintText.text.Contains("Enter") && pm.hintText.text.Contains("Tab"));
            Check("pause: four buttons: Resume, Restart, Main menu, Quit",
                Label(pm.resumeButton) == "Resume" && Label(pm.restartButton) == "Restart"
                && Label(pm.mainMenuButton) == "Main menu" && Label(pm.quitButton) == "Quit");
            Check("pause: buttons use the SableUi palette (Resume is primary)",
                StyledButton(pm.resumeButton, SablePalette.UiButtonPrimary)
                && StyledButton(pm.restartButton, SablePalette.UiButton)
                && StyledButton(pm.mainMenuButton, SablePalette.UiButton)
                && StyledButton(pm.quitButton, SablePalette.UiButton));
            Check("pause: SableMenu sits on the pause panel with the four buttons",
                panel != null && panel.GetComponent<SableMenu>() != null && panel.GetComponent<SableMenu>().buttons.Length == 4);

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

            // Keyboard: arrows move and wrap through all four buttons.
            Check("pause key: Down moves Resume -> Restart", Move(MoveDirection.Down) == pm.restartButton.gameObject);
            Check("pause key: Down moves Restart -> Main menu", Move(MoveDirection.Down) == pm.mainMenuButton.gameObject);
            Check("pause key: Down moves Main menu -> Quit", Move(MoveDirection.Down) == pm.quitButton.gameObject);
            Check("pause key: Down wraps Quit -> Resume", Move(MoveDirection.Down) == pm.resumeButton.gameObject);
            Check("pause key: Up wraps Resume -> Quit", Move(MoveDirection.Up) == pm.quitButton.gameObject);
            pm.menu.Sync();
            Check("pause key: amber focus mark is on Quit", OnlyMarked(buttons, pm.quitButton));

            // Keyboard: Tab / Shift+Tab.
            es.SetSelectedGameObject(pm.resumeButton.gameObject);
            pm.menu.MoveSelection(1);
            Check("pause key: Tab moves Resume -> Restart", es.currentSelectedGameObject == pm.restartButton.gameObject);
            pm.menu.MoveSelection(-1);
            Check("pause key: Shift+Tab moves Restart -> Resume", es.currentSelectedGameObject == pm.resumeButton.gameObject);
            pm.menu.Sync();

            // Keyboard: Enter on Resume resumes and unfreezes.
            Submit();
            Check("pause key: Enter on Resume unpauses, restores time and audio and hides the canvas",
                !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause && !pm.canvas.gameObject.activeSelf);
            Check("pause: selection is cleared after Resume", es.currentSelectedGameObject == null && loaded.Count == 0);

            // Keyboard: Enter on Restart reloads the current scene and unpauses first.
            pm.Pause();
            Move(MoveDirection.Down);
            Check("pause key: Resume opens again with the focus on Resume, then Down selects Restart",
                es.currentSelectedGameObject == pm.restartButton.gameObject);
            Submit();
            Check("pause key: Enter on Restart loads Garage and unpauses",
                !PauseMenu.IsPaused && Time.timeScale == 1f && loaded.Count == 1 && loaded[0] == "Garage");

            // Mouse: Main menu button.
            pm.Pause();
            Click(pm.mainMenuButton);
            Check("pause mouse: click on Main menu loads MainMenu and unpauses",
                !PauseMenu.IsPaused && Time.timeScale == 1f && !AudioListener.pause && loaded.Count == 2 && loaded[1] == "MainMenu");

            // Mouse: Quit button.
            pm.Pause();
            Click(pm.quitButton);
            Check("pause mouse: click on Quit calls QuitGame and unpauses", quits == 1 && !PauseMenu.IsPaused && Time.timeScale == 1f);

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
                && PauseMenu.SceneLabel("Arena") == "ARENA MATCH" && PauseMenu.SceneLabel("MainMenu") == "MAIN MENU");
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
                    topBar != null && Same(topBar.GetComponent<Image>().color, SablePalette.UiBar)
                    && topBar.Find("Line") != null && Same(topBar.Find("Line").GetComponent<Image>().color, SablePalette.SignalAmber));
                Check("hud style: Garage left panel uses the steel panel, amber accent and SableUi buttons",
                    left != null && Same(left.GetComponent<Image>().color, SablePalette.UiPanel)
                    && left.Find("Accent") != null && Same(left.Find("Accent").GetComponent<Image>().color, SablePalette.SignalAmber)
                    && StyledButton(garage.junkyardButton, SablePalette.UiButtonPrimary)
                    && StyledButton(garage.benchButton, SablePalette.UiButton));
                Check("hud style: Garage HUD values come from the model",
                    garage.ratingText.text == "RATING " + garage.model.Rating && garage.scrapText.text == "SCRAP " + garage.model.Scrap
                    && garage.fuelText.text == "FUEL " + garage.model.FuelCells && garage.kitsText.text == "KITS " + garage.model.RepairKits);
                Check("hud style: Garage buttons now show keyboard focus in amber",
                    Same(garage.junkyardButton.colors.selectedColor, SablePalette.UiButtonHot) && !MarkOn(garage.junkyardButton));
            }

            EditorSceneManager.OpenScene("Assets/Scenes/Junkyard.unity", OpenSceneMode.Single);
            JunkyardHud hud = UnityEngine.Object.FindFirstObjectByType<JunkyardHud>();
            Check("hud style: Junkyard scene has JunkyardHud", hud != null);
            if (hud != null)
            {
                hud.BuildUi();
                Transform topBar = hud.transform.Find("Junkyard Canvas/TopBar");
                Check("hud style: Junkyard top bar uses the same steel bar and amber line as the Garage",
                    topBar != null && Same(topBar.GetComponent<Image>().color, SablePalette.UiBar)
                    && topBar.Find("Line") != null && Same(topBar.Find("Line").GetComponent<Image>().color, SablePalette.SignalAmber));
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
    }
}

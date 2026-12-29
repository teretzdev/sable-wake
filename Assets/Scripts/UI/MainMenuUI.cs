// Main menu (T41). The uGUI screen is built from code at runtime in the SableUi style: a steel
// panel with the title, a short tagline and three buttons: Garage, Junkyard run, Quit.
// Keyboard: arrows / Tab move, Enter (Submit) activates; mouse: click.
// The Garage button has the keyboard focus when the menu opens.
// The scene holds the MainMenuUI component (built by UIMainMenuBuilder).

using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        public const string MenuScene = "MainMenu";
        public const string GarageSceneName = "Garage";
        public const string JunkyardSceneName = "Junkyard";
        public const string Title = "SABLE-WAKE";
        public const string Subtitle = "Loot the Junkyard. Build the mech. Take the Arena.";
        public const string HintText = "Arrow keys or Tab: select  ·  Enter or click: choose";

        // UI references (public for the editor self-test).
        public Text titleText;
        public Text subtitleText;
        public Text hintText;
        public Button garageButton;
        public Button junkyardButton;
        public Button quitButton;
        public SableMenu menu;

        bool built;

        void Awake()
        {
            BuildUi();
        }

        // ----- Build the screen from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;

            Transform root = SableUi.MakeCanvas(transform, "Main Menu Canvas").transform;

            // Small floating panel in the top-left corner; the rest of the screen shows the sky.
            GameObject panel = SableUi.Panel(root, "MenuPanel", new Vector2(40f, -40f), new Vector2(380f, 320f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            Transform p = panel.transform;

            titleText = SableUi.Label(p, "Title", Title, 36, TextAnchor.MiddleLeft,
                new Vector2(22f, -14f), new Vector2(336f, 46f), SablePalette.UiText, true);
            SableUi.Block(p, "TitleLine", new Vector2(24f, -62f), new Vector2(64f, 3f), SablePalette.SignalAmber);
            subtitleText = SableUi.Label(p, "Subtitle", Subtitle, 13, TextAnchor.UpperLeft,
                new Vector2(24f, -72f), new Vector2(332f, 36f), SablePalette.UiTextDim, false, true);

            garageButton = SableUi.Button(p, "GarageButton", "Garage", new Vector2(24f, -118f), new Vector2(300f, 34f),
                OnGarage, out _, true);
            junkyardButton = SableUi.Button(p, "JunkyardButton", "Junkyard run", new Vector2(24f, -158f), new Vector2(300f, 34f),
                OnJunkyard, out _);
            quitButton = SableUi.Button(p, "QuitButton", "Quit", new Vector2(24f, -198f), new Vector2(300f, 34f),
                OnQuit, out _);

            SableUi.Label(p, "PauseHint", "In a run: Esc opens the pause menu.", 11, TextAnchor.MiddleLeft,
                new Vector2(24f, -246f), new Vector2(332f, 20f), SablePalette.UiTextDim);
            hintText = SableUi.Label(p, "Hint", HintText, 11, TextAnchor.MiddleLeft,
                new Vector2(24f, -264f), new Vector2(332f, 20f), SablePalette.UiTextDim);

            menu = SableMenu.Wire(panel, new[] { garageButton, junkyardButton, quitButton }, garageButton);
        }

        // ----- Button actions -----

        public void OnGarage()
        {
            SableUi.LoadScene(GarageSceneName);
        }

        public void OnJunkyard()
        {
            SableUi.LoadScene(JunkyardSceneName);
        }

        public void OnQuit()
        {
            SableUi.QuitGame();
        }
    }
}

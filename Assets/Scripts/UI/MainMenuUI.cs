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

            // Left steel panel; the rest of the screen shows the Sable dusk sky behind it.
            GameObject panel = SableUi.Panel(root, "MenuPanel", new Vector2(64f, -96f), new Vector2(620f, 530f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            Transform p = panel.transform;

            titleText = SableUi.Label(p, "Title", Title, 64, TextAnchor.MiddleLeft,
                new Vector2(36f, -32f), new Vector2(548f, 78f), SablePalette.UiText, true);
            SableUi.Block(p, "TitleLine", new Vector2(38f, -114f), new Vector2(96f, 5f), SablePalette.SignalAmber);
            subtitleText = SableUi.Label(p, "Subtitle", Subtitle, 18, TextAnchor.UpperLeft,
                new Vector2(38f, -134f), new Vector2(544f, 54f), SablePalette.UiTextDim, false, true);

            garageButton = SableUi.Button(p, "GarageButton", "Garage", new Vector2(38f, -214f), new Vector2(480f, 52f),
                OnGarage, out _, true);
            junkyardButton = SableUi.Button(p, "JunkyardButton", "Junkyard run", new Vector2(38f, -276f), new Vector2(480f, 52f),
                OnJunkyard, out _);
            quitButton = SableUi.Button(p, "QuitButton", "Quit", new Vector2(38f, -338f), new Vector2(480f, 52f),
                OnQuit, out _);

            SableUi.Label(p, "PauseHint", "In a run: Esc opens the pause menu.", 16, TextAnchor.MiddleLeft,
                new Vector2(38f, -440f), new Vector2(544f, 26f), SablePalette.UiTextDim);
            hintText = SableUi.Label(p, "Hint", HintText, 16, TextAnchor.MiddleLeft,
                new Vector2(38f, -470f), new Vector2(544f, 26f), SablePalette.UiTextDim);

            menu = SableMenu.Wire(panel, new[] { garageButton, junkyardButton, quitButton }, garageButton);
        }

        // ----- Button actions -----

        public void OnGarage()
        {
            SableUi.LoadScene(MainMenuUI.GarageSceneName);
        }

        public void OnJunkyard()
        {
            SableUi.LoadScene(MainMenuUI.JunkyardSceneName);
        }

        public void OnQuit()
        {
            SableUi.QuitGame();
        }

        public const string GarageSceneName = "Garage";
        public const string JunkyardSceneName = "Junkyard";
    }
}

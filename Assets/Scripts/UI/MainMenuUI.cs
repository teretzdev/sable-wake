// Main menu (T41). The uGUI screen is built from code at runtime in the Orbital Bastion style:
// a compact navy panel in the top-left with a cyan frame, a title block inside cyan corner
// brackets, a cyan tagline and a vertical list of uppercase buttons: Configurator, Junkyard run,
// Quit. Configurator opens the Garage scene (the mech configurator).
// Keyboard: arrows / Tab move, Enter (Submit) activates; mouse: click.
// The Configurator button has the keyboard focus when the menu opens.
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
        public const string Subtitle = "LOOT THE JUNKYARD. BUILD THE MECH. TAKE THE ARENA.";
        public const string PauseHintText = "IN A RUN: ESC OPENS THE PAUSE MENU.";
        public const string HintText = "ARROW KEYS OR TAB: SELECT  ·  ENTER OR CLICK: CHOOSE";

        // Panel size at the 1280 x 720 canvas reference.
        public const float PanelWidth = 470f;
        public const float PanelHeight = 338f;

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

            // Small floating navy panel in the top-left corner; the rest of the screen shows the bay.
            var panelSize = new Vector2(PanelWidth, PanelHeight);
            GameObject panel = SableUi.Panel(root, "MenuPanel", new Vector2(40f, -40f), panelSize,
                SablePalette.UiOrbitalPanel, SablePalette.UiOrbitalCyan);
            SableUi.Frame(panel.transform, "Frame", Vector2.zero, panelSize, SablePalette.UiOrbitalLine, 2f);
            Transform p = panel.transform;

            // Title block: bold title inside cyan corner brackets, then the cyan tagline.
            SableUi.Brackets(p, "TitleBrackets", new Vector2(22f, -12f), new Vector2(426f, 66f),
                SablePalette.UiOrbitalCyan, 14f, 2f);
            titleText = SableUi.Label(p, "Title", Title, 40, TextAnchor.MiddleLeft,
                new Vector2(30f, -22f), new Vector2(410f, 46f), SablePalette.UiOrbitalText, true);
            subtitleText = SableUi.Label(p, "Subtitle", Subtitle, 14, TextAnchor.MiddleLeft,
                new Vector2(30f, -84f), new Vector2(412f, 22f), SablePalette.UiOrbitalCyan, true);
            SableUi.Block(p, "TitleLine", new Vector2(24f, -112f), new Vector2(422f, 1f), SablePalette.UiOrbitalLine);

            // Configurator opens the Garage scene, where the mech is configured.
            garageButton = SableUi.Button(p, "GarageButton", "CONFIGURATOR", new Vector2(24f, -124f), new Vector2(422f, 42f),
                OnGarage, out _, true);
            SableUi.StyleOrbital(garageButton, true);
            junkyardButton = SableUi.Button(p, "JunkyardButton", "JUNKYARD RUN", new Vector2(24f, -172f), new Vector2(422f, 42f),
                OnJunkyard, out _);
            SableUi.StyleOrbital(junkyardButton, false);
            quitButton = SableUi.Button(p, "QuitButton", "QUIT", new Vector2(24f, -220f), new Vector2(422f, 42f),
                OnQuit, out _);
            SableUi.StyleOrbital(quitButton, false);

            SableUi.Block(p, "FooterLine", new Vector2(24f, -280f), new Vector2(422f, 1f), SablePalette.UiOrbitalLine);
            SableUi.Label(p, "PauseHint", PauseHintText, 12, TextAnchor.MiddleLeft,
                new Vector2(24f, -286f), new Vector2(422f, 18f), SablePalette.UiOrbitalTextDim);
            hintText = SableUi.Label(p, "Hint", HintText, 12, TextAnchor.MiddleLeft,
                new Vector2(24f, -303f), new Vector2(422f, 18f), SablePalette.UiOrbitalTextDim);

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

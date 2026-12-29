// Arena HUD built from code at runtime in the SableUi style (T13, T41).
// Shows player HP, rival HP, clock, one heat bar per gun, energy bar, OVERHEAT, result.

using Breachline.UI;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class ArenaHud : MonoBehaviour
    {
        public Text leagueText;
        public Text rivalText;
        public Text playerHpText;
        public Text rivalHpText;
        public Text clockText;
        public Text heatText;
        public Text energyText;
        public Text overheatText;
        public Text resultText;
        public Image playerHpFill;
        public Image rivalHpFill;
        public Image energyFill;

        bool built;

        void Awake()
        {
            BuildUi();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();
            Transform root = SableUi.MakeCanvas(transform, "Arena Canvas").transform;

            GameObject top = SableUi.Panel(root, "TopBar", new Vector2(0f, 0f), new Vector2(1280f, 64f), SablePalette.UiBar);
            leagueText = SableUi.Label(top.transform, "League", "JUNKYARD BOUTS", 18, TextAnchor.MiddleLeft,
                new Vector2(24f, -14f), new Vector2(360f, 36f), SablePalette.SignalAmber, true);
            clockText = SableUi.Label(top.transform, "Clock", "3:00", 30, TextAnchor.MiddleCenter,
                new Vector2(540f, -8f), new Vector2(200f, 48f), SablePalette.UiText, true);
            rivalText = SableUi.Label(top.transform, "RivalName", "", 18, TextAnchor.MiddleRight,
                new Vector2(896f, -14f), new Vector2(360f, 36f), SablePalette.UiText);

            // Player health bar (bottom left) and rival health bar (bottom right).
            GameObject pl = SableUi.Panel(root, "PlayerPanel", new Vector2(24f, -620f), new Vector2(360f, 76f), SablePalette.UiPanel, SablePalette.SignalAmber);
            playerHpText = SableUi.Label(pl.transform, "PlayerHp", "HP 1000 / 1000", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -6f), new Vector2(332f, 26f), SablePalette.UiText);
            playerHpFill = SableUi.Block(pl.transform, "PlayerHpFill", new Vector2(14f, -42f), new Vector2(332f, 18f), SablePalette.SignalAmber);

            GameObject rv = SableUi.Panel(root, "RivalPanel", new Vector2(896f, -620f), new Vector2(360f, 76f), SablePalette.UiPanel, SablePalette.SignalRed);
            rivalHpText = SableUi.Label(rv.transform, "RivalHp", "HP 1000 / 1000", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -6f), new Vector2(332f, 26f), SablePalette.UiText);
            rivalHpFill = SableUi.Block(rv.transform, "RivalHpFill", new Vector2(14f, -42f), new Vector2(332f, 18f), SablePalette.SignalRed);

            // Heat, energy and overheat labels (bottom centre).
            GameObject mid = SableUi.Panel(root, "MidPanel", new Vector2(420f, -640f), new Vector2(440f, 64f), SablePalette.UiBar);
            heatText = SableUi.Label(mid.transform, "Heat", "HEAT L 0  R 0", 16, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(412f, 26f), SablePalette.UiText);
            energyText = SableUi.Label(mid.transform, "Energy", "ENERGY 60 / 60", 16, TextAnchor.MiddleLeft,
                new Vector2(14f, -32f), new Vector2(412f, 26f), SablePalette.UiText);
            overheatText = SableUi.Label(root, "Overheat", "", 26, TextAnchor.MiddleCenter,
                new Vector2(440f, -300f), new Vector2(400f, 44f), SablePalette.SignalRed, true);
            resultText = SableUi.Label(root, "Result", "", 54, TextAnchor.MiddleCenter,
                new Vector2(240f, -260f), new Vector2(800f, 90f), SablePalette.SignalAmber, true);
        }

        public void SetMatch(string leagueName, string rivalName)
        {
            if (!built) BuildUi();
            leagueText.text = (leagueName ?? "").ToUpperInvariant();
            rivalText.text = rivalName ?? "";
        }

        public void SetHealth(double player, double playerMax, double rival, double rivalMax)
        {
            if (!built) BuildUi();
            playerHpText.text = "HP " + Mathf.RoundToInt((float)player) + " / " + Mathf.RoundToInt((float)playerMax);
            rivalHpText.text = "HP " + Mathf.RoundToInt((float)rival) + " / " + Mathf.RoundToInt((float)rivalMax);
            playerHpFill.rectTransform.sizeDelta = new Vector2(332f * Mathf.Clamp01((float)(player / System.Math.Max(1, playerMax))), 18f);
            rivalHpFill.rectTransform.sizeDelta = new Vector2(332f * Mathf.Clamp01((float)(rival / System.Math.Max(1, rivalMax))), 18f);
        }

        public void SetClock(double secondsLeft)
        {
            if (!built) BuildUi();
            int total = Mathf.CeilToInt((float)secondsLeft);
            if (total < 0) total = 0;
            clockText.text = (total / 60) + ":" + (total % 60).ToString("00");
        }

        public void SetHeatAndEnergy(double heatL, bool lockL, double heatR, bool lockR, double energy, double energyMax)
        {
            if (!built) BuildUi();
            heatText.text = "HEAT L " + Mathf.RoundToInt((float)heatL) + (lockL ? " (LOCK)" : "")
                + "  R " + Mathf.RoundToInt((float)heatR) + (lockR ? " (LOCK)" : "");
            energyText.text = "ENERGY " + Mathf.RoundToInt((float)energy) + " / " + Mathf.RoundToInt((float)energyMax);
            heatText.text = heatText.text;
            bool anyLock = lockL || lockR;
            overheatText.text = anyLock ? "OVERHEAT" : "";
        }

        public void SetResult(string text)
        {
            if (!built) BuildUi();
            resultText.text = text ?? "";
        }

        public void ClearResult()
        {
            if (!built) return;
            resultText.text = "";
        }
    }
}

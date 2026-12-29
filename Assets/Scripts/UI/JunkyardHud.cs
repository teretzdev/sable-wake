// Junkyard HUD (planning/Junkyard.md 1.6, 1.9): clock, 60 s warning, bag slots, health, crusher
// status, messages (Bag full), salvage and exit hold bars, and the result panel.
// The uGUI screen is built from code at runtime (SableUi shared style, T41). It starts below the
// top nav bar (SableNav.BarHeight). A mount line shows "Hold E to mount the mech" near the parked
// mech and "PILOT IN MECH" once mounted; the hold bar also shows the mount hold.
// An Objectives panel sits in the upper left at all times: the current goal and the next two
// steps (texts come from the model: GoalText, NextStep1, NextStep2).
// The scene holds the JunkyardHud component.

using System;
using Breachline.Junkyard;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class JunkyardHud : MonoBehaviour
    {
        public const float BarWidth = 500f;
        public const float BarHeight = 30f;

        // UI references (public for the editor self-test).
        public Text clockText;
        public Text warningText;
        public Text bagText;
        public Text hpText;
        public Text crusherText;
        public GameObject objectivesPanel;
        public Text goalText;
        public Text step1Text;
        public Text step2Text;
        public Text messageText;
        public Text mountText;
        public GameObject progressRoot;
        public Image progressFill;
        public Text progressText;
        public GameObject resultPanel;
        public Text resultTitleText;
        public Text resultBodyText;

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

            Transform root = SableUi.MakeCanvas(transform, "Junkyard Canvas").transform;

            // The HUD starts below the top nav bar (SableNav.BarHeight).
            const float top = SableNav.BarHeight;
            // Floating status chip in the top-left corner (clock, bag, health, crusher). Drag to a corner.
            GameObject topBar = SableUi.Panel(root, "TopBar", new Vector2(16f, -(top + 12f)), new Vector2(620f, 30f), SablePalette.UiBarFloating);
            SableUi.Panel(topBar.transform, "Line", new Vector2(0f, -28f), new Vector2(620f, 1f), SablePalette.SignalAmber);
            // Clock needs room for "CLOCK 09:58" in bold 16 px; bag and health follow it without overlap.
            clockText = SableUi.Label(topBar.transform, "Clock", "CLOCK 10:00", 16, TextAnchor.MiddleLeft,
                new Vector2(10f, -2f), new Vector2(126f, 26f), SablePalette.UiText, true);
            bagText = SableUi.Label(topBar.transform, "Bag", "BAG 0/8", 13, TextAnchor.MiddleLeft,
                new Vector2(140f, -4f), new Vector2(70f, 24f), SablePalette.UiText);
            hpText = SableUi.Label(topBar.transform, "Health", "HP 100", 13, TextAnchor.MiddleLeft,
                new Vector2(214f, -4f), new Vector2(64f, 24f), SablePalette.UiText);
            crusherText = SableUi.Label(topBar.transform, "Crusher", "CRUSHER: SECTION 1", 11, TextAnchor.MiddleRight,
                new Vector2(284f, -4f), new Vector2(326f, 24f), SablePalette.SignalAmber, true);
            HudChipDrag.Attach(topBar, top + 12f, false);

            // Objectives panel in the upper left, below the status chip: current goal and next two steps.
            const float objW = 372f;
            const float objH = 142f;
            objectivesPanel = SableUi.Panel(root, "Objectives", new Vector2(16f, -(top + 52f)), new Vector2(objW, objH),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            SableUi.Label(objectivesPanel.transform, "GoalCaption", "GOAL", 11, TextAnchor.MiddleLeft,
                new Vector2(14f, -10f), new Vector2(80f, 16f), SablePalette.SignalAmber, true);
            goalText = SableUi.Label(objectivesPanel.transform, "Goal", "", 16, TextAnchor.UpperLeft,
                new Vector2(14f, -26f), new Vector2(objW - 28f, 40f), SablePalette.UiText, true, true);
            SableUi.Label(objectivesPanel.transform, "NextCaption", "NEXT", 11, TextAnchor.MiddleLeft,
                new Vector2(14f, -70f), new Vector2(80f, 16f), SablePalette.SignalAmber, true);
            step1Text = SableUi.Label(objectivesPanel.transform, "Step1", "", 14, TextAnchor.UpperLeft,
                new Vector2(14f, -86f), new Vector2(objW - 28f, 24f), SablePalette.UiText, false, true);
            step2Text = SableUi.Label(objectivesPanel.transform, "Step2", "", 14, TextAnchor.UpperLeft,
                new Vector2(14f, -110f), new Vector2(objW - 28f, 24f), SablePalette.UiText, false, true);

            // Warning line (gate warning or crusher warning) and message line, below the objectives panel.
            warningText = SableUi.Label(root, "Warning", "", 22, TextAnchor.MiddleLeft,
                new Vector2(24f, -(top + 204f)), new Vector2(760f, 34f), SablePalette.SignalAmber, true);
            messageText = SableUi.Label(root, "Message", "", 20, TextAnchor.MiddleLeft,
                new Vector2(24f, -(top + 238f)), new Vector2(900f, 32f), SablePalette.UiText);
            // Mount line just above the hold bar.
            mountText = SableUi.Label(root, "MountPrompt", "", 20, TextAnchor.MiddleCenter,
                new Vector2(340f, -598f), new Vector2(600f, 30f), SablePalette.SignalAmber, true);

            // Progress bar (salvage hold or exit hold) near the bottom centre.
            progressRoot = SableUi.Panel(root, "Progress", new Vector2(390f, -640f), new Vector2(BarWidth, BarHeight), SablePalette.UiPanel);
            progressFill = SableUi.Block(progressRoot.transform, "Fill", Vector2.zero, new Vector2(0f, BarHeight), SablePalette.UiGood);
            progressText = SableUi.Label(progressRoot.transform, "ProgressText", "", 18, TextAnchor.MiddleCenter, Vector2.zero,
                new Vector2(BarWidth, BarHeight), SablePalette.UiText, true);
            progressRoot.SetActive(false);

            // Result panel (hidden until the run ends).
            resultPanel = SableUi.Panel(root, "ResultPanel", new Vector2(390f, -(top + 190f)), new Vector2(500f, 340f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            resultTitleText = SableUi.Label(resultPanel.transform, "ResultTitle", "", 34, TextAnchor.MiddleLeft,
                new Vector2(24f, -20f), new Vector2(452f, 48f), SablePalette.SignalAmber, true);
            resultBodyText = SableUi.Label(resultPanel.transform, "ResultBody", "", 20, TextAnchor.UpperLeft,
                new Vector2(24f, -84f), new Vector2(452f, 230f), SablePalette.UiText);
            resultPanel.SetActive(false);
        }

        // ----- Refresh from the model -----

        public void Refresh(JunkyardModel model)
        {
            if (!built) return;
            if (model == null) return;

            clockText.text = "CLOCK " + JunkyardModel.ClockText(model.run.SecondsLeft);
            clockText.color = !model.run.Warning ? SablePalette.UiText
                : (model.run.SecondsLeft <= 10.0 ? SablePalette.SignalRed : SablePalette.SignalAmber);

            string warn = "";
            if (model.run.Warning)
            {
                warn = "GATE CLOSES IN " + (int)Math.Ceiling(model.run.SecondsLeft - 1e-9) + " s";
            }
            else if (!model.Ended && CrusherRules.IsWarning(model.run.time))
            {
                int section = CrusherRules.SectionAt(model.run.time);
                warn = "CRUSHER WARNING - SECTION " + section + (CrusherRules.IsSlam(model.run.time) ? " - SLAM" : "");
            }
            warningText.text = warn;
            warningText.color = model.run.Warning && model.run.SecondsLeft <= 10.0 ? SablePalette.SignalRed : SablePalette.SignalAmber;
            if (warningText.gameObject.activeSelf != (warn.Length > 0)) warningText.gameObject.SetActive(warn.Length > 0);

            bagText.text = "BAG " + model.bag.used + "/" + model.bag.capacity;
            hpText.text = "HP " + model.PlayerHealthInt;
            int hp = model.PlayerHealthInt;
            hpText.color = hp <= 30 ? SablePalette.SignalRed : (hp <= 60 ? SablePalette.SignalAmber : SablePalette.UiText);
            crusherText.text = model.Ended && model.run.end == JunkyardEnd.Crusher
                ? "CRUSHER: SLAM"
                : "CRUSHER: SECTION " + CrusherRules.SectionAt(model.run.time);
            crusherText.color = (model.Ended && model.run.end == JunkyardEnd.Crusher)
                || (!model.Ended && CrusherRules.IsSlam(model.run.time)) ? SablePalette.SignalOrange : SablePalette.SignalAmber;
            messageText.text = model.VisibleMessage();

            // Objectives panel: goal and the next two steps, always shown.
            goalText.text = model.GoalText();
            step1Text.text = "1. " + model.NextStep1();
            step2Text.text = "2. " + model.NextStep2();

            // Mount line: prompt by the parked mech, then the mounted state.
            if (model.mounted)
            {
                mountText.text = "PILOT IN MECH";
                mountText.color = SablePalette.UiGood;
            }
            else if (model.NearMech())
            {
                mountText.text = "Hold E to mount the mech";
                mountText.color = SablePalette.SignalAmber;
            }
            else
            {
                mountText.text = "";
            }

            // Hold bar: salvage, exit or mount.
            double frac = 0;
            string label = "";
            Color fill = SablePalette.UiGood;
            if (!model.Ended && model.hold.active)
            {
                frac = model.hold.progress / JunkyardRules.SalvageSeconds;
                label = "SALVAGING " + Percent(frac) + "%";
                fill = SablePalette.UiGood;
            }
            else if (!model.Ended && model.run.exitProgress > 0)
            {
                frac = model.run.exitProgress / JunkyardRules.ExitHoldSeconds;
                label = "LEAVING " + Percent(frac) + "%";
                fill = SablePalette.SignalAmber;
            }
            else if (!model.Ended && !model.mounted && model.mountProgress > 0f)
            {
                frac = model.mountProgress / JunkyardModel.MountHoldSeconds;
                label = "MOUNTING " + Percent(frac) + "%";
                fill = SablePalette.SignalAmber;
            }
            if (progressRoot.activeSelf != (label.Length > 0)) progressRoot.SetActive(label.Length > 0);
            if (label.Length > 0)
            {
                progressFill.rectTransform.sizeDelta = new Vector2(BarWidth * (float)frac, BarHeight);
                progressFill.color = fill;
                progressText.text = label;
            }

            // Result panel.
            bool ended = model.Ended;
            if (resultPanel.activeSelf != ended) resultPanel.SetActive(ended);
            if (ended)
            {
                resultTitleText.text = model.ResultTitle;
                resultTitleText.color = model.run.end == JunkyardEnd.Escaped ? SablePalette.SignalAmber : SablePalette.SignalOrange;
                resultBodyText.text = string.Join("\n", model.SummaryLines().ToArray()) + "\n\nPress Enter for a new run";
            }
        }

        static int Percent(double frac)
        {
            return (int)Math.Round(frac * 100.0);
        }
    }
}

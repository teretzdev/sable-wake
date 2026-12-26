// Junkyard HUD (planning/Junkyard.md 1.6, 1.9): clock, 60 s warning, bag slots, health, crusher
// status, messages (Bag full), salvage and exit hold bars, and the result panel.
// The uGUI screen is built from code at runtime. The scene holds the JunkyardHud component.

using System;
using Breachline.Junkyard;
using Breachline.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class JunkyardHud : MonoBehaviour
    {
        public const float BarWidth = 500f;

        // UI references (public for the editor self-test).
        public Text clockText;
        public Text warningText;
        public Text bagText;
        public Text hpText;
        public Text crusherText;
        public Text messageText;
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

            var canvasGo = new GameObject("Junkyard Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            Transform root = canvasGo.transform;

            // Top bar.
            clockText = MakeText(root, "Clock", "CLOCK 10:00", 28, TextAnchor.MiddleLeft, new Vector2(24f, -14f), new Vector2(280f, 40f));
            bagText = MakeText(root, "Bag", "BAG 0/8", 22, TextAnchor.MiddleLeft, new Vector2(320f, -16f), new Vector2(200f, 36f));
            hpText = MakeText(root, "Health", "HP 100", 22, TextAnchor.MiddleLeft, new Vector2(540f, -16f), new Vector2(180f, 36f));
            crusherText = MakeText(root, "Crusher", "CRUSHER: SECTION 1", 22, TextAnchor.MiddleRight, new Vector2(740f, -16f), new Vector2(516f, 36f));
            crusherText.color = new Color(1f, 0.72f, 0.35f);

            // Warning line (gate warning or crusher warning) and message line.
            warningText = MakeText(root, "Warning", "", 22, TextAnchor.MiddleLeft, new Vector2(24f, -60f), new Vector2(700f, 34f));
            warningText.color = new Color(1f, 0.90f, 0.30f);
            messageText = MakeText(root, "Message", "", 20, TextAnchor.MiddleLeft, new Vector2(24f, -94f), new Vector2(900f, 32f));
            messageText.color = new Color(0.9f, 0.95f, 1f);

            // Progress bar (salvage hold or exit hold) near the bottom centre.
            progressRoot = new GameObject("Progress", typeof(Image));
            MakeRect(progressRoot, root, new Vector2(390f, -640f), new Vector2(BarWidth, 30f));
            progressRoot.GetComponent<Image>().color = new Color(0.10f, 0.13f, 0.17f, 0.90f);
            var fillGo = new GameObject("Fill", typeof(Image));
            progressFill = fillGo.GetComponent<Image>();
            MakeRect(fillGo, progressRoot.transform, Vector2.zero, new Vector2(0f, 30f));
            progressFill.color = new Color(0.25f, 0.75f, 0.35f, 0.95f);
            progressText = MakeText(progressRoot.transform, "ProgressText", "", 18, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(BarWidth, 30f));
            progressRoot.SetActive(false);

            // Result panel (hidden until the run ends).
            resultPanel = new GameObject("ResultPanel", typeof(Image));
            MakeRect(resultPanel, root, new Vector2(390f, -190f), new Vector2(500f, 330f));
            resultPanel.GetComponent<Image>().color = new Color(0.10f, 0.13f, 0.17f, 0.96f);
            resultTitleText = MakeText(resultPanel.transform, "ResultTitle", "", 34, TextAnchor.MiddleLeft, new Vector2(20f, -14f), new Vector2(460f, 46f));
            resultTitleText.color = new Color(0.8f, 0.9f, 1f);
            resultBodyText = MakeText(resultPanel.transform, "ResultBody", "", 20, TextAnchor.UpperLeft, new Vector2(20f, -70f), new Vector2(460f, 240f));
            resultPanel.SetActive(false);
        }

        // ----- Refresh from the model -----

        public void Refresh(JunkyardModel model)
        {
            if (!built) return;
            if (model == null) return;

            clockText.text = "CLOCK " + JunkyardModel.ClockText(model.run.SecondsLeft);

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
            if (warningText.gameObject.activeSelf != (warn.Length > 0)) warningText.gameObject.SetActive(warn.Length > 0);

            bagText.text = "BAG " + model.bag.used + "/" + model.bag.capacity;
            hpText.text = "HP " + model.PlayerHealthInt;
            crusherText.text = model.Ended && model.run.end == JunkyardEnd.Crusher
                ? "CRUSHER: SLAM"
                : "CRUSHER: SECTION " + CrusherRules.SectionAt(model.run.time);
            messageText.text = model.VisibleMessage();

            // Hold bar: salvage or exit.
            double frac = 0;
            string label = "";
            if (!model.Ended && model.hold.active)
            {
                frac = model.hold.progress / JunkyardRules.SalvageSeconds;
                label = "SALVAGING " + Percent(frac) + "%";
            }
            else if (!model.Ended && model.run.exitProgress > 0)
            {
                frac = model.run.exitProgress / JunkyardRules.ExitHoldSeconds;
                label = "LEAVING " + Percent(frac) + "%";
            }
            if (frac < 0) frac = 0;
            if (frac > 1) frac = 1;
            if (progressRoot.activeSelf != (label.Length > 0)) progressRoot.SetActive(label.Length > 0);
            if (label.Length > 0)
            {
                progressFill.rectTransform.sizeDelta = new Vector2(BarWidth * (float)frac, 30f);
                progressText.text = label;
            }

            // Result panel.
            bool ended = model.Ended;
            if (resultPanel.activeSelf != ended) resultPanel.SetActive(ended);
            if (ended)
            {
                resultTitleText.text = model.ResultTitle;
                resultBodyText.text = string.Join("\n", model.SummaryLines().ToArray()) + "\n\nPress Enter for a new run";
            }
        }

        static int Percent(double frac)
        {
            return (int)Math.Round(frac * 100.0);
        }

        // ----- Helpers -----

        static RectTransform MakeRect(GameObject go, Transform parent, Vector2 topLeft, Vector2 size)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeft;
            rt.sizeDelta = size;
            return rt;
        }

        static Text MakeText(Transform parent, string name, string text, int fontSize, TextAnchor align, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            MakeRect(go, parent, pos, size);
            var t = go.AddComponent<Text>();
            t.font = DefaultFont();
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = Color.white;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        static Font DefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI" }, 16);
            return f;
        }
    }
}

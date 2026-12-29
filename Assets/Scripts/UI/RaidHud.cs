// Raid HUD (T21): clock, bag, scrap, speed, alarm banner, prompts, hold bar, briefing, container
// panel, map overlay and result panel. Built from code at runtime in the SableUi shared style.
// The scene holds the RaidHud component (added by RaidMission when missing).

using System;
using System.Collections.Generic;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class RaidHud : MonoBehaviour
    {
        public const float BarWidth = 500f;
        public const float BarHeight = 30f;
        public const int ContainerRows = 8;

        public Text clockText;
        public Text bagText;
        public Text scrapText;
        public Text speedText;
        public Text exfilText;
        public Text bannerText;
        public Text promptText;
        public Text messageText;
        public Text mapText;
        public GameObject progressRoot;
        public Image progressFill;
        public Text progressText;

        public GameObject briefingPanel;
        public Text briefingTitle;
        public Text briefingText;
        public Button continueButton;

        public GameObject containerPanel;
        public Text containerTitle;
        public RectTransform containerList;
        public Text containerScrapText;
        public Button containerTakeScrapButton;
        public Button containerCloseButton;

        public GameObject mapPanel;
        public GameObject resultPanel;
        public Text resultTitleText;
        public Text resultBodyText;
        public Button backButton;

        bool built;
        float bannerTimer;
        float messageTimer;

        void Awake()
        {
            BuildUi();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();

            Transform root = SableUi.MakeCanvas(transform, "Raid Canvas").transform;
            const float top = SableNav.BarHeight;

            // Top bar: clock, bag, scrap, speed and exfil status.
            // Floating status chip row in the top-left corner (no full-width bar).
            GameObject topBar = SableUi.Panel(root, "TopBar", new Vector2(16f, -(top + 12f)), new Vector2(560f, 30f), SablePalette.UiBarFloating);
            HudChipDrag.Attach(topBar, top + 12f, true);
            SableUi.Panel(topBar.transform, "Line", new Vector2(0f, -28f), new Vector2(560f, 1f), SablePalette.SignalAmber);
            clockText = SableUi.Label(topBar.transform, "Clock", "CLOCK 18:00", 16, TextAnchor.MiddleLeft,
                new Vector2(10f, -2f), new Vector2(92f, 26f), SablePalette.UiText, true);
            bagText = SableUi.Label(topBar.transform, "Bag", "BAG 0/8", 14, TextAnchor.MiddleLeft,
                new Vector2(110f, -4f), new Vector2(74f, 24f), SablePalette.UiText);
            scrapText = SableUi.Label(topBar.transform, "Scrap", "SCRAP 0", 14, TextAnchor.MiddleLeft,
                new Vector2(188f, -4f), new Vector2(86f, 24f), SablePalette.UiText);
            speedText = SableUi.Label(topBar.transform, "Speed", "SPEED 5.0 m/s", 14, TextAnchor.MiddleLeft,
                new Vector2(278f, -4f), new Vector2(110f, 24f), SablePalette.UiText);
            exfilText = SableUi.Label(topBar.transform, "Exfil", "EXFIL", 12, TextAnchor.MiddleRight,
                new Vector2(392f, -4f), new Vector2(158f, 24f), SablePalette.SignalAmber, true);

            // Alarm banner (top centre, shown for 4 s) and message line.
            bannerText = SableUi.Label(root, "Banner", "", 18, TextAnchor.MiddleCenter,
                new Vector2(240f, -(top + 52f)), new Vector2(800f, 30f), SablePalette.SignalOrange, true);
            messageText = SableUi.Label(root, "Message", "", 13, TextAnchor.MiddleLeft,
                new Vector2(16f, -(top + 86f)), new Vector2(520f, 22f), SablePalette.UiText);
            promptText = SableUi.Label(root, "Prompt", "", 15, TextAnchor.MiddleCenter,
                new Vector2(320f, -600f), new Vector2(640f, 24f), SablePalette.SignalAmber, true);

            // Hold bar near the bottom centre.
            progressRoot = SableUi.Panel(root, "Progress", new Vector2(560f, -640f), new Vector2(BarWidth, BarHeight), SablePalette.UiPanelFloating);
            progressFill = SableUi.Block(progressRoot.transform, "Fill", Vector2.zero, new Vector2(0f, BarHeight), SablePalette.UiGood);
            progressText = SableUi.Label(progressRoot.transform, "ProgressText", "", 13, TextAnchor.MiddleCenter, Vector2.zero,
                new Vector2(BarWidth, BarHeight), SablePalette.UiText, true);
            progressRoot.SetActive(false);

            // Small floating briefing panel (lists room types only, clock waits at 18:00).
            briefingPanel = SableUi.Panel(root, "BriefingPanel", new Vector2(540f, -110f), new Vector2(360f, 250f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            briefingTitle = SableUi.Label(briefingPanel.transform, "BriefingTitle", "RAID BRIEFING // MECHA DEPOT", 15, TextAnchor.MiddleLeft,
                new Vector2(16f, -12f), new Vector2(328f, 24f), SablePalette.UiText, true);
            briefingText = SableUi.Label(briefingPanel.transform, "BriefingText", "", 12, TextAnchor.UpperLeft,
                new Vector2(16f, -42f), new Vector2(328f, 140f), SablePalette.UiText, false, true);
            continueButton = SableUi.Button(briefingPanel.transform, "Continue", "Continue", new Vector2(16f, -204f),
                new Vector2(328f, 30f), null, out _, true);

            // Small floating container panel (loot list, scrap, close).
            containerPanel = SableUi.Panel(root, "ContainerPanel", new Vector2(540f, -130f), new Vector2(360f, 250f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            containerTitle = SableUi.Label(containerPanel.transform, "ContainerTitle", "CONTAINER", 15, TextAnchor.MiddleLeft,
                new Vector2(16f, -10f), new Vector2(328f, 22f), SablePalette.UiText, true);
            containerList = SableUi.Rect("ContainerList", containerPanel.transform, new Vector2(16f, -38f), new Vector2(328f, 150f));
            containerScrapText = SableUi.Label(containerPanel.transform, "ContainerScrap", "", 12, TextAnchor.MiddleLeft,
                new Vector2(16f, -206f), new Vector2(90f, 24f), SablePalette.UiText);
            containerTakeScrapButton = SableUi.Button(containerPanel.transform, "TakeScrap", "Take scrap", new Vector2(110f, -206f),
                new Vector2(104f, 26f), null, out _);
            containerCloseButton = SableUi.Button(containerPanel.transform, "Close", "Close", new Vector2(222f, -206f),
                new Vector2(122f, 26f), null, out _);
            containerPanel.SetActive(false);

            // Map overlay (M).
            mapPanel = SableUi.Panel(root, "MapPanel", new Vector2(920f, -(top + 70f)), new Vector2(340f, 420f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            SableUi.Label(mapPanel.transform, "MapTitle", "MAP // MECHA DEPOT", 20, TextAnchor.MiddleLeft,
                new Vector2(16f, -12f), new Vector2(308f, 32f), SablePalette.UiText, true);
            mapText = SableUi.Label(mapPanel.transform, "MapText", "", 17, TextAnchor.UpperLeft,
                new Vector2(16f, -52f), new Vector2(308f, 352f), SablePalette.UiText, false, true);
            mapPanel.SetActive(false);

            // Result panel (exfil saved or haul lost).
            resultPanel = SableUi.Panel(root, "ResultPanel", new Vector2(390f, -160f), new Vector2(500f, 360f),
                SablePalette.UiPanelFloating, SablePalette.SignalAmber);
            resultTitleText = SableUi.Label(resultPanel.transform, "ResultTitle", "", 34, TextAnchor.MiddleLeft,
                new Vector2(24f, -20f), new Vector2(452f, 48f), SablePalette.SignalAmber, true);
            resultBodyText = SableUi.Label(resultPanel.transform, "ResultBody", "", 19, TextAnchor.UpperLeft,
                new Vector2(24f, -84f), new Vector2(452f, 220f), SablePalette.UiText, false, true);
            backButton = SableUi.Button(resultPanel.transform, "Back", "Back to garage", new Vector2(24f, -298f),
                new Vector2(452f, 44f), null, out _, true);
            resultPanel.SetActive(false);
        }

        void Update()
        {
            if (bannerTimer > 0f)
            {
                bannerTimer -= Time.deltaTime;
                if (bannerTimer <= 0f && bannerText != null) bannerText.text = "";
            }
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f && messageText != null) messageText.text = "";
            }
        }

        public static string ClockLabel(double seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt((float)seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }

        public void SetClock(double secondsLeft)
        {
            if (clockText != null) clockText.text = "CLOCK " + ClockLabel(secondsLeft);
        }

        public void SetBag(int used, int capacity)
        {
            if (bagText != null) bagText.text = "BAG " + used + "/" + capacity;
        }

        public void SetScrap(int scrap)
        {
            if (scrapText != null) scrapText.text = "SCRAP " + scrap;
        }

        public void SetSpeed(double metersPerSecond)
        {
            if (speedText != null) speedText.text = "SPEED " + metersPerSecond.ToString("0.0") + " m/s";
        }

        public void SetExfilStatus(string text)
        {
            if (exfilText != null) exfilText.text = text ?? "";
        }

        public void ShowBanner(string text, float seconds = 4f)
        {
            if (bannerText != null) bannerText.text = text ?? "";
            bannerTimer = seconds;
        }

        public void SetPrompt(string text)
        {
            if (promptText != null) promptText.text = text ?? "";
        }

        public void SetMessage(string text, float seconds = 4f)
        {
            if (messageText != null) messageText.text = text ?? "";
            messageTimer = seconds;
        }

        public void SetHold(double fraction, string label)
        {
            if (progressRoot == null) return;
            if (fraction <= 0.0)
            {
                progressRoot.SetActive(false);
                return;
            }
            progressRoot.SetActive(true);
            float f = Mathf.Clamp01((float)fraction);
            if (progressFill != null) progressFill.rectTransform.sizeDelta = new Vector2(BarWidth * f, BarHeight);
            if (progressText != null) progressText.text = label ?? "";
        }

        public void SetBriefingTitle(string mapName)
        {
            if (briefingTitle != null) briefingTitle.text = "RAID BRIEFING // " + (mapName ?? "MECHA DEPOT").ToUpperInvariant();
        }

        public void ShowBriefing(string text, UnityEngine.Events.UnityAction onContinue)
        {
            if (briefingPanel == null) return;
            briefingText.text = text ?? "";
            if (continueButton != null)
            {
                continueButton.onClick.RemoveAllListeners();
                if (onContinue != null) continueButton.onClick.AddListener(onContinue);
            }
            briefingPanel.SetActive(true);
        }

        public void HideBriefing()
        {
            if (briefingPanel != null) briefingPanel.SetActive(false);
        }

        public void ShowContainer(string title, List<string> labels, int scrap, Action<int> onTake,
            UnityEngine.Events.UnityAction onTakeScrap, UnityEngine.Events.UnityAction onClose)
        {
            if (containerPanel == null) return;
            containerTitle.text = title ?? "CONTAINER";
            if (containerList != null)
            {
                for (int i = containerList.childCount - 1; i >= 0; i--)
                    Destroy(containerList.GetChild(i).gameObject);
                if (labels != null)
                {
                    for (int i = 0; i < labels.Count && i < ContainerRows; i++)
                    {
                        int index = i;
                        Button b = SableUi.Button(containerList, "Take" + i, labels[i] + "  (take)",
                            new Vector2(0f, -i * 34f), new Vector2(512f, 30f), () => { if (onTake != null) onTake(index); }, out _);
                        b.GetComponentInChildren<Text>().fontSize = 16;
                    }
                    if (labels.Count > ContainerRows)
                    {
                        SableUi.Label(containerList, "More", "+" + (labels.Count - ContainerRows) + " more", 16,
                            TextAnchor.MiddleLeft, new Vector2(0f, -ContainerRows * 34f), new Vector2(512f, 26f), SablePalette.UiTextDim);
                    }
                }
            }
            if (containerScrapText != null) containerScrapText.text = "Scrap " + scrap;
            if (containerTakeScrapButton != null)
            {
                containerTakeScrapButton.interactable = scrap > 0;
                containerTakeScrapButton.onClick.RemoveAllListeners();
                if (onTakeScrap != null) containerTakeScrapButton.onClick.AddListener(onTakeScrap);
            }
            if (containerCloseButton != null)
            {
                containerCloseButton.onClick.RemoveAllListeners();
                if (onClose != null) containerCloseButton.onClick.AddListener(onClose);
            }
            containerPanel.SetActive(true);
        }

        public void HideContainer()
        {
            if (containerPanel != null) containerPanel.SetActive(false);
        }

        public void SetMap(bool visible, string text)
        {
            if (mapPanel == null) return;
            if (visible && mapText != null) mapText.text = text ?? "";
            mapPanel.SetActive(visible);
        }

        public void ShowResult(string title, string body, UnityEngine.Events.UnityAction onBack)
        {
            if (resultPanel == null) return;
            resultTitleText.text = title ?? "";
            resultBodyText.text = body ?? "";
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                if (onBack != null) backButton.onClick.AddListener(onBack);
            }
            resultPanel.SetActive(true);
        }
    }
}

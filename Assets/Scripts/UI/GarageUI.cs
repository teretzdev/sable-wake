// Garage screen (planning/Garage.md). The whole uGUI screen is built from code at runtime.
// Scene objects: a GarageUI component and a BoxMechView reference (set by GarageSceneBuilder).

using System.Collections.Generic;
using Breachline.Garage;
using Breachline.Rules;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class GarageUI : MonoBehaviour
    {
        // Phase A test keys (Garage.md 1.11). T14 removes them at the end of Phase A.
        public const bool PhaseATestKeys = true;

        public GarageModel model;
        public BoxMechView mechView;

        // UI references (public for the editor self-test).
        public Text ratingText;
        public Text scrapText;
        public Text fuelText;
        public Text kitsText;
        public Text messageText;
        public Text benchMessageText;
        public Text benchPanelText;
        public Text stashEmptyText;
        public Button junkyardButton;
        public Button newGameButton;
        public Button benchButton;
        public Button repairButton;
        public GameObject benchPanel;
        public Button[] leagueButtons;
        public Text[] leagueTexts;
        public Button[] benchSlotButtons;
        public Text[] benchSlotTexts;
        public RectTransform stashList;
        public readonly List<Button> stashEquipButtons = new List<Button>();

        bool built;

        void Awake()
        {
            if (model == null) model = new GarageModel();
            if (mechView == null) mechView = Object.FindFirstObjectByType<BoxMechView>();
            BuildUi();
            Refresh();
        }

        void Update()
        {
            if (!PhaseATestKeys) return;
            if (Input.GetKeyDown(KeyCode.F1)) AddTestUncommonPart();
            else if (Input.GetKeyDown(KeyCode.F2)) AddTestScrap();
            else if (Input.GetKeyDown(KeyCode.F3)) AddTestFuel();
        }

        // ----- Build the screen from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;
            if (model == null) model = new GarageModel();
            EnsureEventSystem();

            var canvasGo = new GameObject("Garage Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            Transform root = canvasGo.transform;

            // Top bar.
            ratingText = MakeText(root, "Rating", "RATING 12", 26, TextAnchor.MiddleLeft, new Vector2(24f, -18f), new Vector2(240f, 40f));
            scrapText = MakeText(root, "Scrap", "SCRAP 0", 22, TextAnchor.MiddleLeft, new Vector2(270f, -18f), new Vector2(190f, 40f));
            fuelText = MakeText(root, "Fuel", "FUEL 2", 22, TextAnchor.MiddleLeft, new Vector2(470f, -18f), new Vector2(190f, 40f));
            kitsText = MakeText(root, "Kits", "KITS 0", 22, TextAnchor.MiddleLeft, new Vector2(670f, -18f), new Vector2(190f, 40f));

            // Left column: run and league buttons, bench, repair, New Game.
            junkyardButton = MakeButton(root, "JunkyardRun", "Junkyard run", new Vector2(24f, -80f), new Vector2(300f, 44f), OnJunkyardRun);

            leagueButtons = new Button[ArenaRules.Leagues.Length];
            leagueTexts = new Text[ArenaRules.Leagues.Length];
            for (int i = 0; i < leagueButtons.Length; i++)
            {
                int index = i;
                leagueButtons[i] = MakeButton(root, "League" + i, ArenaRules.Leagues[i].name,
                    new Vector2(24f, -132f - i * 52f), new Vector2(300f, 44f), () => OnLeague(index), out leagueTexts[i]);
            }

            benchButton = MakeButton(root, "PartBench", "Part bench (200 scrap)", new Vector2(24f, -340f), new Vector2(300f, 44f), OnBench);
            benchMessageText = MakeText(root, "BenchMessage", "", 18, TextAnchor.MiddleLeft, new Vector2(28f, -386f), new Vector2(296f, 28f));
            benchMessageText.color = new Color(1f, 0.85f, 0.4f);

            repairButton = MakeButton(root, "Repair", "Repair", new Vector2(24f, -420f), new Vector2(300f, 44f), OnRepair);
            repairButton.gameObject.SetActive(false);

            newGameButton = MakeButton(root, "NewGame", "New Game", new Vector2(24f, -472f), new Vector2(300f, 44f), OnNewGame);

            // Right column: stash.
            Text stashTitle = MakeText(root, "StashTitle", "STASH", 22, TextAnchor.MiddleLeft, new Vector2(950f, -78f), new Vector2(306f, 32f));
            stashTitle.color = new Color(0.8f, 0.9f, 1f);
            stashEmptyText = MakeText(root, "StashEmpty", "No spare parts", 18, TextAnchor.MiddleLeft, new Vector2(950f, -118f), new Vector2(306f, 30f));
            stashEmptyText.color = new Color(0.7f, 0.7f, 0.7f);
            var stashGo = new GameObject("StashList");
            stashList = MakeRect(stashGo, root, new Vector2(950f, -116f), new Vector2(306f, 360f));

            // Bench panel (hidden until the Part bench button is pressed).
            var panelGo = new GameObject("BenchPanel", typeof(Image));
            benchPanel = panelGo;
            MakeRect(panelGo, root, new Vector2(360f, -110f), new Vector2(520f, 380f));
            panelGo.GetComponent<Image>().color = new Color(0.10f, 0.13f, 0.17f, 0.96f);
            benchPanelText = MakeText(panelGo.transform, "BenchTitle", "PART BENCH", 24, TextAnchor.MiddleLeft, new Vector2(18f, -12f), new Vector2(320f, 34f));
            benchPanelText.color = new Color(0.8f, 0.9f, 1f);
            Text benchPanelStatus = MakeText(panelGo.transform, "BenchStatus", "", 18, TextAnchor.MiddleLeft, new Vector2(18f, -46f), new Vector2(484f, 26f));
            benchPanelStatus.color = new Color(1f, 0.85f, 0.4f);
            benchPanelStatus.name = "BenchStatusText";
            benchSlotButtons = new Button[GarageModel.BenchSlots.Length];
            benchSlotTexts = new Text[GarageModel.BenchSlots.Length];
            for (int i = 0; i < benchSlotButtons.Length; i++)
            {
                int index = i;
                benchSlotButtons[i] = MakeButton(panelGo.transform, "BenchSlot" + i, GarageModel.BenchSlotLabel(GarageModel.BenchSlots[i]),
                    new Vector2(18f, -84f - i * 46f), new Vector2(484f, 40f), () => OnBenchSlot(index), out benchSlotTexts[i]);
            }
            benchPanel.SetActive(false);

            // Bottom message line.
            messageText = MakeText(root, "Message", "", 18, TextAnchor.MiddleLeft, new Vector2(24f, -660f), new Vector2(1000f, 36f));
            messageText.color = new Color(0.9f, 0.95f, 1f);
        }

        // ----- Refresh from the model -----

        public void Refresh()
        {
            if (!built) return;
            if (model == null) model = new GarageModel();

            ratingText.text = "RATING " + model.Rating;
            scrapText.text = "SCRAP " + model.Scrap;
            fuelText.text = "FUEL " + model.FuelCells;
            kitsText.text = "KITS " + model.RepairKits;

            List<LeagueButton> leagues = model.LeagueButtons();
            for (int i = 0; i < leagueButtons.Length && i < leagues.Count; i++)
            {
                leagueButtons[i].interactable = leagues[i].enabled;
                leagueTexts[i].text = leagues[i].label;
            }

            benchButton.interactable = model.BenchEnabled;
            benchMessageText.text = model.BenchMessage;

            repairButton.gameObject.SetActive(model.ShowRepair);
            if (model.ShowRepair)
                repairButton.GetComponentInChildren<Text>().text = model.RepairLabel;

            Transform benchStatus = benchPanel.transform.Find("BenchStatusText");
            if (benchStatus != null) benchStatus.GetComponent<Text>().text = model.BenchMessage;
            for (int i = 0; i < benchSlotButtons.Length; i++)
            {
                benchSlotButtons[i].interactable = model.BenchEnabled;
                benchSlotTexts[i].text = GarageModel.BenchSlotLabel(GarageModel.BenchSlots[i]) + " (" + GarageRules.BenchUncommonCost + " scrap)";
            }

            RebuildStash();

            if (mechView != null) mechView.Build(model.Mech);
        }

        void RebuildStash()
        {
            for (int i = stashList.childCount - 1; i >= 0; i--)
            {
                GameObject child = stashList.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
            stashEquipButtons.Clear();

            List<StashEntry> entries = model.StashEntries();
            stashEmptyText.gameObject.SetActive(entries.Count == 0);
            for (int i = 0; i < entries.Count; i++)
            {
                StashEntry entry = entries[i];
                var row = new GameObject("StashRow" + i, typeof(RectTransform));
                MakeRect(row, stashList, new Vector2(0f, -i * 38f), new Vector2(306f, 34f));
                MakeText(row.transform, "Label", entry.label, 17, TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(196f, 34f));
                string partId = entry.partId;
                Button b = MakeButton(row.transform, "Equip", "Equip", new Vector2(202f, -2f), new Vector2(96f, 30f), () => OnEquip(partId), out _);
                stashEquipButtons.Add(b);
            }
        }

        // ----- Button actions -----

        public void OnJunkyardRun()
        {
            messageText.text = "Junkyard run is not built yet (T12).";
        }

        public void OnLeague(int index)
        {
            model.TryEnterLeague(index, false, out string msg);
            messageText.text = msg;
            Refresh();
        }

        public void OnBench()
        {
            benchPanel.SetActive(!benchPanel.activeSelf);
            Refresh();
        }

        public void OnBenchSlot(int index)
        {
            PartSlot slot = GarageModel.BenchSlots[index];
            if (model.TryCraftUncommon(slot))
                messageText.text = "Crafted " + GarageModel.BenchSlotLabel(slot) + " (Uncommon)";
            else
                messageText.text = model.BenchMessage;
            Refresh();
        }

        public void OnRepair()
        {
            if (model.TryRepair())
            {
                messageText.text = "Mech repaired";
            }
            else
            {
                messageText.text = model.RepairKits > 0 ? "Cannot repair" : "Need " + model.RepairCost + " scrap";
            }
            Refresh();
        }

        public void OnEquip(string partId)
        {
            messageText.text = model.TryEquip(partId) ? "Equipped " + partId : "Cannot equip that part";
            Refresh();
        }

        public void OnNewGame()
        {
            model.NewGame();
            benchPanel.SetActive(false);
            messageText.text = "New game";
            Refresh();
        }

        // ----- Phase A test keys (Garage.md 1.11) -----

        public PartDef AddTestUncommonPart()
        {
            PartDef part = model.AddTestUncommonPart();
            messageText.text = "F1: added " + GarageModel.PartLabel(part);
            Refresh();
            return part;
        }

        public void AddTestScrap()
        {
            model.AddScrap(100);
            messageText.text = "F2: +100 scrap";
            Refresh();
        }

        public void AddTestFuel()
        {
            model.AddFuel(1);
            messageText.text = "F3: +1 fuel cell";
            Refresh();
        }

        // ----- Helpers -----

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetParent(null, false);
        }

        static Font DefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI" }, 16);
            return f;
        }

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

        static Button MakeButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            return MakeButton(parent, name, label, pos, size, onClick, out _);
        }

        static Button MakeButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick, out Text text)
        {
            var go = new GameObject(name);
            MakeRect(go, parent, pos, size);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.18f, 0.22f, 0.28f, 0.95f);
            var b = go.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            text = MakeText(go.transform, "Label", label, 20, TextAnchor.MiddleCenter, Vector2.zero, size);
            RectTransform trt = text.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            return b;
        }
    }
}

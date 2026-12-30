// Blueprint crafting screen (T30): unlocked blueprints, craft cost, disabled reasons.
// Source: planning/Blueprints.md, design doc section 7.3 and Step 13.
// Costs: Uncommon 200 scrap (no blueprint), Rare 250 scrap + blueprint, Epic 500 scrap + blueprint.
// A blueprint unlocks only on exfil (GarageRules.ApplyRaidExfil calls BlueprintRules.Unlock),
// so a blueprint carried in a raid cannot be crafted until the raid ends.

using System;
using System.Collections.Generic;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class CraftEntry
    {
        public string blueprintId;
        public string label;
        public PartSlot slot;
        public PartTier tier;
        public int cost;
        public CraftBlock block;
        public string reason;
    }

    public class CraftUI : MonoBehaviour
    {
        public const string NeedBlueprintMessage = "Need blueprint";
        public SaveData state;
        public Action onChanged; // called after a craft (the Garage saves and refreshes)
        public Action onClose;   // called after the screen closes (the Garage takes the focus back)

        public Text titleText;
        public Text scrapText;
        public Text messageText;
        public Text emptyText;
        public RectTransform listRoot;
        public Button closeButton;
        public SableMenu menu;
        public readonly List<CraftRow> rows = new List<CraftRow>();

        public class CraftRow
        {
            public CraftEntry entry;
            public GameObject root;
            public Button button;
            public Text label;
        }

        bool built;

        void Awake()
        {
            if (state == null) state = SaveRules.NewGame();
            BuildUi();
            Refresh();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();
            Transform root = SableUi.MakeCanvas(transform, "Craft Canvas").transform;

            // Full-screen dim; it also takes the clicks so the Garage buttons behind the screen cannot be pressed.
            Color dim = SablePalette.UiPanel;
            dim.a = 0.62f;
            GameObject backdrop = SableUi.Panel(root, "Dim", Vector2.zero, SableUi.RefResolution, dim);
            backdrop.GetComponent<Image>().raycastTarget = true;

            GameObject top = SableUi.Panel(root, "TopBar", new Vector2(0f, -SableNav.BarHeight), new Vector2(1280f, 56f), SablePalette.UiBar);
            SableUi.Panel(top.transform, "Line", new Vector2(0f, -54f), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            titleText = SableUi.Label(top.transform, "Title", "PART BENCH // BLUEPRINTS", 26, TextAnchor.MiddleLeft,
                new Vector2(24f, -6f), new Vector2(520f, 42f), SablePalette.SignalAmber, true);
            scrapText = SableUi.Label(top.transform, "Scrap", "SCRAP 0", 22, TextAnchor.MiddleRight,
                new Vector2(900f, -8f), new Vector2(356f, 38f), SablePalette.UiText);

            GameObject panel = SableUi.Panel(root, "CraftPanel", new Vector2(180f, -78f - SableNav.BarHeight), new Vector2(920f, 520f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            listRoot = SableUi.Rect("List", panel.transform, new Vector2(20f, -66f), new Vector2(880f, 380f));
            emptyText = SableUi.Label(listRoot, "Empty", "No unlocked blueprints. Find one in a vault or an office safe, then exfil.", 18, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(860f, 32f), SablePalette.UiTextDim);
            emptyText.gameObject.SetActive(false);
            SableUi.Label(panel.transform, "ListTitle", "CRAFTABLE PARTS (RARE / EPIC NEED THE BLUEPRINT)", 18, TextAnchor.MiddleLeft,
                new Vector2(20f, -16f), new Vector2(880f, 30f), SablePalette.UiTextDim, true);

            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -640f), new Vector2(1248f, 44f), SablePalette.UiBar);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(920f, 36f), SablePalette.UiText);
            closeButton = SableUi.Button(bottom.transform, "Close", "Close", new Vector2(1010f, -3f), new Vector2(220f, 38f),
                Close, out _);

            // The keyboard list is filled by Refresh, once the rows are known.
            menu = SableMenu.Wire(gameObject, new Button[0], null);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            if (onClose != null) onClose();
        }

        // ----- Blueprint bag item (picked in a raid, unlocks on exfil) -----

        /// <summary>Pick up a blueprint into the bag. It fills 1 slot and unlocks only on exfil.</summary>
        public static bool PickUpBlueprint(Haul haul, string blueprintId, Bag bag)
        {
            if (haul == null || !BlueprintRules.TryParse(blueprintId, out _)) return false;
            if (bag == null || !bag.HasRoom(1)) return false;
            if (haul.blueprints == null) haul.blueprints = new List<string>();
            if (haul.blueprints.Contains(blueprintId)) return false;
            bag.Add(1);
            haul.blueprints.Add(blueprintId);
            return true;
        }

        public static string BlockMessage(CraftBlock block, PartTier tier)
        {
            switch (block)
            {
                case CraftBlock.NeedBlueprint: return NeedBlueprintMessage;
                case CraftBlock.NeedScrap: return GarageRules.NeedScrapMessage(tier);
                case CraftBlock.InvalidPart: return "Invalid part";
                default: return "";
            }
        }

        /// <summary>Target slot for a non-weapon blueprint kind, or the first weapon slot for a weapon kind.</summary>
        public static PartSlot TargetSlot(BlueprintDef bp, bool rightWeapon = false)
        {
            if (bp == null) return PartSlot.Chassis;
            if (WeaponCatalog.TryParseKey(bp.kind, out _)) return rightWeapon ? PartSlot.WeaponR : PartSlot.WeaponL;
            switch (bp.kind)
            {
                case "chassis": return PartSlot.Chassis;
                case "core": return PartSlot.Core;
                case "legs": return PartSlot.Legs;
                default: return PartSlot.Arms;
            }
        }

        /// <summary>One row per unlocked blueprint, plus one row per weapon slot for weapon blueprints.</summary>
        public static List<CraftEntry> BuildEntries(SaveData state)
        {
            var entries = new List<CraftEntry>();
            if (state == null || state.stash == null || state.stash.blueprints == null) return entries;
            for (int i = 0; i < state.stash.blueprints.Count; i++)
            {
                if (!BlueprintRules.TryParse(state.stash.blueprints[i], out BlueprintDef bp)) continue;
                bool weapon = WeaponCatalog.TryParseKey(bp.kind, out _);
                if (weapon)
                {
                    entries.Add(MakeEntry(state, bp, PartSlot.WeaponL));
                    entries.Add(MakeEntry(state, bp, PartSlot.WeaponR));
                }
                else
                {
                    entries.Add(MakeEntry(state, bp, TargetSlot(bp)));
                }
            }
            return entries;
        }

        static CraftEntry MakeEntry(SaveData state, BlueprintDef bp, PartSlot slot)
        {
            int cost = GarageRules.BenchCost(bp.tier);
            CraftBlock block = GarageRules.CanCraftBlueprint(state, bp, slot);
            string suffix = PartRules.IsWeaponSlot(slot) ? (slot == PartSlot.WeaponL ? "  (Weapon L)" : "  (Weapon R)") : "";
            return new CraftEntry
            {
                blueprintId = bp.Id,
                label = bp.Name + suffix,
                slot = slot,
                tier = bp.tier,
                cost = cost,
                block = block,
                reason = BlockMessage(block, bp.tier),
            };
        }

        // ----- Screen refresh and craft -----

        public void Refresh()
        {
            if (!built) return;
            if (state == null) state = SaveRules.NewGame();
            scrapText.text = "SCRAP " + state.scrap;

            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i] == null || rows[i].root == null) continue;
                if (Application.isPlaying) Destroy(rows[i].root);
                else DestroyImmediate(rows[i].root);
            }
            rows.Clear();

            List<CraftEntry> entries = BuildEntries(state);
            emptyText.gameObject.SetActive(entries.Count == 0);
            for (int i = 0; i < entries.Count && i < 8; i++)
            {
                CraftEntry entry = entries[i];
                var row = new CraftRow { entry = entry };
                row.root = SableUi.Panel(listRoot, "Row" + i, new Vector2(0f, -i * 46f), new Vector2(880f, 42f), SablePalette.UiBar);
                bool ok = entry.block == CraftBlock.None;
                string status = ok ? "Craft (" + entry.cost + " scrap)" : entry.reason;
                row.label = SableUi.Label(row.root.transform, "Label", entry.label + " — " + status, 18, TextAnchor.MiddleLeft,
                    new Vector2(12f, -4f), new Vector2(680f, 34f), ok ? SablePalette.UiText : SablePalette.UiTextDim);
                row.button = SableUi.Button(row.root.transform, "Craft", "CRAFT", new Vector2(700f, -3f), new Vector2(168f, 36f),
                    () => Craft(entry.blueprintId, entry.slot), out Text craftText, true);
                row.button.interactable = ok;
                craftText.color = ok ? SablePalette.UiText : SablePalette.UiTextDim;
                rows.Add(row);
            }

            // Keyboard list: the rows that can be crafted now, then Close.
            var list = new List<Button>();
            for (int i = 0; i < rows.Count; i++) if (rows[i].button.interactable) list.Add(rows[i].button);
            list.Add(closeButton);
            if (menu != null) menu.SetButtons(list.ToArray(), true);
        }

        /// <summary>Craft the blueprint part for the slot. Sets the message text and refreshes.</summary>
        public bool Craft(string blueprintId, PartSlot slot)
        {
            if (!BlueprintRules.TryParse(blueprintId, out BlueprintDef bp))
            {
                messageText.text = "Invalid part";
                return false;
            }
            CraftBlock block = GarageRules.CanCraftBlueprint(state, bp, slot);
            if (block != CraftBlock.None)
            {
                messageText.text = BlockMessage(block, bp.tier);
                Refresh();
                return false;
            }
            GarageRules.TryCraftBlueprint(state, bp, slot);
            messageText.text = "Crafted " + bp.Name + (PartRules.IsWeaponSlot(slot) ? (slot == PartSlot.WeaponL ? " (Weapon L)" : " (Weapon R)") : "");
            Refresh();
            if (onChanged != null) onChanged();
            return true;
        }

        /// <summary>Craft an Uncommon part for 200 scrap (no blueprint needed).</summary>
        public bool CraftUncommon(PartSlot slot)
        {
            WeaponFamily family = slot == PartSlot.WeaponR ? WeaponFamily.ScatterCannon : WeaponFamily.MachineGun;
            CraftBlock block = GarageRules.CanCraftUncommon(state);
            if (block != CraftBlock.None)
            {
                messageText.text = BlockMessage(block, PartTier.Uncommon);
                Refresh();
                return false;
            }
            GarageRules.TryCraftUncommon(state, slot, family);
            messageText.text = "Crafted Uncommon " + PartRules.SlotKey(slot);
            Refresh();
            if (onChanged != null) onChanged();
            return true;
        }
    }
}

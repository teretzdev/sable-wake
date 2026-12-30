// Loadout screen (T32): weapon, attachment, armor, rig, up to 2 cards and a bring list.
// Source: planning/Mechanics_and_Parts.md, planning/Garage.md, design doc section 7.1.
// Owned items live in save.stash.gear (personal weapons and gear keys) and save.stash.cards.
// The loadout text is stored in save.stash.loadout (Loadout.ToSaveString).

using System;
using System.Collections.Generic;
using Breachline.Data;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class LoadoutUI : MonoBehaviour
    {
        public SaveData state;
        public LoadoutModel model;
        public Action onSaved;
        public Action onClose; // called after the screen closes (the Garage takes the focus back)

        public Text statusText;
        public Text messageText;
        public Button closeButton;
        public SableMenu menu;
        public Button[] weaponButtons = new Button[0];
        public Text[] weaponTexts = new Text[0];
        public Button[] attachmentButtons = new Button[0];
        public Text[] attachmentTexts = new Text[0];
        public Button[] armorButtons = new Button[0];
        public Text[] armorTexts = new Text[0];
        public Button[] rigButtons = new Button[0];
        public Text[] rigTexts = new Text[0];
        public Button[] cardButtons = new Button[0];
        public Text[] cardTexts = new Text[0];
        public Button[] bringButtons = new Button[0];
        public Text[] bringTexts = new Text[0];

        bool built;

        void Awake()
        {
            if (state == null) state = SaveRules.NewGame();
            if (model == null) model = new LoadoutModel(state);
            BuildUi();
            Refresh();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();
            Transform root = SableUi.MakeCanvas(transform, "Loadout Canvas").transform;

            // Full-screen dim; it also takes the clicks so the Garage buttons behind the screen cannot be pressed.
            Color dim = SablePalette.UiPanel;
            dim.a = 0.62f;
            GameObject backdrop = SableUi.Panel(root, "Dim", Vector2.zero, SableUi.RefResolution, dim);
            backdrop.GetComponent<Image>().raycastTarget = true;

            GameObject top = SableUi.Panel(root, "TopBar", new Vector2(0f, -SableNav.BarHeight), new Vector2(1280f, 56f), SablePalette.UiBar);
            SableUi.Panel(top.transform, "Line", new Vector2(0f, -54f), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            SableUi.Label(top.transform, "Title", "RAID LOADOUT", 26, TextAnchor.MiddleLeft,
                new Vector2(24f, -6f), new Vector2(320f, 42f), SablePalette.SignalAmber, true);
            statusText = SableUi.Label(top.transform, "Status", "", 20, TextAnchor.MiddleRight,
                new Vector2(400f, -8f), new Vector2(856f, 38f), SablePalette.UiText);

            float topY = -70f - SableNav.BarHeight;
            float width = 302f;
            // Weapons.
            Transform col = SableUi.Panel(root, "Weapons", new Vector2(16f, topY), new Vector2(width, 520f), SablePalette.UiPanel, SablePalette.SignalAmber).transform;
            SableUi.Label(col, "WeaponsTitle", "WEAPON", 18, TextAnchor.MiddleLeft, new Vector2(12f, -10f), new Vector2(270f, 28f), SablePalette.UiText, true);
            weaponButtons = new Button[PersonalWeapons.All.Length];
            weaponTexts = new Text[PersonalWeapons.All.Length];
            for (int i = 0; i < weaponButtons.Length; i++)
            {
                int index = i;
                weaponButtons[i] = SableUi.Button(col, "Weapon" + i, PersonalWeapons.All[i].name, new Vector2(12f, -44f - i * 34f),
                    new Vector2(278f, 30f), () => PickWeapon(index), out weaponTexts[i]);
            }
            // Attachments.
            col = SableUi.Panel(root, "Attachments", new Vector2(330f, topY), new Vector2(width, 520f), SablePalette.UiPanel, SablePalette.UiLine).transform;
            SableUi.Label(col, "AttachTitle", "ATTACHMENT", 18, TextAnchor.MiddleLeft, new Vector2(12f, -10f), new Vector2(270f, 28f), SablePalette.UiText, true);
            GearDef[] attachments = AttachmentDefs();
            attachmentButtons = new Button[attachments.Length];
            attachmentTexts = new Text[attachments.Length];
            for (int i = 0; i < attachmentButtons.Length; i++)
            {
                int index = i;
                attachmentButtons[i] = SableUi.Button(col, "Attachment" + i, attachments[i].name, new Vector2(12f, -44f - i * 34f),
                    new Vector2(278f, 30f), () => PickAttachment(index), out attachmentTexts[i]);
            }
            // Armor and rigs.
            col = SableUi.Panel(root, "ArmorRig", new Vector2(644f, topY), new Vector2(width, 520f), SablePalette.UiPanel, SablePalette.UiLine).transform;
            SableUi.Label(col, "ArmorTitle", "ARMOR", 18, TextAnchor.MiddleLeft, new Vector2(12f, -10f), new Vector2(270f, 28f), SablePalette.UiText, true);
            GearDef[] armors = SlotDefs(GearSlot.Armor);
            armorButtons = new Button[armors.Length];
            armorTexts = new Text[armors.Length];
            for (int i = 0; i < armorButtons.Length; i++)
            {
                int index = i;
                armorButtons[i] = SableUi.Button(col, "Armor" + i, armors[i].name, new Vector2(12f, -44f - i * 34f),
                    new Vector2(278f, 30f), () => PickArmor(index), out armorTexts[i]);
            }
            SableUi.Label(col, "RigTitle", "BACKPACK RIG", 18, TextAnchor.MiddleLeft, new Vector2(12f, -196f), new Vector2(270f, 28f), SablePalette.UiText, true);
            GearDef[] rigs = SlotDefs(GearSlot.Rig);
            rigButtons = new Button[rigs.Length];
            rigTexts = new Text[rigs.Length];
            for (int i = 0; i < rigButtons.Length; i++)
            {
                int index = i;
                rigButtons[i] = SableUi.Button(col, "Rig" + i, rigs[i].name, new Vector2(12f, -230f - i * 34f),
                    new Vector2(278f, 30f), () => PickRig(index), out rigTexts[i]);
            }
            // Cards and bring list.
            col = SableUi.Panel(root, "CardsBring", new Vector2(958f, topY), new Vector2(width, 520f), SablePalette.UiPanel, SablePalette.UiLine).transform;
            SableUi.Label(col, "CardsTitle", "CARDS (UP TO 2)", 18, TextAnchor.MiddleLeft, new Vector2(12f, -10f), new Vector2(270f, 28f), SablePalette.UiText, true);
            cardButtons = new Button[LoadoutModel.CardKeys.Length];
            cardTexts = new Text[LoadoutModel.CardKeys.Length];
            for (int i = 0; i < cardButtons.Length; i++)
            {
                int index = i;
                cardButtons[i] = SableUi.Button(col, "Card" + i, LoadoutModel.CardNames[i], new Vector2(12f, -44f - i * 34f),
                    new Vector2(278f, 30f), () => PickCard(index), out cardTexts[i]);
            }
            SableUi.Label(col, "BringTitle", "BRING", 18, TextAnchor.MiddleLeft, new Vector2(12f, -196f), new Vector2(270f, 28f), SablePalette.UiText, true);
            bringButtons = new Button[LoadoutModel.BringKeys.Length];
            bringTexts = new Text[LoadoutModel.BringKeys.Length];
            for (int i = 0; i < bringButtons.Length; i++)
            {
                int index = i;
                bringButtons[i] = SableUi.Button(col, "Bring" + i, "", new Vector2(12f, -230f - i * 34f),
                    new Vector2(278f, 30f), () => PickBring(index), out bringTexts[i]);
            }

            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -640f), new Vector2(1248f, 44f), SablePalette.UiBar);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(920f, 36f), SablePalette.UiText);
            closeButton = SableUi.Button(bottom.transform, "Close", "Save and close", new Vector2(960f, -3f), new Vector2(270f, 38f),
                SaveAndClose, out _);

            // The keyboard list is filled by Refresh, once the buttons are known.
            menu = SableMenu.Wire(gameObject, new Button[0], null);
        }

        static GearDef[] AttachmentDefs()
        {
            var list = new List<GearDef>();
            for (int i = 0; i < GearCatalog.All.Length; i++)
                if (GearCatalog.All[i].slot == GearSlot.Attachment) list.Add(GearCatalog.All[i]);
            return list.ToArray();
        }

        static GearDef[] SlotDefs(GearSlot slot)
        {
            var list = new List<GearDef>();
            for (int i = 0; i < GearCatalog.All.Length; i++)
                if (GearCatalog.All[i].slot == slot) list.Add(GearCatalog.All[i]);
            return list.ToArray();
        }

        void PickWeapon(int index)
        {
            PersonalWeaponDef w = PersonalWeapons.All[index];
            messageText.text = model.SelectWeapon(w.key) ? "Weapon: " + w.name : "You do not own " + w.name;
            Save();
            Refresh();
        }

        void PickAttachment(int index)
        {
            GearDef[] defs = AttachmentDefs();
            if (index < 0 || index >= defs.Length) return;
            messageText.text = model.SelectAttachment(defs[index].key) ? "Attachment: " + defs[index].name : "You do not own " + defs[index].name;
            Save();
            Refresh();
        }

        void PickArmor(int index)
        {
            GearDef[] defs = SlotDefs(GearSlot.Armor);
            if (index < 0 || index >= defs.Length) return;
            messageText.text = model.SelectArmor(defs[index].key) ? "Armor: " + defs[index].name : "Cannot equip " + defs[index].name;
            Save();
            Refresh();
        }

        void PickRig(int index)
        {
            GearDef[] defs = SlotDefs(GearSlot.Rig);
            if (index < 0 || index >= defs.Length) return;
            messageText.text = model.SelectRig(defs[index].key) ? "Rig: " + defs[index].name : "Cannot equip " + defs[index].name;
            Save();
            Refresh();
        }

        void PickCard(int index)
        {
            model.ToggleCard(index, out string msg);
            messageText.text = msg;
            Save();
            Refresh();
        }

        void PickBring(int index)
        {
            model.ToggleBring(LoadoutModel.BringKeys[index], out string msg);
            messageText.text = msg;
            Save();
            Refresh();
        }

        void Save()
        {
            model.SaveToStash();
            if (onSaved != null) onSaved();
        }

        public void SaveAndClose()
        {
            Save();
            gameObject.SetActive(false);
            if (onClose != null) onClose();
        }

        public void Refresh()
        {
            if (!built) return;
            if (model == null) model = new LoadoutModel(state);
            statusText.text = model.Status();
            Loadout l = model.loadout;

            for (int i = 0; i < weaponTexts.Length; i++)
            {
                PersonalWeaponDef w = PersonalWeapons.All[i];
                bool owned = model.OwnedWeapons().Contains(w.key);
                bool selected = l.weaponKey == w.key;
                weaponTexts[i].text = w.name + "  [" + w.tier + "]" + (selected ? "  *" : "");
                weaponTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                weaponButtons[i].interactable = owned;
            }

            GearDef[] attachments = AttachmentDefs();
            for (int i = 0; i < attachments.Length; i++)
            {
                bool owned = model.OwnedAttachments().Contains(attachments[i].key);
                bool selected = l.attachmentKey == attachments[i].key;
                attachmentTexts[i].text = attachments[i].name + (selected ? "  *" : "");
                attachmentTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                attachmentButtons[i].interactable = owned;
            }

            GearDef[] armors = SlotDefs(GearSlot.Armor);
            for (int i = 0; i < armors.Length; i++)
            {
                bool owned = model.OwnedArmor().Contains(armors[i].key);
                bool selected = l.armorKey == armors[i].key;
                armorTexts[i].text = armors[i].name + "  (" + armors[i].armorHp + " HP)" + (selected ? "  *" : "");
                armorTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                armorButtons[i].interactable = owned || selected;
            }

            GearDef[] rigs = SlotDefs(GearSlot.Rig);
            for (int i = 0; i < rigs.Length; i++)
            {
                bool owned = model.OwnedRigs().Contains(rigs[i].key);
                bool selected = l.rigKey == rigs[i].key;
                rigTexts[i].text = rigs[i].name + "  (+" + rigs[i].rigSlots + " bag)" + (selected ? "  *" : "");
                rigTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                rigButtons[i].interactable = owned || selected;
            }

            for (int i = 0; i < cardTexts.Length; i++)
            {
                string key = LoadoutModel.CardKeys[i];
                bool owned = LoadoutModel.HasCard(state, (int)LoadoutModel.CardTypes[i]);
                bool selected = l.cards.Contains(key);
                int ownedCount = state.stash != null && state.stash.cards != null ? state.stash.cards.FindAll(c => c == key).Count : 0;
                cardTexts[i].text = LoadoutModel.CardNames[i] + "  x" + ownedCount + (selected ? "  *" : "");
                cardTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                cardButtons[i].interactable = owned || selected;
            }

            for (int i = 0; i < bringTexts.Length; i++)
            {
                string key = LoadoutModel.BringKeys[i];
                GearDef g = GearCatalog.Find(key);
                bool owned = LoadoutModel.HasGear(state, key);
                bool selected = l.bring.Contains(key);
                int ownedCount = state.stash != null && state.stash.gear != null ? state.stash.gear.FindAll(c => c == key).Count : 0;
                bringTexts[i].text = (g != null ? g.name : key) + "  x" + ownedCount + (selected ? "  *" : "");
                bringTexts[i].color = selected ? SablePalette.SignalAmber : (owned ? SablePalette.UiText : SablePalette.UiTextDim);
                bringButtons[i].interactable = owned || selected;
            }

            // Keyboard list: every control that can be used now, then Save and close.
            var list = new List<Button>();
            AddUsable(list, weaponButtons);
            AddUsable(list, attachmentButtons);
            AddUsable(list, armorButtons);
            AddUsable(list, rigButtons);
            AddUsable(list, cardButtons);
            AddUsable(list, bringButtons);
            list.Add(closeButton);
            if (menu != null) menu.SetButtons(list.ToArray(), true);
        }

        static void AddUsable(List<Button> list, Button[] buttons)
        {
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].interactable) list.Add(buttons[i]);
        }
    }
}

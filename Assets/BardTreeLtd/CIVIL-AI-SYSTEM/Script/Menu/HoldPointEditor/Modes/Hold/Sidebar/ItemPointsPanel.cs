#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class ItemPointsPanel
    {
        const string ITEMS_KEY = "Hold.Items";

        public event Action<Item> ItemChosen;

        readonly HoldSession session;
        readonly HoldPreview preview;

        readonly AssetListField<Item> itemList;
        readonly PointListField<ItemPointDraft> list;
        readonly HelpBox sharedDataHelp;
        readonly VisualElement details;
        readonly TextField nameField;
        readonly DropdownField typeField;
        readonly Vector3Field positionField;
        readonly Vector3Field rotationField;
        readonly DropdownField heldByField;
        readonly HelpBox heldByHelp;
        readonly Button revertButton;
        readonly Button saveButton;

        public ItemPointsPanel(HoldSession session, HoldPreview preview, Action save)
        {
            this.session = session;
            this.preview = preview;

            Root = new VisualElement();

            itemList = new AssetListField<Item>("Items", "Drag item prefabs, or a folder of them, here.", AssetListResolvers.Components<Item>, ITEMS_KEY);
            itemList.SelectionChanged += item => ItemChosen?.Invoke(item);
            Root.Add(itemList);

            list = new PointListField<ItemPointDraft>(
                "Item hold points",
                "Pick an item, then add a hold point to it.",
                session.ItemPointLabel,
                "Add a hold point to the item");
            list.SelectionChanged += point => session.SelectItemPoint(point.key);
            list.AddClicked += ShowTypeMenu;
            list.RemoveClicked += session.RemoveItemPoint;
            Root.Add(list);

            sharedDataHelp = SidebarElements.Help();
            Root.Add(sharedDataHelp);

            details = SidebarElements.Details();

            nameField = new TextField("Name") { isDelayed = true, tooltip = "The name of the point's object in the item." };
            nameField.RegisterValueChangedCallback(evt => session.EditItemPoint("Rename Item Hold Point", point => point.name = evt.newValue));
            details.Add(nameField);

            typeField = new DropdownField("Type") { tooltip = "Which of the agent's hold points this is held by." };
            typeField.RegisterValueChangedCallback(evt => session.EditItemPoint("Change Item Hold Point Type", point => point.type = InventoryNames.TypeId(evt.newValue, point.type)));
            details.Add(typeField);

            positionField = new Vector3Field("Local position");
            positionField.RegisterValueChangedCallback(evt => session.EditItemPointFields(point => point.localPosition = evt.newValue));
            details.Add(positionField);

            rotationField = new Vector3Field("Local rotation");
            rotationField.RegisterValueChangedCallback(evt => session.EditItemPointFields(point => point.localRotation = Quaternion.Euler(evt.newValue)));
            details.Add(rotationField);

            Root.Add(details);

            heldByField = new DropdownField("Held by")
            {
                tooltip = "The item point the item is held by in the preview. Auto picks as the agent's point does when an action names no type.",
            };
            heldByField.RegisterValueChangedCallback(_ => session.ChangeHeldBy(heldByField.index));
            heldByField.style.marginTop = 4;
            Root.Add(heldByField);

            heldByHelp = SidebarElements.Help();
            Root.Add(heldByHelp);

            Root.Add(SidebarElements.RevertAndSaveButtons(session.RevertItem, save, "Save to item", out revertButton, out saveButton, "item"));
        }

        public VisualElement Root { get; }

        public Item SelectedItem => itemList.Selected;

        public void RestoreSelection()
        {
            itemList.RestoreSelection();
        }

        void ShowTypeMenu(Rect rect)
        {
            if (session.State.item == null)
                return;

            var menu = new GenericMenu();

            foreach (var name in InventoryNames.TypeNames())
                menu.AddItem(new GUIContent(name), false, () => AddPoint(InventoryNames.TypeId(name, 0)));

            if (menu.GetItemCount() == 0)
                menu.AddDisabledItem(new GUIContent("No Inventory POI types are set up"));

            menu.DropDown(rect);
        }

        // At the current grip, so adding a point does not throw the item about.
        void AddPoint(int type)
        {
            preview.TryGetGripInItem(out var localPosition, out var localRotation);
            session.AddItemPoint(type, localPosition, localRotation);
        }

        public void Refresh()
        {
            var state = session.State;
            var point = state.SelectedItemPoint;
            var changed = session.ItemChanged;

            list.SetRows(state.LiveItemPoints, point);
            list.SetStatus(changed ? "unsaved changes" : "");
            list.SetCanAdd(state.item != null);
            revertButton.SetEnabled(changed);
            saveButton.SetEnabled(changed && state.item != null);

            details.style.display = point != null ? DisplayStyle.Flex : DisplayStyle.None;

            if (point != null)
            {
                nameField.SetValueWithoutNotify(point.name);
                SidebarElements.SetChoices(typeField, InventoryNames.TypeNames(), InventoryNames.TypeName(point.type));

                if (!session.EditingFields)
                {
                    positionField.SetValueWithoutNotify(point.localPosition);
                    rotationField.SetValueWithoutNotify(point.localRotation.eulerAngles);
                }
            }

            SidebarElements.ShowHelp(sharedDataHelp,
                point != null && point.sharesData ? "Another point in this item shares this one's settings. Saving a change gives this one its own." : null);

            RefreshHeldBy();
        }

        void RefreshHeldBy()
        {
            var state = session.State;
            var live = state.LiveItemPoints.ToList();

            var choices = new List<string> { "Auto (as the agent's point picks)" };
            choices.AddRange(live.Select(session.ItemPointLabel));

            var index = string.IsNullOrEmpty(state.heldBy) ? 0 : 1 + live.FindIndex(point => point.key == state.heldBy);
            heldByField.choices = choices;
            heldByField.SetValueWithoutNotify(choices[Mathf.Max(0, index)]);
            heldByField.SetEnabled(state.item != null);

            SidebarElements.ShowHelp(heldByHelp, HeldByMessage(out var type), type);
        }

        string HeldByMessage(out HelpBoxMessageType type)
        {
            type = HelpBoxMessageType.Info;

            var state = session.State;
            var agentPoint = state.SelectedAgentPoint;

            if (state.item == null || agentPoint == null || preview.HeldSlot == null)
                return null;

            var held = state.itemPoints.FirstOrDefault(point => point.key == preview.HeldItemPoint);
            var slotTypeName = InventoryNames.TypeName(agentPoint.slotType);

            if (held == null)
            {
                type = HelpBoxMessageType.Warning;
                return $"{state.item.name} has no {slotTypeName} point, nor one for the other hand. It is held by its pivot, as it would be at runtime.";
            }

            if (string.IsNullOrEmpty(state.heldBy) && preview.HeldByOtherHand)
                return $"{state.item.name} has no {slotTypeName} point, so its {InventoryNames.TypeName(held.type)} point is used: the runtime lets either hand stand in for the other.";

            if (!string.IsNullOrEmpty(state.heldBy) && held.type != agentPoint.slotType)
                return $"Chosen by hand. At runtime a {slotTypeName} point holds this item by a {slotTypeName} point when it has one.";

            return null;
        }
    }
}
#endif

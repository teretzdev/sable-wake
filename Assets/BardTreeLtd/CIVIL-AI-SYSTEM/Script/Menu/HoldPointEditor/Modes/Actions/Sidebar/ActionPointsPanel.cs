#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class ActionPointsPanel
    {
        static readonly List<string> WhereChoices = new List<string> { "Its own point", "The item's use spot" };

        readonly ActionSession session;
        readonly ActionPreview preview;

        readonly PointListField<ActionPointDraft> list;
        readonly HelpBox help;
        readonly VisualElement details;
        readonly DropdownField typeField;
        readonly DropdownField whereField;
        readonly Toggle standingField;
        readonly TextField nameField;
        readonly Vector3Field positionField;
        readonly Vector3Field rotationField;
        readonly EndpointBehaviourField behaviourField;

        public ActionPointsPanel(ActionSession session, ActionPreview preview)
        {
            this.session = session;
            this.preview = preview;

            Root = new VisualElement();

            list = new PointListField<ActionPointDraft>(
                "Action points",
                "Pick an item, then add what an agent can do at it.",
                session.ActionPointLabel,
                "Add an action to the item");
            list.SelectionChanged += point => session.Select(ActionHandle.ActionPoint, point.key);
            list.AddClicked += ShowTypeMenu;
            list.RemoveClicked += session.RemoveActionPoint;
            Root.Add(list);

            help = SidebarElements.Help();
            Root.Add(help);

            details = SidebarElements.Details();

            typeField = new DropdownField("Action") { tooltip = "The Action POI type. An Action node with POI Action set to this plays what is set here." };
            typeField.RegisterValueChangedCallback(evt => session.EditActionPoint("Change Action", point => point.type = ActionNames.TypeId(evt.newValue, point.type)));
            typeField.style.flexGrow = 1;
            typeField.style.flexShrink = 1;

            var typeRow = SidebarElements.Row();
            typeRow.Add(typeField);

            Button newType = null;
            newType = new Button(() => NewActionTypePopup.Show(EditorWindow.focusedWindow, newType.worldBound, id => session.EditActionPoint("Change Action", point => point.type = id)))
            {
                text = "New…",
                tooltip = "Add an action type to the Action POI types, and give it to this point. Action nodes can then pick it too.",
            };
            typeRow.Add(newType);
            details.Add(typeRow);

            whereField = new DropdownField("Stands at", WhereChoices, 0)
            {
                tooltip = "Where the agent goes to do this. The item's use spot is its Use Spot field, else a child called Use Spot, else the item itself. Seated actions are played in the seat either way.",
            };
            whereField.RegisterValueChangedCallback(_ =>
            {
                UseSpotInItem(out var localPosition, out var localRotation);
                session.SetOwnPoint(whereField.index == 0, localPosition, localRotation);
            });
            details.Add(whereField);

            standingField = new Toggle(ItemText.ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_NAME) { tooltip = ItemText.ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_DESC };
            standingField.RegisterValueChangedCallback(evt => session.EditActionPoint("Change Performed Standing", point => point.performedStanding = evt.newValue));
            details.Add(standingField);

            nameField = new TextField("Name") { isDelayed = true, tooltip = "The name of the point's object in the item." };
            nameField.RegisterValueChangedCallback(evt => session.EditActionPoint("Rename Action Point", point => point.name = evt.newValue));
            details.Add(nameField);

            positionField = new Vector3Field("Local position");
            positionField.RegisterValueChangedCallback(evt => session.EditFields(() => session.EditActionPoint("Move Action Point", point => point.localPosition = evt.newValue)));
            details.Add(positionField);

            rotationField = new Vector3Field("Local rotation");
            rotationField.RegisterValueChangedCallback(evt => session.EditFields(() => session.EditActionPoint("Rotate Action Point", point => point.localRotation = Quaternion.Euler(evt.newValue))));
            details.Add(rotationField);

            behaviourField = new EndpointBehaviourField(
                "Animation",
                "What the agent plays here, standing or seated.",
                () => session.State.SelectedActionPoint?.behaviour,
                (undoName, change) => session.EditBehaviour(undoName, () => session.State.SelectedActionPoint?.behaviour, change));
            details.Add(behaviourField);

            Root.Add(details);
        }

        public VisualElement Root { get; }

        // Read off the preview copy, which stands at the origin wherever the source item is.
        void UseSpotInItem(out Vector3 localPosition, out Quaternion localRotation)
        {
            var item = preview.ItemInstance != null ? preview.ItemInstance.transform : null;
            var spot = preview.UseSpot;

            if (item == null || spot == null)
            {
                localPosition = Vector3.forward * 0.6f;
                localRotation = Quaternion.Euler(0f, 180f, 0f);
                return;
            }

            localPosition = item.InverseTransformPoint(spot.position);
            localRotation = Quaternion.Inverse(item.rotation) * spot.rotation;
        }

        void ShowTypeMenu(Rect rect)
        {
            if (session.State.item == null)
                return;

            var menu = new GenericMenu();

            foreach (var name in ActionNames.TypeNames())
                menu.AddItem(new GUIContent(name), false, () => AddPoint(ActionNames.TypeId(name, 0)));

            if (menu.GetItemCount() > 0)
                menu.AddSeparator("");

            // Taken now: once the menu is open, it is the focused window.
            var owner = EditorWindow.focusedWindow;
            menu.AddItem(new GUIContent("New action type…"), false, () => NewActionTypePopup.Show(owner, rect, AddPoint));

            menu.DropDown(rect);
        }

        // At the item's use spot, so a new point starts somewhere sensible.
        void AddPoint(int type)
        {
            UseSpotInItem(out var localPosition, out var localRotation);
            session.AddActionPoint(type, localPosition, localRotation);
        }

        public void Refresh()
        {
            var state = session.State;
            var point = state.SelectedActionPoint;

            list.SetRows(state.LiveActionPoints, point);
            list.SetCanAdd(state.item != null);

            details.style.display = point != null ? DisplayStyle.Flex : DisplayStyle.None;
            SidebarElements.ShowHelp(help, HelpText(point));

            if (point == null)
                return;

            SidebarElements.SetChoices(typeField, ActionNames.TypeNames(), ActionNames.TypeName(point.type));
            whereField.SetValueWithoutNotify(WhereChoices[point.ownPoint ? 0 : 1]);
            whereField.SetEnabled(!point.fixedPose);
            standingField.SetValueWithoutNotify(point.performedStanding);
            standingField.style.display = state.hasMount || state.LiveSeats.Any() ? DisplayStyle.Flex : DisplayStyle.None;
            nameField.SetValueWithoutNotify(point.name);

            var editable = point.Editable;
            nameField.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;
            positionField.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;
            rotationField.style.display = editable ? DisplayStyle.Flex : DisplayStyle.None;

            if (editable && !session.EditingFields)
            {
                positionField.SetValueWithoutNotify(point.localPosition);
                rotationField.SetValueWithoutNotify(point.localRotation.eulerAngles);
            }

            behaviourField.Refresh();
        }

        static string HelpText(ActionPointDraft point)
        {
            if (point == null)
                return null;

            if (point.fixedPose)
                return "This point is the item itself or an object outside it, so it can only be moved in the scene or prefab.";

            if (point.sharesData)
                return "Another action point in this item shares this one's settings. Saving a change gives this one its own.";

            return null;
        }
    }
}
#endif

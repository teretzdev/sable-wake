#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Mount;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class SeatsPanel
    {
        readonly ActionSession session;
        readonly ActionPreview preview;

        readonly PointListField<SeatDraft> list;
        readonly HelpBox help;
        readonly VisualElement details;
        readonly TextField nameField;
        readonly Vector3Field positionField;
        readonly Vector3Field rotationField;
        readonly Toggle controlField;
        readonly FloatField toleranceField;
        readonly EnumField styleField;
        readonly FloatField leadInField;
        readonly LocationRow mountRow;
        readonly LocationRow dismountRow;
        readonly EndpointBehaviourField mountField;
        readonly EndpointBehaviourField dismountField;

        // A mount or dismount location: whether the seat has one, and a button to put the gizmo on it.
        sealed class LocationRow
        {
            public readonly VisualElement Root;
            public readonly Toggle Exists;
            public readonly Button Edit;

            public LocationRow(string label, string tooltip, bool dismounting, ActionSession session)
            {
                Root = SidebarElements.Row();

                Exists = new Toggle(label) { tooltip = tooltip };
                Exists.style.flexGrow = 1;
                Exists.RegisterValueChangedCallback(evt => session.SetLocation(dismounting, evt.newValue));
                Root.Add(Exists);

                var handle = dismounting ? ActionHandle.Dismount : ActionHandle.MountFrom;
                Edit = new Button(() => session.Select(handle, session.State.selectedSeat)) { text = "Edit", tooltip = "Move this location with the gizmo." };
                Root.Add(Edit);
            }
        }

        public SeatsPanel(ActionSession session, ActionPreview preview)
        {
            this.session = session;
            this.preview = preview;

            Root = new VisualElement();

            list = new PointListField<SeatDraft>(
                "Seats",
                "Add a seat to make the item mountable: somewhere an agent sits, rides or stands on it.",
                session.SeatLabel,
                "Add a seat");
            list.SelectionChanged += seat => session.Select(ActionHandle.Seat, seat.key);
            list.AddClicked += _ => AddSeat();
            list.RemoveClicked += session.RemoveSeat;
            Root.Add(list);

            help = SidebarElements.Help();
            Root.Add(help);

            details = SidebarElements.Details();

            nameField = new TextField("Name") { isDelayed = true };
            nameField.RegisterValueChangedCallback(evt => session.EditSeat("Rename Seat", seat => seat.name = evt.newValue));
            details.Add(nameField);

            positionField = new Vector3Field("Local position") { tooltip = "Where the agent is held while mounted. It faces the seat's forward." };
            positionField.RegisterValueChangedCallback(evt => session.EditFields(() => session.EditSeat("Move Seat", seat => seat.localPosition = evt.newValue)));
            details.Add(positionField);

            rotationField = new Vector3Field("Local rotation");
            rotationField.RegisterValueChangedCallback(evt => session.EditFields(() => session.EditSeat("Rotate Seat", seat => seat.localRotation = Quaternion.Euler(evt.newValue))));
            details.Add(rotationField);

            mountRow = new LocationRow("Mount location", "Where the agent walks to before mounting. Without one it walks to the seat.", false, session);
            details.Add(mountRow.Root);

            dismountRow = new LocationRow("Dismount location", "Where the agent ends up after dismounting. Without one it uses the mount location.", true, session);
            details.Add(dismountRow.Root);

            controlField = new Toggle("Control seat") { tooltip = "The agent here drives the mount, as a cart's driver does. A free control seat is always filled first." };
            controlField.RegisterValueChangedCallback(evt => session.EditSeat("Change Control Seat", seat => seat.control = evt.newValue));
            details.Add(controlField);

            toleranceField = new FloatField("Arrive within") { isDelayed = true, tooltip = "How close to the mount location counts as there. 0 uses normal arrival." };
            toleranceField.RegisterValueChangedCallback(evt => session.EditSeat("Change Seat Tolerance", seat => seat.distanceTolerance = Mathf.Max(0f, evt.newValue)));
            details.Add(toleranceField);

            styleField = new EnumField("Transition", MOUNT_TRANSITION_STYLE.BLEND) { tooltip = "Blend: slides the agent between the location and the seat while the clip plays. Snap: the clip plays in place, then the agent is put in the seat. Snap First: the agent is put in the seat, then the mount clip plays there." };
            styleField.RegisterValueChangedCallback(evt => session.EditSeat("Change Seat Transition", seat => seat.transitionStyle = (MOUNT_TRANSITION_STYLE)evt.newValue));
            details.Add(styleField);

            leadInField = new FloatField("Lead-in") { isDelayed = true, tooltip = "Seconds at the start of a blend before the agent starts sliding, while the animator crossfades into the clip." };
            leadInField.RegisterValueChangedCallback(evt => session.EditSeat("Change Seat Lead-in", seat => seat.transitionLeadIn = Mathf.Max(0f, evt.newValue)));
            details.Add(leadInField);

            mountField = new EndpointBehaviourField(
                "Mount animation",
                "Played while getting on.",
                () => session.State.SelectedSeat?.mountBehaviour,
                (undoName, change) => session.EditBehaviour(undoName, () => session.State.SelectedSeat?.mountBehaviour, change));
            details.Add(mountField);

            dismountField = new EndpointBehaviourField(
                "Dismount animation",
                "Played while getting off.",
                () => session.State.SelectedSeat?.dismountBehaviour,
                (undoName, change) => session.EditBehaviour(undoName, () => session.State.SelectedSeat?.dismountBehaviour, change));
            details.Add(dismountField);

            Root.Add(details);
        }

        public VisualElement Root { get; }

        // Where the item's use spot is, facing the same way, else a step in front of the item.
        void AddSeat()
        {
            if (session.State.item == null)
                return;

            var item = preview.ItemInstance != null ? preview.ItemInstance.transform : null;
            var spot = preview.UseSpot;

            if (item == null || spot == null || spot == item)
            {
                session.AddSeat(Vector3.zero, Quaternion.identity);
                return;
            }

            session.AddSeat(item.InverseTransformPoint(spot.position), Quaternion.Inverse(item.rotation) * spot.rotation);
        }

        public void Refresh()
        {
            var state = session.State;
            var seat = state.SelectedSeat;

            list.SetRows(state.LiveSeats, seat);
            list.SetCanAdd(state.item != null);

            details.style.display = seat != null ? DisplayStyle.Flex : DisplayStyle.None;
            SidebarElements.ShowHelp(help, HelpText(seat));

            if (seat == null)
                return;

            nameField.SetValueWithoutNotify(seat.name);
            positionField.SetEnabled(seat.Editable);
            rotationField.SetEnabled(seat.Editable);

            if (!session.EditingFields)
            {
                positionField.SetValueWithoutNotify(seat.localPosition);
                rotationField.SetValueWithoutNotify(seat.localRotation.eulerAngles);
            }

            RefreshLocation(mountRow, seat.mountFrom, ActionHandle.MountFrom);
            RefreshLocation(dismountRow, seat.dismount, ActionHandle.Dismount);

            controlField.SetValueWithoutNotify(seat.control);
            toleranceField.SetValueWithoutNotify(seat.distanceTolerance);
            styleField.SetValueWithoutNotify(seat.transitionStyle);
            leadInField.SetValueWithoutNotify(seat.transitionLeadIn);
            leadInField.SetEnabled(seat.transitionStyle == MOUNT_TRANSITION_STYLE.BLEND);

            mountField.Refresh();
            dismountField.Refresh();
        }

        void RefreshLocation(LocationRow row, LocationDraft location, ActionHandle handle)
        {
            row.Exists.SetValueWithoutNotify(location.exists);
            row.Exists.SetEnabled(!location.fixedPose);
            row.Edit.SetEnabled(location.Editable && session.State.handle != handle);
        }

        string HelpText(SeatDraft seat)
        {
            if (seat == null)
                return null;

            if (seat.fixedPose)
                return "This seat is on the item's own root, so it moves with the item.";

            if (seat.mountFrom.fixedPose || seat.dismount.fixedPose)
                return "One of this seat's locations is the seat itself or outside the item, so it can only be moved in the scene or prefab.";

            if (!session.State.hasMount)
                return "Saving adds a Mount Service to the item.";

            return null;
        }
    }
}
#endif

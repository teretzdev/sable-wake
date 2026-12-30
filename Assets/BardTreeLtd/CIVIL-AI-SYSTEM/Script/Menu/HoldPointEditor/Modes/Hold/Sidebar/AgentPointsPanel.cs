#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class AgentPointsPanel
    {
        readonly HoldSession session;
        readonly AdvancedDropdownState boneDropdownState = new AdvancedDropdownState();

        readonly PointListField<AgentPointDraft> list;
        readonly HelpBox help;
        readonly VisualElement details;
        readonly TextField nameField;
        readonly Label boneLabel;
        readonly DropdownField typeField;
        readonly DropdownField sizeField;
        readonly Toggle allowSmallerField;
        readonly Vector3Field positionField;
        readonly Vector3Field rotationField;
        readonly Button revertButton;
        readonly Button saveButton;

        public AgentPointsPanel(HoldSession session, Action save)
        {
            this.session = session;

            Root = new VisualElement();

            list = new PointListField<AgentPointDraft>(
                "Agent hold points",
                "Pick an agent, then add a hold point to one of its bones.",
                session.AgentPointLabel,
                "Add a hold point to one of the agent's bones");
            list.SelectionChanged += point => session.SelectAgentPoint(point.key);
            list.AddClicked += rect => ShowBonePicker(rect, session.AddAgentPoint);
            list.RemoveClicked += session.RemoveAgentPoint;
            Root.Add(list);

            help = SidebarElements.Help();
            Root.Add(help);

            details = SidebarElements.Details();

            nameField = new TextField("Name") { isDelayed = true };
            nameField.RegisterValueChangedCallback(evt => session.EditAgentPoint("Rename Agent Hold Point", point => point.name = evt.newValue));
            details.Add(nameField);

            details.Add(BuildBoneRow(out boneLabel));

            typeField = new DropdownField("Type") { tooltip = "Which item hold point this holds items by. Matched against the item's point types." };
            typeField.RegisterValueChangedCallback(evt => session.EditAgentPoint("Change Agent Hold Point Type", point => point.slotType = InventoryNames.TypeId(evt.newValue, point.slotType)));
            details.Add(typeField);

            sizeField = new DropdownField("Size") { tooltip = "The item size this point takes." };
            sizeField.RegisterValueChangedCallback(evt => session.EditAgentPoint("Change Agent Hold Point Size", point => point.itemSizeKey = InventoryNames.SizeId(evt.newValue, point.itemSizeKey)));
            details.Add(sizeField);

            allowSmallerField = new Toggle("Allow smaller");
            allowSmallerField.RegisterValueChangedCallback(evt => session.EditAgentPoint("Change Agent Hold Point Size", point => point.allowSmaller = evt.newValue));
            details.Add(allowSmallerField);

            positionField = new Vector3Field("Local position");
            positionField.RegisterValueChangedCallback(evt => session.EditAgentPointFields(point => point.localPosition = evt.newValue));
            details.Add(positionField);

            rotationField = new Vector3Field("Local rotation");
            rotationField.RegisterValueChangedCallback(evt => session.EditAgentPointFields(point => point.localRotation = Quaternion.Euler(evt.newValue)));
            details.Add(rotationField);

            Root.Add(details);
            Root.Add(SidebarElements.RevertAndSaveButtons(session.RevertAgent, save, "Save to agent", out revertButton, out saveButton, "agent"));
        }

        public VisualElement Root { get; }

        VisualElement BuildBoneRow(out Label label)
        {
            var row = SidebarElements.Row();

            var title = new Label("Bone");
            title.style.minWidth = 90;
            title.style.unityTextAlign = TextAnchor.MiddleLeft;
            title.style.marginLeft = 3;
            row.Add(title);

            label = new Label();
            label.style.flexGrow = 1;
            label.style.flexShrink = 1;
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            row.Add(label);

            Button change = null;
            change = new Button(() => ShowBonePicker(change.worldBound, session.ChangeAgentPointBone)) { text = "Change…" };
            row.Add(change);

            return row;
        }

        void ShowBonePicker(Rect rect, Action<Transform> picked)
        {
            if (session.State.agent != null)
                new BonePickerDropdown(boneDropdownState, session.State.agent, picked).Show(rect);
        }

        public void Refresh()
        {
            var state = session.State;
            var point = state.SelectedAgentPoint;
            var changed = session.AgentChanged;

            list.SetRows(state.LiveAgentPoints, point);
            list.SetStatus(changed ? "unsaved changes" : "");
            list.SetCanAdd(state.agent != null);
            revertButton.SetEnabled(changed);
            saveButton.SetEnabled(changed && state.agent != null);

            SidebarElements.ShowHelp(help,
                state.agent != null && !state.LiveAgentPoints.Any() ? "This agent has no hold points, so it cannot hold anything. Add one to a hand bone." : null,
                HelpBoxMessageType.Warning);

            details.style.display = point != null ? DisplayStyle.Flex : DisplayStyle.None;

            if (point == null)
                return;

            var staysOnBone = HoldSession.StaysOnBone(point);

            nameField.SetValueWithoutNotify(staysOnBone ? point.parent.name : point.name);
            nameField.SetEnabled(!staysOnBone);
            nameField.tooltip = staysOnBone ? "This point's Slot sits on the bone itself, so it has no name of its own until it is moved off the bone." : "";

            boneLabel.text = point.parent != null ? point.parent.name : "(missing)";
            boneLabel.tooltip = point.parent != null && state.agent != null && point.parent.IsChildOf(state.agent.transform)
                ? AnimationUtility.CalculateTransformPath(point.parent, state.agent.transform)
                : "";

            SidebarElements.SetChoices(typeField, InventoryNames.TypeNames(), InventoryNames.TypeName(point.slotType));
            SidebarElements.SetChoices(sizeField, InventoryNames.SizeNames(), InventoryNames.SizeName(point.itemSizeKey));
            allowSmallerField.SetValueWithoutNotify(point.allowSmaller);

            if (!session.EditingFields)
            {
                positionField.SetValueWithoutNotify(point.localPosition);
                rotationField.SetValueWithoutNotify(point.localRotation.eulerAngles);
            }
        }
    }
}
#endif

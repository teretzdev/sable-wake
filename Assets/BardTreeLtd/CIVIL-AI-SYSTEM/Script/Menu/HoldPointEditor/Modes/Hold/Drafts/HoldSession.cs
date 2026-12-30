#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class HoldSession : IDisposable
    {
        const string SELECTED_SLOT_KEY = "Hold.Slot";

        public event Action Changed;

        public HoldSession()
        {
            State = ScriptableObject.CreateInstance<HoldPointDraftState>();
            State.hideFlags = HideFlags.HideAndDontSave;
        }

        public HoldPointDraftState State { get; private set; }

        public List<AgentPointDraft> AgentBaseline { get; private set; } = new List<AgentPointDraft>();

        public List<ItemPointDraft> ItemBaseline { get; private set; } = new List<ItemPointDraft>();

        // Left as typed: reading Euler angles back turns -10 into 350 mid-edit.
        public bool EditingFields { get; private set; }

        public bool AgentChanged => !HoldPointDrafts.Unchanged(State.agentPoints, AgentBaseline);

        public bool ItemChanged => !HoldPointDrafts.Unchanged(State.itemPoints, ItemBaseline);

        public void LoadAgent(GameObject agent)
        {
            State.agent = agent;
            State.agentPoints = HoldPointDrafts.ReadAgent(agent);
            ReloadAgentBaseline();

            var saved = HoldPointEditorSettings.GetObject<Slot>(SELECTED_SLOT_KEY);
            var remembered = State.agentPoints.FirstOrDefault(point => point.source != null && point.source == saved);

            State.selectedAgentPoint = (remembered ?? DefaultAgentPoint(agent))?.key ?? "";
        }

        public void LoadItem(Item item)
        {
            State.item = item;
            State.itemPoints = HoldPointDrafts.ReadItem(item);
            ReloadItemBaseline();
            State.selectedItemPoint = State.itemPoints.FirstOrDefault()?.key ?? "";
            State.heldBy = "";
        }

        public void ReloadAgentBaseline()
        {
            AgentBaseline = HoldPointDrafts.ReadAgent(State.agent);
        }

        public void ReloadItemBaseline()
        {
            ItemBaseline = HoldPointDrafts.ReadItem(State.item);
        }

        // The right hand first: the first dominant-hand slot in a hierarchy is often a belt.
        AgentPointDraft DefaultAgentPoint(GameObject agent)
        {
            var points = State.agentPoints;

            if (points.Count == 0)
                return null;

            var animator = agent != null ? agent.GetComponentInChildren<Animator>(true) : null;

            foreach (var hand in new[] { HumanBodyBones.RightHand, HumanBodyBones.LeftHand })
            {
                var bone = BonePickerDropdown.FindHumanBone(animator, hand);

                if (bone == null)
                    continue;

                var onHand = points.FirstOrDefault(point => point.parent != null && point.parent.IsChildOf(bone) && point.slotType == 0)
                    ?? points.FirstOrDefault(point => point.parent != null && point.parent.IsChildOf(bone));

                if (onHand != null)
                    return onHand;
            }

            return points.FirstOrDefault(point => point.slotType == 0) ?? points[0];
        }

        public void Edit(string undoName, Action change)
        {
            Undo.RecordObject(State, undoName);
            change();
            Changed?.Invoke();
        }

        // Kept in the drafts so undo returns to it, but not an undo step of its own.
        public void Select(Action change)
        {
            change();

            if (State.SelectedAgentPoint?.source != null)
                HoldPointEditorSettings.SetObject(SELECTED_SLOT_KEY, State.SelectedAgentPoint.source);

            Changed?.Invoke();
        }

        public void SelectAgentPoint(string key) => Select(() => State.selectedAgentPoint = key);

        public void SelectItemPoint(string key) => Select(() => State.selectedItemPoint = key);

        // For a gizmo that moves a marker itself, then writes its pose back.
        public void RecordMove(string undoName)
        {
            Undo.RecordObject(State, undoName);
        }

        public void NotifyChanged()
        {
            Changed?.Invoke();
        }

        public void EditAgentPoint(string undoName, Action<AgentPointDraft> change)
        {
            var point = State.SelectedAgentPoint;

            if (point != null)
                Edit(undoName, () => change(point));
        }

        public void EditItemPoint(string undoName, Action<ItemPointDraft> change)
        {
            var point = State.SelectedItemPoint;

            if (point != null)
                Edit(undoName, () => change(point));
        }

        public void EditAgentPointFields(Action<AgentPointDraft> change)
        {
            EditingFields = true;
            EditAgentPoint("Move Agent Hold Point", change);
            EditingFields = false;
        }

        public void EditItemPointFields(Action<ItemPointDraft> change)
        {
            EditingFields = true;
            EditItemPoint("Move Item Hold Point", change);
            EditingFields = false;
        }

        public void AddAgentPoint(Transform bone)
        {
            Edit("Add Agent Hold Point", () =>
            {
                var point = new AgentPointDraft
                {
                    parent = bone,
                    name = $"Hold Point · {bone.name}",
                    slotType = 0,
                    itemSizeKey = InventoryNames.LargestSizeId(),
                    allowSmaller = true,
                };

                State.agentPoints.Add(point);
                State.selectedAgentPoint = point.key;
            });
        }

        public void ChangeAgentPointBone(Transform bone)
        {
            EditAgentPoint("Change Agent Hold Point Bone", point =>
            {
                point.parent = bone;
                point.localPosition = Vector3.zero;
                point.localRotation = Quaternion.identity;

                if (point.onParent && !point.IsNew && point.name == point.source.name)
                    point.name = $"Hold Point · {bone.name}";
            });
        }

        public void RemoveAgentPoint()
        {
            var point = State.SelectedAgentPoint;

            if (point == null)
                return;

            Edit("Remove Agent Hold Point", () =>
            {
                var index = State.LiveAgentPoints.ToList().IndexOf(point);

                if (point.IsNew)
                    State.agentPoints.Remove(point);
                else
                    point.removed = true;

                var live = State.LiveAgentPoints.ToList();
                State.selectedAgentPoint = live.Count > 0 ? live[Mathf.Clamp(index, 0, live.Count - 1)].key : "";
            });
        }

        public void AddItemPoint(int type, Vector3 localPosition, Quaternion localRotation)
        {
            Edit("Add Item Hold Point", () =>
            {
                var point = new ItemPointDraft
                {
                    parent = State.item.transform,
                    name = InventoryNames.TypeName(type),
                    type = type,
                    localPosition = localPosition,
                    localRotation = localRotation,
                };

                State.itemPoints.Add(point);
                State.selectedItemPoint = point.key;
            });
        }

        public void RemoveItemPoint()
        {
            var point = State.SelectedItemPoint;

            if (point == null)
                return;

            Edit("Remove Item Hold Point", () =>
            {
                var index = State.LiveItemPoints.ToList().IndexOf(point);

                if (point.IsNew)
                    State.itemPoints.Remove(point);
                else
                    point.removed = true;

                if (State.heldBy == point.key)
                    State.heldBy = "";

                var live = State.LiveItemPoints.ToList();
                State.selectedItemPoint = live.Count > 0 ? live[Mathf.Clamp(index, 0, live.Count - 1)].key : "";
            });
        }

        // 0 is Auto; after that, the live item points in order.
        public void ChangeHeldBy(int index)
        {
            var live = State.LiveItemPoints.ToList();
            var key = index <= 0 || index > live.Count ? "" : live[index - 1].key;

            if (key != State.heldBy)
                Edit("Change Held By", () => State.heldBy = key);
        }

        public void RevertAgent()
        {
            Edit("Revert Agent Hold Points", () =>
            {
                var selected = State.SelectedAgentPoint?.source;
                State.agentPoints = HoldPointDrafts.CloneAll(AgentBaseline, point => point.Clone());
                State.selectedAgentPoint = (State.agentPoints.FirstOrDefault(point => point.source == selected) ?? State.agentPoints.FirstOrDefault())?.key ?? "";
            });
        }

        public void RevertItem()
        {
            Edit("Revert Item Hold Points", () =>
            {
                var selected = State.SelectedItemPoint?.sourceIndex ?? -1;
                State.itemPoints = HoldPointDrafts.CloneAll(ItemBaseline, point => point.Clone());
                State.selectedItemPoint = (State.itemPoints.FirstOrDefault(point => point.sourceIndex == selected) ?? State.itemPoints.FirstOrDefault())?.key ?? "";

                if (State.itemPoints.All(point => point.key != State.heldBy))
                    State.heldBy = "";
            });
        }

        public void ClearUndo()
        {
            Undo.ClearUndo(State);
        }

        public static bool StaysOnBone(AgentPointDraft point)
        {
            return point.onParent && !point.HasOffset && !point.IsNew && point.parent == point.source.transform;
        }

        public string AgentPointLabel(AgentPointDraft point)
        {
            var name = StaysOnBone(point) ? point.parent.name : point.name;
            var baseline = point.IsNew ? null : AgentBaseline.FirstOrDefault(read => read.source == point.source);

            return $"{name}  ·  {InventoryNames.TypeName(point.slotType)}{ChangeMark(point.IsNew, point.SameAs(baseline))}";
        }

        public string ItemPointLabel(ItemPointDraft point)
        {
            var baseline = point.IsNew ? null : ItemBaseline.FirstOrDefault(read => read.sourceIndex == point.sourceIndex);

            return $"{point.name}  ·  {InventoryNames.TypeName(point.type)}{ChangeMark(point.IsNew, point.SameAs(baseline))}";
        }

        static string ChangeMark(bool isNew, bool unchanged)
        {
            return isNew ? "  (new)" : unchanged ? "" : "  *";
        }

        public void Dispose()
        {
            if (State == null)
                return;

            // Its steps would otherwise stay on the undo stack doing nothing.
            Undo.ClearUndo(State);
            Object.DestroyImmediate(State);
            State = null;
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal static class AgentPointWriter
    {
        const string UNDO_NAME = "Save Agent Hold Points";

        public static bool NeedsRestructure(IEnumerable<AgentPointDraft> drafts)
        {
            return drafts.Any(draft => draft.IsNew
                ? !draft.removed
                : draft.removed || MovesSlotOffBone(draft) || Reparents(draft));
        }

        public static IEnumerable<AgentPointDraft> SlotsMovedOffBones(IEnumerable<AgentPointDraft> drafts)
        {
            return drafts.Where(draft => !draft.IsNew && !draft.removed && MovesSlotOffBone(draft));
        }

        public static HoldPointSaveResult Save(GameObject agent, IList<AgentPointDraft> drafts)
        {
            using var target = new HoldPointEditTarget(agent, NeedsRestructure(drafts), UNDO_NAME);
            var result = target.NewResult();

            // Resolved before any change: destroying an object shifts the sibling indices the rest are found by.
            var work = drafts.Select(draft => (
                draft,
                slot: draft.IsNew ? null : target.Map(draft.source),
                parent: target.Map(draft.parent))).ToList();

            foreach (var (draft, slot, parent) in work)
            {
                if (draft.IsNew)
                    AddSlot(target, result, draft, parent);
                else if (slot == null)
                    result.Warnings.Add($"\"{draft.name}\" was skipped: its Slot is no longer on the agent.");
                else if (draft.removed)
                    RemoveSlot(target, slot);
                else if (MovesSlotOffBone(draft))
                    MoveSlotOffBone(target, result, draft, slot, parent);
                else
                    UpdateSlot(target, draft, slot, parent);
            }

            return result;
        }

        static bool MovesSlotOffBone(AgentPointDraft draft)
        {
            return draft.onParent && (draft.HasOffset || draft.parent != draft.source.transform);
        }

        static bool Reparents(AgentPointDraft draft)
        {
            return !draft.onParent && draft.parent != draft.source.transform.parent;
        }

        static void AddSlot(HoldPointEditTarget target, HoldPointSaveResult result, AgentPointDraft draft, Transform parent)
        {
            if (draft.removed)
                return;

            if (parent == null)
            {
                result.Warnings.Add($"\"{draft.name}\" was not added: its bone is no longer on the agent.");
                return;
            }

            var created = target.CreateChild(parent, draft.name, draft.localPosition, draft.localRotation);
            WriteSlot(target, target.AddComponent<Slot>(created), draft, isNew: true);
        }

        static void RemoveSlot(HoldPointEditTarget target, Slot slot)
        {
            if (HoldPointDrafts.HasOwnObject(slot) && slot.transform != target.Root)
                target.Destroy(slot.gameObject);
            else
                target.Destroy(slot);
        }

        static void MoveSlotOffBone(HoldPointEditTarget target, HoldPointSaveResult result, AgentPointDraft draft, Slot slot, Transform parent)
        {
            if (parent == null)
            {
                result.Warnings.Add($"\"{draft.name}\" was not moved: its new bone is no longer on the agent.");
                return;
            }

            var name = draft.name == draft.source.name ? $"Hold Point · {draft.parent.name}" : draft.name;
            var moved = target.CreateChild(parent, name, draft.localPosition, draft.localRotation);
            WriteSlot(target, target.AddComponent<Slot>(moved), draft, isNew: false, copyFrom: slot);
            target.Destroy(slot);
        }

        static void UpdateSlot(HoldPointEditTarget target, AgentPointDraft draft, Slot slot, Transform parent)
        {
            // A Slot still on its bone keeps the bone's name and pose.
            if (!draft.onParent)
            {
                if (Reparents(draft) && parent != null)
                    target.SetParent(slot.transform, parent);

                target.Record(slot.transform);
                slot.transform.SetLocalPositionAndRotation(draft.localPosition, draft.localRotation);

                if (slot.gameObject.name != draft.name)
                {
                    target.Record(slot.gameObject);
                    slot.gameObject.name = draft.name;
                }
            }

            WriteSlot(target, slot, draft, isNew: false);
        }

        static void WriteSlot(HoldPointEditTarget target, Slot slot, AgentPointDraft draft, bool isNew, Slot copyFrom = null)
        {
            if (copyFrom != null)
                EditorUtility.CopySerialized(copyFrom, slot);

            using var serialized = new SerializedObject(slot);
            serialized.FindProperty(nameof(Slot.slotType)).intValue = draft.slotType;
            serialized.FindProperty(nameof(Slot.itemSizeKey)).intValue = draft.itemSizeKey;
            serialized.FindProperty(nameof(Slot.allowSmaller)).boolValue = draft.allowSmaller;

            // Read when an agent's held item is destroyed, to find the hand holding it.
            var usingSlot = serialized.FindProperty("isUsingSlot");

            if (isNew && usingSlot != null)
                usingSlot.boolValue = draft.slotType == 0;

            target.Apply(serialized);
        }
    }
}
#endif

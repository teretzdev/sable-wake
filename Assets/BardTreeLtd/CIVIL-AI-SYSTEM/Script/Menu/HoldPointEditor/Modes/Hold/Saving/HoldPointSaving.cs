#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class HoldPointSaving
    {
        readonly HoldSession session;
        readonly HashSet<GameObject> assetsSavedInPlace = new HashSet<GameObject>();

        public HoldPointSaving(HoldSession session)
        {
            this.session = session;
        }

        public bool SaveAgent()
        {
            var state = session.State;
            var agent = state.agent;

            if (agent == null)
                return false;

            var message = SaveMessage(agent, AgentPointWriter.NeedsRestructure(state.agentPoints), CountAgentChanges());
            var movedOff = AgentPointWriter.SlotsMovedOffBones(state.agentPoints).ToList();

            if (movedOff.Count > 0)
                message += $"\n\n{string.Join(", ", movedOff.Select(point => point.source.name))}: the Slot sits on the bone itself, so it will be moved onto a new child of the bone to keep the offset. Anything referencing that Slot component directly will need pointing at the new one.";

            if (!EditorUtility.DisplayDialog("Save agent hold points", message, "Save", "Cancel"))
                return false;

            AfterSave(AgentPointWriter.Save(agent, state.agentPoints), agent);
            return true;
        }

        // The item as it is after saving, or null when the save was cancelled.
        public Item SaveItem()
        {
            var state = session.State;
            var item = state.item;

            if (item == null)
                return null;

            var message = SaveMessage(item.gameObject, ItemPointWriter.NeedsRestructure(item, state.itemPoints), CountItemChanges());

            if (!EditorUtility.DisplayDialog("Save item hold points", message, "Save", "Cancel"))
                return null;

            var id = GlobalObjectId.GetGlobalObjectIdSlow(item);
            AfterSave(ItemPointWriter.Save(item, state.itemPoints), item.gameObject);

            // A prefab can come back from saving as a new object, so it is found again by its id.
            return item != null ? item : GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as Item;
        }

        // An undone save changed an asset in memory; write the file again so it matches.
        public void ResaveUndoneAssets()
        {
            foreach (var asset in assetsSavedInPlace.Where(asset => asset != null && EditorUtility.IsDirty(asset)).ToList())
                PrefabUtility.SavePrefabAsset(asset);
        }

        void AfterSave(HoldPointSaveResult result, GameObject saved)
        {
            if (result.AssetEditedInPlace != null)
                assetsSavedInPlace.Add(result.AssetEditedInPlace);

            // Edits before a save Undo cannot reverse describe a file that no longer exists.
            if (!result.Undoable)
                session.ClearUndo();

            if (result.Warnings.Count > 0)
                Debug.LogWarning($"Item Setup: saved {saved.name} with warnings:\n{string.Join("\n", result.Warnings)}", saved);
        }

        (int added, int removed, int changed) CountAgentChanges()
        {
            var drafts = session.State.agentPoints;

            return (
                drafts.Count(point => point.IsNew && !point.removed),
                drafts.Count(point => !point.IsNew && point.removed),
                drafts.Count(point => !point.IsNew && !point.removed && !point.SameAs(session.AgentBaseline.FirstOrDefault(read => read.source == point.source))));
        }

        (int added, int removed, int changed) CountItemChanges()
        {
            var drafts = session.State.itemPoints;

            return (
                drafts.Count(point => point.IsNew && !point.removed),
                drafts.Count(point => !point.IsNew && point.removed),
                drafts.Count(point => !point.IsNew && !point.removed && !point.SameAs(session.ItemBaseline.FirstOrDefault(read => read.sourceIndex == point.sourceIndex))));
        }

        internal static string SaveMessage(GameObject target, bool restructure, (int added, int removed, int changed) counts, string what = "hold points")
        {
            var where = EditorUtility.IsPersistent(target)
                ? AssetDatabase.GetAssetPath(target)
                : $"{target.name} in scene {target.scene.name}";

            var parts = new List<string>();

            if (counts.added > 0)
                parts.Add($"{counts.added} added");

            if (counts.removed > 0)
                parts.Add($"{counts.removed} removed");

            if (counts.changed > 0)
                parts.Add($"{counts.changed} changed");

            var message = $"Write {what} ({string.Join(", ", parts)}) to\n\n{where}?";

            if (restructure && EditorUtility.IsPersistent(target))
                message += "\n\nThis adds or removes objects in the prefab, which Undo cannot take back.";

            return message;
        }
    }
}
#endif

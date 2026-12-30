#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    [Serializable]
    internal sealed class AgentPointDraft
    {
        // Undo replaces the draft objects, so drafts are matched by key rather than by reference.
        public string key = NewKey();

        public Slot source;

        public Transform parent;

        // The Slot is on the bone itself; saving an offset or new bone moves it to its own child.
        public bool onParent;

        public string name;
        public int slotType;
        public int itemSizeKey;
        public bool allowSmaller;
        public Vector3 localPosition;
        public Quaternion localRotation = Quaternion.identity;

        // Kept in the list until saved, so undo and save still see it.
        public bool removed;

        public bool IsNew => source == null;

        public bool HasOffset => localPosition.sqrMagnitude > 1e-10f || Quaternion.Angle(localRotation, Quaternion.identity) > 0.01f;

        public static string NewKey() => Guid.NewGuid().ToString("N");

        public AgentPointDraft Clone() => (AgentPointDraft)MemberwiseClone();

        public bool SameAs(AgentPointDraft other)
        {
            return other != null
                && removed == other.removed
                && parent == other.parent
                && onParent == other.onParent
                && name == other.name
                && slotType == other.slotType
                && itemSizeKey == other.itemSizeKey
                && allowSmaller == other.allowSmaller
                && HoldPointDrafts.SamePose(localPosition, localRotation, other.localPosition, other.localRotation);
        }
    }

    [Serializable]
    internal sealed class ItemPointDraft
    {
        public string key = AgentPointDraft.NewKey();

        public int sourceIndex = -1;

        public Transform centre;

        public Transform parent;

        public bool sharesData;

        public string name;
        public int type;
        public Vector3 localPosition;
        public Quaternion localRotation = Quaternion.identity;
        public bool removed;

        public bool IsNew => sourceIndex < 0;

        public bool HasOffset => localPosition.sqrMagnitude > 1e-10f || Quaternion.Angle(localRotation, Quaternion.identity) > 0.01f;

        public ItemPointDraft Clone() => (ItemPointDraft)MemberwiseClone();

        public bool SameAs(ItemPointDraft other)
        {
            return other != null
                && removed == other.removed
                && parent == other.parent
                && name == other.name
                && type == other.type
                && HoldPointDrafts.SamePose(localPosition, localRotation, other.localPosition, other.localRotation);
        }
    }

    // Undo records this rather than the preview copies, which are thrown away and respawned.
    internal sealed class HoldPointDraftState : ScriptableObject
    {
        public GameObject agent;
        public List<AgentPointDraft> agentPoints = new List<AgentPointDraft>();
        public string selectedAgentPoint = "";

        public Item item;
        public List<ItemPointDraft> itemPoints = new List<ItemPointDraft>();
        public string selectedItemPoint = "";

        // Empty: held by the point the slot picks, as at runtime.
        public string heldBy = "";

        public AgentPointDraft SelectedAgentPoint => agentPoints.FirstOrDefault(point => point.key == selectedAgentPoint && !point.removed);

        public ItemPointDraft SelectedItemPoint => itemPoints.FirstOrDefault(point => point.key == selectedItemPoint && !point.removed);

        public IEnumerable<AgentPointDraft> LiveAgentPoints => agentPoints.Where(point => !point.removed);

        public IEnumerable<ItemPointDraft> LiveItemPoints => itemPoints.Where(point => !point.removed);
    }

    internal static class HoldPointDrafts
    {
        const float POSITION_EPSILON = 0.00001f;
        const float ANGLE_EPSILON = 0.01f;

        public static bool SamePose(Vector3 positionA, Quaternion rotationA, Vector3 positionB, Quaternion rotationB)
        {
            return Vector3.Distance(positionA, positionB) <= POSITION_EPSILON
                && Quaternion.Angle(rotationA, rotationB) <= ANGLE_EPSILON;
        }

        public static bool HasOwnObject(Component component)
        {
            var gameObject = component.gameObject;

            return gameObject.transform.childCount == 0
                && gameObject.GetComponents<Component>().All(other => other is Transform || other is Slot);
        }

        public static List<AgentPointDraft> ReadAgent(GameObject agent)
        {
            var drafts = new List<AgentPointDraft>();

            if (agent == null)
                return drafts;

            foreach (var slot in agent.GetComponentsInChildren<Slot>(true))
            {
                var ownObject = HasOwnObject(slot) && slot.transform != agent.transform;
                var draft = new AgentPointDraft
                {
                    source = slot,
                    onParent = !ownObject,
                    parent = ownObject ? slot.transform.parent : slot.transform,
                    name = slot.name,
                    slotType = slot.slotType,
                    itemSizeKey = slot.itemSizeKey,
                    allowSmaller = slot.allowSmaller,
                };

                if (ownObject)
                    slot.transform.GetLocalPositionAndRotation(out draft.localPosition, out draft.localRotation);

                drafts.Add(draft);
            }

            return drafts;
        }

        public static List<ItemPointDraft> ReadItem(Item item)
        {
            var drafts = new List<ItemPointDraft>();

            if (item == null)
                return drafts;

            using var serialized = new SerializedObject(item);
            var services = serialized.FindProperty("poiCollection.services");

            if (services == null || !services.isArray)
                return drafts;

            var dataIds = new List<long>();

            for (int i = 0; i < services.arraySize; i++)
            {
                var data = services.GetArrayElementAtIndex(i).FindPropertyRelative("data");
                dataIds.Add(data != null && data.propertyType == SerializedPropertyType.ManagedReference ? data.managedReferenceId : -1);
            }

            for (int i = 0; i < services.arraySize; i++)
            {
                var data = services.GetArrayElementAtIndex(i).FindPropertyRelative("data");
                var centre = data?.FindPropertyRelative("centre")?.objectReferenceValue as Transform;
                var type = data?.FindPropertyRelative("type")?.intValue ?? 0;
                var owned = centre != null && centre.IsChildOf(item.transform);

                var draft = new ItemPointDraft
                {
                    sourceIndex = i,
                    centre = centre,
                    parent = owned && centre != item.transform ? centre.parent : item.transform,
                    sharesData = dataIds[i] >= 0 && dataIds.Count(id => id == dataIds[i]) > 1,
                    name = centre != null ? centre.name : "Hold Point",
                    type = type,
                };

                if (owned && centre != item.transform)
                    centre.GetLocalPositionAndRotation(out draft.localPosition, out draft.localRotation);

                drafts.Add(draft);
            }

            return drafts;
        }

        public static List<T> CloneAll<T>(IEnumerable<T> drafts, Func<T, T> clone) => drafts.Select(clone).ToList();

        public static bool Unchanged(List<AgentPointDraft> drafts, List<AgentPointDraft> baseline)
        {
            return drafts.Count(draft => !(draft.IsNew && draft.removed)) == baseline.Count
                && drafts.All(draft => draft.IsNew ? draft.removed : draft.SameAs(baseline.FirstOrDefault(read => read.source == draft.source)));
        }

        public static bool Unchanged(List<ItemPointDraft> drafts, List<ItemPointDraft> baseline)
        {
            return drafts.Count(draft => !(draft.IsNew && draft.removed)) == baseline.Count
                && drafts.All(draft => draft.IsNew ? draft.removed : draft.SameAs(baseline.FirstOrDefault(read => read.sourceIndex == draft.sourceIndex)));
        }
    }
}
#endif

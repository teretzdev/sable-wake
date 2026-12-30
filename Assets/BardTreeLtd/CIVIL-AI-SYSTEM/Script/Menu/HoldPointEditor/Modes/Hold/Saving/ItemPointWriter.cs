#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal static class ItemPointWriter
    {
        const string UNDO_NAME = "Save Item Hold Points";

        public static bool NeedsRestructure(Item item, IEnumerable<ItemPointDraft> drafts)
        {
            var list = drafts.ToList();

            return list.Any(draft => draft.IsNew ? !draft.removed : !draft.removed && draft.centre == null && draft.HasOffset)
                || CentresToDelete(item, list).Any();
        }

        public static HoldPointSaveResult Save(Item item, IList<ItemPointDraft> drafts)
        {
            var list = drafts.ToList();
            var deleteSources = CentresToDelete(item, list).ToList();

            using var target = new HoldPointEditTarget(item.gameObject, NeedsRestructure(item, list), UNDO_NAME);
            var result = target.NewResult();

            var targetItem = target.Map(item);
            var work = list.Select(draft => (draft, centre: target.Map(draft.centre), parent: target.Map(draft.parent))).ToList();
            var deletions = deleteSources.Select(target.Map).Where(centre => centre != null).ToList();

            var centres = WriteCentres(target, targetItem, work);
            WritePOIList(target, targetItem, list, centres);

            foreach (var centre in deletions)
                target.Destroy(centre.gameObject);

            return result;
        }

        static Dictionary<ItemPointDraft, Transform> WriteCentres(HoldPointEditTarget target, Item targetItem, List<(ItemPointDraft draft, Transform centre, Transform parent)> work)
        {
            var centres = new Dictionary<ItemPointDraft, Transform>();

            foreach (var (draft, centre, parent) in work)
            {
                if (draft.removed)
                    continue;

                if (centre != null)
                {
                    centres[draft] = centre;

                    target.Record(centre);
                    centre.SetLocalPositionAndRotation(draft.localPosition, draft.localRotation);

                    if (centre.name != draft.name)
                    {
                        target.Record(centre.gameObject);
                        centre.gameObject.name = draft.name;
                    }
                }
                else if (draft.IsNew || draft.HasOffset)
                {
                    centres[draft] = target.CreateChild(parent != null ? parent : targetItem.transform, draft.name, draft.localPosition, draft.localRotation).transform;
                }
            }

            return centres;
        }

        static void WritePOIList(HoldPointEditTarget target, Item targetItem, List<ItemPointDraft> drafts, Dictionary<ItemPointDraft, Transform> centres)
        {
            using var serialized = new SerializedObject(targetItem);
            var collection = serialized.FindProperty("poiCollection");

            if (collection.managedReferenceValue == null)
            {
                collection.managedReferenceValue = new POICollectionService();
                target.Apply(serialized);
                serialized.Update();
            }

            var services = serialized.FindProperty("poiCollection.services");

            foreach (var draft in drafts.Where(draft => !draft.IsNew && !draft.removed && draft.sourceIndex < services.arraySize))
            {
                var element = services.GetArrayElementAtIndex(draft.sourceIndex);
                centres.TryGetValue(draft, out var centre);

                if (draft.sharesData)
                {
                    // Replaced rather than edited: the data is another POI's too.
                    element.managedReferenceValue = NewPOIService(draft.type, centre);
                    continue;
                }

                element.FindPropertyRelative("data.type").intValue = draft.type;

                if (centre != null)
                    element.FindPropertyRelative("data.centre").objectReferenceValue = centre;
            }

            foreach (var draft in drafts.Where(draft => draft.IsNew && !draft.removed))
            {
                services.arraySize++;
                services.GetArrayElementAtIndex(services.arraySize - 1).managedReferenceValue = NewPOIService(draft.type, centres[draft]);
            }

            foreach (var index in drafts.Where(draft => !draft.IsNew && draft.removed).Select(draft => draft.sourceIndex).OrderByDescending(index => index))
            {
                if (index < services.arraySize)
                    services.DeleteArrayElementAtIndex(index);
            }

            target.Apply(serialized);
        }

        static IEnumerable<Transform> CentresToDelete(Item item, List<ItemPointDraft> drafts)
        {
            if (item == null)
                yield break;

            var stillUsed = new HashSet<Transform>(drafts.Where(draft => !draft.removed && draft.centre != null).Select(draft => draft.centre));

            foreach (var centre in ActionPOICentres(item))
                stillUsed.Add(centre);

            stillUsed.Add(item.handlePoint);
            stillUsed.Add(item.storagePoint);
            stillUsed.Add(item.useSpot);

            foreach (var centre in drafts.Where(draft => !draft.IsNew && draft.removed && draft.centre != null).Select(draft => draft.centre).Distinct())
            {
                if (centre == item.transform || stillUsed.Contains(centre) || !centre.IsChildOf(item.transform))
                    continue;

                if (centre.childCount == 0 && centre.GetComponents<Component>().Length == 1)
                    yield return centre;
            }
        }

        static IEnumerable<Transform> ActionPOICentres(Item item)
        {
            using var serialized = new SerializedObject(item);
            var services = serialized.FindProperty("poiActionCollection.services");

            if (services == null || !services.isArray)
                yield break;

            for (int i = 0; i < services.arraySize; i++)
            {
                if (services.GetArrayElementAtIndex(i).FindPropertyRelative("data.centre")?.objectReferenceValue is Transform centre)
                    yield return centre;
            }
        }

        static POIService NewPOIService(int type, Transform centre)
        {
            var poi = new POI();
            poi.SetType(type);
            poi.SetPosition(centre);
            return new POIService(poi);
        }
    }
}
#endif

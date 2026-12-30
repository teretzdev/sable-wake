#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    /// <summary>
    /// Replaces hand-built example items with the shipped prefabs, keeping the workplace
    /// that owns them pointing at the replacement.
    /// </summary>
    /// <remarks>
    /// The older example scenes were authored before the item prefabs existed: they put the
    /// Item component on a "Use Spot" child of a plain visual root, so an action that names
    /// a POI finds nothing on them and an agent walks into the item's centre instead of
    /// standing beside it. The prefabs carry the Item on the root with their POIs, handle
    /// points and animation groups, so swapping is what makes those items behave.
    ///
    /// Ownership is the part that has to survive: a workplace holds its items as a
    /// serialised list of Item references, and destroying the old object would leave a hole
    /// in that list rather than a usable item. Each replacement is written back over the
    /// entry it replaces, so list order - which zone and route actions index by position -
    /// is preserved.
    /// </remarks>
    public static class ExampleItemPrefabUpgrade
    {
        const string ItemPrefabFolder = "Assets/BardTreeLtd/CIVIL-AI-SYSTEM/Examples/Prefab/Item";

        /// <summary>
        /// Item name key to the prefab that should stand in for it.
        /// </summary>
        /// <remarks>
        /// Keyed on the numeric name key rather than a GameObject name: behaviour trees match
        /// items on that key, and it is the only part of a hand-built item guaranteed to mean
        /// the same thing as the prefab. Add a row here when a new example prefab is made.
        /// </remarks>
        static readonly (int NameKey, string PrefabPath)[] Replacements =
        {
            (15, ItemPrefabFolder + "/Tree.prefab"),
            (17, ItemPrefabFolder + "/Saw.prefab"),
        };

        [MenuItem("BardTreeLtd/Civil AI/Examples/Upgrade Example Items To Prefabs", false, 210)]
        static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var swapped = 0;
            var alreadyPrefabs = 0;
            var failed = 0;

            var buildings = Object.FindObjectsByType<BuildingService>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var building in buildings)
            {
                if (building.GetCurrentType() != BUILDING_TYPE.WORKPLACE)
                    continue;

                // Passing no search returns the workplace's own list, so entries are written
                // back in place and the list keeps both its contents and its order.
                List<Item> items = building.GetItems();

                if (items == null || items.Count == 0)
                    continue;

                var touched = false;

                for (var index = 0; index < items.Count; index++)
                {
                    var item = items[index];

                    if (item == null)
                        continue;

                    if (!TryGetPrefab(item.GetNameKey(), out var prefab, out var prefabPath))
                        continue;

                    var target = ReplacementRoot(item, prefab);

                    if (IsInstanceOf(target, prefabPath))
                    {
                        alreadyPrefabs++;
                        continue;
                    }

                    var replacement = Replace(target, prefab, prefabPath);

                    if (replacement == null)
                    {
                        failed++;
                        continue;
                    }

                    Undo.RecordObject(building, "Upgrade Example Items");
                    items[index] = replacement;
                    touched = true;
                    swapped++;
                }

                if (!touched)
                    continue;

                building.SetItems(items);
                EditorUtility.SetDirty(building);
            }

            if (swapped > 0)
                EditorSceneManager.MarkSceneDirty(scene);

            Debug.Log(
                $"Example item upgrade on '{scene.name}': {swapped} swapped for prefabs, "
                + $"{alreadyPrefabs} already prefab instances, {failed} failed."
                + (swapped > 0 ? " Save the scene to keep the change." : string.Empty));
        }

        static bool TryGetPrefab(int nameKey, out GameObject prefab, out string prefabPath)
        {
            for (var index = 0; index < Replacements.Length; index++)
            {
                if (Replacements[index].NameKey != nameKey)
                    continue;

                prefabPath = Replacements[index].PrefabPath;
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

                if (prefab == null)
                    Debug.LogWarning($"Example item prefab not found at '{prefabPath}'; name key {nameKey} left alone.");

                return prefab != null;
            }

            prefab = null;
            prefabPath = null;
            return false;
        }

        /// <summary>
        /// The object the prefab stands in for.
        /// </summary>
        /// <remarks>
        /// The prefabs carry their Item on the root, while the hand-built items put it on a
        /// use-spot child of a visual root that holds the mesh. Replacing only the component's
        /// own object would leave that mesh behind as an orphan, so when the parent is the
        /// visual root the whole group is swapped. Matched on the parent's name against the
        /// prefab's, since Unity's duplicate suffix is the only difference between them.
        /// </remarks>
        static GameObject ReplacementRoot(Item item, GameObject prefab)
        {
            var parent = item.transform.parent;

            if (parent != null && StripDuplicateSuffix(parent.name) == prefab.name)
                return parent.gameObject;

            return item.gameObject;
        }

        static string StripDuplicateSuffix(string name)
        {
            var open = name.LastIndexOf(" (", System.StringComparison.Ordinal);

            if (open < 0 || !name.EndsWith(")", System.StringComparison.Ordinal))
                return name;

            return name.Substring(0, open);
        }

        static bool IsInstanceOf(GameObject candidate, string prefabPath)
        {
            var root = PrefabUtility.GetNearestPrefabInstanceRoot(candidate);

            if (root == null)
                return false;

            return PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root) == prefabPath;
        }

        /// <summary>
        /// Instantiates the prefab in the old object's place - same parent, same local pose,
        /// same sibling index - and returns the Item it carries.
        /// </summary>
        /// <remarks>
        /// The pose is copied rather than the world position assigned: these items sit under
        /// rotated workplace roots, so going through world space would round-trip the rotation
        /// and drift them off their marks.
        /// </remarks>
        static Item Replace(GameObject old, GameObject prefab, string prefabPath)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, old.transform.parent);

            if (instance == null)
            {
                Debug.LogWarning($"Could not instantiate '{prefabPath}' in place of {old.name}.", old);
                return null;
            }

            Undo.RegisterCreatedObjectUndo(instance, "Upgrade Example Items");

            instance.name = old.name;
            instance.transform.localPosition = old.transform.localPosition;
            instance.transform.localRotation = old.transform.localRotation;
            instance.transform.localScale = old.transform.localScale;
            instance.transform.SetSiblingIndex(old.transform.GetSiblingIndex());

            var replacement = instance.GetComponentInChildren<Item>(true);

            if (replacement == null)
            {
                Debug.LogWarning($"Prefab '{prefabPath}' carries no Item component; {old.name} left alone.", old);
                Undo.DestroyObjectImmediate(instance);
                return null;
            }

            Undo.DestroyObjectImmediate(old);
            return replacement;
        }
    }
}
#endif

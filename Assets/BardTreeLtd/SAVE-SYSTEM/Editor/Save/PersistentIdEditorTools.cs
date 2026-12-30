#if UNITY_EDITOR
using BardTreeLtd.SaveSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.SaveSystem.Editor
{
    public static class PersistentIdEditorTools
    {
        [MenuItem("BardTreeLtd/Save/Validate Persistent IDs")]
        public static void ValidatePersistentIds()
        {
            var persistentIds = Object.FindObjectsByType<PersistentId>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(entry => entry != null && entry.gameObject.scene.IsValid())
                .ToArray();
            var missingIds = persistentIds.Where(entry => !entry.HasValue).ToArray();
            var duplicates = new Dictionary<string, List<PersistentId>>();

            for (var i = 0; i < persistentIds.Length; i++)
            {
                var persistentId = persistentIds[i];
                if (!persistentId.HasValue)
                    continue;

                if (!duplicates.TryGetValue(persistentId.Id, out var entries))
                {
                    entries = new List<PersistentId>();
                    duplicates[persistentId.Id] = entries;
                }

                entries.Add(persistentId);
            }

            foreach (var missingId in missingIds)
                Debug.LogWarning($"PersistentId is missing on '{missingId.name}'.", missingId);

            foreach (var duplicate in duplicates.Where(entry => entry.Value.Count > 1))
            {
                Debug.LogWarning(
                    $"Duplicate PersistentId '{duplicate.Key}' found on: {string.Join(", ", duplicate.Value.Select(entry => entry.name))}",
                    duplicate.Value[0]);
            }

            if (missingIds.Length == 0 && duplicates.All(entry => entry.Value.Count == 1))
                Debug.Log("PersistentId validation completed successfully. No missing or duplicate ids were found.");
        }
    }
}
#endif

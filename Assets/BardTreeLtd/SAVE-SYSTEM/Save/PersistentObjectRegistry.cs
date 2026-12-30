using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.SaveSystem
{
    public sealed class PersistentObjectRegistry : ISaveReferenceResolver
    {
        static readonly PersistentObjectRegistry shared = new PersistentObjectRegistry();
        readonly Dictionary<string, List<PersistentId>> objectsById = new Dictionary<string, List<PersistentId>>(StringComparer.Ordinal);

        public static PersistentObjectRegistry Shared => shared;

        public void Register(PersistentId persistentId)
        {
            if (persistentId == null || string.IsNullOrWhiteSpace(persistentId.Id))
                return;

            var id = persistentId.Id.Trim();
            if (!objectsById.TryGetValue(id, out var entries))
            {
                entries = new List<PersistentId>();
                objectsById[id] = entries;
            }

            entries.RemoveAll(IsDeadEntry);

            if (!entries.Contains(persistentId))
                entries.Add(persistentId);

            if (entries.Count > 1)
                Debug.LogWarning($"Duplicate PersistentId detected for '{id}'. Save references to this id are ambiguous.", persistentId);
        }

        public void Unregister(PersistentId persistentId, string knownId = null)
        {
            if (persistentId == null)
                return;

            var id = string.IsNullOrWhiteSpace(knownId) ? persistentId.Id : knownId;
            if (string.IsNullOrWhiteSpace(id) || !objectsById.TryGetValue(id.Trim(), out var entries))
                return;

            entries.RemoveAll(entry => IsDeadEntry(entry) || entry == persistentId);
            if (entries.Count == 0)
                objectsById.Remove(id.Trim());
        }

        public bool HasDuplicate(string persistentId)
        {
            return TryGetLiveEntries(persistentId, out var entries) && entries.Count > 1;
        }

        public string[] GetDuplicateIds()
        {
            return objectsById
                .Where(entry => GetLiveEntryCount(entry.Value) > 1)
                .Select(entry => entry.Key)
                .OrderBy(entry => entry, StringComparer.Ordinal)
                .ToArray();
        }

        public T Resolve<T>(string persistentId) where T : class
        {
            if (!TryGetLiveEntries(persistentId, out var entries))
                return null;

            for (var i = 0; i < entries.Count; i++)
            {
                var resolved = Resolve<T>(entries[i]);
                if (resolved != null)
                    return resolved;
            }

            return null;
        }

        static T Resolve<T>(PersistentId persistentId) where T : class
        {
            if (persistentId == null)
                return null;

            if (persistentId is T typedPersistentObject)
                return typedPersistentObject;

            if (typeof(T) == typeof(GameObject))
                return persistentId.gameObject as T;

            if (persistentId.TryGetComponent(typeof(T), out var component))
                return component as T;

            return persistentId.GetComponents<MonoBehaviour>().OfType<T>().FirstOrDefault();
        }

        bool TryGetLiveEntries(string persistentId, out List<PersistentId> liveEntries)
        {
            liveEntries = null;

            if (string.IsNullOrWhiteSpace(persistentId))
                return false;

            var normalizedId = persistentId.Trim();
            if (!objectsById.TryGetValue(normalizedId, out var entries))
                return false;

            entries.RemoveAll(IsDeadEntry);
            if (entries.Count == 0)
            {
                objectsById.Remove(normalizedId);
                return false;
            }

            liveEntries = entries;
            return true;
        }

        static int GetLiveEntryCount(List<PersistentId> entries)
        {
            if (entries == null)
                return 0;

            entries.RemoveAll(IsDeadEntry);
            return entries.Count;
        }

        static bool IsDeadEntry(PersistentId persistentId)
        {
            return persistentId == null || persistentId.gameObject == null;
        }
    }
}

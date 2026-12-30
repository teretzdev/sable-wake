using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Utils.Base
{
    // The inspector edits only the key list, so a deleted or moved row leaves the hidden id list out of step with it.
    internal static class StringIntRows
    {
        public static void Reconcile(List<string> keys, List<int> values, IReadOnlyList<string> lastKeys, IReadOnlyList<int> lastValues)
        {
            var grown = keys.Count > values.Count;
            var ids = OnlyKeysEdited(values, lastKeys, lastValues)
                ? MatchByKey(keys, lastKeys, lastValues)
                : MatchByPosition(keys, values);

            FillMissing(keys, ids, grown, NextId(ids, values));

            values.Clear();
            values.AddRange(ids.Select(id => id.Value));
        }

        static bool OnlyKeysEdited(List<int> values, IReadOnlyList<string> lastKeys, IReadOnlyList<int> lastValues)
        {
            return lastKeys.Count > 0 && values.SequenceEqual(lastValues);
        }

        static int?[] MatchByPosition(List<string> keys, List<int> values)
        {
            var ids = new int?[keys.Count];

            for (var i = 0; i < Math.Min(keys.Count, values.Count); i++)
                ids[i] = values[i];

            return ids;
        }

        static int?[] MatchByKey(List<string> keys, IReadOnlyList<string> lastKeys, IReadOnlyList<int> lastValues)
        {
            var ids = new int?[keys.Count];
            var claimed = new bool[lastKeys.Count];

            for (var i = 0; i < keys.Count; i++)
            {
                var row = FindUnclaimed(keys[i], i, lastKeys, claimed);

                if (row < 0)
                    continue;

                claimed[row] = true;
                ids[i] = lastValues[row];
            }

            if (keys.Count != lastKeys.Count)
                return ids;

            // Same length with a key no row had before is a rename, which keeps the id of the row it replaced.
            for (var i = 0; i < keys.Count; i++)
            {
                if (ids[i] == null && !claimed[i])
                    ids[i] = lastValues[i];
            }

            return ids;
        }

        static int FindUnclaimed(string key, int preferred, IReadOnlyList<string> lastKeys, bool[] claimed)
        {
            if (preferred < lastKeys.Count && !claimed[preferred] && lastKeys[preferred] == key)
                return preferred;

            for (var row = 0; row < lastKeys.Count; row++)
            {
                if (!claimed[row] && lastKeys[row] == key)
                    return row;
            }

            return -1;
        }

        static int NextId(int?[] ids, List<int> values)
        {
            var used = ids.Where(id => id != null).Select(id => id.Value).Concat(values);

            return used.DefaultIfEmpty(-1).Max() + 1;
        }

        static void FillMissing(List<string> keys, int?[] ids, bool grown, int nextId)
        {
            for (var i = 0; i < keys.Count; i++)
            {
                if (ids[i] != null)
                    continue;

                ids[i] = nextId++;

                // The inspector's add button copies the last row, so a new row starts under a placeholder name.
                if (grown && (string.IsNullOrEmpty(keys[i]) || keys.IndexOf(keys[i]) != i))
                    keys[i] = Guid.NewGuid().ToString();
            }
        }
    }
}

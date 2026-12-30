using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    // Registered entries are read at use time and replace a built-in with the same key, so leaving Play Mode still leaves the built-ins.
    public sealed class KeyedOverrideLookup<T> where T : class
    {
        readonly IReadOnlyList<T> builtIn;
        readonly Func<T, string> keyOf;
        readonly IServiceRegistry registry;

        public KeyedOverrideLookup(IReadOnlyList<T> builtIn, Func<T, string> keyOf, IServiceRegistry registry = null)
        {
            this.builtIn = builtIn ?? Array.Empty<T>();
            this.keyOf = keyOf ?? throw new ArgumentNullException(nameof(keyOf));
            this.registry = registry;
        }

        public IReadOnlyList<T> All()
        {
            var all = new List<T>();
            AddUnlessKeyTaken(all, registry?.GetAll<T>());
            AddUnlessKeyTaken(all, builtIn);
            return all;
        }

        public bool TryGet(string key, out T item)
        {
            item = null;
            if (string.IsNullOrWhiteSpace(key))
                return false;

            return TryFind(registry?.GetAll<T>(), key, out item) || TryFind(builtIn, key, out item);
        }

        public static int IndexOf(IReadOnlyList<T> items, string key, Func<T, string> keyOf)
        {
            for (var i = 0; items != null && i < items.Count; i++)
            {
                if (items[i] != null && KeysMatch(keyOf(items[i]), key))
                    return i;
            }

            return -1;
        }

        public static bool KeysMatch(string left, string right)
        {
            return string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        bool TryFind(IReadOnlyList<T> items, string key, out T item)
        {
            var index = IndexOf(items, key, keyOf);
            item = index >= 0 ? items[index] : null;
            return index >= 0;
        }

        void AddUnlessKeyTaken(List<T> all, IReadOnlyList<T> candidates)
        {
            for (var i = 0; candidates != null && i < candidates.Count; i++)
            {
                if (candidates[i] != null && IndexOf(all, keyOf(candidates[i]), keyOf) < 0)
                    all.Add(candidates[i]);
            }
        }
    }
}

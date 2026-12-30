using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base
{
    [Serializable]
    public class StringIntDictionaryCollection : Dictionary<string, int>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<string> _keys = new();
        [SerializeField, HideInInspector] private List<int> _values = new();

        // Rows whose key repeats an earlier one, which the inspector produces on the way to typing a longer name.
        readonly List<(int index, string key, int value)> repeatedRows = new();
        readonly List<string> lastKeys = new();
        readonly List<int> lastValues = new();

        public StringIntDictionaryCollection(Dictionary<string, int> keyValues = null)
        {
            if (keyValues == null)
                return;

            foreach (var entry in keyValues)
            {
                Add(entry.Key, entry.Value);
            }
        }

        public void OnBeforeSerialize()
        {
            _keys.Clear();
            _values.Clear();

            foreach (var kvp in this)
            {
                _keys.Add(kvp.Key);
                _values.Add(kvp.Value);
            }

            foreach (var row in repeatedRows)
            {
                var index = Math.Min(row.index, _keys.Count);

                _keys.Insert(index, row.key);
                _values.Insert(index, row.value);
            }

            RememberRows();
        }

        public void OnAfterDeserialize()
        {
            Clear();
            repeatedRows.Clear();

            StringIntRows.Reconcile(_keys, _values, lastKeys, lastValues);

            for (var i = 0; i != _keys.Count; i++)
            {
                if (!TryAdd(_keys[i], _values[i]))
                    repeatedRows.Add((i, _keys[i], _values[i]));
            }

            RememberRows();
        }

        void RememberRows()
        {
            lastKeys.Clear();
            lastKeys.AddRange(_keys);
            lastValues.Clear();
            lastValues.AddRange(_values);
        }
    }
}

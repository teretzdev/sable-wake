using BardTreeLtd.CivilAiSystem.Common.POISystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory
{
    [Serializable]
    public class POITypeGroupCollectionSerializer : Dictionary<string, POITypeCollection>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<string> _keys = new();
        [SerializeField] private List<POITypeCollection> _values = new();

        public POITypeGroupCollectionSerializer(Dictionary<string, POITypeCollection> keyValues = null)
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
        }

        public void OnAfterDeserialize()
        {
            Clear();

            AutoGenerateMissingDictionaryValues();

            for (var i = 0; i != Math.Min(_keys.Count, _values.Count); i++)
            {
                Add(_keys[i], _values[i]);
            }
        }

        void AutoGenerateMissingDictionaryValues()
        {
            keysGivenValues();
            valuesGivenValues();
        }

        void keysGivenValues()
        {
            int difference = _keys.Count - _values.Count;

            if (difference < 0)
            {
                _values.RemoveAt(_values.Count - 1);
            }

            for (int i = 0; i < difference; i++)
            {
                _keys.RemoveAt(_keys.Count - 1);
                _keys.Add(Guid.NewGuid().ToString());
                _values.Add(null);
            }
        }

        void valuesGivenValues()
        {
            int difference = _values.Count - _keys.Count;

            for (int i = 0; i < difference; i++)
            {
                _values.RemoveAt(_values.Count - 1);
                _values.Add(null);
                _keys.Add(Guid.NewGuid().ToString());
            }
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer
{
    [Serializable]
    public class DictionaryJob : Dictionary<string, Job>, ISerializationCallbackReceiver
    {
        [HideInInspector][SerializeField] private List<string> _keys = new List<string>();
        [SerializeField] private List<Job> _values = new List<Job>();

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

            for (var i = 0; i != Math.Min(_keys.Count, _values.Count); i++)
            {
                Add(_keys[i], _values[i]);
            }
        }
    }
}
using System;
using UnityEngine;

namespace BardTreeLtd.SaveSystem
{
    public sealed class JsonSaveSerializer : ISaveSerializer
    {
        public string Serialize(object value, Type type, bool prettyPrint = false)
        {
            if (value == null || type == null)
                return string.Empty;

            return JsonUtility.ToJson(value, prettyPrint);
        }

        public object Deserialize(string json, Type type)
        {
            if (string.IsNullOrWhiteSpace(json) || type == null)
                return null;

            return JsonUtility.FromJson(json, type);
        }

        public T Deserialize<T>(string json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonUtility.FromJson<T>(json);
        }
    }
}

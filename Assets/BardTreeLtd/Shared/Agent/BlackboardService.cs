using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Agent
{
    public sealed class BlackboardService : IBlackboardService
    {
        readonly Dictionary<BlackboardScope, Dictionary<string, object>> values = new Dictionary<BlackboardScope, Dictionary<string, object>>();

        public bool Has(BlackboardScope scope, string key)
        {
            return !string.IsNullOrWhiteSpace(key)
                && GetScopeValues(scope).ContainsKey(key);
        }

        public bool Remove(BlackboardScope scope, string key)
        {
            return !string.IsNullOrWhiteSpace(key)
                && GetScopeValues(scope).Remove(key);
        }

        public bool TryGetBool(BlackboardScope scope, string key, out bool value)
        {
            value = default;

            if (!TryGetValue(scope, key, out var candidate) || candidate is not bool typedValue)
                return false;

            value = typedValue;
            return true;
        }

        public bool TryGetInt(BlackboardScope scope, string key, out int value)
        {
            value = default;

            if (!TryGetValue(scope, key, out var candidate) || candidate is not int typedValue)
                return false;

            value = typedValue;
            return true;
        }

        public bool TryGetFloat(BlackboardScope scope, string key, out float value)
        {
            value = default;

            if (!TryGetValue(scope, key, out var candidate) || candidate is not float typedValue)
                return false;

            value = typedValue;
            return true;
        }

        public bool TryGetString(BlackboardScope scope, string key, out string value)
        {
            value = default;

            if (!TryGetValue(scope, key, out var candidate) || candidate is not string typedValue)
                return false;

            value = typedValue;
            return true;
        }

        public void SetBool(BlackboardScope scope, string key, bool value)
        {
            Set(scope, key, value);
        }

        public void SetInt(BlackboardScope scope, string key, int value)
        {
            Set(scope, key, value);
        }

        public void SetFloat(BlackboardScope scope, string key, float value)
        {
            Set(scope, key, value);
        }

        public void SetString(BlackboardScope scope, string key, string value)
        {
            Set(scope, key, value);
        }

        public void Increment(BlackboardScope scope, string key, int amount = 1)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            TryGetInt(scope, key, out var currentValue);
            GetScopeValues(scope)[key] = currentValue + amount;
        }

        public void ClearScope(BlackboardScope scope)
        {
            GetScopeValues(scope).Clear();
        }

        public BlackboardValueSnapshot[] GetSnapshot(BlackboardScope scope)
        {
            return GetScopeValues(scope)
                .Select(entry => CreateSnapshot(scope, entry.Key, entry.Value))
                .Where(entry => entry != null)
                .ToArray();
        }

        bool TryGetValue(BlackboardScope scope, string key, out object value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(key))
                return false;

            return GetScopeValues(scope).TryGetValue(key, out value);
        }

        void Set(BlackboardScope scope, string key, object value)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            GetScopeValues(scope)[key] = value;
        }

        Dictionary<string, object> GetScopeValues(BlackboardScope scope)
        {
            if (!values.TryGetValue(scope, out var scopedValues))
            {
                scopedValues = new Dictionary<string, object>();
                values[scope] = scopedValues;
            }

            return scopedValues;
        }

        static BlackboardValueSnapshot CreateSnapshot(BlackboardScope scope, string key, object value)
        {
            if (value is bool boolValue)
            {
                return new BlackboardValueSnapshot
                {
                    scope = scope,
                    key = key,
                    valueType = BlackboardValueType.Bool,
                    boolValue = boolValue,
                };
            }

            if (value is int intValue)
            {
                return new BlackboardValueSnapshot
                {
                    scope = scope,
                    key = key,
                    valueType = BlackboardValueType.Int,
                    intValue = intValue,
                };
            }

            if (value is float floatValue)
            {
                return new BlackboardValueSnapshot
                {
                    scope = scope,
                    key = key,
                    valueType = BlackboardValueType.Float,
                    floatValue = floatValue,
                };
            }

            if (value is string stringValue)
            {
                return new BlackboardValueSnapshot
                {
                    scope = scope,
                    key = key,
                    valueType = BlackboardValueType.String,
                    stringValue = stringValue,
                };
            }

            return null;
        }
    }
}

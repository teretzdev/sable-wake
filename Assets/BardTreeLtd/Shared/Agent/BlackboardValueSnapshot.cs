using System;

namespace BardTreeLtd.Shared.Agent
{
    [Serializable]
    public class BlackboardValueSnapshot
    {
        public BlackboardScope scope;
        public string key;
        public BlackboardValueType valueType;
        public bool boolValue;
        public int intValue;
        public float floatValue;
        public string stringValue;

        public string GetDisplayValue()
        {
            switch (valueType)
            {
                case BlackboardValueType.Bool:
                    return boolValue.ToString();
                case BlackboardValueType.Int:
                    return intValue.ToString();
                case BlackboardValueType.Float:
                    return floatValue.ToString("0.###");
                case BlackboardValueType.String:
                    return stringValue ?? string.Empty;
                default:
                    return string.Empty;
            }
        }
    }
}

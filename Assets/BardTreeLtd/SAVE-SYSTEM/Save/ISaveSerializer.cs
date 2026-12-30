using System;

namespace BardTreeLtd.SaveSystem
{
    public interface ISaveSerializer
    {
        string Serialize(object value, Type type, bool prettyPrint = false);
        object Deserialize(string json, Type type);
        T Deserialize<T>(string json) where T : class;
    }
}

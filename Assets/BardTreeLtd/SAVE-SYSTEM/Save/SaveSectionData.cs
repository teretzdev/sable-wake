using System;

namespace BardTreeLtd.SaveSystem
{
    [Serializable]
    public sealed class SaveSectionData
    {
        public string key;
        public int version;
        public string payloadJson;
    }
}

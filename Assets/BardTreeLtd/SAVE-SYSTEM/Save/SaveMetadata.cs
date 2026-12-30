using System;

namespace BardTreeLtd.SaveSystem
{
    [Serializable]
    public sealed class SaveMetadata
    {
        public string slotId;
        public string sceneId;
        public string createdAtUtc;
        public string updatedAtUtc;
        public int saveFormatVersion;
    }
}

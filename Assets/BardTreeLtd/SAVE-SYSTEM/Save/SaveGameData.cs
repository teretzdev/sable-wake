using System;
using System.Collections.Generic;

namespace BardTreeLtd.SaveSystem
{
    [Serializable]
    public sealed class SaveGameData
    {
        public SaveMetadata metadata = new SaveMetadata();
        public List<SaveSectionData> sections = new List<SaveSectionData>();
    }
}

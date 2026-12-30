using System;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    [Serializable]
    public class BarkNodeSettings
    {
        public bool blockBarks;

        public bool HasAnyOverride()
        {
            return blockBarks;
        }
    }
}

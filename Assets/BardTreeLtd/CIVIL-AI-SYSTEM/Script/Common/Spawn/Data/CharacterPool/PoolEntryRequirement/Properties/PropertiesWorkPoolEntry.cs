using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class PropertiesWorkPoolEntry : Properties
    {
        /// <summary>Legacy fallback: the role's position in the Job List. See <see cref="id"/>.</summary>
        public int value;

        /// <summary>The role's stable id. Empty on requirements authored before role ids existed.</summary>
        public string id;

        public PropertiesWorkPoolEntry(int value) : this(null, value)
        {
        }

        public PropertiesWorkPoolEntry(string id, int value)
        {
            this.id = id;
            this.value = value;
        }
    }
}

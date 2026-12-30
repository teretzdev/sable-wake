using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class WorkPoolEntryRequirement : PoolEntryRequirement, IPoolEntryRequirement
    {
        [SerializeField] int workBehaviourType;
        [SerializeField] string workBehaviourId;

        /// <summary>
        /// Required because this is a ScriptableObject: declaring the constructors below removes
        /// the implicit default one, and ScriptableObject.CreateInstance -- which is how the pool
        /// editor and every shipped requirement asset actually build one -- needs it.
        /// </summary>
        public WorkPoolEntryRequirement()
        {
        }

        public WorkPoolEntryRequirement(int workBehaviourType) : this(null, workBehaviourType)
        {
        }

        public WorkPoolEntryRequirement(string workBehaviourId, int workBehaviourType)
        {
            this.workBehaviourId = workBehaviourId;
            this.workBehaviourType = workBehaviourType;
        }

        public override bool IsMet(ICharacterRequirement characterRequirement)
        {
            if(characterRequirement == null) 
                return true;

            var requiredId = characterRequirement.GetBehaviourSubTypeId(Behaviour.Utils.BehaviourType.Work);

            // Ids only decide when both sides carry one. The shipped requirement assets hold an
            // index and nothing else, so an id-only comparison would stop them matching anything.
            if (!string.IsNullOrEmpty(workBehaviourId) && !string.IsNullOrEmpty(requiredId))
                return string.Equals(workBehaviourId, requiredId, StringComparison.Ordinal);

            var valueNeeded = characterRequirement.GetBehaviourSubType(Behaviour.Utils.BehaviourType.Work);

            if(workBehaviourType == valueNeeded)
                return true;

            return false;
        }

        public override void Set(Properties value)
        {
            var props = (PropertiesWorkPoolEntry)value;

            if (props == null)
                return;

            workBehaviourType = props.value;
            workBehaviourId = props.id;
        }

        public override Properties Get()
        {
            return new PropertiesWorkPoolEntry(workBehaviourId, workBehaviourType);
        }
    }
}

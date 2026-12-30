using BardTreeLtd.CivilAiSystem.Behaviour.Utils;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class CharacterRequirement : ICharacterRequirement
    {
        readonly int workBehaviourType;
        readonly string workBehaviourId;

        public CharacterRequirement(int workBehaviour) : this(null, workBehaviour)
        {
        }

        public CharacterRequirement(string workBehaviourId, int workBehaviour)
        {
            this.workBehaviourId = workBehaviourId;
            workBehaviourType = workBehaviour;
        }

        public int? GetBehaviourSubType(BehaviourType behaviourType)
        {
            switch(behaviourType)
            {
                case BehaviourType.Work:
                    return workBehaviourType;
                case BehaviourType.Need:
                    return null;
                default:
                    throw new System.NotSupportedException($"{behaviourType} is not supported in chracterRequirement");
            }
        }

        public string GetBehaviourSubTypeId(BehaviourType behaviourType)
        {
            switch (behaviourType)
            {
                case BehaviourType.Work:
                    return workBehaviourId;
                case BehaviourType.Need:
                    return null;
                default:
                    throw new System.NotSupportedException($"{behaviourType} is not supported in chracterRequirement");
            }
        }
    }
}

using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    public abstract class SenseDefinition : ScriptableObject, ISenseDefinition
    {
        public abstract bool CanPerceive(IAgentService observer, IAgentService target);

        public abstract float MaxRange { get; }
    }
}

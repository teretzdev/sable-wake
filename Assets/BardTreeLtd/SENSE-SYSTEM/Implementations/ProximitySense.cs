using BardTreeLtd.SenseSystem.Debug;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    [CreateAssetMenu(fileName = "ProximitySense", menuName = "BardTreeLtd/Sense/Proximity", order = 1)]
    public sealed class ProximitySense : SenseDefinition, ISenseDebugInfo
    {
        [SerializeField] float maxDistance = 5f;

        public override float MaxRange => maxDistance;
        public float MaxDistance => maxDistance;

        SenseDebugShape ISenseDebugInfo.Shape => SenseDebugShape.Sphere;
        float ISenseDebugInfo.DebugRange => maxDistance;
        float ISenseDebugInfo.DebugHalfAngle => 0f;
        Color ISenseDebugInfo.DebugColor => new Color(0.29f, 0.56f, 0.43f);

        public override bool CanPerceive(IAgentService observer, IAgentService target)
        {
            var offset = observer.transform.position - target.transform.position;
            return offset.sqrMagnitude <= maxDistance * maxDistance;
        }
    }
}

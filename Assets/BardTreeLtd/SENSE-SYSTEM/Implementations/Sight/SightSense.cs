using BardTreeLtd.SenseSystem.Debug;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    [CreateAssetMenu(fileName = "SightSense", menuName = "BardTreeLtd/Sense/Sight", order = 2)]
    public sealed class SightSense : SenseDefinition, ISenseDebugInfo
    {
        [SerializeField] float maxDistance = 10f;
        [SerializeField] float fovHalfAngle = 60f;
        [SerializeField] bool requireLineOfSight;
        [SerializeField] LayerMask obstacleMask;
        [SerializeReference] ILineOfSightStrategy losStrategy;

        public override float MaxRange => maxDistance;
        public float FovHalfAngle => fovHalfAngle;
        public bool RequireLineOfSight => requireLineOfSight;

        SenseDebugShape ISenseDebugInfo.Shape => SenseDebugShape.Cone;
        float ISenseDebugInfo.DebugRange => maxDistance;
        float ISenseDebugInfo.DebugHalfAngle => fovHalfAngle;
        Color ISenseDebugInfo.DebugColor => new Color(0.24f, 0.49f, 0.65f);

        public override bool CanPerceive(IAgentService observer, IAgentService target)
        {
            var direction = target.transform.position - observer.transform.position;

            if (direction.sqrMagnitude > maxDistance * maxDistance)
                return false;

            if (Vector3.Angle(observer.transform.forward, direction) > fovHalfAngle)
                return false;

            if (requireLineOfSight && losStrategy != null)
                return losStrategy.HasLineOfSight(observer.transform.position, target.transform.position, obstacleMask);

            return true;
        }
    }
}

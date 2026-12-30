using BardTreeLtd.SenseSystem.Debug;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    [CreateAssetMenu(fileName = "EavesdropSense", menuName = "BardTreeLtd/Sense/Eavesdrop", order = 3)]
    public sealed class EavesdropSense : SenseDefinition, ISenseDebugInfo
    {
        [SerializeField] float hearingRadius = 8f;

        public override float MaxRange => hearingRadius;
        public float HearingRadius => hearingRadius;

        SenseDebugShape ISenseDebugInfo.Shape => SenseDebugShape.Sphere;
        float ISenseDebugInfo.DebugRange => hearingRadius;
        float ISenseDebugInfo.DebugHalfAngle => 0f;
        Color ISenseDebugInfo.DebugColor => new Color(0.55f, 0.42f, 0.68f);

        /// <summary>
        /// Returns true when the target is within hearing radius.
        /// The "nearby conversation" activation is handled by the evaluator's
        /// pre-check — see <see cref="NearbyConversationExists"/>.
        /// </summary>
        public override bool CanPerceive(IAgentService observer, IAgentService target)
        {
            var offset = observer.transform.position - target.transform.position;
            return offset.sqrMagnitude <= hearingRadius * hearingRadius;
        }

        /// <summary>
        /// Returns true if any agent within hearing radius of the observer is
        /// currently in a conversation. Called by the evaluator as a pre-check
        /// before pairing with available targets.
        /// </summary>
        public bool NearbyConversationExists(IAgentService observer, IConversationService conversationService,
            System.Collections.Generic.IReadOnlyList<IAgentService> candidates)
        {
            if (conversationService == null || candidates == null)
                return false;

            var observerPos = observer.transform.position;
            var sqrRadius = hearingRadius * hearingRadius;

            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (candidate == null || candidate == observer)
                    continue;

                if (!conversationService.IsInConversation(candidate))
                    continue;

                var offset = observerPos - candidate.transform.position;
                if (offset.sqrMagnitude <= sqrRadius)
                    return true;
            }

            return false;
        }
    }
}

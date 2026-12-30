using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // Warped rather than moved: the NavMeshAgent reasserts its own position over a transform write.
    internal sealed class CivilPlaceStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly IMoveApplicator moveApplicator;
        readonly StagePlaceRequest request;
        readonly StagingDefaults defaults;

        Vector3 startPosition;
        Quaternion startRotation;
        float seconds;
        float elapsed;
        bool begun;

        public CivilPlaceStage(IAgentService agent, IMoveApplicator moveApplicator, StagePlaceRequest request, StagingDefaults defaults)
        {
            this.agent = agent;
            this.moveApplicator = moveApplicator;
            this.request = request;
            this.defaults = defaults;
        }

        public string Description => $"'{CivilActorNames.DisplayName(agent)}' could not be placed at {request.Position}";

        public void Begin()
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null)
                return;

            startPosition = actor.position;
            startRotation = actor.rotation;
            seconds = request.Instant ? 0f : defaults.PlaceBlendSecondsFor(request);
            moveApplicator.Stop();
            begun = true;

            if (request.Instant)
                Land(actor, request.Position, request.Rotation);
        }

        public void Tick()
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null)
                return;

            elapsed += Time.unscaledDeltaTime;
            var progress = seconds > 0f ? Mathf.Clamp01(elapsed / seconds) : 1f;
            Land(actor,
                Vector3.Lerp(startPosition, request.Position, progress),
                Quaternion.Slerp(startRotation, request.Rotation, progress));
        }

        public bool IsArrived()
        {
            return UnityObjectLifetime.TransformOf(agent) == null || (begun && elapsed >= seconds);
        }

        public void End(DialogueBeatCancelReason? cancelReason)
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null)
                return;

            if (!cancelReason.HasValue || defaults.JumpsToEnd(cancelReason.Value))
                Land(actor, request.Position, request.Rotation);
        }

        void Land(Transform actor, Vector3 position, Quaternion rotation)
        {
            moveApplicator.Teleport(position);
            actor.rotation = rotation;
        }
    }
}

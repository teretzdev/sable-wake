using System;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal sealed class CivilFaceStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly ILookApplicator lookApplicator;
        readonly Func<Vector3> point;
        readonly StagingDefaults defaults;

        public CivilFaceStage(IAgentService agent, ILookApplicator lookApplicator, Func<Vector3> point, StagingDefaults defaults)
        {
            this.agent = agent;
            this.lookApplicator = lookApplicator;
            this.point = point;
            this.defaults = defaults;
        }

        public string Description => $"'{CivilActorNames.DisplayName(agent)}' could not turn to face {point()}";

        public void Begin()
        {
            lookApplicator.Start(point(), ignorePause: true);
        }

        // Re-aimed rather than waited on: NavMesh braking keeps turning the agent after the look applicator reports done.
        public void Tick()
        {
            if (!lookApplicator.IsRunning())
                lookApplicator.Start(point(), ignorePause: true);
        }

        public bool IsArrived()
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null || !Facing.TryFlatDirection(point() - actor.position, out var direction))
                return true;

            return Mathf.Abs(Vector3.SignedAngle(actor.forward, direction, Vector3.up)) <= defaults.FacingToleranceDegrees;
        }

        public void End(DialogueBeatCancelReason? cancelReason)
        {
            if (lookApplicator.IsRunning())
                lookApplicator.Stop();

            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null || !cancelReason.HasValue || !defaults.JumpsToEnd(cancelReason.Value))
                return;

            if (Facing.TryFlatLookRotation(actor.position, point(), out var desired))
                actor.rotation = desired;
        }
    }
}

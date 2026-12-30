using System;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // Stands up: the clip plays while the agent slides off the seat, then the seat lets it go.
    internal sealed class CivilStandStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly CivilSeatAnchor anchor;
        readonly IDynamicService dynamicService;
        readonly StagingDefaults defaults;
        readonly Action<IAgentService> onStood;

        Vector3 from;
        Quaternion heading;
        float elapsed;
        bool begun;
        bool landed;

        public CivilStandStage(IAgentService agent, CivilSeatAnchor anchor, IDynamicService dynamicService, StagingDefaults defaults,
            Action<IAgentService> onStood)
        {
            this.agent = agent;
            this.anchor = anchor;
            this.dynamicService = dynamicService;
            this.defaults = defaults;
            this.onStood = onStood;
        }

        public string Description => $"'{CivilActorNames.DisplayName(agent)}' could not stand up from {anchor.Seat.position}";

        public void Begin()
        {
            if (UnityObjectLifetime.TransformOf(agent) == null)
                return;

            begun = true;
            from = agent.transform.position;
            heading = agent.transform.rotation;
            anchor.StandClips.Play(dynamicService, holdLastPose: false);
        }

        public void Tick()
        {
            if (!begun || landed || UnityObjectLifetime.TransformOf(agent) == null)
                return;

            elapsed += Time.unscaledDeltaTime;
            anchor.Hold(agent, Vector3.Lerp(from, anchor.StandPosition, anchor.StandClips.Progress(elapsed, defaults.PlaceBlendSeconds)), heading);
        }

        public bool IsArrived()
        {
            return landed || UnityObjectLifetime.TransformOf(agent) == null || (begun && elapsed >= anchor.StandClips.Duration(defaults.PlaceBlendSeconds));
        }

        // Begun means the seat is let go whatever the reason, so the agent is never left half out of it.
        public void End(DialogueBeatCancelReason? cancelReason)
        {
            if (landed || UnityObjectLifetime.TransformOf(agent) == null)
                return;

            var jump = cancelReason.HasValue && defaults.JumpsToEnd(cancelReason.Value);
            if (!begun && !jump)
                return;

            landed = true;
            if (jump && dynamicService != null && dynamicService.IsRunning())
                dynamicService.Cancel();

            anchor.Leave(agent);
            onStood(agent);
        }
    }
}

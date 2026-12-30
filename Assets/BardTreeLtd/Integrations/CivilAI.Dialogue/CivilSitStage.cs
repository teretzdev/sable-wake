using System;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.DialogueSystem.Debugging;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // The clip plays past the pause while the agent slides onto the seat, because a conversation pauses the agent.
    internal sealed class CivilSitStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly CivilSeatAnchor anchor;
        readonly IDynamicService dynamicService;
        readonly StagingDefaults defaults;
        readonly Action<IAgentService, CivilSeatAnchor> onSeated;

        Vector3 from;
        float elapsed;
        bool begun;
        bool refused;

        public CivilSitStage(IAgentService agent, CivilSeatAnchor anchor, IDynamicService dynamicService, StagingDefaults defaults,
            Action<IAgentService, CivilSeatAnchor> onSeated)
        {
            this.agent = agent;
            this.anchor = anchor;
            this.dynamicService = dynamicService;
            this.defaults = defaults;
            this.onSeated = onSeated;
        }

        public string Description => $"'{CivilActorNames.DisplayName(agent)}' could not sit at {anchor.Seat.position}";

        // The heading is settled first: the clips bake their turn into the pose and keep the root still.
        public void Begin()
        {
            if (UnityObjectLifetime.TransformOf(agent) == null)
                return;

            from = agent.transform.position;
            if (!anchor.TryOccupy(agent))
            {
                refused = true;
                DialogueDebugLogger.WarnChat($"{Description}: the seat is taken.");
                return;
            }

            begun = true;
            anchor.Hold(agent, from, anchor.Seat.rotation);
            anchor.SitClips.Play(dynamicService, holdLastPose: true);
        }

        public void Tick()
        {
            if (!begun || UnityObjectLifetime.TransformOf(agent) == null)
                return;

            elapsed += Time.unscaledDeltaTime;
            anchor.Hold(agent, Vector3.Lerp(from, anchor.Seat.position, anchor.SitClips.Progress(elapsed, defaults.PlaceBlendSeconds)), anchor.Seat.rotation);
        }

        public bool IsArrived()
        {
            return refused || UnityObjectLifetime.TransformOf(agent) == null || (begun && elapsed >= anchor.SitClips.Duration(defaults.PlaceBlendSeconds));
        }

        // Once in the seat the agent is landed whatever the reason: a half-seated agent has nowhere to stand.
        public void End(DialogueBeatCancelReason? cancelReason)
        {
            if (refused || UnityObjectLifetime.TransformOf(agent) == null)
                return;

            if (!begun)
            {
                if (cancelReason.HasValue && defaults.JumpsToEnd(cancelReason.Value) && anchor.TryOccupy(agent))
                    Land();

                return;
            }

            Land();
        }

        void Land()
        {
            anchor.Hold(agent, anchor.Seat.position, anchor.Seat.rotation);
            onSeated(agent, anchor);
        }
    }
}

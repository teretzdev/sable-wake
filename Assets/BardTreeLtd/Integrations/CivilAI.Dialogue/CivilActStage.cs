using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // Civil AI plays one dynamic clip at a time, so an act replaces whatever the agent was playing and a looping act finishes as it starts.
    internal sealed class CivilActStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly IDynamicService dynamicService;
        readonly StageActRequest request;
        readonly string layerName;

        bool playing;

        public CivilActStage(IAgentService agent, IDynamicService dynamicService, StageActRequest request, string layerName)
        {
            this.agent = agent;
            this.dynamicService = dynamicService;
            this.request = request;
            this.layerName = layerName;
        }

        public string Description => $"act '{request.Clip.name}' on '{CivilActorNames.DisplayName(agent)}' did not finish";

        bool OpenEnded => request.Mode == StageActMode.Loop;

        public void Begin()
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor != null && request.YawOffsetDegrees != 0f)
                actor.rotation *= Quaternion.Euler(0f, request.YawOffsetDegrees, 0f);

            playing = true;
            dynamicService.Run(new[] { request.Clip }, layerName,
                OpenEnded ? LENGTH_ENFORCEMENT_MODE.LOOP : LENGTH_ENFORCEMENT_MODE.FREE,
                ignorePause: true,
                holdLastPose: request.Mode == StageActMode.Hold);
        }

        public bool IsArrived()
        {
            return playing && (OpenEnded || !dynamicService.IsRunning());
        }

        // The driver cannot scrub to a clip's end, so a cut act is released to locomotion unless it was going to hold.
        public void End(DialogueBeatCancelReason? cancelReason)
        {
            playing = false;

            if (!cancelReason.HasValue || !dynamicService.IsRunning())
                return;

            if (request.Mode == StageActMode.Hold)
                dynamicService.Stop();
            else
                dynamicService.Cancel();
        }
    }
}

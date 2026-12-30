using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Pause;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal sealed class CivilMoveStage : ICivilStage
    {
        readonly IAgentService agent;
        readonly IMoveApplicator moveApplicator;
        readonly IAnimationService animationService;
        readonly ConversationStagingSlot slot;
        readonly bool run;
        readonly StagingDefaults defaults;
        readonly float arrivalRadius;

        IPauseService pauseService;
        bool walking;

        public CivilMoveStage(IAgentService agent, IMoveApplicator moveApplicator, IAnimationService animationService,
            StageMoveRequest request, StagingDefaults defaults)
        {
            this.agent = agent;
            this.moveApplicator = moveApplicator;
            this.animationService = animationService;
            slot = request.Slot;
            run = request.Run;
            this.defaults = defaults;
            arrivalRadius = defaults.ArrivalRadiusFor(slot);
        }

        public string Description => $"'{CivilActorNames.DisplayName(agent)}' could not reach {slot.Position}";

        // MoveApplicator re-aims at the agent's own goal on resume, so the staged destination is reasserted on every pause change.
        public void Begin()
        {
            pauseService = agent.GetPauseService();
            pauseService?.SetPaused(true);

            if (pauseService != null)
                pauseService.OnPauseUpdate += ReassertDestination;

            walking = true;
            SetRunning(run);
            moveApplicator.MoveTo(slot.Position);
        }

        public bool IsArrived()
        {
            var actor = UnityObjectLifetime.TransformOf(agent);
            if (actor == null)
                return true;

            if (Vector3.Distance(actor.position, slot.Position) <= arrivalRadius)
                return true;

            // Both actors of a pair walk, so the slot is reached once they stand the right distance apart.
            if (slot.Focus != null
                && Vector3.Distance(actor.position, slot.Focus.position) <= slot.StandDistance + arrivalRadius)
                return true;

            return walking
                   && moveApplicator.GetRemainingDistance() < arrivalRadius
                   && !moveApplicator.IsMoving();
        }

        public void End(DialogueBeatCancelReason? cancelReason)
        {
            if (pauseService != null)
                pauseService.OnPauseUpdate -= ReassertDestination;

            walking = false;
            moveApplicator.Stop();
            SetRunning(false);

            if (cancelReason.HasValue && defaults.JumpsToEnd(cancelReason.Value))
                moveApplicator.Teleport(slot.Position);
        }

        void SetRunning(bool value)
        {
            if (!run)
                return;

            moveApplicator.SetSpeedOverride(value ? defaults.RunSpeed : (float?)null);
            animationService?.SetRunning(value);
        }

        void ReassertDestination(bool paused)
        {
            if (walking)
                moveApplicator.MoveTo(slot.Position);
        }
    }
}

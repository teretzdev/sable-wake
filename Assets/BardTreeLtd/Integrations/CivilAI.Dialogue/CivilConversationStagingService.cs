using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.DialogueSystem.Debugging;
using BardTreeLtd.DialogueSystem.Dialogue.Data.SpecificTypes.V1.Chat;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;
using SharedAgentService = BardTreeLtd.Shared.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // An actor or verb this service does not drive is left to the actor's own IStageableActor, so a scene can mix the two.
    public sealed class CivilConversationStagingService : IConversationStagingService
    {
        static readonly Dictionary<StageActBody, string> LayerNames = new Dictionary<StageActBody, string>
        {
            { StageActBody.FullBody, AgentAnimationProfile.DefaultActionLayerName },
            { StageActBody.UpperBody, AgentAnimationProfile.DefaultOverlayLayerName },
        };

        readonly StagingDefaults defaults;
        readonly DefaultConversationStagingService nonCivilActors;
        readonly CivilSeating seating;
        readonly HashSet<IAgentService> rootMotionWarned = new HashSet<IAgentService>();

        public CivilConversationStagingService(StagingDefaults defaults)
        {
            this.defaults = defaults ?? new StagingDefaults();
            nonCivilActors = new DefaultConversationStagingService(this.defaults);
            seating = new CivilSeating(this.defaults, PlaySeatedLoop);
        }

        public IDialogueBeatHandle Perform(SharedAgentService actor, StagingRequest request)
        {
            var civilAgent = CivilAgents.Of(actor);
            if (civilAgent == null || request == null)
                return nonCivilActors.Perform(actor, request);

            switch (request)
            {
                case StageMoveRequest move:
                    return MoveTo(civilAgent, move);
                case StageFaceRequest face:
                    return Face(civilAgent, face);
                case StageGestureRequest gesture:
                    return Act(civilAgent, gesture.ToAct());
                case StageActRequest act:
                    return Act(civilAgent, act);
                case StageLoopRequest loop:
                    return Loop(civilAgent, loop);
                case StagePlaceRequest place:
                    return Place(civilAgent, place);
                case StageSitRequest sit:
                    return Sit(civilAgent, sit);
                case StageStandRequest stand:
                    return Stand(civilAgent, stand);
                default:
                    return nonCivilActors.Perform(actor, request);
            }
        }

        // A seated agent stands up first, inside the move's own budget plus the time a stand may take.
        IDialogueBeatHandle MoveTo(IAgentService civilAgent, StageMoveRequest request)
        {
            var move = CreateMoveStage(civilAgent, request);
            if (move == null)
                return CompletedDialogueBeatHandle.Instance;

            var lookApplicator = civilAgent.GetApplicatorService().GetLookApplicator();
            var facing = request.FacePoint.HasValue && lookApplicator != null
                ? new CivilFaceStage(civilAgent, lookApplicator, () => request.FacingTarget, defaults)
                : null;

            var stand = seating.StandStage(civilAgent);
            if (stand == null)
                return CivilStagingHandle.Run(move, request.TimeoutSeconds, facing, defaults.TurnBudgetSeconds);

            return CivilStagingHandle.Run(new CivilStageSequence(stand, move), request.TimeoutSeconds + defaults.SeatTimeoutSeconds,
                facing, defaults.TurnBudgetSeconds);
        }

        ICivilStage CreateMoveStage(IAgentService civilAgent, StageMoveRequest request)
        {
            var applicators = civilAgent.GetApplicatorService();
            var moveApplicator = applicators?.GetMoveApplicator();
            if (moveApplicator == null || UnityObjectLifetime.TransformOf(civilAgent) == null)
                return null;

            return new CivilMoveStage(civilAgent, moveApplicator, applicators.GetAnimationService(), request, defaults);
        }

        IDialogueBeatHandle Sit(IAgentService civilAgent, StageSitRequest request)
        {
            if (UnityObjectLifetime.TransformOf(civilAgent) == null)
                return CompletedDialogueBeatHandle.Instance;

            var anchor = seating.AnchorFor(civilAgent, request.Seat);
            if (request.Instant)
            {
                seating.SitNow(civilAgent, anchor);
                return CompletedDialogueBeatHandle.Instance;
            }

            if (seating.IsSeatedOn(civilAgent, anchor))
                return CompletedDialogueBeatHandle.Instance;

            var walk = CreateMoveStage(civilAgent, new StageMoveRequest
            {
                Slot = new ConversationStagingSlot { Position = anchor.Approach.position },
                TimeoutSeconds = request.TimeoutSeconds,
            });

            return CivilStagingHandle.Run(new CivilStageSequence(seating.StandStage(civilAgent), walk, seating.SitStage(civilAgent, anchor)),
                request.TimeoutSeconds);
        }

        IDialogueBeatHandle Stand(IAgentService civilAgent, StageStandRequest request)
        {
            if (request.Instant)
            {
                seating.StandNow(civilAgent);
                return CompletedDialogueBeatHandle.Instance;
            }

            var stand = seating.StandStage(civilAgent);
            return stand != null ? CivilStagingHandle.Run(stand, request.TimeoutSeconds) : CompletedDialogueBeatHandle.Instance;
        }

        void PlaySeatedLoop(IAgentService civilAgent, AnimationClip clip)
        {
            Loop(civilAgent, new StageLoopRequest { Clip = clip });
        }

        IDialogueBeatHandle Face(IAgentService civilAgent, StageFaceRequest request)
        {
            var lookApplicator = civilAgent.GetApplicatorService()?.GetLookApplicator();
            if (lookApplicator == null || UnityObjectLifetime.TransformOf(civilAgent) == null)
                return CompletedDialogueBeatHandle.Instance;

            var point = request.Point;
            return CivilStagingHandle.Run(new CivilFaceStage(civilAgent, lookApplicator, () => point, defaults), request.TimeoutSeconds);
        }

        IDialogueBeatHandle Act(IAgentService civilAgent, StageActRequest request)
        {
            var dynamicService = CivilAgents.DynamicServiceOf(civilAgent);
            if (dynamicService == null || request.Clip == null)
                return CompletedDialogueBeatHandle.Instance;

            if (request.RootMotion && rootMotionWarned.Add(civilAgent))
            {
                DialogueDebugLogger.WarnChat(
                    $"'{CivilActorNames.DisplayName(civilAgent)}' is a Civil AI agent, whose animation driver has no root motion; its acts play in place.");
            }

            var stage = new CivilActStage(civilAgent, dynamicService, request, LayerNames[request.Body]);
            return CivilStagingHandle.Run(stage, request.TimeoutSeconds);
        }

        // A loop is a looping full-body act; no clip releases the dynamic layer so locomotion's idle resumes.
        IDialogueBeatHandle Loop(IAgentService civilAgent, StageLoopRequest request)
        {
            if (request.Clip != null)
            {
                return Act(civilAgent, new StageActRequest
                {
                    Clip = request.Clip,
                    Mode = StageActMode.Loop,
                    Body = StageActBody.FullBody,
                    TimeoutSeconds = request.TimeoutSeconds,
                });
            }

            if (seating.TryRestSeated(civilAgent))
                return CompletedDialogueBeatHandle.Instance;

            var dynamicService = CivilAgents.DynamicServiceOf(civilAgent);
            if (dynamicService != null && dynamicService.IsRunning())
                dynamicService.Cancel();

            return CompletedDialogueBeatHandle.Instance;
        }

        IDialogueBeatHandle Place(IAgentService civilAgent, StagePlaceRequest request)
        {
            seating.StandNow(civilAgent);
            var moveApplicator = CivilAgents.MoveApplicatorOf(civilAgent);
            if (moveApplicator == null || UnityObjectLifetime.TransformOf(civilAgent) == null)
                return CompletedDialogueBeatHandle.Instance;

            var stage = new CivilPlaceStage(civilAgent, moveApplicator, request, defaults);
            return CivilStagingHandle.Run(stage, request.TimeoutSeconds);
        }
    }
}

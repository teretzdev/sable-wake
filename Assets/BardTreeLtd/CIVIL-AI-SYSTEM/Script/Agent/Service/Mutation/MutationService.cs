using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.Shared.Pause;
using BardTreeLtd.Shared.Timing;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class MutationService : IMutationService
    {
        bool processing = false;
        bool appliedLookAt = false;
        bool appliedEndpointAnimation = false;
        IPauseService pauseService;
        ITimerService timerService;
        IDynamicService dynamicService;
        readonly IAnimationService animationService;
        readonly EndpointBehaviour endpointBehaviour;
        Vector3? currentLookAtTarget;

        public MutationService(Vector3? lookAtTarget, IAnimationService animationService, EndpointBehaviour endpointBehaviour)
        {
            currentLookAtTarget = lookAtTarget;
            appliedLookAt = !currentLookAtTarget.HasValue;
            this.animationService = animationService;
            this.endpointBehaviour = endpointBehaviour;
        }

        public bool Start(IApplicatorService applicator)
        {
            processing = true;
            if (currentLookAtTarget.HasValue)
            {
                if (!appliedLookAt)
                {
                    StartLookTurn(applicator, currentLookAtTarget.Value, false);
                }
            }

            return true;
        }

        static void StartLookTurn(IApplicatorService applicator, Vector3 lookTarget, bool ignorePause)
        {
            // Arrival is declared inside the stopping threshold, and a backend still closing that gap steers the agent back round.
            var moveApplicator = applicator?.GetMoveApplicator();

            if (moveApplicator != null && moveApplicator.IsMoving())
                moveApplicator.Stop();

            applicator?.GetLookApplicator()?.Start(lookTarget, ignorePause);
        }

        public bool IsProcessing(IApplicatorService applicator) 
        {
            if (!processing)
                return false;

            if (applicator.GetLookApplicator().IsRunning())
                return true;
            else
                appliedLookAt = true;

            if(appliedLookAt && (!appliedEndpointAnimation && dynamicService == null && timerService == null))
            {
                var animations = endpointBehaviour.GetAnimations();

                if (animations.Length > 0)
                {
                    dynamicService = animationService.GetDynamicService();
                    if(pauseService != null)
                        dynamicService.RegisterPauseService(pauseService);
                    dynamicService.Run(
                        animations,
                        endpointBehaviour.GetAnimationLayer(),
                        endpointBehaviour.lengthEnforcementMode,
                        false,
                        // A mounted agent always holds. There is no sensible locomotion state
                        // to drop back to while it is sitting in something, and releasing the
                        // slot popped it up to standing between its seated idle and whatever
                        // played next.
                        endpointBehaviour.holdLastPose
                            || applicator?.GetMoveApplicator()?.HasMount() == true
                    );
                }
                else if(endpointBehaviour != null && endpointBehaviour.HasEndpointBehaviour())
                {
                    timerService = new TimerService();
                    if(pauseService != null)
                        timerService.RegisterPauseService(pauseService);
                    timerService.Start();
                }
            }

            if ((dynamicService != null && dynamicService.IsRunning()) 
                || (timerService != null && timerService.GetTime() < endpointBehaviour.GetWaitTime())
               )
                return true;
            else
            {
                appliedEndpointAnimation = true;
            }

            timerService?.Stop();

            return false;
        }

        public bool HasCompleted(IApplicatorService applicator)
        {
            return appliedLookAt && appliedEndpointAnimation;
        }

        public float GetCurrentTime()
        {
            if(timerService == null)
                return animationService.GetDynamicService().GetCurrentTime();

            return timerService.GetTime();
        }

        public MutationRuntimeSnapshot CaptureSnapshot()
        {
            return new MutationRuntimeSnapshot
            {
                processing = processing,
                appliedLookAt = appliedLookAt,
                appliedEndpointAnimation = appliedEndpointAnimation,
                hasLookTarget = currentLookAtTarget.HasValue,
                lookTarget = currentLookAtTarget ?? Vector3.zero,
                elapsedTime = GetSafeCurrentTime(),
                isTimerDriven = timerService != null,
                isDynamicAnimationDriven = dynamicService != null,
            };
        }

        public bool RestoreSnapshot(MutationRuntimeSnapshot snapshot, IApplicatorService applicator)
        {
            if (snapshot == null)
                return false;

            currentLookAtTarget = snapshot.hasLookTarget ? snapshot.lookTarget : null;
            processing = snapshot.processing;
            appliedLookAt = snapshot.appliedLookAt || !snapshot.hasLookTarget;
            appliedEndpointAnimation = snapshot.appliedEndpointAnimation;

            if (snapshot.hasLookTarget && !snapshot.appliedLookAt)
                StartLookTurn(applicator, snapshot.lookTarget, true);

            if (!snapshot.processing || snapshot.appliedEndpointAnimation)
                return true;

            if (snapshot.isTimerDriven && endpointBehaviour != null && endpointBehaviour.HasEndpointBehaviour())
            {
                timerService = new TimerService();
                if (pauseService != null)
                    timerService.RegisterPauseService(pauseService);

                timerService.SetTime(snapshot.elapsedTime);
                timerService.Start();
                return true;
            }

            // Dynamic endpoint playback restarts from the beginning when exact progress cannot be replayed safely.
            return false;
        }

        public void RegisterPauseService(IPauseService pauseService)
        {
            this.pauseService = pauseService;
            timerService?.RegisterPauseService(pauseService);
            dynamicService?.RegisterPauseService(pauseService);

        }

        float GetSafeCurrentTime()
        {
            if (timerService != null)
                return timerService.GetTime();

            return dynamicService != null ? dynamicService.GetCurrentTime() : 0f;
        }
    }
}

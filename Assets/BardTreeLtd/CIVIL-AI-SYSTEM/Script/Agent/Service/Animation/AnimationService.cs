using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class AnimationService : IAnimationService
    {
        readonly IAnimationPlaybackDriver driver;

        LocomotionState locomotion;
        IDynamicService dynamicService;
        string coreGroupName;
        ICoreAnimationSet coreSet;
        bool running;

        public AnimationService(IAnimationPlaybackDriver driver)
        {
            this.driver = driver;
        }

        public bool Setup(GameObject parent, IDynamicService dynamicService = null)
        {
            if (driver == null || !driver.Bind(parent))
                return false;

            this.dynamicService = dynamicService;

            return dynamicService == null || dynamicService.Setup(driver);
        }

        public void SetCoreSet(ICoreAnimationSet set, string groupName = null)
        {
            if (set == null)
                return;

            coreGroupName = groupName;
            coreSet = set;
            ApplyLocomotionClips();
        }

        // Kept across SetCoreSet, so a group change mid-run still runs.
        public void SetRunning(bool value)
        {
            if (running == value)
                return;

            running = value;
            ApplyLocomotionClips();
        }

        void ApplyLocomotionClips()
        {
            if (coreSet == null)
                return;

            var move = coreSet.GetClip(ANIMATION_CLIP_TYPE.MOVE);
            var run = running ? coreSet.GetClip(ANIMATION_CLIP_TYPE.RUN) : null;

            driver?.SetLocomotionClips(
                coreSet.GetClip(ANIMATION_CLIP_TYPE.IDLE),
                run != null ? run : move,
                coreSet.GetClip(ANIMATION_CLIP_TYPE.ROTATE));
        }

        public void UpdateLocomotion(in LocomotionState update)
        {
            locomotion = locomotion.Merge(update);
            driver?.SetLocomotion(locomotion);
        }

        public LocomotionState GetLocomotion()
        {
            return locomotion;
        }

        public void Tick(float deltaTime)
        {
            driver?.Tick(deltaTime);
        }

        public IAnimationPlaybackDriver GetDriver()
        {
            return driver;
        }

        public IDynamicService GetDynamicService()
        {
            return dynamicService;
        }

        public AnimationDebugState CaptureDebugState()
        {
            var state = (driver as PlayableAnimationDriver)?.CaptureDebugState() ?? new AnimationDebugState();
            state.coreGroupName = coreGroupName;
            return state;
        }

        public AnimationPlaybackSnapshot CaptureSnapshot()
        {
            var snapshot = new AnimationPlaybackSnapshot
            {
                moving = locomotion.IsMoving,
                rotating = locomotion.ResolvedTurnRate,
            };

            driver?.CapturePlayback(snapshot);
            return snapshot;
        }

        public bool RestoreSnapshot(AnimationPlaybackSnapshot snapshot)
        {
            if (snapshot == null)
                return false;

            UpdateLocomotion(new LocomotionState(snapshot.moving, null, snapshot.rotating));
            driver?.RestorePlayback(snapshot);
            return true;
        }

        public void Dispose()
        {
            dynamicService?.Stop();
            driver?.Dispose();
        }
    }
}

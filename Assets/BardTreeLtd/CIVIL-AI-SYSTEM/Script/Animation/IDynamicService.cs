using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.Shared.Pause;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public interface IDynamicService : IPauseable
    {
        bool Setup(IAnimationPlaybackDriver driver);

        void Run(AnimationClip[] clips, LENGTH_ENFORCEMENT_MODE enforcement = LENGTH_ENFORCEMENT_MODE.FREE, bool ignorePause = false, bool holdLastPose = false);

        void Run(AnimationClip[] clips, string layerName, LENGTH_ENFORCEMENT_MODE enforcement = LENGTH_ENFORCEMENT_MODE.FREE, bool ignorePause = false, bool holdLastPose = false);

        bool IsRunning();

        float? CurrentTimeLeft();

        void Stop();

        void Cancel();

        float GetCurrentTime();
    }
}

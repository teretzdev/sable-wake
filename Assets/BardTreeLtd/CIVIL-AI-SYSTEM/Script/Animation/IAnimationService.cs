using BardTreeLtd.CivilAiSystem.Animation.Core;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public interface IAnimationService
    {
        bool Setup(GameObject parent, IDynamicService dynamicService = null);

        void SetCoreSet(ICoreAnimationSet set, string groupName = null);

        void UpdateLocomotion(in LocomotionState update);

        void SetRunning(bool running)
        {
        }

        LocomotionState GetLocomotion();

        void Tick(float deltaTime);

        IAnimationPlaybackDriver GetDriver();

        IDynamicService GetDynamicService();

        AnimationDebugState CaptureDebugState();

        AnimationPlaybackSnapshot CaptureSnapshot();

        bool RestoreSnapshot(AnimationPlaybackSnapshot snapshot);

        void Dispose();
    }
}

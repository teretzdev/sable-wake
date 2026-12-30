using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Animation
{
    public interface IAnimationPlaybackDriver
    {
        bool Bind(GameObject root);

        void SetLocomotionClips(AnimationClip idle, AnimationClip move, AnimationClip rotate);

        void SetLocomotion(in LocomotionState state);

        AnimationLayerHandle ResolveLayer(string layerName);

        void Play(AnimationLayerHandle layer, AnimationClip clip, float fadeSeconds);

        void Hold(AnimationLayerHandle layer);

        void Release(AnimationLayerHandle layer, float fadeSeconds);

        void SetPaused(bool paused);

        void Tick(float deltaTime);

        void CapturePlayback(AnimationPlaybackSnapshot snapshot);

        void RestorePlayback(AnimationPlaybackSnapshot snapshot);

        void Dispose();
    }
}

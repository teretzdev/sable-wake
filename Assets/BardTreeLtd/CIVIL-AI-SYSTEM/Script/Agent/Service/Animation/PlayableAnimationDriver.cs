using BardTreeLtd.CivilAiSystem.Animation;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public sealed class PlayableAnimationDriver : IAnimationPlaybackDriver
    {
        readonly AgentAnimationProfile profile;
        readonly AnimationModuleSettings settings;
        readonly HashSet<string> reportedMissingLayers = new HashSet<string>();
        readonly HashSet<string> reportedNonLoopingClips = new HashSet<string>();

        Animator animator;
        RuntimeAnimatorController replacedController;
        PlayableGraph graph;
        AnimationLayerMixerPlayable layerMixer;
        AnimationMixerPlayable coreSetMixer;
        LocomotionBlend[] blends;
        AnimationLayer[] layers;
        int currentBlend;
        float coreSetFade = 1f;
        float coreSetFadeSpeed;
        LocomotionState locomotion;
        bool paused;

        public PlayableAnimationDriver(AgentAnimationProfile profile, AnimationModuleSettings settings)
        {
            this.profile = profile;
            this.settings = settings ?? new AnimationModuleSettings();
        }

        public bool IsBound => graph.IsValid();

        public Animator BoundAnimator => animator;

        public bool Bind(GameObject root)
        {
            if (root == null)
                return false;

            animator = FindAnimator(root);

            if (animator == null)
                return false;

            // An assigned controller still costs evaluation even once a custom output supersedes it.
            replacedController = animator.runtimeAnimatorController;
            animator.runtimeAnimatorController = null;

            var layerCount = profile != null ? profile.LayerCount : 0;

            graph = PlayableGraph.Create("CivilAI:" + root.name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            layerMixer = AnimationLayerMixerPlayable.Create(graph, 1 + layerCount);
            AnimationPlayableOutput.Create(graph, "CivilAI", animator).SetSourcePlayable(layerMixer);

            coreSetMixer = AnimationMixerPlayable.Create(graph, 2);
            graph.Connect(coreSetMixer, 0, layerMixer, 0);
            layerMixer.SetInputWeight(0, 1f);

            blends = new[]
            {
                LocomotionBlend.Create(graph, coreSetMixer, 0),
                LocomotionBlend.Create(graph, coreSetMixer, 1),
            };
            ApplyCoreSetFade();

            layers = new AnimationLayer[layerCount];
            for (var i = 0; i < layerCount; i++)
            {
                var definition = profile.GetLayer(i);
                var port = i + 1;

                layers[i] = new AnimationLayer(definition, AnimationMixerPlayable.Create(graph, 2));
                graph.Connect(layers[i].Mixer, 0, layerMixer, port);
                layerMixer.SetInputWeight(port, 0f);

                if (definition?.mask != null)
                    layerMixer.SetLayerMaskFromAvatarMask((uint)port, definition.mask);

                if (definition != null && definition.additive)
                    layerMixer.SetLayerAdditive((uint)port, true);
            }

            graph.Play();
            return true;
        }

        public void SetLocomotionClips(AnimationClip idle, AnimationClip move, AnimationClip rotate)
        {
            if (!graph.IsValid())
                return;

            if (blends[currentBlend].Matches(idle, move, rotate))
                return;

            WarnOnNonLoopingClip(idle);
            WarnOnNonLoopingClip(move);

            var next = 1 - currentBlend;
            blends[next].SetClips(graph, idle, move, rotate, blends[currentBlend].NormalizedTime);
            blends[next].SetWeights(CurrentWeights());

            var hadSomethingToFadeFrom = blends[currentBlend].HasClips;

            currentBlend = next;
            coreSetFade = hadSomethingToFadeFrom ? 0f : 1f;
            coreSetFadeSpeed = FadeSpeed(settings.coreSetBlendSeconds);
            ApplyCoreSetFade();

            if (!hadSomethingToFadeFrom)
                blends[1 - currentBlend].Clear(graph);
        }

        public void SetLocomotion(in LocomotionState state)
        {
            if (!graph.IsValid())
                return;

            locomotion = state;
            var weights = CurrentWeights();
            blends[0].SetWeights(weights);
            blends[1].SetWeights(weights);
        }

        public AnimationLayerHandle ResolveLayer(string layerName)
        {
            if (profile == null || profile.LayerCount == 0)
                return AnimationLayerHandle.None;

            if (string.IsNullOrEmpty(layerName))
                return new AnimationLayerHandle(0);

            var index = profile.IndexOf(layerName);

            if (index >= 0)
                return new AnimationLayerHandle(index);

            if (reportedMissingLayers.Add(layerName))
            {
                Debug.LogWarning(
                    "Animation profile has no layer named " + layerName + ", so those clips play on "
                    + profile.GetLayer(0)?.name + " instead. Add the layer to the profile or repoint the clips.");
            }

            return new AnimationLayerHandle(0);
        }

        public void Play(AnimationLayerHandle layer, AnimationClip clip, float fadeSeconds)
        {
            if (clip == null || !TryGetLayer(layer, out var target))
                return;

            target.Play(graph, clip, FadeSpeed(settings.clipCrossfadeSeconds));
            target.FadeTo(target.Definition?.weight ?? 1f, FadeSpeed(ResolveFade(fadeSeconds, target)));
        }

        public void Hold(AnimationLayerHandle layer)
        {
            if (TryGetLayer(layer, out var target))
                target.Hold();
        }

        public void Release(AnimationLayerHandle layer, float fadeSeconds)
        {
            if (TryGetLayer(layer, out var target))
                target.FadeTo(0f, FadeSpeed(ResolveFade(fadeSeconds, target)));
        }

        public void SetPaused(bool value)
        {
            if (!graph.IsValid() || paused == value)
                return;

            paused = value;
            layerMixer.SetSpeed(value ? 0d : 1d);
        }

        public void Tick(float deltaTime)
        {
            if (!graph.IsValid() || paused)
                return;

            if (coreSetFade < 1f)
            {
                coreSetFade = Mathf.Min(1f, coreSetFade + coreSetFadeSpeed * deltaTime);
                ApplyCoreSetFade();

                if (coreSetFade >= 1f)
                    blends[1 - currentBlend].Clear(graph);
            }

            blends[0].WrapNonLoopingClips();
            blends[1].WrapNonLoopingClips();

            for (var i = 0; i < layers.Length; i++)
                layers[i].Tick(graph, layerMixer, i + 1, deltaTime);
        }

        public void CapturePlayback(AnimationPlaybackSnapshot snapshot)
        {
            if (snapshot == null || !graph.IsValid() || layers == null)
                return;

            var states = new List<AnimationLayerPlaybackState>();

            foreach (var layer in layers)
            {
                var state = layer.Capture();
                if (state != null)
                    states.Add(state);
            }

            snapshot.layers = states.ToArray();
        }

        public void RestorePlayback(AnimationPlaybackSnapshot snapshot)
        {
            if (!graph.IsValid() || snapshot?.layers == null || profile == null)
                return;

            foreach (var state in snapshot.layers)
            {
                var index = profile.IndexOf(state?.layerName);

                if (index >= 0 && index < layers.Length)
                    layers[index].Restore(graph, state);
            }
        }

        public void Dispose()
        {
            if (graph.IsValid())
                graph.Destroy();

            if (animator != null && replacedController != null)
                animator.runtimeAnimatorController = replacedController;

            animator = null;
            layers = null;
            blends = null;
        }

        public AnimationDebugState CaptureDebugState()
        {
            var state = new AnimationDebugState { weights = CurrentWeights() };

            if (layers == null)
                return state;

            state.layers = new AnimationDebugState.LayerReadout[layers.Length];

            for (var i = 0; i < layers.Length; i++)
            {
                state.layers[i] = new AnimationDebugState.LayerReadout
                {
                    name = layers[i].Definition?.name,
                    maskName = layers[i].Definition?.mask != null ? layers[i].Definition.mask.name : null,
                    additive = layers[i].Definition?.additive ?? false,
                    weight = layers[i].Weight,
                    clipName = layers[i].CurrentClip != null ? layers[i].CurrentClip.name : null,
                    normalizedTime = layers[i].NormalizedTime,
                    held = layers[i].IsHeld,
                };
            }

            return state;
        }

        LocomotionWeights CurrentWeights()
        {
            var hasRotate = blends != null && (blends[0].HasRotate || blends[1].HasRotate);
            return LocomotionWeights.From(locomotion, hasRotate, settings.turnRateAtFullWeight);
        }

        bool TryGetLayer(AnimationLayerHandle handle, out AnimationLayer layer)
        {
            layer = null;

            if (!graph.IsValid() || layers == null || !handle.IsValid || handle.Index >= layers.Length)
                return false;

            layer = layers[handle.Index];
            return true;
        }

        float ResolveFade(float requested, AnimationLayer target)
        {
            if (requested > 0f)
                return requested;

            return target.Definition != null ? target.Definition.fadeSeconds : settings.actionBlendSeconds;
        }

        static float FadeSpeed(float seconds)
        {
            return seconds > 0f ? 1f / seconds : float.MaxValue;
        }

        void ApplyCoreSetFade()
        {
            if (!coreSetMixer.IsValid())
                return;

            coreSetMixer.SetInputWeight(currentBlend, coreSetFade);
            coreSetMixer.SetInputWeight(1 - currentBlend, 1f - coreSetFade);
        }

        void WarnOnNonLoopingClip(AnimationClip clip)
        {
            if (clip == null || clip.isLooping || !reportedNonLoopingClips.Add(clip.name))
                return;

            Debug.LogWarning(
                "Locomotion clip " + clip.name + " is not set to loop, so it is wrapped by hand every frame. "
                + "Tick Loop Time on the clip import settings to let Unity do it.");
        }

        static Animator FindAnimator(GameObject parent)
        {
            var onRoot = parent.GetComponent<Animator>();

            if (onRoot != null && onRoot.avatar != null)
                return onRoot;

            foreach (var candidate in parent.GetComponentsInChildren<Animator>(true))
            {
                if (candidate != null && candidate.avatar != null)
                    return candidate;
            }

            return onRoot != null ? onRoot : parent.GetComponentInChildren<Animator>(true);
        }
    }
}

using BardTreeLtd.CivilAiSystem.Animation;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    internal sealed class AnimationLayer
    {
        readonly AnimationMixerPlayable mixer;

        AnimationClipPlayable outgoing;
        AnimationClipPlayable incoming;
        AnimationClip incomingClip;
        float crossfade = 1f;
        float crossfadeSpeed;
        float weight;
        float targetWeight;
        float weightSpeed;
        bool held;

        public AnimationLayer(AnimationLayerDefinition definition, AnimationMixerPlayable mixer)
        {
            Definition = definition;
            this.mixer = mixer;
        }

        public AnimationLayerDefinition Definition { get; }

        public AnimationMixerPlayable Mixer => mixer;

        public float Weight => weight;

        public bool IsHeld => held;

        public AnimationClip CurrentClip => incomingClip;

        public float NormalizedTime
        {
            get
            {
                if (incomingClip == null || incomingClip.length <= 0f || !incoming.IsValid())
                    return 0f;

                return (float)(incoming.GetTime() / incomingClip.length);
            }
        }

        public void Play(PlayableGraph graph, AnimationClip clip, float crossfadeSpeed)
        {
            Destroy(graph, ref outgoing);

            outgoing = incoming;
            Disconnect(graph, 1);
            Disconnect(graph, 0);

            incoming = AnimationClipPlayable.Create(graph, clip);
            incoming.SetApplyFootIK(false);
            graph.Connect(incoming, 0, mixer, 1);

            if (outgoing.IsValid())
                graph.Connect(outgoing, 0, mixer, 0);

            incomingClip = clip;
            held = false;
            crossfade = outgoing.IsValid() ? 0f : 1f;
            this.crossfadeSpeed = crossfadeSpeed;
            ApplyCrossfade();
        }

        public void Hold()
        {
            held = true;

            if (incoming.IsValid())
                incoming.SetSpeed(0d);
        }

        public void FadeTo(float target, float speed)
        {
            targetWeight = Mathf.Clamp01(target);
            weightSpeed = speed;
        }

        public void Tick(PlayableGraph graph, AnimationLayerMixerPlayable parent, int port, float deltaTime)
        {
            if (crossfade < 1f)
            {
                crossfade = Mathf.Min(1f, crossfade + crossfadeSpeed * deltaTime);
                ApplyCrossfade();

                if (crossfade >= 1f)
                    Destroy(graph, ref outgoing);
            }

            weight = Mathf.MoveTowards(weight, targetWeight, weightSpeed * deltaTime);
            parent.SetInputWeight(port, weight);

            // Guarded on the target too, or the first tick after Play clears the layer.
            if (weight <= 0f && targetWeight <= 0f)
                Clear(graph);
        }

        public AnimationLayerPlaybackState Capture()
        {
            if (incomingClip == null || weight <= 0f)
                return null;

            return new AnimationLayerPlaybackState
            {
                layerName = Definition?.name,
                clipName = incomingClip.name,
                normalizedTime = NormalizedTime,
                weight = weight,
                held = held,
            };
        }

        public void Restore(PlayableGraph graph, AnimationLayerPlaybackState state)
        {
            if (state == null || incomingClip == null || incomingClip.name != state.clipName)
                return;

            if (incoming.IsValid() && incomingClip.length > 0f)
                incoming.SetTime(state.normalizedTime * incomingClip.length);

            weight = state.weight;
            targetWeight = state.weight;

            if (state.held)
                Hold();
        }

        public void Clear(PlayableGraph graph)
        {
            Destroy(graph, ref outgoing);
            Destroy(graph, ref incoming);
            incomingClip = null;
            held = false;
        }

        void ApplyCrossfade()
        {
            if (!mixer.IsValid())
                return;

            mixer.SetInputWeight(0, 1f - crossfade);
            mixer.SetInputWeight(1, crossfade);
        }

        void Disconnect(PlayableGraph graph, int inputPort)
        {
            if (mixer.IsValid() && mixer.GetInput(inputPort).IsValid())
                graph.Disconnect(mixer, inputPort);
        }

        static void Destroy(PlayableGraph graph, ref AnimationClipPlayable playable)
        {
            if (playable.IsValid())
                graph.DestroyPlayable(playable);

            playable = default;
        }
    }
}

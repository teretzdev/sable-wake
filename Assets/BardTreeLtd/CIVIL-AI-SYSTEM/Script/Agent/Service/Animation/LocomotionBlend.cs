using BardTreeLtd.CivilAiSystem.Animation;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    internal sealed class LocomotionBlend
    {
        const int IdlePort = 0;
        const int MovePort = 1;
        const int RotatePort = 2;

        readonly AnimationMixerPlayable mixer;

        AnimationClipPlayable idle;
        AnimationClipPlayable move;
        AnimationClipPlayable rotate;
        AnimationClip idleClip;
        AnimationClip moveClip;
        AnimationClip rotateClip;

        LocomotionBlend(AnimationMixerPlayable mixer)
        {
            this.mixer = mixer;
        }

        public static LocomotionBlend Create(PlayableGraph graph, AnimationMixerPlayable parent, int parentPort)
        {
            var mixer = AnimationMixerPlayable.Create(graph, 3);
            graph.Connect(mixer, 0, parent, parentPort);
            return new LocomotionBlend(mixer);
        }

        public bool HasRotate => rotateClip != null;

        public bool HasClips => idleClip != null || moveClip != null || rotateClip != null;

        public float NormalizedTime
        {
            get
            {
                if (idleClip == null || idleClip.length <= 0f || !idle.IsValid())
                    return 0f;

                return (float)(idle.GetTime() / idleClip.length);
            }
        }

        public bool Matches(AnimationClip nextIdle, AnimationClip nextMove, AnimationClip nextRotate)
        {
            return idleClip == nextIdle && moveClip == nextMove && rotateClip == nextRotate;
        }

        public void SetClips(PlayableGraph graph, AnimationClip nextIdle, AnimationClip nextMove, AnimationClip nextRotate, float startNormalizedTime)
        {
            Clear(graph);

            idleClip = nextIdle;
            moveClip = nextMove;
            rotateClip = nextRotate;

            idle = Connect(graph, nextIdle, IdlePort, startNormalizedTime);
            move = Connect(graph, nextMove, MovePort, startNormalizedTime);
            rotate = Connect(graph, nextRotate, RotatePort, 0f);
        }

        public void SetWeights(in LocomotionWeights weights)
        {
            if (!mixer.IsValid())
                return;

            mixer.SetInputWeight(IdlePort, idleClip != null ? weights.Idle : 0f);
            mixer.SetInputWeight(MovePort, moveClip != null ? weights.Move : 0f);
            mixer.SetInputWeight(RotatePort, rotateClip != null ? weights.Rotate : 0f);
        }

        // A clip playable honours its own loop setting where a controller state looped it
        // regardless, so one imported without Loop Time freezes on its last frame.
        public void WrapNonLoopingClips()
        {
            Wrap(idle, idleClip);
            Wrap(move, moveClip);
            Wrap(rotate, rotateClip);
        }

        public void Clear(PlayableGraph graph)
        {
            Destroy(graph, ref idle);
            Destroy(graph, ref move);
            Destroy(graph, ref rotate);
            idleClip = null;
            moveClip = null;
            rotateClip = null;
        }

        static void Wrap(AnimationClipPlayable playable, AnimationClip clip)
        {
            if (clip == null || clip.isLooping || clip.length <= 0f || !playable.IsValid())
                return;

            var time = playable.GetTime();

            if (time >= clip.length)
                playable.SetTime(time % clip.length);
        }

        AnimationClipPlayable Connect(PlayableGraph graph, AnimationClip clip, int inputPort, float startNormalizedTime)
        {
            if (mixer.IsValid() && mixer.GetInput(inputPort).IsValid())
                graph.Disconnect(mixer, inputPort);

            if (clip == null)
                return default;

            var playable = AnimationClipPlayable.Create(graph, clip);
            playable.SetApplyFootIK(false);

            if (startNormalizedTime > 0f && clip.length > 0f)
                playable.SetTime(startNormalizedTime * clip.length);

            graph.Connect(playable, 0, mixer, inputPort);
            return playable;
        }

        static void Destroy(PlayableGraph graph, ref AnimationClipPlayable playable)
        {
            if (playable.IsValid())
                graph.DestroyPlayable(playable);

            playable = default;
        }
    }
}

#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    // A PlayableGraph so humanoid clips retarget through the avatar.
    internal sealed class PoseSampler : IDisposable
    {
        // A looping clip reads its very last instant as its first frame.
        const float END_MARGIN = 0.0001f;

        Animator animator;
        PlayableGraph graph;
        AnimationPlayableOutput output;
        AnimationClipPlayable playable;
        AnimationClip currentClip;

        Transform[] bindTransforms = Array.Empty<Transform>();
        Vector3[] bindPositions = Array.Empty<Vector3>();
        Quaternion[] bindRotations = Array.Empty<Quaternion>();
        Vector3[] bindScales = Array.Empty<Vector3>();

        public bool HasAnimator => animator != null;

        public bool IsHuman => animator != null && animator.isHuman;

        public void Bind(GameObject agent)
        {
            Dispose();

            animator = agent != null ? agent.GetComponentInChildren<Animator>(true) : null;

            if (animator == null)
                return;

            // The copy's controller would otherwise fight the graph for the pose.
            animator.runtimeAnimatorController = null;

            bindTransforms = animator.GetComponentsInChildren<Transform>(true);
            bindPositions = new Vector3[bindTransforms.Length];
            bindRotations = new Quaternion[bindTransforms.Length];
            bindScales = new Vector3[bindTransforms.Length];

            for (int i = 0; i < bindTransforms.Length; i++)
            {
                bindTransforms[i].GetLocalPositionAndRotation(out bindPositions[i], out bindRotations[i]);
                bindScales[i] = bindTransforms[i].localScale;
            }

            graph = PlayableGraph.Create("Civil AI Item Setup");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            output = AnimationPlayableOutput.Create(graph, "Pose", animator);
        }

        public void Sample(PoseTimelineSequence sequence, float time)
        {
            if (animator == null || !graph.IsValid())
                return;

            if (sequence == null
                || !sequence.TryLocate(time, out var location)
                || sequence.Segments[location.SegmentIndex].Clip == null
                || sequence.Segments[location.SegmentIndex].Clip.legacy)
            {
                RestoreBindPose();
                return;
            }

            var clip = sequence.Segments[location.SegmentIndex].Clip;

            if (clip != currentClip)
            {
                if (playable.IsValid())
                    playable.Destroy();

                playable = AnimationClipPlayable.Create(graph, clip);
                playable.SetApplyFootIK(false);
                playable.SetApplyPlayableIK(false);
                output.SetSourcePlayable(playable);
                currentClip = clip;
            }

            playable.SetTime(Mathf.Clamp(location.LocalTime, 0f, Mathf.Max(0f, clip.length - END_MARGIN)));
            graph.Evaluate();
        }

        void RestoreBindPose()
        {
            for (int i = 0; i < bindTransforms.Length; i++)
            {
                if (bindTransforms[i] == null)
                    continue;

                bindTransforms[i].SetLocalPositionAndRotation(bindPositions[i], bindRotations[i]);
                bindTransforms[i].localScale = bindScales[i];
            }
        }

        public void Dispose()
        {
            if (graph.IsValid())
                graph.Destroy();

            animator = null;
            currentClip = null;
            playable = default;
            output = default;
            bindTransforms = Array.Empty<Transform>();
        }
    }
}
#endif

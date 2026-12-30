#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PoseTimelineSequence
    {
        const float FALLBACK_FRAME_RATE = 30f;

        internal readonly struct Segment
        {
            public readonly string Label;
            public readonly AnimationClip Clip;
            public readonly float Length;

            public Segment(string label, AnimationClip clip, float length)
            {
                Label = label;
                Clip = clip;
                Length = Mathf.Max(0f, length);
            }

            public float FrameRate => Clip != null && Clip.frameRate > 0f ? Clip.frameRate : FALLBACK_FRAME_RATE;
        }

        internal readonly struct Location
        {
            public readonly int SegmentIndex;
            public readonly float SegmentStart;
            public readonly float LocalTime;

            public Location(int segmentIndex, float segmentStart, float localTime)
            {
                SegmentIndex = segmentIndex;
                SegmentStart = segmentStart;
                LocalTime = localTime;
            }
        }

        public static readonly PoseTimelineSequence Empty = new PoseTimelineSequence();

        readonly List<Segment> segments = new List<Segment>();

        public IReadOnlyList<Segment> Segments => segments;

        public int Count => segments.Count;

        public float Length { get; private set; }

        public PoseTimelineSequence Add(string label, float length, AnimationClip clip = null)
        {
            segments.Add(new Segment(label, clip, length));
            Length += segments[segments.Count - 1].Length;
            return this;
        }

        // A one-key pose clip has zero length and would never be landed on, so it gets a frame.
        public PoseTimelineSequence Add(string label, AnimationClip clip)
        {
            if (clip == null)
                return this;

            var frameRate = clip.frameRate > 0f ? clip.frameRate : FALLBACK_FRAME_RATE;

            return Add(label, Mathf.Max(clip.length, 1f / frameRate), clip);
        }

        public float StartOf(int index)
        {
            var start = 0f;

            for (int i = 0; i < index && i < segments.Count; i++)
                start += segments[i].Length;

            return start;
        }

        // A boundary belongs to the segment starting there; the very end holds the last frame.
        public bool TryLocate(float time, out Location location)
        {
            location = default;

            if (segments.Count == 0)
                return false;

            time = Mathf.Clamp(time, 0f, Length);

            var start = 0f;

            for (int i = 0; i < segments.Count; i++)
            {
                var end = start + segments[i].Length;

                if (time < end)
                {
                    location = new Location(i, start, time - start);
                    return true;
                }

                start = end;
            }

            var last = segments.Count - 1;
            var lastStart = Length - segments[last].Length;

            location = new Location(last, lastStart, segments[last].Length);
            return true;
        }
    }
}
#endif

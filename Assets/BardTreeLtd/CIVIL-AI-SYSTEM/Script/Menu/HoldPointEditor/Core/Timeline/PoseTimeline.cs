#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PoseTimeline : VisualElement
    {
        const string CROSSFADE_NOTE =
            "Each clip is shown on its own. At runtime the agent controller crossfades into a " +
            "Dynamic state over 0.25 s, so the first frames of a clip blend from the previous pose.";

        // EditorApplication.update runs far faster than a preview needs, and each step resamples and redraws.
        const double MIN_TICK_SECONDS = 1.0 / 60.0;

        public event Action<float> TimeChanged;

        PoseTimelineSequence sequence = PoseTimelineSequence.Empty;
        float time;
        bool playing;
        double lastTick;

        readonly Slider slider;
        readonly VisualElement segmentMarks;
        readonly Label readout;
        readonly Button playButton;
        readonly FloatField speedField;
        readonly Toggle loopToggle;

        public PoseTimeline()
        {
            style.paddingLeft = 6;
            style.paddingRight = 6;
            style.paddingTop = 4;
            style.paddingBottom = 4;
            style.borderTopWidth = 1;
            style.borderTopColor = new Color(0f, 0f, 0f, 0.35f);

            segmentMarks = new VisualElement();
            segmentMarks.style.height = 14;
            segmentMarks.style.marginLeft = 8;
            segmentMarks.style.marginRight = 8;
            segmentMarks.pickingMode = PickingMode.Ignore;
            Add(segmentMarks);

            slider = new Slider(0f, 1f) { tooltip = CROSSFADE_NOTE };
            slider.RegisterValueChangedCallback(evt => SetTime(evt.newValue));
            Add(slider);

            var controls = new VisualElement();
            controls.style.flexDirection = FlexDirection.Row;
            controls.style.alignItems = Align.Center;
            controls.style.flexWrap = Wrap.Wrap;
            Add(controls);

            controls.Add(MakeButton("|◀", "First frame", () => SetTime(0f)));
            controls.Add(MakeButton("◀", "Previous frame", () => StepFrame(-1)));
            playButton = MakeButton("Play", "Play / pause", TogglePlay);
            playButton.style.minWidth = 52;
            controls.Add(playButton);
            controls.Add(MakeButton("▶", "Next frame", () => StepFrame(1)));
            controls.Add(MakeButton("▶|", "Last frame", () => SetTime(sequence.Length)));

            speedField = new FloatField("Speed") { value = 1f };
            speedField.labelElement.style.minWidth = 40;
            speedField.style.width = 100;
            speedField.style.marginLeft = 10;
            speedField.RegisterValueChangedCallback(evt => speedField.SetValueWithoutNotify(Mathf.Clamp(evt.newValue, 0.01f, 10f)));
            controls.Add(speedField);

            loopToggle = new Toggle("Loop") { value = true };
            loopToggle.labelElement.style.minWidth = 30;
            loopToggle.style.marginLeft = 10;
            controls.Add(loopToggle);

            readout = new Label { tooltip = CROSSFADE_NOTE };
            readout.style.marginLeft = 10;
            readout.style.unityTextAlign = TextAnchor.MiddleLeft;
            readout.style.flexGrow = 1;
            readout.style.flexShrink = 1;
            readout.style.minWidth = 120;
            readout.style.overflow = Overflow.Hidden;
            readout.style.whiteSpace = WhiteSpace.NoWrap;
            readout.style.textOverflow = TextOverflow.Ellipsis;
            controls.Add(readout);

            RegisterCallback<DetachFromPanelEvent>(_ => Pause());

            SetSequence(PoseTimelineSequence.Empty);
        }

        public float Time => time;

        static Button MakeButton(string text, string tooltip, Action onClick)
        {
            var button = new Button(onClick) { text = text, tooltip = tooltip };
            button.style.minWidth = 28;
            return button;
        }

        public void SetSequence(PoseTimelineSequence value)
        {
            sequence = value ?? PoseTimelineSequence.Empty;

            slider.lowValue = 0f;
            slider.highValue = Mathf.Max(sequence.Length, 0.0001f);
            SetEnabled(sequence.Count > 0);

            if (sequence.Count == 0)
                Pause();

            RebuildSegmentMarks();
            SetTime(time);
        }

        void RebuildSegmentMarks()
        {
            segmentMarks.Clear();

            if (sequence.Count < 2 || sequence.Length <= 0f)
                return;

            for (int i = 0; i < sequence.Count; i++)
            {
                var mark = new Label(sequence.Segments[i].Label);
                mark.style.position = Position.Absolute;
                mark.style.left = Length.Percent(sequence.StartOf(i) / sequence.Length * 100f);
                mark.style.fontSize = 9;
                mark.style.borderLeftWidth = 1;
                mark.style.borderLeftColor = new Color(1f, 1f, 1f, 0.5f);
                mark.style.paddingLeft = 2;
                segmentMarks.Add(mark);
            }
        }

        public void SetTime(float value)
        {
            time = Mathf.Clamp(value, 0f, sequence.Length);
            slider.SetValueWithoutNotify(time);
            UpdateReadout();
            TimeChanged?.Invoke(time);
        }

        void StepFrame(int direction)
        {
            Pause();

            if (!sequence.TryLocate(time, out var location))
                return;

            var segment = sequence.Segments[location.SegmentIndex];
            var frame = Mathf.RoundToInt(location.LocalTime * segment.FrameRate) + direction;
            var target = location.SegmentStart + frame / segment.FrameRate;

            if (frame < 0 && location.SegmentIndex > 0)
            {
                var previous = sequence.Segments[location.SegmentIndex - 1];
                target = location.SegmentStart - 1f / previous.FrameRate;
            }

            SetTime(target);
        }

        void UpdateReadout()
        {
            if (!sequence.TryLocate(time, out var location))
            {
                readout.text = "No animation";
                return;
            }

            var segment = sequence.Segments[location.SegmentIndex];
            var frame = Mathf.FloorToInt(location.LocalTime * segment.FrameRate + 0.001f);
            var frames = Mathf.Max(1, Mathf.RoundToInt(segment.Length * segment.FrameRate));
            var label = sequence.Count > 1 ? $"  ·  {segment.Label}" : "";

            readout.text = $"{time:0.000}s / {sequence.Length:0.000}s  ·  frame {frame} / {frames}{label}";
        }

        void TogglePlay()
        {
            if (playing)
                Pause();
            else
                Play();
        }

        void Play()
        {
            if (playing || sequence.Count == 0)
                return;

            if (time >= sequence.Length)
                time = 0f;

            playing = true;
            lastTick = EditorApplication.timeSinceStartup;
            EditorApplication.update += Tick;
            playButton.text = "Pause";
        }

        public void Pause()
        {
            if (!playing)
                return;

            playing = false;
            EditorApplication.update -= Tick;
            playButton.text = "Play";
        }

        void Tick()
        {
            var now = EditorApplication.timeSinceStartup;

            if (now - lastTick < MIN_TICK_SECONDS)
                return;

            var next = time + (float)(now - lastTick) * speedField.value;
            lastTick = now;

            if (next >= sequence.Length)
            {
                if (loopToggle.value && sequence.Length > 0f)
                {
                    next %= sequence.Length;
                }
                else
                {
                    SetTime(sequence.Length);
                    Pause();
                    return;
                }
            }

            SetTime(next);
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using UnityEngine;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal enum ActionPreviewPlay
    {
        Standing,
        Seated,
        MountActionDismount,
        Mount,
        Dismount
    }

    // The timeline for a preview, and where the agent is at each moment of it, as SeatService moves it at runtime.
    internal sealed class ActionPlayback
    {
        enum Phase
        {
            Mount,
            Action,
            Dismount
        }

        readonly struct Span
        {
            public readonly Phase Phase;
            public readonly float Start;
            public readonly float Length;

            public Span(Phase phase, float start, float length)
            {
                Phase = phase;
                Start = start;
                Length = length;
            }
        }

        readonly List<Span> spans = new List<Span>();
        readonly ActionPointDraft point;
        readonly SeatDraft seat;

        ActionPlayback(ActionPointDraft point, SeatDraft seat)
        {
            this.point = point;
            this.seat = seat;
        }

        public PoseTimelineSequence Sequence { get; private set; } = PoseTimelineSequence.Empty;

        // Changes only when the timeline itself would, so a drag does not rebuild it every step.
        public string Signature { get; private set; } = "";

        public bool Seated => seat != null;

        public static ActionPlayback Build(ActionDraftState state, ActionPreviewPlay play, int setIndex)
        {
            var point = state.SelectedActionPoint;
            var seat = play == ActionPreviewPlay.Standing ? null : state.SelectedSeat;
            var playback = new ActionPlayback(point, seat);
            var sequence = new PoseTimelineSequence();

            if (seat == null)
                play = ActionPreviewPlay.Standing;

            if (play == ActionPreviewPlay.Mount || play == ActionPreviewPlay.MountActionDismount)
                playback.AddPhase(sequence, Phase.Mount, "Mount", seat.mountBehaviour, 0);

            if (point != null && (play == ActionPreviewPlay.Standing || play == ActionPreviewPlay.Seated || play == ActionPreviewPlay.MountActionDismount))
                playback.AddPhase(sequence, Phase.Action, ActionNames.TypeName(point.type), point.behaviour, setIndex);

            if (play == ActionPreviewPlay.Dismount || play == ActionPreviewPlay.MountActionDismount)
                playback.AddPhase(sequence, Phase.Dismount, "Dismount", seat.dismountBehaviour, 0);

            playback.Sequence = sequence.Count > 0 ? sequence : PoseTimelineSequence.Empty;
            playback.Signature = Describe(play, playback.Sequence);
            return playback;
        }

        void AddPhase(PoseTimelineSequence sequence, Phase phase, string title, EndpointBehaviour behaviour, int setIndex)
        {
            var start = sequence.Length;

            foreach (var (part, clip) in EndpointCopy.PreviewClips(behaviour, setIndex))
                sequence.Add($"{title} · {part}", clip);

            spans.Add(new Span(phase, start, sequence.Length - start));
        }

        public void Place(Transform agent, IActionAnchors preview, float time)
        {
            if (agent == null)
                return;

            if (seat == null)
            {
                var spot = preview.ActionAnchor(point) ?? preview.UseSpot;

                if (spot != null)
                    agent.SetPositionAndRotation(spot.position, Facing(spot));

                return;
            }

            var seatAnchor = preview.SeatAnchor(seat.key);

            if (seatAnchor == null)
                return;

            var from = preview.LocationAnchor(seat.key, false);
            var approach = from != null ? from.position : seatAnchor.position;
            var dismount = preview.LocationAnchor(seat.key, true);
            var leave = dismount != null ? dismount.position : approach;

            agent.SetPositionAndRotation(PositionAt(time, seatAnchor.position, approach, leave), seatAnchor.rotation);
        }

        Vector3 PositionAt(float time, Vector3 seatPosition, Vector3 approach, Vector3 leave)
        {
            // A phase with no clips takes no time, so it is never shown.
            var timed = spans.Where(candidate => candidate.Length > 0f).ToList();

            if (timed.Count == 0)
                return seatPosition;

            var span = timed.LastOrDefault(candidate => time >= candidate.Start);
            var elapsed = time - span.Start;
            var blend = seat.transitionStyle == MOUNT_TRANSITION_STYLE.BLEND;
            var progress = Progress(elapsed, span.Length, seat.transitionLeadIn);
            var finished = elapsed >= span.Length;
            var placedFirst = seat.transitionStyle == MOUNT_TRANSITION_STYLE.SNAP_FIRST;

            switch (span.Phase)
            {
                case Phase.Mount:
                    return blend ? Vector3.Lerp(approach, seatPosition, progress) : finished || placedFirst ? seatPosition : approach;
                case Phase.Dismount:
                    return blend ? Vector3.Lerp(seatPosition, leave, progress) : finished ? leave : seatPosition;
                default:
                    return seatPosition;
            }
        }

        // As SeatService.Progress: the lead-in comes off the front, while the animator crossfades in.
        static float Progress(float elapsed, float duration, float leadIn)
        {
            if (duration <= 0f)
                return 1f;

            if (duration <= leadIn)
                return Mathf.Clamp01(elapsed / duration);

            return Mathf.Clamp01((elapsed - leadIn) / (duration - leadIn));
        }

        // As FACE_USE_SPOT_FORWARD: turned to the way the spot faces, kept upright.
        static Quaternion Facing(Transform spot)
        {
            var forward = Vector3.ProjectOnPlane(spot.forward, Vector3.up);

            return forward.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
        }

        static string Describe(ActionPreviewPlay play, PoseTimelineSequence sequence)
        {
            var text = new StringBuilder(play.ToString());

            foreach (var segment in sequence.Segments)
                text.Append('|').Append(segment.Label).Append(':').Append(UnityObjectIdentity.KeyOf(segment.Clip)).Append(':').Append(segment.Length);

            return text.ToString();
        }
    }
}
#endif

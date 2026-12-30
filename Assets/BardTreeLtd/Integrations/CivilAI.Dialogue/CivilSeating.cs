using System;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.DialogueSystem.Debugging;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal sealed class CivilSeating
    {
        readonly StagingDefaults defaults;
        readonly Action<IAgentService, AnimationClip> playSeatedLoop;
        readonly Dictionary<IAgentService, CivilSeatAnchor> seated = new Dictionary<IAgentService, CivilSeatAnchor>();
        readonly HashSet<IAgentService> markSeatWarned = new HashSet<IAgentService>();

        public CivilSeating(StagingDefaults defaults, Action<IAgentService, AnimationClip> playSeatedLoop)
        {
            this.defaults = defaults;
            this.playSeatedLoop = playSeatedLoop;
        }

        public CivilSeatAnchor AnchorFor(IAgentService agent, DialogueMarkPoint mark)
        {
            var staged = new StagingSeat(mark, agent.transform.rotation, defaults.SeatApproachDistance);
            var seat = SeatAt(agent, mark);
            if (seat != null)
                return new CivilSeatServiceAnchor(seat, staged, defaults.Animations);

            if (markSeatWarned.Add(agent))
            {
                DialogueDebugLogger.WarnChat($"'{CivilActorNames.DisplayName(agent)}' sits on mark '{mark.MarkId}', which is not on a Civil AI seat, "
                                             + "so it stays on its NavMesh. Put the mark on a Civil seat for one off the ground.");
            }

            return new CivilMarkSeatAnchor(CivilAgents.MoveApplicatorOf(agent), staged, defaults.Animations);
        }

        // A mark on a mount (a bench, a cart) stands for one of its seats, not a seat of its own.
        static ISeatService SeatAt(IAgentService agent, DialogueMarkPoint mark)
        {
            if (mark.Source == null)
                return null;

            var seat = mark.Source.GetComponentInParent<ISeatService>();
            if (seat != null)
                return seat;

            var mount = mark.Source.GetComponentInParent<IMountService>();
            return mount != null ? mount.GetSeatFor(agent) ?? NearestOpenSeat(agent, mount, mark.Position) : null;
        }

        static ISeatService NearestOpenSeat(IAgentService agent, IMountService mount, Vector3 position)
        {
            ISeatService nearest = null;
            var nearestDistance = float.MaxValue;
            foreach (var seat in mount.GetSeats())
            {
                if (!UnityObjectLifetime.IsLive(seat) || !seat.IsAvailableTo(agent))
                    continue;

                var distance = Vector3.Distance(seat.transform.position, position);
                if (distance < nearestDistance)
                {
                    nearest = seat;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        public bool IsSeatedOn(IAgentService agent, CivilSeatAnchor anchor)
        {
            var current = CurrentAnchor(agent);
            return current != null && Vector3.Distance(current.Seat.position, anchor.Seat.position) <= defaults.ArrivalRadius;
        }

        public ICivilStage SitStage(IAgentService agent, CivilSeatAnchor anchor)
        {
            return new CivilSitStage(agent, anchor, CivilAgents.DynamicServiceOf(agent), defaults, OnSeated);
        }

        // Null for an agent already on its feet, so a move can always ask for one first.
        public ICivilStage StandStage(IAgentService agent)
        {
            var anchor = CurrentAnchor(agent);
            return anchor != null ? new CivilStandStage(agent, anchor, CivilAgents.DynamicServiceOf(agent), defaults, OnStood) : null;
        }

        public void SitNow(IAgentService agent, CivilSeatAnchor anchor)
        {
            if (IsSeatedOn(agent, anchor))
                return;

            StandNow(agent);
            if (!anchor.TryOccupy(agent))
            {
                DialogueDebugLogger.WarnChat($"'{CivilActorNames.DisplayName(agent)}' could not sit at {anchor.Seat.position}: the seat is taken.");
                return;
            }

            anchor.Hold(agent, anchor.Seat.position, anchor.Seat.rotation);
            OnSeated(agent, anchor);

            // With no seated loop, the sit clip's held last frame is the only seated pose there is.
            if (anchor.SeatedLoop == null)
                anchor.SitClips.Play(CivilAgents.DynamicServiceOf(agent), holdLastPose: true);
        }

        public void StandNow(IAgentService agent)
        {
            var anchor = CurrentAnchor(agent);
            if (anchor == null)
                return;

            anchor.Leave(agent);
            OnStood(agent);
        }

        // A seated agent rests in its seated loop, never in the locomotion idle that would stand it on the chair.
        public bool TryRestSeated(IAgentService agent)
        {
            var anchor = CurrentAnchor(agent);
            if (anchor == null)
                return false;

            if (anchor.SeatedLoop != null)
                playSeatedLoop(agent, anchor.SeatedLoop);

            return true;
        }

        // A seat the schedule put the agent on is read off its mount, so the cinematic can stand it up too.
        CivilSeatAnchor CurrentAnchor(IAgentService agent)
        {
            if (!UnityObjectLifetime.IsLive(agent))
                return null;

            var moveApplicator = CivilAgents.MoveApplicatorOf(agent);
            var mounted = moveApplicator != null && moveApplicator.HasMount();

            if (seated.TryGetValue(agent, out var anchor))
            {
                if (mounted || anchor is CivilMarkSeatAnchor)
                    return anchor;

                seated.Remove(agent);
            }

            var seat = mounted ? moveApplicator.GetMountInteractionService()?.GetSeatService() : null;
            if (!UnityObjectLifetime.IsLive(seat))
                return null;

            var seatTransform = seat.transform;
            var staged = new StagingSeat(new DialogueMarkPoint(seatTransform.name, seatTransform.position, seatTransform.forward, seatTransform),
                seatTransform.rotation, defaults.SeatApproachDistance);
            return new CivilSeatServiceAnchor(seat, staged, defaults.Animations);
        }

        void OnSeated(IAgentService agent, CivilSeatAnchor anchor)
        {
            seated[agent] = anchor;

            if (anchor.SeatedLoop != null)
                playSeatedLoop(agent, anchor.SeatedLoop);
        }

        void OnStood(IAgentService agent)
        {
            seated.Remove(agent);
            ReleaseHeldPose(agent);
        }

        static void ReleaseHeldPose(IAgentService agent)
        {
            var dynamicService = CivilAgents.DynamicServiceOf(agent);
            if (dynamicService != null && dynamicService.IsRunning())
                dynamicService.Cancel();
        }
    }
}

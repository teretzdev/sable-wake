using System;
using System.Collections;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.DialogueSystem.Settings;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;
using SharedAgentService = BardTreeLtd.Shared.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal sealed class CivilConversationApproach
    {
        readonly IAgentService agent;
        readonly IMoveApplicator moveApplicator;
        readonly ILookApplicator lookApplicator;
        readonly ConversationApproachSettings settings;
        readonly Func<float> deltaTime;

        public CivilConversationApproach(IAgentService agent, IApplicatorService applicator, ConversationApproachSettings settings, Func<float> deltaTime)
        {
            this.agent = agent;
            moveApplicator = applicator?.GetMoveApplicator();
            lookApplicator = applicator?.GetLookApplicator();
            this.settings = settings;
            this.deltaTime = deltaTime;
        }

        public IEnumerator ApproachAndFace(SharedAgentService partner)
        {
            var self = UnityObjectLifetime.TransformOf(agent);
            var other = UnityObjectLifetime.TransformOf(partner);
            if (self == null || other == null)
                yield break;

            var distance = settings.ConversationDistance;
            if (Vector3.Distance(self.position, other.position) > distance && moveApplicator != null)
            {
                var direction = (self.position - other.position).normalized;
                moveApplicator.MoveTo(other.position + direction * distance);
                yield return Walk(() => IsWithin(UnityObjectLifetime.TransformOf(partner), distance + settings.ArrivalRadius),
                    () => UnityObjectLifetime.IsLive(partner));
            }

            other = UnityObjectLifetime.TransformOf(partner);
            if (!UnityObjectLifetime.IsLive(agent) || other == null)
                yield break;

            yield return Face(other.position);
        }

        public IEnumerator TakePlace(ConversationCircleSlot slot)
        {
            if (moveApplicator != null)
            {
                moveApplicator.MoveTo(slot.Position);
                yield return Walk(() => IsWithin(slot.Position, settings.ArrivalRadius), () => true);
            }

            if (!UnityObjectLifetime.IsLive(agent))
                yield break;

            yield return Face(slot.FacePoint);
        }

        // Abandoned without stopping once anyone is destroyed; arriving, or running out of time, stops the walk where it is.
        IEnumerator Walk(Func<bool> arrived, Func<bool> goalIsLive)
        {
            var elapsed = 0f;
            while (elapsed < settings.WalkTimeoutSeconds)
            {
                if (!UnityObjectLifetime.IsLive(agent) || !goalIsLive())
                    yield break;

                if (arrived() || (moveApplicator.GetRemainingDistance() < settings.ArrivalRadius && !moveApplicator.IsMoving()))
                    break;

                elapsed += deltaTime();
                yield return null;
            }

            moveApplicator.Stop();
        }

        IEnumerator Face(Vector3 point)
        {
            if (lookApplicator == null)
                yield break;

            lookApplicator.Start(point, ignorePause: true);

            var elapsed = 0f;
            while (elapsed < settings.FaceTimeoutSeconds && lookApplicator.IsRunning())
            {
                if (!UnityObjectLifetime.IsLive(agent))
                    yield break;

                elapsed += deltaTime();
                yield return null;
            }

            if (lookApplicator.IsRunning())
                lookApplicator.Stop();
        }

        bool IsWithin(Transform target, float range)
        {
            return target != null && IsWithin(target.position, range);
        }

        bool IsWithin(Vector3 point, float range)
        {
            var self = UnityObjectLifetime.TransformOf(agent);
            return self != null && Vector3.Distance(self.position, point) <= range;
        }
    }
}

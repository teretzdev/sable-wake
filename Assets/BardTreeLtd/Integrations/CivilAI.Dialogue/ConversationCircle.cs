using System;
using System.Collections.Generic;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public static class ConversationCircle
    {
        // One slot per participant, in participant order, on a ring round their centroid whose neighbours stand `gap` apart.
        public static void Build(IReadOnlyList<IAgentService> participants, float gap, IList<ConversationCircleSlot> results)
        {
            if (results == null)
                return;

            results.Clear();

            var count = participants?.Count ?? 0;
            if (count == 0)
                return;

            var centroid = Vector3.zero;
            for (var i = 0; i < count; i++)
                centroid += PositionOf(participants[i]);

            centroid /= count;

            var radius = RingGeometry.RadiusFor(count, gap);
            var order = new int[count];
            var keys = new RingKey[count];

            for (var i = 0; i < count; i++)
            {
                var position = PositionOf(participants[i]);
                var offset = position - centroid;
                keys[i] = new RingKey(Mathf.Atan2(offset.z, offset.x), position.x, position.z);
                order[i] = i;
            }

            // Bearing order keeps anyone from crossing the ring; ties break on position so every participant assigns the same slots.
            Array.Sort(keys, order);

            var step = 2f * Mathf.PI / count;
            var baseAngle = keys[0].Bearing;
            var slots = new ConversationCircleSlot[count];

            for (var i = 0; i < count; i++)
            {
                var participantIndex = order[i];
                var angle = baseAngle + i * step;
                var position = centroid + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                position.y = PositionOf(participants[participantIndex]).y;

                slots[participantIndex] = new ConversationCircleSlot { Position = position, FacePoint = centroid };
            }

            for (var i = 0; i < count; i++)
                results.Add(slots[i]);
        }

        static Vector3 PositionOf(IAgentService participant)
        {
            var transform = UnityObjectLifetime.TransformOf(participant);
            return transform != null ? transform.position : Vector3.zero;
        }

        readonly struct RingKey : IComparable<RingKey>
        {
            readonly float x;
            readonly float z;

            public RingKey(float bearing, float x, float z)
            {
                Bearing = bearing;
                this.x = x;
                this.z = z;
            }

            public float Bearing { get; }

            public int CompareTo(RingKey other)
            {
                var byBearing = Bearing.CompareTo(other.Bearing);
                if (byBearing != 0)
                    return byBearing;

                var byX = x.CompareTo(other.x);
                return byX != 0 ? byX : z.CompareTo(other.z);
            }
        }
    }
}

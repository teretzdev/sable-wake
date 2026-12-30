using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Interrupt;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interest
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class InterestSpotVolume : MonoBehaviour
    {
        [SerializeField, Tooltip("The spot this volume feeds. Defaults to one on this object or a parent.")]
        InterestSpot spot;

        [SerializeField, Min(0.25f), Tooltip("Seconds between offer ticks while agents are inside. Jittered by a quarter either way.")]
        float offerTickInterval = 2f;

        [SerializeField, Min(1), Tooltip("Agents considered per tick, so a crowded volume stays cheap.")]
        int maxOffersPerTick = 4;

        readonly Dictionary<Collider, AgentInterruptReceiver> byCollider = new Dictionary<Collider, AgentInterruptReceiver>();
        readonly Dictionary<AgentInterruptReceiver, int> colliderCount = new Dictionary<AgentInterruptReceiver, int>();
        readonly List<AgentInterruptReceiver> occupants = new List<AgentInterruptReceiver>();

        Coroutine loop;
        int cursor;

        internal System.Func<float> Clock = () => Time.time;

        public InterestSpot Spot => spot != null ? spot : spot = GetComponentInParent<InterestSpot>();

        public int OccupantCount => occupants.Count;

        public bool IsTicking => loop != null;

        void Reset()
        {
            var collider = GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;

            var body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        void Awake()
        {
            var collider = GetComponent<Collider>();
            var body = GetComponent<Rigidbody>();

            if (collider != null && !collider.isTrigger)
                Debug.LogError("InterestSpotVolume: the collider must be a trigger, or agents walking through it will collide with it.", this);

            if (body != null && !body.isKinematic)
                Debug.LogError("InterestSpotVolume: the Rigidbody must be kinematic. It exists only so trigger events fire against agents, which carry no Rigidbody of their own.", this);
        }

        void OnTriggerEnter(Collider other)
        {
            var receiver = other != null ? other.GetComponentInParent<AgentInterruptReceiver>() : null;

            if (receiver == null || byCollider.ContainsKey(other))
                return;

            byCollider.Add(other, receiver);

            // An agent rig may carry several colliders; it is one occupant until the last leaves.
            colliderCount.TryGetValue(receiver, out int count);
            colliderCount[receiver] = count + 1;

            if (count == 0)
            {
                occupants.Add(receiver);
                EnsureTicking();
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other == null || !byCollider.TryGetValue(other, out var receiver))
                return;

            byCollider.Remove(other);
            Leave(receiver, 1);
        }

        void OnDisable()
        {
            if (loop != null)
            {
                StopCoroutine(loop);
                loop = null;
            }

            byCollider.Clear();
            colliderCount.Clear();
            occupants.Clear();
            Spot?.CancelAll();
        }

        public void Tick()
        {
            PruneMissingOccupants();

            var spot = Spot;

            if (spot == null)
                return;

            float now = Clock();
            spot.SweepLeases();

            if (occupants.Count == 0 || spot.EvaluateSpot(now) != InterestGateResult.Allowed)
                return;

            int budget = Mathf.Min(maxOffersPerTick, occupants.Count);

            for (int i = 0; i < budget; i++)
            {
                cursor = (cursor + 1) % occupants.Count;
                var receiver = occupants[cursor];

                if (spot.TryOffer(receiver, now) == InterestGateResult.Allowed)
                    break;
            }
        }

        void EnsureTicking()
        {
            if (loop == null && isActiveAndEnabled)
                loop = StartCoroutine(OfferLoop());
        }

        IEnumerator OfferLoop()
        {
            float jitterRange = offerTickInterval * 0.25f;

            while (occupants.Count > 0 || (Spot != null && Spot.ActiveVisitorCount > 0))
            {
                yield return new WaitForSeconds(offerTickInterval + UnityEngine.Random.Range(-jitterRange, jitterRange));
                Tick();
            }

            loop = null;
        }

        void PruneMissingOccupants()
        {
            for (int i = occupants.Count - 1; i >= 0; i--)
            {
                var receiver = occupants[i];

                if (receiver != null && receiver.isActiveAndEnabled)
                    continue;

                var dead = new List<Collider>();
                foreach (var pair in byCollider)
                    if (ReferenceEquals(pair.Value, receiver))
                        dead.Add(pair.Key);
                foreach (var collider in dead)
                    byCollider.Remove(collider);

                colliderCount.Remove(receiver);
                occupants.RemoveAt(i);
                Spot?.OnOccupantLeft(receiver != null ? receiver.Agent : null);
            }
        }

        void Leave(AgentInterruptReceiver receiver, int colliders)
        {
            if (!colliderCount.TryGetValue(receiver, out int count))
                return;

            count -= colliders;

            if (count > 0)
            {
                colliderCount[receiver] = count;
                return;
            }

            colliderCount.Remove(receiver);
            occupants.Remove(receiver);
            Spot?.OnOccupantLeft(receiver.Agent);
        }

        void OnDrawGizmosSelected()
        {
            var collider = GetComponent<Collider>();

            if (collider == null)
                return;

            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.35f);

            if (collider is SphereCollider sphere)
                Gizmos.DrawWireSphere(transform.TransformPoint(sphere.center), sphere.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z));
            else
                Gizmos.DrawWireCube(collider.bounds.center, collider.bounds.size);
        }
    }
}

using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Marks;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SharedAgent = BardTreeLtd.Shared.Agent.IAgentService;

namespace BardTreeLtd.CivilAiSystem.Service
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ServicePoint : MonoBehaviour, IInterruptSource
    {
        [SerializeField, Tooltip("The interrupt kind staff are asked to handle. Their job needs a duty carrying it.")]
        InterruptKind serveKind;

        [SerializeField, Tooltip("Where a serving member of staff stands. Required: the serve flow walks to one of these.")]
        MarkGroup staffMarks;

        [SerializeField, Tooltip("Optional. The building whose positioned agents are the staff. Defaults to whichever building lists the item this point sits on.")]
        BuildingService staffBuilding;

        [SerializeField, JobRoleId, Tooltip("Optional. Only staff holding this job are asked.")]
        string staffRoleIdFilter;

        [SerializeField, Tooltip("Used when no building can be resolved. Any component implementing the civil agent service.")]
        MonoBehaviour[] explicitStaff = Array.Empty<MonoBehaviour>();

        [SerializeField, Min(0.25f), Tooltip("Seconds between attempts to find someone to serve a waiting customer.")]
        float reofferIntervalSeconds = 2f;

        [SerializeField, Tooltip("Serve each customer once per visit; off, they are served again after the cooldown.")]
        bool serveOncePerVisit = true;

        [SerializeField, Min(0f), Tooltip("With serve-once off: seconds after a serve before the same customer is served again.")]
        float reserveCooldownSeconds = 20f;

        [SerializeField, Min(1f), Tooltip("How often the staff list is re-resolved.")]
        float staffRefreshSeconds = 5f;

        readonly Dictionary<Collider, SharedAgent> byCollider = new Dictionary<Collider, SharedAgent>();
        readonly Dictionary<SharedAgent, int> colliderCount = new Dictionary<SharedAgent, int>();
        readonly List<Customer> customers = new List<Customer>();
        readonly List<IAgentService> staffBuffer = new List<IAgentService>();

        List<IAgentService> staffCache;
        float staffCacheUntil = float.NegativeInfinity;
        BuildingService resolvedBuilding;
        bool buildingResolved;
        Coroutine loop;
        string sourceId;

        public event Action<SharedAgent, IAgentService> CustomerServed;

        internal Func<float> Clock = () => Time.time;

        internal Func<IReadOnlyList<IAgentService>> AgentSource = () => SettingsLoader.GetAgentObjectRepositoryService<IAgentService>()?.Get();

        public string SourceId => sourceId ??= $"service:{UnityObjectIdentity.KeyOf(this)}";

        public int WaitingCount => customers.Count;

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
            if (staffMarks == null)
                Debug.LogWarning("ServicePoint: no staff marks assigned; nobody can be sent to serve here.", this);
        }

        void Start()
        {
            if (!Application.isPlaying)
                return;

            var collider = GetComponent<Collider>();

            if (collider == null)
                return;

            // A collider already inside at scene start or after a load never raises OnTriggerEnter.
            var bounds = collider.bounds;
            foreach (var hit in Physics.OverlapBox(bounds.center, bounds.extents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                OnTriggerEnter(hit);
        }

        void OnTriggerEnter(Collider other)
        {
            var agent = other != null ? other.GetComponentInParent<SharedAgent>() : null;

            if (agent == null || byCollider.ContainsKey(other))
                return;

            byCollider.Add(other, agent);

            colliderCount.TryGetValue(agent, out int count);
            colliderCount[agent] = count + 1;

            if (count == 0)
            {
                customers.Add(new Customer(agent, Clock()));
                EnsureTicking();
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other == null || !byCollider.TryGetValue(other, out var agent))
                return;

            byCollider.Remove(other);

            if (!colliderCount.TryGetValue(agent, out int count))
                return;

            count--;

            if (count > 0)
            {
                colliderCount[agent] = count;
                return;
            }

            colliderCount.Remove(agent);
            Leave(agent);
        }

        void OnDisable()
        {
            if (loop != null)
            {
                StopCoroutine(loop);
                loop = null;
            }

            for (int i = customers.Count - 1; i >= 0; i--)
                Withdraw(customers[i]);

            customers.Clear();
            byCollider.Clear();
            colliderCount.Clear();
        }

        public void Tick()
        {
            float now = Clock();
            PruneMissingCustomers();

            for (int i = 0; i < customers.Count; i++)
            {
                var customer = customers[i];

                if (customer.Clerk != null && !UnityObjectLifetime.IsLive(customer.Clerk))
                    Withdraw(customer);

                if (customer.Clerk != null || !customer.NeedsService(now, serveOncePerVisit, reserveCooldownSeconds))
                    continue;

                TryAssignClerk(customer, now);
            }
        }

        public void OnInterruptEnded(IAgentService agent, InterruptRequest request, InterruptOutcome outcome)
        {
            var customer = customers.Find(candidate => ReferenceEquals(candidate.Request, request));

            if (customer == null)
                return;

            customer.StaffClaim?.Release();
            customer.Clerk = null;
            customer.Request = null;
            customer.StaffClaim = null;

            if (outcome != InterruptOutcome.Completed)
                return;

            customer.ServedAt = Clock();
            CustomerServed?.Invoke(customer.Occupant, agent);
        }

        bool TryAssignClerk(Customer customer, float now)
        {
            if (serveKind == null || staffMarks == null)
                return false;

            var staff = ResolveStaff(now);

            if (staff.Count == 0)
                return false;

            staffBuffer.Clear();
            foreach (var member in staff)
            {
                if (UnityObjectLifetime.IsLive(member))
                    staffBuffer.Add(member);
            }

            var here = transform.position;
            staffBuffer.Sort((a, b) => (a.transform.position - here).sqrMagnitude.CompareTo((b.transform.position - here).sqrMagnitude));

            foreach (var clerk in staffBuffer)
            {
                var receiver = clerk.gameObject.GetComponent<AgentInterruptReceiver>();

                if (receiver == null || receiver.IsInterrupted)
                    continue;

                if (!staffMarks.TryReserveNearest(clerk, out var claim))
                    return false;

                var request = new InterruptRequest(serveKind, this, claim, AbandonTier.Firm, issuedAt: now);
                var response = receiver.Offer(request);

                if (response.Accepted)
                {
                    customer.Clerk = clerk;
                    customer.Request = request;
                    customer.StaffClaim = claim;
                    return true;
                }

                claim.Release();
            }

            return false;
        }

        IReadOnlyList<IAgentService> ResolveStaff(float now)
        {
            if (staffCache != null && now < staffCacheUntil)
                return staffCache;

            staffCache = new List<IAgentService>();
            staffCacheUntil = now + staffRefreshSeconds;

            var building = ResolveBuilding();

            if (building != null)
            {
                var agents = AgentSource();
                var positions = building.GetAgentPositionService();

                if (agents != null && positions != null)
                {
                    foreach (var agent in agents)
                    {
                        if (!UnityObjectLifetime.IsLive(agent) || !positions.HasAgent(agent))
                            continue;

                        if (!string.IsNullOrEmpty(staffRoleIdFilter)
                            && building.GetAgentRelationship(agent)?.GetRoleId() != staffRoleIdFilter)
                            continue;

                        staffCache.Add(agent);
                    }
                }

                return staffCache;
            }

            foreach (var behaviour in explicitStaff)
            {
                if (behaviour is IAgentService agent)
                    staffCache.Add(agent);
            }

            return staffCache;
        }

        BuildingService ResolveBuilding()
        {
            if (staffBuilding != null)
                return staffBuilding;

            if (buildingResolved)
                return resolvedBuilding;

            buildingResolved = true;

            var item = GetComponentInParent<Item>();

            if (item == null)
                return null;

            foreach (var building in FindObjectsByType<BuildingService>(FindObjectsSortMode.None))
            {
                if (building.GetItems()?.Contains(item) == true)
                {
                    resolvedBuilding = building;
                    break;
                }
            }

            return resolvedBuilding;
        }

        void EnsureTicking()
        {
            if (loop == null && isActiveAndEnabled && Application.isPlaying)
                loop = StartCoroutine(OfferLoop());
        }

        IEnumerator OfferLoop()
        {
            float jitterRange = reofferIntervalSeconds * 0.25f;

            while (customers.Count > 0)
            {
                yield return new WaitForSeconds(reofferIntervalSeconds + UnityEngine.Random.Range(-jitterRange, jitterRange));
                Tick();
            }

            loop = null;
        }

        void PruneMissingCustomers()
        {
            for (int i = customers.Count - 1; i >= 0; i--)
            {
                var occupant = customers[i].Occupant;

                if (UnityObjectLifetime.IsLive(occupant))
                    continue;

                var dead = new List<Collider>();
                foreach (var pair in byCollider)
                    if (ReferenceEquals(pair.Value, occupant))
                        dead.Add(pair.Key);
                foreach (var collider in dead)
                    byCollider.Remove(collider);

                colliderCount.Remove(occupant);
                Withdraw(customers[i]);
                customers.RemoveAt(i);
            }
        }

        void Leave(SharedAgent agent)
        {
            int index = customers.FindIndex(candidate => ReferenceEquals(candidate.Occupant, agent));

            if (index < 0)
                return;

            Withdraw(customers[index]);
            customers.RemoveAt(index);
        }

        void Withdraw(Customer customer)
        {
            if (customer.Clerk == null)
                return;

            var receiver = UnityObjectLifetime.IsLive(customer.Clerk) ? customer.Clerk.gameObject.GetComponent<AgentInterruptReceiver>() : null;

            if (receiver != null && ReferenceEquals(receiver.Active, customer.Request))
                receiver.TryCancel();

            customer.StaffClaim?.Release();
            customer.Clerk = null;
            customer.Request = null;
            customer.StaffClaim = null;
        }

        sealed class Customer
        {
            public Customer(SharedAgent occupant, float arrivedAt)
            {
                Occupant = occupant;
                ArrivedAt = arrivedAt;
            }

            public SharedAgent Occupant { get; }
            public float ArrivedAt { get; }
            public float? ServedAt { get; set; }
            public IAgentService Clerk { get; set; }
            public InterruptRequest Request { get; set; }
            public MarkClaim StaffClaim { get; set; }

            public bool NeedsService(float now, bool oncePerVisit, float cooldown)
            {
                if (!ServedAt.HasValue)
                    return true;

                return !oncePerVisit && now >= ServedAt.Value + cooldown;
            }
        }
    }
}

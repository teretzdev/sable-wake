using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Marks
{
    public sealed class MarkGroup : MonoBehaviour
    {
        [SerializeField, Tooltip("One transform per mark. Position is where the agent stands; forward is the way it faces.")]
        Transform[] marks = Array.Empty<Transform>();

        [SerializeField, Tooltip("Optional. Travels with the agent's action so an endpoint authored on this item's POIs still finds it.")]
        Item goalItem;

        MarkLedger ledger;

        public event Action<int, IAgentService> MarkReserved;

        public event Action<int, IAgentService> MarkReleased;

        public bool IsValid { get; private set; } = true;

        public Item GoalItem => goalItem;

        public int Count => marks.Length;

        public int FreeCount => Ledger.FreeCount;

        MarkLedger Ledger => ledger ??= new MarkLedger(marks.Length);

        void OnEnable()
        {
            IsValid = true;
        }

        void OnDisable()
        {
            ReleaseAll();
            IsValid = false;
        }

        public Transform GetMarkTransform(int index)
        {
            return index >= 0 && index < marks.Length ? marks[index] : null;
        }

        public bool IsOccupied(int index)
        {
            return Ledger.HolderOf(index) != null;
        }

        public IAgentService HolderOf(int index)
        {
            return Ledger.HolderOf(index) as IAgentService;
        }

        public bool HasSpace()
        {
            return IsValid && Ledger.FreeCount > 0;
        }

        public MarkClaim GetHeld(IAgentService agent)
        {
            int index = Ledger.IndexOf(agent);
            return index >= 0 ? new MarkClaim(this, index, agent) : null;
        }

        public bool TryReserve(int index, IAgentService agent, out MarkClaim claim)
        {
            claim = null;

            if (!IsValid || !Ledger.TryReserve(index, agent))
                return false;

            claim = new MarkClaim(this, index, agent);
            MarkReserved?.Invoke(index, agent);
            return true;
        }

        public bool TryReserveNearest(IAgentService agent, out MarkClaim claim)
        {
            claim = null;

            if (!IsValid || agent == null)
                return false;

            if (!Ledger.TryReserveNearest(agent, agent.transform.position, PositionOf, out int index))
                return false;

            claim = new MarkClaim(this, index, agent);
            MarkReserved?.Invoke(index, agent);
            return true;
        }

        public bool Release(IAgentService agent)
        {
            int index = Ledger.IndexOf(agent);

            if (index < 0 || !Ledger.Release(agent))
                return false;

            MarkReleased?.Invoke(index, agent);
            return true;
        }

        public void ReleaseAll()
        {
            if (ledger == null)
                return;

            for (int i = 0; i < ledger.Count; i++)
            {
                if (ledger.HolderOf(i) is IAgentService holder)
                {
                    ledger.Release(holder);
                    MarkReleased?.Invoke(i, holder);
                }
            }
        }

        Vector3 PositionOf(int index)
        {
            var mark = marks[index];
            return mark != null ? mark.position : new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        }

        void OnDrawGizmos()
        {
            if (marks == null)
                return;

            for (int i = 0; i < marks.Length; i++)
            {
                var mark = marks[i];

                if (mark == null)
                    continue;

                Gizmos.color = !IsValid ? Color.grey : IsOccupied(i) ? Color.yellow : Color.green;
                Gizmos.DrawWireSphere(mark.position, 0.2f);
                Gizmos.DrawLine(mark.position, mark.position + mark.forward * 0.6f);
            }
        }
    }
}

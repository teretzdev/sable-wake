using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Marks
{
    public sealed class MarkClaim : IInterruptTargetProvider
    {
        public MarkClaim(MarkGroup group, int index, IAgentService holder)
        {
            Group = group;
            Index = index;
            Holder = holder;
        }

        public MarkGroup Group { get; }

        public int Index { get; }

        public IAgentService Holder { get; }

        public bool IsValid => Group != null && Group.IsValid && ReferenceEquals(Group.HolderOf(Index), Holder);

        public Item GoalItem => Group != null ? Group.GoalItem : null;

        public bool TryGetStandPoint(IAgentService agent, out Vector3 position, out Vector3? facing)
        {
            position = default;
            facing = null;

            if (!IsValid)
                return false;

            var mark = Group.GetMarkTransform(Index);

            if (mark == null)
                return false;

            position = mark.position;
            facing = mark.forward;
            return true;
        }

        public void Release()
        {
            if (IsValid)
                Group.Release(Holder);
        }
    }
}

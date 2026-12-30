using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Interest
{
    public sealed class ItemUseSpotTarget : IInterruptTargetProvider
    {
        readonly InterestSpot spot;
        readonly Item item;
        readonly IAgentService holder;

        public ItemUseSpotTarget(InterestSpot spot, Item item, IAgentService holder)
        {
            this.spot = spot;
            this.item = item;
            this.holder = holder;
        }

        public IAgentService Holder => holder;

        public bool IsValid => spot != null && item != null && spot.IsSoloHolder(holder);

        public Item GoalItem => item;

        public bool TryGetStandPoint(IAgentService agent, out Vector3 position, out Vector3? facing)
        {
            position = default;
            facing = null;

            if (!IsValid)
                return false;

            var useSpot = UseSpot.Resolve(item);

            if (useSpot == null)
                return false;

            position = useSpot.position;
            facing = useSpot.forward;
            return true;
        }
    }
}

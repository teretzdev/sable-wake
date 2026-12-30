using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    // call from MutationApplier
    public class LookingService : ILookingService
    {
        readonly ILocateSevice locateSevice;

        public LookingService(ILocateSevice locateSevice)
        {
            this.locateSevice = locateSevice;
        }

        public Vector3? FaceClosestItem(IAgentService agent)
        {
            float closestDistance = 0;
            Item currentItem = null;

            List<Item> items = locateSevice.GetLocaLItems(agent.transform.position, 150f, false);

            foreach (Item candidate in items)
            {
                float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                if (closestDistance == 0 || current_distance < closestDistance)
                {
                    closestDistance = current_distance;
                    currentItem = candidate;
                }
            }

            if (currentItem != null)
            {
                return currentItem.transform.position;
            }

            return null;
        }

        public Vector3? FaceClosestOwnedItem(IAgentService agent)
        {
            float closest_distance = 0;
            Item currentItem = null;

            List<Item> items = locateSevice.GetItems(agent, false, OWNERSHIP.ALL);

            foreach (Item candidate in items)
            {
                float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                if (closest_distance == 0 || current_distance < closest_distance)
                {
                    closest_distance = current_distance;
                    currentItem = candidate;
                }
            }

            if (currentItem != null)
            {
                return LookTarget.Facing(currentItem.transform.position, currentItem.transform.forward);
            }

            return null;
        }

        public Vector3? FaceSameAsSelectedItem(IAgentService agent)
        {
            Vector3? pointTowards = null;

            Item item = agent.GetAgentState().GetActionProcess().GetGoalItem();

            if (item != null)
            {
                pointTowards = LookTarget.Facing(item.transform.position, item.transform.forward);

                if (pointTowards.HasValue)
                {
                    return pointTowards.Value;
                }
            }

            return null;

        }

        public Vector3? FaceSameAsClosestItem(IAgentService agent)
        {
            float closestDistance = 0;
            Item currentItem = null;

            List<Item> items = locateSevice.GetLocaLItems(agent.transform.position, 150f, false);

            foreach (Item candidate in items)
            {
                float current_distance = Vector3.Distance(agent.transform.position, candidate.transform.position);

                if (closestDistance == 0 || current_distance < closestDistance)
                {
                    closestDistance = current_distance;
                    currentItem = candidate;
                }
            }

            if (currentItem != null)
            {
                return LookTarget.Facing(currentItem.transform.position, currentItem.transform.forward);
            }

            return null;
        }
    }
}

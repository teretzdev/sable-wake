using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public class GoalValidation : IGoalValidation
    {
        public Vector3? HasValidGoal(Item item, ItemSearch search, int? useSpotActionId = null)
        {
            Vector3? waypoint = null;

            if (item != null)
            {
                if(search.MetsSearch(item))
                {
                    // The use spot, not the item centre: this waypoint is what the arrival
                    // checks measure against, and ActionLocation walks the agent to the spot.
                    waypoint = UseSpot.Resolve(item, useSpotActionId).position;
                }
            }

            return waypoint;
        }
    }
}

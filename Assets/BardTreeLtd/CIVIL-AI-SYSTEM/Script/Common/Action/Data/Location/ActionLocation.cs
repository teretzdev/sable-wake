using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using CivilAction = BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Action;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public class ActionLocation : IActionLocation
    {
        readonly Vector3? position;
        readonly Item item;
        readonly int? useSpotActionId;
        readonly bool waypointOverride;

        public ActionLocation(Vector3? position, Item item)
        {
            this.position = position;
            this.item = item;
        }

        public ActionLocation(Vector3 position)
        {
            this.position = position;
            item = null;
        }

        public ActionLocation(Item item)
        {
            position = null;
            this.item = item;
        }

        /// <summary>
        /// Targets the use spot the action asks for, where it declares one.
        /// </summary>
        public ActionLocation(Item item, CivilAction action)
        {
            position = null;
            this.item = item;
            useSpotActionId = UseSpot.ActionId(action);
        }

        /// <summary>
        /// Keeps <paramref name="item"/> as the goal item but walks to <paramref name="waypoint"/>.
        /// </summary>
        /// <remarks>
        /// For destinations the item cannot name through a POI -- a mount's per-seat approach
        /// point, where every seat shares one Action POI but each is boarded from its own spot.
        /// The item still has to travel with it, or the endpoint behaviour loses the POI its
        /// animations are authored on.
        /// </remarks>
        public ActionLocation(Item item, Vector3 waypoint)
        {
            position = waypoint;
            this.item = item;
            waypointOverride = true;
        }

        public bool IsObject()
        {
            return item != null;
        }

        public Item GetItem()
        {
            return item;
        }

        public Vector3 Position()
        {
            // The override first: it is the only way to name a point on an item that its POIs
            // do not describe, and an item is still carried alongside it.
            if (waypointOverride && position.HasValue)
                return position.Value;

            if(item)
                return UseSpot.Resolve(item, useSpotActionId).position;

            return position.Value;
        }
    }
}

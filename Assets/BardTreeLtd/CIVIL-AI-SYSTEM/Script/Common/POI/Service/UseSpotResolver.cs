using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public class UseSpotResolver : IUseSpotResolver
    {
        public Transform Resolve(Item item, int? actionId = null)
        {
            if (item == null)
                return null;

            if (actionId.HasValue)
            {
                var actionSpot = FindActionSpot(item, actionId.Value);

                if (actionSpot != null)
                    return actionSpot;
            }

            var defaultSpot = item.GetDefaultUseSpot();

            return defaultSpot != null ? defaultSpot : item.transform;
        }

        /// <summary>
        /// The centre of the first Action POI carrying <paramref name="actionId"/>, or null
        /// when the item declares no such POI or the one it declares has no centre set.
        /// </summary>
        /// <remarks>
        /// Filters by hand rather than through POISearch so that a matching POI with no centre
        /// set falls through to the next candidate instead of ending the search -- POISearch
        /// would hand back the first match by type alone and resolve to null.
        /// </remarks>
        static Transform FindActionSpot(Item item, int actionId)
        {
            var collection = item.GetActionPOICollectionService();

            if (collection == null)
                return null;

            var pois = collection.GetAllPOIs();

            for (var i = 0; i < pois.Length; i++)
            {
                if (pois[i] == null || pois[i].GetTypeValue() != actionId)
                    continue;

                var centre = pois[i].GetPosition();

                if (centre != null)
                    return centre;
            }

            return null;
        }
    }
}

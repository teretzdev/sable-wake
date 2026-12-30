using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    public interface IUseSpotResolver
    {
        /// <summary>
        /// The transform an agent should stand on to use this item.
        /// </summary>
        /// <remarks>
        /// Resolved in three tiers, first hit wins: the Action POI whose type matches
        /// <paramref name="actionId"/>, the item's default use spot, then the item itself.
        /// Only a null item resolves to null.
        /// </remarks>
        Transform Resolve(Item item, int? actionId = null);
    }
}

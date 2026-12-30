using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

using CivilAction = BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Action;

namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    /// <summary>
    /// Entry point for "where does an agent stand to use this item".
    /// </summary>
    public static class UseSpot
    {
        /// <summary>Name of the child transform used when an action names no POI of its own.</summary>
        public const string CHILD_NAME = "Use Spot";

        static IUseSpotResolver resolver = new UseSpotResolver();

        /// <summary>Swaps the resolver; pass null to restore the default.</summary>
        public static void SetResolver(IUseSpotResolver value)
        {
            resolver = value ?? new UseSpotResolver();
        }

        public static Transform Resolve(Item item, int? actionId = null)
        {
            return resolver.Resolve(item, actionId);
        }

        /// <summary>
        /// The POI type an action wants to stand on, or null when it does not drive a POI.
        /// </summary>
        /// <remarks>
        /// Gated on poiAction so that only actions which opted into POI behaviour reach the
        /// per-action tier -- everything else falls through to the item's default use spot.
        /// </remarks>
        public static int? ActionId(CivilAction action)
        {
            var endpointBehaviour = action?.endpointBehaviour;

            if (endpointBehaviour == null || !endpointBehaviour.poiAction)
                return null;

            return endpointBehaviour.actionId;
        }
    }
}

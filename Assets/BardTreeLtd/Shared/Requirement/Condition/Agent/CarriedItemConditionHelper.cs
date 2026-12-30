#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL
using System;
using System.Reflection;
using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.Shared.Requirements.Conditions.Agent
{
    internal static class CarriedItemConditionHelper
    {
        private const string CivilAiAssemblyName = "BardTreeLtd.CivilAI";
        private const string OwnershipTypeName = "BardTreeLtd.CivilAiSystem.Civil.Ownership.OWNERSHIP";
        private const string ItemSearchTypeName = "BardTreeLtd.CivilAiSystem.Common.Inventory.ItemSearch";

        public static bool HasCarriedItem(IAgentService agent, int? nameKey = null, int? typeKey = null, int? sizeKey = null)
        {
            if (agent == null)
                return false;

            var getOwnershipService = agent.GetType().GetMethod("GetOwnershipService", BindingFlags.Instance | BindingFlags.Public);
            var ownershipService = getOwnershipService?.Invoke(agent, null);

            if (ownershipService == null)
                return false;

            var ownershipType = Type.GetType($"{OwnershipTypeName}, {CivilAiAssemblyName}");
            var itemSearchType = Type.GetType($"{ItemSearchTypeName}, {CivilAiAssemblyName}");

            if (ownershipType == null || itemSearchType == null)
                return false;

            var selfOwnership = Enum.Parse(ownershipType, "SELF");
            var itemSearch = Activator.CreateInstance(itemSearchType, nameKey, typeKey, sizeKey, null, null);
            var hasItem = ownershipService.GetType().GetMethod("HasItem", BindingFlags.Instance | BindingFlags.Public);

            if (hasItem == null)
                return false;

            return hasItem.Invoke(ownershipService, new[] { selfOwnership, itemSearch }) as bool? == true;
        }
    }
}
#endif

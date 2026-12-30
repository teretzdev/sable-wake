using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IBuildingService : IMonoBehaviour
    {
        bool Setup(IBuildingData data, GameObject obj = null);

        ISuiteService GetSuiteService();

        IAgentPositionService GetAgentPositionService();

        IBuildingRelationship GetAgentRelationship(IAgentService agent);

        IZoneService GetZoneService();

        Vector3 GetEntrance();

        BUILDING_TYPE? GetCurrentType();

        List<Item> GetItems(ItemSearch search = null);

        bool RemoveItem(Item item);

        void AddItem(Item item);

        void SetItems(List<Item> items);

        IRouteAction[] GetRoute(PositiveNumberAndZero id = null);

        void AddRoute(IRouteAction routeAction, PositiveNumberAndZero id = null);

        bool ResetBuilding();

        bool IsEnabled();

        void SetEnabled(bool value);
    }

}
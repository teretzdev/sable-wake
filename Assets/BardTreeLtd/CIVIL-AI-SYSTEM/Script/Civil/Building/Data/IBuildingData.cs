using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IBuildingData
    {
        Vector3? GetEntrance();

        BUILDING_TYPE GetCurrentType();

        List<Item> GetItems(ItemSearch search = null);

        bool RemoveItem(Item item);

        void AddItem(Item item);

        void SetItems(List<Item> items);

        IRouteAction[] GetRoute(PositiveNumberAndZero id = null);

        void UpsertRoute(IRouteAction routeAction, PositiveNumberAndZero id = null);

        IZoneService GetZoneService();

        IAgentPositionService GetAgentPositionService();

        ISuiteService GetSuiteService();

        bool Setup(GameObject obj, ISuiteService suiteService, IAgentPositionService agentPositionService);

        bool Reset();
    }
}
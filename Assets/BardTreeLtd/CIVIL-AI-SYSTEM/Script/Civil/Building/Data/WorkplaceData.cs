using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using System.Linq;
using System;
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.Shared.Utils.Base;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    [Serializable]
    public class WorkplaceData : IBuildingData
    {
        [SerializeReference] List<Item> assets = new List<Item>();
        [SerializeReference] List<IRouteAction> route = new List<IRouteAction>();
        [SerializeReference] IZoneService zoneService;

        [SerializeReference] ISuiteService suiteService;
        [SerializeReference] IAgentPositionService agentPositionService;

        public WorkplaceData()
        {

        }

        public WorkplaceData(List<Item> assets = null, List<IRouteAction> route = null, IZoneService zones = null)
        {
            this.assets = assets;
            this.route = route;
            this.zoneService = zones;
        }

        public IAgentPositionService GetAgentPositionService()
        {
            return agentPositionService;
        }

        public ISuiteService GetSuiteService()
        {
            return suiteService;
        }

        public Vector3? GetEntrance()
        {
            return null;
        }

        public List<Item> GetItems(ItemSearch search = null)
        {
            if(search == null)
                return assets;

            if (!search.TypeKey.HasValue)
            {
                var itemsByName = assets.ToLookup(i => i.GetNameKey(), i => i);

                return itemsByName[search.NameKey.Value].ToList();
            }

            if (!search.NameKey.HasValue)
            {
                // Keyed by type, so it must be looked up by type. This indexed by
                // search.NameKey.Value -- the one key the caller did NOT supply in this
                // branch, so it read back as 0 and matched the wrong items. The lookup was
                // also cast to Lookup<int, Item> while GetTypeKey returns int?, which threw
                // InvalidCastException before the wrong key could even be used.
                var itemsByType = assets.ToLookup(i => i.GetTypeKey(), i => i);

                return itemsByType[search.TypeKey.Value].ToList();
            }

            Tuple<int?, int> candidate = new Tuple<int?, int>(search.TypeKey.Value, search.NameKey.Value);
            var keyItemsByTypeAndName = assets.ToLookup(x => Tuple.Create(x.GetTypeKey(), x.GetNameKey()));

            return keyItemsByTypeAndName[candidate].ToList();
        }

        public bool RemoveItem(Item item)
        {
            return assets.Remove(item);
        }

        public void AddItem(Item item)
        {
            assets.Add(item);
        }

        public void SetItems(List<Item> items)
        {
            assets = items;
        }

        public IZoneService GetZoneService()
        {
            return zoneService;
        }

        public bool Reset()
        {
            return true;
        }

        public void SetMax(int value)
        {
            throw new NotImplementedException();
        }

        public bool Setup(GameObject obj, ISuiteService suiteService, IAgentPositionService agentPositionService)
        {
            this.suiteService = suiteService;
            this.agentPositionService = agentPositionService;

            return true;
        }

        public IRouteAction[] GetRoute(PositiveNumberAndZero id = null)
        {
            if (id == null)
                return route != null ? route.ToArray() : new RouteAction[0];

            return new IRouteAction[]{
                route[id.ValueOf()]
            };
        }

        public void UpsertRoute(IRouteAction routeAction, PositiveNumberAndZero id = null)
        {
            if (id == null)
            {
                route.Add(routeAction);
            }
            else
            {
                if (id.ValueOf() > route.Count)
                {
                    Debug.LogWarning("Route out of range");
                    return;
                }

                route[id.ValueOf()] = routeAction;
            }
        }


        public BUILDING_TYPE GetCurrentType()
        {
            return BUILDING_TYPE.WORKPLACE;
        }
    }
}

using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{  
    [System.Serializable]
    public class HouseData : IBuildingData
    {
        [SerializeReference] ISuiteService suiteService;
        [SerializeReference] IAgentPositionService agentPositionService;

        public HouseData() { }

        public bool Setup(GameObject obj, ISuiteService suiteService, IAgentPositionService agentPositionService)
        {
            this.suiteService = suiteService;
            this.agentPositionService = agentPositionService;

            return true;
        }

        public IAgentPositionService GetAgentPositionService() 
        { 
            return agentPositionService; 
        }

        public Vector3? GetEntrance()
        {
            return null;
        }

        public List<Item> GetItems(ItemSearch search = null)
        {
            List<Item> items = new List<Item>();

            foreach (var room in suiteService.GetRooms())
            {
                items.AddRange(room.GetItems(search));
            }

            return items;
        }

        public bool RemoveItem(Item item)
        {
            throw new System.NotImplementedException();
        }

        public void AddItem(Item item)
        {
            throw new System.NotImplementedException();
        }

        public void SetItems(List<Item> items)
        {
            throw new System.NotImplementedException();
        }

        public ISuiteService GetSuiteService()
        {
            return suiteService;
        }

        public bool Reset()
        {
            
            return true;
        }

        public IRouteAction[] GetRoute(PositiveNumberAndZero id = null) {
            return null;
        }

        public void UpsertRoute(IRouteAction routeAction, PositiveNumberAndZero id = null)
        {
            return;
        }


        public BUILDING_TYPE GetCurrentType()
        {
            return BUILDING_TYPE.HOUSE;
        }

        public IZoneService GetZoneService()
        {
            return null;
        }
    }
}

using BardTreeLtd.CivilAiSystem.Agent;
#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent.Inspector.Gizmo;
#endif
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class BuildingService : MonoBehaviour, IBuildingService
    {
        [SerializeReference] IBuildingData data;
        [SerializeReference] ISuiteService suite;
        [SerializeReference] IAgentPositionService agentPosition;

        public BuildingService() { }

        public bool Setup(IBuildingData data, GameObject obj = null)
        {
            this.data = data;
            this.suite = data?.GetSuiteService() == null ? null : data.GetSuiteService();
            this.agentPosition = data?.GetAgentPositionService() == null ? null : data.GetAgentPositionService();

            if (obj == null)
            {
                obj = gameObject;
            }

            if (data != null)
            {
                CivilAISaveSetupBridge.EnsureSaveSetup(this);
                return data.Setup(obj, suite, agentPosition);
            }

            CivilAISaveSetupBridge.EnsureSaveSetup(this);
            return false;
        }

        public ISuiteService GetSuiteService()
        {
            return suite;
        }

        public IAgentPositionService GetAgentPositionService()
        {
            return agentPosition;
        }

        public IBuildingRelationship GetAgentRelationship(IAgentService agent)
        {
            // "No relationship" is already this method's answer for an agent holding no
            // position, so an unconfigured building and a position carrying no data are the
            // same answer rather than two different NullReferenceExceptions.
            if (agentPosition == null)
                return null;

            var position = agentPosition.Get(agent);

            if (position == null)
                return null;

            var data = position.Get();

            if (data == null)
                return null;

            var relationship = new BuildingRelationship();
            relationship.Setup(data.GetTimeWindow(), data.GetRoleId(), data.GetRole(), this);

            return relationship;
        }

        public Vector3 GetEntrance()
        {
            // Guarded like GetCurrentType, and unlike the item/route/zone pass-throughs below:
            // this method already has a sensible answer without data -- the scene fallback --
            // so a building whose data has not been assigned yet reports where it stands
            // rather than throwing.
            Vector3? result = data?.GetEntrance();

            if (result != null)
                return result.Value;

            return FindEntrance(gameObject);
        }

        public List<Item> GetItems(ItemSearch search = null)
        {
            return data.GetItems(search);
        }

        public bool RemoveItem(Item item)
        {
            return data.RemoveItem(item);
        }

        public void AddItem(Item item)
        {
            data.AddItem(item);
        }

        public void SetItems(List<Item> items)
        {
            data.SetItems(items);
        }

        public IRouteAction[] GetRoute(PositiveNumberAndZero id = null)
        {
            if (id == null)
                return data.GetRoute();

            return data.GetRoute(id);
        }

        public void UpsertRoute(IRouteAction routeAction, PositiveNumberAndZero id = null)
        {
            data.UpsertRoute(routeAction, id);
        }

        public void AddRoute(IRouteAction routeAction, PositiveNumberAndZero id = null)
        {
            data.UpsertRoute(routeAction, id);
        }

        public IZoneService GetZoneService()
        {
            return data.GetZoneService();
        }

        public BUILDING_TYPE? GetCurrentType()
        {
            if (data == null)
                return null;

            return data.GetCurrentType();
        }

        public bool ResetBuilding()
        {
            return data.Reset();
        }

        public bool IsEnabled()
        {
            return enabled;
        }

        public void SetEnabled(bool value)
        {
            enabled = value; 
        }

        private Vector3 FindEntrance(GameObject parent)
        {
            Transform entranceObj = parent.transform.Find("entrance");

            if (entranceObj != null && entranceObj.gameObject.activeSelf)
            {
                return parent.transform.Find("entrance").position;
            }

            return parent.transform.position;
        }

#if UNITY_EDITOR
        // Gizmo callbacks never run in a player, and RouteActionGizmos is editor-only, so
        // the whole method is editor-scoped rather than just its using.
        void OnDrawGizmosSelected()
        {
            if (data == null)
                return;

            if (data.GetZoneService() != null)
            {
                Gizmos.color = Color.yellow;
                foreach (var zone in data.GetZoneService().GetZones())
                {
                    Gizmos.DrawSphere(zone.GetCentre(), 0.2f);
                }
            }

            var route = data.GetRoute();

            if (route != null && route.Length > 0)
            {
                RouteActionGizmos.Display(route.First());
            }
        }
#endif
    }
}

using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class RoomService : MonoBehaviour, IRoomService
    {
        [SerializeReference] IRoomData data;

        public bool Setup(IRoomData data)
        {
            this.data = data;
            return true;
        }

        public bool AddZone(Collider collider)
        {
            return data.AddZone(collider);
        }

        public ROOM_TYPE GetCurrentType()
        {
            return data.GetCurrentType();
        }

        public Item[] GetItems(ItemSearch search)
        {
            // TODO: SIZE IS NOT RESPECTED
            return data.GetItems().GetItems(search).ToArray();
        }

        public IAgentService[] GetOwner()
        {
            return data.GetOwner();
        }

        public bool HasOwner()
        {
            return data.HasOwner();
        }

        public bool SetItems(Item[] items)
        {
            return data.SetItems(items);
        }

        public bool SetOwner(IAgentService[] agent)
        {
            return data.SetOwner(agent);
        }

        public bool SetType(ROOM_TYPE type)
        {
            return data.SetType(type);
        }

        public GameObject GetGameObject()
        {
            return gameObject;
        }
    }
}
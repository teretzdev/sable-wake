
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IRoomService
    {
        bool Setup(IRoomData data);

        ROOM_TYPE GetCurrentType();

        bool SetType(ROOM_TYPE type);

        bool SetItems(Item[] items);

        Item[] GetItems(ItemSearch search = null);

        bool AddZone(Collider collider);

        bool HasOwner();

        IAgentService[] GetOwner();

        bool SetOwner(IAgentService[] agent);

        GameObject GetGameObject();
    }
}
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IRoomData 
    {
        ROOM_TYPE GetCurrentType();

        bool SetType(ROOM_TYPE type);

        bool SetItems(Item[] items);

        OwnershipGroup GetItems();

        bool AddZone(Collider collider);

        bool HasOwner();

        IAgentService[] GetOwner();

        bool SetOwner(IAgentService[] agent);
    }

}
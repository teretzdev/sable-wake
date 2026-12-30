using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Ownership;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections.Generic;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class RoomData : IRoomData
    {
        public Collider[] bounds;
        public ROOM_TYPE type;
        public OwnershipGroup items = new OwnershipGroup();
        public List<IAgentService> owners;

        public bool AddZone(Collider collider)
        {
            throw new System.NotImplementedException();
        }

        public OwnershipGroup GetItems()
        {
            return items;
        }

        public bool SetItems(Item[] items)
        {
            throw new System.NotImplementedException();
        }

        public bool HasOwner()
        {
            return (owners != null && owners.Count > 0 && UnityObjectLifetime.IsLive(owners[0]));
        }

        public IAgentService[] GetOwner()
        {
            return owners.ToArray();
        }

        public bool SetOwner(IAgentService[] agent)
        {
            owners = new List<IAgentService>(agent);
            return true;
        }

        public bool SetType(ROOM_TYPE type)
        {
            this.type = type;
            return true;
        }

        public ROOM_TYPE GetCurrentType()
        {
            return type;
        }
    }
}
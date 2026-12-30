using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class SuiteService : ISuiteService
    {
        [SerializeReference] ISuiteData data;

        public SuiteService() 
        {
            data = new SuiteData();
        }

        public SuiteService(ISuiteData data) 
        { 
            this.data = data;
        }

        public bool IsEnabled()
        {
            return data.IsEnabled();
        }

        public void SetEnabled(bool value)
        {
            data.SetEnabled(value);
        }

        public IRoomService GetRoom(ROOM_TYPE? type = null, bool? hasOwner = null)
        {
            return data.GetRoom(type, hasOwner);
        }

        public IRoomService[] GetRooms()
        {
            return data?.GetRooms();
        }

        public bool RemoveRoom(IRoomService room)
        {
            return data.RemoveRoom(room);
        }

        public bool AddRoom(IRoomService room)
        {
            return data.AddRoom(room);
        }
    }
}
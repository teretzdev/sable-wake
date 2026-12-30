using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class SuiteData : ISuiteData
    {
        [SerializeReference] List<IRoomService> rooms = new List<IRoomService>();
        [SerializeField] bool enabled = false;

        public SuiteData()
        {

        }

        public bool IsEnabled()
        {
            return enabled;
        }

        public void SetEnabled(bool value)
        {
            enabled = value;
        }

        public IRoomService GetRoom(ROOM_TYPE? type = null, bool? hasOwner = null)
        {
            foreach (IRoomService roomService in rooms)
            {
                if (hasOwner.HasValue && roomService.HasOwner() != hasOwner)
                    continue;

                if(type.HasValue && type.Value == roomService.GetCurrentType())
                    return roomService;
            }

            return null;
        }

        public IRoomService[] GetRooms()
        {
            return rooms.ToArray();
        }

        public bool RemoveRoom(IRoomService room)
        {
            foreach (IRoomService roomService in rooms)
            {
                if (room == roomService)
                {
                    rooms.Remove(roomService);
                    return true;
                }
            }

            return false;
        }

        public bool AddRoom(IRoomService room)
        {
            rooms.Add(room);
            return true;
        }
    }
}
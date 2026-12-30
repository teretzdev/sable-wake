namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface ISuiteData
    {
        bool IsEnabled();

        void SetEnabled(bool value);

        IRoomService GetRoom(ROOM_TYPE? type = null, bool? hasOwner = null);

        IRoomService[] GetRooms();

        bool RemoveRoom(IRoomService room);
        
        bool AddRoom(IRoomService room);
    }
}
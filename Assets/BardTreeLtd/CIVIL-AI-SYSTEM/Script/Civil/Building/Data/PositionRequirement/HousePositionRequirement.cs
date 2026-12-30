using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class HousePositionRequirement : IPositionRequirement
    {
        public bool IsMet(IAgentService agent, IBuildingService building)
        {
            IRoomService room = building.GetSuiteService().GetRoom(ROOM_TYPE.BEDROOM, false);

            if(room == null)
                return false;

            room.SetOwner(new IAgentService[1] { agent });

            return true;
        }
    }
}
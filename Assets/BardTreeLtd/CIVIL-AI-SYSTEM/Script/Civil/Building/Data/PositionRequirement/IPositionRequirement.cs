using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public interface IPositionRequirement
    {
        bool IsMet(IAgentService agent, IBuildingService building);
    }
}
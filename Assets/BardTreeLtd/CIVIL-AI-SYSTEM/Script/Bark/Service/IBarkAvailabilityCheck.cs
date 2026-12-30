using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkAvailabilityCheck
    {
        bool CanBark(IAgentService agent);
    }
}

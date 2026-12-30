using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkSource
    {
        BarkCollection FindCollection(IAgentService agent);
    }
}

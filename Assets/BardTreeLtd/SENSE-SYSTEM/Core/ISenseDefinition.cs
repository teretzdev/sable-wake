using BardTreeLtd.Shared.Agent;

namespace BardTreeLtd.SenseSystem
{
    public interface ISenseDefinition
    {
        bool CanPerceive(IAgentService observer, IAgentService target);

        float MaxRange { get; }
    }
}

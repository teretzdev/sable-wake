
using BardTreeLtd.Shared.Requirements;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface INodeJoin
    {
        bool HasRequirements();

        RequirementCollection Get();

        string GetId();
    }
}

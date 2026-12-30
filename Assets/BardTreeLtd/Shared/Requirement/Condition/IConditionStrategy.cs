
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.Shared.Requirements
{
    public interface IConditionStrategy : IScriptableObject
    {
        bool IsMet(IAgentService agent);
    }
}
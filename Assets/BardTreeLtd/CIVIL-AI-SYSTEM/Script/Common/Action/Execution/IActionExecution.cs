
using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface IActionExecution
    {
        bool? Perform(int id, ILocateSevice locateSevice, IGoalValidation goalValidation, IAgentService agent);
    }
}

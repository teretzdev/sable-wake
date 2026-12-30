using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public class ActionService : IActionService
    {
        readonly IActionExecution actionExecution;
        readonly ILocateSevice locateSevice;
        readonly IGoalValidation goalValidation;

        public ActionService(IActionExecution actionExecution, ILocateSevice locateSevice, IGoalValidation goalValidation)
        {
            this.actionExecution = actionExecution;
            this.locateSevice = locateSevice;
            this.goalValidation = goalValidation;
        }

        public bool? PerformAction(int id, IAgentService agentService)
        {
            return actionExecution.Perform(id, locateSevice, goalValidation, agentService);
        }
    }
}

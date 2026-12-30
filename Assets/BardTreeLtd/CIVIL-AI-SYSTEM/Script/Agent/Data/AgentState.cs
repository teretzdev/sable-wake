using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class AgentState : EntityObject<string>, IAgentState
    {
        readonly IAgentActionProcessor processer;
        IRouteAction routeAction;
        string displayName;

        public AgentState(IAgentActionProcessor processer) : base(System.Guid.NewGuid().ToString())
        {
            this.processer = processer;
        }

        public string GetDisplayName() => displayName;

        public void SetDisplayName(string displayName)
        {
            this.displayName = displayName;
        }


        public bool HasAction()
        {
            return processer.HasAction();
        }

        public bool StopAction()
        {
            return true;
        }

        public bool HasGoal()
        {
            return processer.HasAction()
                && processer.GetActionProcessState()?.GetGoalLocation().HasValue == true;
        }


        public bool Reset()
        {
            StopAction();
            return true;
        }

        public IActionProcessState GetActionProcess()
        {
            return processer.GetActionProcessState();
        }

        public AI_STATE GetStatus()
        {
            if (processer.GetCustomState().HasValue)
                return processer.GetCustomState().Value;

            if (!processer.HasAction())
                return AI_STATE.IDLE;

            var currentAction = processer.GetAction();

            switch(currentAction.ActionType)
            {
                case 14:
                    return AI_STATE.GOING_TO_WORK;
                case 0:
                    return AI_STATE.IDLE;
            }

            // Check behaviour state and which is the highest
            return AI_STATE.WORK;
        }

        public void SetRouteAction(IRouteAction routeAction)
        {
            this.routeAction = routeAction;
        }

        public IRouteAction GetRouteAction()
        {
            return routeAction;
        }

        public void ClearRouteAction()
        {
            routeAction = null;
        }

        public string GetID()
        {
            return base.GetId();
        }
    }
}

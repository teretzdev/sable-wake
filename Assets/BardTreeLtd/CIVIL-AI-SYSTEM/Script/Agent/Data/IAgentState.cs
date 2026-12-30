using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions.Route;
using BardTreeLtd.CivilAiSystem;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IAgentState
    {
        string GetID();

        string GetDisplayName();

        void SetDisplayName(string displayName);

        bool HasAction();

        bool HasGoal();

        bool Reset();

        IActionProcessState GetActionProcess();

        AI_STATE GetStatus();

        void SetRouteAction(IRouteAction routeAction);

        IRouteAction GetRouteAction();

        void ClearRouteAction();
    }
}

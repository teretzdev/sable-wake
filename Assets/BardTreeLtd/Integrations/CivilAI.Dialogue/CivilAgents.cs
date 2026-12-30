using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.Shared.Utils.Base.Unity;
using SharedAgentService = BardTreeLtd.Shared.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal static class CivilAgents
    {
        // The cast may resolve a dialogue agent above the Civil one; a body with its own IStageableActor stages itself.
        public static IAgentService Of(SharedAgentService agent)
        {
            if (agent is IAgentService civilAgent)
                return civilAgent;

            if (!UnityObjectLifetime.IsLive(agent) || StageableActors.Of(agent) != null)
                return null;

            return agent.gameObject.TryGetComponent<IAgentService>(out var found) ? found : null;
        }

        public static IMoveApplicator MoveApplicatorOf(IAgentService agent)
        {
            return agent.GetApplicatorService()?.GetMoveApplicator();
        }

        public static IDynamicService DynamicServiceOf(IAgentService agent)
        {
            return agent.GetApplicatorService()?.GetAnimationService()?.GetDynamicService();
        }
    }
}

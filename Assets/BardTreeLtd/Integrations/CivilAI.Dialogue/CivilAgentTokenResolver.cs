using BardTreeLtd.CivilAiSystem.Behaviour.Utils;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.DialogueSystem.Token;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public sealed class CivilAgentTokenResolver : ITokenResolver
    {
        readonly bool isSpeaker;

        public string Prefix { get; }

        public CivilAgentTokenResolver(string prefix, bool isSpeaker)
        {
            Prefix = prefix;
            this.isSpeaker = isSpeaker;
        }

        public bool TryResolve(string key, TokenResolutionContext context, out string value)
        {
            value = null;

            var agent = isSpeaker ? context?.Participants.Speaker : context?.Participants.PrimaryListener;
            if (agent is not CivilAiSystem.Agent.IAgentService civilAgent)
                return false;

            switch (key)
            {
                case "status":
                    return TryResolveStatus(civilAgent, out value);
                case "job":
                    return TryResolveJob(civilAgent, out value);
                case "need":
                    return TryResolveHighestNeed(civilAgent, out value);
                case "active_need":
                    return TryResolveActiveNeed(civilAgent, out value);
                default:
                    return false;
            }
        }

        static bool TryResolveStatus(CivilAiSystem.Agent.IAgentService agent, out string value)
        {
            var state = agent.GetAgentState();
            if (state == null)
            {
                value = null;
                return false;
            }

            value = state.GetStatus().ToString().ToLowerInvariant().Replace('_', ' ');
            return true;
        }

        static bool TryResolveJob(CivilAiSystem.Agent.IAgentService agent, out string value)
        {
            value = null;

            var workController = agent.GetControllerService()?.GetController(BehaviourType.Work);
            if (workController == null)
                return false;

            var topNode = workController.GetState()?.GetNode(0);
            if (topNode is not Job job)
                return false;

            value = job.name;
            return !string.IsNullOrEmpty(value);
        }

        static bool TryResolveHighestNeed(CivilAiSystem.Agent.IAgentService agent, out string value)
        {
            value = null;

            if (agent.GetControllerService()?.GetController(BehaviourType.Need) is not NeedBehaviourApplicator needApplicator)
                return false;

            var highest = needApplicator.GetNeedService()?.GetHighest();
            if (highest == null)
                return false;

            value = highest.GetName();
            return !string.IsNullOrEmpty(value);
        }

        static bool TryResolveActiveNeed(CivilAiSystem.Agent.IAgentService agent, out string value)
        {
            value = null;

            if (agent.GetControllerService()?.GetController(BehaviourType.Need) is not NeedBehaviourApplicator needApplicator)
                return false;

            var active = needApplicator.GetNeedService()?.GetActive();
            if (active == null)
                return false;

            value = active.GetName();
            return !string.IsNullOrEmpty(value);
        }
    }
}

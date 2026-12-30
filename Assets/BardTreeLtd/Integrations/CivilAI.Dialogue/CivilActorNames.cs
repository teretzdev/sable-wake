using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    internal static class CivilActorNames
    {
        const string MissingActor = "<missing actor>";

        public static string DisplayName(IAgentService agent)
        {
            if (!UnityObjectLifetime.IsLive(agent))
                return MissingActor;

            var name = agent.GetDisplayName();
            return string.IsNullOrEmpty(name) ? agent.GetID() : name;
        }
    }
}

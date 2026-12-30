using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;
using CivilAgentService = BardTreeLtd.CivilAiSystem.Agent.IAgentService;

namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public sealed class InterruptDriver : MonoBehaviour
    {
        bool autoAttach;

        void Awake()
        {
            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI) as CivilAIModuleSettings;
            var interruptSettings = settings?.GetInterruptSettings();

            if (interruptSettings == null || !interruptSettings.enabled)
                return;

            autoAttach = interruptSettings.autoAttachReceivers;

            if (autoAttach)
                AgentLifecycle.AgentStarted += HandleAgentStarted;
        }

        void Start()
        {
            if (autoAttach)
                AttachToExistingAgents();
        }

        void OnDestroy()
        {
            AgentLifecycle.AgentStarted -= HandleAgentStarted;
        }

        static void HandleAgentStarted(IAgentService agent)
        {
            if (!(agent is CivilAgentService civilAgent) || !(agent is MonoBehaviour mb))
                return;

            if (civilAgent.GetID() == PlayerAgentService.AgentId)
                return;

            mb.gameObject.GetOrAddComponent<AgentInterruptReceiver>();
        }

        void AttachToExistingAgents()
        {
            var repository = SettingsLoader.GetAgentObjectRepositoryService<CivilAgentService>();
            var agents = repository?.Get();

            if (agents != null && agents.Count > 0)
            {
                for (int i = 0; i < agents.Count; i++)
                    HandleAgentStarted(agents[i]);

                return;
            }

            var allBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);

            for (int i = 0; i < allBehaviours.Length; i++)
            {
                if (allBehaviours[i] is IAgentService agent)
                    HandleAgentStarted(agent);
            }
        }
    }
}

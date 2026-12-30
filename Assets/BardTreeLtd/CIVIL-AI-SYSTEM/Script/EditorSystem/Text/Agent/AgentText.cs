#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class AgentText
    {
        public static string AGENT_INSPECTOR_TITLE = "Agent Service";
        public static string AGENT_INSPECTOR_TOOLTIP = null;
        public static string AGENT_INSPECTOR_DESC = "This component manages the agent's behaviour trees, actions, needs, and ownership. It is initialised at runtime when the agent is spawned.";
        public static string AGENT_INSPECTOR_BESPOKE_READY = "Bespoke Agent is configured and ready to spawn.";
        public static string AGENT_INSPECTOR_NO_BESPOKE = "No Bespoke Agent component found on this GameObject. Agents require a Bespoke Agent to define their home and workplace.";
        public static string AGENT_INSPECTOR_CONFIGURATION_TITLE = "Configuration";
        public static string AGENT_INSPECTOR_IDENTITY_TITLE = "Identity";
        public static string AGENT_INSPECTOR_OWNERSHIP_TITLE = "Ownership";

        // Bespoke Agent Inspector
        public static string BESPOKE_INSPECTOR_TITLE = "Bespoke Agent";
        public static string BESPOKE_INSPECTOR_DESC = "Configure this agent's workplace, home and role before spawning.";
        public static string BESPOKE_INSPECTOR_READY = "Agent is ready to spawn.";

        // Runtime Identity
        public static string AGENT_INSPECTOR_NAME_LABEL = "Name:";
        public static string AGENT_INSPECTOR_ID_LABEL = "Agent ID:";
        public static string AGENT_INSPECTOR_HOME_LABEL = "Home:";
        public static string AGENT_INSPECTOR_WORKPLACE_LABEL = "Workplace:";

        // Current Action
        public static string AGENT_INSPECTOR_CURRENT_ACTION_TITLE = "Current Action";
        public static string AGENT_INSPECTOR_CURRENT_ACTION_TOOLTIP = "";
        public static string AGENT_INSPECTOR_CURRENT_ACTION_DESC = null;

        // Controller Queue
        public static string AGENT_INSPECTOR_CONTROLLER_QUEUE_TITLE = "Behaviour Tree Candidates";
        public static string AGENT_INSPECTOR_CONTROLLER_QUEUE_TOOLTIP = "This shows the current queued action for each Behaviour Tree. When an action is completed the next highest ranked candidate will be started.";

        // Behaviour Tree Processor
        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_TITLE = "Behaviour Trees";

        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_TITLE = "Work";
        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_TOOLTIP = "The current state for the agents behaviour tree for Work";
        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_DESC = "This is the current state of the agent for their 'Work' behaviors";
        public static string[] AGENT_INSPECTOR_BEHAVIOUR_TREE_WORK_NODE_TYPES = new string[]
        {
            "Job", "Duty", "Task", "Method", "Action"
        };


        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_TITLE = "Need";
        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_TOOLTIP = "The current state for the agents behaviour tree for Need";
        public static string AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_DESC = "This is the current state of the agent for their 'Need' behaviors";
        public static string[] AGENT_INSPECTOR_BEHAVIOUR_TREE_NEED_NODE_TYPES = new string[]
        {
            "Need", "Method", "Action"
        };

        // Need Data 
        public static string AGENT_INSPECTOR_NEED_DATA_TITLE = "Needs:";
        public static string AGENT_INSPECTOR_NEED_DATA_TOOLTIP = "The current needs of the agent";
        public static string AGENT_INSPECTOR_NEED_DATA_DESC = null;
    }
}
#endif
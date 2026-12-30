#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class GettingStartedText
    {
        public static string PRODUCT_NAME = "CIVIL-AI-SYSTEM";

        public static string TITLE = "";
        public static string DESC = "This is an interactive guide to help you get up to speed with CIVIL-AI-SYSTEM. Steps, helpful tips and suggestions within this view will respond to what you are currently doing and aim to guide you through the precess and help when you get stuck";

        public static string MODULE_SETTING_ADDRESS = $"{PRODUCT_NAME} -> Module Settings";
        public static string ACTION_MENU_ADDRESS = $"{PRODUCT_NAME} -> Info and Actions";

        // Example Scene
        public static string EXAMPLE_SCENE_TITLE = "Looking at the Example Scene?";
        public static string EXAMPLE_SCENE_DESC = "Play around with the included setup scenes is a great way to get up to speed with how the system works without having to learn everything all at once. Or Dive into the deep end and create a new scene to get different options.";

        public static string EXAMPLE_SCENE_SUGGESTION_TITLE = "Why don't you try to do some of the following?";

        public static string[] EXAMPLE_SCENE_SUGGESTION = new string[]
        {
                "What is an Agent (formally NPC)?",
                "What is a Building?",
                "What is an Item?",
                "What is a Population Region?",
                "Alter Work Roles",
                "Changing The Behaviour Trees",
                "Update Base Animations",
                "Change the time of day at the start",
                "Adding your own character models",

        };
        public static string[] EXAMPLE_SCENE_SUGGESTION_DESC = new string[]
        {
            $"An agent is a character controlled and managed by {PRODUCT_NAME}. The can either be spawned by the system or manually setup using the 'Bespoke Agent' system. If you press 'play' on the current scene you will see some spawn in and move around.",
            $"These are used to provide the system with context on what a place within your scene is. There are two main types; houses and workplaces. These will both have attributes which the system uses to populate your scene as well as drive agent behaviours.",
            $"A way of denoting to the system what an 'object' within your scene is, agents can interact with these in a variety of ways (move, destroy, own etc). They do not have to be physical and can also be 'concepts' (somewhere to do a task, a trigger etc).",
            $"Forms a physical space within your scene which will be populated by the system. They are made up of one or more regions (a space within your world). Each Population region can have their own attributes ranging from character pools they use to how spawning is handled",
            "Work roles are set and managed by the workplaces, these buildings will have a Building Service. When using the workplace there is a dropdown for the work roles and how many places of that type it will support. Search in the Hierarchy 'BuildingService' to find one, editing is done in the inspector.",
            $"Behaviour Trees are managed by module settings ({MODULE_SETTING_ADDRESS}). Within the section 'Behaviour Trees' there is a dropdown, change and then play the scene, this will be saved for next time.",
            $"You can change the default animations used by agents using the 'Animation Editor' ({PRODUCT_NAME} -> Animation Editor). From here you can replace the base animations with your own idle, move and rotate animations. Animation groups can also have triggers added to them to fine tune them for more bespoke animations.",
            $"Within the module settings ({MODULE_SETTING_ADDRESS}) you can alter the time of day and day the system starts on.",
            $"Agents within your scene are setup at runtime using the 'spawn' system. This works by using the 'character pool service' which is managed from the module settings ({MODULE_SETTING_ADDRESS}). Double clicking on the service will open up the list of current pools in the inspector, from here you can double click again to drill into the 'pools'. Each 'pool' will have it own entries of prefabs which will be used to populate the world. To create your own valid prefab, add you model to the scene. Select the model and use the 'Add in NPC Template' ({ACTION_MENU_ADDRESS}) button. Save the prefab to your project files and simply add it to the character pool from earlier."
        };

        // Other Scene
        public static string OTHER_SCENE_TITLE = $"Starting without a {PRODUCT_NAME} example scene?";
        public static string OTHER_SCENE_DESC = "Below you will find a checklist for setting up the system within your current scene along with common debugging help.";

        public static string OTHER_SCENE_CHECKLIST_TITLE = "Checklist";
        public static string OTHER_SCENE_CHECKLIST_DESC = $"This section will highlight the bare minimum assets required in the scene to get {PRODUCT_NAME} working.";
        public static string OTHER_SCENE_CHECKLIST_BUILDING_TITLE = "Building";
        public static string OTHER_SCENE_CHECKLIST_BUILDING_DESC = $"{EXAMPLE_SCENE_SUGGESTION_DESC[1]} These can be setup by adding a 'Building Service' to an object and setting it's type.";
        public static string OTHER_SCENE_CHECKLIST_POPULATION_REGION_TITLE = "Population Region";
        public static string OTHER_SCENE_CHECKLIST_POPULATION_REGION_DESC = $"{EXAMPLE_SCENE_SUGGESTION_DESC[3]} These can be created within the Action Menu ({ACTION_MENU_ADDRESS}).";
        public static string OTHER_SCENE_CHECKLIST_MODULE_SERVICE = "Module Service";
        public static string OTHER_SCENE_CHECKLIST_MODULE_DESC = $"Used to manage the full {PRODUCT_NAME} within your scene, holds references, settings and host of other features. Can be added to any object as a component.";

        public static string OTHER_SCENE_SUGGESTION_TITLE = "Running into issues?";

        public static string[] OTHER_SCENE_SUGGESTION = new string[]
        {
            "Agents aren't moving?",
            "Running into issues",
            "Alter Work Roles",
            "Changing The Behaviour Trees",
            "Update Base Animations",
            "Change the time of day at the start",
            "Adding your own character models",

        };
        public static string[] OTHER_SCENE_SUGGESTION_DESC = new string[]
        {
            "The most likely cause for this is not creating a nav mesh map within unity. There is a link to the unity wiki below.",
            "There are a few common tricks it make sense to try before reaching out. You can find them on the wiki below.",
            EXAMPLE_SCENE_SUGGESTION_DESC[4],
            EXAMPLE_SCENE_SUGGESTION_DESC[5],
            EXAMPLE_SCENE_SUGGESTION_DESC[6],
            EXAMPLE_SCENE_SUGGESTION_DESC[7],
            EXAMPLE_SCENE_SUGGESTION_DESC[8]
        };

        // Other Scene
        public static string BEHAVIOUR_TREE_EDITOR_SCENE_TITLE = $"Editing and Creating your own Behaviour Trees";
        public static string BEHAVIOUR_TREE_EDITOR_SCENE_DESC = "Listed below are core concepts to the Behaviour Tree system and details on how they work.";

        public static string BEHAVIOUR_TREE_EDITOR_SUGGESTION_TITLE = "Key Concepts";

        public static string[] BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION = new string[]
        {
            "Types",
            "Nodes",
            "Iterators",
            "Requirements",
            "Methods",
            "Actions",
            "Endpoint Behaviours"
        };
        public static string[] BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION_DESC = new string[]
        {
            "There are two supported Behaviour Trees currently; Work and Need. These have their own types of nodes and will have their own properties. The mode which you are in can be changed in the top left of the Editor window.",
            "Each 'layer' of the tree has it own bespoke 'node' which serves their own purpose. There are different node types between the two systems. Work has five layers (Job, Duty, Task, Method and Action) as Needs only have only three (Need, Method and Action). There are some key types which are used across Behaviour Trees which are explained in more detail further on.",
            "A tool used to set how the node processes their children nodes. This dictates which nodes is performed next. Each node type will have their own default iterator. More details on how iterators work can be found in the wiki. The highest parent node will loop (i.e. if all children nodes are completed the process will begin again from the start).",
            "Used to add conditions to nodes being triggered and are unique per a Behaviour Tree Type. These cannot be set on Methods or Actions. They are found within the 'Connections' section of the parent node ('Yes' if present, 'No' if not present, can be removed within the popup).",
            "Designed to allow for resilience in the system. Each method owned by the same parent (Task in Work, Need in Needs) should aim to allow the agent to 'complete' what the parent is aiming to do in a similar state (for example in the Need 'Basic', there are two ways for the agent to deal with hunger, one is a snack and the other is a meal. Both are aiming to fulfill the hunger of the agent but in two different ways).",
            "This is the actual real world impact of the behaviour trees, these nodes make the agents move to places, interact with objects, play animations etc.",
            "These are present on the action nodes and are used to make agents wait or perform stationary animations. More details can be found in the tooltips."
        };

    }
}
#endif
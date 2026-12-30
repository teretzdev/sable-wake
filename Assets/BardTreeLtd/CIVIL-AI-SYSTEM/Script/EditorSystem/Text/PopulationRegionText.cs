#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class PopulationRegionText
    {
        public static string POPULATION_REGION_SERVICE_SETUP_TITLE = "Population Region";
        public static string POPULATION_REGION_SERVICE_SETUP_DESC = "Please initialise the service by selecting the options below";

        public static string POPULATION_REGION_SERVICE_TITLE = "Population Region";
        public static string POPULATION_REGION_SERVICE_DESC = "This is used to define an area within the world which is wished to be populated. Areas will use buildings within it to populate it. Each population region can have unique properties";

        // Reset
        public static string POPULATION_REGION_SERVICE_RESET_BUTTON = "Reset Population Region Service";
        public static string POPULATION_REGION_SERVICE_RESET_TOOLTIP = "Allows for changing to a different version of population region";

        // Max Population
        public static string POPULATION_REGION_SERVICE_MAX_POPULATION_TITLE = "Max Population:";
        public static string POPULATION_REGION_SERVICE_MAX_POPULATION_TOOLTIP = "Displays the current and maximum population of the population region";

        // Character Pool
        public static string POPULATION_REGION_SERVICE_CHARACTER_POOL_TITLE = "Character Pool:";
        public static string POPULATION_REGION_SERVICE_CHARACTER_POOL_TOOLTIP = "Select which character pool the population region should use";

        // Spawn Strategy
        public static string POPULATION_REGION_SERVICE_SPAWN_STRATEGY_TITLE = "Spawn Strategy:";
        public static string POPULATION_REGION_SERVICE_SPAWN_STRATEGY_TOOLTIP = "Select the strategy the population region should use";

        // Collider Group
        public static string POPULATION_REGION_SERVICE_COLLIDER_GROUP_TITLE = "Colliders";
        public static string POPULATION_REGION_SERVICE_COLLIDER_GROUP_TOOLTIP = "Space is defined by the colliders within the list below";
    }
}
#endif
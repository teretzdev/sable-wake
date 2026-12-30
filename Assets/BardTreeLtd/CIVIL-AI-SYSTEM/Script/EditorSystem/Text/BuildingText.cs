#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class BuildingText
    {
        public static string BUILDING_SERVICE_DESC = "This building currently doesn't have a type and will not be used by the system currently. This can be selected using the below dropdown.";
        public static string BUILDING_SERVICE_SELECT_TYPE = "Set Type";
        public static string BUILDING_SERVICE_RESET_BUTTON = "Reset Building Service";
        public static string BUILDING_SERVICE_RESET_TOOLTIP = "Allows for changing of the Building Type and remove the Buidling Data";

        // House
        public static string HOUSE_TITLE = "House";
        public static string HOUSE_DESC = "This is a place which acts as the main hub for the agent outside of work";
        public static string RESIDENT_TOOLTIP = "This is used to set the limit of residents to use this building";
        public static string RESIDENT_TEXT = "Residents:";

        // Workplace
        public static string WORKPLACE_TITLE = "Workplace";
        public static string WORKPLACE_DESC = "This is a location which is used to perform a work role, it has employees who have roles as well as it own items.";
        public static string JOB_TITLE = "Work Roles:";
        public static string JOB_TITLE_TOOLTIP = "A list of work roles this workplace provides";
        public static string JOB_TEXT = "Job Provided:";
        public static string JOB_TOOLTIP = "This is used to select the sort of role an agent who work here will have";
        public static string JOB_PLACES = "Places";
        public static string JOB_PLACES_TOOLTIP = "How many roles of this type this place provides";

        // Zones
        public static string ZONE_TITLE = "Zones";
        public static string ZONE_TITLE_TOOLTIP = "Locations which are of interest to the building";
        public static string ZONE_ENTRY_CENTRE = "Centre";
        public static string ZONE_ENTRY_CENTRE_TOOLTIP = "The point which is the centre of the zone";
        public static string ZONE_ENTRY_SIZE = "Size";
        public static string ZONE_ENTRY_SIZE_TOOLTIP = "The size of the zone (This is not changable currently)";

        // Items
        public static string ITEM_TITLE = "Owned Items";
        public static string ITEM_TITLE_TOOLTIP = "A list of items owned by the building, these can be used by agents who have a relationship to this building.";

        // Room 
        public static string ROOM_WIDGET_TITLE = "Rooms";
        public static string ROOM_WIDGET_TITLE_TOOLTIP = "The room system allows for more linear refinement of spaces within your worlds";
        public static string ROOM_MODE_TOGGLE = "Toggle Room System";
        public static string ROOM_MODE_TOGGLE_TOOLTIP = "Turning this off will stop this building from using the room service";
        public static string ROOM_SELECT_TYPE = "Set Type";

        // Section Headers
        public static string HOUSE_RESIDENTS_TITLE = "Residents";

        // Bespoke
        public static string JOB_SELECTION_TITLE = "Agent Job:";
        public static string JOB_SELECTION_TITLE_TOOLTIP = "Select the job this agent will do";

        // Bespoke Warnings
        public static string BESPOKE_NO_WORKPLACE_WARNING = "No workplace has been assigned. This agent will not function without a workplace.";
        public static string BESPOKE_NO_HOUSE_WARNING = "No house has been assigned. This agent will not function without a house.";
        public static string BESPOKE_NO_JOB_WARNING = "A workplace is assigned but no job role has been selected.";
        public static string BESPOKE_BUILDING_FULL_WARNING = "The selected building has no space remaining.";

        // Work Shift
        public static string WORK_SHIFT_TITLE = "Custom Shift";
        public static string WORK_SHIFT_TOOLTIP = "Enable a custom work shift for this position";
        public static string WORK_SHIFT_START = "Start Time";
        public static string WORK_SHIFT_START_TOOLTIP = "When the shift starts (0-2400)";
        public static string WORK_SHIFT_END = "End Time";
        public static string WORK_SHIFT_END_TOOLTIP = "When the shift ends (0-2400)";

    }
}
#endif
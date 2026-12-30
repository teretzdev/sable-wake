#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class InteractorText
    {
        public static string INTERACTOR_TITLE = "Interactor";
        public static string INTERACTOR_DESCRIPTION = "The interactor is used to setup more complex behaviours";

        public static string INTERACTOR_CANDIDATE_SECTION_TITLE = "Candidate";
        public static string INTERACTOR_CANDIDATE_SECTION_DESCRIPTION = "Candidate is used to set the object which is affected. This is set on the 'InUse' value of the item.";
        public static string INTERACTOR_CANDIDATE_SECTION_ITEM = "Game Object";

        public static string INTERACTOR_SET_ACTIVE_TITLE = "Set Active";
        public static string INTERACTOR_SET_ACTIVE_DESCRIPTION = "This will enable and disable the candidate.";
        public static string INTERACTOR_SET_ACTIVE_ENABLE = "Enable";
        public static string INTERACTOR_SET_ACTIVE_CHANGE_ONCE_CYCLE = "Change Once a Cycle";
        public static string INTERACTOR_SET_ACTIVE_CHANGE_ON_TRUE = "Change On True";

        public static string INTERACTOR_SPAWN_ITEM_TITLE = "Spawn Item";
        public static string INTERACTOR_SPAWN_ITEM_DESCRIPTION = "This will spawn in an item where the candidate is.";
        public static string INTERACTOR_SPAWN_ITEM_ENABLED = "Enable";
        public static string INTERACTOR_SPAWN_ITEM_ITEM = "Item";
        public static string INTERACTOR_SPAWN_ITEM_ON_ACTIVE = "On Active";

        public static string INTERACTOR_ON_COUNT_TITLE = "On Count (Applies to all)";
        public static string INTERACTOR_ON_COUNT_DESCRIPTION = "This is an added trigger which prevents an action from taking place till the count is met.";
        public static string INTERACTOR_ON_COUNT_COUNT_TO_TRIGGER = "Count to Trigger";
    }
}
#endif
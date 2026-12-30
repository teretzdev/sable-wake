#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class SlotText
    {
        public static string SLOT_TITLE = "Slot";
        
        public static string SLOT_SIZE_TITLE = "Size Limitations";
        public static string SLOT_SIZE_TEXT = "Size";
        public static string SLOT_SIZE_TOOLTIP = "The size the item has to be or smaller if smaller is permitted.";
        public static string SLOT_SIZE_ALLOW_SMALLER_TEXT = "Permit Smaller";
        public static string SLOT_SIZE_ALLOW_SMALLER_TOOLTIP = "If items smaller than the size of the slot are permitted.";

        public static string SLOT_TYPE_TITLE = "Type";
        public static string USING_SLOT_TEXT = "In Use";
        public static string USING_SLOT_TOOLTIP = "If the slot is for items being actively used to perform an action.";

        public static string STATE_TITLE = "State";
        public static string STATE_ITEM_TEXT = "Current Item";
        public static string STATE_ITEM_TOOLTIP = "The item currently being held in the slot.";
        public static string STATE_ITEM_TOTAL_TEXT = "Total";
        public static string STATE_ITEM_TOTAL_TOOLTIP = "How much of the item is in the slot.";

        public static string DEBUG_TITLE = "Debug";
        public static string DEBUG_ITEM_TEXT = "Test Object";
        public static string DEBUG_ITEM_TOOLTIP = "An item will be put in the slot using the poi system.";
    }
}
#endif
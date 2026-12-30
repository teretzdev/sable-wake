#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Text
{
    public static class ItemText
    {
        public static string ITEM_TITLE = "Item";
        public static string ITEM_DESCRIPTION = "";

        public static string ITEM_NAME = "Name";
        public static string ITEM_NAME_DESCRIPTION = "The name of the item.";
        public static string ITEM_TYPE = "Type";
        public static string ITEM_TYPE_DESCRIPTION = "The type of item it is.";
        public static string ITEM_SIZE_NAME = "Size";
        public static string ITEM_SIZE_DESCRIPTION = "The size of the item, these are listed in order (smallest to largest).";
        public static string ITEM_QUANTITY_NAME = "Quantity";
        public static string ITEM_QUANTITY_DESCRIPTION = "How much of an item is present.";

        public static string ITEM_STATE_SECTION_NAME = "Status";
        public static string ITEM_STATE_IN_USE_NAME = "In Use";
        public static string ITEM_STATE_IN_USE_DESCRIPTION = "Shows if the item is currently in use by an agent.";
        public static string ITEM_STATE_RESERVED_NAME = "Reserved";
        public static string ITEM_STATE_RESERVED_DESCRIPTION = "Shows if the item is currently reserved by an agent.";

        public static string ITEM_POINT_OF_INTEREST_SECTION_NAME = "Point of Interest";
        public static string ITEM_POINT_OF_INTEREST_HANDLE_POINT_NAME = "Handle Point";
        public static string ITEM_POINT_OF_INTEREST_HANDLE_POINT_DESC = "A location the item is held from.";
        public static string ITEM_POINT_OF_INTEREST_STORAGE_POINT_NAME = "Storage Point";
        public static string ITEM_POINT_OF_INTEREST_STORAGE_POINT_DESC = "A location the item is stored from.";
        public static string ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_NAME = "Performed Standing";
        public static string ITEM_POINT_OF_INTEREST_PERFORMED_STANDING_DESC = "This item has a mount, so an agent sits down in one of its seats to perform this action. Tick this for an action performed standing beside it instead, such as loading a cart.";

        public static string ITEM_ANIMATOR_NAME = "Animator";
        public static string ITEM_ANIMATOR_DESCRIPTION = "Sets boolean in animator 'inUse' state to the value of In Use each time the item In use changes.";

        public static string ITEM_USE_SPOT_NAME = "Use Spot";
        public static string ITEM_USE_SPOT_DESCRIPTION = $"Where an agent stands to use this item, facing along its forward. Leave empty to use a child named '{Common.POISystem.UseSpot.CHILD_NAME}', or the item itself.";

        public static string ITEM_INTERACTOR_SECTION_NAME = "Interactors";
    }
}
#endif
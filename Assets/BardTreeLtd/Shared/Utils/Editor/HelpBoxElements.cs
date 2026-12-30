#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public class HelpBoxElements
    {
        public static VisualElement Create(
            string value,
            HelpBoxMessageType level
        )
        {
            HelpBox element = new HelpBox()
            {
                text = value,
                messageType = level
            };

            return element;
        }

        public static VisualElement CreateSystemComponentError()
        {
            HelpBox element = new HelpBox()
            {
                text = "This component should not be added by user and will cause errors. All components of this type are instantiated by the system on play.",
                messageType = HelpBoxMessageType.Error
            };

            return element;
        }

        public static VisualElement CreateBuildingSelectionWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "Building selection is not filtered, please check you are selecting the right type",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateBuildingHasNoPositionWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "Building selected has no position (Work roles, resident slots), please add one",
                messageType = HelpBoxMessageType.Warning,
            };

            return element;
        }

        public static VisualElement CreateHouseBuildingMissingWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is no House Building within the current scene.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateMissingBehaviourTree(string name)
        {
            HelpBox element = new HelpBox()
            {
                text = $"Missing required {name} Behaviour Tree",
                messageType = HelpBoxMessageType.Warning,
            };
          
          return element; 
       }
              
        public static VisualElement CreateWorkplaceBuildingMissingWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is no Workplace Building within the current scene.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateNoBuildingMissingWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There are no Buildings within the current scene.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateHasAllBuildingsInfo()
        {
            HelpBox element = new HelpBox()
            {
                text = "All building type needs are met",
                messageType = HelpBoxMessageType.Info
            };

            return element;
        }

        public static VisualElement CreateNoPopulationRegionWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is no Population Region within the current scene.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreatePopulationRegionHasNoRegionWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is a Population Region within the current scene but it is missing a region. Adding a collider via the Population Region Service inspector will create one",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreatePopulationRegionHasNoPopWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is a Population Region but cannot support any population.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreatePopulationRegionInfo()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is a valid Population Region.",
                messageType = HelpBoxMessageType.Info
            };

            return element;
        }

        public static VisualElement CreateMissingModuleServiceWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "There is no Module Service in the scene.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateModuleServiceInfo()
        {
            HelpBox element = new HelpBox()
            {
                text = "The scene includes a Module Service.",
                messageType = HelpBoxMessageType.Info
            };

            return element;
        }

        public static VisualElement CreateJobRoleMissingWarning(string repositoryName)
        {
            HelpBox element = new HelpBox()
            {
                text = $"This position's work role is not in the '{repositoryName}' Job List. Roles are stored by id and ids do not carry between Job List repositories. Pick a role from this repository, or change the work behaviour repository in Module Settings.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateJobRoleIndexOutOfRangeWarning(int index, int count, string repositoryName)
        {
            HelpBox element = new HelpBox()
            {
                text = $"This position has no work role id, and its saved role number ({index}) is past the end of the '{repositoryName}' Job List, which defines {count}. Pick a role to give it one.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateJobRoleHealedInfo(string jobName)
        {
            HelpBox element = new HelpBox()
            {
                text = $"Work role '{jobName}' was matched from its saved position and is now stored by id. Save the scene to keep it.",
                messageType = HelpBoxMessageType.Info
            };

            return element;
        }

        public static VisualElement CreateCharacterRequirementRoleMissingWarning(int index, int count, string repositoryName)
        {
            HelpBox element = new HelpBox()
            {
                text = $"This requirement asks for work role number {index}, but the '{repositoryName}' Job List defines {count}. No character will ever satisfy it. Pick a role from this repository.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateBespokeJobSlotMissingWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "The position this agent was assigned to no longer exists in its workplace. Pick a position.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateDuplicateAgentPositionIdWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "Two positions in this building share the same id, so agents may be assigned to the wrong one. Remove and re-add one of them.",
                messageType = HelpBoxMessageType.Warning
            };

            return element;
        }

        public static VisualElement CreateItemPropertiesCollectionMissingWarning()
        {
            HelpBox element = new HelpBox()
            {
                text = "Inspector cannot be shown if item name, type or size collection is missing. Please set in Module Settings.",
                messageType = HelpBoxMessageType.Warning,
            };

            return element;
        }
    }
}
#endif
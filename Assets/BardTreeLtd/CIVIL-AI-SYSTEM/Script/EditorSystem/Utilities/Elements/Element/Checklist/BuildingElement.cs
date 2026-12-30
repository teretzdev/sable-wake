#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.Shared.Module;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Checklist
{
    public class BuildingElement
    {
        public static VisualElement Create(
            string title,
            string desc
        )
        {
            VisualElement subSection = null;

            var section = new VisualElement();
            section.AddClasses("ident05");
            section.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var titleText = TextElements.CreateTextElement(title);
                titleText.AddClasses("title02");
                titleText.AddStyleSheets("Inspector/stylesheet.uss");
                section.Add(titleText);
            }

            if (desc != null)
            {
                subSection = new VisualElement();
                subSection.AddClasses("ident01");
                subSection.AddStyleSheets("Inspector/stylesheet.uss");
                section.Add(subSection);
            }

            var descText = TextElements.CreateTextElement(desc);
            AddToSectionCorrectly(section, subSection, descText);


            switch (HasBuildings())
            {
                case BUILDING_STATE.NONE:
                    var noBuildingText = HelpBoxElements.CreateNoBuildingMissingWarning();
                    AddToSectionCorrectly(section, subSection, noBuildingText);
                    break;
                case BUILDING_STATE.HAS_NO_HOUSE:
                    var noHouseText = HelpBoxElements.CreateHouseBuildingMissingWarning();
                    AddToSectionCorrectly(section, subSection, noHouseText);
                    break;
                case BUILDING_STATE.HAS_NO_WORKPLACE:
                    var noWorkplaceText = HelpBoxElements.CreateWorkplaceBuildingMissingWarning();
                    AddToSectionCorrectly(section, subSection, noWorkplaceText);
                    break;
                case BUILDING_STATE.HAS_ALL:
                    var allBuildingsText = HelpBoxElements.CreateHasAllBuildingsInfo();
                    AddToSectionCorrectly(section, subSection, allBuildingsText);
                    break;
            }

            return section;
        }

        static private void AddToSectionCorrectly(VisualElement section, VisualElement subSection, VisualElement candidate)
        {
            if (subSection == null)
                subSection.Add(candidate);
            else
                section.Add(candidate);
        }

        static private BUILDING_STATE HasBuildings()
        {
            var buildings = Object.FindObjectsByType<BuildingService>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            var hasHouse = HasBuildingOfType(BUILDING_TYPE.HOUSE, buildings);
            var hasWorkplace = HasBuildingOfType(BUILDING_TYPE.WORKPLACE, buildings);

            if (!hasHouse && !hasWorkplace)
                return BUILDING_STATE.NONE;

            if (!hasHouse && hasWorkplace)
                return BUILDING_STATE.HAS_NO_HOUSE;

            if (hasHouse && !hasWorkplace)
                return BUILDING_STATE.HAS_NO_WORKPLACE;

            return BUILDING_STATE.HAS_ALL;
        }

        static private bool HasBuildingOfType(BUILDING_TYPE buildingType, IBuildingService[] buildingService)
        {
            for (int i = 0; i < buildingService.Length; i++)
            {
                if (buildingService[i].GetCurrentType() == buildingType)
                {
                    return true;
                }
            }
            return false;
        }

        private enum BUILDING_STATE
        {
            NONE,
            HAS_NO_WORKPLACE,
            HAS_NO_HOUSE,
            HAS_ALL
        }
    }
}
#endif
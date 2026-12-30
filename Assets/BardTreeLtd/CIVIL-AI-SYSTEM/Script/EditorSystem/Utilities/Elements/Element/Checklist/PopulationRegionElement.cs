#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Checklist
{
    public class PopulationRegionElement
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


            switch (PopulationState())
            {
                case POPULATION_STATE.MISSING_POPULATION_SERVICE:
                    var noBuildingText = HelpBoxElements.CreateNoPopulationRegionWarning();
                    AddToSectionCorrectly(section, subSection, noBuildingText);
                    break;
                case POPULATION_STATE.NO_REGION:
                    var noHouseText = HelpBoxElements.CreateNoPopulationRegionWarning();
                    AddToSectionCorrectly(section, subSection, noHouseText);
                    break;
                case POPULATION_STATE.NO_POPULATION:
                    var noWorkplaceText = HelpBoxElements.CreatePopulationRegionHasNoPopWarning();
                    AddToSectionCorrectly(section, subSection, noWorkplaceText);
                    break;
                case POPULATION_STATE.HAS_ALL:
                    var allBuildingsText = HelpBoxElements.CreatePopulationRegionInfo();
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

        static private POPULATION_STATE PopulationState()
        {
            var populationRegions = Object.FindObjectsByType<PopulationRegionService>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            if (populationRegions.Length == 0)
                return POPULATION_STATE.MISSING_POPULATION_SERVICE;

            POPULATION_STATE state = POPULATION_STATE.MISSING_POPULATION_SERVICE;

            for (int i = 0; i < populationRegions.Length; i++)
            {
                var populationRegion = populationRegions[i];

                var hasRegion = populationRegion.GetRegionService().GetColliders().Count > 0;

                var hasPopCountGreaterThanZero = CalculateMaxPopulation(populationRegion) > 0;

                if (hasRegion && hasPopCountGreaterThanZero)
                    return POPULATION_STATE.HAS_ALL;

                if (!hasPopCountGreaterThanZero && state < POPULATION_STATE.NO_POPULATION)
                    state = POPULATION_STATE.NO_POPULATION;

                if (!hasRegion && state < POPULATION_STATE.NO_REGION)
                    state = POPULATION_STATE.NO_REGION;
            }

            return state;
        }

        private static int CalculateMaxPopulation(IPopulationRegionService candidate)
        {
            var buildings = candidate.GetRegionService().GetBuildings();

            // Hard coded for now
            SpawnRandomStategy spawnRandomStategy = new SpawnRandomStategy();

            return spawnRandomStategy.CalculateMaxPopulation(buildings, null);
        }


        enum POPULATION_STATE
        {
            MISSING_POPULATION_SERVICE,
            NO_REGION,
            NO_POPULATION,
            HAS_ALL
        }
    }
}
#endif
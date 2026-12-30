#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Population.Inspector;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Inspector
{
    public static class PopulationRegionServiceInspector
    {
        public static VisualElement Display(IPopulationRegionService candidate, PopulationRegionInspector parentInspector)
        {
            VisualElement inspector = new VisualElement();

            var title = TextElements.CreateTextElement(PopulationRegionText.POPULATION_REGION_SERVICE_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");

            var text = TextElements.CreateTextElement(PopulationRegionText.POPULATION_REGION_SERVICE_DESC);

            inspector.Add(title);
            inspector.Add(text);

            var populationRegionData = candidate.GetPopulationRegionData();
            var regionService = candidate.GetRegionService();
            if (populationRegionData == null || regionService == null)
            {
                inspector.Add(HelpBoxElements.Create("Population Region data is incomplete. Re-run the updater and re-open the scene before editing this component.", HelpBoxMessageType.Warning));
                return inspector;
            }

            VisualElement parameters = new VisualElement();
            parameters.AddClasses("ident01", "groupBreak");
            parameters.AddStyleSheets("Inspector/stylesheet.uss");

            // Max Population
            parameters.Add(OutOfElement.CreateOutOfElement(
                populationRegionData.GetAgents().Length,
                CalculateMaxPopulation(candidate),
                false,
                false,
                PopulationRegionText.POPULATION_REGION_SERVICE_MAX_POPULATION_TITLE,
                PopulationRegionText.POPULATION_REGION_SERVICE_MAX_POPULATION_TOOLTIP
            ));

            // Character Pool
            ICharacterPoolService characterPoolService = GetCharacterService();
            if (characterPoolService == null)
            {
                parameters.Add(HelpBoxElements.CreateMissingModuleServiceWarning());
                inspector.Add(parameters);
                return inspector;
            }

            if(populationRegionData.GetCharacterPoolId() >= characterPoolService.GetAll().Count())
            {
                populationRegionData.SetCharacterPoolId(0);
            }

            var value = populationRegionData.GetCharacterPoolId();

            var characterPool = Element.CreateDropDownField(
                    populationRegionData.GetCharacterPoolId(),
                    PopulationRegionText.POPULATION_REGION_SERVICE_CHARACTER_POOL_TITLE,
                    characterPoolService.GetAll().Select(x => x.name).ToArray(),
                    callback =>
                    {
                        var entires = characterPoolService.GetAll();
                        for (int i = 0; i < entires.Length; i++)
                        {
                            if (entires[i].name == callback.newValue) {
                                populationRegionData.SetCharacterPoolId(i);
                                EditorChangeRecorder.MarkChanged(candidate as UnityEngine.Object);
                                return;
                            }
                        }

                        populationRegionData.SetCharacterPoolId(0);
                        EditorChangeRecorder.MarkChanged(candidate as UnityEngine.Object);
                    },
                    PopulationRegionText.POPULATION_REGION_SERVICE_CHARACTER_POOL_TOOLTIP
                );
            parameters.Add(characterPool);

            // Spawn Strategy
            var spawnStrategy = Element.CreateDropDownField(
                    populationRegionData.GetSpawnStrategyId(),
                    PopulationRegionText.POPULATION_REGION_SERVICE_SPAWN_STRATEGY_TITLE,
                    System.Enum.GetNames(typeof(SpawnStrategyType)),
                    callback =>
                    {
                        var enumValue = Enum.Parse(typeof(SpawnStrategyType), callback.newValue);
                        // TODO: Update value 
                    },
                    PopulationRegionText.POPULATION_REGION_SERVICE_SPAWN_STRATEGY_TOOLTIP
                );
            parameters.Add(spawnStrategy);

            // Collider Control
            var colliderGroup = ColliderGroup.Create(
                regionService.GetColliders(), 
                regionService.gameObject,
                PopulationRegionText.POPULATION_REGION_SERVICE_COLLIDER_GROUP_TITLE,
                PopulationRegionText.POPULATION_REGION_SERVICE_COLLIDER_GROUP_TOOLTIP,
                regionService as UnityEngine.Object
            );
            colliderGroup.AddClasses("groupBreak");

            parameters.Add(colliderGroup);

            inspector.Add(parameters);

            var resetButton = Element.CreateButton(
                PopulationRegionText.POPULATION_REGION_SERVICE_RESET_BUTTON,
                () => {
                    inspector.Clear();
                    candidate.Setup(null, null);
                    ObjectManipulation.Destory(candidate.GetRegionService()?.gameObject);
                    parentInspector.CreateInspectorGUI();
                },
                PopulationRegionText.POPULATION_REGION_SERVICE_RESET_TOOLTIP
            );
            resetButton.AddStyleSheets("Inspector/stylesheet.uss");
            inspector.Add(resetButton);

            return inspector;
        }

        private static ICharacterPoolService GetCharacterService()
        {
            return ModuleInitializer.GetService<ICharacterPoolService>();
        }

        private static int CalculateMaxPopulation(IPopulationRegionService candidate)
        {
            // Legacy module service access has been removed
            // The module system is now managed through ModuleInitializer
            var buildings = candidate.GetRegionService().GetBuildings();

            // Hard coded for now
            SpawnRandomStategy spawnRandomStategy = new SpawnRandomStategy();

            return spawnRandomStategy.CalculateMaxPopulation(buildings, null);
        }
    }
}
#endif

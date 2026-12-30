#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Checklist;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements
{
    public class ChecklistElement
    {
        public static VisualElement Create(

        )
        {
            var section = new VisualElement();

            var checkListTitle = TextElements.CreateTextElement(GettingStartedText.OTHER_SCENE_CHECKLIST_TITLE);
            checkListTitle.AddClasses("title02", "groupBreak", "ident01");
            checkListTitle.AddStyleSheets("Inspector/stylesheet.uss");
            section.Add(checkListTitle);

            var descText = TextElements.CreateTextElement(GettingStartedText.OTHER_SCENE_CHECKLIST_DESC);
            descText.AddClasses("ident04");
            descText.AddStyleSheets("Inspector/stylesheet.uss");
            section.Add(descText);

            var buildingText = BuildingElement.Create(
                GettingStartedText.OTHER_SCENE_CHECKLIST_BUILDING_TITLE,
                GettingStartedText.OTHER_SCENE_CHECKLIST_BUILDING_DESC
            );
            buildingText.AddClasses("ident04", "groupBreak");
            buildingText.AddStyleSheets("Inspector/stylesheet.uss");
            section.Add(buildingText);


            var populationRegionText = PopulationRegionElement.Create(
                GettingStartedText.OTHER_SCENE_CHECKLIST_POPULATION_REGION_TITLE,
                GettingStartedText.OTHER_SCENE_CHECKLIST_POPULATION_REGION_DESC
            );
            populationRegionText.AddClasses("ident04", "groupBreak");
            populationRegionText.AddStyleSheets("Inspector/stylesheet.uss");
            section.Add(populationRegionText);

            var moduleServiceText = ModuleElement.Create(
                GettingStartedText.OTHER_SCENE_CHECKLIST_MODULE_SERVICE,
                GettingStartedText.OTHER_SCENE_CHECKLIST_MODULE_DESC
            );
            moduleServiceText.AddClasses("ident04", "groupBreak");
            moduleServiceText.AddStyleSheets("Inspector/stylesheet.uss");
            section.Add(moduleServiceText);

            return section;
        }
    }
}
#endif
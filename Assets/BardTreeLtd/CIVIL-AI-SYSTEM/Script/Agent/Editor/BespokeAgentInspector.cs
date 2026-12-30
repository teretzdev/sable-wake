#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Agent.Inspector
{
    [CustomEditor(typeof(BespokeAgent))]
    public class BespokeAgentInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            IBespokeAgent service = (IBespokeAgent)target;

            if (service.GetData() == null)
                service.Setup(new BespokeAgentData());

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service.gameObject);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            ApplyDefault(service);

            return inspector;
        }

        public void Clear()
        {
            body.Clear();
        }

        void ApplyDefault(IBespokeAgent service)
        {
            body.Clear();

            var element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            var title = TextElements.CreateTextElement(AgentText.BESPOKE_INSPECTOR_TITLE);
            title.AddClasses("title01");
            element.Add(title);

            var desc = TextElements.CreateTextElement(AgentText.BESPOKE_INSPECTOR_DESC);
            element.Add(desc);

            IBuildingService workplace = GetBuilding(service, BUILDING_TYPE.WORKPLACE);
            GameObject home = GetBuilding(service, BUILDING_TYPE.HOUSE)?.gameObject;

            element.Add(CreateWorkplaceSection(service, workplace));
            element.Add(CreateHomeSection(service, home));

            bool hasWorkplace = workplace != null;
            bool hasHome = home != null;
            bool hasJob = hasWorkplace && HasValidJob(service, workplace);

            if (hasWorkplace && hasHome && hasJob)
            {
                var ready = new HelpBox(AgentText.BESPOKE_INSPECTOR_READY, HelpBoxMessageType.Info);
                ready.AddClasses("groupBreak");
                element.Add(ready);
            }

            body.Add(element);
        }

        VisualElement CreateWorkplaceSection(IBespokeAgent service, IBuildingService workplace)
        {
            var section = new VisualElement();
            section.AddStyleSheets("Inspector/stylesheet.uss");
            section.AddClasses("groupBreak");

            var sectionTitle = TextElements.CreateTextElement(BuildingText.WORKPLACE_TITLE);
            sectionTitle.AddClasses("title02");
            section.Add(sectionTitle);

            var content = new VisualElement();
            content.AddClasses("ident01");

            var workplaceGroup = WorkplaceSelectionBuildingGroup.Create(
                service,
                workplace,
                null,
                null,
                BuildingText.WORKPLACE_TITLE,
                BuildingText.JOB_SELECTION_TITLE,
                BuildingText.JOB_SELECTION_TITLE_TOOLTIP,
                this
            );
            content.Add(workplaceGroup);

            if (workplace == null)
            {
                content.Add(new HelpBox(BuildingText.BESPOKE_NO_WORKPLACE_WARNING, HelpBoxMessageType.Warning));
            }
            else if (!HasValidJob(service, workplace))
            {
                content.Add(new HelpBox(BuildingText.BESPOKE_NO_JOB_WARNING, HelpBoxMessageType.Warning));
            }

            section.Add(content);
            return section;
        }

        VisualElement CreateHomeSection(IBespokeAgent service, GameObject home)
        {
            var section = new VisualElement();
            section.AddStyleSheets("Inspector/stylesheet.uss");
            section.AddClasses("groupBreak");

            var sectionTitle = TextElements.CreateTextElement(BuildingText.HOUSE_TITLE);
            sectionTitle.AddClasses("title02");
            section.Add(sectionTitle);

            var content = new VisualElement();
            content.AddClasses("ident01");

            var houseSelector = ObjectElements.CreateObjectField(
                home,
                typeof(BuildingService),
                BuildingText.HOUSE_TITLE,
                callback =>
                {
                    BuildingService newValue = (BuildingService)callback.newValue;

                    if (newValue == null)
                        return;

                    if (newValue.GetCurrentType() != BUILDING_TYPE.HOUSE)
                    {
                        ((ObjectField)callback.target).SetValueWithoutNotify(callback.previousValue);
                        return;
                    }

                    if (newValue.GetAgentPositionService()?.SpaceLeft() <= 0)
                    {
                        ((ObjectField)callback.target).SetValueWithoutNotify(callback.previousValue);
                        return;
                    }

                    service.GetData().SetHome(newValue);
                },
                true
            );
            content.Add(houseSelector);

            if (home == null)
            {
                content.Add(new HelpBox(BuildingText.BESPOKE_NO_HOUSE_WARNING, HelpBoxMessageType.Warning));
            }

            section.Add(content);
            return section;
        }

        bool HasValidJob(IBespokeAgent service, IBuildingService workplace)
        {
            var positionService = workplace.GetAgentPositionService();
            var positions = positionService?.Get();
            if (positions == null || positions.Length == 0)
                return false;

            // A stored slot id that matches nothing means the slot was removed, which is a
            // different failure from an index that never fit -- but both leave this agent with
            // nowhere to work, so both read as invalid here.
            return positionService.Resolve(service.GetData().GetJobSlot(), service.GetData().GetJob(), out _) != null;
        }

        IBuildingService GetBuilding(IBespokeAgent service, BUILDING_TYPE type)
        {
            var data = service.GetData();
            if (data == null)
                return null;

            var buildings = data.GetBuildings(type);
            if (buildings == null || buildings.Length < 1)
                return null;

            return buildings[0];
        }
    }
}
#endif

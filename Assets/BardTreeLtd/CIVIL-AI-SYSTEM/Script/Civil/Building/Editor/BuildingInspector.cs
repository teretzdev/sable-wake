#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using System;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.Civil.Building.Zone;

namespace BardTreeLtd.CivilAiSystem.Civil.Building.Inspector
{
    [CustomEditor(typeof(BuildingService))]
    public class BuildingInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        EditorInspectorInterface<IBuildingService> properties;

        public override VisualElement CreateInspectorGUI()
        {
            BuildingService service = (BuildingService)target;

            if(inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (properties == null)
                properties = new EditorInspectorInterface<IBuildingService>(serializedObject, service);


            // Cleared here rather than per-branch so a rebuild that lands back on the default
            // type selection replaces the previous contents instead of appending to them.
            body.Clear();

            if (!ApplySpecificType(service.GetCurrentType(), service))
                ApplyDefault(service);

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            return inspector;
        }

        bool ApplySpecificType(BUILDING_TYPE? type, IBuildingService service)
        {
            if (type == null)
                return false;

            switch (type)
            {
                case BUILDING_TYPE.HOUSE:
                    body.Add(HouseInspector.Display(service, this, properties));
                    return true;
                case BUILDING_TYPE.WORKPLACE:
                    body.Add(WorkplaceInspector.Display(service, this, properties));
                    return true;
                default:
                    return false;
            }
        }

        void ApplyDefault(BuildingService service)
        {
            var text = TextElements.CreateTextElement(BuildingText.BUILDING_SERVICE_DESC);

            string[] types = CreateTypes();
            int mode = 0;

            var applyButton = Element.CreateButton("Apply", () => CreateData((BUILDING_TYPE)Enum.Parse(typeof(BUILDING_TYPE), types[mode]), service));
            applyButton.AddStyleSheets("Inspector/stylesheet.uss");

            var typeSelection = Element.CreateDropDownField(mode, BuildingText.BUILDING_SERVICE_SELECT_TYPE, types, callback =>
            {
                if (callback.newValue == "None")
                {
                    applyButton.SetEnabled(false);
                }
                else
                {
                    applyButton.SetEnabled(true);
                }

                for(int i = 0; i < types.Length; i++)
                {
                    if (types[i] == callback.newValue)
                        mode = i;
                }
            });
            applyButton.SetEnabled(false);

            body.Add(text);
            body.Add(typeSelection);
            body.Add(applyButton);
        }

        string[] CreateTypes()
        {
            List<string> types = new List<string>(){ "None" };
            types.AddRange(System.Enum.GetNames(typeof(BUILDING_TYPE)));

            return types.ToArray();
        }

        void CreateData(BUILDING_TYPE type, BuildingService service)
        {
            IBuildingData data = null;

            switch (type)
            {
                case BUILDING_TYPE.HOUSE:
                    data = new HouseData();
                    data.Setup(
                        service.gameObject, 
                        new SuiteService(new SuiteData()), 
                        new AgentPositionService(
                        new IAgentPosition[1] {
                            new AgentPosition(
                                new HousePositionRequirement(), 
                                new HousePosition(),
                                5,
                                null,
                                service
                                ) 
                        })
                    );
                    break;
                case BUILDING_TYPE.WORKPLACE:
                    data = new WorkplaceData(new List<ItemSystem.Item>(), new List<Common.Actions.Route.IRouteAction>(), new ZoneService(null));
                    data.Setup(
                        service.gameObject,
                        new SuiteService(new SuiteData()),
                        new AgentPositionService(
                        new IAgentPosition[1] {
                            new AgentPosition(
                                null,
                                new WorkplacePosition(),
                                1,
                                null,
                                service
                                )
                        })
                    );
                    break;
                default:
                    return;
            }

            if (data != null)
            {
                service.Setup(
                    data,
                    service.gameObject
                );
                properties.UpdateProperty<IBuildingData>("data", data);
            }

            CreateInspectorGUI();
        }
    }
}
#endif
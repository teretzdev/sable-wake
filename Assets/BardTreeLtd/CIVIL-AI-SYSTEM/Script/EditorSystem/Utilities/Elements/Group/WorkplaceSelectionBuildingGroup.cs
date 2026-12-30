#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Agent.Inspector;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class WorkplaceSelectionBuildingGroup
    {
        public static VisualElement Create(
            IBespokeAgent bespokeAgent,
            IBuildingService service,
            string title,
            string titleTooltip,
            string workplaceText,
            string jobSelectionText,
            string jobSelectionTooltip,
            BespokeAgentInspector inspector
        )
        {
            IBuildingService buildingService = service == null 
                ? null 
                : bespokeAgent.GetData().GetBuildings(BUILDING_TYPE.WORKPLACE).First();

            GameObject workplace = buildingService == null ? null : buildingService.gameObject;

            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
            {
                var serviceTitleElement = TextElements.CreateTextElement(title, null, titleTooltip);
                element.Add(serviceTitleElement);
            }

            var workplaceSelector = ObjectElements.CreateObjectField(
                workplace != null ? workplace.gameObject : null,
                typeof(BuildingService),
                workplaceText,
                callback =>
                {
                    BuildingService newValue = (BuildingService)callback.newValue;

                    if (newValue == null)
                        return;

                    if (newValue.GetCurrentType() != BUILDING_TYPE.WORKPLACE)
                    {
                        ((ObjectField)callback.target).SetValueWithoutNotify(callback.previousValue);
                        return;
                    }

                    if (newValue.GetAgentPositionService()?.SpaceLeft() <= 0)
                    {
                        ((ObjectField)callback.target).SetValueWithoutNotify(callback.previousValue);
                        return;
                    }

                    bespokeAgent.GetData().SetWorkplace(newValue);
                    EditorChangeRecorder.MarkChanged(bespokeAgent as UnityEngine.Object, newValue);
                    element.Clear();
                    inspector.Clear();
                    inspector.CreateInspectorGUI();
                },
                true
            );
            if (title != null)
            {
                workplaceSelector.AddClasses("ident02");
            }
            element.Add(workplaceSelector);

            if (workplace != null)
            {
                IAgentPosition[] positions = service.GetAgentPositionService()?.Get();

                if (positions != null && positions.Length > 0)
                {
                    var positionService = service.GetAgentPositionService();
                    string[] options = DescribeWorkplacePositions(positions);

                    positionService.Resolve(
                        bespokeAgent.GetData().GetJobSlot(),
                        bespokeAgent.GetData().GetJob(),
                        out var selectedIndex);

                    var dropdownElement = Element.CreateDropDownField(
                            selectedIndex < 0 ? 0 : selectedIndex,
                            jobSelectionText,
                            options,
                            callback =>
                            {
                                // Selected by the option's own position rather than by matching
                                // its text: two slots can legitimately carry the same role, and a
                                // text search always found the first, leaving the second
                                // unselectable.
                                int index = Array.IndexOf(options, callback.newValue);

                                if (index < 0 || index >= positions.Length)
                                    return;

                                bespokeAgent.GetData().SetJobSlot(positions[index].GetId(), index);
                                EditorChangeRecorder.MarkChanged(bespokeAgent as UnityEngine.Object, service as UnityEngine.Object);
                            },
                            jobSelectionTooltip
                        );
                    dropdownElement.AddClasses("ident02");
                    element.Add(dropdownElement);

                    if (selectedIndex < 0)
                    {
                        var missingSlot = HelpBoxElements.CreateBespokeJobSlotMissingWarning();
                        missingSlot.AddClasses("ident02");
                        element.Add(missingSlot);
                    }
                }
                else
                {
                    var warning = HelpBoxElements.CreateBuildingHasNoPositionWarning();
                    warning.AddClasses("ident02");
                    element.Add(warning);
                }
            }

            return element;
        }


        /// <summary>
        /// One label per slot, numbered so that two slots sharing a role stay distinguishable.
        /// A slot whose role does not resolve is still listed -- it is a real position the agent
        /// can be put in, and hiding it would shift every later entry.
        /// </summary>
        private static string[] DescribeWorkplacePositions(IAgentPosition[] positions)
        {
            var repository = JobRoleResolver.LoadWorkRepository();
            var labels = new string[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                var data = positions[i]?.Get();
                var resolution = JobRoleResolver.Resolve(repository, data?.GetRoleId(), data?.GetRole() ?? -1);

                labels[i] = $"{i + 1}. {resolution.Name ?? "Unknown role"}";
            }

            return labels;
        }

    }
}
#endif

#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Group
{
    public class CurrentActionStateDisplayGroup
    {
        public static VisualElement Create(
            IAgentActionProcessor data,
            IModuleSettings moduleSettings,
            string title,
            string titleTooltip,
            string desc
        )
        {
            var stylingText = new List<string>();

            VisualElement element = new VisualElement();
            element.AddStyleSheets("Inspector/stylesheet.uss");

            if (title != null)
                stylingText.Add("ident01");

            if (title != null)
            {
                var serviceTitleElement = TextElements.CreateTextElement(title, null, titleTooltip);
                serviceTitleElement.AddClasses("title02");
                element.Add(serviceTitleElement);
            }

            if(desc != null)
            {
                var descElement = TextElements.CreateTextElement(desc);
                descElement.AddClasses(stylingText.ToArray());
                element.Add(descElement);
            }


            if (data == null || moduleSettings == null)
            {
                var unavailableElement = TextElements.CreateTextElement("Action state unavailable");
                unavailableElement.AddClasses(stylingText.ToArray());
                element.Add(unavailableElement);
                return element;
            }

            var actionTypeCollection = Resources.Load<ActionTypeCollection>(moduleSettings.GetActionTypeCollectionRepository());

            var currentAction = data.GetAction();

            if(currentAction == null)
            {
                var noActionElement = TextElements.CreateTextElement("No Action");
                noActionElement.AddClasses(stylingText.ToArray());
                element.Add(noActionElement);
                return element;
            }

            var actionTypeName = currentAction.ActionType.ToString();
            if (actionTypeCollection != null)
            {
                var actionTypeNames = actionTypeCollection.GetActionTypeName();
                if (actionTypeNames != null && currentAction.ActionType >= 0 && currentAction.ActionType < actionTypeNames.Length)
                    actionTypeName = actionTypeNames[currentAction.ActionType];
            }

            var actionTypeDisplay = TextElements.CreateTextElement($"Type: {actionTypeName}");
            actionTypeDisplay.AddClasses(stylingText.ToArray());
            element.Add(actionTypeDisplay);

            var targetDisplay = TextElements.CreateTextElement($"Goal: {data.GetActionProcessState()?.GetGoalLocation()}");
            targetDisplay.AddClasses(stylingText.ToArray());
            element.Add(targetDisplay);

            if (currentAction.endpointBehaviour != null)
            {
                element.Add(DisplayEndpointBehaviour(data, stylingText));
            }


            return element;
        }

        static VisualElement DisplayEndpointBehaviour(IAgentActionProcessor data, List<string> stylingText)
        {
            VisualElement element = new VisualElement();

            string currentTime = Formatter.RemoveDecimalPlace(data.GetMutationService()?.GetCurrentTime() ?? 0);

            if(data.GetActionProcessState()?.GetAction()?.endpointBehaviour?.poiAction == false)
            {
                element.Add(DisplayWaitingTime(data, currentTime, stylingText));
                return element;
            }

            element.Add(DisplayWatingTimePOIAction(data, currentTime, stylingText));

            var poiAction = SettingsLoader.GetModuleSettings()?.GetPOITypeGroupRepository()?.GetCollection("Action");
            var poiActionKeys = poiAction?.GetKeys();
            var poiActionIndex = data.GetActionProcessState()?.GetAction()?.endpointBehaviour?.actionId ?? 0;
            var poiActionName = "Unknown";
            if (poiActionKeys != null && poiActionIndex >= 0 && poiActionIndex < poiActionKeys.Length)
                poiActionName = poiActionKeys[poiActionIndex];
            var poiActionText = TextElements.CreateTextElement(
                $"POI Action: {poiActionName}"
            );
            poiActionText.AddClasses(stylingText.ToArray());
            element.Add(poiActionText);


            return element;
        }

        static VisualElement DisplayWaitingTime(IAgentActionProcessor data, string currentTime, List<string> stylingText)
        {
            var lengthTime = data.GetActionProcessState()?.GetAction().endpointBehaviour?.GetWaitTime() ?? 0;
            var timeDisplay = TextElements.CreateTextElement($"Waiting Time: {currentTime}/{lengthTime}");
            timeDisplay.AddClasses(stylingText.ToArray());
            return timeDisplay;
        }

        static VisualElement DisplayWatingTimePOIAction(IAgentActionProcessor data, string currentTime, List<string> stylingText)
        {
            var poi = data.GetActionProcessState()?.GetGoalItem()?.poiActionCollection.GetAllPOIs(
                    new Common.POISystem.POISearch(data.GetActionProcessState()?.GetAction()?.endpointBehaviour?.actionId)
                )?
                .FirstOrDefault();
            var lengthTime = poi?.GetEndpointBehaviour()?.GetWaitTime() ?? 0;
            var timeDisplay = TextElements.CreateTextElement($"Waiting Time: {currentTime}/{lengthTime}");
            timeDisplay.AddClasses(stylingText.ToArray());
            return timeDisplay;
        }
    }
}
#endif

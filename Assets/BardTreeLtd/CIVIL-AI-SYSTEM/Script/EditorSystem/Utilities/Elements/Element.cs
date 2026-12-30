#if UNITY_EDITOR
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using System;
using System.Collections.Generic;
using SharedElement = BardTreeLtd.Shared.Utils.Editor.Element;
using SharedDropdownElements = BardTreeLtd.Shared.Utils.Editor.DropdownElements;
using SharedHelpBoxElements = BardTreeLtd.Shared.Utils.Editor.HelpBoxElements;
using SharedNumberElements = BardTreeLtd.Shared.Utils.Editor.NumberElements;
using SharedObjectElements = BardTreeLtd.Shared.Utils.Editor.ObjectElements;
using SharedTextElements = BardTreeLtd.Shared.Utils.Editor.TextElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements
{
    public static class Element
    {
        public static Button CreateButton(string text, Action onClick = null, string tooltip = null)
        {
            return SharedElement.CreateButton(text, onClick, tooltip);
        }

        public static Foldout CreateFoldout(string title, bool collapsed = false)
        {
            return SharedElement.CreateFoldout(title, collapsed);
        }

        #region Drop Down

        public static DropdownField CreateDropDownField(int value, string label, string[] options, EventCallback<ChangeEvent<string>> onValueChanged = null, string tooltip = null)
        {
            return SharedElement.CreateDropDownField(value, label, options, onValueChanged, tooltip);
        }

        #endregion

        #region Toggles 

        public static Toggle CreateToggle(bool value, string label, EventCallback<ChangeEvent<bool>> onValueChanged = null, string tooltip = null, bool changable = true)
        {
            return SharedElement.CreateToggle(value, onValueChanged, label, tooltip, changable);
        }

        #endregion
    }

    public static class TextElements
    {
        public static TextField CreateTextField(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null)
            => SharedTextElements.CreateTextField(value, label, onValueChanged);

        public static TextField CreateTextArea(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null)
            => SharedTextElements.CreateTextArea(value, label, onValueChanged);

        public static TextElement CreateTextElement(string text = null, EventCallback<ChangeEvent<string>> onValueChanged = null, string tooltip = null)
            => SharedTextElements.CreateTextElement(text, onValueChanged, tooltip);
    }

    public static class ObjectElements
    {
        public static ObjectField CreateObjectField(UnityEngine.Object value, Type type, string label, EventCallback<ChangeEvent<UnityEngine.Object>> onValueChanged = null, bool allowSceneObjects = false, string tooltip = null, bool changable = true)
            => SharedObjectElements.CreateObjectField(value, type, label, onValueChanged, allowSceneObjects, tooltip, changable);

        public static CurveField CreateCurveField(string label, AnimationCurve curve, UnityEngine.Color colour, UnityEngine.Rect scale, EventCallback<ChangeEvent<AnimationCurve>> onValueChanged = null)
            => SharedObjectElements.CreateCurveField(label, curve, colour, scale, onValueChanged);
    }

    public static class NumberElements
    {
        public static FloatField CreateFloatElement(float value = 0f, string label = null, EventCallback<ChangeEvent<float>> onValueChanged = null, string tooltip = null, float? min = null, float? max = null)
            => SharedNumberElements.CreateFloatElement(value, label, onValueChanged, tooltip, min, max);

        public static IntegerField CreateIntElement(int value = 0, string label = null, EventCallback<ChangeEvent<int>> onValueChanged = null, bool changable = true)
            => SharedNumberElements.CreateIntElement(value, label, onValueChanged, changable);

        public static Slider CreateSlider(float value, float min, float max, string label, EventCallback<ChangeEvent<float>> onValueChanged = null)
            => SharedNumberElements.CreateSlider(value, min, max, label, onValueChanged);

        public static MinMaxSlider CreateSliderMinMax(float minValue, float maxValue, float min, float max, string label, EventCallback<ChangeEvent<UnityEngine.Vector2>> onValueChanged = null)
            => SharedNumberElements.CreateSliderMinMax(minValue, maxValue, min, max, label, onValueChanged);
    }

    public static class DropdownElements
    {
        public static DropdownField CreateDropdownElement(string value, List<string> choices, EventCallback<ChangeEvent<string>> onValueChanged = null, string label = null, string tooltip = null)
            => SharedDropdownElements.CreateDropdownElement(value, choices, onValueChanged, label, tooltip);

        public static DropdownField CreateDropdownElement(string value, string[] choices, EventCallback<ChangeEvent<string>> onValueChanged = null, string label = null, string tooltip = null)
            => SharedDropdownElements.CreateDropdownElement(value, choices, onValueChanged, label, tooltip);
    }

    public static class HelpBoxElements
    {
        public static VisualElement Create(string value, HelpBoxMessageType level)
            => SharedHelpBoxElements.Create(value, level);

        public static VisualElement CreateSystemComponentError() => SharedHelpBoxElements.CreateSystemComponentError();
        public static VisualElement CreateBuildingSelectionWarning() => SharedHelpBoxElements.CreateBuildingSelectionWarning();
        public static VisualElement CreateBuildingHasNoPositionWarning() => SharedHelpBoxElements.CreateBuildingHasNoPositionWarning();
        public static VisualElement CreateHouseBuildingMissingWarning() => SharedHelpBoxElements.CreateHouseBuildingMissingWarning();
        public static VisualElement CreateMissingBehaviourTree(string name) => SharedHelpBoxElements.CreateMissingBehaviourTree(name);
        public static VisualElement CreateWorkplaceBuildingMissingWarning() => SharedHelpBoxElements.CreateWorkplaceBuildingMissingWarning();
        public static VisualElement CreateNoBuildingMissingWarning() => SharedHelpBoxElements.CreateNoBuildingMissingWarning();
        public static VisualElement CreateHasAllBuildingsInfo() => SharedHelpBoxElements.CreateHasAllBuildingsInfo();
        public static VisualElement CreateNoPopulationRegionWarning() => SharedHelpBoxElements.CreateNoPopulationRegionWarning();
        public static VisualElement CreatePopulationRegionHasNoRegionWarning() => SharedHelpBoxElements.CreatePopulationRegionHasNoRegionWarning();
        public static VisualElement CreatePopulationRegionHasNoPopWarning() => SharedHelpBoxElements.CreatePopulationRegionHasNoPopWarning();
        public static VisualElement CreatePopulationRegionInfo() => SharedHelpBoxElements.CreatePopulationRegionInfo();
        public static VisualElement CreateMissingModuleServiceWarning() => SharedHelpBoxElements.CreateMissingModuleServiceWarning();
        public static VisualElement CreateModuleServiceInfo() => SharedHelpBoxElements.CreateModuleServiceInfo();
        public static VisualElement CreateItemPropertiesCollectionMissingWarning() => SharedHelpBoxElements.CreateItemPropertiesCollectionMissingWarning();
        public static VisualElement CreateJobRoleMissingWarning(string repositoryName) => SharedHelpBoxElements.CreateJobRoleMissingWarning(repositoryName);
        public static VisualElement CreateJobRoleIndexOutOfRangeWarning(int index, int count, string repositoryName) => SharedHelpBoxElements.CreateJobRoleIndexOutOfRangeWarning(index, count, repositoryName);
        public static VisualElement CreateJobRoleHealedInfo(string jobName) => SharedHelpBoxElements.CreateJobRoleHealedInfo(jobName);
        public static VisualElement CreateCharacterRequirementRoleMissingWarning(int index, int count, string repositoryName) => SharedHelpBoxElements.CreateCharacterRequirementRoleMissingWarning(index, count, repositoryName);
        public static VisualElement CreateBespokeJobSlotMissingWarning() => SharedHelpBoxElements.CreateBespokeJobSlotMissingWarning();
        public static VisualElement CreateDuplicateAgentPositionIdWarning() => SharedHelpBoxElements.CreateDuplicateAgentPositionIdWarning();
    }
}
#endif

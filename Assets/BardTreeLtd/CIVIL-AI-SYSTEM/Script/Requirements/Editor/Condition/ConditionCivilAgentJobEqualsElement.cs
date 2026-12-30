#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Requirements.Conditions;
using BardTreeLtd.Shared.Utils.Base;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Requirements.Editor.Conditions
{
    internal static class ConditionCivilAgentJobEqualsElement
    {
        public static VisualElement Create(ConditionCivilAgentJobEquals condition, VisualElement parent)
        {
            var container = CivilConditionEditorHelper.CreateContainer("Job Equals");

            container.Add(CreateJobPicker(condition));
            container.Add(CivilConditionEditorHelper.CreateTargetDropdown(condition.target, value =>
            {
                condition.target = value;
                ObjectManipulation.SaveScriptableObject(condition);
            }));

            return container;
        }

        static VisualElement CreateJobPicker(ConditionCivilAgentJobEquals condition)
        {
            var options = JobRoleResolver.GetWorkOptions();

            if (options == null || options.Length == 0)
            {
                var missing = new VisualElement();
                missing.Add(HelpBoxElements.Create(
                    "No work behaviour tree could be loaded, so jobs cannot be listed. The name below is used as-is.",
                    HelpBoxMessageType.Warning));
                missing.Add(CivilConditionEditorHelper.CreateStringField(condition.jobName, "Job Name", value =>
                {
                    condition.jobName = value;
                    ObjectManipulation.SaveScriptableObject(condition);
                }));
                return missing;
            }

            var element = new VisualElement();
            var resolution = JobRoleResolver.ResolveInWorkRepository(condition.jobId, -1);

            if (!string.IsNullOrWhiteSpace(condition.jobId) && !resolution.IsResolved)
            {
                element.Add(HelpBoxElements.Create(
                    $"This condition points at a job that is not in the current work tree"
                    + (string.IsNullOrWhiteSpace(condition.jobName) ? "." : $" (last known as \"{condition.jobName}\")."),
                    HelpBoxMessageType.Warning));
            }

            var names = JobRoleResolver.GetOptionNames(options).ToList();
            var current = ResolveCurrentName(condition, options, resolution);

            var dropdown = DropdownElements.CreateDropdownElement(current, names, callback =>
            {
                var picked = options.FirstOrDefault(option => option.Name == callback.newValue);
                condition.jobId = picked.Id;
                condition.jobName = picked.Name;
                ObjectManipulation.SaveScriptableObject(condition);
            }, "Job");
            dropdown.style.maxWidth = 260;

            element.Add(dropdown);
            return element;
        }

        static string ResolveCurrentName(
            ConditionCivilAgentJobEquals condition,
            JobRoleOption[] options,
            JobRoleResolution resolution)
        {
            if (resolution.IsResolved)
                return resolution.Name;

            if (string.IsNullOrWhiteSpace(condition.jobId) && !string.IsNullOrWhiteSpace(condition.jobName))
            {
                foreach (var option in options)
                {
                    if (!string.Equals(option.Name, condition.jobName, System.StringComparison.OrdinalIgnoreCase))
                        continue;

                    condition.jobId = option.Id;
                    ObjectManipulation.SaveScriptableObject(condition);
                    return option.Name;
                }
            }

            return condition.jobName ?? string.Empty;
        }
    }
}
#endif

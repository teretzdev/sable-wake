#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Population.Inspector
{
    [CustomEditor(typeof(WorkPoolEntryRequirement))]
    public class WorkPoolEntryRequirementInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            WorkPoolEntryRequirement data = (WorkPoolEntryRequirement)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
                DisplayBody(data);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(data);
            }

            return inspector;
        }


        void DisplayBody(WorkPoolEntryRequirement data)
        {
            var title = TextElements.CreateTextElement(CharacterPoolText.CHARACTER_POOL_REQUIREMENT_WORKPLACE_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");

            var currentValue = (PropertiesWorkPoolEntry)data.Get();
            var repository = JobRoleResolver.LoadWorkRepository();
            var roleOptions = JobRoleResolver.GetOptions(repository);
            var options = JobRoleResolver.GetOptionNames(roleOptions);

            body.Add(title);

            if (options == null)
            {
                body.Add(HelpBoxElements.CreateMissingBehaviourTree("Work"));
                return;
            }

            var resolution = JobRoleResolver.Resolve(repository, currentValue.id, currentValue.value);
            var repositoryName = JobRoleResolver.ActiveWorkRepositoryName();
            VisualElement notice = null;

            switch (resolution.Status)
            {
                case JobRoleStatus.HealedFromIndex:
                    // Same upconversion as the workplace inspector: the id is stamped where the
                    // repository the author is working in is actually known.
                    if (!Application.isPlaying)
                    {
                        data.Set(new PropertiesWorkPoolEntry(resolution.Id, resolution.Index));
                        EditorUtility.SetDirty(data);
                    }

                    notice = HelpBoxElements.CreateJobRoleHealedInfo(resolution.Name);
                    break;

                case JobRoleStatus.MissingId:
                    notice = HelpBoxElements.CreateJobRoleMissingWarning(repositoryName);
                    break;

                case JobRoleStatus.IndexOutOfRange:
                    notice = HelpBoxElements.CreateCharacterRequirementRoleMissingWarning(
                        currentValue.value, resolution.Count, repositoryName);
                    break;
            }

            var dropdownElement = Element.CreateDropDownField(
                    resolution.Index < 0 ? 0 : resolution.Index,
                    "Work Behaviour Required",
                    options,
                    callback =>
                    {
                        var enumValue = callback.newValue;
                        for (int i = 0; i < options.Length; i++)
                        {
                            if (enumValue == options[i])
                                data.Set(new PropertiesWorkPoolEntry(roleOptions[i].Id, i));
                        }
                    },
                    "This requires the agent being spawned to have a specific work role"
                );
            dropdownElement.AddStyleSheets("Inspector/stylesheet.uss");
            dropdownElement.AddClasses("buildingPositionWidgetDropdown");

            body.Add(dropdownElement);

            if (notice != null)
                body.Add(notice);
        }
    }
}
#endif

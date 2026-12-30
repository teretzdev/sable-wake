#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements.Checklist
{
    public class ModuleElement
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

            if (HasModuleServiceWithinScene())
            {
                AddToSectionCorrectly(section, subSection, HelpBoxElements.CreateModuleServiceInfo());
            }
            else
            {
                AddToSectionCorrectly(section, subSection, HelpBoxElements.CreateMissingModuleServiceWarning());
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

        static private bool HasModuleServiceWithinScene()
        {
            // Check if modules are initialized instead of looking for legacy ModuleService
            return BardTreeLtd.Shared.Module.ModuleInitializer.IsInitialized();
        }
    }
}
#endif

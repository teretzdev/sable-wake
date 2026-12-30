#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement
{
    public class InteractorCandidateSection
    {
        public static VisualElement Create(EditorInspectorInterface<Interactor> properties)
        {
            var element = new VisualElement();
            element.AddClasses("groupBreak");

            var propertyObj = properties.GetObjClass();

            var title = TextElements.CreateTextElement(InteractorText.INTERACTOR_CANDIDATE_SECTION_TITLE);
            title.AddClasses("title02");

            var section = new VisualElement();
            section.AddClasses("ident01");

            var desc = TextElements.CreateTextElement(InteractorText.INTERACTOR_CANDIDATE_SECTION_DESCRIPTION);
            section.Add(desc);

            section.Add(ObjectElements.CreateObjectField(
               properties.GetValue<GameObject>(nameof(propertyObj.Candidate)),
               Type.GetType("UnityEngine.GameObject, UnityEngine"),
               InteractorText.INTERACTOR_CANDIDATE_SECTION_ITEM,
                callback => { properties.UpdateProperty<GameObject>(nameof(propertyObj.Candidate), (GameObject)callback.newValue); },
               true
            ));

            element.Add(title);
            element.Add(section);

            return element;
        }

    }
}

#endif
#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory
{

    [CustomEditor(typeof(Interactor))]
    public class InteractorInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        EditorInspectorInterface<Interactor> properties;

        public override VisualElement CreateInspectorGUI()
        {
            Interactor service = (Interactor)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (properties == null)
                properties = new EditorInspectorInterface<Interactor>(serializedObject, service);
           
            ApplyDefault(service);

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            return inspector;
        }

        void ApplyDefault(Interactor service)
        {
            body.Clear();

            body.AddStyleSheets("Inspector/stylesheet.uss");
            var title = TextElements.CreateTextElement(InteractorText.INTERACTOR_TITLE);
            title.AddClasses("title01");

            var desc = TextElements.CreateTextElement(InteractorText.INTERACTOR_DESCRIPTION);

            var parameters = new VisualElement();
            body.Add(title);
            body.Add(desc);
            body.Add(parameters);

            var candidateSection = InteractorCandidateSection.Create(properties);
            var setActiveSection = InteractorSetActiveSection.Create(properties);
            var setSpawnItemSection = InteractorSpawnItemSection.Create(properties);
            var onCountSection = InteractorOnCountSection.Create(properties);

            parameters.Add(candidateSection);
            parameters.Add(setActiveSection);
            parameters.Add(setSpawnItemSection);
            parameters.Add(onCountSection);

        }
    }
}
#endif
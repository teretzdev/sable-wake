#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Inventory.EditorElement;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory
{
    [CustomEditor(typeof(Item))]
    public class ItemInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        IModuleSettings moduleSettings;
        EditorInspectorInterface<Item> properties;

        public override VisualElement CreateInspectorGUI()
        {
            Item service = (Item)target;
            moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (properties == null)
                properties = new EditorInspectorInterface<Item>(serializedObject, service);

            if (CanDisplay())
                ApplyDefault(service);
            else
                ApplyWarningState();

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            return inspector;
        }

        void ApplyDefault(Item service)
        {
            body.Clear();

            body.AddStyleSheets("Inspector/stylesheet.uss");
            var title = TextElements.CreateTextElement(ItemText.ITEM_TITLE);
            title.AddClasses("title01");

            var parameters = new VisualElement();
            body.Add(title);
            body.Add(parameters);

            var propertiesElement = ItemProperties.Create(properties, moduleSettings);

            // Point of interests
            var poi = ItemPointsOfInterests.CreateState(properties, service);

            // Interactor List
            var interactionSection = ItemInteractionSection.Create(service);

            // State
            var stateState = new ItemState().CreateState(service, 250);

            parameters.Add(propertiesElement);
            parameters.Add(poi);
            parameters.Add(interactionSection);
            parameters.Add(stateState);
        }

        bool CanDisplay()
        {
            return moduleSettings.GetItemNameCollection() != null
                && moduleSettings.GetItemSizeCollection() != null
                && moduleSettings.GetItemTypeCollection() != null;
        }

        void ApplyWarningState()
        {
            body.Clear();
            body.Add(HelpBoxElements.CreateItemPropertiesCollectionMissingWarning());
        }
    }
}
#endif

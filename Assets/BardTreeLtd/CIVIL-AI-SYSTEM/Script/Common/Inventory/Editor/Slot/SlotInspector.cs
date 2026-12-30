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
    [CustomEditor(typeof(Slot))]
    public class SlotInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;
        CivilAIModuleSettings moduleSettings;
        EditorInspectorInterface<Slot> properties;

        public override VisualElement CreateInspectorGUI()
        {
            Slot service = (Slot)target;
            moduleSettings = Resources.Load<CivilAIModuleSettings>(SettingsLoader.GetModuleSettingsLocation());

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if(properties == null)
                properties = new EditorInspectorInterface<Slot>(serializedObject, service);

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

        void ApplyDefault(Slot service)
        {
            body.Clear();

            body.AddStyleSheets("Inspector/stylesheet.uss");
            var title = TextElements.CreateTextElement(SlotText.SLOT_TITLE);
            title.AddClasses("title01");

            var parameters = new VisualElement();
            body.Add(title);
            body.Add(parameters);

            var size = SlotSize.Create(properties, moduleSettings);
            var type = SlotType.Create(properties, moduleSettings);
            var state = new SlotState().CreateState(service, 250);
            var debug = new SlotDebug().CreateState(service);

            parameters.Add(size);
            parameters.Add(type);
            parameters.Add(state);
            parameters.Add(debug);

        }

        bool CanDisplay()
        {
            return moduleSettings.itemNameCollection != null
                && moduleSettings.itemSizeCollection != null
                && moduleSettings.itemTypeCollection != null;
        }

        void ApplyWarningState()
        {
            body.Clear();
            body.Add(HelpBoxElements.CreateItemPropertiesCollectionMissingWarning());
        }
    }
}
#endif

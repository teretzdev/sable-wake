
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using UnityEngine.SceneManagement;
using System.Linq;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Menu.Tutorial.GettingStarted
{
    public class GettingStartedMenu : EditorWindow
    {
        VisualElement inspector;
        VisualElement body;

        string[] exampleSceneNames = new string[] { "Example Scene", "Performance Scene" };

        long updateSpeed = 500; // 500ms
        GettingStartedMode currentMode;

        [MenuItem("BardTreeLtd/Civil AI/Help/Getting Started", false, 100)]
        static void Init()
        {
            // Get existing open window or if none, make a new one:
            GettingStartedMenu window = (GettingStartedMenu)EditorWindow.GetWindow(typeof(GettingStartedMenu), false, "Getting Started");
            window.Show();
        }

        public void CreateGUI()
        {
            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new ScrollView(ScrollViewMode.Vertical);
                inspector.Add(body);
            }

            currentMode = SelectMode();

            ApplyModeBody(currentMode);

            inspector.schedule.Execute(UpdateInspector).Every(updateSpeed);

            rootVisualElement.Add(inspector);
        }


        void ApplyDefault()
        {
            var text = TextElements.CreateTextElement(BuildingText.BUILDING_SERVICE_DESC);

            string[] types = new string[] { "Test" };
            int mode = 0;

            var applyButton = Element.CreateButton("Apply");
            applyButton.AddStyleSheets("Inspector/stylesheet.uss");

            var typeSelection = Element.CreateDropDownField(mode, BuildingText.BUILDING_SERVICE_SELECT_TYPE, types, callback =>
            {
                if (callback.newValue == "None")
                {
                    applyButton.SetEnabled(false);
                }
                else
                {
                    applyButton.SetEnabled(true);
                }

                for (int i = 0; i < types.Length; i++)
                {
                    if (types[i] == callback.newValue)
                        mode = i;
                }
            });
            applyButton.SetEnabled(false);

            body.Add(text);
            body.Add(typeSelection);
            body.Add(applyButton);
        }

        private void UpdateInspector()
        {
            if (currentMode == SelectMode())
                return;

            body.Clear();
            currentMode = SelectMode();
            ApplyModeBody(currentMode);
        }

        private void ApplyModeBody(GettingStartedMode mode)
        {
            switch (mode)
            {
                case GettingStartedMode.behaviourTreeEditor:
                    body.Add(BehaviourTreeEditorMenu.Display(this));
                    break;
                case GettingStartedMode.exampleScene:
                    body.Add(ExampleSceneMenu.Display(this));
                    break;
                case GettingStartedMode.otherScene:
                    body.Add(OtherSceneMenu.Display(this));
                    break;
                default:
                    ApplyDefault();
                    break;
            }
        }

        GettingStartedMode SelectMode()
        {
            Scene scene = SceneManager.GetActiveScene();

            if (focusedWindow?.GetType().ToString().Contains("Editor.FlowchartWindow") == true)
                return GettingStartedMode.behaviourTreeEditor;

            if (exampleSceneNames.Contains(scene.name))
                return GettingStartedMode.exampleScene;

            return GettingStartedMode.otherScene;
        }


        enum GettingStartedMode
        {
            intro = 0,
            exampleScene,
            otherScene,
            behaviourTreeEditor
        }
    }
}
#endif
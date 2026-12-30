#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.CivilAiSystem.Animation.Editor.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.Animation
{
    public class AnimationMenu : EditorWindow
    {
        CoreAnimationSelector animationSelectorCore;
        ListView widget;

        [MenuItem("BardTreeLtd/Civil AI/Animation Editor", false, 1)]
        public static void Open()
        {
            GetWindow<AnimationMenu>("Animation Editor");
        }


        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.flexGrow = 1;

            LoadAnimationSets("");

            HelpBox helpboxMenu = new HelpBox()
            {
                text = "This is used to override core animations for agents. Agents are updated on action end. It is calculated top down (#0, #1...) and stops at the first group where all requirements are met by the agent.",
                messageType = HelpBoxMessageType.Info,
            };
            helpboxMenu.style.marginBottom = 4;

            widget = CoreAnimationSelectorWidget.Create(animationSelectorCore);

            root.Add(helpboxMenu);
            root.Add(widget);
        }

        void LoadAnimationSets(string address)
        {
            animationSelectorCore = Resources.Load<CoreAnimationSelector>(BardTreeLtd.CivilAiSystem.Module.Utils.SettingsLoader.GetResourcesAddress("AnimationSystem/Core/Core"));
        }
    }

}

#endif

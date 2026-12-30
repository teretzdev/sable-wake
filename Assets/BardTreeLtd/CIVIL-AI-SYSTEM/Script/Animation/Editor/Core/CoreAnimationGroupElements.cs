#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.Shared.Requirements.Editor;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor.Core
{
    public class CoreAnimationGroupElements
    {
        public static VisualElement AnimationGroupElement(ICoreAnimationGroup animationGroup)
        {
            VisualElement element = new();
            element.style.flexGrow = 1;

            var name = TextElements.CreateTextField(animationGroup.name, "Name:", callback =>
            {
                string oldName = animationGroup.name;
                string fileAddress = $"{SettingsLoader.GetResourceFileAddress()}/AnimationSystem/Core/Set/";
                animationGroup.name = callback.newValue;
                AssetDatabase.RenameAsset(fileAddress + oldName + ".asset", animationGroup.name);
            });

            var requirements = RequirementElements.CreateRequirementCollection(animationGroup.GetRequirementCollection());
            var animationSet = CoreAnimationGroupEditor.CreateAnimationGroup(animationGroup.GetAnimationSet(), (CoreAnimationGroup)animationGroup);

            element.Add(name);
            element.Add(requirements);
            element.Add(animationSet);
            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }
    }
}
#endif
#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using UnityEngine;
using UnityEngine.UIElements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor.Dynamic
{
    public class DynamicAnimationGroupEditor
    {
        public static VisualElement CreateAnimationGroup(
            IDynamicAnimationSet animationGroup
            , EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedStartAnimation
            , EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedMiddleAnimation
            , EventCallback<ChangeEvent<UnityEngine.Object>> onValueChangedEndAnimation)
        {
            VisualElement element = new VisualElement();

            var animationStartElement = ObjectElements.CreateObjectField(animationGroup.GetClip(ANIMATION_CLIP_TYPE.START), new AnimationClip().GetType(), "",
                onValueChangedStartAnimation);
            var animationMiddleElement = ObjectElements.CreateObjectField(animationGroup.GetClip(ANIMATION_CLIP_TYPE.MIDDLE), new AnimationClip().GetType(), "",
                onValueChangedMiddleAnimation);
            var animationEndElement = ObjectElements.CreateObjectField(animationGroup.GetClip(ANIMATION_CLIP_TYPE.END), new AnimationClip().GetType(), "",
                onValueChangedEndAnimation);

            VisualElement animations = new VisualElement();
            animations.Add(animationStartElement);
            animations.Add(animationMiddleElement);
            animations.Add(animationEndElement);
            animations.AddToClassList("ds-node__custom-data-container-horizontal");

            element.Add(animations);

            element.AddToClassList("ds-node__custom-data-container");

            return element;
        }

    }
}
#endif
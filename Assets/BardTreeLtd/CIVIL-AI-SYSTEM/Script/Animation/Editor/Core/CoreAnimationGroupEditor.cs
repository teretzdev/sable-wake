#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Animation.Editor.Core
{
    public class CoreAnimationGroupEditor
    {
        public static VisualElement CreateAnimationGroup(ICoreAnimationSet animationSet, UnityEngine.Object updateEntity)
        {
            VisualElement element = new VisualElement();

            var title = TextElements.CreateTextElement("Animations");

            var idleAnimation = ObjectElements.CreateObjectField(animationSet.GetClip(ANIMATION_CLIP_TYPE.IDLE), new AnimationClip().GetType(), "Idle", callback => { animationSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.IDLE); ObjectManipulation.SaveScriptableObject(updateEntity); });
            var moveAnimation = ObjectElements.CreateObjectField(animationSet.GetClip(ANIMATION_CLIP_TYPE.MOVE), new AnimationClip().GetType(), "Move", callback => { animationSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.MOVE); ObjectManipulation.SaveScriptableObject(updateEntity); });
            var rotateAnimation = ObjectElements.CreateObjectField(animationSet.GetClip(ANIMATION_CLIP_TYPE.ROTATE), new AnimationClip().GetType(), "Rotate", callback => { animationSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.ROTATE); ObjectManipulation.SaveScriptableObject(updateEntity); });

            var runAnimation = ObjectElements.CreateObjectField(animationSet.GetClip(ANIMATION_CLIP_TYPE.RUN), typeof(AnimationClip), "Run", callback => { animationSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.RUN); ObjectManipulation.SaveScriptableObject(updateEntity); });

            element.Add(title);
            element.Add(idleAnimation);
            element.Add(moveAnimation);
            element.Add(rotateAnimation);
            element.Add(runAnimation);

            return element;
        }
    }
}
#endif
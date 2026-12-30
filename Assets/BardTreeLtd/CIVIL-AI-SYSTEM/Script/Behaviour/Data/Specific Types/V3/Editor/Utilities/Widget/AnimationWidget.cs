#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public static class AnimationWidget
    {
        public static ListView Create(IDynamicAnimationGroup animationGroup, Node node = null, UIToolkitFlowchartGraph graphView = null)
        {

            Func<VisualElement> makeItem = () =>
            {
                IDynamicAnimationSet newSet = new DynamicAnimationSet();
                AnimationClip clip = new AnimationClip();

                newSet.SetClip(clip, ANIMATION_CLIP_TYPE.START);

                // Same row layout the order widget needs, and for the same reason: it came
                // from DSOrderWidgetStyles.uss, which selected on element name.
                var box = new VisualElement();
                box.name = "entry";
                box.style.flexDirection = FlexDirection.Row;
                box.style.alignItems = Align.Center;
                box.style.justifyContent = Justify.SpaceBetween;
                box.style.overflow = Overflow.Hidden;

                var rankLabel = new Label();
                rankLabel.name = "rankLabel";
                rankLabel.style.minWidth = 20;
                rankLabel.style.maxWidth = 20;
                rankLabel.style.flexShrink = 0;

                var start = EditorSystem.Utilities.Elements.ObjectElements.CreateObjectField(newSet.GetClip(ANIMATION_CLIP_TYPE.START), new AnimationClip().GetType(), "",
                    callback => { newSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.START); }
                );
                start.name = "start";
                start.AsCompactDataContainer();

                var middle = EditorSystem.Utilities.Elements.ObjectElements.CreateObjectField(newSet.GetClip(ANIMATION_CLIP_TYPE.MIDDLE), new AnimationClip().GetType(), "",
                    callback => { newSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.MIDDLE); }
                );
                middle.name = "middle";
                middle.AsCompactDataContainer();

                var end = EditorSystem.Utilities.Elements.ObjectElements.CreateObjectField(newSet.GetClip(ANIMATION_CLIP_TYPE.END), new AnimationClip().GetType(), "",
                    callback => { newSet.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.END); }
                );
                end.name = "end";
                end.AsCompactDataContainer();

                var lengthLabel = new Label();
                lengthLabel.name = "lengthLabel";
                lengthLabel.text = "0.00s";


                box.Add(rankLabel);
                box.Add(start);
                box.Add(middle);
                box.Add(end);
                box.Add(lengthLabel);
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                (e.ElementAt(0) as Label).text = i.ToString();

                IDynamicAnimationSet set = animationGroup.GetAnimationSet(i);

                ObjectField start = ((ObjectField)e.ElementAt(1));
                ObjectField middle = ((ObjectField)e.ElementAt(2));
                ObjectField end = ((ObjectField)e.ElementAt(3));

                start.SetValueWithoutNotify(set.GetClip(ANIMATION_CLIP_TYPE.START));
                start.RegisterValueChangedCallback<UnityEngine.Object>(callback => { set.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.START); });
                middle.SetValueWithoutNotify(set.GetClip(ANIMATION_CLIP_TYPE.MIDDLE));
                middle.RegisterValueChangedCallback<UnityEngine.Object>(callback => { set.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.MIDDLE); });
                end.SetValueWithoutNotify(set.GetClip(ANIMATION_CLIP_TYPE.END));
                end.RegisterValueChangedCallback<UnityEngine.Object>(callback => { set.SetClip((AnimationClip)callback.newValue, ANIMATION_CLIP_TYPE.END); });

                float playLength = set.GetClip(ANIMATION_CLIP_TYPE.START) != null ? set.GetClip(ANIMATION_CLIP_TYPE.START).length : 0;
                playLength += set.GetClip(ANIMATION_CLIP_TYPE.MIDDLE) != null ? set.GetClip(ANIMATION_CLIP_TYPE.MIDDLE).length : 0;
                playLength += set.GetClip(ANIMATION_CLIP_TYPE.END) != null ? set.GetClip(ANIMATION_CLIP_TYPE.END).length : 0;

                (e.ElementAt(4) as Label).text = playLength.ToString("0.00") + "s";
            };

            var table = new ListView()
            { 
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = animationGroup.GetAnimationSet(),
                selectionType = SelectionType.Single,
                makeItem = makeItem,
                bindItem = bindItem,
                fixedItemHeight = 20,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {
                foreach (var entry in items)
                {
                    animationGroup.RemoveAnimationSet(entry);
                }
            };

            table.itemsAdded += (items) => {
                IDynamicAnimationSet newSet = new DynamicAnimationSet();
                animationGroup.AddAnimationSet(newSet);
            };

            table.RegisterCallback<MouseEnterEvent>(e =>
            {
                node?.SetStatic();
                graphView?.RemoveDraggableSelector();
            });
            table.RegisterCallback<MouseLeaveEvent>(e =>
            {
                node?.SetMovable();
                graphView?.AddDraggableSelector();
            });

            return table;
        }
    }
}
#endif
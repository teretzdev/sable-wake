#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // The node graph's EndpointBehaviourGroup writes straight into its data; this goes through the session for undo.
    internal sealed class EndpointBehaviourField : VisualElement
    {
        static readonly List<string> LengthChoices = new List<string> { "Free (clip lengths)", "Exact length", "Length range" };

        readonly Func<EndpointBehaviour> get;
        readonly Action<string, Action<EndpointBehaviour>> edit;

        readonly Foldout foldout;
        readonly DropdownField lengthMode;
        readonly FloatField exactLength;
        readonly FloatField minLength;
        readonly FloatField maxLength;
        readonly EnumField clipOrder;
        readonly Toggle rigidSets;
        readonly Toggle holdLastPose;
        readonly TextField layer;
        readonly VisualElement sets;
        readonly List<ObjectField[]> setFields = new List<ObjectField[]>();

        public EndpointBehaviourField(string title, string tooltip, Func<EndpointBehaviour> get, Action<string, Action<EndpointBehaviour>> edit)
        {
            this.get = get;
            this.edit = edit;

            foldout = new Foldout { text = title, value = true, tooltip = tooltip };
            foldout.style.marginTop = 4;
            Add(foldout);

            lengthMode = new DropdownField("Length", LengthChoices, 0)
            {
                tooltip = "Free: as long as the clips. Exact or range: the middle clips repeat to fill the time.",
            };
            lengthMode.RegisterValueChangedCallback(_ => Edit("Change Action Length", SetLengthMode));
            foldout.Add(lengthMode);

            exactLength = SecondsField("Seconds", (behaviour, value) => behaviour.SetLengthAim(value));
            minLength = SecondsField("Shortest", (behaviour, value) => behaviour.SetLengthAim(value, Mathf.Max(value, Aim(behaviour, 1))));
            maxLength = SecondsField("Longest", (behaviour, value) => behaviour.SetLengthAim(Mathf.Min(value, Aim(behaviour, 0)), value));

            clipOrder = new EnumField("Clip order", CLIP_SELECTION_MODE.ORDER) { tooltip = "Order: the first clip set. Random: a set picked each time." };
            clipOrder.RegisterValueChangedCallback(evt => Edit("Change Clip Order", behaviour => behaviour.dynamicAnimationGroup.clipSelectionMode = (CLIP_SELECTION_MODE)evt.newValue));
            foldout.Add(clipOrder);

            rigidSets = new Toggle("Rigid sets") { tooltip = "Keep a set's start, middle and end together rather than mixing clips across sets." };
            rigidSets.RegisterValueChangedCallback(evt => Edit("Change Rigid Sets", behaviour => behaviour.dynamicAnimationGroup.rigidSets = evt.newValue));
            foldout.Add(rigidSets);

            holdLastPose = new Toggle("Hold last pose") { tooltip = "Leave the last clip's pose showing, for something that ends where the agent stays, such as sitting down." };
            holdLastPose.RegisterValueChangedCallback(evt => Edit("Change Hold Last Pose", behaviour => behaviour.holdLastPose = evt.newValue));
            foldout.Add(holdLastPose);

            layer = new TextField("Layer") { isDelayed = true, tooltip = "Layer from the animation profile these clips play on. Empty takes the profile's first layer." };
            layer.RegisterValueChangedCallback(evt => Edit("Change Animation Layer", behaviour => behaviour.dynamicAnimationGroup.layer = evt.newValue ?? ""));
            foldout.Add(layer);

            sets = new VisualElement();
            foldout.Add(sets);

            var addSet = new Button(() => Edit("Add Clip Set", behaviour => behaviour.dynamicAnimationGroup.AddAnimationSet(new DynamicAnimationSet())))
            {
                text = "Add clip set",
                tooltip = "Another start, middle and end, for variety.",
            };
            addSet.style.marginTop = 2;
            foldout.Add(addSet);
        }

        public void Refresh()
        {
            var behaviour = get();
            style.display = behaviour != null ? DisplayStyle.Flex : DisplayStyle.None;

            if (behaviour == null)
                return;

            var group = behaviour.dynamicAnimationGroup ??= new DynamicAnimationGroup();
            var aim = behaviour.GetLengthAim();
            var mode = aim?.Length ?? 0;

            lengthMode.SetValueWithoutNotify(LengthChoices[Mathf.Clamp(mode, 0, 2)]);
            Show(exactLength, mode == 1);
            Show(minLength, mode == 2);
            Show(maxLength, mode == 2);

            if (mode == 1)
                exactLength.SetValueWithoutNotify(aim[0]);

            if (mode == 2)
            {
                minLength.SetValueWithoutNotify(aim[0]);
                maxLength.SetValueWithoutNotify(aim[1]);
            }

            clipOrder.SetValueWithoutNotify(group.clipSelectionMode);
            rigidSets.SetValueWithoutNotify(group.rigidSets);
            holdLastPose.SetValueWithoutNotify(behaviour.holdLastPose);
            layer.SetValueWithoutNotify(group.layer ?? "");

            RefreshSets(group.collections ?? Array.Empty<DynamicAnimationSet>());
        }

        void RefreshSets(DynamicAnimationSet[] collections)
        {
            if (setFields.Count != collections.Length)
                BuildSets(collections.Length);

            for (int i = 0; i < collections.Length; i++)
            {
                var set = collections[i];
                setFields[i][0].SetValueWithoutNotify(set?.start);
                setFields[i][1].SetValueWithoutNotify(set?.middle);
                setFields[i][2].SetValueWithoutNotify(set?.end);
            }
        }

        void BuildSets(int count)
        {
            sets.Clear();
            setFields.Clear();

            for (int i = 0; i < count; i++)
            {
                var index = i;
                var box = SidebarElements.Details();
                box.style.marginTop = 4;

                var header = SidebarElements.Row();
                var title = new Label($"Clip set {i + 1}");
                title.style.flexGrow = 1;
                title.style.unityFontStyleAndWeight = FontStyle.Bold;
                header.Add(title);

                var remove = new Button(() => Edit("Remove Clip Set", behaviour => behaviour.dynamicAnimationGroup.RemoveAnimationSet(index))) { text = "−", tooltip = "Remove this clip set" };
                remove.style.minWidth = 22;
                header.Add(remove);
                box.Add(header);

                var fields = new[]
                {
                    ClipField("Start", index, ANIMATION_CLIP_TYPE.START),
                    ClipField("Middle", index, ANIMATION_CLIP_TYPE.MIDDLE),
                    ClipField("End", index, ANIMATION_CLIP_TYPE.END),
                };

                foreach (var field in fields)
                    box.Add(field);

                setFields.Add(fields);
                sets.Add(box);
            }

            SidebarElements.FitFieldsToWidth(sets);
        }

        ObjectField ClipField(string label, int index, ANIMATION_CLIP_TYPE part)
        {
            var field = new ObjectField(label) { objectType = typeof(AnimationClip), allowSceneObjects = false };
            field.RegisterValueChangedCallback(evt => Edit("Change Action Clip", behaviour => behaviour.dynamicAnimationGroup.UpdateAnimationSet(index, evt.newValue as AnimationClip, part)));
            return field;
        }

        FloatField SecondsField(string label, Action<EndpointBehaviour, float> apply)
        {
            var field = new FloatField(label) { isDelayed = true };
            field.RegisterValueChangedCallback(evt => Edit("Change Action Length", behaviour => apply(behaviour, Mathf.Max(0f, evt.newValue))));
            foldout.Add(field);
            return field;
        }

        void SetLengthMode(EndpointBehaviour behaviour)
        {
            var aim = behaviour.GetLengthAim();
            var clipLength = EndpointCopy.PreviewClips(behaviour, 0).Sum(entry => entry.clip.length);
            var seconds = aim != null && aim.Length > 0 ? aim[0] : Mathf.Max(1f, Mathf.Round(clipLength));

            switch (lengthMode.index)
            {
                case 1:
                    behaviour.SetLengthAim(seconds);
                    behaviour.lengthEnforcementMode = LENGTH_ENFORCEMENT_MODE.POINT;
                    break;
                case 2:
                    behaviour.SetLengthAim(seconds, aim != null && aim.Length > 1 ? aim[1] : seconds * 2f);
                    behaviour.lengthEnforcementMode = LENGTH_ENFORCEMENT_MODE.RANGE;
                    break;
                default:
                    behaviour.ClearSetLengthAim();
                    behaviour.lengthEnforcementMode = LENGTH_ENFORCEMENT_MODE.FREE;
                    break;
            }
        }

        static float Aim(EndpointBehaviour behaviour, int index)
        {
            var aim = behaviour.GetLengthAim();

            return aim != null && index < aim.Length ? aim[index] : 0f;
        }

        void Edit(string undoName, Action<EndpointBehaviour> change)
        {
            edit(undoName, behaviour =>
            {
                behaviour.dynamicAnimationGroup ??= new DynamicAnimationGroup();
                change(behaviour);
            });
        }

        static void Show(VisualElement element, bool show)
        {
            element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
#endif

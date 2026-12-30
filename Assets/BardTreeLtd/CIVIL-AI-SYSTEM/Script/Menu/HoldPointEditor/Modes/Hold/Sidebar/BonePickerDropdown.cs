#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class BonePickerDropdown : AdvancedDropdown
    {
        static readonly HumanBodyBones[] CommonBones =
        {
            HumanBodyBones.RightHand,
            HumanBodyBones.LeftHand,
            HumanBodyBones.RightLowerArm,
            HumanBodyBones.LeftLowerArm,
            HumanBodyBones.Chest,
            HumanBodyBones.UpperChest,
            HumanBodyBones.Spine,
            HumanBodyBones.Hips,
            HumanBodyBones.Head,
            HumanBodyBones.RightUpperLeg,
            HumanBodyBones.LeftUpperLeg,
        };

        readonly GameObject agent;
        readonly Action<Transform> picked;
        readonly Dictionary<int, Transform> byId = new Dictionary<int, Transform>();
        int nextId = 1;

        public BonePickerDropdown(AdvancedDropdownState state, GameObject agent, Action<Transform> picked)
            : base(state)
        {
            this.agent = agent;
            this.picked = picked;
            minimumSize = new Vector2(280f, 380f);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            byId.Clear();
            nextId = 1;

            var root = new AdvancedDropdownItem("Hang the hold point from");

            if (agent == null)
                return root;

            var animator = agent.GetComponentInChildren<Animator>(true);
            var humanoid = new AdvancedDropdownItem("Humanoid bones");

            foreach (var bone in CommonBones.Concat(Enum.GetValues(typeof(HumanBodyBones)).Cast<HumanBodyBones>().Where(bone => bone != HumanBodyBones.LastBone).Except(CommonBones)))
            {
                var transform = FindHumanBone(animator, bone);

                if (transform != null)
                    humanoid.AddChild(Entry($"{ObjectNames.NicifyVariableName(bone.ToString())}  ({transform.name})", transform));
            }

            if (humanoid.children.Any())
                root.AddChild(humanoid);

            var hierarchy = new AdvancedDropdownItem("Hierarchy");
            AddHierarchy(hierarchy, agent.transform);
            root.AddChild(hierarchy);

            return root;
        }

        AdvancedDropdownItem Entry(string label, Transform transform)
        {
            var item = new AdvancedDropdownItem(label) { id = nextId++ };
            byId[item.id] = transform;
            return item;
        }

        // An AdvancedDropdown group cannot be picked, so a transform with children is also the first entry of its own group.
        void AddHierarchy(AdvancedDropdownItem parent, Transform transform)
        {
            if (transform.childCount == 0)
            {
                parent.AddChild(Entry(transform.name, transform));
                return;
            }

            var group = new AdvancedDropdownItem(transform.name);
            group.AddChild(Entry(transform.name, transform));

            foreach (Transform child in transform)
                AddHierarchy(group, child);

            parent.AddChild(group);
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (byId.TryGetValue(item.id, out var transform))
                picked(transform);
        }

        // Via the avatar mapping: Animator.GetBoneTransform fails on a prefab asset.
        public static Transform FindHumanBone(Animator animator, HumanBodyBones bone)
        {
            if (animator == null || animator.avatar == null || !animator.avatar.isHuman)
                return null;

            var humanName = HumanTrait.BoneName[(int)bone];
            var mapping = animator.avatar.humanDescription.human.FirstOrDefault(entry => entry.humanName == humanName);

            if (string.IsNullOrEmpty(mapping.boneName))
                return null;

            return animator.GetComponentsInChildren<Transform>(true).FirstOrDefault(transform => transform.name == mapping.boneName);
        }
    }
}
#endif

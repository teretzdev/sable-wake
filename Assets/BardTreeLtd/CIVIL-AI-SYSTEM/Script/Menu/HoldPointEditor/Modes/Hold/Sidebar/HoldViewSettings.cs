#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal enum HoldGizmoTarget
    {
        AgentPoint,
        ItemPoint
    }

    internal sealed class HoldViewSettings
    {
        const string TARGET_KEY = "Hold.GizmoTarget";

        static readonly List<string> TargetChoices = new List<string> { "Agent point", "Item point" };

        readonly RadioButtonGroup targetGroup;
        readonly Toggle showAgentPoints;
        readonly Toggle showItemPoints;

        public HoldViewSettings(Action changed)
        {
            Root = new VisualElement();
            Root.Add(SidebarElements.Header("Gizmo"));

            Target = (HoldGizmoTarget)Mathf.Clamp(HoldPointEditorSettings.GetInt(TARGET_KEY, 1), 0, 1);
            targetGroup = new RadioButtonGroup("Edit", TargetChoices)
            {
                value = (int)Target,
                tooltip = "Agent point: move the selected hold point on the bone. Item point: move the item around the selected item point, or the point within the item when it is not the one being held by.",
            };
            targetGroup.RegisterValueChangedCallback(evt =>
            {
                SetTarget((HoldGizmoTarget)evt.newValue);
                changed();
            });
            Root.Add(targetGroup);

            Gizmo = new GizmoSettings("Hold.", changed);
            Root.Add(Gizmo.Root);

            Root.Add(SidebarElements.Header("Display"));

            showAgentPoints = SidebarElements.SettingToggle("Agent points", "Hold.ShowAgentPoints", changed);
            Root.Add(showAgentPoints);

            showItemPoints = SidebarElements.SettingToggle("Item points", "Hold.ShowItemPoints", changed);
            Root.Add(showItemPoints);
        }

        public VisualElement Root { get; }

        public GizmoSettings Gizmo { get; }

        public HoldGizmoTarget Target { get; private set; }

        public bool ShowAgentPoints => showAgentPoints.value;

        public bool ShowItemPoints => showItemPoints.value;

        public void SetTarget(HoldGizmoTarget target)
        {
            Target = target;
            targetGroup.SetValueWithoutNotify((int)target);
            HoldPointEditorSettings.SetString(TARGET_KEY, ((int)target).ToString());
        }
    }
}
#endif

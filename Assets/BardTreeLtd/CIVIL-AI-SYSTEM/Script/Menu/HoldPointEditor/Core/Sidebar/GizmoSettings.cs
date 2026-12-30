#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal enum GizmoTool
    {
        None,
        Move,
        Rotate
    }

    internal enum GizmoSpace
    {
        Local,
        Global
    }

    internal sealed class GizmoSettings
    {
        static readonly List<string> ToolChoices = new List<string> { "None", "Move", "Rotate" };
        static readonly List<string> SpaceChoices = new List<string> { "Local", "Global" };

        readonly Action changed;
        readonly string toolKey;
        readonly string spaceKey;
        readonly RadioButtonGroup spaceGroup;

        // Keys are the mode's prefix plus "Gizmo" and "GizmoSpace", as Hold mode first saved them.
        public GizmoSettings(string keyPrefix, Action changed)
        {
            this.changed = changed;
            toolKey = keyPrefix + "Gizmo";
            spaceKey = keyPrefix + "GizmoSpace";

            Root = new VisualElement();

            Tool = (GizmoTool)Mathf.Clamp(HoldPointEditorSettings.GetInt(toolKey, 1), 0, 2);
            var toolGroup = new RadioButtonGroup("Tool", ToolChoices) { value = (int)Tool };
            toolGroup.RegisterValueChangedCallback(evt =>
            {
                Tool = (GizmoTool)evt.newValue;
                HoldPointEditorSettings.SetString(toolKey, evt.newValue.ToString());
                changed();
            });
            Root.Add(toolGroup);

            Space = (GizmoSpace)Mathf.Clamp(HoldPointEditorSettings.GetInt(spaceKey, 0), 0, 1);
            spaceGroup = new RadioButtonGroup("Space", SpaceChoices)
            {
                value = (int)Space,
                tooltip = "Local: the gizmo follows the point's own axes. Global: it lines up with the world axes. X toggles it in the viewport.",
            };
            spaceGroup.RegisterValueChangedCallback(evt => SetSpace((GizmoSpace)evt.newValue));
            Root.Add(spaceGroup);
        }

        public VisualElement Root { get; }

        public GizmoTool Tool { get; private set; }

        public GizmoSpace Space { get; private set; }

        public Quaternion Orient(Quaternion local)
        {
            return Space == GizmoSpace.Global ? Quaternion.identity : local;
        }

        public void HandleShortcuts(PreviewGizmos gizmos)
        {
            var current = Event.current;

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.X && !current.control && !current.alt && !current.shift && !current.command
                && !gizmos.IsDragging)
            {
                SetSpace(Space == GizmoSpace.Local ? GizmoSpace.Global : GizmoSpace.Local);
                current.Use();
            }
        }

        void SetSpace(GizmoSpace space)
        {
            Space = space;
            spaceGroup.SetValueWithoutNotify((int)space);
            HoldPointEditorSettings.SetString(spaceKey, ((int)space).ToString());
            changed();
        }
    }
}
#endif

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    internal sealed class ActionViewSettings
    {
        const string PLAY_KEY = "Actions.Play";

        static readonly List<string> PlayChoices = new List<string>
        {
            "Action, standing at its point",
            "Action, in the selected seat",
            "Mount, action, dismount",
            "Mount",
            "Dismount",
        };

        readonly DropdownField playField;
        readonly DropdownField setField;
        readonly HelpBox help;

        public ActionViewSettings(Action changed)
        {
            Root = new VisualElement();
            Root.Add(SidebarElements.Header("Preview"));

            Play = (ActionPreviewPlay)Mathf.Clamp(HoldPointEditorSettings.GetInt(PLAY_KEY, 0), 0, PlayChoices.Count - 1);
            playField = new DropdownField("Play", PlayChoices, (int)Play) { tooltip = "What the timeline plays, with the selected action point and seat." };
            playField.RegisterValueChangedCallback(_ =>
            {
                Play = (ActionPreviewPlay)playField.index;
                HoldPointEditorSettings.SetString(PLAY_KEY, playField.index.ToString());
                changed();
            });
            Root.Add(playField);

            setField = new DropdownField("Clip set") { tooltip = "Which of the action's clip sets to play." };
            setField.RegisterValueChangedCallback(_ =>
            {
                SetIndex = Mathf.Max(0, setField.index);
                changed();
            });
            Root.Add(setField);

            help = SidebarElements.Help();
            Root.Add(help);

            Root.Add(SidebarElements.Header("Gizmo"));
            Gizmo = new GizmoSettings("Actions.", changed);
            Root.Add(Gizmo.Root);
        }

        public VisualElement Root { get; }

        public GizmoSettings Gizmo { get; }

        public ActionPreviewPlay Play { get; private set; }

        public int SetIndex { get; private set; }

        public void Refresh(ActionDraftState state)
        {
            var sets = EndpointCopy.SetCount(state.SelectedActionPoint?.behaviour);
            SetIndex = Mathf.Clamp(SetIndex, 0, Mathf.Max(0, sets - 1));

            var choices = Enumerable.Range(1, Mathf.Max(1, sets)).Select(number => sets == 0 ? "None" : $"Set {number}").ToList();
            setField.choices = choices;
            setField.SetValueWithoutNotify(choices[SetIndex]);
            setField.style.display = sets > 1 ? DisplayStyle.Flex : DisplayStyle.None;

            SidebarElements.ShowHelp(help, Play != ActionPreviewPlay.Standing && state.SelectedSeat == null
                ? "Select a seat to preview mounting. Until then the action plays standing."
                : null);
        }
    }
}
#endif

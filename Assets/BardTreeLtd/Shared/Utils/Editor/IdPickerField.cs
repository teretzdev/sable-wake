#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Utils.Editor
{
    // A dropdown of known ids that keeps an unknown stored id visible and can switch to typed entry.
    public sealed class IdPickerField : VisualElement
    {
        readonly DropdownField dropdown;
        readonly TextField entry;
        readonly IdPickerSettings settings;
        readonly Action<string> onChanged;
        readonly List<IdPickerOption> known = new List<IdPickerOption>();
        IdPickerChoices choices;
        string value;

        public IdPickerField(string label, string value, IReadOnlyList<IdPickerOption> known, Action<string> onChanged, IdPickerSettings settings = null)
        {
            this.value = value ?? string.Empty;
            this.onChanged = onChanged;
            this.settings = settings ?? new IdPickerSettings();

            if (known != null)
                this.known.AddRange(known);

            dropdown = new DropdownField { label = label };
            dropdown.RegisterValueChangedCallback(_ => OnPicked(dropdown.index));
            Add(dropdown);

            entry = new TextField { label = label };
            entry.style.display = DisplayStyle.None;
            entry.RegisterCallback<KeyDownEvent>(OnEntryKeyDown, TrickleDown.TrickleDown);
            entry.RegisterCallback<FocusOutEvent>(_ => CommitEntry());
            Add(entry);

            Refresh();
        }

        public string Value => value;

        public void SetValueWithoutNotify(string newValue)
        {
            value = newValue ?? string.Empty;
            Refresh();
        }

        public void SetKnown(IReadOnlyList<IdPickerOption> options)
        {
            known.Clear();
            if (options != null)
                known.AddRange(options);

            Refresh();
        }

        void Refresh()
        {
            choices = IdPickerOptions.Build(known, value, settings);
            dropdown.choices = new List<string>(choices.Labels);

            if (choices.Selected >= 0)
                dropdown.SetValueWithoutNotify(choices.Labels[choices.Selected]);
            else
                dropdown.SetValueWithoutNotify(string.Empty);
        }

        void OnPicked(int index)
        {
            if (index < 0 || index >= choices.Ids.Count)
                return;

            if (choices.IsNew(index))
            {
                BeginEntry();
                return;
            }

            Change(choices.Ids[index]);
        }

        void BeginEntry()
        {
            dropdown.style.display = DisplayStyle.None;
            entry.style.display = DisplayStyle.Flex;
            entry.SetValueWithoutNotify(string.Empty);
            entry.schedule.Execute(() => entry.Focus());
        }

        void OnEntryKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == UnityEngine.KeyCode.Return || evt.keyCode == UnityEngine.KeyCode.KeypadEnter)
            {
                CommitEntry();
                evt.StopPropagation();
            }
            else if (evt.keyCode == UnityEngine.KeyCode.Escape)
            {
                EndEntry();
                evt.StopPropagation();
            }
        }

        void CommitEntry()
        {
            if (entry.style.display == DisplayStyle.None)
                return;

            var typed = (entry.value ?? string.Empty).Trim();
            EndEntry();

            if (typed.Length == 0)
                return;

            if (!IsKnown(typed))
                known.Add(new IdPickerOption(typed));

            Change(typed);
        }

        void EndEntry()
        {
            entry.style.display = DisplayStyle.None;
            dropdown.style.display = DisplayStyle.Flex;
            Refresh();
        }

        void Change(string id)
        {
            value = id ?? string.Empty;
            Refresh();
            onChanged?.Invoke(value);
        }

        bool IsKnown(string id)
        {
            for (var i = 0; i < known.Count; i++)
            {
                if (settings.Matches(known[i].Id, id))
                    return true;
            }

            return false;
        }
    }
}
#endif

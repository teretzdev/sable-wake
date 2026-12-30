#if UNITY_EDITOR
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class IdPickerOptions
    {
        public static IdPickerChoices Build(IReadOnlyList<IdPickerOption> known, string storedId, IdPickerSettings settings)
        {
            settings ??= new IdPickerSettings();
            var labels = new List<string>();
            var ids = new List<string>();
            var selected = -1;

            if (settings.Leading is { } leading)
            {
                labels.Add(leading.Label);
                ids.Add(leading.Id);
            }

            var stored = storedId ?? string.Empty;
            var storedIsBlank = stored.Trim().Length == 0;

            if (storedIsBlank && ids.Count > 0)
                selected = 0;

            for (var i = 0; known != null && i < known.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(known[i].Id))
                    continue;

                if (!storedIsBlank && selected < 0 && settings.Matches(known[i].Id, stored))
                    selected = ids.Count;

                labels.Add(known[i].Label);
                ids.Add(known[i].Id);
            }

            if (!storedIsBlank && selected < 0)
            {
                selected = ids.Count;
                labels.Add(settings.DescribeMissing(stored));
                ids.Add(stored);
            }

            var newIndex = -1;
            if (!string.IsNullOrEmpty(settings.NewLabel))
            {
                newIndex = ids.Count;
                labels.Add(settings.NewLabel);
                ids.Add(null);
            }

            return new IdPickerChoices(labels.ToArray(), ids.ToArray(), selected, newIndex);
        }
    }
}
#endif

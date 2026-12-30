#if UNITY_EDITOR
using System;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public sealed class IdPickerSettings
    {
        public const string DefaultNewLabel = "New...";

        public Func<string, string, bool> Matches { get; set; } = (left, right) => string.Equals(left, right, StringComparison.Ordinal);

        // Offered first and chosen for a blank value, e.g. "Any role".
        public IdPickerOption? Leading { get; set; }

        public Func<string, string> DescribeMissing { get; set; } = id => $"Missing ({id})";

        // Null hides free-text entry.
        public string NewLabel { get; set; }
    }
}
#endif

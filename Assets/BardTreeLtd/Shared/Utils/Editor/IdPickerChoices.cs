#if UNITY_EDITOR
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public sealed class IdPickerChoices
    {
        public IdPickerChoices(string[] labels, string[] ids, int selected, int newIndex)
        {
            Labels = labels;
            Ids = ids;
            Selected = selected;
            NewIndex = newIndex;
        }

        public IReadOnlyList<string> Labels { get; }

        // Null at NewIndex, which stands for typed entry rather than an id.
        public IReadOnlyList<string> Ids { get; }

        public int Selected { get; }
        public int NewIndex { get; }

        public bool IsNew(int index) => index >= 0 && index == NewIndex;
    }
}
#endif

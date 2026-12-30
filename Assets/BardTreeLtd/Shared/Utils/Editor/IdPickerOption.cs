#if UNITY_EDITOR
namespace BardTreeLtd.Shared.Utils.Editor
{
    public readonly struct IdPickerOption
    {
        readonly string label;

        public IdPickerOption(string id, string label = null)
        {
            Id = id ?? string.Empty;
            this.label = label;
        }

        public string Id { get; }
        public string Label => string.IsNullOrEmpty(label) ? Id : label;
    }
}
#endif

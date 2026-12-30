using BardTreeLtd.Shared.Utils.Base;

namespace BardTreeLtd.Shared.Module
{
    public interface IItemCatalog
    {
        IStringIntCollection ItemNameCollection { get; }
        IStringIntCollection ItemTypeCollection { get; }
        IStringIntCollection ItemSizeCollection { get; }
    }
}

using System.Collections.Generic;

namespace BardTreeLtd.Shared.Utils.Base
{
    public interface IStringIntCollection
    {
        void Set(Dictionary<string, int> values);

        int? GetId(string actionName);

        string GetById(int id);

        string[] GetKeys();

    }
}

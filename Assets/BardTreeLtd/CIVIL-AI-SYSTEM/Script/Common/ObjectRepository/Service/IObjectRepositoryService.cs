using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.ObjectRepository
{
    public interface IObjectRepositoryService<T>
    {
        T Get(System.Guid id);

        List<T> Get();

        bool Add(System.Guid id, T obj);

        bool Remove(System.Guid id);

        bool Destroy(System.Guid id);

        bool Destroy();
    }
}
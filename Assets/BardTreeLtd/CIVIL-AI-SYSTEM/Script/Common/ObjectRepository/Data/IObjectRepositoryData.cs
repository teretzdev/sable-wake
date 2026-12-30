using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.ObjectRepository
{
    public interface IObjectRepositoryData<T>
    {
        T Get(System.Guid id);

        List<T> Get();

        bool Add(System.Guid id, T obj);

        bool Remove(System.Guid id);

        bool Destroy(System.Guid id);

        bool Destroy();
    }
}
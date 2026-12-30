using System;
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.ObjectRepository
{
    public class ObjectRepositoryService<T> : IObjectRepositoryService<T> where T : class
    {
        readonly IObjectRepositoryData<T> data;

        public ObjectRepositoryService(
            IObjectRepositoryData<T> data
        )
        {
            this.data = data;
        }

        public bool Add(Guid id, T obj)
        {
            return data.Add(id, obj);
        }

        public bool Destroy(Guid id)
        {
            return data.Destroy(id);
        }

        public T Get(Guid id)
        {
            return data.Get(id);
        }

        public bool Remove(Guid id)
        {
            return data.Remove(id);
        }

        public bool Destroy() 
        {
            return data.Destroy();
        }

        public List<T> Get()
        {
            return data.Get();
        }
    }
}
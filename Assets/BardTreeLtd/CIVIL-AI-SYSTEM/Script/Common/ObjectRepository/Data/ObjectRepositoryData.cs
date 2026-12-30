using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.ObjectRepository
{
    public class ObjectRepositoryData<T> : IObjectRepositoryData<T> where T : class
    {
        readonly Dictionary<string, T> items;

        public ObjectRepositoryData(Dictionary<string, T> items)
        {
            if(items != null)
            {
                this.items = items;
                return;
            }

            this.items = new();
        }

        public bool Add(Guid id, T obj)
        {
            string idAsString = id.ToString();

            if (items.ContainsKey(idAsString))
            {
                return false;
            }

            items.Add(idAsString, obj);

            return true;
        }

        public bool Destroy(Guid id)
        {
            string idAsString = id.ToString();

            if (!items.ContainsKey(idAsString))
            {
                return false;
            }

            T item = items[idAsString];
            GameObject handleDelete = item as GameObject;
            UnityEngine.GameObject.Destroy(handleDelete);
            items.Remove(idAsString);
            return true;
        }

        public bool Destroy()
        {
            foreach(var id in items.Keys)
            {
                UnityEngine.Object.Destroy(items[id] as GameObject);
                items.Remove(id);
            }

            return true;
        }

        public T Get(Guid id)
        {
            string idAsString = id.ToString();

            if (!items.ContainsKey(idAsString))
            {
                return default;
            }

            return items[idAsString];
        }

        public List<T> Get()
        {
            List<T> list = new List<T>();

            foreach (var item in items)
            {
                list.Add(item.Value);
            }

            return list;
        }

        public bool Remove(Guid id)
        {
            return items.Remove(id.ToString());
        }
    }
}
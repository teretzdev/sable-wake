using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.Common.Spawn.Serializer;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    [Serializable]
    public class CharacterPoolDataCollection
    {
        [SerializeField] ICharacterPoolSerialized[] collection;

        public int Count { get { return collection.Length; } }

        public CharacterPoolDataCollection()
        {
            collection = new ICharacterPoolSerialized[0];
        }

        public CharacterPoolDataCollection(ICharacterPoolData[] entries)
        {
            List<ICharacterPoolSerialized> list = new();

            foreach (var item in entries)
            {
                list.Add(new ICharacterPoolSerialized(item));
            }

            collection = list.ToArray();
        }

        public ICharacterPoolData[] GetAll()
        {
            List<ICharacterPoolData> list = new();

            foreach (var item in collection)
            {
                if(item?.Value()?.GetAll()?.Length > 0)
                    list.Add(item.Value());
            }

            return list.ToArray();
        }

        public ICharacterPoolData Get(PositiveNumberAndZero index)
        {
            CheckWithinValidRange(index);
            return collection[index.ValueOf()].Value();
        }

        public void Set(PositiveNumberAndZero index, ICharacterPoolData item)
        {
            CheckWithinValidRange(index);
            collection[index.ValueOf()] = new(item);
        }

        public void Add(ICharacterPoolData item)
        {
            var entry = new ICharacterPoolSerialized(item);
            List<ICharacterPoolSerialized> updateArray = new(collection) { entry };
            collection = updateArray.ToArray();
        }

        public bool Remove(ICharacterPoolData item)
        {
            List<ICharacterPoolSerialized> updateArray = new(collection);

            // Matched on the wrapped pool rather than on a freshly built wrapper.
            // ICharacterPoolSerialized does not override Equals, so removing by wrapper
            // compared references against a brand new object and never matched anything.
            // ReferenceEquals is deliberate: the caller wants that exact pool gone, whether or
            // not Unity considers the asset destroyed.
            var index = updateArray.FindIndex(
                candidate => candidate != null && ReferenceEquals(candidate.Value(), item));

            if (index < 0)
                return false;

            updateArray.RemoveAt(index);
            collection = updateArray.ToArray();
            return true;
        }

        public bool RemoveAt(PositiveNumberAndZero entry)
        {
            List<ICharacterPoolSerialized> updateArray = new(collection);
            updateArray.RemoveAt(entry.ValueOf());
            collection = updateArray.ToArray();
            return true;
        }

        private void CheckWithinValidRange(PositiveNumberAndZero index)
        {
            // <= not <: an index equal to Length is one past the end, and let it through the
            // guard only to fail with IndexOutOfRangeException on the array access below.
            if (collection == null || collection.Length <= index.ValueOf())
                throw new ArgumentOutOfRangeException($"index {index} is out of range for CharacterPoolDataCollection");
        }
    }
}
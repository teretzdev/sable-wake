using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn.Serializer
{
    [Serializable]
    public class ICharacterPoolSerialized
    {
        [SerializeReference]CharacterPoolData scriptableObjectPassing;

        public ICharacterPoolSerialized(ICharacterPoolData candidate)
        {
            scriptableObjectPassing = (CharacterPoolData)candidate;
        }

        public ICharacterPoolData Value()
        {
            return scriptableObjectPassing;
        }

    }
}
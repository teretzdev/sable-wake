using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public interface ISpawnService
    {
        ISpawnStrategy GetDefault();
        int GetDefaultId();
        ICharacterSpawner GetCharacterSpawner();
        ISpawnStrategy Find(SpawnStrategyType type);
    }
}
using System.Collections.Generic;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    public class SpawnService : ISpawnService
    {
        Dictionary<SpawnStrategyType, ISpawnStrategy> strategies;
        readonly SpawnStrategyType defaultType;
        readonly ICharacterSpawner characterSpawner;

        public SpawnService(Dictionary<SpawnStrategyType, ISpawnStrategy> strategies, SpawnStrategyType defaultType, ICharacterSpawner characterSpawner)
        {
            this.strategies = strategies;
            this.defaultType = defaultType;
            this.characterSpawner = characterSpawner;
        }

        public ISpawnStrategy GetDefault()
        {
            return strategies[defaultType];
        }

        public int GetDefaultId()
        {
            return (int)defaultType;
        }

        public ICharacterSpawner GetCharacterSpawner()
        {
            return characterSpawner;
        }

        public ISpawnStrategy Find(SpawnStrategyType type)
        {
            return strategies[type];
        }
    }
}
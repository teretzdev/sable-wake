using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Population
{
    public interface IPopulationRegionService : IMonoBehaviour
    {
        void Setup(IRegionService regionService, IPopulationRegionData populationRegionData);

        bool Populate(int? characterPoolId = null, int? spawnStratgyId = null);
        IPopulationRegionData GetPopulationRegionData();

        IRegionService GetRegionService();

        System.Guid GetId(); // TODO: Create Interface for EntityObject

    }
}

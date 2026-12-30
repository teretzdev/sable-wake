using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourData : IBehaviourData
    {
        IBuildingService buildingService;
        IBehaviourTreeData behaviourTreeData;

        public BehaviourData(
            IBuildingService buildingService,
            IBehaviourTreeData nodes
        )
        {
            this.buildingService = buildingService;
            this.behaviourTreeData = nodes;
        }

        public INodeJoin GetBehaviour()
        {
            throw new System.NotImplementedException();
        }

        public IBehaviourTreeData GetBehaviourTreeData()
        {
            return behaviourTreeData;
        }

        public IBuildingService GetBuildingService()
        {
            return buildingService;
        }
    }
}

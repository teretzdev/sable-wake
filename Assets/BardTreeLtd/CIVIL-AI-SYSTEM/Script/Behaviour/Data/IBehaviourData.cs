using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourData
    {
        INodeJoin GetBehaviour();

        IBuildingService GetBuildingService();

        IBehaviourTreeData GetBehaviourTreeData();
    }
}
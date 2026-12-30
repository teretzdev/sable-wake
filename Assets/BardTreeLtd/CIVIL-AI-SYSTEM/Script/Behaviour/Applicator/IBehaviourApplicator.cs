using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourApplicator 
    {
        void Manage(IAgentService agent, float currentTime);
        void UpdateWeighting(IAgentService databoard, float currentTime);
        void UpdateStateOnSuccess(IAgentService dataBoard);
        void UpdateStateOnFail(IAgentService dataBoard);
        bool ApplyItemCreated(IAgentService dataBoard);
        void ResetState(IAgentService dataBoard);
        IBehaviourTreeData GetState();
        BehaviourType GetBehaviourType();
    }
}

using BardTreeLtd.CivilAiSystem.Common;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Behaviour.Utils;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IBehaviourService
    {
        void AddController(IBehaviourApplicator candidate);

        IBehaviourApplicator GetActiveController();

        IBehaviourApplicator GetController(BehaviourType behaviourType);

        bool ActiveControllerChanged();

        bool UpdateWeighting(IAgentService agent, float time, BehaviourType behaviourType = BehaviourType.Null);

        void UpsertCandidate(ControllerCandidate candidate);

        void RemoveCandidate(BehaviourType behaviourType);

        AIControllerQueue GetControllerQueue();

        void Update(IAgentService agent, float time);
    }
}
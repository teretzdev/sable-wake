using BardTreeLtd.Shared.Pause;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public interface IMoveApplicator : IPauseable
    {
        bool Stop();

        bool MoveTo(Vector3 position);

        bool HasMount();

        bool Teleport(Vector3 position);

        bool IsMoving();

        float GetRemainingDistance();

        void RegisterMountInteractionService(IMountInteractionService mountInteractionService);

        IMountInteractionService GetMountInteractionService();

        void DeregisterMountInteractionService();

        void EnableNavAgent();

        void DisableNavAgent();

        bool DoesCurrentNavAgentGoalMatch(Vector3 goal);

        float GetNormalizedSpeed();

        bool IsNavigationStopped();

        float GetStoppingDistance();

        // Null restores the speed the agent was set up with.
        void SetSpeedOverride(float? metresPerSecond)
        {
        }
    }
}

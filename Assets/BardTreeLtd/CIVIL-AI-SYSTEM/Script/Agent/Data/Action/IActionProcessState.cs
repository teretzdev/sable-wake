using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IActionProcessState
    {
        Action GetAction();

        bool HasGoalItem();

        Item GetGoalItem();

        Vector3? GetGoalLocation();

        void SetMainActionLoop(bool? value);

        void SetActionLocation(IActionLocation actionLocation);

        void SetAppliedEndpointBehaviourCompleted(bool? value);

        bool AppliedMainActionLoop();

        bool? AppliedEndpointBehaviour();

        bool IsCustom();

        bool Reset();

        bool IsPickUpProcess();
    }
}
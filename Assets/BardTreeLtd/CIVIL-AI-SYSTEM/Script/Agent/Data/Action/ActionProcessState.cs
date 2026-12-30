
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class ActionProcessState : IActionProcessState
    {
        IActionLocation actionLocation;

        readonly bool custom = false;
        bool pickUpProcess = false;
        readonly bool updateEachLoop = false;
        readonly Action action;

        bool appliedMainActionLoop = false;
        bool? appliedEndpointBehaviour = null;

        public ActionProcessState(
            Vector3? goalLocation,
            Item goalItem,
            bool custom,
            bool pickUpProcess,
            bool updateEachLoop
        )
        {
            actionLocation = new ActionLocation(goalLocation, goalItem);
            this.custom = custom;
            this.pickUpProcess = pickUpProcess;
            this.updateEachLoop = updateEachLoop;
        }

        public ActionProcessState(IActionCommand actionCommand) {
            actionLocation = null;
            custom = actionCommand.IsCustom();
            updateEachLoop = actionCommand.UpdateEachLoop();
            action = actionCommand.GetAction();

            actionLocation = actionCommand.GetLocationOverride();
        }


        public Action GetAction() { return action; }

        public void SetActionLocation(IActionLocation actionLocation) 
        {
            this.actionLocation = actionLocation; 
        }

        public void SetMainActionLoop(bool? value)
        {
            if(value == null || value.Value == false) {
                appliedMainActionLoop = false;
                return;
            }

            appliedMainActionLoop = true;
        }

        public void SetAppliedEndpointBehaviourCompleted (bool? value)
        {
            appliedEndpointBehaviour = value;
        }

        public bool HasGoalItem()
        {
            return actionLocation != null && actionLocation.IsObject();
        }

        public Item GetGoalItem()
        {
            return actionLocation != null ? actionLocation.GetItem() : null;
        }

        public Vector3? GetGoalLocation()
        {
            return actionLocation != null ? actionLocation.Position() : null;
        }

        public bool AppliedMainActionLoop()
        {
            return appliedMainActionLoop;
        }

        public bool? AppliedEndpointBehaviour()
        {
            return appliedEndpointBehaviour;
        }

        public bool IsCustom()
        {
            return custom;
        }

        public bool Reset()
        {
            // TODO: Does anything need rolling back, picking up etc?
            return true;
        }

        public bool IsPickUpProcess()
        { 
            return pickUpProcess; 
        }
    }
}
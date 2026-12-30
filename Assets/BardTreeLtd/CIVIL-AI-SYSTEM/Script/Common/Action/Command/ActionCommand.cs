using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public class ActionCommand : Command, IActionCommand
    {
        readonly Action action;

        readonly bool custom = false;
        readonly bool? updateEachLoopOverride = null;
        readonly AI_STATE? customState = null;

        readonly IActionLocation locationOverride = null; 

        public ActionCommand(
            Action action, 
            bool customAction = false, 
            bool? updateEachLoopOverride = null, 
            AI_STATE? customState = null,
            IActionLocation? locationOverride = null
        )
        {
            this.action = action;
            this.custom = customAction;
            this.updateEachLoopOverride = updateEachLoopOverride;
            this.customState = customState;
            this.locationOverride = locationOverride;
        }

        public Action GetAction()
        {
            return action;
        }

        public bool IsCustom()
        {
            return custom;
        }

        public bool UpdateEachLoop()
        {
            if (!updateEachLoopOverride.HasValue)
            {
                if(action != null)
                    return action.UpdateEachLoop;

                return false;
            }

            return updateEachLoopOverride.Value;
        }

        public AI_STATE? GetCustomState()
        {
            return customState;
        }

        public IActionLocation? GetLocationOverride()
        {
            return locationOverride;
        }

    }
}

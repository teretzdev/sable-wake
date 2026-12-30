using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface IGoalValidation
    {
        Vector3? HasValidGoal(Item item, ItemSearch search, int? useSpotActionId = null);
    }
}
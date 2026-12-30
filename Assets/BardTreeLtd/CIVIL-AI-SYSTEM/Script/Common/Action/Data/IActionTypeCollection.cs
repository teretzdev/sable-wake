using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface IActionTypeCollection
    {
        void Set(Dictionary<string, int> values);

        int GetActionTypeId(string actionName);

        bool TryGetActionTypeId(string actionName, out int id)
        {
            try
            {
                id = GetActionTypeId(actionName);
                return true;
            }
            catch (KeyNotFoundException)
            {
                id = default;
                return false;
            }
        }
    }
}
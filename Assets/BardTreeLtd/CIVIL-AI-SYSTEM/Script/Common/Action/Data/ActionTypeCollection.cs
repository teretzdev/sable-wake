using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    [CreateAssetMenu(fileName = "ActionTypeCollection", menuName = "BardTreeLtd/Civil AI/Action/Type Collection", order = 1)]
    public class ActionTypeCollection : ScriptableObject, IActionTypeCollection
    {
        public DictionaryActionTypeCollection collection = new DictionaryActionTypeCollection();

        public void Set(Dictionary<string, int> values)
        {
            collection = new DictionaryActionTypeCollection(values);
        }

        public int GetActionTypeId(string actionName)
        {
            return collection[actionName];
        }

        public bool TryGetActionTypeId(string actionName, out int id)
        {
            return collection.TryGetValue(actionName, out id);
        }

        public string[] GetActionTypeName()
        {
            return collection.Keys.ToArray();
        }
    }
}
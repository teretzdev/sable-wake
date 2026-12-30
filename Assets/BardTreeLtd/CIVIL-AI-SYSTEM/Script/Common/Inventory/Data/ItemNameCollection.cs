using BardTreeLtd.Shared.Utils.Base;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
#endif


namespace BardTreeLtd.CivilAiSystem.Common.Inventory
{
    [CreateAssetMenu(fileName = "ItemNameCollection", menuName = "BardTreeLtd/Civil AI/Inventory/Item Name Collection", order = 1)]
    public class ItemNameCollection : ScriptableObject, IStringIntCollection
    {
        public StringIntDictionaryCollection collection = new StringIntDictionaryCollection();

        public void Set(Dictionary<string, int> values)
        {
            collection = new StringIntDictionaryCollection(values);
        }

        public int? GetId(string actionName)
        {
            return collection.TryGetValue(actionName, out var id) ? id : null;
        }

        public string[] GetKeys()
        {
            return collection.Keys.ToArray();
        }

        public string GetById(int id)
        {
            return collection.Where(entry => entry.Value == id).Select(entry => entry.Key).FirstOrDefault();
        }

#if UNITY_EDITOR
        public void OnValidate()
        {
            EditorWindowHelper.GetGraphViewFlowchartIfOpen()?.OnItemKeyChange();
        }
#endif
    }
}

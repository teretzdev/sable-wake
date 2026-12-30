using BardTreeLtd.Shared.Utils.Base;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Common.Inventory;


#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
#endif


namespace BardTreeLtd.CivilAiSystem.Common.POISystem
{
    [CreateAssetMenu(fileName = "POITypeCollection", menuName = "BardTreeLtd/Civil AI/POI/Type Collection", order = 1)]
    public class POITypeCollection : ScriptableObject, IStringIntCollection
    {
        public StringIntDictionaryCollection collection = new StringIntDictionaryCollection();

        public void Set(Dictionary<string, int> values)
        {
            collection = new StringIntDictionaryCollection(values);
        }

        public int? GetId(string actionName)
        {
            int value;
            collection.TryGetValue(actionName, out value);

            return value;
        }

        public string[] GetKeys()
        {
            return collection.Keys.ToArray();
        }

        public string GetById(int id)
        {
            return collection.Where(entry => entry.Value == id).First().Key;
        }

#if UNITY_EDITOR
        public void OnValidate()
        {
            EditorWindowHelper.GetGraphViewFlowchartIfOpen()?.OnItemKeyChange();
        }
#endif
    }
}
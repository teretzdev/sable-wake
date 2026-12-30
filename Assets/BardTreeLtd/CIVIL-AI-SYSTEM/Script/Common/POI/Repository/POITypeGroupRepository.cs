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
    [CreateAssetMenu(fileName = "POITypeGroupRepository", menuName = "BardTreeLtd/Civil AI/POI/Type Group Repository", order = 1)]
    public class POITypeGroupRepository : ScriptableObject
    {
        public POITypeGroupCollectionSerializer collection = new POITypeGroupCollectionSerializer();

        public void Set(Dictionary<string, POITypeCollection> values)
        {
            collection = new POITypeGroupCollectionSerializer(values);
        }

        public POITypeCollection? GetCollection(string actionName)
        {
            POITypeCollection value;
            collection.TryGetValue(actionName, out value);

            return value;
        }

        public string[] GetKeys()
        {
            return collection.Keys.ToArray();
        }

#if UNITY_EDITOR
        public void OnValidate()
        {
            EditorWindowHelper.GetGraphViewFlowchartIfOpen()?.OnItemKeyChange();
        }
#endif
    }
}
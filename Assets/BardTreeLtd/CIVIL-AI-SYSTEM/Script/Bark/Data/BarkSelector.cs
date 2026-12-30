using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.CivilAiSystem.Bark
{
    [CreateAssetMenu(fileName = "BarkSelector", menuName = "BardTreeLtd/Civil AI/Bark/Selector", order = 2)]
    public class BarkSelector : ScriptableObject, IBarkSource
    {
        [SerializeField] public BarkCollection[] collections;

        public BarkCollection FindCollection(IAgentService agent)
        {
            if (collections == null)
                return null;

            for (int i = 0; i < collections.Length; i++)
            {
                var collection = collections[i];
                if (collection != null && collection.CheckRequirement(agent))
                    return collection;
            }

            return null;
        }

        public BarkCollection GetCollection(int i)
        {
            if (collections == null || i < 0 || i >= collections.Length)
                return null;

            return collections[i];
        }

        public List<BarkCollection> GetCollections()
        {
            return collections?.ToList() ?? new List<BarkCollection>();
        }

        public void AddCollection(BarkCollection candidate)
        {
            if (collections == null)
                collections = new[] { candidate };
            else
                collections = collections.Append(candidate).ToArray();

            MarkDirty();
        }

        public void RemoveCollection(int? index = null)
        {
            if (collections == null || collections.Length == 0)
                return;

            var list = collections.ToList();

            if (index.HasValue)
            {
                if (index.Value >= 0 && index.Value < list.Count)
                    list.RemoveAt(index.Value);
            }
            else
            {
                list.RemoveAt(list.Count - 1);
            }

            collections = list.ToArray();
            MarkDirty();
        }

        public void SwapCollection(int a, int b)
        {
            if (collections == null || a < 0 || b < 0 || a >= collections.Length || b >= collections.Length)
                return;

            (collections[a], collections[b]) = (collections[b], collections[a]);
            MarkDirty();
        }

        void MarkDirty()
        {
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }
    }
}

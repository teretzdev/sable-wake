using BardTreeLtd.CivilAiSystem.Agent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.CivilAiSystem.Animation.Core
{
    [CreateAssetMenu(fileName = "AnimationSelector", menuName = "BardTreeLtd/Civil AI/Animation/Core/Selector", order = 1)]
    public class CoreAnimationSelector : ScriptableObject
    {
        [SerializeField] public CoreAnimationGroup[] collections;

        public void CheckToUpdate(IAgentService agent)
        {
            foreach(ICoreAnimationGroup group in collections)
            {
                if (group.CheckRequirement(agent))
                {
                    group.Apply(agent);
                    break;
                }
            }
        }

        public CoreAnimationGroup GetCollection(int i)
        {
            if (collections == null)
                return null;

            if (i < 0 || i >= collections.Length)
                return null;

            return collections[i];
        }

        public List<CoreAnimationGroup> GetCollections()
        {
            return collections?.ToList() ?? new List<CoreAnimationGroup>();
        }

        public void AddAnimationGroup(CoreAnimationGroup candidate)
        {

            if (collections == null)
            {
                collections = new CoreAnimationGroup[1];
                collections[0] = candidate;
                return;
            }

            collections = collections.Append(candidate).ToArray();
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }

        public void RemoveAnimationGroup(int? index = null)
        {
            List<CoreAnimationGroup> tempSet = collections.ToList();

            if (index != null)
            {
                if (index < collections.Length && index > -1)
                {
                    tempSet.RemoveAt(index.Value);
                }
            }
            else
            {
                tempSet.RemoveAt(collections.Length - 1);
            }

            collections = tempSet.ToArray();
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }

        public void SwapAnimationGroup(int a, int b)
        {
            CoreAnimationGroup temp = collections[a];
            collections[a] = collections[b];
            collections[b] = temp;
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }
    }
}

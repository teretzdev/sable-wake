using UnityEngine;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs.Serializer;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System;
using BardTreeLtd.CivilAiSystem.Civil.Objects;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs
{
    [CreateAssetMenu(fileName = "NeedList", menuName = "BardTreeLtd/Civil AI/Behaviour/Need/Need List", order = 1)]
    public class NeedList : ScriptableObject, IBehaviourNodeRepository
    {
        [SerializeField]
        public DictionaryNeed nodes = new DictionaryNeed();


        void IBehaviourNodeRepository.Set(BaseNode[] nodes)
        {
            foreach (Need i in nodes)
            {
                this.nodes.Add(i.name, i);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            Need need;
            nodes.TryGetValue(name, out need);
            return need;
        }

        BaseNode[] IBehaviourNodeRepository.Get(Guid[] ids)
        {
            throw new NotImplementedException();
        }

        BaseNode[] IBehaviourNodeRepository.GetAll()
        {
            List<Need> needs = new List<Need>();

            foreach (var node in nodes.Values)
            {
                needs.Add(node);
            }

            return needs.ToArray();
        }

        string[] IBehaviourNodeRepository.GetNames()
        {
            List<string> result = new List<string>();

            foreach (string name in nodes.Keys)
            {
                result.Add(name.ToString());
            }

            return result.ToArray();
        }

    }
}

using UnityEngine;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared
{
    [CreateAssetMenu(fileName = "MethodList", menuName = "BardTreeLtd/Civil AI/Behaviour/Shared/Method List", order = 2)]
    public class MethodList : ScriptableObject, IBehaviourNodeRepository
    {
        [SerializeField]
        public DictionaryMethod nodes = new DictionaryMethod();

        void IBehaviourNodeRepository.Set(BaseNode[] nodes)
        {
            foreach (Method node in nodes)
            {
                this.nodes.Add(node.id, node);
            }
        }

        BaseNode[] IBehaviourNodeRepository.Get(Guid[] ids)
        {
            List<Method> looked_up_duties = new List<Method>();

            foreach (Guid candidate in ids)
            {
                looked_up_duties.Add((Method)nodes[candidate.ToString()]);
            }

            return looked_up_duties.ToArray();
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            return nodes[name.ToString()];
        }

        BaseNode[] IBehaviourNodeRepository.GetAll()
        {
            return nodes.GetAll().ToArray();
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

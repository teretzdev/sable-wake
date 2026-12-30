using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    public abstract class NodeList<TNode, TDictionary> : ScriptableObject, IBehaviourNodeRepository
        where TNode : BaseNode
        where TDictionary : NodeDictionary<TNode>, new()
    {
        [SerializeField]
        public TDictionary nodes = new TDictionary();

        protected abstract string NameOf(TNode node);

        void IBehaviourNodeRepository.Set(BaseNode[] nodes)
        {
            foreach (TNode node in nodes)
            {
                this.nodes.Add(node.id, node);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            nodes.TryGetValue(name, out var node);
            return node;
        }

        BaseNode[] IBehaviourNodeRepository.Get(Guid[] ids)
        {
            var result = new List<TNode>();

            foreach (Guid candidate in ids)
            {
                if (nodes.TryGetValue(candidate.ToString(), out var node))
                    result.Add(node);
            }

            return result.ToArray();
        }

        BaseNode[] IBehaviourNodeRepository.GetAll()
        {
            return nodes.GetAll().ToArray();
        }

        string[] IBehaviourNodeRepository.GetNames()
        {
            var result = new List<string>();

            foreach (var node in nodes.Values)
                result.Add(NameOf(node));

            return result.ToArray();
        }
    }
}

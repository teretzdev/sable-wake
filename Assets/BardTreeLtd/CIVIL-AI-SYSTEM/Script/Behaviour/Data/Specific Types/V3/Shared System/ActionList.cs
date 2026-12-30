using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared
{
    [CreateAssetMenu(fileName = "ActionListV3", menuName = "BardTreeLtd/Civil AI/Behaviour/Work/Action List", order = 1)]
    public class ActionList : ScriptableObject, IBehaviourNodeRepository
    {
        public DictionaryAction nodes = new DictionaryAction();

        void IBehaviourNodeRepository.Set(BaseNode[] candidates)
        {
            foreach (var candidate in candidates)
            {
                nodes.Add(candidate.id, (Action)candidate);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            foreach (var i in nodes.Values)
            {
                if (i.id == name)
                {
                    return i;
                }
            }
            return null;
        }

        BaseNode[] IBehaviourNodeRepository.Get(System.Guid[] ids)
        {
            List<Action> candidates = new List<Action>();

            foreach (var id in ids)
            {
                candidates.Add(nodes[id.ToString()]);
            }

            return candidates.ToArray();
        }

        BaseNode[] IBehaviourNodeRepository.GetAll()
        {
            return nodes.Values.ToArray();
        }


        string[] IBehaviourNodeRepository.GetNames()
        {
            string[] names = new string[nodes.Count];
            Action[] candidates = nodes.Values.ToArray();

            for (int i = 0; i < nodes.Count; i++)
            {
                names[i] = candidates[i].id;
            }

            return names;
        }
    }
}

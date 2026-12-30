using System;
using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [CreateAssetMenu(fileName = "DutyListV3", menuName = "BardTreeLtd/Civil AI/Behaviour/Work/Duty List", order = 1)]
    public class DutyList : ScriptableObject, IBehaviourNodeRepository
    {
        public DictionaryDuty nodes = new DictionaryDuty();

        void IBehaviourNodeRepository.Set(BaseNode[] candidates)
        {
            foreach (var candidate in candidates)
            {
                nodes.Add(candidate.id, (Duty)candidate);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            Duty duty;
            nodes.TryGetValue(name, out duty);
            return duty;
        }

        BaseNode[] IBehaviourNodeRepository.Get(Guid[] ids)
        {
            List<Duty> candidates = new List<Duty>();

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
            Duty[] candidates = nodes.Values.ToArray();

            for (int i = 0; i < nodes.Count; i++)
            {
                names[i] = candidates[i].name;
            }

            return names;
        }
    }
}

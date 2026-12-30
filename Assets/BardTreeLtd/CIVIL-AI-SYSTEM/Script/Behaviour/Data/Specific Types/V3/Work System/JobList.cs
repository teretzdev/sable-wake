using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [CreateAssetMenu(fileName = "JobWorkListV3", menuName = "BardTreeLtd/Civil AI/Behaviour/Work/Job List", order = 1)]
    public class JobList : ScriptableObject, IBehaviourNodeRepository
    {
        public DictionaryJob nodes = new DictionaryJob();

        void IBehaviourNodeRepository.Set(BaseNode[] candidates)
        {
            foreach (var candidate in candidates)
            {
                nodes.Add(candidate.id, (Job)candidate);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            foreach (var i in nodes.Values)
            {
                if (i.name == name)
                {
                    return i;
                }
            }
            return null;
        }

        BaseNode[] IBehaviourNodeRepository.Get(Guid[] ids)
        {
            List<Job> candidates = new List<Job>();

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
            Job[] candidates = nodes.Values.ToArray();

            for (int i = 0; i < nodes.Count; i++)
            {
                names[i] = candidates[i].name;
            }

            return names;
        }
    }
}

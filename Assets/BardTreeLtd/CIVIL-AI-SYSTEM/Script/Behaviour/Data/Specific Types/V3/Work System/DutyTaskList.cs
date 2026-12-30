using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [CreateAssetMenu(fileName = "DutyTaskListV3", menuName = "BardTreeLtd/Civil AI/Behaviour/Work/Duty Task List", order = 1)]
    public class DutyTaskList : ScriptableObject, IBehaviourNodeRepository
    {
        public DictionaryDutyTask nodes = new DictionaryDutyTask();

        void IBehaviourNodeRepository.Set(BaseNode[] candidates)
        {
            foreach (var candidate in candidates)
            {
                nodes.Add(candidate.id, (DutyTask)candidate);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            DutyTask node;
            nodes.TryGetValue(name, out node);
            return node;
        }

        BaseNode[] IBehaviourNodeRepository.Get(System.Guid[] ids)
        {
            List<DutyTask> candidates = new List<DutyTask>();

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
            DutyTask[] candidates = nodes.Values.ToArray();

            for (int i = 0; i < nodes.Count; i++)
            {
                names[i] = candidates[i].name;
            }

            return names;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Behaviours;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Work.Serializer;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3
{
    [CreateAssetMenu(fileName = "TaskMethodListV3", menuName = "BardTreeLtd/Civil AI/Behaviour/Work/Task Method List", order = 1)]
    public class TaskMethodList : ScriptableObject, IBehaviourNodeRepository
    {
        public DictionaryTaskMethod nodes = new DictionaryTaskMethod();

        void IBehaviourNodeRepository.Set(BaseNode[] candidates)
        {
            foreach (var candidate in candidates)
            {
                nodes.Add(candidate.id, (TaskMethod)candidate);
            }
        }

        BaseNode IBehaviourNodeRepository.Get(string name)
        {
            TaskMethod node;
            nodes.TryGetValue(name, out node);
            return node;
        }

        BaseNode[] IBehaviourNodeRepository.Get(System.Guid[] ids)
        {
            List<TaskMethod> candidates = new List<TaskMethod>();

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
            TaskMethod[] candidates = nodes.Values.ToArray();

            for (int i = 0; i < nodes.Count; i++)
            {
                names[i] = candidates[i].name;
            }

            return names;
        }
    }
}

using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.CivilAiSystem.Common.Weighting
{
    // TODO: Does this need updating?
    public class Aggregator
    {

        private Aggregator() { }

        private static Aggregator _instance;

        public static Aggregator GetInstance()
        {
            if (!ModuleInitializer.IsInitialized())
                throw new System.Exception("Modules must be initialized before getting Aggregator instance");

            if (_instance == null)
            {
                _instance = new Aggregator();
                _instance.Setup();
            }

            return _instance;
        }

        private List<AggregatorEntry> localWeightingOrdered = new List<AggregatorEntry>();
        private List<AggregatorEntry> gloablWeightingOrdered = new List<AggregatorEntry>();

        // Start is called before the first frame update
        void Setup()
        {
            List<AggregatorEntry> nodes = new List<AggregatorEntry>();

            nodes.AddRange(SetupJobSystem());


            localWeightingOrdered = nodes.OrderBy(i => i.localWeighting).ToList();
            gloablWeightingOrdered = nodes.OrderBy(i => i.globalWeighting).ToList();
        }

        List<AggregatorEntry> SetupJobSystem()
        {
            var settings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI) as CivilAIModuleSettings;
            IBehaviourTreeRepository repository = settings.GetBehaviourTreeRepository(Behaviour.Utils.BehaviourType.Work);

            List<AggregatorEntry> nodes = new List<AggregatorEntry>();

            foreach (Job node in repository.GetNodeList("job").GetAll().OfType<Job>())
            {
                AggregatorEntry candidate = new AggregatorEntry();

                candidate.id = node.id;
                candidate.localWeighting = node.GetLocalWeighting();
                candidate.globalWeighting = node.GetGlobalWeighting();
                candidate.type = "job";

                nodes.Add(candidate);
            }

            foreach (Duty node in repository.GetNodeList("duty").GetAll().OfType<Duty>())
            {
                AggregatorEntry candidate = new AggregatorEntry();

                candidate.id = node.id;
                candidate.localWeighting = node.GetLocalWeighting();
                candidate.globalWeighting = node.GetGlobalWeighting();
                candidate.type = "duty";

                nodes.Add(candidate);
            }

            foreach (DutyTask node in repository.GetNodeList("dutytask").GetAll().OfType<DutyTask>())
            {
                AggregatorEntry candidate = new AggregatorEntry();

                candidate.id = node.id;
                candidate.localWeighting = node.GetLocalWeighting();
                candidate.globalWeighting = node.GetGlobalWeighting();
                candidate.type = "task";

                nodes.Add(candidate);
            }

            foreach (TaskMethod node in repository.GetNodeList("taskmethod").GetAll().OfType<TaskMethod>())
            {
                AggregatorEntry candidate = new AggregatorEntry();

                candidate.id = node.id;
                candidate.localWeighting = node.GetLocalWeighting();
                candidate.globalWeighting = node.GetGlobalWeighting();
                candidate.type = "method";

                nodes.Add(candidate);
            }

            foreach (Action node in repository.GetNodeList("action").GetAll().OfType<Action>())
            {
                AggregatorEntry candidate = new AggregatorEntry();

                candidate.id = node.id;
                candidate.localWeighting = node.GetLocalWeighting();
                candidate.globalWeighting = node.GetGlobalWeighting();
                candidate.type = "action";

                nodes.Add(candidate);
            }

            return nodes;
        }

        public INodeJoin[] OrderLocalWeightingGroup(INodeJoin[] connection)
        {
            List<System.Tuple<INodeJoin, float>> data = new List<System.Tuple<INodeJoin, float>>();

            List<INodeJoin> nodesLeftToFind = connection.ToList();
            INodeJoin foundNode = null;

            for (int i = 0; i < localWeightingOrdered.Count; i++)
            {
                foreach(INodeJoin node in nodesLeftToFind)
                {
                    if (node.GetId() == localWeightingOrdered[i].id)
                    {
                        data.Add(new System.Tuple<INodeJoin, float>(node, localWeightingOrdered[i].localWeighting));
                        foundNode = node;
                        break;
                    }
                }

                if (foundNode != null)
                {
                    nodesLeftToFind.Remove(foundNode);
                    foundNode = null;
                }

                if(nodesLeftToFind.Count == 0)
                {
                    break;
                }
            }

            // Order by weighting 
            data = data.OrderBy(i => i.Item2).ToList();
            
            List<INodeJoin> result = new List<INodeJoin>();

            for(int i = data.Count - 1; i >= 0; i--)
            {
                result.Add(data[i].Item1);
            }

            return result.ToArray();
        }


        public string GetLocalWeightingHighest(INodeJoin[] connection)
        {
            string guid = "";

            // localWeightingOrdered is ascending, so the highest-weighted match is found
            // by walking from the end -- the same first choice OrderLocalWeightingGroup makes.
            for (int i = localWeightingOrdered.Count - 1; i >= 0; i--)
            {
               foreach(INodeJoin candidate in connection)
               {
                    if(candidate.GetId() == localWeightingOrdered[i].id)
                    {
                        guid = localWeightingOrdered[i].id;
                        break;
                    }
               }

               if(guid != "")
                {
                    break;
                }
            }

            return guid;
        }
    }
}

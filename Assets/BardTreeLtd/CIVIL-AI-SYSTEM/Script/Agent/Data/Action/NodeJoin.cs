using BardTreeLtd.Shared.Requirements;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class NodeJoin : INodeJoin
    {
        RequirementCollection data;
        readonly string id;

        public NodeJoin(RequirementCollection data, System.Guid id) 
        {
            this.data = data;
            this.id = id.ToString();
        }

        public bool HasRequirements()
        {
            return data != null;
        }

        public RequirementCollection Get()
        {
            return data;
        }

        public string GetId() {
            return id;
        }
    }
}
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    public class AgentPosition : IAgentPosition
    {
        // Minted lazily on first GetId(), so scenes authored before slot ids gain one the first
        // time anything asks -- no migration pass. Uniqueness within a building is the job of
        // AgentPositionService, because ObjectManipulation.CopyObject clones this string verbatim
        // and hierarchy duplication never goes through CopyObject at all.
        [SerializeField] string id;
        [SerializeReference] IPositionRequirement requirement;
        [SerializeReference] IPosition data;
        [SerializeField] int max;
        [SerializeField] List<IAgentService> agents;
        [SerializeField] private readonly IBuildingService buildingService; // TODO: This is not saving

        public AgentPosition() { 
            this.agents = new List<IAgentService>();
        }

        public AgentPosition(
            IPositionRequirement requirement, 
            IPosition data, 
            int max, 
            List<IAgentService> agents, 
            IBuildingService buildingService
        )
        {
            this.requirement = requirement;
            this.data = data;
            this.max = max;
            this.agents = agents != null ? agents : new List<IAgentService>();
            this.buildingService = buildingService;
        }

        public string GetId()
        {
            if (string.IsNullOrEmpty(id))
                id = System.Guid.NewGuid().ToString();

            return id;
        }

        public bool HasId()
        {
            return !string.IsNullOrEmpty(id);
        }

        public bool SetId(string value)
        {
            id = value;
            return true;
        }

        public bool SetSpace(int value)
        {
            max = value;
            return true;
        }

        public int Max()
        {
            return max;
        }

        public int SpaceLeft()
        {
            return max - GetActiveAgentCount();
        }

        public bool IsFilled()
        {
            return max <= GetActiveAgentCount();
        }

        public int Filled()
        {
            return GetActiveAgentCount();
        }

        public bool Set(IPosition positionData)
        {
            data = positionData;
            return true;
        }

        public IPosition Get()
        {
            return data;
        }

        public bool SetRequirements(IPositionRequirement requirement)
        {
            this.requirement = requirement;
            return true;
        }

        public bool HasAgent(IAgentService agent)
        {
            foreach(IAgentService candidate in agents)
            {
                if (!UnityObjectLifetime.IsLive(candidate))
                    continue;

                if(candidate == agent)
                    return true;
            }

            return false;
        }

        // TODO: MOVE THESE CHECKS TO A SERVICE, DATA OBJECTS SHOULD BE DUMB
        public bool Add(IAgentService agent, bool checkRequirements = true)
        {
            if(checkRequirements && requirement != null && UnityObjectLifetime.IsLive(buildingService))
            {
                if (!requirement.IsMet(agent, buildingService))
                    return false;
            }

            if(agents == null)
                agents = new List<IAgentService>();

            // Membership is settled across the whole list before any slot is reused. A single
            // pass doing both would, for [dead, agentA], overwrite the dead slot with agentA
            // and leave it holding the position twice.
            if (HasAgent(agent))
                return true;

            for (int i = 0; i < agents.Count; i++)
            {
                if(!UnityObjectLifetime.IsLive(agents[i]))
                {
                    agents[i] = agent;
                    return true;
                }
            }

            if(GetActiveAgentCount() < max)
            {
                agents.Add(agent);
                return true;
            }

            return false;
        }

        public bool Remove(IAgentService agent)
        {
            for (int i = 0; i < agents.Count; i++)
            {
                if (agents[i] == agent)
                {
                    agents[i] = null;
                    return true;
                }
            }

            return false;
        }

        int GetActiveAgentCount()
        {
            var count = 0;
            for (var i = 0; i < agents.Count; i++)
            {
                if (UnityObjectLifetime.IsLive(agents[i]))
                    count++;
            }

            return count;
        }
    }
}

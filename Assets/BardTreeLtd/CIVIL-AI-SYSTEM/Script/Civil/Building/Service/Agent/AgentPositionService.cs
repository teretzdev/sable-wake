using BardTreeLtd.CivilAiSystem.Agent;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Building
{
    [Serializable]
    public class AgentPositionService : IAgentPositionService
    {
        [SerializeReference] List<IAgentPosition> data;

        public AgentPositionService()
        {
            data = new List<IAgentPosition>();
        }

        public AgentPositionService(IAgentPosition[] positionData = null)
        {
            data = new List<IAgentPosition>();

            if(positionData != null)
            {
                EnsureUniqueIds(positionData);
                data.AddRange(positionData);
            }
        }

        public int Filled()
        {
            int count = 0;
            foreach (var candidate in data)
            {
                count += candidate.Filled();
            }

            return count;
        }

        public int Max()
        {
            int count = 0;
            foreach(var candidate in data)
            {
                count += candidate.Max();
            }

            return count;
        }

        public int SpaceLeft()
        {
            int count = 0;
            foreach (var candidate in data)
            {
                count += candidate.SpaceLeft();
            }

            return count;
        }

        public bool IsFilled()
        {
            foreach(IAgentPosition position in data)
            {
                if(!position.IsFilled())
                    return false;
            }

            return true;
        }

        public bool Add(IAgentPosition[] positionData)
        {
            EnsureUniqueIds(positionData);
            data.AddRange(positionData);
            return true;
        }

        public bool Remove(IAgentPosition[] position)
        {
            foreach(var entry in position)
            {
                data.Remove(entry);
            }
            return true;
        }

        public IAgentPosition[] Get()
        {
            return data.ToArray();
        }

        public IAgentPosition Get(int value)
        {
            return data[value];
        }

        public int IndexOf(string slotId)
        {
            if (string.IsNullOrEmpty(slotId))
                return -1;

            for (int i = 0; i < data.Count; i++)
            {
                if (data[i] != null && data[i].HasId() && string.Equals(data[i].GetId(), slotId, StringComparison.Ordinal))
                    return i;
            }

            return -1;
        }

        public IAgentPosition Resolve(string slotId, int legacyIndex, out int resolvedIndex)
        {
            if (!string.IsNullOrEmpty(slotId))
            {
                resolvedIndex = IndexOf(slotId);

                return resolvedIndex < 0 ? null : data[resolvedIndex];
            }

            if (legacyIndex >= 0 && legacyIndex < data.Count)
            {
                resolvedIndex = legacyIndex;
                return data[legacyIndex];
            }

            resolvedIndex = -1;
            return null;
        }

        /// <summary>
        /// Re-mints any incoming slot whose id already exists in this list. Covers the editor
        /// widget cloning a slot through ObjectManipulation.CopyObject (which copies the id
        /// string verbatim), the inspector templates, and the example factories in one place, so
        /// no creation site has to remember. Scoped to this building on purpose: a slot id is
        /// only ever resolved against its own workplace, so two buildings sharing one is harmless
        /// and duplicating a whole BuildingService must not renumber the copy.
        /// </summary>
        void EnsureUniqueIds(IAgentPosition[] positionData)
        {
            var taken = new HashSet<string>(StringComparer.Ordinal);

            foreach (var existing in data)
            {
                if (existing != null && existing.HasId())
                    taken.Add(existing.GetId());
            }

            foreach (var candidate in positionData)
            {
                if (candidate == null || !candidate.HasId())
                    continue;

                // Tracked in a set rather than re-scanning data, so duplicates inside one
                // incoming batch are caught too -- AddRange has not run yet.
                if (!taken.Add(candidate.GetId()))
                {
                    var replacement = Guid.NewGuid().ToString();
                    candidate.SetId(replacement);
                    taken.Add(replacement);
                }
            }
        }

        public IAgentPosition Get(IAgentService agent)
        {
            foreach (IAgentPosition position in data)
            {
                if (position.HasAgent(agent))
                    return position;
            }

            return null;
        }

        public bool HasAgent(IAgentService agent)
        {
            foreach (IAgentPosition position in data)
            {
                if (position.HasAgent(agent))
                    return true;
            }

            return false;
        }
    }
}
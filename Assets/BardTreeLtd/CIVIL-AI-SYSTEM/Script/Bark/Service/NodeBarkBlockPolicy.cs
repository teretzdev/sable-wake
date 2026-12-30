using System;
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class NodeBarkBlockPolicy : IBarkAvailabilityCheck
    {
        readonly Func<IEnumerable<BarkNodeMapping>> loadMappings;
        readonly HashSet<string> blockedNodeIds = new HashSet<string>(StringComparer.Ordinal);
        bool loaded;

        public NodeBarkBlockPolicy() : this(LoadFromResources)
        {
        }

        public NodeBarkBlockPolicy(Func<IEnumerable<BarkNodeMapping>> loadMappings)
        {
            this.loadMappings = loadMappings;
        }

        public bool CanBark(IAgentService agent)
        {
            EnsureLoaded();

            if (blockedNodeIds.Count == 0 || agent == null)
                return true;

            var nodes = GetActivePath(agent);
            if (nodes == null)
                return true;

            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] != null && blockedNodeIds.Contains(nodes[i].id))
                    return false;
            }

            return true;
        }

        static Civil.Objects.BaseNode[] GetActivePath(IAgentService agent)
        {
            try
            {
                return agent.GetControllerService()?.GetActiveController()?.GetState()?.GetNodes();
            }
            // GetActiveController throws until a controller is active.
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        void EnsureLoaded()
        {
            if (loaded)
                return;

            loaded = true;

            var mappings = loadMappings?.Invoke();
            if (mappings == null)
                return;

            foreach (var mapping in mappings)
            {
                if (mapping == null)
                    continue;

                foreach (var entry in mapping.Entries)
                {
                    if (entry?.settings != null && entry.settings.blockBarks && !string.IsNullOrEmpty(entry.nodeId))
                        blockedNodeIds.Add(entry.nodeId);
                }
            }
        }

        static IEnumerable<BarkNodeMapping> LoadFromResources()
        {
            return Resources.LoadAll<BarkNodeMapping>(SettingsLoader.GetBehaviourTreeLocation());
        }
    }
}

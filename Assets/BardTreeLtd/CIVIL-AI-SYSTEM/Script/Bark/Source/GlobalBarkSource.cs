using System;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class GlobalBarkSource : IBarkSource
    {
        public const string SelectorResourcePath = "BarkSystem/General";

        readonly Func<BarkSelector> load;
        BarkSelector selector;
        bool attempted;

        public GlobalBarkSource() : this(LoadFromResources)
        {
        }

        public GlobalBarkSource(Func<BarkSelector> load)
        {
            this.load = load;
        }

        public BarkCollection FindCollection(IAgentService agent)
        {
            if (!attempted)
            {
                attempted = true;
                selector = load?.Invoke();
            }

            return selector != null ? selector.FindCollection(agent) : null;
        }

        static BarkSelector LoadFromResources()
        {
            return Resources.Load<BarkSelector>(SettingsLoader.GetResourcesAddress(SelectorResourcePath));
        }
    }
}

using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public interface IBarkService
    {
        IReadOnlyList<IBarkSource> Sources { get; }

        void AddSource(IBarkSource source);

        void InsertSource(int index, IBarkSource source);

        bool RemoveSource(IBarkSource source);

        bool TryBark(IAgentService agent);

        bool Bark(IAgentService agent, BarkData bark, bool ignoreCooldowns = false);

        void Cancel(IAgentService agent);

        void CancelAll();

        bool IsBarking(IAgentService agent);
    }
}

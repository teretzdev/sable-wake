using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.Shared.Pause;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IMutationService : IPauseable
    {
        bool Start(IApplicatorService applicator);

        bool IsProcessing(IApplicatorService applicator);
        bool HasCompleted(IApplicatorService applicator);

        float GetCurrentTime();

        MutationRuntimeSnapshot CaptureSnapshot();

        bool RestoreSnapshot(MutationRuntimeSnapshot snapshot, IApplicatorService applicator);
    }
}

using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem;
using BardTreeLtd.CivilAiSystem.Interrupt;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public interface IAgentActionProcessor
    {
        AbandonResult AbandonAction(AbandonTier tier) => AbandonResult.NoAction;

        bool OnActionFinish(
            bool successful,
            IBehaviourService controllerService,
            ITimeService timeService
        );

        bool HasAction();

        AI_STATE? GetCustomState();

        Action GetAction();

        IActionProcessState GetActionProcessState();

        IMutationService GetMutationService();

        bool SetAction(IActionCommand command);

        bool SetActionLocation(IActionLocation actionLocation = null);

        bool RestoreAction(IActionCommand command, bool appliedMainActionLoop, MutationRuntimeSnapshot endpointSnapshot, IApplicatorService applicatorService = null);

        bool Reset();

        bool? Update(IApplicatorService applicatorService);
    }
}

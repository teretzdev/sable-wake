using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.Shared.Pause;

namespace BardTreeLtd.CivilAiSystem.Agent.Applicator
{
    public class ApplicatorService : IApplicatorService
    {
        readonly ILookApplicator lookApplicator;
        readonly IMoveApplicator moveApplicator;
        readonly IAnimationService animationService;

        public ApplicatorService(ILookApplicator lookApplicator, IMoveApplicator moveApplicator, IAnimationService animationService)
        {
            this.lookApplicator = lookApplicator;
            this.moveApplicator = moveApplicator;
            this.animationService = animationService;
        }

        public ILookApplicator GetLookApplicator()
        {
            return lookApplicator;
        }

        public IMoveApplicator GetMoveApplicator()
        {
            return moveApplicator;
        }

        public IAnimationService GetAnimationService()
        {
            return animationService;
        }

        public void RegisterPauseService(IPauseService pauseService)
        {
            lookApplicator?.RegisterPauseService(pauseService);
            moveApplicator?.RegisterPauseService(pauseService);
        }
    }
}

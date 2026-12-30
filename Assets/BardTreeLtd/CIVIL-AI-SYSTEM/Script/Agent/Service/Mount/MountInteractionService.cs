using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class MountInteractionService : IMountInteractionService
    {
        ISeatService seatService;
        IMoveApplicator controller;

        Transform previousParent;

        public MountInteractionService(IAgentService agent, ISeatService seatService, IMoveApplicator controller)
        {
            this.seatService = seatService;
            this.controller = controller;

            agent.GetApplicatorService().GetMoveApplicator().DisableNavAgent();
            this.controller?.EnableNavAgent();

            previousParent = agent.transform.parent;
        }

        public void MoveTo(Vector3 position)
        {
            if (controller != null)
            {
                controller.MoveTo(position);
            }
        }

        public float GetRemainingDistance()
        {
            if(controller != null)
            {
                return controller.GetRemainingDistance();
            }

            return 0f;
        }

        public ISeatService GetSeatService()
        {
            return seatService;
        }

        public Transform GetPreviousParentOfAgent()
        {
            return previousParent;
        }
    }
}

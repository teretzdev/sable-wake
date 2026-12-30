using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Agent.Applicator;
using BardTreeLtd.DialogueSystem.Staging;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // A plain mark: the agent stays on its NavMesh, so a seat raised off the mesh is sat beside rather than on.
    internal sealed class CivilMarkSeatAnchor : CivilSeatAnchor
    {
        readonly IMoveApplicator moveApplicator;

        public CivilMarkSeatAnchor(IMoveApplicator moveApplicator, StagingSeat staged, StagingAnimationSet animations)
            : this(staged, staged.Animations(animations), moveApplicator)
        {
        }

        CivilMarkSeatAnchor(StagingSeat staged, StagingAnimationSet clips, IMoveApplicator moveApplicator)
            : base(staged.Pose, staged.Approach, staged.Approach.position, CivilSeatClips.From(clips.Sit),
                CivilSeatClips.From(clips.Stand), clips.Seated)
        {
            this.moveApplicator = moveApplicator;
        }

        public override bool TryOccupy(IAgentService agent)
        {
            moveApplicator?.Stop();
            return true;
        }

        // Warped rather than moved: the NavMeshAgent reasserts its own position over a transform write.
        public override void Hold(IAgentService agent, Vector3 position, Quaternion rotation)
        {
            moveApplicator?.Teleport(position);
            agent.transform.rotation = rotation;
        }

        public override void Leave(IAgentService agent)
        {
            Hold(agent, StandPosition, Approach.rotation);
        }
    }
}

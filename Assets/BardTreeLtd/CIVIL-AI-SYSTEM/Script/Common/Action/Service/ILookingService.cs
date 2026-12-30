using BardTreeLtd.CivilAiSystem.Agent;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Actions
{
    public interface ILookingService 
    {
        Vector3? FaceClosestItem(IAgentService databoard);

        public Vector3? FaceClosestOwnedItem(IAgentService databoard);

        public Vector3? FaceSameAsSelectedItem(IAgentService databoard);

        public Vector3? FaceSameAsClosestItem(IAgentService databoard);
    }
}
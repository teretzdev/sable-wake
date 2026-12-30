using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.Shared.Utils.Base.Unity;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Common.Save;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Agent
{
    public class BespokeAgent : MonoBehaviour, IBespokeAgent
    {
        [SerializeReference] IBespokeAgentData data;

        public void Setup(IBespokeAgentData data)
        {
            this.data = data;
            CivilAISaveSetupBridge.EnsureSaveSetup(this);
        }

        public bool Create(ICharacterSpawner characterSpawner, IActionService actionService, ILookingService lookingService)
        {
            int? jobSlotIndex = ResolveJobSlotIndex();

            if(!characterSpawner.Validate(data.GetBuildings(), gameObject, actionService, lookingService, jobSlotIndex))
                return false;

            characterSpawner.Spawn(data.GetBuildings(), gameObject, actionService, lookingService, jobSlotIndex);

            var displayName = data.GetDisplayName();
            if (!string.IsNullOrEmpty(displayName))
            {
                var agentId = GetComponent<IAgentService>()?.GetID();
                var shortId = agentId?.Length >= 6 ? agentId.Substring(0, 6) : agentId ?? "bespoke";
                gameObject.name = $"{displayName} ({shortId})";
            }

            return true;
        }

        /// <summary>
        /// Turns the stored workplace slot into the index the spawner still speaks in.
        /// ICharacterSpawner keeps its int? parameter deliberately -- widening it would ripple
        /// through every spawner signature and test for nothing this method cannot do here.
        /// </summary>
        int? ResolveJobSlotIndex()
        {
            var slotId = data.GetJobSlot();

            // Nothing stored: behave exactly as before slot ids existed, out-of-range index and
            // all, which Validate already rejects.
            if (string.IsNullOrEmpty(slotId))
                return data.GetJob();

            var workplaces = data.GetBuildings(BUILDING_TYPE.WORKPLACE);
            var positions = workplaces != null && workplaces.Length > 0
                ? workplaces[0]?.GetAgentPositionService()
                : null;

            if (positions == null)
                return data.GetJob();

            positions.Resolve(slotId, data.GetJob(), out var index);

            // The assigned slot is gone. Leaving the choice to the spawner takes the first free
            // slot rather than whatever now sits at the old index; the inspector flags the
            // missing slot so it can be reassigned deliberately.
            return index < 0 ? (int?)null : index;
        }

        public IBespokeAgentData GetData()
        {
            return data;
        }
    }
}

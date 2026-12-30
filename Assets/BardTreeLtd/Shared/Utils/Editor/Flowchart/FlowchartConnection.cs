using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements;
using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    [Serializable]
    public class FlowchartConnection
    {
        public string entryId;
        [SerializeField] RequirementCollection requirementCollection = null;
        [SerializeField] BlackboardEffect[] blackboardEffects = new BlackboardEffect[0];
        [SerializeField] string text;
        [SerializeField] bool displayWithinOptions = true;

        // Required by Unity's serialiser and by the reflection-based cloning in
        // ImportNodesV1.CopyObject, both of which construct instances via the default
        // constructor before populating fields.
        public FlowchartConnection() { }

        public FlowchartConnection(Guid entryIDNew, RequirementCollection data = null, string text = null, bool displayWithinOptions = true, BlackboardEffect[] blackboardEffects = null)
        {
            entryId = entryIDNew.ToString();
            requirementCollection = data;
            this.text = text;
            this.displayWithinOptions = displayWithinOptions;
            this.blackboardEffects = blackboardEffects ?? new BlackboardEffect[0];
        }

        public void CreateRequirementCollection()
        {
           requirementCollection = RequirementCollection.Create();
        }

        public FlowchartConnection GetConnection()
        {
            return this;
        }

        public void SetRequirementCollection(RequirementCollection newRequirementCollection)
        {
            requirementCollection = newRequirementCollection;
        }

        public RequirementCollection GetRequirementCollection()
        {
            return requirementCollection;
        }

        public BlackboardEffect[] GetBlackboardEffects()
        {
            blackboardEffects ??= new BlackboardEffect[0];
            return blackboardEffects;
        }

        public void SetBlackboardEffects(BlackboardEffect[] effects)
        {
            blackboardEffects = effects ?? new BlackboardEffect[0];
        }

        public void SetText(string text)
        {
            this.text = text;
        }

        public string GetText()
        {
            return this.text; 
        }

        public string GetEntryID()
        {
            return entryId;
        }

        public bool IsDisplayWithinOptions()
        {
            return displayWithinOptions;
        }

        public bool IsAvailable(IAgentService agent)
        {
            return requirementCollection?.IsMet(agent) ?? true;
        }

        public bool IsAvailable(DialogueParticipants participants)
        {
            return requirementCollection?.IsMet(participants) ?? true;
        }

        public void SetDisplayWithinOptions(bool value)
        {
            displayWithinOptions = value;
        }
    }
}

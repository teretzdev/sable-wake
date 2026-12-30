using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Requirements;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.CivilAiSystem.Bark
{
    [CreateAssetMenu(fileName = "BarkCollection", menuName = "BardTreeLtd/Civil AI/Bark/Collection", order = 1)]
    public class BarkCollection : ScriptableObject
    {
        [Serializable]
        public class BarkEntry
        {
            public BarkData bark;
            [Min(0f)] public float weight = 1f;
        }

        public string collectionName = "New Collection";
        public RequirementCollection requirementCollection;

        [Tooltip("Chance that a tick which reaches this collection produces a bark.")]
        [Range(0f, 1f)] public float probability = 0.5f;

        [Tooltip("Once an agent barks from this collection it waits at least this long before using it again.")]
        [Min(0f)] public float cooldownSeconds = 30f;

        public BarkEntry[] entries = Array.Empty<BarkEntry>();

        [SerializeField] string id;

        public BarkCollection()
        {
            id = Guid.NewGuid().ToString();
        }

        public string GetUniqueId()
        {
            if (string.IsNullOrEmpty(id))
                id = Guid.NewGuid().ToString();

            return id;
        }

        public bool CheckRequirement(IAgentService agent)
        {
            if (requirementCollection == null)
                return true;

            return requirementCollection.IsMet(agent);
        }

        public RequirementCollection GetRequirementCollection()
        {
            if (requirementCollection == null)
                requirementCollection = RequirementCollection.Create(true);

            return requirementCollection;
        }

        public BarkData Select(Func<BarkData, bool> isAvailable, float roll)
        {
            if (entries == null || entries.Length == 0)
                return null;

            float total = 0f;
            for (int i = 0; i < entries.Length; i++)
            {
                if (IsCandidate(entries[i], isAvailable))
                    total += entries[i].weight;
            }

            if (total <= 0f)
                return null;

            float target = Mathf.Clamp01(roll) * total;
            float accumulated = 0f;
            BarkData last = null;

            for (int i = 0; i < entries.Length; i++)
            {
                if (!IsCandidate(entries[i], isAvailable))
                    continue;

                last = entries[i].bark;
                accumulated += entries[i].weight;
                if (target < accumulated)
                    return last;
            }

            return last;
        }

        static bool IsCandidate(BarkEntry entry, Func<BarkData, bool> isAvailable)
        {
            if (entry == null || entry.bark == null || entry.weight <= 0f || !entry.bark.HasContent())
                return false;

            return isAvailable == null || isAvailable(entry.bark);
        }

        public List<BarkEntry> GetEntries()
        {
            return entries?.ToList() ?? new List<BarkEntry>();
        }

        public void AddEntry(BarkData bark, float weight = 1f)
        {
            var entry = new BarkEntry { bark = bark, weight = weight };
            entries = (entries ?? Array.Empty<BarkEntry>()).Append(entry).ToArray();
            MarkDirty();
        }

        public void RemoveEntry(int index)
        {
            if (entries == null || index < 0 || index >= entries.Length)
                return;

            var list = entries.ToList();
            list.RemoveAt(index);
            entries = list.ToArray();
            MarkDirty();
        }

        public void SwapEntries(int a, int b)
        {
            if (entries == null || a < 0 || b < 0 || a >= entries.Length || b >= entries.Length)
                return;

            (entries[a], entries[b]) = (entries[b], entries[a]);
            MarkDirty();
        }

        public void MarkDirty()
        {
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }
    }
}

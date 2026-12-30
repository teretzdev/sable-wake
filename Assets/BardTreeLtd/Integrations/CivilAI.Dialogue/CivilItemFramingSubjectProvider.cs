using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.DialogueSystem.DialogueCamera;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // Civil AI only names and finds the item; the bounds come from the renderers, because what has to fit in frame is what is drawn.
    public sealed class CivilItemFramingSubjectProvider : IDialogueFramingSubjectProvider
    {
        public bool TryResolveSubject(string subjectId, Vector3 near, out DialogueFramingSubjectMatch match)
        {
            match = default;

            if (string.IsNullOrWhiteSpace(subjectId))
                return false;

            if (!TryResolveNameKey(subjectId.Trim(), out var nameKey))
                return false;

            var item = FindNearestItem(nameKey, near);
            if (item == null)
                return false;

            match = DialogueFramingSubjectMeasurer.Measure(item.transform);
            return match.IsBound;
        }

        static bool TryResolveNameKey(string subjectId, out int nameKey)
        {
            nameKey = 0;

            var names = SettingsLoader.GetModuleSettings()?.GetItemNameCollection();
            var id = names?.GetId(subjectId);

            if (id == null)
                return false;

            nameKey = id.Value;
            return true;
        }

        // Item names are not unique, so the one the actors are standing by wins.
        static Item FindNearestItem(int nameKey, Vector3 near)
        {
            var repository = SettingsLoader.GetAgentObjectRepositoryService<Item>();
            if (repository == null)
                return null;

            var items = repository.Get();
            if (items == null)
                return null;

            Item best = null;
            var bestDistance = float.MaxValue;

            foreach (var item in items)
            {
                if (item == null || item.GetNameKey() != nameKey)
                    continue;

                var distance = Vector3.SqrMagnitude(item.transform.position - near);
                if (distance >= bestDistance)
                    continue;

                bestDistance = distance;
                best = item;
            }

            return best;
        }
    }
}

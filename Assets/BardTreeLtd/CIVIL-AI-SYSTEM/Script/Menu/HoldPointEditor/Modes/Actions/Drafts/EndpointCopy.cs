#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // Drafts hold their own copy, so an edit never reaches the asset until it is saved.
    internal static class EndpointCopy
    {
        public static EndpointBehaviour Clone(EndpointBehaviour source)
        {
            if (source == null)
                return new EndpointBehaviour();

            var copy = new EndpointBehaviour
            {
                poiAction = source.poiAction,
                actionId = source.actionId,
                lengthEnforcementMode = source.lengthEnforcementMode,
                holdLastPose = source.holdLastPose,
            };

            SetAim(copy, source.GetLengthAim());

            var group = source.dynamicAnimationGroup ?? new DynamicAnimationGroup();
            copy.dynamicAnimationGroup = new DynamicAnimationGroup
            {
                clipSelectionMode = group.clipSelectionMode,
                rigidSets = group.rigidSets,
                layer = group.layer ?? string.Empty,
                collections = (group.collections ?? Array.Empty<DynamicAnimationSet>())
                    .Select(set => set == null ? new DynamicAnimationSet() : new DynamicAnimationSet(set.start, set.middle, set.end))
                    .ToArray(),
            };

            return copy;
        }

        public static bool Same(EndpointBehaviour a, EndpointBehaviour b)
        {
            if (a == null || b == null)
                return a == b;

            if (a.poiAction != b.poiAction || a.actionId != b.actionId || a.holdLastPose != b.holdLastPose
                || a.lengthEnforcementMode != b.lengthEnforcementMode || !SameAim(a.GetLengthAim(), b.GetLengthAim()))
                return false;

            var groupA = a.dynamicAnimationGroup;
            var groupB = b.dynamicAnimationGroup;

            if (groupA == null || groupB == null)
                return groupA == groupB;

            var setsA = groupA.collections ?? Array.Empty<DynamicAnimationSet>();
            var setsB = groupB.collections ?? Array.Empty<DynamicAnimationSet>();

            return groupA.clipSelectionMode == groupB.clipSelectionMode
                && groupA.rigidSets == groupB.rigidSets
                && (groupA.layer ?? "") == (groupB.layer ?? "")
                && setsA.Length == setsB.Length
                && setsA.Zip(setsB, SameSet).All(same => same);
        }

        public static void SetAim(EndpointBehaviour behaviour, float[] aim)
        {
            if (aim == null)
                return;

            switch (aim.Length)
            {
                case 1:
                    behaviour.SetLengthAim(aim[0]);
                    break;
                case 2:
                    behaviour.SetLengthAim(aim[0], aim[1]);
                    break;
                default:
                    behaviour.ClearSetLengthAim();
                    break;
            }
        }

        public static int SetCount(EndpointBehaviour behaviour)
        {
            return behaviour?.dynamicAnimationGroup?.collections?.Length ?? 0;
        }

        // One pass through a set, as ORDER plays it; a forced length would repeat the middle clip.
        public static List<(string part, AnimationClip clip)> PreviewClips(EndpointBehaviour behaviour, int setIndex)
        {
            var result = new List<(string, AnimationClip)>();
            var sets = behaviour?.dynamicAnimationGroup?.collections;

            if (sets == null || sets.Length == 0)
                return result;

            var set = sets[Mathf.Clamp(setIndex, 0, sets.Length - 1)];

            if (set == null)
                return result;

            if (set.start != null)
                result.Add(("Start", set.start));

            if (set.middle != null)
                result.Add(("Middle", set.middle));

            if (set.end != null)
                result.Add(("End", set.end));

            return result;
        }

        static bool SameAim(float[] a, float[] b)
        {
            var lengthA = a?.Length ?? 0;
            var lengthB = b?.Length ?? 0;

            if (lengthA != lengthB)
                return false;

            for (int i = 0; i < lengthA; i++)
            {
                if (!Mathf.Approximately(a[i], b[i]))
                    return false;
            }

            return true;
        }

        static bool SameSet(DynamicAnimationSet a, DynamicAnimationSet b)
        {
            if (a == null || b == null)
                return a == b;

            return a.start == b.start && a.middle == b.middle && a.end == b.end;
        }
    }
}
#endif

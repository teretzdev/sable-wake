using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    public static class LiveSceneComponents
    {
        public static IEnumerable<T> All<T>() where T : Behaviour
        {
            foreach (var candidate in UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None))
            {
                if (candidate != null && candidate.isActiveAndEnabled)
                    yield return candidate;
            }
        }

        // Several open scenes can each hold one of the same name, so the one nearest the caller is the one it means.
        public static T Nearest<T>(Func<T, bool> matches, Vector3 near) where T : Behaviour
        {
            T nearest = null;
            var nearestDistance = float.MaxValue;

            foreach (var candidate in All<T>())
            {
                if (!matches(candidate))
                    continue;

                var distance = (candidate.transform.position - near).sqrMagnitude;
                if (distance >= nearestDistance)
                    continue;

                nearest = candidate;
                nearestDistance = distance;
            }

            return nearest;
        }
    }
}

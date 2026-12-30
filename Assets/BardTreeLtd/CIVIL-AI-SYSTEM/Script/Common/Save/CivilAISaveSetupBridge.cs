using System;
using System.Reflection;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Save
{
    static class CivilAISaveSetupBridge
    {
        const string UtilityTypeName = "BardTreeLtd.Integrations.CivilAI.Save.CivilAISaveSetupUtility, BardTreeLtd.Integrations.CivilAI.Save";
        const string EnsureMethodName = "EnsureSaveSetup";

        static MethodInfo ensureMethod;
        static bool resolved;

        public static void EnsureSaveSetup(Component component)
        {
            if (component == null)
                return;

            var method = ResolveEnsureMethod();
            if (method == null)
                return;

            try
            {
                method.Invoke(null, new object[] { component });
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Civil AI save setup bridge failed for '{component.name}': {ex.InnerException?.Message ?? ex.Message}", component);
            }
        }

        static MethodInfo ResolveEnsureMethod()
        {
            if (resolved)
                return ensureMethod;

            resolved = true;
            var utilityType = Type.GetType(UtilityTypeName, false);
            ensureMethod = utilityType?.GetMethod(EnsureMethodName, BindingFlags.Public | BindingFlags.Static);
            return ensureMethod;
        }
    }
}

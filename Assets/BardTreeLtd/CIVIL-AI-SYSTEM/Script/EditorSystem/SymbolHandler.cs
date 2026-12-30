#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace BardTreeLtd.CivilAiSystem.EditorSystem
{
    public class SymbolHandler
    {
        string currentSymbols;
        NamedBuildTarget namedBuildTarget;

        public SymbolHandler()
        {
            GetNamedBuildTarget();
            LoadCurrentSymbols();
        }

        public NamedBuildTarget GetNamedBuildTarget()
        {
            var target = EditorUserBuildSettings.activeBuildTarget;
            var group = BuildPipeline.GetBuildTargetGroup(target);
            namedBuildTarget = NamedBuildTarget.FromBuildTargetGroup(group);

            return namedBuildTarget;
        }

        public string LoadCurrentSymbols()
        {
            string symbols = PlayerSettings.GetScriptingDefineSymbols(namedBuildTarget);
            currentSymbols = symbols;
            return symbols;
        }

        public bool UpdateSymbols(string symbols = null)
        {
            if (symbols == null)
            {
                symbols = currentSymbols;
            }

            PlayerSettings.SetScriptingDefineSymbols(namedBuildTarget, symbols);

            return true;
        }

        public bool RemoveSymbol(string toRemove)
        {
            currentSymbols = currentSymbols.Replace(toRemove + ";", "");
            currentSymbols = currentSymbols.Replace(toRemove, "");

            return true;
        }

        public bool RemoveSymbol(string[] toRemove)
        {
            foreach (var entry in toRemove)
            {
                currentSymbols = currentSymbols.Replace(entry + ";", "");
                currentSymbols = currentSymbols.Replace(entry, "");
            }

            return true;
        }

        public bool AddSymbol(string symbol)
        {
            currentSymbols += ";" + symbol;

            return true;
        }

        /// <summary>
        /// Idempotently forces <paramref name="symbol"/> present or absent and writes
        /// back only when it actually changed (so it is safe to call every domain
        /// reload without accumulating duplicates or triggering needless recompiles).
        /// Splits on ';' with a HashSet, avoiding the substring-collision hazard of
        /// RemoveSymbol. Returns true if the define set changed.
        /// </summary>
        public bool EnsureSymbol(string symbol, bool enabled)
        {
            var set = new HashSet<string>(
                (currentSymbols ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));

            bool changed = enabled ? set.Add(symbol) : set.Remove(symbol);
            if (!changed)
                return false;

            currentSymbols = string.Join(";", set);
            PlayerSettings.SetScriptingDefineSymbols(namedBuildTarget, currentSymbols);
            return true;
        }

        public bool CheckForDomain(string name)
        {
            var result = AppDomain.CurrentDomain
                .GetAssemblies();

            return AppDomain.CurrentDomain
                .GetAssemblies()
                .FirstOrDefault(t => t.FullName.Split(",")[0] == name) != null;
        }
    }
}
#endif

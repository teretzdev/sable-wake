#if UNITY_EDITOR

using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.EditorSystem
{
    /// <summary>
    /// Keeps the <c>CAS_DIALOGUE_EXISTS</c> scripting define in sync with whether the
    /// BardTreeLtd.Dialogue assembly is installed. The CivilAI↔Dialogue integration
    /// assembly is gated by <c>defineConstraints: ["CAS_DIALOGUE_EXISTS"]</c>, so it
    /// compiles only when the Dialogue module is present and stays dormant otherwise.
    ///
    /// Same mechanism as the nav-agent defines (CAS_AGENTNAV_EXISTS / CAS_ASTAR_EXISTS):
    /// detect the assembly via <see cref="SymbolHandler.CheckForDomain"/> and set the
    /// symbol. Runs on every domain reload; <see cref="SymbolHandler.EnsureSymbol"/> is
    /// idempotent, so it only writes (and triggers a recompile) when presence changes.
    /// </summary>
    public static class DialogueIntegrationSymbol
    {
        const string Symbol = "CAS_DIALOGUE_EXISTS";
        const string DialogueAssembly = "BardTreeLtd.Dialogue";

        [InitializeOnLoadMethod]
        static void Sync()
        {
            var handler = new SymbolHandler();
            handler.EnsureSymbol(Symbol, handler.CheckForDomain(DialogueAssembly));
        }
    }
}

#endif

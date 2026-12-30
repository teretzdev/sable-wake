using UnityEngine;

public static class CivilAIModuleRegistrarRegistration
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterRuntime()
    {
        Register();
    }

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    private static void RegisterEditor()
    {
        Register();
    }
#endif

    private static void Register()
    {
        BardTreeLtd.Shared.Module.ModuleRegistrarCatalog.Register(() => new CivilAIModuleRegistrar());
    }
}

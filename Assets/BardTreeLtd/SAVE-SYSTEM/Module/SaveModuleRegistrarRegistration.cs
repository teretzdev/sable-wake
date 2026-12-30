using UnityEngine;

namespace BardTreeLtd.SaveSystem.Module
{
    public static class SaveModuleRegistrarRegistration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterRuntime()
        {
            Register();
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        static void RegisterEditor()
        {
            Register();
        }
#endif

        static void Register()
        {
            BardTreeLtd.Shared.Module.ModuleRegistrarCatalog.Register(() => new SaveModuleRegistrar());
        }
    }
}

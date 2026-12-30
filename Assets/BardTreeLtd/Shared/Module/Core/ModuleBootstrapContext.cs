using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public sealed class ModuleBootstrapContext
    {
        public ModuleBootstrapContext(GameObject bootstrapRoot)
        {
            BootstrapRoot = bootstrapRoot;
        }

        public GameObject BootstrapRoot { get; }

        public T GetOrAddComponent<T>() where T : Component
        {
            return BootstrapRoot != null ? BootstrapRoot.GetOrAddComponent<T>() : null;
        }
    }
}

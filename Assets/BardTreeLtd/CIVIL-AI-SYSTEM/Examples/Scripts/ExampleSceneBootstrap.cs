using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples
{
    [DefaultExecutionOrder(-100)]
    public sealed class ExampleSceneBootstrap : MonoBehaviour
    {
        void Awake()
        {
            ApplyRepositoryOverride();

            var initializer = ModuleInitializer.Instance;
            if (initializer != null && !ModuleInitializer.IsInitialized())
                initializer.InitializeModules();
        }

        void OnDestroy()
        {
            // Clear so the override cannot leak into a scene loaded afterwards. In the
            // editor domain reload resets these per Play; this covers a built player.
            CivilAIModule.WorkRepositoryOverride = null;
            CivilAIModule.NeedRepositoryOverride = null;
            CivilAIModule.ReactiveRepositoryOverride = null;
        }

        // Applies the scene's ExampleBehaviourRepositoryOverride (if any) to the module
        // before it initialises, so each example scene self-selects its recommended
        // behaviour trees without touching the global Module Settings asset.
        void ApplyRepositoryOverride()
        {
            var over = GetComponent<ExampleBehaviourRepositoryOverride>();
            if (over == null)
                over = FindAnyObjectByType<ExampleBehaviourRepositoryOverride>();
            if (over == null)
                return;

            if (!string.IsNullOrEmpty(over.WorkRepository))
                CivilAIModule.WorkRepositoryOverride = over.WorkRepository;
            if (!string.IsNullOrEmpty(over.NeedRepository))
                CivilAIModule.NeedRepositoryOverride = over.NeedRepository;
            if (!string.IsNullOrEmpty(over.ReactiveRepository))
                CivilAIModule.ReactiveRepositoryOverride = over.ReactiveRepository;
        }
    }
}

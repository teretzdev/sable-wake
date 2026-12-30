using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples
{
    /// <summary>
    /// Declares the behaviour-tree repositories an example scene is designed to run
    /// with, so the scene is self-contained and does not rely on whatever is set in
    /// the global Module Settings. <see cref="ExampleSceneBootstrap"/> reads this and
    /// applies it for the lifetime of the scene, without ever writing to the settings
    /// asset. Leave a field blank to fall back to the global Module Settings value.
    /// </summary>
    /// <remarks>
    /// The repository values are the folder addresses under
    /// <c>Resources/CIVIL-AI-SYSTEM/BehaviourTree/Work</c> (and <c>/Need</c>) that the
    /// module loads by name. The custom inspector offers a dropdown of the installed
    /// repositories so this reads like choosing a reference rather than typing a string.
    /// </remarks>
    public sealed class ExampleBehaviourRepositoryOverride : MonoBehaviour
    {
        [Tooltip("Work behaviour repository this scene should use. Blank = use the global Module Settings value.")]
        [SerializeField] string workRepository = string.Empty;

        [Tooltip("Need behaviour repository this scene should use. Blank = use the global Module Settings value.")]
        [SerializeField] string needRepository = string.Empty;

        [Tooltip("Reactive behaviour repository this scene should use. Blank = use the global Module Settings value.")]
        [SerializeField] string reactiveRepository = string.Empty;

        public string WorkRepository => workRepository;
        public string NeedRepository => needRepository;
        public string ReactiveRepository => reactiveRepository;

        public void SetRepositories(string work, string need, string reactive = null)
        {
            workRepository = work ?? string.Empty;
            needRepository = need ?? string.Empty;
            reactiveRepository = reactive ?? string.Empty;
        }
    }
}

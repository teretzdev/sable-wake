using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Bark;
using BardTreeLtd.DialogueSystem.Conversation.Policy;
using BardTreeLtd.DialogueSystem.DialogueCamera;
using BardTreeLtd.DialogueSystem.Settings;
using BardTreeLtd.DialogueSystem.Staging;
using BardTreeLtd.DialogueSystem.Token;
using BardTreeLtd.DialogueSystem.UI.Runtime;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public sealed class CivilAIDialogueIntegrationRegistrar : IModuleRegistrar
    {
    public string ModuleId => ModuleIdentifier.CivilAIDialogueIntegration;

    public int Order => 300;

    public IModule RuntimeModule => null;

    private DialogueBarkPresentationService _barkPresentation;

    public void Register(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        var stagingDefaults = registry.TryGet<StagingDefaults>() ?? new StagingDefaults();
        var staging = new CivilConversationStagingService(stagingDefaults);
        registry.TryRegisterSingleton<IConversationStagingService>(ModuleId, staging);
        var approach = registry.TryGet<ConversationApproachSettings>() ?? new ConversationApproachSettings();
        registry.RegisterMulti<IConversationAgentControlPolicy>(ModuleId, new CivilConversationAgentControlPolicy(approach));
        registry.RegisterMulti<IDialogueFramingSubjectProvider>(ModuleId, new CivilItemFramingSubjectProvider());
        registry.RegisterMulti<ITokenResolver>(ModuleId, new CivilAgentTokenResolver("speaker", isSpeaker: true));
        registry.RegisterMulti<ITokenResolver>(ModuleId, new CivilAgentTokenResolver("other", isSpeaker: false));

        // Registered during Register so it holds the slot before Civil AI offers its own presenter in Initialize.
        _barkPresentation = new DialogueBarkPresentationService(() => registry.TryGet<IOverheadDialogueTextService>());
        registry.TryRegisterSingleton<IBarkPresentationService>(ModuleId, _barkPresentation);
    }

    public void Initialize(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        var driver = context?.GetOrAddComponent<BarkOverheadTextDriver>();
        if (driver != null)
            driver.Presentation = _barkPresentation;
    }

    public void Shutdown(IServiceRegistry registry, ModuleBootstrapContext context)
    {
        _barkPresentation?.CancelAll();
    }
}
}

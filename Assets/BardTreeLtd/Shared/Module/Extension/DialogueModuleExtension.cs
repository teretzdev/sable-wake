using System;

namespace BardTreeLtd.Shared.Module
{
    public class DialogueModuleExtension : IModuleExtension
    {
        public string ExtensionId => "Dialogue.VoiceOver";
        
        public void Initialize(IModuleContext context)
        {
            context.Log($"Initializing Dialogue Voice Over extension", LogLevel.Info);
            
            context.RegisterService(new VoiceOverService());
        }
        
        public void Shutdown()
        {
        }
    }

    public class VoiceOverService
    {
        public void PlayVoiceOver(string clipName)
        {
        }
        
        public void StopVoiceOver()
        {
        }
    }
}
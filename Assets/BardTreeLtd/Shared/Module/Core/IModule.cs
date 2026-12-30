using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public interface IModule
    {
        string ModuleId { get; }
        string ModuleName { get; }
        string Version { get; }
        ModuleStatus Status { get; }
        
        void Initialize(IModuleContext context);
        void Shutdown();
        void OnUpdate(float deltaTime);
        void OnFixedUpdate(float fixedDeltaTime);
        
        IEnumerable<string> GetRequiredModules();
        IEnumerable<string> GetOptionalModules();
    }
}
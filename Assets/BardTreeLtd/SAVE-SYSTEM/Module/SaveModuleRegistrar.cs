using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.SaveSystem.Module
{
    public sealed class SaveModuleRegistrar : IModuleRegistrar
    {
        readonly SaveModule runtimeModule = new SaveModule();

        public string ModuleId => ModuleIdentifier.Save;

        public int Order => 50;

        public IModule RuntimeModule => runtimeModule;

        public void Register(IServiceRegistry registry, ModuleBootstrapContext context)
        {
        }

        public void Initialize(IServiceRegistry registry, ModuleBootstrapContext context)
        {
        }

        public void Shutdown(IServiceRegistry registry, ModuleBootstrapContext context)
        {
        }
    }
}

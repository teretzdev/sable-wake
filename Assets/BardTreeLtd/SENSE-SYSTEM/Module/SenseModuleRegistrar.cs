using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.SenseSystem
{
    public sealed class SenseModuleRegistrar : IModuleRegistrar
    {
        public string ModuleId => ModuleIdentifier.Sense;

        public int Order => 150;

        public IModule RuntimeModule => null;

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

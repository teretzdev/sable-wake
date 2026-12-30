using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.Shared.Module
{
    public sealed class SharedModuleRegistrar : IModuleRegistrar
    {
        public string ModuleId => ModuleIdentifier.Shared;

        public int Order => 0;

        public IModule RuntimeModule => null;

        public void Register(IServiceRegistry registry, ModuleBootstrapContext context)
        {
            var scopeRegistry = registry.TryGet<IBlackboardScopeRegistry>();
            if (scopeRegistry == null)
            {
                scopeRegistry = new BlackboardScopeRegistry();
                registry.RegisterSingleton<IBlackboardScopeRegistry>(ModuleId, scopeRegistry);
            }

            scopeRegistry.Register(ModuleId, BlackboardScope.Agent);
        }

        public void Initialize(IServiceRegistry registry, ModuleBootstrapContext context)
        {
            EnumeratorService.GameObject = context?.BootstrapRoot;
        }

        public void Shutdown(IServiceRegistry registry, ModuleBootstrapContext context)
        {
        }
    }
}

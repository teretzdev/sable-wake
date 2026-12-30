namespace BardTreeLtd.Shared.Module
{
    public interface IModuleRegistrar
    {
        string ModuleId { get; }
        int Order { get; }
        IModule RuntimeModule { get; }
        void Register(IServiceRegistry registry, ModuleBootstrapContext context);
        void Initialize(IServiceRegistry registry, ModuleBootstrapContext context);
        void Shutdown(IServiceRegistry registry, ModuleBootstrapContext context);
    }
}

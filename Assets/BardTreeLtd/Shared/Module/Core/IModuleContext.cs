namespace BardTreeLtd.Shared.Module
{
    public interface IModuleContext
    {
        T GetService<T>() where T : class;
        void RegisterService<T>(T service) where T : class;
        ModuleConfig GetModuleConfig(string moduleId);
        void Log(string message, LogLevel level = LogLevel.Info);
    }
}

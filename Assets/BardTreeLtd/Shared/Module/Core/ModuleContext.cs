using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleContext : IModuleContext
    {
        private readonly IServiceLocator _serviceLocator;
        private readonly IServiceRegistry _serviceRegistry;
        private readonly ModuleConfigRepository _configRepository;

        public ModuleContext(ModuleRegistry registry, IServiceLocator serviceLocator, ModuleConfigRepository configRepository)
        {
            _serviceLocator = serviceLocator;
            _serviceRegistry = serviceLocator as IServiceRegistry;
            _configRepository = configRepository;
        }

        public T GetService<T>() where T : class
        {
            return _serviceLocator.GetService<T>();
        }

        public void RegisterService<T>(T service) where T : class
        {
            if (_serviceRegistry != null)
            {
                _serviceRegistry.TryRegisterSingleton(ModuleIdentifier.Shared, service);
                return;
            }

            _serviceLocator.RegisterService(service);
        }

        public ModuleConfig GetModuleConfig(string moduleId)
        {
            return _configRepository?.LoadConfig(moduleId);
        }

        public void Log(string message, LogLevel level = LogLevel.Info)
        {
            Debug.Log($"[{level}] {message}");
        }
    }
}

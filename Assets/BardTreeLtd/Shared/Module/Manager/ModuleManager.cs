using System.Collections.Generic;
using System.Threading.Tasks;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleManager
    {
        private readonly ModuleRegistry _registry;
        private readonly ServiceLocator _serviceLocator;

        public ModuleManager(ModuleRegistry registry, ServiceLocator serviceLocator)
        {
            _registry = registry;
            _serviceLocator = serviceLocator;
        }

        public T GetService<T>() where T : class
        {
            return _serviceLocator.GetService<T>();
        }

        public T GetModule<T>(string moduleId) where T : class, IModule
        {
            return _registry.GetModule(moduleId) as T;
        }

        public bool HasModule(string moduleId)
        {
            return _registry.HasModule(moduleId);
        }

        public bool IsInitialized()
        {
            return _registry != null && _serviceLocator != null;
        }

        public Task ShutdownAsync()
        {
            _registry?.ShutdownAllModules();
            _serviceLocator?.ClearAllServices();
            return Task.CompletedTask;
        }

        public void Update(float deltaTime)
        {
            foreach (var module in _registry.GetAllModules())
            {
                if (module.Status == ModuleStatus.Ready)
                {
                    module.OnUpdate(deltaTime);
                }
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            foreach (var module in _registry.GetAllModules())
            {
                if (module.Status == ModuleStatus.Ready)
                {
                    module.OnFixedUpdate(fixedDeltaTime);
                }
            }
        }

        public Task ReloadAllAsync(bool discoverModules = false)
        {
            _registry.ShutdownAllModules();
            return Task.CompletedTask;
        }
    }
}

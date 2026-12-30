using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Module
{
     public class ModuleRegistry
    {
        private readonly Dictionary<string, IModule> _modules = new();
        private readonly ModuleConfigRepository _configRepository;

        public ModuleRegistry(ModuleConfigRepository configRepository)
        {
            _configRepository = configRepository;
        }
        
        public void RegisterModule(IModule module)
        {
            if (module == null)
            {
                throw new ArgumentNullException(nameof(module));
            }
            
            string moduleId = ModuleIdentifier.Normalize(module.ModuleId);
            
            if (_modules.ContainsKey(moduleId))
            {
                throw new InvalidOperationException($"Module with ID '{moduleId}' is already registered.");
            }
            
            _modules[moduleId] = module;
        }
        
        public bool UnregisterModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            if (_modules.TryGetValue(moduleId, out var module))
            {
                if (module.Status != ModuleStatus.Uninitialized)
                {
                    module.Shutdown();
                    return true;
                }
                _modules.Remove(moduleId);
            }

            return false;
        }
        
        public IModule GetModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            return _modules.TryGetValue(moduleId, out var module) ? module : null;
        }
        
        public IEnumerable<IModule> GetAllModules()
        {
            return _modules.Values;
        }
        
        public IEnumerable<string> GetModuleDependencies(string moduleId)
        {
            if (!_modules.TryGetValue(moduleId, out var module))
            {
                return Enumerable.Empty<string>();
            }
            
            return module.GetRequiredModules().Concat(module.GetOptionalModules());
        }
        
        public bool HasModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            return _modules.ContainsKey(moduleId);
        }
        
        public void InitializeAllModules(IModuleContext context, Func<IModule, bool> shouldInitialize = null)
        {
            foreach (var module in _modules.Values)
            {
                if (module.Status == ModuleStatus.Uninitialized && (shouldInitialize == null || shouldInitialize(module)))
                {
                    module.Initialize(context);
                }
            }
        }
        
        public void ShutdownAllModules()
        {
            foreach (var module in _modules.Values.Reverse())
            {
                module.Shutdown();
            }
        }
    }
}

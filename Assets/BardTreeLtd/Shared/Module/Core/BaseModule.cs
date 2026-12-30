using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Module
{
    public abstract class BaseModule : IModule
    {
        public string ModuleId { get; protected set; }
        public string ModuleName { get; protected set; }
        public string Version { get; protected set; }
        public ModuleStatus Status { get; private set; }
        
        protected IModuleContext _context;
        protected HashSet<string> _dependencies = new();
        
        public BaseModule(string moduleId, string moduleName, string version)
        {
            ModuleId = moduleId;
            ModuleName = moduleName;
            Version = version;
        }
        
        public virtual void OnUpdate(float deltaTime)
        {
        }
        
        public virtual void OnFixedUpdate(float fixedDeltaTime)
        {
        }
        
        public virtual IEnumerable<string> GetRequiredModules()
        {
            return _dependencies;
        }
        
        public virtual IEnumerable<string> GetOptionalModules()
        {
            return Enumerable.Empty<string>();
        }
        
        protected void RegisterService<T>(T service) where T : class
        {
            _context.RegisterService(service);
        }
        
        protected T GetService<T>() where T : class
        {
            return _context.GetService<T>();
        }
        
        protected T GetModuleSettings<T>() where T : class
        {
            return ModuleSettingsLoader.GetModuleSettings(ModuleId) as T;
        }
        
        protected void SetStatus(ModuleStatus status)
        {
            Status = status;
        }
        
        protected void AddRequiredModule(string moduleId)
        {
            _dependencies.Add(moduleId);
        }
        
        public void Initialize(IModuleContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            
            if (Status != ModuleStatus.Uninitialized)
            {
                return;
            }
            
            Status = ModuleStatus.Initializing;
            _context = context;
            
            try
            {
                InitializeInternal(context);
                Status = ModuleStatus.Ready;
            }
            catch (Exception)
            {
                Status = ModuleStatus.Error;
                throw;
            }
        }
        
        protected abstract void InitializeInternal(IModuleContext context);
        
        public void Shutdown()
        {
            if (Status == ModuleStatus.Uninitialized || Status == ModuleStatus.Error)
            {
                return;
            }
            
            Status = ModuleStatus.Uninitialized;
            
            try
            {
                ShutdownInternal();
            }
            catch (Exception)
            {
            }
            finally
            {
                _context = null;
            }
        }
        
        protected virtual void ShutdownInternal()
        {
        }
    }
}

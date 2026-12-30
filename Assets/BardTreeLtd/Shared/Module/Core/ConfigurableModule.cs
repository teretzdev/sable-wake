using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public abstract class ConfigurableModule : BaseModule
    {
        protected ModuleConfig _moduleConfig;
        
        public ConfigurableModule(string moduleId, string moduleName, string version) 
            : base(moduleId, moduleName, version)
        {
        }
        
        public ModuleConfig GetModuleConfig()
        {
            return _moduleConfig;
        }

        public void PrepareForLookup(IModuleContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            _context = context;
            LoadModuleConfig();
        }
        
       protected void LoadModuleConfig()
            {
                _moduleConfig = _context.GetModuleConfig(ModuleId);
                
                if (_moduleConfig == null)
                {
                    _moduleConfig = CreateDefaultConfig();
                }
            }
        
 
        
        protected virtual ModuleConfig CreateDefaultConfig()
        {
            var moduleSettings = ScriptableObject.CreateInstance<ModuleSettings>();
            moduleSettings.Version = new ModuleVersion
            {
                Major = 1,
                Minor = 0,
                Patch = 0
            };
            moduleSettings.ModuleName = ModuleName;
            moduleSettings.ModuleConfiguration = new Dictionary<string, object>();

            return new ModuleConfig
            {
                ModuleId = ModuleId,
                ModuleName = ModuleName,
                Version = new ModuleVersion
                {
                    Major = 1,
                    Minor = 0,
                    Patch = 0
                },
                Enabled = true,
                Priority = ModulePriority.Normal,
                AutoLoad = true,
                DebugMode = false,
                Settings = new Dictionary<string, object>(),
                ModuleSettings = moduleSettings
            };
        }
    }
}

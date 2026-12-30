using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.MyModule
{
    /// <summary>
    /// Template for a new module in the BardTreeLtd system.
    /// Follow this structure to create a new optional module.
    /// </summary>
    public class MyModule : ConfigurableModule
    {
        /// <summary>
        /// Constructor - Initialize module ID, name, and version
        /// </summary>
        public MyModule() 
            : base("MyModule", "My Module", "1.0.0")
        {
        }
        
        /// <summary>
        /// Initialize the module - register services and configure
        /// </summary>
        protected override void InitializeInternal(IModuleContext context)
        {
            LoadModuleConfig();
            
            // Log module initialization
            _context.Log($"Initializing {ModuleName} Module v{Version}", LogLevel.Info);
            
            try
            {
                // TODO: Register your services here
                // example: RegisterService(new MyService());
                
                // TODO: Initialize any required modules if needed
                // example: var requiredModule = context.GetService<IMyRequiredModule>();
                
                context.Log($"{ModuleName} Module initialized successfully", LogLevel.Info);
            }
            catch (Exception ex)
            {
                context.Log($"Error initializing {ModuleName} Module: {ex.Message}", LogLevel.Error);
                throw;
            }
        }
        
        /// <summary>
        /// Shutdown the module - clean up resources
        /// </summary>
        protected override void ShutdownInternal()
        {
            _context.Log($"Shutting down {ModuleName} Module", LogLevel.Info);
            
            // TODO: Clean up your services
            // example: UnregisterService(myService);
        }
        
        /// <summary>
        /// Required modules that must be initialized before this module
        /// </summary>
        public override IEnumerable<string> GetRequiredModules()
        {
            return Enumerable.Empty<string>();
        }
        
        /// <summary>
        /// Optional modules that can be initialized if available
        /// </summary>
        public override IEnumerable<string> GetOptionalModules()
        {
            return Enumerable.Empty<string>();
        }
    }
    
    /// <summary>
    /// Module settings - define your module-specific configuration
    /// Save this as a ScriptableObject in Assets/BardTreeLtd/MyModule/Settings/
    /// </summary>
    public class MyModuleSettings : ScriptableObject, IModuleSettings
    {
        public string ModuleId { get; } = "MyModule";
        public int SettingsVersion { get; } = 1;
        public IModuleLoaderSettings LoaderSettings { get; private set; }
        
        // TODO: Add your module-specific settings here
        // public float SomeSetting { get; set; }
        // public bool AnotherSetting { get; set; }
        
        /// <summary>
        /// Validate module settings
        /// </summary>
        public void Validate()
        {
            // TODO: Add validation logic
            // Example: if (SomeSetting < 0) Debug.LogError("SomeSetting must be >= 0");
        }
        
        /// <summary>
        /// Get module setting by property name using reflection
        /// </summary>
        public T GetProperty<T>(string propertyName)
        {
            // TODO: Implement property access
            return default(T);
        }
        
        /// <summary>
        /// Set module setting by property name using reflection
        /// </summary>
        public void SetProperty(string propertyName, object value)
        {
            // TODO: Implement property setter
        }
        
        /// <summary>
        /// Create default settings
        /// </summary>
        public static MyModuleSettings CreateDefault()
        {
            var settings = ScriptableObject.CreateInstance<MyModuleSettings>();
            
            // TODO: Set default values
            
            return settings;
        }
    }
    
    /// <summary>
    /// Module Assembly Definition (MyModule.asmdef)
    /// Create this file in the same directory as your module
    /// </summary>
    /*
    {
        "name": "BardTreeLtd.MyModule",
        "references": [
            "BardTreeLtd.Shared.Module"
        ],
        "includePlatforms": [],
        "excludePlatforms": [],
        "allowUnsafeCode": false,
        "overrideReferences": false,
        "precompiledReferences": [],
        "autoReferenced": true,
        "defineConstraints": [],
        "versionDefines": [],
        "noEngineReferences": false
    }
    */
}

using System;

namespace BardTreeLtd.Shared.Module
{
    public interface IModuleSettings
    {
        string ModuleId { get; }
        int SettingsVersion { get; }
        IModuleLoaderSettings LoaderSettings { get; }
        
        void Validate();
        
        T GetProperty<T>(string propertyName);
        
        void SetProperty(string propertyName, object value);
    }
}
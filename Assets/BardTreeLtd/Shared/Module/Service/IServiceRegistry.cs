using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public interface IServiceRegistry : IServiceLocator
    {
        void RegisterSingleton<T>(string ownerModuleId, T service) where T : class;
        bool TryRegisterSingleton<T>(string ownerModuleId, T service) where T : class;
        bool RegisterFallback<T>(string ownerModuleId, T service) where T : class;
        void RegisterMulti<T>(string ownerModuleId, T service) where T : class;
        T TryGet<T>() where T : class;
        T GetRequired<T>() where T : class;
        IReadOnlyList<T> GetAll<T>() where T : class;
        bool IsRegistered(Type serviceType);
    }
}

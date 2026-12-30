using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public interface IServiceLocator
    {
        T GetService<T>() where T : class;
        void RegisterService<T>(T service) where T : class;
        bool HasService<T>();
        void UnregisterService<T>();
        void ClearAllServices();
    }
}
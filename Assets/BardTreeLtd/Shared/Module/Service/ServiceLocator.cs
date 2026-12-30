using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public class ServiceLocator : IServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();
        private static readonly Dictionary<Type, Action<object>> _serviceChangedHandlers = new();
        
        public T GetService<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var service) && service != null)
            {
                return (T)service;
            }
            
            throw new InvalidOperationException($"Service of type {typeof(T)} not found in ServiceLocator.");
        }
        
        public void RegisterService<T>(T service) where T : class
        {
            if (service == null) return;
            
            Type serviceType = typeof(T);
            object previousService = _services.ContainsKey(serviceType) ? _services[serviceType] : null;
            
            _services[serviceType] = service;
            
            if (_serviceChangedHandlers.ContainsKey(serviceType))
            {
                _serviceChangedHandlers[serviceType]?.Invoke(service);
            }
        }
        
        public bool HasService<T>()
        {
            return _services.ContainsKey(typeof(T)) && _services[typeof(T)] != null;
        }
        
        public void UnregisterService<T>()
        {
            Type serviceType = typeof(T);
            _services.Remove(serviceType);

            if (_serviceChangedHandlers.ContainsKey(serviceType))
            {
                _serviceChangedHandlers[serviceType]?.Invoke(null);
            }
        }

        public void UnregisterServiceInstance(object service)
        {
            if (service == null) return;

            Type serviceType = service.GetType();
            _services.Remove(serviceType);

            if (_serviceChangedHandlers.ContainsKey(serviceType))
            {
                _serviceChangedHandlers[serviceType]?.Invoke(null);
            }
        }

        public static void UnregisterServiceInstanceStatic(object service)
        {
            if (service == null)
            {
                return;
            }

            Type serviceType = service.GetType();
            _services.Remove(serviceType);

            if (_serviceChangedHandlers.ContainsKey(serviceType))
            {
                _serviceChangedHandlers[serviceType]?.Invoke(null);
            }
        }
        
        public void ClearAllServices()
        {
            foreach (Type serviceType in _services.Keys)
            {
                _serviceChangedHandlers.TryGetValue(serviceType, out var handler);
                _serviceChangedHandlers.Remove(serviceType);
                
                if (handler != null)
                {
                    handler?.Invoke(null);
                }
            }
            
            _services.Clear();
        }
        
        public static void RegisterServiceChangedHandler<T>(Action<object> handler)
        {
            if (handler == null) return;
            
            Type serviceType = typeof(T);
            _serviceChangedHandlers[serviceType] = handler;
        }
        
        public static void UnregisterServiceChangedHandler<T>()
        {
            Type serviceType = typeof(T);
            _serviceChangedHandlers.Remove(serviceType);
        }
        
        public static void Reset()
        {
            _services.Clear();
            _serviceChangedHandlers.Clear();
        }
    }
}

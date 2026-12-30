using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Module
{
    public class ServiceRegistry : IServiceRegistry
    {
        private readonly Dictionary<Type, ServiceRegistration> _singletons = new();
        private readonly Dictionary<Type, List<ServiceRegistration>> _multiServices = new();

        public T GetService<T>() where T : class
        {
            return GetRequired<T>();
        }

        public T TryGet<T>() where T : class
        {
            if (_singletons.TryGetValue(typeof(T), out var registration))
            {
                return registration.Instance as T;
            }

            return null;
        }

        public T GetRequired<T>() where T : class
        {
            var service = TryGet<T>();
            if (service != null)
            {
                return service;
            }

            throw new InvalidOperationException($"Service of type {typeof(T)} is not registered.");
        }

        public IReadOnlyList<T> GetAll<T>() where T : class
        {
            if (!_multiServices.TryGetValue(typeof(T), out var registrations))
            {
                return Array.Empty<T>();
            }

            return registrations
                .Select(entry => entry.Instance)
                .OfType<T>()
                .ToArray();
        }

        public void RegisterService<T>(T service) where T : class
        {
            RegisterSingleton(typeof(T).FullName ?? typeof(T).Name, service);
        }

        public void RegisterSingleton<T>(string ownerModuleId, T service) where T : class
        {
            if (!TryRegisterSingleton(ownerModuleId, service))
            {
                var serviceType = typeof(T);
                var existing = _singletons[serviceType];
                throw new InvalidOperationException(
                    $"Canonical service '{serviceType.FullName}' is already registered by '{existing.OwnerModuleId}'.");
            }
        }

        public bool TryRegisterSingleton<T>(string ownerModuleId, T service) where T : class
        {
            if (service == null)
            {
                return false;
            }

            var serviceType = typeof(T);
            if (_singletons.ContainsKey(serviceType))
            {
                return false;
            }

            _singletons[serviceType] = new ServiceRegistration(ownerModuleId, service, ServiceRegistrationKind.Singleton);
            return true;
        }

        public bool RegisterFallback<T>(string ownerModuleId, T service) where T : class
        {
            if (service == null)
            {
                return false;
            }

            var serviceType = typeof(T);
            if (_singletons.ContainsKey(serviceType))
            {
                return false;
            }

            _singletons[serviceType] = new ServiceRegistration(ownerModuleId, service, ServiceRegistrationKind.Fallback);
            return true;
        }

        public void RegisterMulti<T>(string ownerModuleId, T service) where T : class
        {
            if (service == null)
            {
                return;
            }

            var serviceType = typeof(T);
            if (!_multiServices.TryGetValue(serviceType, out var registrations))
            {
                registrations = new List<ServiceRegistration>();
                _multiServices[serviceType] = registrations;
            }

            registrations.Add(new ServiceRegistration(ownerModuleId, service, ServiceRegistrationKind.Multi));
        }

        public bool HasService<T>()
        {
            return _singletons.ContainsKey(typeof(T));
        }

        public bool IsRegistered(Type serviceType)
        {
            return _singletons.ContainsKey(serviceType) || _multiServices.ContainsKey(serviceType);
        }

        public void UnregisterService<T>()
        {
            var serviceType = typeof(T);
            _singletons.Remove(serviceType);
            _multiServices.Remove(serviceType);
        }

        public void ClearAllServices()
        {
            _singletons.Clear();
            _multiServices.Clear();
        }

        private sealed class ServiceRegistration
        {
            public ServiceRegistration(string ownerModuleId, object instance, ServiceRegistrationKind kind)
            {
                OwnerModuleId = string.IsNullOrWhiteSpace(ownerModuleId) ? ModuleIdentifier.Shared : ownerModuleId;
                Instance = instance;
                Kind = kind;
            }

            public string OwnerModuleId { get; }
            public object Instance { get; }
            public ServiceRegistrationKind Kind { get; }
        }

        private enum ServiceRegistrationKind
        {
            Singleton,
            Fallback,
            Multi,
        }
    }
}

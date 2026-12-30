#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Module
{
    internal static class EditorModuleServiceRegistry
    {
        private static IServiceRegistry _serviceRegistry;

        public static T GetService<T>() where T : class
        {
            EnsureInitialized();
            return _serviceRegistry?.TryGet<T>();
        }

        private static void EnsureInitialized()
        {
            if (_serviceRegistry != null)
            {
                return;
            }

            _serviceRegistry = new ServiceRegistry();

            var registrars = new List<IModuleRegistrar>
            {
                new SharedModuleRegistrar()
            };

            registrars.AddRange(ModuleRegistrarCatalog.CreateAll());

            var context = new ModuleBootstrapContext(null);
            foreach (var registrar in registrars.OrderBy(entry => entry.Order))
            {
                registrar.Register(_serviceRegistry, context);
            }
        }
    }
}
#endif

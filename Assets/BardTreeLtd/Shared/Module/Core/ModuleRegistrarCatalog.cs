using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Module
{
    public static class ModuleRegistrarCatalog
    {
        private static readonly List<Func<IModuleRegistrar>> Factories = new();

        public static void Register(Func<IModuleRegistrar> factory)
        {
            if (factory == null)
            {
                return;
            }

            var sample = factory.Invoke();
            if (sample == null)
            {
                return;
            }

            if (Factories.Any(existing => existing.Invoke()?.ModuleId == sample.ModuleId))
            {
                return;
            }

            Factories.Add(factory);
        }

        public static IEnumerable<IModuleRegistrar> CreateAll()
        {
            foreach (var factory in Factories)
            {
                var registrar = factory?.Invoke();
                if (registrar != null)
                {
                    yield return registrar;
                }
            }
        }
    }
}

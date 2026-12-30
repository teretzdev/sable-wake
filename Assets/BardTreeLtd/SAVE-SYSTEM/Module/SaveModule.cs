using BardTreeLtd.Shared.Module;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.SaveSystem.Module
{
    public sealed class SaveModule : ConfigurableModule
    {
        public SaveModule()
            : base(ModuleIdentifier.Save, "Save System", "1.0.0")
        {
        }

        protected override void InitializeInternal(IModuleContext context)
        {
            LoadModuleConfig();
            context.Log($"Initializing Save Module v{Version}", LogLevel.Info);
        }

        protected override void ShutdownInternal()
        {
            _context.Log("Shutting down Save Module", LogLevel.Info);
        }

        public override IEnumerable<string> GetRequiredModules()
        {
            return Enumerable.Empty<string>();
        }

        public override IEnumerable<string> GetOptionalModules()
        {
            return Enumerable.Empty<string>();
        }
    }
}

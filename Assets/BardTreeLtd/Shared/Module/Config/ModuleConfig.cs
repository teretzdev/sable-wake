using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleConfig
    {
        public string ModuleId { get; set; }
        public string ModuleName { get; set; }
        public ModuleVersion Version { get; set; }
        public Dictionary<string, object> Settings { get; set; }
        public bool Enabled { get; set; }
        public ModulePriority Priority { get; set; }
        public bool AutoLoad { get; set; }
        public bool DebugMode { get; set; }
        public ModuleSettings ModuleSettings { get; set; }
    }
}
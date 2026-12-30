using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleSettings : ScriptableObject
    {
        public ModuleVersion Version { get; set; }
        public string ModuleName { get; set; }
        public Dictionary<string, object> ModuleConfiguration { get; set; }
        public List<string> RequiredModules { get; set; } = new List<string>();
        public List<string> OptionalModules { get; set; } = new List<string>();
    }
}

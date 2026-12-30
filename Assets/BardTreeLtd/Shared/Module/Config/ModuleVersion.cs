using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleVersion
    {
        public int Major { get; set; }
        public int Minor { get; set; }
        public int Patch { get; set; }
        
        public override string ToString() => $"{Major}.{Minor}.{Patch}";
        
        public static ModuleVersion Parse(string versionString)
        {
            try
            {
                var parts = versionString.Split('.');
                return new ModuleVersion
                {
                    Major = int.Parse(parts[0]),
                    Minor = parts.Length > 1 ? int.Parse(parts[1]) : 0,
                    Patch = parts.Length > 2 ? int.Parse(parts[2]) : 0
                };
            }
            catch
            {
                return new ModuleVersion { Major = 1, Minor = 0, Patch = 0 };
            }
        }
    }
}
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class SettingsLoader
    {
        public static string GetVersion(string moduleId = null)
        {
            return ModuleSettingsLoader.GetModuleVersion(moduleId ?? ModuleIdentifier.Shared);
        }

        public static string GetModuleSettingsLocation(string moduleId = null)
        {
            return ModuleSettingsLoader.GetModuleSettingsLocation(moduleId ?? ModuleIdentifier.Shared);
        }

        public static IModuleSettings GetModuleSettings(string moduleId = null)
        {
            return ModuleSettingsLoader.GetModuleSettings(moduleId ?? ModuleIdentifier.Shared);
        }
    }
}

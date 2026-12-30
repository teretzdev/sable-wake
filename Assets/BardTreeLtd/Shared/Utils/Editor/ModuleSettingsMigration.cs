using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public static class ModuleSettingsMigration
    {
        public static void MigrateSettingsLoaderToModuleSettingsLoader()
        {
            ModuleSettingsLoader.ClearCache();
            Debug.Log("ModuleSettingsLoader cache cleared. Migration complete.");
        }

        public static string GetModuleVersion(string moduleId)
        {
            return ModuleSettingsLoader.GetModuleVersion(moduleId);
        }

        public static string GetModuleSettingsLocation(string moduleId)
        {
            return ModuleSettingsLoader.GetModuleSettingsLocation(moduleId);
        }

        public static IModuleSettings GetModuleSettings(string moduleId)
        {
            return ModuleSettingsLoader.GetModuleSettings(moduleId);
        }
    }
}
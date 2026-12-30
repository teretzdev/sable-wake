using System;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public static class ModuleSettingsLoader
    {
        private static readonly Dictionary<string, ModuleConfig> _loadedConfigs = new();
        private static readonly Dictionary<string, IModuleSettings> _cachedSettings = new();
        private static ModuleConfigRepository _configRepository;

        private static ModuleConfigRepository ConfigRepository => _configRepository ??= CreateConfigRepository();

        public static string GetModuleVersion(string moduleId)
        {
            return GetModuleConfig(moduleId)?.Version.ToString() ?? "Unknown";
        }

        public static string GetModuleSettingsLocation(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);

            return FindSettings(moduleId).path ?? $"BardTreeLtd/{moduleId}/Settings/Default";
        }

        public static IModuleSettings GetModuleSettings(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);

            if (_cachedSettings.TryGetValue(moduleId, out var cachedSettings))
            {
                return cachedSettings;
            }

            ModuleConfig config = GetModuleConfig(moduleId);
            if (config == null)
            {
                return LoadDefaultSettings(moduleId);
            }

            var settingsResult = FindSettings(moduleId);
            IModuleSettings settings = settingsResult.settings;

            if (settings == null)
            {
                return LoadDefaultSettings(moduleId);
            }

            _cachedSettings[moduleId] = settings;
            return settings;
        }

        public static ModuleConfig GetModuleConfig(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);

            if (_loadedConfigs.TryGetValue(moduleId, out var config))
            {
                return config;
            }

            config = ConfigRepository.LoadConfig(moduleId);
            if (config != null)
            {
                _loadedConfigs[moduleId] = config;
            }

            return config;
        }

        public static void LoadModuleConfig(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = ConfigRepository.LoadConfig(moduleId);
            if (config != null)
            {
                _loadedConfigs[moduleId] = config;
            }
        }

        public static void SaveModuleConfig(ModuleConfig config)
        {
            if (config != null)
            {
                config.ModuleId = ModuleIdentifier.Normalize(config.ModuleId);
            }

            ConfigRepository.SaveConfig(config);
            if (config != null)
            {
                _loadedConfigs[config.ModuleId] = config;
            }
        }

        public static void ClearCache()
        {
            _loadedConfigs.Clear();
            _cachedSettings.Clear();
        }

        private static IModuleSettings LoadDefaultSettings(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);

            var settings = FindSettings(moduleId).settings;
            if (settings != null)
            {
                _cachedSettings[moduleId] = settings;
                return settings;
            }

            Debug.LogError($"[ModuleSettingsLoader] Could not find default settings for module: {moduleId}");
            return null;
        }

        private static (string path, IModuleSettings settings) FindSettings(string moduleId)
        {
            foreach (var candidate in GetCandidateSettingsPaths(moduleId))
            {
                var settingsObject = Resources.Load<ScriptableObject>(candidate);
                if (settingsObject is IModuleSettings settings)
                {
                    return (candidate, settings);
                }
            }

            return (null, null);
        }

        private static IEnumerable<string> GetCandidateSettingsPaths(string moduleId)
        {
            foreach (var candidate in GetModuleRootCandidateSettingsPaths(moduleId))
            {
                yield return candidate;
            }

            yield return $"BardTreeLtd/{moduleId}/Settings/Default";
        }

        private static IEnumerable<string> GetModuleRootCandidateSettingsPaths(string moduleId)
        {
            switch (moduleId)
            {
                case ModuleIdentifier.CivilAI:
                    yield return "CIVIL-AI-SYSTEM/System/ModuleSettings";
                    break;
                case ModuleIdentifier.Dialogue:
                    yield return "DIALOGUE-SYSTEM/System/ModuleSettings";
                    yield return "DIALOGUE-SYSTEM/System/DialgoueSystemSettings";
                    break;
                case ModuleIdentifier.Save:
                    yield return "SAVE-SYSTEM/System/ModuleSettings";
                    break;
            }
        }
        
        public static void RegisterModule(IModuleSettings settings)
        {
            if (settings == null)
            {
                return;
            }
            
            string moduleId = ModuleIdentifier.Normalize(settings.ModuleId);
            _cachedSettings[moduleId] = settings;
        }

        public static void InitializeModule(string moduleId, string moduleName, string version, bool enabled = true, ModulePriority priority = ModulePriority.Normal)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = GetModuleConfig(moduleId) ?? new ModuleConfig
            {
                ModuleId = moduleId,
                ModuleName = moduleName,
                Version = ModuleVersion.Parse(version),
                Enabled = enabled,
                Priority = priority
            };

            if (!string.IsNullOrEmpty(moduleName))
            {
                config.ModuleName = moduleName;
            }

            if (config.Version == null)
            {
                config.Version = new ModuleVersion { Major = 1, Minor = 0, Patch = 0 };
            }

            SaveModuleConfig(config);
            LoadModuleConfig(moduleId);

            IModuleSettings settings = GetModuleSettings(moduleId);
            if (settings != null)
            {
                settings.Validate();
            }
        }

        public static void UpdateModuleConfig(string moduleId, Action<ModuleConfig> updateAction)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = GetModuleConfig(moduleId);
            if (config == null)
            {
                Debug.LogWarning($"[ModuleSettingsLoader] Module config not found for: {moduleId}");
                return;
            }

            updateAction?.Invoke(config);
            SaveModuleConfig(config);
        }

        public static bool IsModuleEnabled(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = GetModuleConfig(moduleId);
            return config != null && config.Enabled;
        }

        public static void EnableModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            UpdateModuleConfig(moduleId, config => config.Enabled = true);
        }

        public static void DisableModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            UpdateModuleConfig(moduleId, config => config.Enabled = false);
        }

        private static ModuleConfigRepository CreateConfigRepository()
        {
            return new ModuleConfigRepository(Application.persistentDataPath + "/ModuleConfigs");
        }
    }
}

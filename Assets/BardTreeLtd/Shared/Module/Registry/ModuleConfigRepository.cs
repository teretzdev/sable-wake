using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleConfigRepository
    {
        private readonly string _configPath;
        private readonly Dictionary<string, ModuleConfig> _configCache = new();
        private ModuleDiscoveryConfig _discoveryConfig;

        public ModuleConfigRepository(string configPath)
        {
            _configPath = configPath;
            _discoveryConfig = LoadDiscoveryConfig();
        }

        public ModuleConfig LoadConfig(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            if (string.IsNullOrWhiteSpace(moduleId))
            {
                return null;
            }

            if (_configCache.TryGetValue(moduleId, out var cachedConfig))
            {
                return cachedConfig;
            }

            string configFilePath = Path.Combine(_configPath, $"{moduleId}.json");

            if (!File.Exists(configFilePath))
            {
                return null;
            }

            string json = File.ReadAllText(configFilePath);
            var config = JsonUtility.FromJson<ModuleConfig>(json);
            if (config != null)
            {
                _configCache[moduleId] = config;
            }

            return config;
        }

        public void SaveConfig(ModuleConfig config)
        {
            if (config == null) return;

            config.ModuleId = ModuleIdentifier.Normalize(config.ModuleId);

            Directory.CreateDirectory(_configPath);
            string configFilePath = Path.Combine(_configPath, $"{config.ModuleId}.json");

            string json = JsonUtility.ToJson(config, true);
            File.WriteAllText(configFilePath, json);
            _configCache[config.ModuleId] = config;
        }

        public List<ModuleConfig> LoadAllConfigs()
        {
            var configs = new List<ModuleConfig>();

            if (!Directory.Exists(_configPath))
            {
                return configs;
            }

            string[] jsonFiles = Directory.GetFiles(_configPath, "*.json");

            foreach (string jsonFile in jsonFiles)
            {
                try
                {
                    string json = File.ReadAllText(jsonFile);
                    ModuleConfig config = JsonUtility.FromJson<ModuleConfig>(json);
                    if (config != null)
                    {
                        configs.Add(config);
                    }
                }
                catch (System.Exception)
                {
                }
            }

            return configs;
        }

        public void DeleteConfig(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            string configFilePath = Path.Combine(_configPath, $"{moduleId}.json");

            if (File.Exists(configFilePath))
            {
                File.Delete(configFilePath);
            }

            _configCache.Remove(moduleId);
        }

        public ModuleConfig CreateDefaultConfig(string moduleId, string moduleName, string version)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            var moduleSettings = ScriptableObject.CreateInstance<ModuleSettings>();
            moduleSettings.Version = new ModuleVersion
            {
                Major = 1,
                Minor = 0,
                Patch = 0
            };
            moduleSettings.ModuleName = moduleName;
            moduleSettings.ModuleConfiguration = new Dictionary<string, object>();

            return new ModuleConfig
            {
                ModuleId = moduleId,
                ModuleName = moduleName,
                Version = ModuleVersion.Parse(version),
                Enabled = true,
                Priority = ModulePriority.Normal,
                AutoLoad = true,
                DebugMode = false,
                Settings = new Dictionary<string, object>(),
                ModuleSettings = moduleSettings
            };
        }

        public ModuleDiscoveryConfig LoadDiscoveryConfig()
        {
            if (_discoveryConfig != null)
            {
                return _discoveryConfig;
            }

            string configPath = Path.Combine(_configPath, "DiscoveryConfig.json");

            if (!File.Exists(configPath))
            {
                _discoveryConfig = new ModuleDiscoveryConfig
                {
                    ModuleRootPath = SharedPaths.BardTreeLtdAssetRoot
                };

                Directory.CreateDirectory(_configPath);
                var defaultConfig = JsonUtility.ToJson(_discoveryConfig, true);
                File.WriteAllText(configPath, defaultConfig);
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(configPath);
                    _discoveryConfig = JsonUtility.FromJson<ModuleDiscoveryConfig>(json);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error loading discovery config: {ex.Message}");
                    _discoveryConfig = new ModuleDiscoveryConfig
                    {
                        ModuleRootPath = SharedPaths.BardTreeLtdAssetRoot
                    };
                }
            }

            return _discoveryConfig;
        }

        public void SaveDiscoveryConfig(ModuleDiscoveryConfig config)
        {
            _discoveryConfig = config;

            string configPath = Path.Combine(_configPath, "DiscoveryConfig.json");
            Directory.CreateDirectory(_configPath);

            string json = JsonUtility.ToJson(config, true);
            File.WriteAllText(configPath, json);
        }

        public List<ModuleConfig> DiscoverAllModules()
        {
            var discoveredModules = new List<ModuleConfig>();
            var discoveryConfig = LoadDiscoveryConfig();

            if (!Directory.Exists(discoveryConfig.ModuleRootPath))
            {
                return discoveredModules;
            }

            string[] jsonFiles;
            if (string.IsNullOrEmpty(discoveryConfig.ModuleExtensionPattern))
            {
                jsonFiles = Directory.GetFiles(_configPath, "*.json");
            }
            else
            {
                jsonFiles = Directory.GetFiles(
                    _configPath,
                    discoveryConfig.ModuleExtensionPattern.Replace("*.json", "*.json")
                );
            }

            foreach (string jsonFile in jsonFiles)
            {
                try
                {
                    string json = File.ReadAllText(jsonFile);
                    var config = JsonUtility.FromJson<ModuleConfig>(json);
                    if (config != null)
                    {
                        discoveredModules.Add(config);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error loading module config from {jsonFile}: {ex.Message}");
                }
            }

            return discoveredModules;
        }

        public bool ValidateModuleConfig(ModuleConfig config)
        {
            if (config == null)
            {
                Debug.LogError("Module config is null");
                return false;
            }

            if (string.IsNullOrEmpty(config.ModuleId))
            {
                Debug.LogError("Module config missing ModuleId");
                return false;
            }

            if (string.IsNullOrEmpty(config.ModuleName))
            {
                Debug.LogWarning($"Module config missing ModuleName for {config.ModuleId}");
            }

            if (config.Version == null)
            {
                Debug.LogError($"Module config missing Version for {config.ModuleId}");
                return false;
            }

            if (config.Settings == null)
            {
                config.Settings = new Dictionary<string, object>();
            }

            if (config.ModuleSettings == null)
            {
                config.ModuleSettings = ScriptableObject.CreateInstance<ModuleSettings>();
            }

            config.ModuleSettings.RequiredModules ??= new List<string>();
            config.ModuleSettings.OptionalModules ??= new List<string>();
            config.ModuleSettings.ModuleConfiguration ??= new Dictionary<string, object>();

            return true;
        }

        public List<string> GetModuleDependencies(string moduleId)
        {
            var dependencies = new List<string>();

            if (!string.IsNullOrEmpty(moduleId))
            {
                moduleId = ModuleIdentifier.Normalize(moduleId);
                var config = LoadConfig(moduleId);
                if (config != null)
                {
                    var requiredModules = config.ModuleSettings?.RequiredModules;
                    if (requiredModules != null && requiredModules.Count > 0)
                    {
                        dependencies.AddRange(requiredModules);
                    }

                    var optionalModules = config.ModuleSettings?.OptionalModules;
                    if (optionalModules != null && optionalModules.Count > 0)
                    {
                        dependencies.AddRange(optionalModules);
                    }
                }
            }

            return dependencies;
        }

        public void UpdateModuleConfig(string moduleId, Action<ModuleConfig> updateAction)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = LoadConfig(moduleId);
            if (config == null)
            {
                Debug.LogWarning($"Module config not found for: {moduleId}");
                return;
            }

            updateAction?.Invoke(config);
            SaveConfig(config);
        }

        public bool IsModuleEnabled(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            ModuleConfig config = LoadConfig(moduleId);
            return config != null && config.Enabled;
        }

        public void EnableModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            UpdateModuleConfig(moduleId, config => config.Enabled = true);
        }

        public void DisableModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            UpdateModuleConfig(moduleId, config => config.Enabled = false);
        }

        public bool HasModuleConfig(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            return LoadConfig(moduleId) != null;
        }
    }
}

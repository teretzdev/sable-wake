using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.Shared.Module
{
    public class BardTreeModuleBootstrap : MonoBehaviour
    {
        [SerializeField] private bool _autoInitialize = true;
        [SerializeField] private bool _autoShutdown = true;

        private readonly List<IModuleRegistrar> _registrars = new();
        private readonly Dictionary<string, IModule> _runtimeModules = new();
        private ModuleRegistry _moduleRegistry;
        private ModuleConfigRepository _configRepository;
        private IServiceRegistry _serviceRegistry;
        private ModuleBootstrapContext _context;
        private ModuleContext _moduleContext;

        public static BardTreeModuleBootstrap Instance { get; private set; }

        public IServiceRegistry ServiceRegistry => _serviceRegistry;

        public bool IsInitialized { get; private set; }

        public T GetModule<T>(string moduleId) where T : class, IModule
        {
            return GetModule(moduleId) as T;
        }

        public IModule GetModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            if (string.IsNullOrWhiteSpace(moduleId))
            {
                return null;
            }

            return _runtimeModules.TryGetValue(moduleId, out var module) ? module : null;
        }

        public bool HasModule(string moduleId)
        {
            moduleId = ModuleIdentifier.Normalize(moduleId);
            return !string.IsNullOrWhiteSpace(moduleId) && _runtimeModules.ContainsKey(moduleId);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (_autoInitialize)
            {
                Initialize();
            }
        }

        private void OnDestroy()
        {
            if (_autoShutdown)
            {
                Shutdown();
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void RegisterRegistrar(IModuleRegistrar registrar)
        {
            if (registrar == null)
            {
                return;
            }

            if (_registrars.Any(existing => existing.ModuleId == registrar.ModuleId))
            {
                return;
            }

            _registrars.Add(registrar);
        }

        public void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            _registrars.Clear();
            _runtimeModules.Clear();
            _configRepository = new ModuleConfigRepository(SharedPaths.SharedModuleConfigDirectory);
            _moduleRegistry = new ModuleRegistry(_configRepository);
            _serviceRegistry = new ServiceRegistry();
            _context = new ModuleBootstrapContext(gameObject);
            _moduleContext = new ModuleContext(_moduleRegistry, _serviceRegistry, _configRepository);

            RegisterBuiltinRegistrars();

            foreach (var registrar in _registrars)
            {
                if (registrar.RuntimeModule == null)
                {
                    continue;
                }

                _runtimeModules[ModuleIdentifier.Normalize(registrar.ModuleId)] = registrar.RuntimeModule;
                RegisterRuntimeModuleForLookup(registrar.RuntimeModule);
            }

            foreach (var registrar in _registrars.OrderBy(entry => entry.Order))
            {
                registrar.Register(_serviceRegistry, _context);
            }

            _moduleRegistry.InitializeAllModules(_moduleContext, ShouldAutoLoadModule);

            foreach (var registrar in _registrars.OrderBy(entry => entry.Order))
            {
                registrar.Initialize(_serviceRegistry, _context);
            }

            IsInitialized = true;
        }

        public void Shutdown()
        {
            if (!IsInitialized)
            {
                return;
            }

            foreach (var registrar in _registrars.OrderByDescending(entry => entry.Order))
            {
                try
                {
                    registrar.Shutdown(_serviceRegistry, _context);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to shutdown registrar '{registrar.ModuleId}': {ex.Message}");
                }
            }

            _runtimeModules.Clear();
            _moduleContext = null;
            _moduleRegistry = null;
            _configRepository = null;
            _serviceRegistry?.ClearAllServices();
            _context = null;
            _serviceRegistry = null;
            IsInitialized = false;
        }

        private void RegisterBuiltinRegistrars()
        {
            RegisterRegistrar(new SharedModuleRegistrar());

            foreach (var registrar in ModuleRegistrarCatalog.CreateAll())
            {
                RegisterRegistrar(registrar);
            }
        }

        private bool ShouldAutoLoadModule(IModule module)
        {
            if (module == null)
            {
                return false;
            }

            var config = _configRepository?.LoadConfig(module.ModuleId);
            return config == null || (config.Enabled && config.AutoLoad);
        }

        private void RegisterRuntimeModuleForLookup(IModule runtimeModule)
        {
            if (runtimeModule == null)
            {
                return;
            }

            if (!_moduleRegistry.HasModule(runtimeModule.ModuleId))
            {
                _moduleRegistry.RegisterModule(runtimeModule);
            }

            if (runtimeModule is ConfigurableModule configurableModule)
            {
                configurableModule.PrepareForLookup(_moduleContext);
            }
        }
    }
}

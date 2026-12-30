using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Task = System.Threading.Tasks.Task;

namespace BardTreeLtd.Shared.Module
{
    public class ModuleInitializer : MonoBehaviour
    {
        public const string SceneObjectName = "CIVIL-AI-SYSTEM - Module";

        [SerializeField] private ModuleConfigRepository _configRepository;
        [SerializeField] private bool _autoInitialize = true;
        [SerializeField] private bool _autoShutdown = true;
        
        private ModuleRegistry _moduleRegistry;
        private ModuleManager _moduleManager;
        private ServiceLocator _serviceLocator;
        
        private static ModuleInitializer _instance;
        private static bool _applicationIsQuitting;

        public static ModuleInitializer Instance
        {
            get
            {
                // The latch is set by OnApplicationQuit and never cleared, because clearing it lives
                // in Awake() and this getter returns before anything can create the host that would
                // run Awake(). Exiting Play Mode does not reload the domain, so the flag survives
                // back into Edit Mode and strands every edit-mode caller on a null Instance until
                // the next recompile. Honour it only while actually playing -- Application.isPlaying
                // is still true throughout OnApplicationQuit and OnDestroy, so the original intent
                // (don't resurrect the singleton during shutdown) is preserved.
                if (_applicationIsQuitting && Application.isPlaying)
                {
                    return null;
                }

                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<ModuleInitializer>();
                    if (_instance == null)
                    {
                        var go = new GameObject(SceneObjectName);
                        _instance = go.AddComponent<ModuleInitializer>();
                    }
                }
                return _instance;
            }
        }
        
        public static T GetService<T>() where T : class
        {
            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null && bootstrap.IsInitialized)
            {
                return bootstrap.ServiceRegistry.TryGet<T>();
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return EditorModuleServiceRegistry.GetService<T>();
            }
#endif

            var instance = Instance;
            if (instance == null) return default;
            var moduleManager = instance.GetModuleManager();
            return moduleManager != null ? moduleManager.GetService<T>() : null;
        }
        
        public static T GetModule<T>(string moduleId) where T : class, IModule
        {
            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null && bootstrap.IsInitialized)
            {
                return bootstrap.GetModule<T>(moduleId);
            }

            var instance = Instance;
            if (instance == null) return null;
            var moduleManager = instance.GetModuleManager();
            return moduleManager != null ? moduleManager.GetModule<T>(moduleId) : null;
        }
        
        public static bool HasModule(string moduleId)
        {
            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null && bootstrap.IsInitialized)
            {
                return bootstrap.HasModule(moduleId);
            }

            var instance = Instance;
            if (instance == null) return false;
            var moduleManager = instance.GetModuleManager();
            return moduleManager != null && moduleManager.HasModule(moduleId);
        }
        
        public static bool IsInitialized()
        {
            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null && bootstrap.IsInitialized)
            {
                return true;
            }

            var instance = Instance;
            if (instance == null) return false;
            var moduleManager = instance.GetModuleManager();
            return moduleManager != null && moduleManager.IsInitialized();
        }
        
        private void Awake()
        {
            _applicationIsQuitting = false;

            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }
        
        private void Start()
        {
            if (_autoInitialize)
            {
                InitializeModules();
            }
        }
        
        private void Update()
        {
            if (_moduleManager != null)
            {
                _moduleManager.Update(Time.deltaTime);
                _moduleManager.FixedUpdate(Time.fixedDeltaTime);
            }
        }
        
        private void OnDestroy()
        {
            if (_autoShutdown && _moduleManager != null)
            {
                ShutdownModules();
            }
        }
        
        public async void InitializeModules()
        {
            var bootstrap = GetOrCreateBootstrap();
            if (bootstrap != null)
            {
                bootstrap.Initialize();
                return;
            }

            if (_moduleRegistry != null && _moduleManager != null)
            {
                return;
            }

            Debug.Log("Initializing Module System");

            _serviceLocator = new ServiceLocator();
            _moduleRegistry = new ModuleRegistry(new ModuleConfigRepository(SharedPaths.SharedModuleConfigDirectory));
            _moduleManager = new ModuleManager(_moduleRegistry, _serviceLocator);

            Debug.Log("Module System initialized successfully");
        }
        
        private async void ShutdownModules()
        {
            Debug.Log("Shutting down Module System");

            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null && bootstrap.IsInitialized)
            {
                bootstrap.Shutdown();
                return;
            }
            
            if (_moduleManager != null)
            {
                await _moduleManager.ShutdownAsync();
            }
            
            if (_serviceLocator != null)
            {
                _serviceLocator.ClearAllServices();
            }
            
            _moduleRegistry = null;
            _moduleManager = null;
            _serviceLocator = null;
            
            Debug.Log("Module System shutdown completed");
        }
        
        public ModuleRegistry GetModuleRegistry()
        {
            return _moduleRegistry;
        }
        
        public ModuleManager GetModuleManager()
        {
            return _moduleManager;
        }
        
        public ServiceLocator GetServiceLocator()
        {
            return _serviceLocator;
        }

        private BardTreeModuleBootstrap GetOrCreateBootstrap()
        {
            var bootstrap = BardTreeModuleBootstrap.Instance;
            if (bootstrap != null)
            {
                return bootstrap;
            }

            var bootstrapObject = new GameObject("BardTreeModuleBootstrap");
            return bootstrapObject.AddComponent<BardTreeModuleBootstrap>();
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace LLMController.Junkyard
{
    /// <summary>
    /// Runtime scene chain: Junkyard -> Garage (warehouse_garages) -> Arena (arena_a) -> Raids (Raid).
    /// Persists across scenes (DontDestroyOnLoad). Advances via ContextMenu hooks.
    /// </summary>
    public class JunkyardSceneChain : MonoBehaviour
    {
        public static JunkyardSceneChain Instance { get; private set; }

        [Header("Chain Scenes (additive load order)")]
        [SerializeField] private string garageScene = "warehouse_garages";
        [SerializeField] private string arenaScene = "arena_a";
        [SerializeField] private string raidScene = "Raid";

        private bool _garageLoaded = false;
        private bool _arenaLoaded = false;
        private bool _raidLoaded = false;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[JunkyardSceneChain] Chain manager active. Junkyard -> Garage -> Arena -> Raids");
        }

        protected void OnDestroy()
        {
            Instance = (Instance == this) ? null : Instance;
        }

        [ContextMenu("Advance to Garage")]
        public void AdvanceToGarage()
        {
            if (_garageLoaded) return;
            _garageLoaded = true;
            StartCoroutine(LoadChainScene(garageScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Garage loaded.");
            }));
        }

        [ContextMenu("Advance to Arena")]
        public void AdvanceToArena()
        {
            if (_arenaLoaded) return;
            _arenaLoaded = true;
            StartCoroutine(LoadChainScene(arenaScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Arena loaded.");
            }));
        }

        [ContextMenu("Advance to Raids")]
        public void AdvanceToRaids()
        {
            if (_raidLoaded) return;
            _raidLoaded = true;
            StartCoroutine(LoadChainScene(raidScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Raids loaded. Chain complete.");
            }));
        }

        private IEnumerator LoadChainScene(string sceneName, Action onComplete)
        {
            if (!SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                while (!op.isDone)
                    yield return null;
            }
            onComplete?.Invoke();
        }
    }
}

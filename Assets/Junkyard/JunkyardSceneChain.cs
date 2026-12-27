using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using LLMController.Arena;

namespace LLMController.Junkyard
{
    /// <summary>
    /// Runtime scene chain: Junkyard -> Garage (warehouse_garages) -> Arena (arena_a) -> Raids (Raid).
    /// Persists across scenes (DontDestroyOnLoad). Advances:
    ///   - Junkyard -> Garage  : via JunkyardManager.EndRun() (gate closes at 10:00 / exit truck)
    ///   - Garage  -> Arena    : manual via ContextMenu "Advance to Arena" (Garage completion TBD)
    ///   - Arena   -> Raids    : via ArenaMatchManager.OnPhaseChanged (Victory)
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
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[JunkyardSceneChain] Chain manager active. Junkyard -> Garage -> Arena -> Raids");
        }

        protected void OnDestroy()
        {
            UnsubscribeArena();
        }

        // ---- Junkyard -> Garage (called by JunkyardManager.EndRun) ----

        [ContextMenu("Advance to Garage")]
        public void AdvanceToGarage()
        {
            if (_garageLoaded) return;
            _garageLoaded = true;
            StartCoroutine(LoadChainScene(garageScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Garage loaded. Chain: Junkyard -> Garage -> Arena -> Raids");
            }));
        }

        // ---- Garage -> Arena (manual trigger; wire Garage completion here) ----

        [ContextMenu("Advance to Arena")]
        public void AdvanceToArena()
        {
            if (_arenaLoaded) return;
            _arenaLoaded = true;
            StartCoroutine(LoadChainScene(arenaScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Arena loaded. Chain: Junkyard -> Garage -> Arena");
                SubscribeArena();
            }));
        }

        // ---- Arena -> Raids (on Victory) ----

        [ContextMenu("Advance to Raids")]
        public void AdvanceToRaids()
        {
            if (_raidLoaded) return;
            _raidLoaded = true;
            StartCoroutine(LoadChainScene(raidScene, () =>
            {
                Debug.Log("[JunkyardSceneChain] Raids loaded. Chain complete: Junkyard -> Garage -> Arena -> Raids");
            }));
        }

        private void SubscribeArena()
        {
            UnsubscribeArena();
            var arena = FindObjectOfType<ArenaMatchManager>();
            if (arena != null)
            {
                arena.OnPhaseChanged += OnArenaPhaseChanged;
                Debug.Log("[JunkyardSceneChain] Subscribed to ArenaMatchManager.OnPhaseChanged");
            }
        }

        private void UnsubscribeArena()
        {
            var arena = FindObjectOfType<ArenaMatchManager>();
            if (arena != null)
                arena.OnPhaseChanged -= OnArenaPhaseChanged;
        }

        private void OnArenaPhaseChanged(MatchPhase phase)
        {
            if (phase == MatchPhase.Victory && !_raidLoaded)
            {
                Debug.Log("[JunkyardSceneChain] Arena Victory — advancing to Raids.");
                AdvanceToRaids();
            }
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
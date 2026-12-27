// METADATA file_path: `Assets/Junkyard/JunkyardManager.cs`
// Junkyard manager: 10-min timer, 6 sections x 8 nodes, bag (8 slots), crusher,
// scavengers (placeholder), exit truck hold (5s), gate closes at 10:00.
using System.Collections.Generic;
using UnityEngine;

namespace LLMController.Junkyard
{
    public class JunkyardManager : MonoBehaviour
    {
        public static JunkyardManager Instance { get; private set; }

        [Header("Run")]
        [Tooltip("design doc: 10-minute run")]
        public float runSeconds = 600f;
        [Tooltip("seconds remaining — read-only")]
        [ReadOnly] public float timeRemaining;

        [Header("Bag — design doc: 8 base slots")]
        public int bagTotalSlots = 8;
        [ReadOnly] public int bagUsedSlots;

        [Header("Sections — 6 sections x 8 junk nodes")]
        public int sectionCount = 6;
        public int nodesPerSection = 8;
        public List<JunkNode> nodes = new();

        [Header("Crusher")]
        [Tooltip("design doc: sweeps sections 1->6 ~every 90s per section")]
        public float crusherIntervalSeconds = 90f;
        [Tooltip("10s horn/light warning, 3s slam")]
        public float crusherWarnSeconds = 10f;
        public float crusherSlamSeconds = 3f;
        [ReadOnly] public int crusherSection = 1;

        [Header("Scavengers")]
        [Tooltip("design doc: 2 per section in sections 3-6 (8 total), 60 HP, 3 m/s")]
        public int scavengerCountPerSection = 2;
        public GameObject scavengerPrefab;

        [Header("Exit Truck")]
        [Tooltip("design doc: 5s hold on F at exit truck")]
        public float exitHoldSeconds = 5f;
        [Tooltip("60s HUD warning before gate closes")]
        public float exitWarningSeconds = 60f;
        public Transform exitTruck;
        public Collider exitTrigger;

        [Header("References")]
        public JunkyardHUD hud;

        float crusherTimer;
        bool crusherWarning;
        float crusherWarnTimer;
        bool runEnded;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            timeRemaining = runSeconds;
            bagUsedSlots = 0;
            if (hud == null) hud = FindFirstObjectByType<JunkyardHUD>();
            hud?.SetBag(bagUsedSlots, bagTotalSlots);
            hud?.SetTimer(timeRemaining);

            // Ensure a scene-chain object exists so Junkyard -> Garage -> Arena -> Raids works.
            if (JunkyardSceneChain.Instance == null)
            {
                var chainGo = new GameObject("JunkyardSceneChain");
                chainGo.AddComponent<JunkyardSceneChain>();
                Debug.Log("[JunkyardManager] Auto-created JunkyardSceneChain.");
            }
        }

        void Update()
        {
            if (runEnded) return;

            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0f) { timeRemaining = 0f; EndRun(false); }
            hud?.SetTimer(timeRemaining);

            CrusherTick();
            ExitTick();
        }

        // ---- Bag ----
        public bool TryAddToBag(int slots)
        {
            if (bagUsedSlots + slots > bagTotalSlots) return false;
            bagUsedSlots += slots;
            hud?.SetBag(bagUsedSlots, bagTotalSlots);
            return true;
        }

        public void FreeBagSlots(int slots) { bagUsedSlots = Mathf.Max(0, bagUsedSlots - slots); hud?.SetBag(bagUsedSlots, bagTotalSlots); }

        // ---- Loot ----
        public void AddScrap(int amount)
        {
            // scrap tracked externally by player wallet; here just log
            Debug.Log($"[JunkyardManager] +{amount} scrap");
        }

        public void AddPart(string part) { Debug.Log($"[JunkyardManager] +{part}"); }
        public void AddItem(string item, int qty) { Debug.Log($"[JunkyardManager] +{qty}x {item}"); }

        // ---- Crusher ----
        void CrusherTick()
        {
            crusherTimer -= Time.deltaTime;
            if (crusherTimer <= 0f)
            {
                crusherTimer = crusherIntervalSeconds;
                crusherSection = (crusherSection % sectionCount) + 1;
                crusherWarning = true;
                crusherWarnTimer = crusherWarnSeconds;
                hud?.ShowMessage($"CRUSHER WARNING — section {crusherSection}, slam in {crusherWarnSeconds}s");
                Debug.Log($"[JunkyardManager] Crusher warned: section {crusherSection}");
            }

            if (crusherWarning)
            {
                crusherWarnTimer -= Time.deltaTime;
                if (crusherWarnTimer <= 0f)
                {
                    crusherWarning = false;
                    DoCrusherSlam(crusherSection);
                }
            }
        }

        void DoCrusherSlam(int section)
        {
            hud?.ShowMessage($"CRUSHER SLAM — section {crusherSection}");
            Debug.Log($"[JunkyardManager] Crusher slam: section {section}");
            // Placeholder: destroy/damage nodes in this section
            foreach (var n in nodes)
            {
                if (n != null && n.GetComponentInChildren<JunkyardSectionTag>() != null
                    && n.GetComponentInChildren<JunkyardSectionTag>().section == section && !n.salvaged)
                {
                    // crusher sweeps — unsalvaged junk in section is crushed
                    n.gameObject.SetActive(false);
                }
            }
        }

        // ---- Exit Truck ----
        void ExitTick()
        {
            if (exitTruck == null || exitTrigger == null) return;

            // 60s warning
            if (timeRemaining <= exitWarningSeconds && timeRemaining > exitWarningSeconds - 1f)
                hud?.ShowMessage("EXIT TRUCK — gate closes at 10:00. Get to the truck.");
        }

        void OnDrawGizmosSelected()
        {
            if (exitTruck != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(exitTruck.position, 2f);
            }
        }

        void EndRun(bool escaped)
        {
            runEnded = true;
            string msg = escaped ? "ESCAPED — run complete." : "TIME UP — gate closed.";
            hud?.ShowMessage(msg, 8f);
            Debug.Log($"[JunkyardManager] Run ended: {msg}");
            // Advance chain: Junkyard -> Garage (warehouse_garages)
            JunkyardSceneChain.Instance?.AdvanceToGarage();
        }
    }

    // Marker so the crusher knows which section a node belongs to.
    public class JunkyardSectionTag : MonoBehaviour { public int section; }

    [System.AttributeUsage(System.AttributeTargets.Field)]
    public class ReadOnlyAttribute : PropertyAttribute {}
}

// METADATA file_path: `Assets/Junkyard/JunkNode.cs`
// Junkyard junk / wreck node. Interactable: hold F for 2.5s to salvage.
// Junk node = 2 bag slots, wreck node = 4 bag slots. Moving >0.5 m/s cancels hold.
using UnityEngine;

namespace LLMController.Junkyard
{
    public enum JunkNodeKind { Junk, Wreck }

    public class JunkNode : MonoBehaviour
    {
        [Header("Node")]
        public JunkNodeKind kind = JunkNodeKind.Junk;
        [Tooltip("design doc: junk=2 slots, wreck=4 slots")]
        public int slotCost => kind == JunkNodeKind.Wreck ? 4 : 2;

        [Header("Salvage")]
        [Tooltip("design doc: 2.5s hold on F")]
        public float salvageHoldSeconds = 2.5f;
        [Tooltip("design doc: moving >0.5 m/s cancels")]
        public float holdCancelSpeed = 0.5f;

        [Header("Loot — design doc tables")]
        public int scrapMin = 100, scrapMax = 200;
        [Range(0f,1f)] public float commonPartChance = 0.20f;
        [Range(0f,1f)] public float fuelCellChance = 0.20f;
        [Range(0f,1f)] public float keyCardChance = 0.05f;

        [Header("Visuals")]
        public Renderer highlightRenderer;
        public Color highlightColor = Color.yellow;

        internal bool salvaged;
        float holdTimer;
        JunkyardPilot pilotHolding;
        Color originalColor;

        void Start()
        {
            if (highlightRenderer != null)
                originalColor = highlightRenderer.material.color;
        }

        void OnTriggerEnter(Collider other)
        {
            var p = other.GetComponentInParent<JunkyardPilot>();
            if (p != null) pilotHolding = p;
        }

        void OnTriggerExit(Collider other)
        {
            var p = other.GetComponentInParent<JunkyardPilot>();
            if (p != null && pilotHolding == p) pilotHolding = null;
        }

        void Update()
        {
            if (salvaged || pilotHolding == null) return;

            bool holdingF = Input.GetKey(KeyCode.F);
            bool movingTooFast = pilotHolding.IsMovingFast();

            if (holdingF && !movingTooFast)
            {
                holdTimer += Time.deltaTime;
                if (highlightRenderer != null)
                    highlightRenderer.material.color = Color.Lerp(originalColor, highlightColor, holdTimer / salvageHoldSeconds);

                if (holdTimer >= salvageHoldSeconds) AttemptSalvage();
            }
            else
            {
                holdTimer = 0f;
                if (highlightRenderer != null)
                    highlightRenderer.material.color = originalColor;
            }
        }

        void AttemptSalvage()
        {
            var manager = JunkyardManager.Instance;
            if (manager == null)
            {
                Debug.LogWarning("[JunkNode] No JunkyardManager in scene.");
                return;
            }
            if (!manager.TryAddToBag(slotCost))
            {
                manager.hud.ShowMessage("BAG FULL — free slots first.");
                return;
            }

            salvaged = true;
            holdTimer = 0f;
            if (highlightRenderer != null)
                highlightRenderer.material.color = Color.gray;

            // Roll loot per design doc tables
            int scrap = Random.Range(scrapMin, scrapMax + 1);
            manager.AddScrap(scrap);

            var roll = Random.value;
            if (roll < commonPartChance) manager.AddPart("Common Part");
            else if (roll < commonPartChance + fuelCellChance) manager.AddItem("Fuel Cell", 1);
            else if (roll < commonPartChance + fuelCellChance + keyCardChance) manager.AddItem("Key Card", 1);

            manager.hud.ShowMessage(kind == JunkNodeKind.Wreck ? "Wreck salvaged." : "Junk salvaged.");
            Debug.Log($"[JunkNode] Salvaged {kind}: +{scrap} scrap, {slotCost} bag slots used.");
            gameObject.SetActive(false);
        }
    }
}

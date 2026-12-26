// Runs the Junkyard scene at runtime: input, player capsule, junk nodes, scavengers, crusher,
// camera and the HUD. The rules live in JunkyardModel (plain C#).
// Keys (guess, see planning/32-decisions-log.md): WASD move, hold F to salvage, hold E at the truck
// to leave, left mouse or Space to fire, Enter starts a new run after the run ends.
// There are no cheat keys (Junkyard.md test 10).

using Breachline.Rules;
using Breachline.UI;
using Breachline.World;
using UnityEngine;

namespace Breachline.Junkyard
{
    [RequireComponent(typeof(CharacterController))]
    public class JunkyardRunController : MonoBehaviour
    {
        public Transform cameraTransform;
        public JunkyardHud hud;

        // Scene objects (set by JunkyardSceneBuilder).
        public GameObject[] nodeObjects = new GameObject[0];
        public GameObject[] scavengerObjects = new GameObject[0];
        public Transform crusher;
        public Renderer crusherRenderer;
        public Color crusherColor = new Color(0.95f, 0.50f, 0.10f, 1f);
        public Color crusherWarningColor = new Color(1f, 0.90f, 0.25f, 1f);

        // State (public for the editor self-test).
        public JunkyardModel model;
        public SaveData save;
        public int seed; // 0 = pick a seed at run start
        public Vector3 cameraOffset = new Vector3(0f, 12f, -14f);

        CharacterController cc;
        float vertical;

        void Awake()
        {
            WorldPhysics.Setup();
            Physics.IgnoreLayerCollision(Layers.Character, Layers.Debris, true);
            cc = GetComponent<CharacterController>();
            if (hud == null) hud = FindFirstObjectByType<JunkyardHud>();
            StartRun(seed);
        }

        /// <summary>Start a fresh run on the same save (the save keeps the haul from an earlier escape).</summary>
        public void StartRun(int newSeed)
        {
            if (save == null) save = SaveRules.NewGame();
            int useSeed = newSeed != 0 ? newSeed : System.Environment.TickCount;
            if (useSeed == 0) useSeed = 1;
            model = new JunkyardModel(save, useSeed);
            if (cc == null) cc = GetComponent<CharacterController>();
            vertical = 0f;
            if (hud != null)
            {
                hud.BuildUi();
                hud.Refresh(model);
            }
            ApplyModel();
            SyncCamera();
        }

        void Update()
        {
            if (model == null) return;
            if (model.Ended)
            {
                if (Input.GetKeyDown(KeyCode.Return)) StartRun(seed);
                SyncCamera();
                return;
            }

            var input = new JunkyardInput
            {
                moveX = Input.GetAxisRaw("Horizontal"),
                moveZ = Input.GetAxisRaw("Vertical"),
                holdSalvage = Input.GetKey(KeyCode.F),
                holdExit = Input.GetKey(KeyCode.E),
                shoot = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space),
            };
            model.Tick(Time.deltaTime, input);

            // Keep the capsule on the ground (X and Z come from the model).
            float dt = Time.deltaTime;
            vertical = cc.isGrounded ? -2f : vertical + -20f * dt;
            cc.Move(new Vector3(0f, vertical, 0f) * dt);

            ApplyModel();
            FlashCrusher();
            if (hud != null) hud.Refresh(model);
            SyncCamera();
        }

        /// <summary>Copy the model state to the scene objects (also used by the edit-mode self-test).</summary>
        public void ApplyModel()
        {
            if (model == null) return;
            transform.position = new Vector3(model.playerX, transform.position.y, model.playerZ);

            for (int i = 0; i < nodeObjects.Length && i < model.Nodes.Length; i++)
            {
                GameObject go = nodeObjects[i];
                if (go != null && go.activeSelf == model.Nodes[i].taken) go.SetActive(!model.Nodes[i].taken);
            }

            for (int i = 0; i < scavengerObjects.Length && i < model.Scavengers.Length; i++)
            {
                GameObject go = scavengerObjects[i];
                if (go == null) continue;
                ScavengerState s = model.Scavengers[i];
                if (go.activeSelf != s.alive) go.SetActive(s.alive);
                if (s.alive) go.transform.position = new Vector3(s.x, go.transform.position.y, s.z);
            }

            ApplyCrusherPosition();
        }

        void ApplyCrusherPosition()
        {
            if (crusher == null || model == null) return;
            int section = CrusherRules.SectionAt(model.run.time);
            crusher.position = new Vector3(JunkyardLayout.SectionCenter(section), CrusherY(model.run.time), 0f);
        }

        void FlashCrusher()
        {
            if (crusherRenderer == null || model == null) return;
            if (CrusherRules.IsWarning(model.run.time))
            {
                float blink = (float)(0.5 + 0.5 * System.Math.Sin(model.run.time * 12.0));
                crusherRenderer.material.color = Color.Lerp(crusherColor, crusherWarningColor, blink);
            }
            else
            {
                crusherRenderer.material.color = crusherColor;
            }
        }

        void SyncCamera()
        {
            if (cameraTransform == null || model == null) return;
            var p = new Vector3(model.playerX, 0f, model.playerZ);
            cameraTransform.position = p + cameraOffset;
            cameraTransform.LookAt(p + Vector3.up * 1f);
        }

        /// <summary>Crusher box height: hovers at y = 10, drops to 3.5 during the 3 s slam.</summary>
        public static float CrusherY(double runTime)
        {
            if (!CrusherRules.IsSlam(runTime)) return JunkyardLayout.CrusherHoverY;
            double t = CrusherRules.CycleTime(runTime);
            double p = (t - (CrusherRules.CycleSeconds - CrusherRules.SlamSeconds)) / CrusherRules.SlamSeconds;
            if (p < 0) p = 0;
            if (p > 1) p = 1;
            return (float)(JunkyardLayout.CrusherHoverY + (JunkyardLayout.CrusherLowY - JunkyardLayout.CrusherHoverY) * p);
        }
    }
}

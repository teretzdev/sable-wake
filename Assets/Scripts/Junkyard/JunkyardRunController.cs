// Runs the Junkyard scene at runtime: input, player capsule, junk nodes, scavengers, crusher,
// camera and the HUD. The rules live in JunkyardModel (plain C#).
// Keys (guess, see planning/32-decisions-log.md): WASD move, hold F to salvage, hold E at the truck
// to leave, hold E at the parked mech for 1 s to mount it (one way: the rest of the run is played
// in the mech), left mouse or Space to fire, Enter starts a new run after the run ends.
// There are no cheat keys (Junkyard.md test 10).
// The crusher horn is built in code (no audio files): one 0.6 s beep when the 10 s warning starts.
// The pilot's mech is built in code from the save (BoxMechView) and waits north of the truck bay.
// Esc opens the pause menu (PauseMenu, T41); Tab gives the keyboard to the top nav bar (SableNav);
// a confirm dialog (SableConfirm) also takes the keys. Input waits while one of them owns the keyboard.

using Breachline.Garage;
using Breachline.Rules;
using Breachline.Save;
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
        public BoxMechView mechView; // built in code: parked at the bay, then carried by the pilot once mounted

        // Scene objects (set by JunkyardSceneBuilder).
        public GameObject[] nodeObjects = new GameObject[0];
        public GameObject[] scavengerObjects = new GameObject[0];
        public Transform crusher;
        public Renderer crusherRenderer;
        public Color crusherColor = new Color(0.95f, 0.50f, 0.10f, 1f);
        public Color crusherWarningColor = new Color(1f, 0.90f, 0.25f, 1f);

        // State (public for the editor self-test).
        public JunkyardModel model;
        [System.NonSerialized] public SaveData save; // runtime only: a save stored in the scene would be empty
        public int seed; // 0 = pick a seed at run start
        public Vector3 cameraOffset = new Vector3(0f, 12f, -14f);

        CharacterController cc;
        AudioSource hornSource;
        float vertical;
        Renderer[] pilotRenderers = new Renderer[0];
        bool mechBuilt;

        void Awake()
        {
            WorldPhysics.Setup();
            Physics.IgnoreLayerCollision(Layers.Character, Layers.Debris, true); // the crusher passes through bodies
            cc = GetComponent<CharacterController>();
            pilotRenderers = GetComponentsInChildren<Renderer>(true);
            StartRun(seed);
        }

        /// <summary>Start a fresh run on the same save (the save keeps the haul from an earlier escape).</summary>
        public void StartRun(int newSeed)
        {
            if (save == null || save.equipped == null || save.equipped.Length == 0) save = SaveStore.Load();
            int useSeed = newSeed != 0 ? newSeed : System.Environment.TickCount;
            model = new JunkyardModel(save, useSeed);
            EnsureMech();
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
            if (PauseMenu.IsPaused || SableConfirm.IsOpen || SableNav.Focused) return; // a menu owns the keyboard and mouse while it is open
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
                holdMount = Input.GetKey(KeyCode.E),
                shoot = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space),
            };
            double prevTime = model.run.time;
            model.Tick(Time.deltaTime, input);
            // T14: write the save when the run ends (payout on escape, no change on a loss).
            if (model.Ended) SaveStore.Save(save);

            // Crusher horn: one beep when the 10 s warning starts.
            if (!model.Ended && HornStarts(prevTime, model.run.time)) PlayHorn();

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
            ApplyMechVisual();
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
            bool inMech = model.mounted;
            // In the mech the camera pulls up and back so the full mech stays in view.
            Vector3 offset = inMech ? new Vector3(cameraOffset.x, cameraOffset.y + 4f, cameraOffset.z - 5f) : cameraOffset;
            cameraTransform.position = p + offset;
            cameraTransform.LookAt(p + Vector3.up * (inMech ? 2.2f : 1f));
        }

        // ----- Pilot mech (mount) -----

        /// <summary>
        /// Builds the pilot's mech from the run save: Garage box mech in the tier colours, with no
        /// colliders (the run model handles the body). It waits parked until the pilot mounts it.
        /// </summary>
        public void EnsureMech()
        {
            if (pilotRenderers.Length == 0) pilotRenderers = GetComponentsInChildren<Renderer>(true);
            if (mechBuilt) return;
            mechBuilt = true;
            var go = new GameObject("Pilot Mech");
            mechView = go.AddComponent<BoxMechView>();
            mechView.tierMaterials = MakeTierMaterials();
            mechView.Build(SaveRules.BuildMech(model != null ? model.Save : SaveRules.NewGame()));
            for (int i = 0; i < mechView.Boxes.Count; i++)
            {
                BoxPart box = mechView.Boxes[i];
                if (box.go == null) continue;
                Collider col = box.go.GetComponent<Collider>();
                if (col == null) continue;
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }
            ApplyMechVisual();
        }

        /// <summary>Four code-built materials in the Garage tier colours (grey, green, blue, purple).</summary>
        public static Material[] MakeTierMaterials()
        {
            Shader shader = Shader.Find("Sable/Surface");
            if (shader == null) shader = Shader.Find("Standard");
            var mats = new Material[4];
            if (shader == null) return mats;
            for (int i = 0; i < mats.Length; i++)
            {
                var m = new Material(shader) { hideFlags = HideFlags.HideAndDontSave, name = "PilotMech" + (PartTier)i };
                m.SetColor("_Color", BoxMechView.ColorForTier((PartTier)i));
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.45f);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.5f);
                if (m.HasProperty("_PanelScale")) m.SetFloat("_PanelScale", 1.2f);
                mats[i] = m;
            }
            return mats;
        }

        /// <summary>Parks the mech at the truck bay, or hides the pilot and carries the mech with the pilot once mounted.</summary>
        public void ApplyMechVisual()
        {
            if (model == null) return;
            bool inMech = model.mounted;
            for (int i = 0; i < pilotRenderers.Length; i++)
                if (pilotRenderers[i] != null) pilotRenderers[i].enabled = !inMech;
            if (mechView == null) return;
            if (!mechView.gameObject.activeSelf) mechView.gameObject.SetActive(true);
            mechView.transform.position = inMech
                ? new Vector3(model.playerX, 0f, model.playerZ)
                : new Vector3(JunkyardModel.MechX, 0f, JunkyardModel.MechZ);
            float yaw = inMech ? (float)(System.Math.Atan2(model.aimX, model.aimZ) * 180.0 / System.Math.PI) : 90f;
            mechView.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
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

        /// <summary>True on the tick when the 10 s crusher warning starts (horn cue).</summary>
        public static bool HornStarts(double previousTime, double time)
        {
            return CrusherRules.IsWarning(time) && !CrusherRules.IsWarning(previousTime);
        }

        void PlayHorn()
        {
            if (hornSource == null)
            {
                hornSource = gameObject.AddComponent<AudioSource>();
                hornSource.playOnAwake = false;
                hornSource.spatialBlend = 0f;
                hornSource.clip = BuildHornClip();
            }
            hornSource.Play();
        }

        /// <summary>Code-built horn: a 0.6 s low two-tone beep (the repo has no audio files).</summary>
        public static AudioClip BuildHornClip()
        {
            const int rate = 44100;
            const int n = rate * 6 / 10; // 0.6 s
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)rate;
                float edge = System.Math.Min(i, n - 1 - i) / (rate * 0.03f);
                double env = edge < 1f ? edge : 1.0;
                double tone = System.Math.Sign(System.Math.Sin(2.0 * System.Math.PI * 220.0 * t)) * 0.6
                    + System.Math.Sin(2.0 * System.Math.PI * 110.0 * t) * 0.4;
                data[i] = (float)(tone * env * 0.35);
            }
            var clip = AudioClip.Create("Crusher Horn", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}

// Boarding ladder for a parkable Mech Constructor mech (Dec 29, 2026).
// Builds a small metal ladder in code under the front of the cockpit: two rails and six rungs in
// one unit-length frame that is scaled to the visible length. The top follows the cockpit, so it
// moves down with the crouch pose; the bottom stops bottomClearance above the floor when the
// ladder is fully out (Extension = 1). Extension = 0 tucks it in at the top of the frame.

using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Ai
{
    public class MechLadder : MonoBehaviour
    {
        public Transform top;                       // cockpit transform the ladder hangs under
        public float topForwardOffset = 1.05f;      // metres in front of the cockpit root
        public float topDropFromCockpit = 0.25f;    // metres below the lowest cockpit mesh
        public float bottomClearance = 0.35f;       // metres above the floor when fully out
        public float tiltDeg = 10f;                 // bottom leans forward, away from the mech
        public float railGap = 0.55f;
        public float extensionSpeed = 1.6f;         // 1 / seconds from in to out

        /// <summary>0 = retracted, 1 = fully out.</summary>
        public float Target { get; set; }
        /// <summary>Current extension, 0..1.</summary>
        public float Extension { get; private set; }
        public bool IsOut { get { return Extension > 0.9f; } }
        public Vector3 TopPoint { get; private set; }
        public Vector3 BottomPoint { get; private set; }

        Transform frame;
        readonly List<Transform> rungs = new List<Transform>();
        Renderer[] renderers = new Renderer[0];

        void Awake()
        {
            Build();
        }

        /// <summary>Set the extension at once, without the slide animation.</summary>
        public void Instant(float extension)
        {
            Extension = Mathf.Clamp01(extension);
            Target = Extension;
            Apply();
        }

        void Build()
        {
            frame = new GameObject("Ladder Frame").transform;
            frame.SetParent(transform, false);

            var baseMat = Resources.Load<Material>("GreyboxMat");
            var mat = baseMat != null ? new Material(baseMat) : new Material(Shader.Find("Standard"));
            var col = new Color(0.86f, 0.66f, 0.2f);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);

            // Unit-length frame: rails span y 0..-1; rungs sit at fractions of the length.
            AddCube(mat, "Rail L", new Vector3(-railGap * 0.5f, -0.5f, 0f), new Vector3(0.06f, 1f, 0.07f));
            AddCube(mat, "Rail R", new Vector3(railGap * 0.5f, -0.5f, 0f), new Vector3(0.06f, 1f, 0.07f));
            const int rungCount = 6;
            for (var i = 0; i < rungCount; i++)
            {
                var f = 0.08f + 0.84f * i / (rungCount - 1);
                rungs.Add(AddCube(mat, "Rung " + (i + 1), new Vector3(0f, -f, 0f), new Vector3(railGap, 0.05f, 0.06f)));
            }
            // Only the ladder primitives: the MechLadder lives on the mech root, and the mech
            // body, cockpit and backpack must stay visible when the ladder retracts.
            renderers = frame.GetComponentsInChildren<Renderer>(true);
            SetVisible(false);
        }

        Transform AddCube(Material mat, string name, Vector3 localPos, Vector3 localScale)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = name;
            c.layer = gameObject.layer;
            Destroy(c.GetComponent<Collider>());
            c.GetComponent<Renderer>().sharedMaterial = mat;
            c.transform.SetParent(frame, false);
            c.transform.localPosition = localPos;
            c.transform.localScale = localScale;
            return c.transform;
        }

        void SetVisible(bool on)
        {
            foreach (var r in renderers) if (r != null) r.enabled = on;
        }

        void LateUpdate()
        {
            if (!Mathf.Approximately(Extension, Target))
                Extension = Mathf.MoveTowards(Extension, Target, extensionSpeed * Time.deltaTime);
            Apply();
        }

        void Apply()
        {
            if (frame == null || top == null) return;   // top is set by MechPilotable.Awake

            // Hanging point: front of the cockpit, just below its lowest mesh (follows the crouch).
            var worldTop = top.position + transform.forward * topForwardOffset;
            worldTop.y = top.position.y - topDropFromCockpit;
            var lowest = float.MaxValue;
            foreach (var r in top.GetComponentsInChildren<Renderer>(true))
                if (r != null && r.enabled && r.bounds.min.y < lowest) lowest = r.bounds.min.y;
            if (lowest < float.MaxValue) worldTop.y = lowest - topDropFromCockpit;

            TopPoint = worldTop;
            var tilt = tiltDeg * Mathf.Deg2Rad;
            var length = Mathf.Max(1.2f, (worldTop.y - bottomClearance) / Mathf.Cos(tilt));
            var visible = Mathf.Max(0.001f, length * Extension);

            frame.position = worldTop;
            frame.rotation = transform.rotation * Quaternion.Euler(-tiltDeg, 0f, 0f);
            frame.localScale = new Vector3(1f, visible, 1f);
            foreach (var rung in rungs)
                if (rung != null) rung.localScale = new Vector3(railGap, 0.05f / visible, 0.06f);

            BottomPoint = worldTop + frame.rotation * (Vector3.down * visible);
            SetVisible(Extension > 0.03f);
        }
    }
}

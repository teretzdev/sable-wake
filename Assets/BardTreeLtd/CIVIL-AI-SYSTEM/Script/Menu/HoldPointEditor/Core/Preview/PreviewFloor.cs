#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PreviewFloor : IDisposable
    {
        const string SHADER = "Hidden/BardTreeLtd/Hold Point Editor Floor";
        const float HALF_SIZE = 20f;
        const float FALLBACK_EXTENT = 10f;
        const float FALLBACK_STEP = 0.5f;

        readonly Mesh mesh;
        readonly Material material;

        public PreviewFloor()
        {
            var shader = Shader.Find(SHADER);

            if (shader == null || !shader.isSupported)
                return;

            material = new Material(shader)
            {
                hideFlags = HideFlags.HideAndDontSave,
                renderQueue = (int)RenderQueue.Transparent,
            };

            mesh = new Mesh
            {
                name = "Hold Point Editor Floor",
                hideFlags = HideFlags.HideAndDontSave,
                vertices = new[]
                {
                    new Vector3(-HALF_SIZE, 0f, -HALF_SIZE),
                    new Vector3(-HALF_SIZE, 0f, HALF_SIZE),
                    new Vector3(HALF_SIZE, 0f, HALF_SIZE),
                    new Vector3(HALF_SIZE, 0f, -HALF_SIZE),
                },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
            };
            mesh.RecalculateBounds();
        }

        public bool Show { get; set; } = true;

        public bool NeedsFallback => Show && material == null;

        // Queue between BeginPreview and Render.
        public void Queue(PreviewRenderUtility utility)
        {
            if (Show && material != null)
                utility.DrawMesh(mesh, Matrix4x4.identity, material, 0);
        }

        // Drawn over the image with no depth, so it shows through the character and is kept faint.
        public static void DrawFallback(PreviewGizmos gizmos)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            var steps = Mathf.RoundToInt(FALLBACK_EXTENT / FALLBACK_STEP);

            for (int i = -steps; i <= steps; i++)
            {
                var offset = i * FALLBACK_STEP;
                var colour = new Color(1f, 1f, 1f, i == 0 ? 0.35f : i % 2 == 0 ? 0.18f : 0.08f);

                gizmos.DrawLine(new Vector3(offset, 0f, -FALLBACK_EXTENT), new Vector3(offset, 0f, FALLBACK_EXTENT), colour, 1f);
                gizmos.DrawLine(new Vector3(-FALLBACK_EXTENT, 0f, offset), new Vector3(FALLBACK_EXTENT, 0f, offset), colour, 1f);
            }
        }

        public void Dispose()
        {
            if (material != null)
                Object.DestroyImmediate(material);

            if (mesh != null)
                Object.DestroyImmediate(mesh);
        }
    }
}
#endif

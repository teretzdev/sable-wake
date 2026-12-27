// Code-built rain: crossed quads in one mesh that fall around a center point (the player).
// Used by the raid storm and by the town during a layer's storm window (and Sci-fi steady rain).

using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public sealed class RainFx
    {
        private const int Drops = 240;
        private readonly float _half, _top;
        private readonly Vector3[] _drops = new Vector3[Drops]; // x, y (height), z in the rain box
        private readonly float[] _speed = new float[Drops];
        private readonly float[] _len = new float[Drops];
        private readonly Vector3[] _verts = new Vector3[Drops * 8];
        private readonly int[] _tris = new int[Drops * 12];
        private readonly Mesh _mesh;
        private readonly Transform _root;
        private bool _visible;
        private double _seed = 12345.0;

        public RainFx(Transform parent, string name, Color color, float opacity, float half = 22f, float top = 14f)
        {
            _half = half;
            _top = top;
            var go = new GameObject(name);
            _root = go.transform;
            _root.SetParent(parent, false);
            _mesh = new Mesh();
            _mesh.name = name + "Mesh";
            int ti = 0;
            for (int i = 0; i < Drops; i++)
            {
                _drops[i] = new Vector3((Rand() * 2f - 1f) * _half, Rand() * _top, (Rand() * 2f - 1f) * _half);
                _speed[i] = 24f + Rand() * 14f;
                _len[i] = 0.8f + Rand() * 0.7f;
                int o = i * 8;
                // Quad in the X plane.
                _tris[ti++] = o; _tris[ti++] = o + 1; _tris[ti++] = o + 2;
                _tris[ti++] = o; _tris[ti++] = o + 2; _tris[ti++] = o + 3;
                // Quad in the Z plane.
                _tris[ti++] = o + 4; _tris[ti++] = o + 5; _tris[ti++] = o + 6;
                _tris[ti++] = o + 4; _tris[ti++] = o + 6; _tris[ti++] = o + 7;
            }
            _mesh.vertices = _verts;
            _mesh.triangles = _tris;
            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Prim.Mat(color, 1.4f, opacity);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            go.SetActive(false);
        }

        public Transform Root => _root;

        private float Rand()
        {
            _seed = (_seed * 9301.0 + 49297.0) % 233280.0;
            return (float)(_seed / 233280.0);
        }

        public void SetVisible(bool on)
        {
            if (_visible == on) return;
            _visible = on;
            _root.gameObject.SetActive(on);
        }

        // Fall one frame and move the rain box over the given center (player) position.
        public void Update(float dt, float centerX, float centerZ)
        {
            if (!_visible) return;
            _root.position = new Vector3(centerX, 0f, centerZ);
            float tipX = 0.05f;
            float w = 0.035f;
            for (int i = 0; i < Drops; i++)
            {
                float y = _drops[i].y - _speed[i] * dt;
                if (y < 0.05f) y += _top;
                _drops[i].y = y;
                float x = _drops[i].x;
                float z = _drops[i].z;
                float len = _len[i];
                float bx = x - 0.18f * len;
                float tx = x + tipX;
                float ty = y + len;
                int o = i * 8;
                _verts[o + 0] = new Vector3(bx - w, y, z);
                _verts[o + 1] = new Vector3(bx + w, y, z);
                _verts[o + 2] = new Vector3(tx + w, ty, z);
                _verts[o + 3] = new Vector3(tx - w, ty, z);
                _verts[o + 4] = new Vector3(x, y, z - w);
                _verts[o + 5] = new Vector3(x, y, z + w);
                _verts[o + 6] = new Vector3(tx, ty, z + w);
                _verts[o + 7] = new Vector3(tx, ty, z - w);
            }
            _mesh.vertices = _verts;
        }
    }
}

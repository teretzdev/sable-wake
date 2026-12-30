#if UNITY_EDITOR
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PreviewOrbitCamera
    {
        const float MIN_DISTANCE = 0.05f;
        const float MAX_DISTANCE = 200f;
        const float FOLLOW_DISTANCE = 0.9f;
        const float DEGREES_PER_PIXEL = 0.4f;
        const float ZOOM_PER_SCROLL = 0.04f;

        readonly Camera camera;
        readonly Func<GameObject> frameTarget;

        Vector3 pivot = new Vector3(0f, 1f, 0f);
        Vector3 panOffset;
        float yaw = 150f;
        float pitch = 10f;
        float distance = 3f;

        public PreviewOrbitCamera(Camera camera, Func<GameObject> frameTarget)
        {
            this.camera = camera;
            this.frameTarget = frameTarget;

            camera.fieldOfView = 30f;
            camera.nearClipPlane = 0.02f;
            camera.farClipPlane = 500f;
        }

        public Transform FollowTarget { get; set; }

        public void Apply()
        {
            var target = (FollowTarget != null ? FollowTarget.position : pivot) + panOffset;
            var rotation = Quaternion.Euler(pitch, yaw, 0f);

            camera.transform.SetPositionAndRotation(target + rotation * new Vector3(0f, 0f, -distance), rotation);
        }

        public void Frame()
        {
            panOffset = Vector3.zero;

            if (FollowTarget != null)
            {
                distance = FOLLOW_DISTANCE;
                return;
            }

            var target = frameTarget();

            if (target == null || !TryGetBounds(target, out var bounds))
                return;

            pivot = bounds.center;
            var halfFov = camera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            distance = Mathf.Clamp(bounds.extents.magnitude / Mathf.Sin(halfFov) * 1.05f, MIN_DISTANCE, MAX_DISTANCE);
        }

        static bool TryGetBounds(GameObject root, out Bounds bounds)
        {
            bounds = default;
            var found = false;

            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (renderer is ParticleSystemRenderer)
                    continue;

                if (!found)
                {
                    bounds = renderer.bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return found;
        }

        // Call after the mode's gizmos, so a click they have taken never also starts an orbit.
        public bool HandleInput(Rect rect)
        {
            var current = Event.current;
            var dragControlId = GUIUtility.GetControlID(FocusType.Passive);

            switch (current.GetTypeForControl(dragControlId))
            {
                case EventType.MouseDown:
                    if (!rect.Contains(current.mousePosition) || GUIUtility.hotControl != 0)
                        return false;

                    GUIUtility.hotControl = dragControlId;
                    current.Use();
                    return true;

                case EventType.MouseDrag:
                    if (GUIUtility.hotControl != dragControlId)
                        return false;

                    if (current.button == 0)
                        Orbit(current.delta);
                    else
                        Pan(current.delta, rect.height);

                    current.Use();
                    return true;

                case EventType.MouseUp:
                    if (GUIUtility.hotControl != dragControlId)
                        return false;

                    GUIUtility.hotControl = 0;
                    current.Use();
                    return true;

                case EventType.ScrollWheel:
                    if (!rect.Contains(current.mousePosition))
                        return false;

                    distance = Mathf.Clamp(distance * (1f + current.delta.y * ZOOM_PER_SCROLL), MIN_DISTANCE, MAX_DISTANCE);
                    current.Use();
                    return true;

                case EventType.KeyDown:
                    if (current.keyCode != KeyCode.F)
                        return false;

                    Frame();
                    current.Use();
                    return true;
            }

            return false;
        }

        void Orbit(Vector2 delta)
        {
            yaw += delta.x * DEGREES_PER_PIXEL;
            pitch = Mathf.Clamp(pitch + delta.y * DEGREES_PER_PIXEL, -89f, 89f);
        }

        void Pan(Vector2 delta, float viewHeight)
        {
            var perPixel = distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2f / Mathf.Max(1f, viewHeight);

            panOffset += camera.transform.right * (-delta.x * perPixel) + camera.transform.up * (delta.y * perPixel);
        }
    }
}
#endif

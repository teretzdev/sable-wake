#if UNITY_EDITOR
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PreviewProjection
    {
        Rect rect;
        Matrix4x4 worldToCamera;
        Matrix4x4 cameraToWorld;
        Matrix4x4 projection;
        Vector3 cameraPosition;
        float tanHalfFov;
        float aspect;

        public Vector3 CameraForward { get; private set; }

        public Rect View => rect;

        public bool InView(Vector2 gui) => rect.Contains(gui);

        public void Begin(Camera camera, Rect viewRect)
        {
            rect = viewRect;
            aspect = viewRect.height > 0f ? viewRect.width / viewRect.height : 1f;
            tanHalfFov = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

            // From the rect, not the camera, whose aspect follows the last rendered texture and lags a resize.
            projection = Matrix4x4.Perspective(camera.fieldOfView, aspect, camera.nearClipPlane, camera.farClipPlane);
            worldToCamera = camera.worldToCameraMatrix;
            cameraToWorld = camera.cameraToWorldMatrix;
            cameraPosition = camera.transform.position;
            CameraForward = camera.transform.forward;
        }

        public bool TryToGui(Vector3 world, out Vector2 gui)
        {
            var clip = projection * worldToCamera * new Vector4(world.x, world.y, world.z, 1f);

            if (clip.w <= 1e-5f)
            {
                gui = default;
                return false;
            }

            gui = new Vector2(
                rect.x + (clip.x / clip.w * 0.5f + 0.5f) * rect.width,
                rect.y + (0.5f - clip.y / clip.w * 0.5f) * rect.height);
            return true;
        }

        public Ray GuiToRay(Vector2 gui)
        {
            var ndcX = (gui.x - rect.x) / rect.width * 2f - 1f;
            var ndcY = 1f - (gui.y - rect.y) / rect.height * 2f;
            var direction = cameraToWorld.MultiplyVector(new Vector3(ndcX * tanHalfFov * aspect, ndcY * tanHalfFov, -1f));

            return new Ray(cameraPosition, direction.normalized);
        }

        public float PixelsToWorld(Vector3 at, float pixels)
        {
            var depth = Mathf.Max(0.01f, -worldToCamera.MultiplyPoint(at).z);

            return pixels * 2f * depth * tanHalfFov / Mathf.Max(1f, rect.height);
        }
    }
}
#endif

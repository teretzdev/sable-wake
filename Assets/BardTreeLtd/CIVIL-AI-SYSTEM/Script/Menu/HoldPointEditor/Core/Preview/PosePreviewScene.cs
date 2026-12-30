#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class PosePreviewScene : IDisposable
    {
        PreviewRenderUtility utility;
        readonly PreviewOrbitCamera orbit;
        readonly PreviewLighting lighting;
        readonly PreviewFloor floor = new PreviewFloor();
        readonly List<GameObject> instances = new List<GameObject>();
        readonly Dictionary<Transform, Transform> sourceToInstance = new Dictionary<Transform, Transform>();

        Texture frame;
        bool frameDirty = true;
        Vector2 frameSize;
        Vector3 frameCameraPosition;
        Quaternion frameCameraRotation;

        public PosePreviewScene()
        {
            utility = new PreviewRenderUtility();
            utility.ambientColor = new Color(0.2f, 0.2f, 0.2f, 0f);

            orbit = new PreviewOrbitCamera(utility.camera, () => Agent);
            lighting = new PreviewLighting(utility.lights);
        }

        public Camera Camera => utility.camera;

        public GameObject Agent { get; private set; }

        public Transform FollowTarget
        {
            get => orbit.FollowTarget;
            set => orbit.FollowTarget = value;
        }

        public float LightIntensity
        {
            get => lighting.Intensity;
            set
            {
                lighting.Intensity = value;
                MarkDirty();
            }
        }

        public bool ShowFloor
        {
            get => floor.Show;
            set
            {
                floor.Show = value;
                MarkDirty();
            }
        }

        public bool NeedsFallbackFloor => floor.NeedsFallback;

        public bool NeedsRepaint => frameDirty;

        public void MarkDirty()
        {
            frameDirty = true;
        }

        // Gizmos need the camera current on every event, not only on repaints.
        public Camera PrepareCamera()
        {
            orbit.Apply();
            return Camera;
        }

        public void Frame() => orbit.Frame();

        public bool HandleInput(Rect rect) => orbit.HandleInput(rect);

        public GameObject SetAgent(GameObject source)
        {
            if (Agent != null)
                Despawn(Agent);

            Agent = source == null ? null : Spawn(source);
            MarkDirty();

            if (Agent != null)
                Agent.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            return Agent;
        }

        public GameObject Spawn(GameObject source, bool mapped = true)
        {
            if (source == null)
                return null;

            var instance = Object.Instantiate(source);
            instance.name = source.name;

            // Mapped before anything is re-parented, while the copy still matches its source.
            // A copy only for show stays out of it, or it would take the place of the copy being edited.
            if (mapped)
                MapHierarchy(source.transform, instance.transform);

            PreviewInstances.Prepare(instance);
            utility.AddSingleGO(instance);
            instances.Add(instance);
            MarkDirty();

            return instance;
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null)
                return;

            instances.Remove(instance);

            if (instance == Agent)
                Agent = null;

            Object.DestroyImmediate(instance);

            instances.RemoveAll(remaining => remaining == null);
            ForgetDestroyed();
            MarkDirty();
        }

        public Transform MapToInstance(Transform source)
        {
            return source != null && sourceToInstance.TryGetValue(source, out var instance) && instance != null ? instance : null;
        }

        void MapHierarchy(Transform source, Transform instance)
        {
            sourceToInstance[source] = instance;

            for (int i = 0; i < source.childCount && i < instance.childCount; i++)
                MapHierarchy(source.GetChild(i), instance.GetChild(i));
        }

        void ForgetDestroyed()
        {
            var stale = new List<Transform>();

            foreach (var pair in sourceToInstance)
            {
                if (pair.Key == null || pair.Value == null)
                    stale.Add(pair.Key);
            }

            foreach (var key in stale)
                sourceToInstance.Remove(key);
        }

        // Mouse moves repaint for hover highlights, so the scene only re-renders when it changed.
        public void Render(Rect rect)
        {
            if (Event.current.type != EventType.Repaint || rect.width < 2f || rect.height < 2f)
                return;

            orbit.Apply();

            var size = rect.size * EditorGUIUtility.pixelsPerPoint;

            if (IsFrameStale(size))
                RenderFrame(rect, size);

            GUI.DrawTexture(rect, frame, ScaleMode.StretchToFill, false);
        }

        bool IsFrameStale(Vector2 size)
        {
            var cameraTransform = Camera.transform;

            return frameDirty
                || frame == null
                || frame is RenderTexture texture && !texture.IsCreated()
                || size != frameSize
                || cameraTransform.position != frameCameraPosition
                || cameraTransform.rotation != frameCameraRotation;
        }

        void RenderFrame(Rect rect, Vector2 size)
        {
            utility.BeginPreview(rect, GUIStyle.none);
            floor.Queue(utility);

            var fog = RenderSettings.fog;
            Unsupported.SetRenderSettingsUseFogNoDirty(false);

            utility.Render(true);

            Unsupported.SetRenderSettingsUseFogNoDirty(fog);

            frame = utility.EndPreview();
            frameDirty = lighting.RestoreIfReset();
            frameSize = size;
            frameCameraPosition = Camera.transform.position;
            frameCameraRotation = Camera.transform.rotation;
        }

        public void Dispose()
        {
            foreach (var instance in instances.ToArray())
            {
                if (instance != null)
                    Object.DestroyImmediate(instance);
            }

            instances.Clear();
            sourceToInstance.Clear();
            Agent = null;

            floor.Dispose();

            if (utility != null)
            {
                utility.Cleanup();
                utility = null;
            }
        }
    }
}
#endif

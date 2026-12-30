#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Marks;
using BardTreeLtd.CivilAiSystem.Interest;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Service;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Utils.Editor;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples.Editor
{
    public static class InterruptExampleFactories
    {
        public static MarkGroup CreateMarkGroup(string name, Transform parent, params Vector3[] localPositions)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(go, $"Create {name}");

            var marks = new Transform[localPositions.Length];

            for (int i = 0; i < localPositions.Length; i++)
            {
                var mark = new GameObject($"Mark {i + 1}");
                mark.transform.SetParent(go.transform, false);
                mark.transform.localPosition = localPositions[i];
                mark.transform.localRotation = Quaternion.LookRotation(FacingFrom(localPositions[i]));
                marks[i] = mark.transform;
            }

            var group = go.AddComponent<MarkGroup>();
            var so = new SerializedObject(group);
            so.FindProperty("marks").WriteArray(marks, (element, mark) => element.objectReferenceValue = mark);

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(group);
            return group;
        }

        public static InterestSpot AddGatheringSpot(GameObject host, InterruptKind kind, MarkGroup audienceMarks, float probability, float cooldownSeconds)
        {
            var spot = AddSpot(host, kind, InterestSpotShape.Gathering, probability, cooldownSeconds);
            SetReference(spot, "audienceMarks", audienceMarks);
            return spot;
        }

        public static InterestSpot AddSoloSpot(Item item, InterruptKind kind, float probability, float cooldownSeconds)
        {
            var spot = AddSpot(item.gameObject, kind, InterestSpotShape.Solo, probability, cooldownSeconds);
            SetReference(spot, "anchor", item);
            return spot;
        }

        public static InterestSpotVolume AddInterestVolume(InterestSpot spot, float radius, float offerTickInterval = 1f, Vector3 localOffset = default)
        {
            var go = new GameObject("Volume");
            go.transform.SetParent(spot.transform, false);
            go.transform.localPosition = localOffset;
            Undo.RegisterCreatedObjectUndo(go, "Create Interest Volume");

            var sphere = go.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = radius;
            sphere.center = new Vector3(0f, 1f, 0f);
            AddKinematicBody(go);

            var volume = go.AddComponent<InterestSpotVolume>();
            var so = new SerializedObject(volume);
            so.FindProperty("spot").objectReferenceValue = spot;
            so.FindProperty("offerTickInterval").floatValue = offerTickInterval;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(volume);
            return volume;
        }

        public static ServicePoint AddServicePoint(Item counter, InterruptKind kind, MarkGroup staffMarks, BuildingService staffBuilding, Vector3 customerCentre, Vector3 customerSize)
        {
            var go = new GameObject("Customer Side");
            go.transform.SetParent(counter.transform, false);
            Undo.RegisterCreatedObjectUndo(go, "Create Service Point");

            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = customerCentre;
            box.size = customerSize;
            AddKinematicBody(go);

            var point = go.AddComponent<ServicePoint>();
            var so = new SerializedObject(point);
            so.FindProperty("serveKind").objectReferenceValue = kind;
            so.FindProperty("staffMarks").objectReferenceValue = staffMarks;
            so.FindProperty("staffBuilding").objectReferenceValue = staffBuilding;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(point);
            return point;
        }

        public static PlayerAgentService EnsurePlayerAgent(GameObject player)
        {
            var agent = player.GetComponent<PlayerAgentService>();

            if (agent == null)
            {
                agent = player.AddComponent<PlayerAgentService>();
                EditorUtility.SetDirty(player);
            }

            return agent;
        }

        public static ExampleLabel AddLabel(Transform parent, string title, string hint = null, float height = 2.4f, float fontSize = 4f)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, height, 0f);

            var text = go.AddComponent<TextMeshPro>();
            text.text = string.IsNullOrEmpty(hint) ? title : $"{title}\n<size=60%>{hint}</size>";
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            CivilExampleFactories.LeaveOutOfNavMesh(go);

            return go.AddComponent<ExampleLabel>();
        }

        public static GameObject AddCapsuleVisual(GameObject host, Material material)
        {
            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(host.transform, false);
            visual.transform.localPosition = new Vector3(0f, 1f, 0f);

            if (material != null)
                visual.GetComponent<Renderer>().sharedMaterial = material;

            CivilExampleFactories.BlockNavMesh(visual);
            return visual;
        }

        static InterestSpot AddSpot(GameObject host, InterruptKind kind, InterestSpotShape shape, float probability, float cooldownSeconds)
        {
            var spot = host.AddComponent<InterestSpot>();
            var so = new SerializedObject(spot);
            so.FindProperty("kind").objectReferenceValue = kind;
            so.FindProperty("shape").enumValueIndex = (int)shape;
            so.FindProperty("probability").floatValue = probability;
            so.FindProperty("spotCooldownSeconds").floatValue = cooldownSeconds;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(spot);
            return spot;
        }

        static void SetReference(Component component, string field, Object value)
        {
            var so = new SerializedObject(component);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(component);
        }

        static void AddKinematicBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        static Vector3 FacingFrom(Vector3 localPosition)
        {
            var towardsOrigin = -new Vector3(localPosition.x, 0f, localPosition.z);
            return towardsOrigin.sqrMagnitude > 0.0001f ? towardsOrigin.normalized : Vector3.forward;
        }
    }
}
#endif

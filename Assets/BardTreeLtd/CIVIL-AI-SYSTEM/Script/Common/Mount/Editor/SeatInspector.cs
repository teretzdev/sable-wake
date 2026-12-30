#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Agent.Inspector;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Mount.Inspector
{
    [CustomEditor(typeof(SeatService))]
    public class SeatInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            ISeatService service = (ISeatService)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service.gameObject);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            ApplyDefault(service);

            return inspector;
        }


        void ApplyDefault(ISeatService service)
        {
            var title = TextElements.CreateTextElement(SeatText.MOUNT_SEAT_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");
            body.Add(title);

            var text = TextElements.CreateTextElement(SeatText.MOUNT_SEAT_DESC);
            body.Add(text);

            VisualElement parameters = new VisualElement();
            parameters.AddClasses("ident01", "groupBreak");
            parameters.AddStyleSheets("Inspector/stylesheet.uss");
            body.Add(parameters);

            var distanceTolanceElement = NumberElements.CreateFloatElement(
                service.GetDistanceTolerance(),
                SeatText.MOUNT_SEAT_DISTANCE_TOLERANCE,
                callback => {
                    if (callback.newValue > 0)
                        service.SetDistanceTolerance(callback.newValue);
                    else
                    {
                        service.SetDistanceTolerance(0);
                    }

                    EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                },
                SeatText.MOUNT_SEAT_DISTANCE_TOLERANCE_TOOLTIP,
                0
            );
            parameters.Add(distanceTolanceElement);

            var toggleApplicator = Element.CreateToggle(
                service.HasApplicator(),
                SeatText.MOUNT_SEAT_APPLICATOR_ENABLED,
                callback => {
                    service.SetHasApplicator(callback.newValue);
                    EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                },
                SeatText.MOUNT_SEAT_DISMOUNT_SLOT_TOOLTIP
            );
            parameters.Add(toggleApplicator);

            var styleNames = System.Enum.GetNames(typeof(MOUNT_TRANSITION_STYLE));
            var styleElement = Element.CreateDropDownField(
                (int)service.GetTransitionStyle(),
                SeatText.MOUNT_SEAT_TRANSITION_STYLE,
                styleNames,
                callback => {
                    var index = System.Array.IndexOf(styleNames, callback.newValue);

                    if (index < 0)
                        return;

                    service.SetTransitionStyle((MOUNT_TRANSITION_STYLE)index);
                    EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                },
                SeatText.MOUNT_SEAT_TRANSITION_STYLE_TOOLTIP
            );
            parameters.Add(styleElement);

            var leadInElement = NumberElements.CreateFloatElement(
                service.GetTransitionLeadIn(),
                SeatText.MOUNT_SEAT_TRANSITION_LEAD_IN,
                callback => {
                    service.SetTransitionLeadIn(callback.newValue);
                    EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                },
                SeatText.MOUNT_SEAT_TRANSITION_LEAD_IN_TOOLTIP,
                0
            );
            parameters.Add(leadInElement);

            var mountLocationElement = HandleMountLocationElement(service);
            parameters.Add(mountLocationElement);

            var dismountElement = HandleDismountElement(service);
            parameters.Add(dismountElement);

            AddTransitionAnimation(
                parameters,
                service,
                service.GetMountBehaviour(),
                SeatText.MOUNT_SEAT_MOUNT_ANIMATION,
                SeatText.MOUNT_SEAT_MOUNT_ANIMATION_TOOLTIP
            );

            AddTransitionAnimation(
                parameters,
                service,
                service.GetDismountBehaviour(),
                SeatText.MOUNT_SEAT_DISMOUNT_ANIMATION,
                SeatText.MOUNT_SEAT_DISMOUNT_ANIMATION_TOOLTIP
            );
        }

        /// <summary>
        /// One getting-in or getting-out animation, on the same endpoint widget the item's
        /// Action POIs use, so a mount animation is authored the same way as a use animation.
        /// </summary>
        void AddTransitionAnimation(
            VisualElement parent,
            ISeatService service,
            EndpointBehaviour behaviour,
            string label,
            string tooltip)
        {
            if (behaviour == null)
                return;

            var title = TextElements.CreateTextElement(label);
            title.AddClasses("title02", "groupBreak");
            title.AddStyleSheets("Inspector/stylesheet.uss");
            title.tooltip = tooltip;
            parent.Add(title);

            // The widget writes straight into the EndpointBehaviour it was handed rather than
            // reporting changes, so there is no callback to hang a dirty flag off -- the
            // unconditional SetDirty in CreateInspectorGUI is what persists these edits.
            var group = EndpointBehaviourGroup.CreateEndpointBehaviour(behaviour, true);
            group.AddClasses("ident01");
            parent.Add(group);
        }

        VisualElement HandleDismountElement(ISeatService service)
        {
            if (service.GetDismountLocation(false) == null)
                return Element.CreateButton(
                    $"Create {SeatText.MOUNT_SEAT_DISMOUNT_SLOT}",
                    () => {
                        var item = new GameObject();
                        item.name = SeatText.MOUNT_SEAT_DISMOUNT_SLOT;
                        item.transform.position = service.transform.position;
                        item.transform.parent = service.transform;
                        service.SetDismountLocation(item.transform);
                        EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                        Refresh();
                    },
                    SeatText.MOUNT_SEAT_DISMOUNT_SLOT_TOOLTIP
              );

            return Element.CreateButton(
            $"Select {SeatText.MOUNT_SEAT_DISMOUNT_SLOT}",
            () => {
                Selection.activeGameObject = service.GetDismountLocation().gameObject;
                SceneView.FrameLastActiveSceneView();
            });
        }

        VisualElement HandleMountLocationElement(ISeatService service)
        {
            if (service.GetMountFromLocation() == null)
                return Element.CreateButton(
                    $"Create {SeatText.MOUNT_SEAT_MOUNT_SLOT}",
                    () => {
                        var item = new GameObject();
                        item.name = SeatText.MOUNT_SEAT_MOUNT_SLOT;
                        item.transform.position = service.transform.position;
                        item.transform.parent = service.transform;
                        service.SetMountFromLocation(item.transform);
                        EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                        Refresh();
                    },
                    SeatText.MOUNT_SEAT_MOUNT_SLOT_TOOLTIP
              );

            return Element.CreateButton(
            $"Select {SeatText.MOUNT_SEAT_MOUNT_SLOT}",
            () => {
                Selection.activeGameObject = service.GetMountFromLocation().gameObject;
                SceneView.FrameLastActiveSceneView();
            });
        }

        private void Refresh()
        {
            body.Clear();
            CreateInspectorGUI();
        }

    }
}
#endif

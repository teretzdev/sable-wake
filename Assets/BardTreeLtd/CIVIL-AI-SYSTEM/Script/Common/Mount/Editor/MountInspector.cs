#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget;
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Mount.Inspector
{
    [CustomEditor(typeof(MountService))]
    public class MountInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            IMountService service = (IMountService)target;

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


        void ApplyDefault(IMountService service)
        {
            service.RecalculateSeats();

            var title = TextElements.CreateTextElement(MountText.MOUNT_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");
            body.Add(title);

            var text = TextElements.CreateTextElement(MountText.MOUNT_DESC);
            body.Add(text);

            VisualElement parameters = new VisualElement();
            parameters.AddClasses("ident01", "groupBreak");
            parameters.AddStyleSheets("Inspector/stylesheet.uss");
            body.Add(parameters);

            var mountObject = ObjectElements.CreateObjectField(
                service.GetMount(),
                Type.GetType("UnityEngine.Transform, UnityEngine"),
                MountText.MOUNT_OBJECT,
                callback => {
                    service.SetMount((Transform)callback.newValue);
                    EditorChangeRecorder.MarkChanged(service as UnityEngine.Object);
                },
                true,
                MountText.MOUNT_OBJECT_TOOLTIP
            );
            parameters.Add(mountObject);

            var seatWidgetTitle = TextElements.CreateTextElement(MountText.MOUNT_SEAT_WIDGET);
            seatWidgetTitle.AddClasses("title02", "groupBreak");
            seatWidgetTitle.AddStyleSheets("Inspector/stylesheet.uss");
            parameters.Add(seatWidgetTitle);

            var seatWidget = SeatWidget.Create(service.GetSeats(), service.gameObject, service);
            seatWidget.AddClasses("ident01");
            parameters.Add(seatWidget);
        }

    }
}
#endif

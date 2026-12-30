#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.UIToolkit
{
    public sealed partial class UIToolkitFlowchartGraph
    {
        void OnWheel(WheelEvent evt)
        {
            var oldZoom = zoom;
            var mousePosition = evt.localMousePosition;
            var before = GraphToCanvas(mousePosition);

            zoom = Mathf.Clamp(zoom * (evt.delta.y > 0 ? 0.9f : 1.1f), MinZoom, MaxZoom);

            if (Mathf.Approximately(oldZoom, zoom))
            {
                return;
            }

            pan = mousePosition - before * zoom;
            UpdateCanvasTransform();
            RefreshView();
            evt.StopPropagation();
        }

        void OnPointerDown(PointerDownEvent evt)
        {
            Focus();

            // Middle drag, or alt-drag, pans -- the same gestures GraphView's ContentDragger used.
            if (evt.button == 2 || (evt.button == 0 && evt.altKey))
            {
                panning = true;
                panStart = pan;
                pointerStartGraph = evt.localPosition;
                evt.StopPropagation();
                return;
            }

            if (evt.button != 0 || IsChildOfNode(evt.target as VisualElement))
            {
                return;
            }

            var edge = FindEdgeAt(GraphToCanvas(evt.localPosition));

            if (edge.parent != null)
            {
                SelectEdge(edge.parent, edge.childId);
                evt.StopPropagation();
                return;
            }

            CancelConnection();
            ClearSelection();

            if (selectionDragEnabled)
            {
                selecting = true;
                pointerStartGraph = evt.localPosition;
                selectionStartCanvas = GraphToCanvas(evt.localPosition);
                UpdateSelectionBox(evt.localPosition);
                evt.StopPropagation();
            }
        }

        void OnPointerMove(PointerMoveEvent evt)
        {
            if (panning)
            {
                pan = panStart + (Vector2)evt.localPosition - pointerStartGraph;
                UpdateCanvasTransform();
                RefreshView();
                evt.StopPropagation();
                return;
            }

            if (selecting)
            {
                UpdateSelectionBox(evt.localPosition);
                evt.StopPropagation();
            }
        }

        void OnPointerUp(PointerUpEvent evt)
        {
            if (panning)
            {
                panning = false;
                evt.StopPropagation();
                return;
            }

            if (selecting)
            {
                SelectNodesInBox(GraphToCanvas(evt.localPosition));
                selecting = false;
                selectionBox.style.display = DisplayStyle.None;
                evt.StopPropagation();
            }
        }

        void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
            {
                CancelConnection();
                ClearSelection();
                evt.StopPropagation();
                return;
            }

            if (evt.keyCode != KeyCode.Delete && evt.keyCode != KeyCode.Backspace)
            {
                return;
            }

            DeleteSelection();
            evt.StopPropagation();
        }

        /// <summary>Where the canvas currently sits under the viewport.</summary>
        public Vector2 PanOffset => pan;

        /// <summary>How far the canvas is currently zoomed in.</summary>
        public float ZoomLevel => zoom;

        /// <summary>Puts the viewport back somewhere it has been before.</summary>
        /// <remarks>
        /// Used to restore the view after a domain reload, which is why it invalidates culling rather
        /// than leaning on the GeometryChangedEvent the constructor registers. The nodes arrive from
        /// the import after geometry has already resolved, so lastCulledRegion is still the region
        /// worked out for an empty canvas and UpdateVisibleNodes would decide nothing had moved.
        /// </remarks>
        public void SetViewTransform(Vector2 newPan, float newZoom)
        {
            pan = newPan;
            zoom = Mathf.Clamp(newZoom, MinZoom, MaxZoom);

            UpdateCanvasTransform();
            InvalidateCulling();
            RefreshView();
        }

        /// <summary>Moves the canvas under the viewport. Runs on every pointer move while panning.</summary>
        /// <remarks>
        /// Deliberately the transform API rather than style.translate/style.scale. Writing an
        /// inline style sends the element through style resolution; writing the transform sets a
        /// matrix. With a few thousand descendants under the canvas that difference is the
        /// difference between panning smoothly and not.
        /// </remarks>
        void UpdateCanvasTransform()
        {
#pragma warning disable 0618
            canvas.transform.position = new Vector3(pan.x, pan.y, 0f);
            canvas.transform.scale = new Vector3(zoom, zoom, 1f);
#pragma warning restore 0618

            UpdateVisibleNodes();
        }
    }
}
#endif

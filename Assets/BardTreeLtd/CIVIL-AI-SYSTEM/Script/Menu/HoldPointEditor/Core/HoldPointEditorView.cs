#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class HoldPointEditorView : IDisposable
    {
        const string AGENT_KEY = "Agent";
        const string MODE_KEY = "Mode";
        const string FOLLOW_KEY = "Follow";

        PosePreviewScene scene;
        PoseSampler sampler;
        HoldPointEditorContext context;
        PoseTimelineSequence sequence = PoseTimelineSequence.Empty;

        IPreviewMode[] modes;
        VisualElement[] modeSidebars;
        ToolbarToggle[] modeToggles;
        int modeIndex = -1;

        ObjectField agentField;
        HelpBox agentHelp;
        IMGUIContainer viewport;
        PoseTimeline timeline;
        ToolbarToggle followToggle;

        IPreviewMode ActiveMode => modes != null && modeIndex >= 0 ? modes[modeIndex] : null;

        public HoldPointEditorView(VisualElement root)
        {
            scene = new PosePreviewScene();
            ViewOptionsFoldout.ApplySaved(scene);
            sampler = new PoseSampler();
            context = new HoldPointEditorContext(scene, RebuildSequence, RepaintScene, ReloadAgent);

            modes = new IPreviewMode[] { new HoldMode(), new ActionsMode() };

            root.style.flexGrow = 1;

            root.Add(BuildToolbar());

            var split = new TwoPaneSplitView(0, 330f, TwoPaneSplitViewOrientation.Horizontal);
            split.style.flexGrow = 1;
            root.Add(split);

            split.Add(BuildSidebar());
            split.Add(BuildViewport());

            var savedMode = Array.FindIndex(modes, mode => mode.Name == HoldPointEditorSettings.GetString(MODE_KEY));
            ShowMode(Mathf.Max(0, savedMode));

            var savedAgent = HoldPointEditorSettings.GetObject<GameObject>(AGENT_KEY);
            agentField.SetValueWithoutNotify(savedAgent);
            SetAgent(savedAgent);
        }

        VisualElement BuildToolbar()
        {
            var toolbar = new Toolbar();

            modeToggles = new ToolbarToggle[modes.Length];

            for (int i = 0; i < modes.Length; i++)
            {
                var index = i;
                var toggle = new ToolbarToggle { text = modes[i].Name };
                toggle.RegisterValueChangedCallback(evt =>
                {
                    if (evt.newValue)
                        SwitchMode(index);
                    else if (modeIndex == index)
                        toggle.SetValueWithoutNotify(true);
                });
                modeToggles[i] = toggle;

                if (modes.Length > 1)
                    toolbar.Add(toggle);
            }

            toolbar.Add(new ToolbarSpacer { flex = true });

            followToggle = new ToolbarToggle
            {
                text = "Follow",
                tooltip = "Keep the camera pivoting on what the mode is looking at, such as the holding hand.",
                value = HoldPointEditorSettings.GetBool(FOLLOW_KEY, false),
            };
            followToggle.RegisterValueChangedCallback(evt =>
            {
                HoldPointEditorSettings.SetBool(FOLLOW_KEY, evt.newValue);
                ApplyFollow();
                scene.Frame();
                viewport.MarkDirtyRepaint();
            });
            toolbar.Add(followToggle);

            toolbar.Add(new ToolbarButton(() =>
            {
                scene.Frame();
                viewport.MarkDirtyRepaint();
            })
            { text = "Frame", tooltip = "Frame the agent (F in the viewport)." });

            return toolbar;
        }

        VisualElement BuildSidebar()
        {
            var sidebar = new ScrollView(ScrollViewMode.Vertical)
            {
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            sidebar.style.minWidth = 220;
            sidebar.contentContainer.style.paddingLeft = 6;
            sidebar.contentContainer.style.paddingRight = 6;
            sidebar.contentContainer.style.paddingTop = 6;

            agentField = new ObjectField("Agent")
            {
                objectType = typeof(GameObject),
                allowSceneObjects = true,
                tooltip = "An agent prefab or scene object. It is copied into the preview; the original is never posed.",
            };
            agentField.RegisterValueChangedCallback(evt => SetAgent(evt.newValue as GameObject));
            sidebar.Add(agentField);

            agentHelp = new HelpBox();
            agentHelp.style.display = DisplayStyle.None;
            sidebar.Add(agentHelp);

            modeSidebars = new VisualElement[modes.Length];

            for (int i = 0; i < modes.Length; i++)
            {
                modeSidebars[i] = modes[i].CreateSidebar(context);
                modeSidebars[i].style.display = DisplayStyle.None;
                sidebar.Add(modeSidebars[i]);
            }

            sidebar.Add(ViewOptionsFoldout.Create(scene, () => viewport.MarkDirtyRepaint()));

            SidebarElements.FitFieldsToWidth(sidebar);

            return sidebar;
        }

        VisualElement BuildViewport()
        {
            var column = new VisualElement();
            column.style.flexGrow = 1;

            viewport = new IMGUIContainer(OnViewportGUI) { focusable = true };
            viewport.style.flexGrow = 1;
            viewport.RegisterCallback<MouseDownEvent>(_ => viewport.Focus(), TrickleDown.TrickleDown);
            // A resize queues no repaint of its own, leaving the last frame stretched.
            viewport.RegisterCallback<GeometryChangedEvent>(_ => viewport.MarkDirtyRepaint());
            column.Add(viewport);

            timeline = new PoseTimeline();
            timeline.TimeChanged += OnTimeChanged;
            column.Add(timeline);

            return column;
        }

        void OnViewportGUI()
        {
            var rect = new Rect(0f, 0f, viewport.contentRect.width, viewport.contentRect.height);

            if (scene == null || scene.Agent == null)
            {
                EditorGUI.DrawRect(rect, new Color(0.16f, 0.16f, 0.16f));
                GUI.Label(rect, "Pick an agent to preview", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            ApplyFollow();
            scene.Render(rect);

            if (scene.NeedsRepaint)
                viewport.MarkDirtyRepaint();

            context.Gizmos.Begin(scene.PrepareCamera(), rect);

            if (scene.NeedsFallbackFloor)
                PreviewFloor.DrawFallback(context.Gizmos);

            ActiveMode?.OnSceneGUI(context);

            if (scene.HandleInput(rect) || Event.current.type == EventType.MouseMove)
                viewport.MarkDirtyRepaint();
        }

        void RepaintScene()
        {
            scene?.MarkDirty();
            viewport?.MarkDirtyRepaint();
        }

        void ApplyFollow()
        {
            scene.FollowTarget = followToggle.value ? ActiveMode?.FocusTarget : null;
        }

        void SetAgent(GameObject source)
        {
            context.AgentSource = source;
            HoldPointEditorSettings.SetObject(AGENT_KEY, source);

            var instance = scene.SetAgent(source);
            sampler.Bind(instance);
            RefreshAgentHelp(source);

            ActiveMode?.OnAgentChanged(context);

            ApplyFollow();
            scene.Frame();
            RebuildSequence();
        }

        // A prefab can come back from saving as a new object, so it is found again by its id.
        void ReloadAgent()
        {
            var source = agentField.value as GameObject;

            if (source == null)
                source = HoldPointEditorSettings.GetObject<GameObject>(AGENT_KEY);

            agentField.SetValueWithoutNotify(source);
            SetAgent(source);
        }

        void RefreshAgentHelp(GameObject source)
        {
            string message = null;
            var type = HelpBoxMessageType.Warning;

            if (source != null && !sampler.HasAnimator)
            {
                message = "This object has no Animator, so clips cannot pose it.";
            }
            else if (source != null && !sampler.IsHuman)
            {
                message = "This agent's Animator has no humanoid avatar. Humanoid clips only retarget onto a humanoid rig.";
                type = HelpBoxMessageType.Info;
            }

            agentHelp.text = message ?? "";
            agentHelp.messageType = type;
            agentHelp.style.display = message == null ? DisplayStyle.None : DisplayStyle.Flex;
        }

        void ShowMode(int index)
        {
            modeIndex = index;

            for (int i = 0; i < modes.Length; i++)
            {
                modeToggles[i].SetValueWithoutNotify(i == index);
                modeSidebars[i].style.display = i == index ? DisplayStyle.Flex : DisplayStyle.None;
            }

            HoldPointEditorSettings.SetString(MODE_KEY, modes[index].Name);
        }

        void SwitchMode(int index)
        {
            if (index == modeIndex)
                return;

            ActiveMode?.OnDeactivated(context);
            ShowMode(index);

            // Back to the agent's own pose before the new mode sets up on it.
            sampler.Sample(PoseTimelineSequence.Empty, 0f);
            ActiveMode.OnAgentChanged(context);
            RebuildSequence();
        }

        void RebuildSequence()
        {
            sequence = ActiveMode?.BuildSequence() ?? PoseTimelineSequence.Empty;
            timeline.SetSequence(sequence);
        }

        void OnTimeChanged(float time)
        {
            context.Time = time;
            Resample();
        }

        void Resample()
        {
            if (scene?.Agent != null)
            {
                scene.Agent.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                sampler.Sample(sequence, context.Time);
                ActiveMode?.OnSampled(context, context.Time);
            }

            RepaintScene();
        }

        public void Pause()
        {
            timeline?.Pause();
        }

        public void Dispose()
        {
            timeline?.Pause();

            if (modes != null)
            {
                foreach (var mode in modes)
                    mode.Dispose();
            }

            sampler?.Dispose();
            scene?.Dispose();

            modes = null;
            sampler = null;
            scene = null;
        }
    }
}
#endif

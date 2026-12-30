#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.ItemSystem;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold
{
    internal sealed class HoldMode : IPreviewMode
    {
        const string CLIPS_KEY = "Hold.Clips";

        HoldPointEditorContext context;
        HoldSession session;
        HoldPreview preview;
        HoldPointSaving saving;
        AgentPointsPanel agentPanel;
        ItemPointsPanel itemPanel;
        HoldViewSettings viewSettings;
        HoldViewport viewport;
        AssetListField<AnimationClip> clipList;

        // Undo reaches every mode's drafts, but only the shown one may touch the shared preview.
        bool active;

        // Set by a save, whose drafts must be read back from the agent it wrote.
        bool reloadAgentDrafts;

        public string Name => "Hold";

        public Transform FocusTarget => preview?.HeldSlot != null ? preview.HeldSlot.transform : null;

        public VisualElement CreateSidebar(HoldPointEditorContext context)
        {
            this.context = context;

            session = new HoldSession();
            preview = new HoldPreview(context);
            saving = new HoldPointSaving(session);

            agentPanel = new AgentPointsPanel(session, SaveAgent);
            itemPanel = new ItemPointsPanel(session, preview, SaveItem);
            itemPanel.ItemChosen += ShowItem;

            clipList = new AssetListField<AnimationClip>("Animations", "Drag clips, model files, or a folder of them, here.", AssetListResolvers.Clips, CLIPS_KEY);
            clipList.SelectionChanged += _ => context.RebuildSequence();

            viewSettings = new HoldViewSettings(context.Repaint);
            viewport = new HoldViewport(session, preview, viewSettings);

            var root = new VisualElement();
            root.Add(agentPanel.Root);
            root.Add(itemPanel.Root);
            root.Add(clipList);
            root.Add(viewSettings.Root);

            session.Changed += Refresh;
            Undo.undoRedoPerformed += OnUndoRedo;

            clipList.RestoreSelection();
            itemPanel.RestoreSelection();
            ShowItem(itemPanel.SelectedItem);

            return root;
        }

        public void OnAgentChanged(HoldPointEditorContext context)
        {
            active = true;
            preview.OnAgentReplaced();

            // Also called on switching back to this mode, which must not throw away unsaved drafts.
            if (reloadAgentDrafts || session.State.agent != context.AgentSource)
                session.LoadAgent(context.AgentSource);

            reloadAgentDrafts = false;
            preview.RespawnItem(session.State.item);
            Refresh();
        }

        public void OnDeactivated(HoldPointEditorContext context)
        {
            active = false;
            preview.Clear();
        }

        public PoseTimelineSequence BuildSequence()
        {
            var clip = clipList?.Selected;

            return clip != null ? new PoseTimelineSequence().Add(clip.name, clip) : PoseTimelineSequence.Empty;
        }

        public void OnSampled(HoldPointEditorContext context, float time)
        {
            // Markers and the item hang from bones, so they already follow the pose.
        }

        public void OnSceneGUI(HoldPointEditorContext context)
        {
            viewport.OnSceneGUI(context.Gizmos);
        }

        public void Dispose()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
            session?.Dispose();
            session = null;
        }

        void ShowItem(Item item)
        {
            session.LoadItem(item);
            preview.RespawnItem(item);
            Refresh();
        }

        void SaveAgent()
        {
            if (!saving.SaveAgent())
                return;

            reloadAgentDrafts = true;
            context.ReloadAgent();
        }

        void SaveItem()
        {
            var item = saving.SaveItem();

            if (item != null)
                ShowItem(item);
        }

        void Refresh()
        {
            if (session?.State == null)
                return;

            if (active)
                preview.Sync(session.State);

            agentPanel.Refresh();
            itemPanel.Refresh();
            context.Repaint();
        }

        void OnUndoRedo()
        {
            if (session?.State == null)
                return;

            saving.ResaveUndoneAssets();

            var state = session.State;

            // Undo can reach back past a change of agent or item, to drafts for something no longer shown.
            if (state.agent != context.AgentSource)
                session.LoadAgent(context.AgentSource);
            else
                session.ReloadAgentBaseline();

            if (state.item != itemPanel.SelectedItem)
            {
                session.LoadItem(itemPanel.SelectedItem);

                if (active)
                    preview.RespawnItem(itemPanel.SelectedItem);
            }
            else
            {
                session.ReloadItemBaseline();

                if (active && preview.ItemInstance == null && state.item != null)
                    preview.RespawnItem(state.item);
            }

            Refresh();
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Hold;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // Action POIs and seats on an item, previewed on the agent standing or mounted.
    internal sealed class ActionsMode : IPreviewMode
    {
        const string ITEMS_KEY = "Actions.Items";

        HoldPointEditorContext context;
        ActionSession session;
        ActionPreview preview;
        ActionViewport viewport;
        ActionViewSettings viewSettings;
        ActionPointsPanel pointsPanel;
        SeatsPanel seatsPanel;
        CarriedItems carried;
        CarriedPanel carriedPanel;
        AssetListField<Item> itemList;
        Button revertButton;
        Button saveButton;
        Label statusLabel;

        ActionPlayback playback;

        // Undo reaches every mode's drafts, but only the shown one may move the agent.
        bool active;
        readonly HashSet<GameObject> assetsSavedInPlace = new HashSet<GameObject>();

        public string Name => "Actions";

        public Transform FocusTarget
        {
            get
            {
                var state = session?.State;

                if (state == null || preview == null)
                    return null;

                return state.handle == ActionHandle.ActionPoint
                    ? preview.ActionAnchor(state.SelectedActionPoint)
                    : state.handle == ActionHandle.Seat
                        ? preview.SeatAnchor(state.selectedSeat)
                        : preview.LocationAnchor(state.selectedSeat, state.handle == ActionHandle.Dismount);
            }
        }

        public VisualElement CreateSidebar(HoldPointEditorContext context)
        {
            this.context = context;

            session = new ActionSession();
            preview = new ActionPreview(context);

            itemList = new AssetListField<Item>("Items", "Drag item prefabs, or a folder of them, here.", AssetListResolvers.Components<Item>, ITEMS_KEY);
            itemList.SelectionChanged += ShowItem;

            pointsPanel = new ActionPointsPanel(session, preview);
            seatsPanel = new SeatsPanel(session, preview);
            carried = new CarriedItems(context);
            carriedPanel = new CarriedPanel(carried, context.Repaint);
            viewSettings = new ActionViewSettings(Refresh);
            viewport = new ActionViewport(session, preview, viewSettings.Gizmo);

            var root = new VisualElement();
            root.Add(itemList);
            root.Add(pointsPanel.Root);
            root.Add(seatsPanel.Root);
            root.Add(SaveRow());
            root.Add(carriedPanel.Root);
            root.Add(viewSettings.Root);

            session.Changed += Refresh;
            Undo.undoRedoPerformed += OnUndoRedo;

            itemList.RestoreSelection();
            ShowItem(itemList.Selected);

            return root;
        }

        VisualElement SaveRow()
        {
            var column = new VisualElement();
            column.style.marginTop = 8;

            statusLabel = new Label();
            statusLabel.style.color = new Color(1f, 0.78f, 0.3f);
            column.Add(statusLabel);

            column.Add(SidebarElements.RevertAndSaveButtons(session.Revert, Save, "Save to item", out revertButton, out saveButton, "item"));
            revertButton.tooltip = "Throw away the item's unsaved action and seat changes.";
            saveButton.tooltip = "Write the item's action points and seats into its prefab or scene object.";

            return column;
        }

        public void OnAgentChanged(HoldPointEditorContext context)
        {
            active = true;

            // The item is spawned only once there is an agent to preview it with.
            preview.RespawnItem(session.State.item);
            carried.ReadAgent();
            carriedPanel.Refresh();
            Refresh();
        }

        public void OnDeactivated(HoldPointEditorContext context)
        {
            active = false;
            preview.Clear();
            carried.Clear();
        }

        public PoseTimelineSequence BuildSequence()
        {
            return playback?.Sequence ?? PoseTimelineSequence.Empty;
        }

        public void OnSampled(HoldPointEditorContext context, float time)
        {
            playback?.Place(context.AgentInstance != null ? context.AgentInstance.transform : null, preview, time);
        }

        public void OnSceneGUI(HoldPointEditorContext context)
        {
            viewport.OnSceneGUI(context.Gizmos);
        }

        public void Dispose()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
            carried?.Clear();
            session?.Dispose();
            session = null;
        }

        void ShowItem(Item item)
        {
            session.LoadItem(item);

            if (active)
                preview.RespawnItem(item);
            Refresh();
        }

        void Refresh()
        {
            if (session?.State == null)
                return;

            var state = session.State;

            if (active)
                preview.Sync(state);
            pointsPanel.Refresh();
            seatsPanel.Refresh();
            viewSettings.Refresh(state);

            var changed = session.ItemChanged;
            statusLabel.text = changed ? "Unsaved changes" : "";
            revertButton.SetEnabled(changed);
            saveButton.SetEnabled(changed);

            var previous = playback?.Signature;
            playback = ActionPlayback.Build(state, viewSettings.Play, viewSettings.SetIndex);

            if (!active)
                return;

            // Rebuilding resamples, which places the agent; otherwise it is placed here, as a point moves.
            if (playback.Signature != previous)
                context.RebuildSequence();
            else
                OnSampled(context, context.Time);

            context.Repaint();
        }

        void Save()
        {
            var state = session.State;
            var item = state.item;

            if (item == null)
                return;

            var message = HoldPointSaving.SaveMessage(item.gameObject, ActionWriter.NeedsRestructure(state), ActionWriter.CountChanges(session), "action points and seats");

            if (!EditorUtility.DisplayDialog("Save item actions", message, "Save", "Cancel"))
                return;

            var id = GlobalObjectId.GetGlobalObjectIdSlow(item);
            var result = ActionWriter.Save(state);

            if (result.AssetEditedInPlace != null)
                assetsSavedInPlace.Add(result.AssetEditedInPlace);

            // Edits before a save Undo cannot reverse describe a file that no longer exists.
            if (!result.Undoable)
                session.ClearUndo();

            if (result.Warnings.Count > 0)
                Debug.LogWarning($"Item Setup: saved {item.name} with warnings:\n{string.Join("\n", result.Warnings)}", item);

            // A prefab can come back from saving as a new object, so it is found again by its id.
            var saved = item != null ? item : GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as Item;
            ShowItem(saved);
        }

        void OnUndoRedo()
        {
            if (session?.State == null)
                return;

            // An undone save changed an asset in memory; write the file again so it matches.
            foreach (var asset in assetsSavedInPlace.Where(asset => asset != null && EditorUtility.IsDirty(asset)).ToList())
                PrefabUtility.SavePrefabAsset(asset);

            var state = session.State;

            // Undo can reach back past a change of item, to drafts for something no longer shown.
            if (state.item != itemList.Selected)
            {
                ShowItem(itemList.Selected);
                return;
            }

            session.ReloadBaseline();

            if (active && preview.ItemInstance == null && state.item != null)
                preview.RespawnItem(state.item);

            Refresh();
        }
    }
}
#endif

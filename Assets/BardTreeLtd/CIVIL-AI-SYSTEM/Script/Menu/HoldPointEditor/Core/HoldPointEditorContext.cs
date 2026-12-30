#if UNITY_EDITOR
using System;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor
{
    internal sealed class HoldPointEditorContext
    {
        readonly Action rebuildSequence;
        readonly Action repaint;
        readonly Action reloadAgent;

        public HoldPointEditorContext(PosePreviewScene scene, Action rebuildSequence, Action repaint, Action reloadAgent)
        {
            Scene = scene;
            this.rebuildSequence = rebuildSequence;
            this.repaint = repaint;
            this.reloadAgent = reloadAgent;
        }

        public PosePreviewScene Scene { get; }

        public PreviewGizmos Gizmos { get; } = new PreviewGizmos();

        public GameObject AgentSource { get; internal set; }

        public GameObject AgentInstance => Scene.Agent;

        public float Time { get; internal set; }

        public void RebuildSequence() => rebuildSequence();

        public void Repaint() => repaint();

        public void ReloadAgent() => reloadAgent();
    }
}
#endif

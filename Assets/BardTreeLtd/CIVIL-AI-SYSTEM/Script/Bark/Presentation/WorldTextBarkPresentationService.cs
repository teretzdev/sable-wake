using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Agent;
using TMPro;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class WorldTextBarkPresentationService : IBarkPresentationService
    {
        readonly BarkModuleSettings settings;
        readonly Dictionary<string, BarkTextView> viewsByAgent = new Dictionary<string, BarkTextView>();

        public WorldTextBarkPresentationService(BarkModuleSettings settings)
        {
            this.settings = settings ?? new BarkModuleSettings();
        }

        public void Present(IAgentService agent, string text, float duration)
        {
            if (agent == null || agent.transform == null)
                return;

            var view = GetOrCreateView(agent);
            if (view == null)
                return;

            view.transform.localPosition = settings.textHeadOffset;
            view.ApplySettings(settings);
            view.Show(text, duration);
        }

        public void Cancel(IAgentService agent)
        {
            if (agent == null)
                return;

            if (viewsByAgent.TryGetValue(agent.GetID(), out var view) && view != null)
                view.Hide();
        }

        public void CancelAll()
        {
            foreach (var view in viewsByAgent.Values)
            {
                if (view != null)
                    view.Hide();
            }
        }

        public BarkTextView GetView(IAgentService agent)
        {
            if (agent == null || !viewsByAgent.TryGetValue(agent.GetID(), out var view))
                return null;

            return view;
        }

        BarkTextView GetOrCreateView(IAgentService agent)
        {
            var id = agent.GetID();
            if (viewsByAgent.TryGetValue(id, out var existing) && existing != null)
                return existing;

            var root = new GameObject("Bark Text");
            root.transform.SetParent(agent.transform, false);

            var backgroundObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            backgroundObject.name = "Background";
            var backgroundCollider = backgroundObject.GetComponent<Collider>();
            if (backgroundCollider != null)
            {
                if (Application.isPlaying)
                    Object.Destroy(backgroundCollider);
                else
                    Object.DestroyImmediate(backgroundCollider);
            }

            backgroundObject.transform.SetParent(root.transform, false);
            backgroundObject.transform.localPosition = new Vector3(0f, 0f, 0.01f);

            var backgroundRenderer = backgroundObject.GetComponent<Renderer>();

            // Tinted per bark, so not the primitive's shared material. A player build only finds shaders it included.
            var backgroundShader = Shader.Find("Unlit/Color");
            var backgroundMaterial = backgroundShader != null
                ? new Material(backgroundShader)
                : new Material(backgroundRenderer.sharedMaterial);
            backgroundRenderer.sharedMaterial = backgroundMaterial;

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(root.transform, false);
            var text = textObject.AddComponent<TextMeshPro>();
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(settings.textMaxWidth, 1f);

            var view = root.AddComponent<BarkTextView>();
            view.Configure(text, backgroundRenderer);
            root.SetActive(false);

            viewsByAgent[id] = view;
            return view;
        }
    }
}

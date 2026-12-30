#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Bark;
using BardTreeLtd.CivilAiSystem.Bark.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Menu.Bark
{
    public class BarkMenu : EditorWindow
    {
        BarkSelector selector;
        ListView widget;

        [MenuItem("BardTreeLtd/Civil AI/Bark Editor", false, 3)]
        public static void Open()
        {
            GetWindow<BarkMenu>("Bark Editor");
        }

        public static void OpenAt(BarkCollection collection)
        {
            var window = GetWindow<BarkMenu>("Bark Editor");
            window.Build();
            window.Reveal(collection);
        }

        public void CreateGUI()
        {
            Build();
        }

        void Build()
        {
            var root = rootVisualElement;
            root.Clear();
            widget = null;

            selector = BarkEditorAssets.LoadGeneralSelector();

            if (selector == null)
            {
                var missing = new HelpBox
                {
                    text = "No General bark selector exists yet. It is the bank every agent falls back to when nothing more specific applies.",
                    messageType = HelpBoxMessageType.Info,
                };
                missing.style.marginBottom = 4;
                root.Add(missing);

                root.Add(new Button(() =>
                {
                    BarkEditorAssets.CreateGeneralSelector();
                    Build();
                })
                {
                    text = "Create General Bark Selector",
                });
                return;
            }

            var help = new HelpBox
            {
                text = "General barks every agent can say. Collections are checked top down (#0, #1...) and the first whose requirements the agent meets is used; its probability and cooldown then decide whether the agent actually barks this tick. Barks always yield to a conversation.",
                messageType = HelpBoxMessageType.Info,
            };
            help.style.marginBottom = 4;

            widget = BarkSelectorWidget.Create(selector);

            root.Add(help);
            root.Add(widget);
        }

        void Reveal(BarkCollection collection)
        {
            if (widget == null || selector == null || collection == null)
                return;

            var index = selector.GetCollections().IndexOf(collection);
            if (index < 0)
                return;

            widget.SetSelection(index);
            widget.ScrollToItem(index);
        }
    }
}
#endif

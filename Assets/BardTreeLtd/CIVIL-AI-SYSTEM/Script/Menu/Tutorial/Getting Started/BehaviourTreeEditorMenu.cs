#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Menu.Tutorial.GettingStarted
{
    public static class BehaviourTreeEditorMenu
    {
        static string[] urls = new string[]
        {
            "https://bardtreelimited.com/docs/guide-using-behaviour-tree-editor",
            null,
            "https://bardtreelimited.com/docs/guide-behaviour-iterators",
            null,
            null,
            "https://bardtreelimited.com/docs/guide-behaviour-actions",
            null
        };

        public static VisualElement Display(GettingStartedMenu parentInspector)
        {
            VisualElement inspector = new VisualElement();

            var title = TextElements.CreateTextElement(GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_TITLE);
            title.AddClasses("title01");
            title.AddStyleSheets("Inspector/stylesheet.uss");

            var text = TextElements.CreateTextElement(GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_DESC);
            text.AddClasses("ident02");
            text.AddStyleSheets("Inspector/stylesheet.uss");

            inspector.Add(title);
            inspector.Add(text);


            var suggestionTile = TextElements.CreateTextElement(GettingStartedText.BEHAVIOUR_TREE_EDITOR_SUGGESTION_TITLE);
            suggestionTile.AddClasses("title02", "groupBreak", "ident01");
            suggestionTile.AddStyleSheets("Inspector/stylesheet.uss");
            inspector.Add(suggestionTile);

            if (CheckSuggestionLength())
            {
                for (int i = 0; i < urls.Length; i++)
                {
                    inspector.Add(
                        CreateSuggestion(
                            GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION[i],
                            GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION_DESC[i],
                            urls[i]
                        )
                    );
                }
            }

            return inspector;
        }

        static private VisualElement CreateSuggestion(string title, string desc, string url)
        {
            var section = new VisualElement();

            var suggestionTitle = TextElements.CreateTextElement(title);
            suggestionTitle.AddClasses("title02", "groupBreak", "ident03");
            suggestionTitle.AddStyleSheets("Inspector/stylesheet.uss");

            var suggestionDesc = TextElements.CreateTextElement(desc);
            suggestionDesc.AddClasses("ident04");
            suggestionDesc.AddStyleSheets("Inspector/stylesheet.uss");

            var suggestionOneLink = Element.CreateButton("Wiki", () => { Application.OpenURL(url); });
            suggestionOneLink.AddStyleSheets("Inspector/stylesheet.uss");

            section.Add(suggestionTitle);
            section.Add(suggestionDesc);

            if(url != null)
                section.Add(suggestionOneLink);

            return section;
        }

        static private bool CheckSuggestionLength()
        {
            return urls.Length == GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION.Length
                && urls.Length == GettingStartedText.BEHAVIOUR_TREE_EDITOR_SCENE_SUGGESTION_DESC.Length;
        }
    }
}
#endif
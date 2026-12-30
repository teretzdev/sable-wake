#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// The window a customer meets when they first install a Bard Tree Ltd product, or when
    /// they update one. It walks them into the per-product getting-started tooling and shows
    /// them the rest of the range.
    ///
    /// IMGUI rather than UI Toolkit on purpose: the shared USS lives in
    /// Assets/Editor Default Resources, which is only guaranteed to be present once the
    /// customer has imported it, so the very first window a customer sees stays
    /// self-contained rather than risking an unstyled arrival.
    /// </summary>
    public class BardTreeWelcomeWindow : EditorWindow
    {
        const float HeaderHeight = 74f;
        const float MarkSize = 54f;
        const float BannerAspect = 280f / 420f;

        [SerializeField] string selectedProductId;

        Vector2 scroll;
        List<BardTreeProductInfo> products;
        BardTreeCatalogue catalogue;
        List<Tab> tabs;
        List<string> legacyLeftovers;
        bool wasProSkin;

        /// <summary>
        /// One entry in the product switcher. Installed products carry a descriptor and get
        /// the getting-started treatment; the rest of the range carries a catalogue entry and
        /// gets a short pitch instead, so the whole range is browsable from one place.
        /// </summary>
        class Tab
        {
            public string id;
            public string label;
            public BardTreeProductInfo product;
            public BardTreeCatalogueEntry entry;

            public bool Installed => product != null;
        }

        [MenuItem("BardTreeLtd/Welcome", false, -100)]
        public static void Open()
        {
            Open(null);
        }

        public static void Open(string productId)
        {
            var window = GetWindow<BardTreeWelcomeWindow>(true, "Welcome to Bard Tree Ltd");
            window.minSize = new Vector2(540f, 640f);
            if (!string.IsNullOrEmpty(productId))
                window.selectedProductId = productId;
            window.Reload();
            window.Show();
            window.Focus();
        }

        void OnEnable()
        {
            wasProSkin = EditorGUIUtility.isProSkin;
            Reload();
        }

        /// <summary>
        /// Everything the window draws comes from the asset database, so it is read once here
        /// rather than per repaint.
        /// </summary>
        void Reload()
        {
            products = BardTreeProductRegistry.FindAll();
            catalogue = BardTreeCatalogue.Load();
            legacyLeftovers = LegacyReadmeCleanup.FindLeftovers();
            tabs = BuildTabs();

            if (string.IsNullOrEmpty(selectedProductId) && tabs.Count > 0)
                selectedProductId = tabs[0].id;
        }

        /// <summary>
        /// Installed products first, then the rest of the range. Keeping the customer's own
        /// products at the front means the switcher never leads with an advert.
        /// </summary>
        List<Tab> BuildTabs()
        {
            var result = new List<Tab>();

            foreach (var product in products)
                result.Add(new Tab { id = product.productId, label = product.Title, product = product });

            if (catalogue == null)
                return result;

            var installed = BardTreeProductRegistry.InstalledIds(products);
            foreach (var entry in BardTreeCatalogue.GetNotInstalled(catalogue.entries, installed))
                result.Add(new Tab { id = entry.productId, label = entry.Title, entry = entry });

            // An installed product with a catalogue entry keeps the descriptor's copy of it,
            // so the advert never shadows the getting-started page.
            foreach (var tab in result)
            {
                if (tab.entry != null || catalogue.entries == null)
                    continue;

                foreach (var entry in catalogue.entries)
                {
                    if (entry != null && string.Equals(entry.productId, tab.id, StringComparison.OrdinalIgnoreCase))
                    {
                        tab.entry = entry;
                        break;
                    }
                }
            }

            return result;
        }

        void OnGUI()
        {
            if (wasProSkin != EditorGUIUtility.isProSkin)
            {
                wasProSkin = EditorGUIUtility.isProSkin;
                BardTreeBrand.ResetStyles();
            }

            if (products == null)
                Reload();

            DrawHeader();

            scroll = EditorGUILayout.BeginScrollView(scroll);
            GUILayout.Space(6);

            if (tabs.Count == 0)
            {
                EditorGUILayout.HelpBox(
                    "No Bard Tree Ltd product descriptors were found in this project. If you have just "
                    + "imported a package, let Unity finish importing and reopen this window.",
                    MessageType.Info);
            }
            else
            {
                DrawTabs();

                var selected = SelectedTab();
                if (selected.Installed)
                    DrawProduct(selected.product);
                else
                    DrawAdvert(selected.entry);

                DrawMoreFromBardTree();
            }

            DrawLegacyCleanup();

            GUILayout.Space(8);
            EditorGUILayout.EndScrollView();

            DrawFooter();
        }

        Tab SelectedTab()
        {
            foreach (var tab in tabs)
            {
                if (string.Equals(tab.id, selectedProductId, StringComparison.OrdinalIgnoreCase))
                    return tab;
            }

            return tabs[0];
        }

        void DrawHeader()
        {
            var rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(HeaderHeight));
            EditorGUI.DrawRect(rect, BardTreeBrand.HeaderBackground);

            var mark = catalogue != null ? catalogue.companyMark : null;
            var markRect = new Rect(rect.x + 12f, rect.y + (HeaderHeight - MarkSize) * 0.5f, MarkSize, MarkSize);
            // The company mark is drawn on its own white plate, matching how the key art
            // presents it - the artwork has an opaque white ground, so it needs one.
            BardTreeBrand.DrawMark(markRect, mark, onWhitePlate: mark != null);

            var textLeft = markRect.xMax + 14f;
            var titleRect = new Rect(textLeft, rect.y + 16f, rect.width - textLeft - 12f, 26f);
            GUI.Label(titleRect, catalogue != null ? catalogue.companyName : "Bard Tree Ltd", BardTreeBrand.Title);

            var subRect = new Rect(textLeft, titleRect.yMax, rect.width - textLeft - 12f, 18f);
            var sub = products != null && products.Count > 0
                ? "Thanks for installing. Here is everything you need to get moving."
                : "Thanks for installing.";
            GUI.Label(subRect, sub, BardTreeBrand.HeaderBody);

            BardTreeBrand.DrawAccentRule();
        }

        void DrawTabs()
        {
            if (tabs.Count < 2)
                return;

            var labels = new GUIContent[tabs.Count];
            var selected = 0;
            for (var i = 0; i < tabs.Count; i++)
            {
                labels[i] = new GUIContent(
                    tabs[i].label,
                    tabs[i].Installed ? "Installed in this project" : "Not installed - take a look");

                if (string.Equals(tabs[i].id, selectedProductId, StringComparison.OrdinalIgnoreCase))
                    selected = i;
            }

            var next = GUILayout.Toolbar(selected, labels);
            if (next != selected)
                selectedProductId = tabs[next].id;

            GUILayout.Space(6);
        }

        void DrawProduct(BardTreeProductInfo product)
        {
            if (product == null)
                return;

            EditorGUILayout.BeginHorizontal();
            {
                var markRect = GUILayoutUtility.GetRect(44f, 44f, GUILayout.Width(44f), GUILayout.Height(44f));
                BardTreeBrand.DrawMark(markRect, BardTreeBrand.Mark(product));

                EditorGUILayout.BeginVertical();
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label(product.Title, BardTreeBrand.Heading);
                    GUILayout.FlexibleSpace();
                    GUILayout.Label("v" + product.version, BardTreeBrand.Version);
                    EditorGUILayout.EndHorizontal();

                    if (!string.IsNullOrEmpty(product.tagline))
                        GUILayout.Label(product.tagline, BardTreeBrand.Body);
                }
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndHorizontal();

            DrawProductLinks(product);

            GUILayout.Space(8);
            GUILayout.Label("Getting started", BardTreeBrand.Heading);

            if (product.steps != null)
            {
                for (var i = 0; i < product.steps.Length; i++)
                    DrawStep(i + 1, product.steps[i]);
            }
        }

        void DrawStep(int number, GettingStartedStep step)
        {
            if (step == null)
                return;

            GUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            {
                GUILayout.Label(number + ". " + step.title, BardTreeBrand.Heading);

                if (!string.IsNullOrEmpty(step.body))
                    GUILayout.Label(step.body, BardTreeBrand.Body);

                if (step.HasAction)
                {
                    var label = string.IsNullOrEmpty(step.buttonLabel) ? step.title : step.buttonLabel;
                    if (GUILayout.Button(label))
                        RunStep(step);
                }
            }
            EditorGUILayout.EndVertical();
        }

        static void RunStep(GettingStartedStep step)
        {
            if (!string.IsNullOrEmpty(step.menuPath))
            {
                // The window cannot reference the product assemblies, so menu dispatch is the
                // only route in. A renamed menu item fails silently, hence the warning.
                if (!EditorApplication.ExecuteMenuItem(step.menuPath))
                    Debug.LogWarning($"[BardTreeLtd] Menu item not found: {step.menuPath}");
                return;
            }

            if (!string.IsNullOrEmpty(step.url))
                Application.OpenURL(step.url);
        }

        void DrawProductLinks(BardTreeProductInfo product)
        {
            GUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();
            {
                if (!string.IsNullOrEmpty(product.docsUrl) && GUILayout.Button("Documentation"))
                    Application.OpenURL(product.docsUrl);
                if (!string.IsNullOrEmpty(product.changelogUrl) && GUILayout.Button("What's new"))
                    Application.OpenURL(product.changelogUrl);
                if (!string.IsNullOrEmpty(product.discordUrl) && GUILayout.Button("Discord"))
                    Application.OpenURL(product.discordUrl);
                if (!string.IsNullOrEmpty(product.storeUrl) && GUILayout.Button("Leave a review"))
                    Application.OpenURL(product.ReviewUrl());
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>The page shown for a product the customer does not own yet.</summary>
        void DrawAdvert(BardTreeCatalogueEntry entry)
        {
            if (entry == null)
                return;

            if (entry.banner != null)
            {
                var width = Mathf.Min(EditorGUIUtility.currentViewWidth - 40f, 420f);
                var bannerRect = GUILayoutUtility.GetRect(width, width * BannerAspect);
                GUI.DrawTexture(bannerRect, entry.banner, ScaleMode.ScaleToFit);
                GUILayout.Space(8);
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(entry.Title, BardTreeBrand.Heading);
            GUILayout.FlexibleSpace();
            GUILayout.Label("Not installed", BardTreeBrand.Version);
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(entry.pitch))
                GUILayout.Label(entry.pitch, BardTreeBrand.Body);

            GUILayout.Space(8);

            if (!string.IsNullOrEmpty(entry.storeUrl))
            {
                if (GUILayout.Button("Find out more"))
                    Application.OpenURL(entry.storeUrl);
            }
            else
            {
                // Not every product has a public page yet. Say so rather than shipping a
                // button that goes nowhere.
                EditorGUILayout.HelpBox(
                    $"{entry.Title} does not have a page to link to yet. Ask on Discord and we will "
                    + "point you at the latest.",
                    MessageType.Info);

                if (catalogue != null && !string.IsNullOrEmpty(catalogue.discordUrl)
                    && GUILayout.Button("Ask on Discord"))
                {
                    Application.OpenURL(catalogue.discordUrl);
                }
            }
        }

        /// <summary>
        /// A one-line pointer per product the customer does not own. The advert itself lives on
        /// that product's tab, so this only has to get them there.
        /// </summary>
        void DrawMoreFromBardTree()
        {
            var others = tabs.FindAll(t => !t.Installed);
            if (others.Count == 0 || !SelectedTab().Installed)
                return;

            GUILayout.Space(12);
            BardTreeBrand.DrawAccentRule(1f);
            GUILayout.Space(6);
            GUILayout.Label("More from Bard Tree Ltd", BardTreeBrand.Heading);

            foreach (var tab in others)
            {
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                {
                    GUILayout.Label(tab.label, BardTreeBrand.Body);
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Take a look", GUILayout.Width(90f)))
                        selectedProductId = tab.id;
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        void DrawLegacyCleanup()
        {
            if (legacyLeftovers == null || legacyLeftovers.Count == 0)
                return;

            GUILayout.Space(12);
            EditorGUILayout.HelpBox(
                "This project still contains the old Bard Tree Ltd readme, which this window replaces. "
                + "Updating a package cannot delete files, so it has to be removed by hand.",
                MessageType.Info);

            if (GUILayout.Button("Remove legacy readme files"))
            {
                LegacyReadmeCleanup.RemoveWithPrompt();
                Reload();
            }
        }

        void DrawFooter()
        {
            BardTreeBrand.DrawAccentRule(1f);
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            {
                var enabled = BardTreeWelcomeState.AutoOpenEnabled;
                var next = GUILayout.Toggle(enabled, " Show when a product is installed or updated", EditorStyles.toolbarButton);
                if (next != enabled)
                    BardTreeWelcomeState.AutoOpenEnabled = next;

                GUILayout.FlexibleSpace();

                if (catalogue != null && !string.IsNullOrEmpty(catalogue.siteUrl)
                    && GUILayout.Button("bardtreelimited.com", EditorStyles.toolbarButton))
                {
                    Application.OpenURL(catalogue.siteUrl);
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
#endif

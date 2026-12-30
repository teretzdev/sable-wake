#if UNITY_EDITOR
using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// One numbered card in a product's getting-started list. A step either drives an
    /// existing menu item or opens a URL; <see cref="menuPath"/> wins when both are set.
    /// Menu dispatch is deliberate - BardTreeLtd.Shared.Editor cannot reference the
    /// per-product assemblies, so ExecuteMenuItem is the only decoupled way in.
    /// </summary>
    [Serializable]
    public class GettingStartedStep
    {
        public string title;
        [TextArea(2, 5)] public string body;
        public string buttonLabel;
        public string menuPath;
        public string url;

        public bool HasAction => !string.IsNullOrEmpty(menuPath) || !string.IsNullOrEmpty(url);
    }

    /// <summary>
    /// Everything the welcome window needs to know about one installed product. Each
    /// product ships exactly one of these under its own Editor folder, so the set found
    /// in a project is precisely the set of products the customer owns.
    ///
    /// <see cref="version"/> is stamped at package time by the packaging tools via the
    /// manifest's versionAsset/versionField, and is what the first-run check compares
    /// against to decide whether this is a fresh install or an update.
    /// </summary>
    [CreateAssetMenu(fileName = "ProductInfo", menuName = "BardTree Ltd/Product Info", order = 0)]
    public class BardTreeProductInfo : ScriptableObject
    {
        public string productId;
        public string displayName;
        [TextArea(2, 4)] public string tagline;

        [Tooltip("Stamped by the packaging tools. Changing it is what re-opens the welcome window.")]
        public string version = "0.0.0";

        [Tooltip("Mark drawn on dark editor skins.")]
        public Texture2D iconDark;
        [Tooltip("Mark drawn on light editor skins. Falls back to the dark mark when unset.")]
        public Texture2D iconLight;

        public string docsUrl;
        public string changelogUrl;
        public string discordUrl;
        public string storeUrl;

        public GettingStartedStep[] steps = Array.Empty<GettingStartedStep>();

        public string Title => string.IsNullOrEmpty(displayName) ? productId : displayName;

        /// <summary>The store page, opened on its reviews rather than its description.</summary>
        /// <remarks>
        /// A button offering to take someone to leave a review should land them where the
        /// review box is, not on the sales copy for a product they already own. The store reads
        /// the fragment itself, so this is the whole trick -- and a storeUrl that already names
        /// a fragment is left alone, since whoever wrote it meant somewhere specific.
        /// </remarks>
        public string ReviewUrl()
        {
            if (string.IsNullOrEmpty(storeUrl))
                return string.Empty;

            return storeUrl.Contains("#") ? storeUrl : storeUrl + "#reviews";
        }
    }
}
#endif

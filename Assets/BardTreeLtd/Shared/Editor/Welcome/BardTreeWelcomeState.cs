#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// Decides whether the welcome window should open by itself, and remembers which product
    /// version each project has already been welcomed to.
    ///
    /// State lives in EditorUserSettings rather than EditorPrefs on purpose: EditorPrefs is
    /// keyed per machine, so two projects on the same machine holding different versions of a
    /// product would overwrite each other's answer. EditorUserSettings is per project and per
    /// user, and lands in UserSettings/ which is not committed.
    ///
    /// The decision functions are static and take their inputs as arguments so the rules can
    /// be tested without an editor window, an asset, or a real settings store.
    /// </summary>
    public static class BardTreeWelcomeState
    {
        const string KeyPrefix = "BardTreeLtd.Welcome.";
        const string EnabledKey = KeyPrefix + "AutoOpen";
        const string SeenPrefix = KeyPrefix + "Seen.";

        /// <summary>Opt-out toggle. Defaults to on, so a fresh install is always greeted.</summary>
        public static bool AutoOpenEnabled
        {
            get
            {
                var stored = EditorUserSettings.GetConfigValue(EnabledKey);
                return string.IsNullOrEmpty(stored) || stored != "0";
            }
            set => EditorUserSettings.SetConfigValue(EnabledKey, value ? "1" : "0");
        }

        public static string ReadLastSeen(string productId)
        {
            if (string.IsNullOrEmpty(productId))
                return null;

            return EditorUserSettings.GetConfigValue(SeenPrefix + productId);
        }

        public static void MarkSeen(string productId, string version)
        {
            if (string.IsNullOrEmpty(productId))
                return;

            EditorUserSettings.SetConfigValue(SeenPrefix + productId, version ?? string.Empty);
        }

        /// <summary>Forgets every product, so the next domain reload greets the user again.</summary>
        public static void Reset(IEnumerable<BardTreeProductInfo> products)
        {
            if (products == null)
                return;

            foreach (var product in products)
            {
                if (product != null && !string.IsNullOrEmpty(product.productId))
                    EditorUserSettings.SetConfigValue(SeenPrefix + product.productId, null);
            }
        }

        /// <summary>
        /// The products that are either new to this project or whose version has moved since
        /// the last time we said hello. Any difference counts, in both directions - a customer
        /// rolling back to an older release is just as much a change worth surfacing.
        /// </summary>
        public static List<BardTreeProductInfo> GetProductsNeedingWelcome(
            IEnumerable<BardTreeProductInfo> products,
            Func<string, string> readLastSeen)
        {
            var pending = new List<BardTreeProductInfo>();
            if (products == null || readLastSeen == null)
                return pending;

            foreach (var product in products)
            {
                if (product == null || string.IsNullOrEmpty(product.productId))
                    continue;

                var lastSeen = readLastSeen(product.productId);
                if (string.IsNullOrEmpty(lastSeen) || lastSeen != product.version)
                    pending.Add(product);
            }

            return pending;
        }

        /// <summary>
        /// Whether to actually pop the window. Batch mode is the important one: CI drives Unity
        /// headless for tests and package exports, and a window opening there is a hang risk.
        /// </summary>
        public static bool ShouldAutoOpen(bool isBatchMode, bool autoOpenEnabled, bool isPlayMode, int pendingProductCount)
        {
            if (isBatchMode)
                return false;
            if (!autoOpenEnabled)
                return false;
            if (isPlayMode)
                return false;

            return pendingProductCount > 0;
        }
    }
}
#endif

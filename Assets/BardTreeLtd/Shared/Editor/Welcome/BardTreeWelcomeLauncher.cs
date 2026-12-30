#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.Shared.Editor.Welcome
{
    /// <summary>
    /// Opens the welcome window once per product install or update.
    ///
    /// The static constructor runs on every domain reload, so the work is deferred to
    /// delayCall - the asset database is not reliably queryable from a static constructor.
    /// </summary>
    [InitializeOnLoad]
    public static class BardTreeWelcomeLauncher
    {
        static BardTreeWelcomeLauncher()
        {
            EditorApplication.delayCall += TryOpen;
        }

        static void TryOpen()
        {
            // Cheap bail before touching the asset database: CI drives Unity headless for
            // tests and package exports, and nothing should pop a window there.
            if (Application.isBatchMode || !BardTreeWelcomeState.AutoOpenEnabled)
                return;

            var products = BardTreeProductRegistry.FindAll();
            var pending = BardTreeWelcomeState.GetProductsNeedingWelcome(products, BardTreeWelcomeState.ReadLastSeen);

            if (!BardTreeWelcomeState.ShouldAutoOpen(
                    Application.isBatchMode,
                    BardTreeWelcomeState.AutoOpenEnabled,
                    EditorApplication.isPlayingOrWillChangePlaymode,
                    pending.Count))
            {
                return;
            }

            BardTreeWelcomeWindow.Open(pending[0].productId);

            foreach (var product in pending)
                BardTreeWelcomeState.MarkSeen(product.productId, product.version);
        }

        [MenuItem("BardTreeLtd/Help/Reset Welcome State", false, 123)]
        static void ResetWelcomeState()
        {
            BardTreeWelcomeState.Reset(BardTreeProductRegistry.FindAll());
            Debug.Log("[BardTreeLtd] Welcome state reset. The welcome window will open on the next script reload.");
        }
    }
}
#endif

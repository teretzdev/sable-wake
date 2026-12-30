using UnityEngine;

#if UNITY_EDITOR
namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    /// <summary>Remembers where a flowchart window was, so a recompile does not blank it.</summary>
    /// <remarks>
    /// A domain reload destroys every managed object the editor holds, and a flowchart window keeps
    /// its whole world in plain fields: the canvas, the nodes, the pan and zoom. What it does not
    /// keep in memory is the tree itself -- AutoSave has already written that to System/Temp -- so
    /// coming back is a matter of re-importing that snapshot and remembering four values.
    ///
    /// Whether a restore is wanted at all is Save's decision rather than the caller's, so that the
    /// rule lives in one place and can be tested: a reload comes back, a window the user closed does
    /// not, and neither does a canvas that was empty when it went away.
    /// </remarks>
    public sealed class FlowchartWindowSessionState
    {
        const string ShouldRestoreKey = "shouldRestore";
        const string ModeKey = "mode";
        const string GroupNameKey = "groupName";
        const string PanXKey = "panX";
        const string PanYKey = "panY";
        const string ZoomKey = "zoom";

        readonly IFlowchartSessionStore store;
        readonly string keyPrefix;

        /// <param name="prefix">
        /// Namespaces the keys. Both editors are single-instance windows, so the window's own name is
        /// prefix enough -- it only has to stop Civil and Dialogue writing over each other.
        /// </param>
        public FlowchartWindowSessionState(IFlowchartSessionStore sessionStore, string prefix)
        {
            store = sessionStore;
            keyPrefix = prefix ?? string.Empty;
        }

        /// <summary>Records where the window was, if it is somewhere worth coming back to.</summary>
        /// <param name="isReloading">
        /// True only when a domain reload is under way. OnDisable fires identically for a reload, a
        /// window the user closed and the editor quitting, so the caller answers this from
        /// AssemblyReloadEvents rather than the window being able to work it out for itself.
        /// </param>
        /// <param name="hasNodes">
        /// False when the canvas was empty. AutoSave deletes the snapshot in that case, so there
        /// would be nothing to import and a restore would only put back a blank canvas.
        /// </param>
        public void Save(bool isReloading, bool hasNodes, FlowchartRestoreState state)
        {
            if (!isReloading || !hasNodes)
            {
                Erase();
                return;
            }

            store.SetBool(Key(ShouldRestoreKey), true);
            store.SetInt(Key(ModeKey), state.Mode);
            store.SetString(Key(GroupNameKey), state.GroupName ?? string.Empty);
            store.SetFloat(Key(PanXKey), state.Pan.x);
            store.SetFloat(Key(PanYKey), state.Pan.y);
            store.SetFloat(Key(ZoomKey), state.Zoom);
        }

        public FlowchartRestoreState Load()
        {
            if (!store.GetBool(Key(ShouldRestoreKey), false))
            {
                return Nothing();
            }

            return new FlowchartRestoreState
            {
                ShouldRestore = true,
                Mode = store.GetInt(Key(ModeKey), 0),
                GroupName = store.GetString(Key(GroupNameKey), string.Empty) ?? string.Empty,
                Pan = SanitisePan(new Vector2(
                    store.GetFloat(Key(PanXKey), 0f),
                    store.GetFloat(Key(PanYKey), 0f))),
                Zoom = SanitiseZoom(store.GetFloat(Key(ZoomKey), 1f))
            };
        }

        public void Erase()
        {
            store.EraseKey(Key(ShouldRestoreKey));
            store.EraseKey(Key(ModeKey));
            store.EraseKey(Key(GroupNameKey));
            store.EraseKey(Key(PanXKey));
            store.EraseKey(Key(PanYKey));
            store.EraseKey(Key(ZoomKey));
        }

        /// <summary>Falls back to 1 for a zoom that would make the canvas unusable.</summary>
        /// <remarks>
        /// A zero, negative or NaN zoom does not fail loudly. It collapses the canvas transform and
        /// the window comes up looking empty -- which is the exact thing this class exists to stop.
        /// Clamping to a sensible range is left to the canvas, which owns its own limits.
        /// </remarks>
        public static float SanitiseZoom(float zoom)
        {
            if (float.IsNaN(zoom) || float.IsInfinity(zoom) || zoom <= 0f)
            {
                return 1f;
            }

            return zoom;
        }

        /// <summary>Falls back to the origin for a pan that is not a real position.</summary>
        public static Vector2 SanitisePan(Vector2 pan)
        {
            if (float.IsNaN(pan.x) || float.IsNaN(pan.y)
                || float.IsInfinity(pan.x) || float.IsInfinity(pan.y))
            {
                return Vector2.zero;
            }

            return pan;
        }

        static FlowchartRestoreState Nothing()
        {
            return new FlowchartRestoreState
            {
                ShouldRestore = false,
                GroupName = string.Empty,
                Pan = Vector2.zero,
                Zoom = 1f
            };
        }

        string Key(string name)
        {
            return keyPrefix + name;
        }
    }
}
#endif

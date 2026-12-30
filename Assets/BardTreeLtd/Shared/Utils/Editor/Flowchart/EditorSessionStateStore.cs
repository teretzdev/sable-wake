#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    /// <summary>Keeps flowchart session state in UnityEditor.SessionState.</summary>
    /// <remarks>
    /// SessionState rather than [SerializeField] on the window, and the difference is the whole
    /// reason this class exists. Both survive a domain reload, but a serialized field is also
    /// written into the saved window layout, so a "restore me" flag can come back days later and
    /// reload a snapshot over assets that have since moved on. SessionState is wiped when the editor
    /// process ends, which is exactly the lifetime wanted here.
    /// </remarks>
    public sealed class EditorSessionStateStore : IFlowchartSessionStore
    {
        public bool GetBool(string key, bool defaultValue) => SessionState.GetBool(key, defaultValue);

        public void SetBool(string key, bool value) => SessionState.SetBool(key, value);

        public int GetInt(string key, int defaultValue) => SessionState.GetInt(key, defaultValue);

        public void SetInt(string key, int value) => SessionState.SetInt(key, value);

        public float GetFloat(string key, float defaultValue) => SessionState.GetFloat(key, defaultValue);

        public void SetFloat(string key, float value) => SessionState.SetFloat(key, value);

        public string GetString(string key, string defaultValue) => SessionState.GetString(key, defaultValue);

        public void SetString(string key, string value) => SessionState.SetString(key, value);

        /// <summary>Removes a key, whatever type was stored under it.</summary>
        /// <remarks>
        /// SessionState erases per type rather than per key, and a caller erasing state it is
        /// abandoning should not have to remember which "shouldRestore" was written as. These keys
        /// are namespaced by the window that owns them, so clearing all four is safe.
        /// </remarks>
        public void EraseKey(string key)
        {
            SessionState.EraseBool(key);
            SessionState.EraseInt(key);
            SessionState.EraseFloat(key);
            SessionState.EraseString(key);
        }
    }
}
#endif

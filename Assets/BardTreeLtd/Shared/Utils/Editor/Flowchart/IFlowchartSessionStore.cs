#if UNITY_EDITOR
namespace BardTreeLtd.Shared.Utils.Editor.Flowchart
{
    /// <summary>The key-value store a flowchart window's session state is kept in.</summary>
    /// <remarks>
    /// A seam in the style of IFileHelper. The real store is UnityEditor.SessionState, which needs a
    /// running editor; behind this interface the rules about what is worth restoring are ordinary
    /// code and can be tested.
    /// </remarks>
    public interface IFlowchartSessionStore
    {
        bool GetBool(string key, bool defaultValue);

        void SetBool(string key, bool value);

        int GetInt(string key, int defaultValue);

        void SetInt(string key, int value);

        float GetFloat(string key, float defaultValue);

        void SetFloat(string key, float value);

        string GetString(string key, string defaultValue);

        void SetString(string key, string value);

        void EraseKey(string key);
    }
}
#endif

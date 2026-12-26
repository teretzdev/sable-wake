// Save file shape for Breachline (port of src/game/save.ts). Plain JSON, versioned.

using System;

namespace Breachline.Core
{
    public static class Save
    {
        public const int SaveVersion = 1;

        public static bool TryParseSave(string raw, out object state, out string savedAt)
        {
            state = null;
            savedAt = "";
            try
            {
                var root = MiniJson.Parse(raw) as System.Collections.Generic.Dictionary<string, object>;
                if (root == null) return false;
                if (!root.TryGetValue("saveVersion", out var ver) || !(ver is double v) || (int)v != SaveVersion || v != SaveVersion) return false;
                if (!root.TryGetValue("state", out var st) || !(st is System.Collections.Generic.Dictionary<string, object>)) return false;
                state = st;
                savedAt = root.GetStr("savedAt");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

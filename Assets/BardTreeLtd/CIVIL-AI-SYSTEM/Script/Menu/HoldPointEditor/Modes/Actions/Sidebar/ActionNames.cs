#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Menu.HoldPointEditor.Actions
{
    // An action POI's type is what an Action node's POI Action dropdown names.
    internal static class ActionNames
    {
        const string ACTION_POI_COLLECTION = "Action";

        static POITypeCollection Types()
        {
            return SettingsLoader.GetModuleSettings()?.GetPOITypeGroupRepository()?.GetCollection(ACTION_POI_COLLECTION);
        }

        public static List<string> TypeNames()
        {
            return Types()?.GetKeys().ToList() ?? new List<string>();
        }

        public static string TypeName(int id)
        {
            try
            {
                var name = Types()?.GetById(id);

                if (!string.IsNullOrEmpty(name))
                    return name;
            }
            catch (InvalidOperationException)
            {
                // GetById throws for an id the collection does not hold.
            }

            return $"Action {id}";
        }

        public static int TypeId(string name, int fallback)
        {
            var types = Types();

            return types != null && types.GetKeys().Contains(name) ? types.GetId(name) ?? fallback : fallback;
        }

        // Next id after the highest, so no existing POI or Action node changes meaning.
        public static bool TryAdd(string name, out int id, out string error)
        {
            return TryAdd(Types(), name, out id, out error);
        }

        internal static bool TryAdd(POITypeCollection types, string name, out int id, out string error)
        {
            id = -1;
            name = name?.Trim();

            if (types == null)
            {
                error = "No Action POI type collection is set up in the Civil AI settings.";
                return false;
            }

            if (string.IsNullOrEmpty(name))
            {
                error = "Give the action a name.";
                return false;
            }

            if (types.GetKeys().Any(key => string.Equals(key, name, StringComparison.OrdinalIgnoreCase)))
            {
                error = $"There is already an action called {name}.";
                return false;
            }

            id = types.collection.Count == 0 ? 0 : types.collection.Values.Max() + 1;

            Undo.RecordObject(types, "Add Action Type");
            types.collection.Add(name, id);
            EditorUtility.SetDirty(types);

            if (EditorUtility.IsPersistent(types))
                AssetDatabase.SaveAssetIfDirty(types);

            // Refreshes the dropdowns of an open behaviour graph, as an inspector edit would.
            types.OnValidate();

            error = null;
            return true;
        }
    }
}
#endif

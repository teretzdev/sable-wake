// Copyright (c) Pixel Crushers. All rights reserved.

using UnityEngine;

namespace PixelCrushers.QuestMachine
{

    /// <summary>
    /// Quest Machine utility functions for working with strings.
    /// </summary>
    public static class QuestStringUtility
    {

        /// <summary>
        /// Returns the part of a string field after the rightmost slash character, 
        /// or the whole string if it doesn't contain a slash.
        /// </summary>
        public static string GetStringAfterLastSlash(StringField stringField) => GetStringAfterLastSlash(StringField.GetStringValue(stringField));

        /// <summary>
        /// Returns the part of a string field after the rightmost slash character, 
        /// or the whole string if it doesn't contain a slash.
        /// </summary>
        public static string GetStringAfterLastSlash(string s)
        { 
            var index = s.LastIndexOf('/');
            return index == -1 || index == s.Length - 1 ? s : s.Substring(index + 1);
        }

    }

}

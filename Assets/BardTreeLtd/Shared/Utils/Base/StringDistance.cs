using System;

namespace BardTreeLtd.Shared.Utils.Base
{
    public static class StringDistance
    {
        public static int Levenshtein(string left, string right, bool ignoreCase = true)
        {
            left ??= string.Empty;
            right ??= string.Empty;

            if (left.Length == 0)
                return right.Length;

            if (right.Length == 0)
                return left.Length;

            var previous = new int[right.Length + 1];
            var current = new int[right.Length + 1];

            for (var j = 0; j <= right.Length; j++)
                previous[j] = j;

            for (var i = 1; i <= left.Length; i++)
            {
                current[0] = i;

                for (var j = 1; j <= right.Length; j++)
                {
                    var substitution = SameChar(left[i - 1], right[j - 1], ignoreCase) ? 0 : 1;
                    current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + substitution);
                }

                (previous, current) = (current, previous);
            }

            return previous[right.Length];
        }

        static bool SameChar(char left, char right, bool ignoreCase)
        {
            return ignoreCase ? char.ToUpperInvariant(left) == char.ToUpperInvariant(right) : left == right;
        }
    }
}

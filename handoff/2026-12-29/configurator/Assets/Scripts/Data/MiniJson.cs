// Tiny JSON reader for the Ironhold mech kit and roster data in StreamingAssets/data.
// The kit JSON is maps keyed by part id, so it cannot use JsonUtility. Ported from
// unity/Breachline/Assets/Scripts/Core/MiniJson.cs (namespace Breachline.Data now).
// No UnityEngine dependency.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Breachline.Data
{
    public static class MiniJson
    {
        public static object Parse(string json)
        {
            int i = 0;
            if (json == null) throw new ArgumentNullException(nameof(json));
            // Skip a UTF-8 BOM if present.
            if (json.Length > 0 && json[0] == '\uFEFF') i = 1;
            var value = ParseValue(json, ref i);
            SkipWs(json, ref i);
            if (i < json.Length) throw new FormatException("Unexpected trailing text at " + i);
            return value;
        }

        public static Dictionary<string, object> ParseObject(string json)
        {
            var v = Parse(json);
            if (v is Dictionary<string, object> d) return d;
            throw new FormatException("JSON root is not an object");
        }

        private static void SkipWs(string s, ref int i)
        {
            while (i < s.Length)
            {
                char c = s[i];
                if (c == ' ' || c == '\n' || c == '\r' || c == '\t') i++;
                else break;
            }
        }

        private static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) throw new FormatException("Unexpected end of JSON");
            char c = s[i];
            if (c == '{') return ParseObj(s, ref i);
            if (c == '[') return ParseArr(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't') { Expect(s, ref i, "true"); return true; }
            if (c == 'f') { Expect(s, ref i, "false"); return false; }
            if (c == 'n') { Expect(s, ref i, "null"); return null; }
            return ParseNumber(s, ref i);
        }

        private static void Expect(string s, ref int i, string word)
        {
            if (i + word.Length > s.Length || string.CompareOrdinal(s, i, word, 0, word.Length) != 0)
                throw new FormatException("Bad literal at " + i);
            i += word.Length;
        }

        private static Dictionary<string, object> ParseObj(string s, ref int i)
        {
            var d = new Dictionary<string, object>();
            i++; // {
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == '}') { i++; return d; }
            while (true)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != '"') throw new FormatException("Expected key at " + i);
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != ':') throw new FormatException("Expected : at " + i);
                i++;
                d[key] = ParseValue(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("Unclosed object");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return d; }
                throw new FormatException("Expected , or } at " + i);
            }
        }

        private static List<object> ParseArr(string s, ref int i)
        {
            var list = new List<object>();
            i++; // [
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == ']') { i++; return list; }
            while (true)
            {
                list.Add(ParseValue(s, ref i));
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("Unclosed array");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return list; }
                throw new FormatException("Expected , or ] at " + i);
            }
        }

        private static string ParseString(string s, ref int i)
        {
            var sb = new StringBuilder();
            i++; // opening quote
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) break;
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > s.Length) throw new FormatException("Bad unicode escape");
                        sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: throw new FormatException("Bad escape at " + (i - 1));
                }
            }
            throw new FormatException("Unclosed string");
        }

        private static object ParseNumber(string s, ref int i)
        {
            int start = i;
            if (s[i] == '-') i++;
            while (i < s.Length && char.IsDigit(s[i])) i++;
            if (i < s.Length && s[i] == '.') { i++; while (i < s.Length && char.IsDigit(s[i])) i++; }
            if (i < s.Length && (s[i] == 'e' || s[i] == 'E'))
            {
                i++;
                if (i < s.Length && (s[i] == '+' || s[i] == '-')) i++;
                while (i < s.Length && char.IsDigit(s[i])) i++;
            }
            return double.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
        }
    }

    // Small typed accessors over MiniJson dictionaries and lists.
    public static class J
    {
        public static Dictionary<string, object> Obj(object o) => o as Dictionary<string, object> ?? new Dictionary<string, object>();
        public static List<object> Arr(object o) => o as List<object> ?? new List<object>();

        public static Dictionary<string, object> GetObj(this Dictionary<string, object> d, string key)
            => d.TryGetValue(key, out var v) ? Obj(v) : new Dictionary<string, object>();

        public static List<object> GetArr(this Dictionary<string, object> d, string key)
            => d.TryGetValue(key, out var v) ? Arr(v) : new List<object>();

        public static string GetStr(this Dictionary<string, object> d, string key, string def = "")
            => d.TryGetValue(key, out var v) && v is string s ? s : def;

        public static double GetNum(this Dictionary<string, object> d, string key, double def = 0)
            => d.TryGetValue(key, out var v) && v is double n ? n : def;

        public static int GetInt(this Dictionary<string, object> d, string key, int def = 0)
            => d.TryGetValue(key, out var v) && v is double n ? (int)n : def;

        public static bool GetBool(this Dictionary<string, object> d, string key, bool def = false)
            => d.TryGetValue(key, out var v) && v is bool b ? b : def;

        public static double Num(object o, double def = 0) => o is double n ? n : def;
        public static string Str(object o) => o is string s ? s : "";
        public static bool Bool(object o) => o is bool b && b;
        public static double GetAt(this List<object> l, int i, double def = 0) => i >= 0 && i < l.Count ? Num(l[i], def) : def;
        public static string GetStrAt(this List<object> l, int i) => i >= 0 && i < l.Count ? Str(l[i]) : "";
    }
}

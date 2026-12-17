using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QuickRemoteStorageBox
{
    public static class TextUtil
    {
        public static int CountTextElements(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }
            return new StringInfo(text).LengthInTextElements;
        }

        public static string TruncateTextElements(string text, int max)
        {
            if (string.IsNullOrEmpty(text) || max <= 0)
            {
                return "";
            }
            StringInfo info = new StringInfo(text);
            if (info.LengthInTextElements <= max)
            {
                return text;
            }
            return info.SubstringByTextElements(0, max);
        }

        public static string TruncateWithEllipsis(string text, int max)
        {
            if (string.IsNullOrEmpty(text) || max <= 0)
            {
                return "";
            }
            StringInfo info = new StringInfo(text);
            if (info.LengthInTextElements <= max)
            {
                return text;
            }
            return info.SubstringByTextElements(0, max) + "...";
        }

        public static string FormatNames(IEnumerable<string> names, bool historical)
        {
            if (names == null)
            {
                return "";
            }
            StringBuilder builder = new StringBuilder();
            foreach (string name in names)
            {
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }
                if (builder.Length > 0)
                {
                    builder.Append(' ');
                }
                builder.Append(name);
            }
            string text = builder.ToString();
            if (text.Length == 0)
            {
                return "";
            }
            text = TruncateWithEllipsis(text, 30);
            return historical ? Locale.T("（之前） ", "(previously) ") + text : text;
        }
    }
}

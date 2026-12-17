using System.Globalization;

namespace QuickRemoteStorageBox
{
    public static class Locale
    {
        public static bool IsZh = true;

        public static string T(string zh, string en)
        {
            return IsZh ? zh : en;
        }

        public static string Compact(long v)
        {
            if (v < 0)
            {
                v = 0;
            }
            if (v < 10000)
            {
                return v.ToString(CultureInfo.InvariantCulture);
            }
            if (IsZh)
            {
                if (v >= 100000000)
                {
                    return Trim((double)v / 100000000.0) + "亿";
                }
                return Trim((double)v / 10000.0) + "W";
            }
            if (v >= 1000000)
            {
                return Trim((double)v / 1000000.0) + "M";
            }
            return Trim((double)v / 1000.0) + "K";
        }

        public static string Exact(long v)
        {
            return v.ToString("N0", CultureInfo.InvariantCulture);
        }

        private static string Trim(double d)
        {
            if (d >= 100.0)
            {
                return ((long)d).ToString(CultureInfo.InvariantCulture);
            }
            return d.ToString("0.#", CultureInfo.InvariantCulture);
        }
    }
}

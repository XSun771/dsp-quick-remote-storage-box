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

        public static string CategoryName(int type)
        {
            switch (type)
            {
                case 1:
                    return T("资源", "Resource");
                case 2:
                    return T("材料", "Material");
                case 3:
                    return T("组件", "Component");
                case 4:
                    return T("成品", "Product");
                case 5:
                    return T("物流", "Logistics");
                case 6:
                    return T("生产", "Production");
                case 7:
                    return T("装饰", "Decoration");
                case 8:
                    return T("炮塔", "Turret");
                case 9:
                    return T("防御", "Defense");
                case 10:
                    return T("黑雾", "Dark Fog");
                case 11:
                    return T("矩阵", "Matrix");
                default:
                    return T("未知", "Unknown");
            }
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

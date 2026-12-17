using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class PanelLayout
    {
        public const int Cols = 12;
        public const float Gap = 4f;
        public const float Pad = 10f;
        public const float TopBar = 24f;
        public const float TabH = 28f;
        public const float Gutter = 14f;
        public const float BottomReserve = 18f;
        public const float MinCell = 36f;
        public const float MaxCell = 120f;
        public const float MinWinH = 320f;
        public const float MinWinW = 510f;
        public const float MaxWinW = 1518f;

        public static void ClampWindowSize(ref float w, ref float h, float screenW, float screenH)
        {
            float minWidth = MinWinW;
            float maxWidth = Mathf.Min(MaxWinW, screenW);
            if (maxWidth < minWidth)
            {
                maxWidth = minWidth;
            }
            float minHeight = Mathf.Min(MinWinH, screenH);
            float maxHeight = Mathf.Max(minHeight, screenH);
            w = Mathf.Clamp(w, minWidth, maxWidth);
            h = Mathf.Clamp(h, minHeight, maxHeight);
        }

        public static PanelMetrics Measure(float w, float h)
        {
            PanelMetrics result = default(PanelMetrics);
            result.W = w;
            result.H = h;
            float minContent = 476f;
            result.ContentWidth = Mathf.Max(minContent, w - Pad * 2f - Gutter);
            result.Pitch = (result.ContentWidth + Gap) / Cols;
            result.Cell = Mathf.Max(8f, result.Pitch - Gap);
            result.ViewHeight = Mathf.Max(40f, h - 52f - 18f);
            result.VisibleRows = result.Pitch < 1f
                ? 1
                : Mathf.Max(1, Mathf.FloorToInt((result.ViewHeight + Gap) / result.Pitch));
            return result;
        }
    }
}

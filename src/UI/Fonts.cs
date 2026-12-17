using System;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class Fonts
    {
        public static Font UiFont;
        private static bool _isZh = true;
        private static bool _resolved;

        public static void Ensure(bool zh)
        {
            if (_resolved && UiFont != null && _isZh == zh)
            {
                return;
            }
            _resolved = true;
            _isZh = zh;
            UiFont = null;
            string[] zhFonts =
            {
                "Microsoft YaHei UI", "Microsoft YaHei", "微软雅黑",
                "PingFang SC", "Hiragino Sans GB", "Noto Sans CJK SC",
                "Source Han Sans CN", "WenQuanYi Micro Hei", "SimHei", "Arial Unicode MS"
            };
            string[] enFonts =
            {
                "Segoe UI", "Microsoft YaHei UI", "Arial", "Helvetica Neue",
                "Noto Sans", "PingFang SC", "Source Han Sans CN", "Microsoft YaHei"
            };
            try
            {
                UiFont = Font.CreateDynamicFontFromOSFont(zh ? zhFonts : enFonts, 14);
            }
            catch (Exception ex)
            {
                Log.Warn("创建系统字体失败: " + ex.Message);
            }
            if (!Usable(UiFont))
            {
                UiFont = FindGameFont() ?? UiFont;
            }
            if (UiFont == null)
            {
                try
                {
                    UiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                catch
                {
                }
            }
            if (UiFont == null)
            {
                try
                {
                    UiFont = GUI.skin != null ? GUI.skin.font : null;
                }
                catch
                {
                }
            }
            Log.Info("界面字体: " + (UiFont != null ? UiFont.name : "(default)"));
        }

        private static bool Usable(Font font)
        {
            if (font == null)
            {
                return false;
            }
            try
            {
                return font.HasCharacter('A') && font.HasCharacter('测') && font.HasCharacter('箱');
            }
            catch
            {
                return true;
            }
        }

        private static Font FindGameFont()
        {
            Font fallback = null;
            try
            {
                Font[] fonts = Resources.FindObjectsOfTypeAll<Font>();
                if (fonts == null)
                {
                    return null;
                }
                foreach (Font font in fonts)
                {
                    if (font == null || !Usable(font))
                    {
                        continue;
                    }
                    if (fallback == null)
                    {
                        fallback = font;
                    }
                    string name = (font.name ?? "").ToLowerInvariant();
                    if (name.Contains("cjk") || name.Contains("han")
                        || name.Contains("yahei") || name.Contains("hei"))
                    {
                        return font;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn("查找游戏字体失败: " + ex.Message);
            }
            return fallback;
        }
    }
}

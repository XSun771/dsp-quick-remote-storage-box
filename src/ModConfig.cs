using System;
using BepInEx.Configuration;
using UnityEngine;

namespace QuickRemoteStorageBox
{
    public static class ModConfig
    {
        public static ConfigEntry<KeyboardShortcut> Hotkey;
        public static ConfigEntry<string> Language;
        public static ConfigEntry<int> RefreshHz;
        public static ConfigEntry<bool> ShowEmptyBoxes;
        public static ConfigEntry<bool> ShowAllPlanets;
        public static ConfigEntry<bool> DropsSortByCount;
        public static ConfigEntry<bool> KeepEnemyDrops;
        public static ConfigEntry<float> WindowX;
        public static ConfigEntry<float> WindowY;
        public static ConfigEntry<float> WindowW;
        public static ConfigEntry<float> WindowH;

        public const float DefaultWindowW = 798f;
        public const float DefaultWindowH = 580f;

        public static void Init(ConfigFile cfg)
        {
            Hotkey = cfg.Bind<KeyboardShortcut>(
                "General", "Hotkey", new KeyboardShortcut(KeyCode.F9),
                "打开/关闭面板的快捷键。默认 F9。");
            Language = cfg.Bind<string>(
                "General", "Language", "auto",
                new ConfigDescription(
                    "界面语言：auto / zh / en",
                    new AcceptableValueList<string>("auto", "zh", "en")));
            RefreshHz = cfg.Bind<int>(
                "General", "RefreshHz", 60,
                new ConfigDescription(
                    "面板打开时每秒刷新次数（1~240）。",
                    new AcceptableValueRange<int>(1, 240)));
            ShowEmptyBoxes = cfg.Bind<bool>(
                "General", "ShowEmptyBoxes", true,
                "原版分类页签是否显示空储物箱。访问记录页签始终显示已访问的空箱。");
            ShowAllPlanets = cfg.Bind<bool>(
                "General", "ShowAllPlanets", true,
                "true = 显示所有星球；false = 只显示当前星球。");
            DropsSortByCount = cfg.Bind<bool>(
                "Drops", "SortByCount", false,
                "掉落物页签：true = 按数量降序；false = 按物品格位排序。");
            KeepEnemyDrops = cfg.Bind<bool>(
                "Drops", "KeepEnemyDrops", false,
                "为 true 时阻止黑雾地面掉落自动消失。默认关闭。");
            WindowX = cfg.Bind<float>(
                "Window", "X", -1f,
                "面板左上角 X 坐标；-1 表示自动居中。");
            WindowY = cfg.Bind<float>(
                "Window", "Y", -1f,
                "面板左上角 Y 坐标；-1 表示自动居中。");
            WindowW = cfg.Bind<float>(
                "Window", "W", DefaultWindowW,
                "面板宽度（1080p 基准）。");
            WindowH = cfg.Bind<float>(
                "Window", "H", DefaultWindowH,
                "面板高度（1080p 基准）。");
        }

        public static void RefreshLocale()
        {
            Locale.IsZh = ResolveChinese();
        }

        private static bool ResolveChinese()
        {
            try
            {
                string lang = Language != null ? Language.Value : "auto";
                if (string.Equals(lang, "zh", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                return Localization.isZHCN;
            }
            catch
            {
                try
                {
                    return Application.systemLanguage == SystemLanguage.ChineseSimplified
                        || Application.systemLanguage == SystemLanguage.ChineseTraditional
                        || Application.systemLanguage == SystemLanguage.Chinese;
                }
                catch
                {
                    return true;
                }
            }
        }
    }
}

using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using QuickRemoteStorageBox.UI;
using UnityEngine;

namespace QuickRemoteStorageBox
{
    [BepInPlugin(Guid, DisplayName, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "top.valiantxavier.quick-remote-storage-box";
        public const string DisplayName = "Quick Remote Storage Box";
        public const string Version = "1.0.0";

        private Harmony _harmony;

        private void Awake()
        {
            Log.Source = Logger;
            try
            {
                ModConfig.Init(Config);
                ModConfig.RefreshLocale();
                AppState.Instance.LoadFromConfig();
                _harmony = new Harmony(Guid);
                PatchCritical();
                Log.Info("Quick Remote Storage Box 已加载（"
                    + (Locale.IsZh ? "中文" : "English") + "），热键 "
                    + (ModConfig.Hotkey != null ? ModConfig.Hotkey.Value.ToString() : "F9"));
            }
            catch (Exception ex)
            {
                Log.Error("初始化失败: " + ex);
            }
        }

        private void Update()
        {
            try
            {
                MainWindow.Tick();
            }
            catch (Exception ex)
            {
                Log.Error("Update 异常: " + ex);
            }
        }

        private void OnGUI()
        {
            try
            {
                MainWindow.Draw();
            }
            catch (Exception ex)
            {
                Log.Error("OnGUI 异常: " + ex);
            }
        }

        private void OnDestroy()
        {
            try
            {
                if (_harmony != null)
                {
                    _harmony.UnpatchSelf();
                }
            }
            catch
            {
            }
            try
            {
                UiBlocker.Dispose();
            }
            catch
            {
            }
            Log.Info("Quick Remote Storage Box 已卸载。");
        }

        private void PatchCritical()
        {
            Patch(typeof(VFInput), "OnUpdate", null,
                prefix: AccessTools.Method(typeof(VfInputOnUpdatePatch), "Prefix"),
                required: false);
            Patch(typeof(VFInput), "UpdateGameStates", null,
                postfix: AccessTools.Method(typeof(VfInputUpdateGameStatesPatch), "Postfix"));
            Patch(typeof(UIGame), "OnPlayerInspecteeChange",
                new[] { typeof(EObjectType), typeof(int) },
                prefix: AccessTools.Method(typeof(UIGameInspecteeChangePatch), "Prefix"));
            Patch(typeof(UIStorageWindow), "_OnUpdate", null,
                prefix: AccessTools.Method(typeof(StorageWindowUpdatePatch), "Prefix"));
            Patch(typeof(UIStorageWindow), "_OnClose", null,
                postfix: AccessTools.Method(typeof(StorageWindowClosePatch), "Postfix"),
                finalizer: AccessTools.Method(typeof(StorageWindowClosePatch), "Finalizer"));
            Patch(typeof(UIStorageWindow), "_OnOpen", null,
                prefix: AccessTools.Method(typeof(StorageWindowOpenInterceptPatch), "Prefix"));
            Patch(typeof(UIGame), "_OnUpdate", null,
                prefix: AccessTools.Method(typeof(UIGameUpdateEscapeGuardPatch), "Prefix"));
            Patch(typeof(TrashSystem), "AddTrashFromGroundEnemy",
                new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(PlanetFactory) },
                prefix: AccessTools.Method(typeof(TrashDropLifePatch), "Prefix"),
                required: false);
        }

        private void Patch(
            Type type,
            string name,
            Type[] args,
            MethodInfo prefix = null,
            MethodInfo postfix = null,
            MethodInfo finalizer = null,
            bool required = true)
        {
            string label = type.Name + "." + name;
            try
            {
                MethodInfo method = AccessTools.Method(type, name, args);
                if (method == null)
                {
                    if (required)
                    {
                        Log.Error("挂钩失败，找不到方法：" + label);
                    }
                    else
                    {
                        Log.Warn("可选挂钩未找到方法，已跳过：" + label);
                    }
                    return;
                }
                _harmony.Patch(
                    method,
                    prefix != null ? new HarmonyMethod(prefix) : null,
                    postfix != null ? new HarmonyMethod(postfix) : null,
                    null,
                    finalizer != null ? new HarmonyMethod(finalizer) : null,
                    null);
                Log.Info("已挂钩 " + label);
            }
            catch (Exception ex)
            {
                Log.Error("挂钩失败 " + label + "：" + ex);
            }
        }
    }
}

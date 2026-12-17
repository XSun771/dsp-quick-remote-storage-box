using System;
using QuickRemoteStorageBox.Game;

namespace QuickRemoteStorageBox
{
    internal static class VfInputUpdateGameStatesPatch
    {
        private static void Postfix()
        {
            try
            {
                if (NativeStorage.Opening || NativeStorage.SessionActive)
                {
                    VFInput.escape = false;
                    VFInput.delayedEscape = false;
                }
                if (UI.RenameUi.Focused)
                {
                    VFInput.inputing = true;
                    VFInput.escape = false;
                    VFInput.delayedEscape = false;
                }
                AppState state = AppState.Instance;
                if (state.Open && state.Visible)
                {
                    VFInput.escape = false;
                    VFInput.delayedEscape = false;
                    if (UI.MainWindow.PointerOverWindow)
                    {
                        VFInput.onGUI = true;
                        VFInput.onGUIOperate = true;
                    }
                }
                else if (EscapeGuard.IsActive)
                {
                    VFInput.escape = false;
                    VFInput.delayedEscape = false;
                }
            }
            catch
            {
            }
        }
    }

    internal static class VfInputOnUpdatePatch
    {
        private static void Prefix()
        {
            try
            {
                if (UI.RenameUi.Focused)
                {
                    VFInput.inputing = true;
                }
            }
            catch
            {
            }
        }
    }

    internal static class UIGameInspecteeChangePatch
    {
        private static bool Prefix()
        {
            return !NativeStorage.SuppressInspect;
        }
    }

    internal static class StorageWindowUpdatePatch
    {
        private static void Prefix(UIStorageWindow __instance)
        {
            NativeStorage.PrepareUpdate(__instance);
        }
    }

    internal static class StorageWindowClosePatch
    {
        private static void Postfix()
        {
            NativeStorage.HandleWindowClosed();
        }

        private static Exception Finalizer(Exception __exception)
        {
            NativeStorage.HandleWindowClosed();
            return __exception;
        }
    }

    internal static class StorageWindowOpenInterceptPatch
    {
        private static bool Prefix(UIStorageWindow __instance)
        {
            return !NativeStorage.TryConsumePendingOpen(__instance);
        }
    }

    internal static class UIGameUpdateEscapeGuardPatch
    {
        private static void Prefix()
        {
            if (!NativeStorage.Opening && !NativeStorage.SessionActive)
            {
                return;
            }
            try
            {
                VFInput.escape = false;
                VFInput.delayedEscape = false;
            }
            catch
            {
            }
        }
    }

    internal static class TrashDropLifePatch
    {
        private const int MaxKeptTrash = 20000;

        private static void Prefix(TrashSystem __instance, ref int life)
        {
            try
            {
                if (ModConfig.KeepEnemyDrops != null
                    && ModConfig.KeepEnemyDrops.Value
                    && __instance != null
                    && __instance.trashCount < MaxKeptTrash)
                {
                    life = 0;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("KeepEnemyDrops 补丁异常: " + ex.Message);
            }
        }
    }
}

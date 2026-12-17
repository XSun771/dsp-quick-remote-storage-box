using System;
using System.Collections.Generic;
using System.Reflection;
using QuickRemoteStorageBox.Data;
using UnityEngine;

namespace QuickRemoteStorageBox.Game
{
    public static class NativeStorage
    {
        private static FieldInfo _storageIdField;
        private static bool _pendingOpen;
        private static PlanetFactory _pendingFactory;
        private static FactoryStorage _pendingStorage;
        private static int _pendingStorageId;

        public static bool SessionActive { get; private set; }
        public static int SessionStorageId { get; private set; }
        public static PlanetFactory SessionFactory { get; private set; }
        public static string SessionKey { get; private set; } = "";
        public static bool Opening { get; private set; }
        public static string LastFailure { get; private set; } = "";

        public static bool SuppressInspect
        {
            get { return SessionActive || Opening; }
        }

        public static void SetPendingOpen(PlanetFactory factory, FactoryStorage storage, int storageId)
        {
            _pendingOpen = factory != null && storage != null && storageId > 0;
            _pendingFactory = factory;
            _pendingStorage = storage;
            _pendingStorageId = storageId;
        }

        public static void ClearPendingOpen()
        {
            _pendingOpen = false;
            _pendingFactory = null;
            _pendingStorage = null;
            _pendingStorageId = 0;
        }

        public static bool TryConsumePendingOpen(UIStorageWindow window)
        {
            if (!_pendingOpen || window == null)
            {
                return false;
            }
            _pendingOpen = false;
            PlanetFactory factory = _pendingFactory;
            FactoryStorage storage = _pendingStorage;
            int storageId = _pendingStorageId;
            _pendingFactory = null;
            _pendingStorage = null;
            _pendingStorageId = 0;
            try
            {
                window.factory = factory;
                window.factoryStorage = storage;
                window.player = GameMain.mainPlayer;
                window.history = GameMain.history;
                window.storageId = storageId;
                try
                {
                    window.transform.SetAsLastSibling();
                }
                catch
                {
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("拦截原生窗口打开流程失败: " + ex);
                return true;
            }
        }

        public static void ClearSession()
        {
            SessionActive = false;
            SessionStorageId = 0;
            SessionFactory = null;
            SessionKey = "";
        }

        public static void HandleWindowClosed()
        {
            if (!SessionActive)
            {
                ClearSession();
                return;
            }
            string key = SessionKey;
            List<int> ids = null;
            bool valid = false;
            bool canUpdate = false;
            try
            {
                canUpdate = GameMain.data != null && GameMain.mainPlayer != null && GameMain.isRunning;
            }
            catch
            {
            }
            try
            {
                if (canUpdate && SessionBindingValid())
                {
                    StorageComponent storage = SessionFactory.factoryStorage.storagePool[SessionStorageId];
                    ids = StorageContent.ReadItemIds(storage);
                    valid = true;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("原生储物箱关闭时读取内容失败: " + ex.Message);
            }
            ClearSession();
            if (!valid || string.IsNullOrEmpty(key))
            {
                return;
            }
            try
            {
                SaveDatabase.OnNativeStorageClosed(key, ids);
            }
            catch (Exception ex)
            {
                Log.Warn("记录原生储物箱关闭内容失败: " + ex.Message);
            }
        }

        public static bool SessionBindingValid()
        {
            if (!SessionActive || SessionFactory == null || SessionFactory.factoryStorage == null)
            {
                return false;
            }
            FactoryStorage factoryStorage = SessionFactory.factoryStorage;
            int storageId = SessionStorageId;
            if (storageId <= 0 || factoryStorage.storagePool == null)
            {
                return false;
            }
            if (storageId >= factoryStorage.storageCursor || storageId >= factoryStorage.storagePool.Length)
            {
                return false;
            }
            StorageComponent storage = factoryStorage.storagePool[storageId];
            return storage != null && storage.id == storageId;
        }

        public static void PrepareUpdate(UIStorageWindow window)
        {
            if (!SessionActive || window == null || !((ManualBehaviour)window).active || !SessionBindingValid())
            {
                return;
            }
            if (window.storageId != SessionStorageId
                || window.factory != SessionFactory
                || window.factoryStorage != SessionFactory.factoryStorage)
            {
                Rebind(window);
            }
        }

        private static bool Rebind(UIStorageWindow window)
        {
            if (window == null || SessionFactory == null || SessionFactory.factoryStorage == null)
            {
                return false;
            }
            if (!SessionBindingValid())
            {
                return false;
            }
            window.factory = SessionFactory;
            window.factoryStorage = SessionFactory.factoryStorage;
            window.player = GameMain.mainPlayer;
            window.history = GameMain.history;
            ResetStorageId(window);
            window.storageId = SessionStorageId;
            return window.storageId == SessionStorageId;
        }

        public static void Tick()
        {
            if (!SessionActive)
            {
                return;
            }
            UIStorageWindow window = FindWindow();
            if (window == null || !((ManualBehaviour)window).active)
            {
                HandleWindowClosed();
                return;
            }
            if (window.storageId != SessionStorageId
                || window.factory != SessionFactory
                || (SessionFactory != null && window.factoryStorage != SessionFactory.factoryStorage))
            {
                if (!Rebind(window))
                {
                    HandleWindowClosed();
                }
            }
        }

        private static UIStorageWindow FindWindow()
        {
            try
            {
                UIRoot root = UIRoot.instance;
                if (root == null || root.uiGame == null)
                {
                    return null;
                }
                return root.uiGame.storageWindow;
            }
            catch
            {
                return null;
            }
        }

        public static bool TryOpen(StorageInfo box)
        {
            if (Opening)
            {
                return false;
            }
            Opening = true;
            try
            {
                return TryOpenInternal(box);
            }
            finally
            {
                Opening = false;
            }
        }

        private static bool TryOpenInternal(StorageInfo box)
        {
            LastFailure = "";
            if (box == null)
            {
                return Fail("box 为空");
            }
            try
            {
                VFInput.escape = false;
                VFInput.delayedEscape = false;
            }
            catch
            {
            }
            if (box.StorageId <= 0)
            {
                return Fail("storageId 无效 (" + box.StorageId + ")");
            }
            try
            {
                UIRoot root = UIRoot.instance;
                if (root == null || root.uiGame == null)
                {
                    return Fail("UIRoot/uiGame 为空");
                }
                UIGame uiGame = root.uiGame;
                UIStorageWindow window = uiGame.storageWindow;
                if (window == null || !((ManualBehaviour)window).inited)
                {
                    return Fail("原生储物箱窗口未初始化");
                }
                PlanetFactory factory = ResolveFactory(box);
                if (factory == null || factory.factoryStorage == null)
                {
                    return Fail("找不到目标星球的工厂");
                }
                FactoryStorage factoryStorage = factory.factoryStorage;
                if (factoryStorage.storagePool == null)
                {
                    return Fail("目标工厂 storagePool 为空");
                }
                if (box.StorageId >= factoryStorage.storageCursor
                    || box.StorageId >= factoryStorage.storagePool.Length)
                {
                    return Fail("storageId 越界 (" + box.StorageId + ")");
                }
                StorageComponent storage = factoryStorage.storagePool[box.StorageId];
                if (storage == null || storage.id != box.StorageId)
                {
                    return Fail("storagePool 里没有这个箱子");
                }
                if (storage != box.Storage)
                {
                    box.Storage = storage;
                }
                if (storage.entityId <= 0 || storage.entityId >= factory.entityCursor)
                {
                    return Fail("箱子 entityId 无效 (" + storage.entityId + ")");
                }

                ClearInspect(GameMain.mainPlayer);
                HardReset(window);
                try
                {
                    uiGame.ShutAllFunctionWindow();
                }
                catch (Exception ex)
                {
                    Log.Warn("ShutAllFunctionWindow 异常（继续打开）: " + ex);
                }
                try
                {
                    uiGame.OpenPlayerInventory();
                }
                catch (Exception ex)
                {
                    Log.Warn("OpenPlayerInventory 异常（继续打开）: " + ex);
                }

                SetPendingOpen(factory, factoryStorage, box.StorageId);
                try
                {
                    uiGame.OpenStorageWindow();
                }
                catch (Exception ex)
                {
                    Log.Warn("OpenStorageWindow 异常: " + ex);
                }
                ClearPendingOpen();
                if (!((ManualBehaviour)window).active)
                {
                    SetPendingOpen(factory, factoryStorage, box.StorageId);
                    try
                    {
                        ((ManualBehaviour)window)._Open();
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("UIStorageWindow._Open 异常: " + ex);
                    }
                    ClearPendingOpen();
                }
                if (!((ManualBehaviour)window).active)
                {
                    return Fail("原生窗口无法激活（window.active=false）");
                }
                if (window.storageId != box.StorageId
                    || window.factory != factory
                    || window.factoryStorage != factoryStorage)
                {
                    ResetStorageId(window);
                    window.factory = factory;
                    window.factoryStorage = factoryStorage;
                    window.player = GameMain.mainPlayer;
                    window.history = GameMain.history;
                    window.storageId = box.StorageId;
                }
                if (!((ManualBehaviour)window).active)
                {
                    return Fail("设置 storageId 后窗口被关闭");
                }
                if (window.storageId != box.StorageId)
                {
                    return Fail("storageId 未生效 (" + window.storageId + "/" + box.StorageId + ")");
                }

                SessionActive = true;
                SessionStorageId = box.StorageId;
                SessionFactory = factory;
                SessionKey = box.PlanetId + ":" + box.StorageId;
                Log.Info("NativeStorage: 已打开远程储物箱 #" + box.EntityId
                    + " (storageId=" + box.StorageId + ", planet=" + box.PlanetId + ")");
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("打开原生储物箱窗口失败: " + ex);
                LastFailure = "异常: " + ex.Message;
                return false;
            }
        }

        private static bool Fail(string reason)
        {
            LastFailure = reason;
            Log.Warn("NativeStorage: 打开失败 - " + reason);
            return false;
        }

        private static void HardReset(UIStorageWindow window)
        {
            try
            {
                if (((ManualBehaviour)window).active)
                {
                    ((ManualBehaviour)window)._Close();
                }
            }
            catch (Exception ex)
            {
                Log.Warn("关闭旧储物箱窗口异常（继续）: " + ex);
            }
            try
            {
                if (window.storageId != 0)
                {
                    window.storageId = 0;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("清零旧 storageId 异常（继续）: " + ex);
            }
            ResetStorageId(window);
        }

        private static void ResetStorageId(UIStorageWindow window)
        {
            try
            {
                if (_storageIdField == null)
                {
                    _storageIdField = typeof(UIStorageWindow).GetField(
                        "_storageId", BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (_storageIdField != null)
                {
                    _storageIdField.SetValue(window, 0);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("反射重置 storageId 失败: " + ex.Message);
            }
            try
            {
                if (!((ManualBehaviour)window).active && window.storageId != 0)
                {
                    window.storageId = 0;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("兜底清零 storageId 失败: " + ex.Message);
            }
        }

        private static void ClearInspect(Player player)
        {
            try
            {
                if (player != null && player.controller != null && player.controller.actionInspect != null)
                {
                    player.controller.actionInspect.InspectNothing();
                }
            }
            catch
            {
            }
        }

        private static PlanetFactory ResolveFactory(StorageInfo box)
        {
            try
            {
                if (box.Planet != null && box.Planet.factory != null)
                {
                    return box.Planet.factory;
                }
            }
            catch
            {
            }
            try
            {
                GameData data = GameMain.data;
                if (data == null || data.factories == null)
                {
                    return null;
                }
                int count = Math.Min(data.factoryCount, data.factories.Length);
                for (int i = 0; i < count; i++)
                {
                    PlanetFactory factory = data.factories[i];
                    if (factory != null && factory.planet != null && factory.planet.id == box.PlanetId)
                    {
                        return factory;
                    }
                }
            }
            catch
            {
            }
            return null;
        }
    }
}

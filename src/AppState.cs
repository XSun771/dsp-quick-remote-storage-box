using System;
using System.Collections.Generic;
using QuickRemoteStorageBox.Data;
using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox
{
    public sealed class AppState
    {
        public static readonly AppState Instance = new AppState();

        public const int TabVisited = 4;
        public const int TabDropsBuilding = 10;
        public const int TabDropsMaterial = 11;

        public bool Open;
        public bool Visible;
        public float X = -1f;
        public float Y = -1f;
        public float W = ModConfig.DefaultWindowW;
        public float H = ModConfig.DefaultWindowH;
        public float Scale = 1f;
        public bool PositionInitialized;

        public List<PlanetGroup> Groups = new List<PlanetGroup>();
        public readonly List<StorageInfo>[] Categories = new List<StorageInfo>[4]
        {
            new List<StorageInfo>(),
            new List<StorageInfo>(),
            new List<StorageInfo>(),
            new List<StorageInfo>()
        };
        public readonly List<int> Tabs = new List<int>();
        public readonly List<StorageInfo> Visited = new List<StorageInfo>();
        public int TabIndex;
        public Vector2 BoxScroll;
        public bool ShowEmpty = true;
        public bool ShowAllPlanets = true;
        public StorageInfo Selected;
        public bool RefreshDirty = true;
        public double LastScan;
        public double LastStructureScan;
        private int _lastLocalPlanetId = int.MinValue;

        public readonly DropState Drops = new DropState();

        public int Tab
        {
            get
            {
                if (Tabs.Count == 0)
                {
                    return 0;
                }
                int index = TabIndex;
                if (index < 0)
                {
                    index = 0;
                }
                else if (index >= Tabs.Count)
                {
                    index = Tabs.Count - 1;
                }
                return Tabs[index];
            }
        }

        public bool IsDropTab
        {
            get
            {
                int tab = Tab;
                return tab == TabDropsBuilding || tab == TabDropsMaterial;
            }
        }

        public bool IsBuildingDropTab
        {
            get { return Tab == TabDropsBuilding; }
        }

        public int LocalPlanetId
        {
            get
            {
                try
                {
                    return GameMain.localPlanet != null ? GameMain.localPlanet.id : -1;
                }
                catch
                {
                    return -1;
                }
            }
        }

        public int ScopePlanetId
        {
            get { return ShowAllPlanets ? 0 : LocalPlanetId; }
        }

        public void LoadFromConfig()
        {
            try
            {
                ShowEmpty = ModConfig.ShowEmptyBoxes == null || ModConfig.ShowEmptyBoxes.Value;
                ShowAllPlanets = ModConfig.ShowAllPlanets == null || ModConfig.ShowAllPlanets.Value;
                X = ModConfig.WindowX != null ? ModConfig.WindowX.Value : -1f;
                Y = ModConfig.WindowY != null ? ModConfig.WindowY.Value : -1f;
                float w = ModConfig.WindowW != null ? ModConfig.WindowW.Value : ModConfig.DefaultWindowW;
                float h = ModConfig.WindowH != null ? ModConfig.WindowH.Value : ModConfig.DefaultWindowH;
                W = w > 0f ? w : ModConfig.DefaultWindowW;
                H = h > 0f ? h : ModConfig.DefaultWindowH;
                PositionInitialized = X >= 0f && Y >= 0f;
                Drops.LoadFromConfig();
            }
            catch (Exception ex)
            {
                Log.Warn("读取配置失败: " + ex.Message);
            }
        }

        public void SaveWindowPosition()
        {
            try
            {
                if (ModConfig.WindowX != null)
                {
                    ModConfig.WindowX.Value = X;
                }
                if (ModConfig.WindowY != null)
                {
                    ModConfig.WindowY.Value = Y;
                }
                if (ModConfig.WindowW != null)
                {
                    ModConfig.WindowW.Value = W;
                }
                if (ModConfig.WindowH != null)
                {
                    ModConfig.WindowH.Value = H;
                }
                if (ModConfig.ShowEmptyBoxes != null)
                {
                    ModConfig.ShowEmptyBoxes.Value = ShowEmpty;
                }
                if (ModConfig.ShowAllPlanets != null)
                {
                    ModConfig.ShowAllPlanets.Value = ShowAllPlanets;
                }
                Drops.SaveConfig();
            }
            catch (Exception ex)
            {
                Log.Warn("保存窗口配置失败: " + ex.Message);
            }
        }

        public void Toggle()
        {
            if (Open)
            {
                Close();
            }
            else
            {
                OpenPanel();
            }
        }

        public void OpenPanel()
        {
            Open = true;
            try
            {
                ModConfig.RefreshLocale();
                ItemDb.Clear();
                RefreshDirty = true;
                BoxScroll = Vector2.zero;
                Drops.Scroll = Vector2.zero;
                try
                {
                    SaveDatabase.OnPanelOpened();
                }
                catch (Exception dbEx)
                {
                    Log.Warn("打开面板时处理存档数据库失败: " + dbEx);
                }
                Scan(manual: true);
                Drops.Scan(ScopePlanetId);
                RebuildVisited();
                TabIndex = IndexOfTab(TabVisited);
            }
            catch (Exception ex)
            {
                Log.Error("打开面板失败: " + ex);
            }
        }

        public void Close()
        {
            if (Open)
            {
                try
                {
                    SaveDatabase.OnPanelClosed();
                }
                catch (Exception dbEx)
                {
                    Log.Warn("关闭面板时处理存档数据库失败: " + dbEx);
                }
            }
            Open = false;
            Visible = false;
            SaveWindowPosition();
        }

        public void SetStatus(string text, bool error)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            if (error)
            {
                Log.Warn(text);
            }
            else
            {
                Log.Info(text);
            }
        }

        public void TickRefresh()
        {
            double now = Time.realtimeSinceStartup;
            int hz = 60;
            try
            {
                if (ModConfig.RefreshHz != null)
                {
                    hz = ModConfig.RefreshHz.Value;
                }
            }
            catch
            {
            }
            hz = Mathf.Clamp(hz, 1, 240);
            double interval = 1.0 / hz;
            if (LastScan > 0.0)
            {
                if (now - LastScan < interval * 0.9)
                {
                    return;
                }
                LastScan += interval;
                if (now - LastScan > interval)
                {
                    LastScan = now;
                }
            }
            else
            {
                LastScan = now;
            }
            int localPlanetId = LocalPlanetId;
            if (!IsDropTab)
            {
                if (RefreshDirty || now - LastStructureScan >= 0.25 || localPlanetId != _lastLocalPlanetId)
                {
                    Scan(manual: false);
                }
                else
                {
                    RefreshValues();
                }
            }
            Drops.Scan(ScopePlanetId);
        }

        private void RefreshValues()
        {
            bool invalid = false;
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    StorageInfo info = group.Storages[j];
                    if (info == null)
                    {
                        invalid = true;
                        continue;
                    }
                    StorageComponent storage = info.Storage;
                    if (storage == null || storage.id != info.StorageId || storage.grids == null
                        || storage.entityId != info.EntityId)
                    {
                        invalid = true;
                        continue;
                    }
                    try
                    {
                        info.Refresh();
                    }
                    catch
                    {
                        invalid = true;
                    }
                }
            }
            if (invalid)
            {
                Scan(manual: false);
                return;
            }
            if (Selected != null && !ContainsKey(Selected.Key))
            {
                Selected = null;
            }
            RebuildCategories();
            if (Selected == null)
            {
                SelectFirst();
            }
        }

        public void OnScopeChanged()
        {
            BoxScroll = Vector2.zero;
            Drops.Scroll = Vector2.zero;
            Selected = null;
            RefreshDirty = true;
            Scan(manual: false);
            Drops.Scan(ScopePlanetId);
            LastScan = Time.realtimeSinceStartup;
        }

        public void Scan(bool manual)
        {
            try
            {
                Dictionary<string, StorageInfo> previous = new Dictionary<string, StorageInfo>();
                for (int i = 0; i < Groups.Count; i++)
                {
                    PlanetGroup group = Groups[i];
                    for (int j = 0; j < group.Storages.Count; j++)
                    {
                        StorageInfo info = group.Storages[j];
                        if (!string.IsNullOrEmpty(info.Key))
                        {
                            previous[info.Key] = info;
                        }
                    }
                }
                Groups = StorageScanner.Scan(previous, ScopePlanetId);
                LastScan = Time.realtimeSinceStartup;
                LastStructureScan = LastScan;
                _lastLocalPlanetId = LocalPlanetId;
                RefreshDirty = false;
                if (Selected != null && !ContainsKey(Selected.Key))
                {
                    Selected = null;
                }
                RebuildCategories();
                if (Selected == null)
                {
                    SelectFirst();
                }
                if (manual)
                {
                    if (Groups.Count == 0)
                    {
                        SetStatus(Locale.T(
                            "没有找到任何储物箱：先在地面上放几个储物箱吧。",
                            "No storage boxes found. Place some storage boxes first."), true);
                    }
                    else
                    {
                        SetStatus(string.Format(Locale.T(
                            "已刷新：{0} 个星球，{1} 个储物箱，{2} 个有物品。",
                            "Refreshed: {0} planets, {1} boxes, {2} non-empty."),
                            Groups.Count, CountBoxes(), CountNonEmptyBoxes()), false);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("扫描储物箱失败: " + ex);
                SetStatus("扫描失败: " + ex.Message, true);
            }
        }

        public int CountBoxes()
        {
            int count = 0;
            for (int i = 0; i < Groups.Count; i++)
            {
                count += Groups[i].Storages.Count;
            }
            return count;
        }

        private int CountNonEmptyBoxes()
        {
            int count = 0;
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    if (group.Storages[j].TotalCount > 0)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        public bool ContainsKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    if (group.Storages[j].Key == key)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public StorageInfo FindByKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    if (group.Storages[j].Key == key)
                    {
                        return group.Storages[j];
                    }
                }
            }
            return null;
        }

        public void RebuildCategories()
        {
            for (int i = 0; i < Categories.Length; i++)
            {
                Categories[i].Clear();
            }
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    StorageInfo info = group.Storages[j];
                    if (!ShowEmpty && info.TotalCount <= 0)
                    {
                        continue;
                    }
                    int category = info.Category;
                    if (category < 0 || category >= Categories.Length)
                    {
                        category = StorageInfo.CatMixed;
                    }
                    Categories[category].Add(info);
                }
            }
            for (int i = 0; i < Categories.Length; i++)
            {
                Categories[i].Sort(CompareByItemOrder);
            }
            RebuildVisited();
            RebuildTabs();
        }

        public void RebuildVisited()
        {
            Visited.Clear();
            List<KeyValuePair<StorageInfo, DateTimeOffset>> entries =
                new List<KeyValuePair<StorageInfo, DateTimeOffset>>();
            for (int i = 0; i < Groups.Count; i++)
            {
                PlanetGroup group = Groups[i];
                for (int j = 0; j < group.Storages.Count; j++)
                {
                    StorageInfo info = group.Storages[j];
                    if (SaveDatabase.TryGetFirstAccess(info.Key, out DateTimeOffset access))
                    {
                        entries.Add(new KeyValuePair<StorageInfo, DateTimeOffset>(info, access));
                    }
                }
            }
            entries.Sort((a, b) =>
            {
                int result = a.Value.CompareTo(b.Value);
                if (result != 0)
                {
                    return result;
                }
                return string.CompareOrdinal(a.Key.Key, b.Key.Key);
            });
            for (int i = 0; i < entries.Count; i++)
            {
                Visited.Add(entries[i].Key);
            }
        }

        private void RebuildTabs()
        {
            int current = Tab;
            Tabs.Clear();
            Tabs.Add(TabVisited);
            Tabs.Add(StorageInfo.CatBuilding);
            Tabs.Add(StorageInfo.CatMaterial);
            Tabs.Add(StorageInfo.CatMixed);
            if (Categories[StorageInfo.CatEmpty].Count > 0)
            {
                Tabs.Add(StorageInfo.CatEmpty);
            }
            Tabs.Add(TabDropsBuilding);
            Tabs.Add(TabDropsMaterial);
            int index = Tabs.IndexOf(current);
            TabIndex = index >= 0 ? index : 0;
        }

        private static int CompareByItemOrder(StorageInfo a, StorageInfo b)
        {
            int result = a.SortOrder.CompareTo(b.SortOrder);
            if (result != 0)
            {
                return result;
            }
            result = a.PlanetId.CompareTo(b.PlanetId);
            if (result != 0)
            {
                return result;
            }
            return a.EntityId.CompareTo(b.EntityId);
        }

        public int IndexOfTab(int tab)
        {
            int index = Tabs.IndexOf(tab);
            return index >= 0 ? index : 0;
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < Tabs.Count && TabIndex != index)
            {
                TabIndex = index;
                BoxScroll = Vector2.zero;
                Drops.Scroll = Vector2.zero;
                RefreshDirty = true;
            }
        }

        public bool RemoveVisited(string key)
        {
            try
            {
                if (!SaveDatabase.RemoveAccess(key))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("移出远程访问记录失败：" + ex.Message);
                return false;
            }
            RebuildVisited();
            Log.Info("已移出远程访问记录：" + key);
            return true;
        }

        public void SelectFirst()
        {
            Selected = null;
            for (int i = 0; i < Categories.Length && Selected == null; i++)
            {
                if (Categories[i].Count > 0)
                {
                    Selected = Categories[i][0];
                }
            }
            BoxScroll = Vector2.zero;
        }
    }
}

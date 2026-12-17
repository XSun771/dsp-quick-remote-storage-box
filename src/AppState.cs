using System;
using System.Collections.Generic;
using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox
{
    public sealed class AppState
    {
        public static readonly AppState Instance = new AppState();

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
        public int TabIndex;
        public Vector2 BoxScroll;
        public bool ShowEmpty = true;
        public bool ShowAllPlanets = true;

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
            }
            catch (Exception ex)
            {
                Log.Warn("读取配置失败: " + ex.Message);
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
                Scan();
                TabIndex = IndexOfTab(PickDefaultTab());
                BoxScroll = Vector2.zero;
            }
            catch (Exception ex)
            {
                Log.Error("打开面板失败: " + ex);
            }
        }

        public void Close()
        {
            Open = false;
            Visible = false;
        }

        public void Scan()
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
                RebuildCategories();
            }
            catch (Exception ex)
            {
                Log.Error("扫描储物箱失败: " + ex);
            }
        }

        private void RebuildCategories()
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
                    int category = info.Category;
                    if (category < 0 || category >= Categories.Length)
                    {
                        category = StorageInfo.CatMixed;
                    }
                    if (category == StorageInfo.CatEmpty && !ShowEmpty)
                    {
                        continue;
                    }
                    Categories[category].Add(info);
                }
            }
            for (int i = 0; i < Categories.Length; i++)
            {
                Categories[i].Sort(CompareByItemOrder);
            }
            RebuildTabs();
        }

        private void RebuildTabs()
        {
            int current = Tab;
            Tabs.Clear();
            Tabs.Add(StorageInfo.CatBuilding);
            Tabs.Add(StorageInfo.CatMaterial);
            Tabs.Add(StorageInfo.CatMixed);
            if (Categories[StorageInfo.CatEmpty].Count > 0)
            {
                Tabs.Add(StorageInfo.CatEmpty);
            }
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

        public int PickDefaultTab()
        {
            int bestTab = StorageInfo.CatBuilding;
            int bestCount = 0;
            for (int i = 0; i < 3; i++)
            {
                int count = Categories[i].Count;
                if (count > bestCount)
                {
                    bestCount = count;
                    bestTab = i;
                }
            }
            if (bestCount > 0)
            {
                return bestTab;
            }
            if (Categories[StorageInfo.CatEmpty].Count > 0)
            {
                return StorageInfo.CatEmpty;
            }
            return StorageInfo.CatBuilding;
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < Tabs.Count && TabIndex != index)
            {
                TabIndex = index;
                BoxScroll = Vector2.zero;
            }
        }
    }
}

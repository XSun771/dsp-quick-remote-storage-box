using System;
using System.Collections.Generic;
using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox
{
    public sealed class DropState
    {
        private readonly Dictionary<int, long> _totals = new Dictionary<int, long>();

        public readonly List<DropEntry> Building = new List<DropEntry>();
        public readonly List<DropEntry> Material = new List<DropEntry>();
        public int LiveStacks;
        public int TypeCount;
        public long TotalCount;
        public Vector2 Scroll;
        public double LastScan;
        public bool SortByCount;
        public int HoverItemId;
        public long HoverCount;
        public string Status = "";
        public bool StatusError;
        private double _statusUntil;

        public string CurrentStatus
        {
            get
            {
                if (string.IsNullOrEmpty(Status) || Time.realtimeSinceStartup > _statusUntil)
                {
                    return "";
                }
                return Status;
            }
        }

        public void LoadFromConfig()
        {
            try
            {
                SortByCount = ModConfig.DropsSortByCount != null && ModConfig.DropsSortByCount.Value;
            }
            catch (Exception ex)
            {
                Log.Warn("读取掉落物配置失败: " + ex.Message);
            }
        }

        public void SaveConfig()
        {
            try
            {
                if (ModConfig.DropsSortByCount != null)
                {
                    ModConfig.DropsSortByCount.Value = SortByCount;
                }
            }
            catch
            {
            }
        }

        public void Scan()
        {
            Scan(0);
        }

        public void Scan(int planetId)
        {
            try
            {
                LastScan = Time.realtimeSinceStartup;
                if (planetId < 0)
                {
                    _totals.Clear();
                    LiveStacks = 0;
                }
                else
                {
                    LiveStacks = TrashAccess.Scan(_totals, planetId);
                }
                Rebuild();
            }
            catch (Exception ex)
            {
                Log.Error("统计掉落物失败: " + ex);
            }
        }

        private void Rebuild()
        {
            Building.Clear();
            Material.Clear();
            TypeCount = 0;
            TotalCount = 0;
            foreach (KeyValuePair<int, long> total in _totals)
            {
                if (total.Value <= 0)
                {
                    continue;
                }
                DropEntry entry = new DropEntry
                {
                    ItemId = total.Key,
                    Count = total.Value,
                    Order = ItemDb.GridOrder(total.Key)
                };
                if (ItemDb.IsBuilding(total.Key))
                {
                    Building.Add(entry);
                }
                else
                {
                    Material.Add(entry);
                }
                TypeCount++;
                TotalCount += total.Value;
            }
            Comparison<DropEntry> comparison = SortByCount
                ? new Comparison<DropEntry>(CompareByCount)
                : new Comparison<DropEntry>(CompareByType);
            Building.Sort(comparison);
            Material.Sort(comparison);
            HoverItemId = 0;
        }

        private static int CompareByType(DropEntry a, DropEntry b)
        {
            int result = a.Order.CompareTo(b.Order);
            return result != 0 ? result : a.ItemId.CompareTo(b.ItemId);
        }

        private static int CompareByCount(DropEntry a, DropEntry b)
        {
            if (a.Count != b.Count)
            {
                return b.Count.CompareTo(a.Count);
            }
            return CompareByType(a, b);
        }

        public void Take(int itemId)
        {
            Take(itemId, 0);
        }

        public void Take(int itemId, int planetId)
        {
            try
            {
                if (planetId < 0)
                {
                    SetStatus(Locale.T("当前不在星球上：只显示当前星球时无法拿取。",
                        "Not on a planet; nothing can be taken."), true, 3.0);
                    return;
                }
                if (!TrashAccess.Ready)
                {
                    SetStatus(Locale.T("还没有载入存档，拿不了。", "No save is loaded."), true);
                    return;
                }
                if (!TrashAccess.CanTake)
                {
                    SetStatus(Locale.T("角色已死亡，暂时不能拿取。", "You cannot take items right now."), true);
                    return;
                }
                TakeOutcome outcome = TrashAccess.Take(itemId, Math.Max(0, planetId));
                if (outcome.Stacks == 0)
                {
                    SetStatus(Locale.T("没有可拿取的掉落物。", "Nothing to take."), true, 2.0);
                    Scan(planetId);
                    return;
                }
                TrashAccess.NotifyPickup(itemId, outcome.Added);
                string name = ItemDb.Name(itemId);
                SetStatus(BuildTakeMessage(name, outcome), outcome.Added == 0);
                Log.Info("拿取掉落物 " + name + "：入包 " + outcome.Added
                    + "，掉脚下 " + outcome.Dropped + "，清理 " + outcome.Stacks
                    + " 件，跳过 " + outcome.Skipped);
                Scan(planetId);
            }
            catch (Exception ex)
            {
                Log.Error("拿取掉落物失败: " + ex);
                SetStatus(Locale.T("拿取失败，详见 BepInEx 日志。", "Take failed; see the log."), true);
            }
        }

        public void TakeAll(bool building)
        {
            TakeAll(building, 0);
        }

        public void TakeAll(bool building, int planetId)
        {
            try
            {
                if (planetId < 0)
                {
                    SetStatus(Locale.T("当前不在星球上：只显示当前星球时无法拿取。",
                        "Not on a planet; nothing can be taken."), true, 3.0);
                    return;
                }
                if (!TrashAccess.Ready)
                {
                    SetStatus(Locale.T("还没有载入存档，拿不了。", "No save is loaded."), true);
                    return;
                }
                if (!TrashAccess.CanTake)
                {
                    SetStatus(Locale.T("角色已死亡，暂时不能拿取。", "You cannot take items right now."), true);
                    return;
                }
                List<DropEntry> entries = building ? Building : Material;
                List<int> itemIds = new List<int>(entries.Count);
                for (int i = 0; i < entries.Count; i++)
                {
                    itemIds.Add(entries[i].ItemId);
                }
                if (itemIds.Count == 0)
                {
                    SetStatus(Locale.T("没有可拿取的掉落物。", "Nothing to take."), true, 2.0);
                    return;
                }
                int scope = Math.Max(0, planetId);
                long added = 0;
                long dropped = 0;
                int kinds = 0;
                int stacks = 0;
                bool popup = itemIds.Count <= 8;
                for (int i = 0; i < itemIds.Count; i++)
                {
                    TakeOutcome outcome = TrashAccess.Take(itemIds[i], scope);
                    if (outcome.Stacks > 0)
                    {
                        kinds++;
                        added += outcome.Added;
                        dropped += outcome.Dropped;
                        stacks += outcome.Stacks;
                        TrashAccess.NotifyPickup(itemIds[i], outcome.Added, popup);
                    }
                }
                if (kinds == 0)
                {
                    SetStatus(Locale.T("没有可拿取的掉落物。", "Nothing to take."), true, 2.0);
                    Scan(planetId);
                    return;
                }
                string message = Locale.T(
                    "全部拿取：" + Locale.Exact(kinds) + " 类 · " + Locale.Exact(added) + " 个",
                    "Took all: " + Locale.Exact(kinds) + " kinds · " + Locale.Exact(added) + " items");
                if (dropped > 0)
                {
                    message += Locale.T("；背包已满，另有 " + Locale.Exact(dropped) + " 个掉在脚下",
                        "; bag full, " + Locale.Exact(dropped) + " dropped at your feet");
                }
                SetStatus(message, dropped > 0, 6.0);
                Log.Info("全部拿取（" + (building ? "建筑掉落" : "材料掉落") + "）："
                    + kinds + " 类 / " + stacks + " 件地面掉落 / 入包 " + added + " / 掉脚下 " + dropped);
                Scan(planetId);
            }
            catch (Exception ex)
            {
                Log.Error("全部拿取失败: " + ex);
                SetStatus(Locale.T("拿取失败，详见 BepInEx 日志。", "Take failed; see the log."), true);
            }
        }

        private static string BuildTakeMessage(string name, TakeOutcome outcome)
        {
            string text = name + " ×" + Locale.Exact(outcome.Added);
            if (outcome.Added == 0L)
            {
                return Locale.T("背包已满：" + text + " 没装进背包，已全部掉在脚下",
                    "Bag full: " + text + " did not fit and was dropped at your feet");
            }
            if (outcome.Dropped > 0)
            {
                return Locale.T(
                    "已拿取 " + text + "；背包已满，另有 " + Locale.Exact(outcome.Dropped) + " 个掉在脚下",
                    "Took " + text + "; bag full, " + Locale.Exact(outcome.Dropped) + " dropped at your feet");
            }
            return Locale.T("已拿取 " + text, "Took " + text);
        }

        public void SetStatus(string text, bool error, double seconds = 4.0)
        {
            Status = text ?? "";
            StatusError = error;
            _statusUntil = Time.realtimeSinceStartup + seconds;
        }
    }
}

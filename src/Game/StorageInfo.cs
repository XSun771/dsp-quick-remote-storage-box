using System;
using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public sealed class StorageInfo
    {
        public const int CatBuilding = 0;
        public const int CatMaterial = 1;
        public const int CatMixed = 2;
        public const int CatEmpty = 3;

        public int PlanetId;
        public int StorageId;
        public int EntityId;
        public int ProtoId;
        public string Key;
        public PlanetData Planet;
        public StarData Star;
        public StorageComponent Storage;
        public string BuildingName;
        public int Capacity;
        public int UsedSlots;
        public int TotalCount;
        public int Category = CatMixed;
        public bool ShowCount;
        public int SortOrder = int.MaxValue;
        public readonly List<ItemStack> Items = new List<ItemStack>();
        public int DistinctCount;
        public readonly List<ItemStack> TopItems = new List<ItemStack>();

        public string PlanetName
        {
            get
            {
                try
                {
                    if (Planet != null && !string.IsNullOrEmpty(Planet.displayName))
                    {
                        return Planet.displayName;
                    }
                }
                catch
                {
                }
                return "?";
            }
        }

        public string StarName
        {
            get
            {
                try
                {
                    if (Star != null && !string.IsNullOrEmpty(Star.displayName))
                    {
                        return Star.displayName;
                    }
                }
                catch
                {
                }
                return "";
            }
        }

        public void Refresh()
        {
            UsedSlots = 0;
            TotalCount = 0;
            Capacity = 0;
            Category = CatEmpty;
            ShowCount = false;
            SortOrder = int.MaxValue;
            StorageComponent storage = Storage;
            if (storage == null || storage.grids == null)
            {
                Items.Clear();
                TopItems.Clear();
                DistinctCount = 0;
                return;
            }
            Capacity = storage.size;
            int gridCount = Math.Min(storage.size, storage.grids.Length);
            int distinct = 0;
            for (int i = 0; i < gridCount; i++)
            {
                StorageComponent.GRID grid = storage.grids[i];
                if (grid.itemId <= 0 || grid.count <= 0)
                {
                    continue;
                }
                UsedSlots++;
                TotalCount += grid.count;
                ItemStack stack = null;
                for (int j = 0; j < distinct; j++)
                {
                    if (Items[j].ItemId == grid.itemId)
                    {
                        stack = Items[j];
                        break;
                    }
                }
                if (stack != null)
                {
                    stack.Count += grid.count;
                }
                else if (distinct < Items.Count)
                {
                    stack = Items[distinct];
                    stack.ItemId = grid.itemId;
                    stack.Count = grid.count;
                    distinct++;
                }
                else
                {
                    Items.Add(new ItemStack(grid.itemId, grid.count));
                    distinct++;
                }
            }
            if (Items.Count > distinct)
            {
                Items.RemoveRange(distinct, Items.Count - distinct);
            }
            Items.Sort(CompareItems);
            DistinctCount = Items.Count;
            TopItems.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                ItemStack item = Items[i];
                int index = TopItems.Count;
                while (index > 0 && TopItems[index - 1].Count < item.Count)
                {
                    index--;
                }
                if (index < 4)
                {
                    TopItems.Insert(index, item);
                    if (TopItems.Count > 4)
                    {
                        TopItems.RemoveAt(4);
                    }
                }
            }
            UpdateCategory();
        }

        private void UpdateCategory()
        {
            if (Items.Count == 0)
            {
                Category = CatEmpty;
                ShowCount = false;
                SortOrder = int.MaxValue;
            }
            else if (Items.Count == 1)
            {
                int itemId = Items[0].ItemId;
                Category = ItemDb.IsBuilding(itemId) ? CatBuilding : CatMaterial;
                ShowCount = TotalCount > 0;
                SortOrder = ItemDb.GridOrder(itemId);
            }
            else
            {
                Category = CatMixed;
                ShowCount = false;
                int sortItemId = TopItems.Count > 0 ? TopItems[0].ItemId : Items[0].ItemId;
                SortOrder = ItemDb.GridOrder(sortItemId);
            }
        }

        private static int CompareItems(ItemStack a, ItemStack b)
        {
            int categoryA = ItemDb.Category(a.ItemId);
            int categoryB = ItemDb.Category(b.ItemId);
            if (categoryA != categoryB)
            {
                return categoryA.CompareTo(categoryB);
            }
            return a.ItemId.CompareTo(b.ItemId);
        }
    }
}

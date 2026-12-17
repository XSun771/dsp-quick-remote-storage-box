using System;
using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public static class StorageContent
    {
        public static List<int> ReadItemIds(StorageComponent storage)
        {
            HashSet<int> seen = new HashSet<int>();
            if (storage != null && storage.grids != null)
            {
                int count = Math.Min(storage.size, storage.grids.Length);
                for (int i = 0; i < count; i++)
                {
                    StorageComponent.GRID grid = storage.grids[i];
                    if (grid.itemId > 0 && grid.count > 0)
                    {
                        seen.Add(grid.itemId);
                    }
                }
            }
            List<int> ids = new List<int>(seen);
            SortItemIds(ids);
            return ids;
        }

        public static void SortItemIds(List<int> ids)
        {
            if (ids == null)
            {
                return;
            }
            ids.Sort(CompareItems);
        }

        private static int CompareItems(int a, int b)
        {
            int orderA = ItemDb.GridOrder(a);
            int orderB = ItemDb.GridOrder(b);
            if (orderA != orderB)
            {
                return orderA.CompareTo(orderB);
            }
            return a.CompareTo(b);
        }

        public static string BuildMaterialLine(IEnumerable<int> ids, bool historical)
        {
            if (ids == null)
            {
                return "";
            }
            HashSet<int> seen = new HashSet<int>();
            List<int> list = new List<int>();
            foreach (int id in ids)
            {
                if (id > 0 && seen.Add(id))
                {
                    list.Add(id);
                }
            }
            SortItemIds(list);
            List<string> names = new List<string>(list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                names.Add(ItemDb.Name(list[i]));
            }
            return TextUtil.FormatNames(names, historical);
        }
    }
}

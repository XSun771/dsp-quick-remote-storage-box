using System;
using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public static class TrashStats
    {
        public static bool IsLive(TrashObject obj)
        {
            return obj.item > 0 && obj.count > 0 && obj.expire < 0;
        }

        public static int PlanetOf(TrashData data)
        {
            return data.landPlanetId <= 0 ? data.nearPlanetId : data.landPlanetId;
        }

        private static bool OnPlanet(TrashData[] dataPool, int index, int planetId)
        {
            if (dataPool == null || index < 0 || index >= dataPool.Length)
            {
                return false;
            }
            return PlanetOf(dataPool[index]) == planetId;
        }

        public static int Aggregate(
            TrashObject[] pool,
            TrashData[] dataPool,
            int cursor,
            int planetId,
            Dictionary<int, long> totals)
        {
            if (totals == null)
            {
                throw new ArgumentNullException("totals");
            }
            totals.Clear();
            int liveStacks = 0;
            if (pool == null || cursor <= 0)
            {
                return liveStacks;
            }
            int count = Math.Min(cursor, pool.Length);
            for (int i = 0; i < count; i++)
            {
                TrashObject obj = pool[i];
                if (!IsLive(obj) || (planetId > 0 && !OnPlanet(dataPool, i, planetId)))
                {
                    continue;
                }
                totals.TryGetValue(obj.item, out long current);
                totals[obj.item] = current + obj.count;
                liveStacks++;
            }
            return liveStacks;
        }

        public static int Snapshot(
            TrashObject[] pool,
            TrashData[] dataPool,
            int cursor,
            int itemId,
            int planetId,
            List<int> indices)
        {
            if (indices == null)
            {
                throw new ArgumentNullException("indices");
            }
            indices.Clear();
            if (pool == null || cursor <= 0)
            {
                return 0;
            }
            int count = Math.Min(cursor, pool.Length);
            for (int i = 0; i < count; i++)
            {
                TrashObject obj = pool[i];
                if (IsLive(obj)
                    && (itemId == 0 || obj.item == itemId)
                    && (planetId <= 0 || OnPlanet(dataPool, i, planetId)))
                {
                    indices.Add(i);
                }
            }
            return indices.Count;
        }
    }
}

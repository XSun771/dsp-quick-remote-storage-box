using System.Collections.Generic;
using UnityEngine;

namespace QuickRemoteStorageBox.Game
{
    public static class TrashAccess
    {
        public const int MaxStacksPerTake = 20000;

        public static TrashSystem TrashSystemInstance
        {
            get
            {
                try
                {
                    return GameMain.data != null ? GameMain.data.trashSystem : null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public static TrashContainer Container
        {
            get
            {
                try
                {
                    TrashSystem system = TrashSystemInstance;
                    return system != null ? system.container : null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public static bool Ready
        {
            get
            {
                try
                {
                    return GameMain.data != null
                        && GameMain.mainPlayer != null
                        && Container != null
                        && Container.trashObjPool != null;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static bool CanTake
        {
            get
            {
                try
                {
                    return Ready && GameMain.mainPlayer.isAlive;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static int Scan(Dictionary<int, long> totals)
        {
            return Scan(totals, 0);
        }

        public static int Scan(Dictionary<int, long> totals, int planetId)
        {
            if (totals == null)
            {
                return 0;
            }
            TrashContainer container = Container;
            if (container == null || container.trashObjPool == null)
            {
                totals.Clear();
                return 0;
            }
            return TrashStats.Aggregate(container.trashObjPool, container.trashDataPool,
                container.trashCursor, planetId, totals);
        }

        public static TakeOutcome Take(int itemId)
        {
            return Take(itemId, 0);
        }

        public static TakeOutcome Take(int itemId, int planetId)
        {
            TakeOutcome result = default(TakeOutcome);
            if (!CanTake)
            {
                return result;
            }
            TrashContainer container = Container;
            if (container == null || container.trashObjPool == null)
            {
                return result;
            }
            List<int> indices = new List<int>();
            TrashStats.Snapshot(container.trashObjPool, container.trashDataPool,
                container.trashCursor, itemId, planetId, indices);
            if (indices.Count == 0)
            {
                return result;
            }
            if (indices.Count > MaxStacksPerTake)
            {
                Log.Warn("地面掉落物件数过多（" + indices.Count + "），本次只处理前 " + MaxStacksPerTake + " 件。");
                indices.RemoveRange(MaxStacksPerTake, indices.Count - MaxStacksPerTake);
            }
            return TrashTaker.Apply(new LiveTrashStore(TrashSystemInstance), indices);
        }

        public static void NotifyPickup(int itemId, long added, bool popup = true)
        {
            if (itemId <= 0 || added <= 0)
            {
                return;
            }
            try
            {
                if (popup && itemId != 1099)
                {
                    int count = added > int.MaxValue ? int.MaxValue : (int)added;
                    UIItemup.Up(itemId, count);
                }
            }
            catch
            {
            }
            try
            {
                VFAudio.Create("transfer-item", null, Vector3.zero, true, 3, -1, -1L);
            }
            catch
            {
            }
            try
            {
                if (GameMain.gameScenario != null)
                {
                    GameMain.gameScenario.NotifyOnTrashPicking();
                }
            }
            catch
            {
            }
        }
    }
}

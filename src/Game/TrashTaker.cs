using System;
using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public static class TrashTaker
    {
        public static TakeOutcome Apply(ITrashStore store, List<int> indices)
        {
            TakeOutcome result = default(TakeOutcome);
            if (store == null || indices == null || indices.Count == 0)
            {
                return result;
            }
            List<int> removed = new List<int>(indices.Count);
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                TrashObject obj;
                try
                {
                    obj = store.Read(index);
                }
                catch (Exception ex)
                {
                    Log.Warn("读取掉落物 #" + index + " 失败，已跳过: " + ex.Message);
                    result.Skipped++;
                    continue;
                }
                if (!TrashStats.IsLive(obj))
                {
                    continue;
                }
                int added;
                try
                {
                    added = store.AddToBag(obj.item, obj.count, obj.inc);
                }
                catch (Exception ex)
                {
                    Log.Warn("入包失败，保留地面掉落 #" + index + "（item=" + obj.item + "）: " + ex.Message);
                    result.Skipped++;
                    continue;
                }
                if (added < 0)
                {
                    added = 0;
                }
                if (added > obj.count)
                {
                    added = obj.count;
                }
                result.Added += added;
                result.Dropped += obj.count - added;
                result.Stacks++;
                removed.Add(index);
            }
            for (int i = 0; i < removed.Count; i++)
            {
                try
                {
                    store.Remove(removed[i]);
                }
                catch (Exception ex)
                {
                    Log.Warn("删除地面掉落物 #" + removed[i] + " 失败: " + ex.Message);
                }
            }
            return result;
        }
    }
}

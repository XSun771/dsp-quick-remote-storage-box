using System;

namespace QuickRemoteStorageBox.Game
{
    public sealed class LiveTrashStore : ITrashStore
    {
        private readonly TrashSystem _system;

        public LiveTrashStore(TrashSystem system)
        {
            _system = system;
        }

        public int Cursor
        {
            get
            {
                try
                {
                    TrashContainer container = _system != null ? _system.container : null;
                    return container != null && container.trashObjPool != null ? container.trashCursor : 0;
                }
                catch
                {
                    return 0;
                }
            }
        }

        public TrashObject Read(int index)
        {
            TrashContainer container = _system != null ? _system.container : null;
            if (container == null || container.trashObjPool == null)
            {
                return default(TrashObject);
            }
            TrashObject[] pool = container.trashObjPool;
            if (index < 0 || index >= pool.Length || index >= container.trashCursor)
            {
                return default(TrashObject);
            }
            return pool[index];
        }

        public int AddToBag(int itemId, int count, int inc)
        {
            Player player = GameMain.mainPlayer;
            if (player == null)
            {
                throw new InvalidOperationException("player 为空");
            }
            if (itemId <= 0 || count <= 0)
            {
                return 0;
            }
            return player.TryAddItemToPackage(itemId, count, inc, true, 0, false);
        }

        public void Remove(int index)
        {
            if (_system != null)
            {
                _system.RemoveTrash(index);
            }
        }
    }
}

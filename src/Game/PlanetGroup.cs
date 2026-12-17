using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public sealed class PlanetGroup
    {
        public PlanetData Planet;
        public StarData Star;
        public int PlanetId;
        public readonly List<StorageInfo> Storages = new List<StorageInfo>();
        public long TotalItems;
    }
}

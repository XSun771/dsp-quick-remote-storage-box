using System;
using System.Collections.Generic;

namespace QuickRemoteStorageBox.Game
{
    public static class StorageScanner
    {
        public static List<PlanetGroup> Scan(Dictionary<string, StorageInfo> previous)
        {
            return Scan(previous, 0);
        }

        /// <summary>
        /// Collects every currently valid storage key and its current item-id list
        /// for database content updates and missing-record cleanup. Returns false
        /// when any factory or storage read fails, so an incomplete scan can never
        /// be used to delete records.
        /// </summary>
        public static bool TryCollectAllContents(Dictionary<string, List<int>> contents)
        {
            if (contents == null)
            {
                return false;
            }
            contents.Clear();
            GameData data = GameMain.data;
            if (data == null || data.factories == null)
            {
                return false;
            }
            if (data.factoryCount <= 0 || data.factoryCount > data.factories.Length)
            {
                return false;
            }
            for (int i = 0; i < data.factoryCount; i++)
            {
                PlanetFactory factory;
                PlanetData planet;
                FactoryStorage factoryStorage;
                try
                {
                    factory = data.factories[i];
                    if (factory == null)
                    {
                        return false;
                    }
                    planet = factory.planet;
                    if (planet == null)
                    {
                        return false;
                    }
                    factoryStorage = factory.factoryStorage;
                }
                catch
                {
                    return false;
                }
                if (factoryStorage == null || factoryStorage.storagePool == null
                    || factory.entityPool == null || factoryStorage.storageCursor > factoryStorage.storagePool.Length)
                {
                    return false;
                }
                int limit = Math.Min(factoryStorage.storageCursor, factoryStorage.storagePool.Length);
                for (int storageIndex = 1; storageIndex < limit; storageIndex++)
                {
                    StorageComponent storage;
                    try
                    {
                        storage = factoryStorage.storagePool[storageIndex];
                    }
                    catch
                    {
                        return false;
                    }
                    if (storage == null || storage.id != storageIndex)
                    {
                        continue;
                    }
                    int entityId = storage.entityId;
                    if (entityId <= 0 || entityId >= factory.entityCursor
                        || entityId >= factory.entityPool.Length)
                    {
                        continue;
                    }
                    EntityData entity = factory.entityPool[entityId];
                    if (entity.id != entityId)
                    {
                        continue;
                    }
                    if (storage.grids == null)
                    {
                        return false;
                    }
                    List<int> ids;
                    try
                    {
                        ids = StorageContent.ReadItemIds(storage);
                    }
                    catch
                    {
                        return false;
                    }
                    contents[planet.id + ":" + storageIndex] = ids;
                }
            }
            return true;
        }

        public static List<PlanetGroup> Scan(Dictionary<string, StorageInfo> previous, int planetFilter)
        {
            List<PlanetGroup> groups = new List<PlanetGroup>();
            Dictionary<int, PlanetGroup> groupById = new Dictionary<int, PlanetGroup>();
            GameData data = GameMain.data;
            if (data == null || data.factories == null || planetFilter < 0)
            {
                return groups;
            }

            int factoryCount = Math.Min(data.factoryCount, data.factories.Length);
            for (int i = 0; i < factoryCount; i++)
            {
                PlanetFactory factory = null;
                try
                {
                    factory = data.factories[i];
                }
                catch
                {
                    continue;
                }
                if (factory == null)
                {
                    continue;
                }
                PlanetData planet = null;
                try
                {
                    planet = factory.planet;
                }
                catch
                {
                }
                if (planet == null || (planetFilter > 0 && planet.id != planetFilter))
                {
                    continue;
                }
                FactoryStorage factoryStorage = null;
                try
                {
                    factoryStorage = factory.factoryStorage;
                }
                catch
                {
                }
                if (factoryStorage == null || factoryStorage.storagePool == null)
                {
                    continue;
                }

                int storageLimit = Math.Min(factoryStorage.storageCursor, factoryStorage.storagePool.Length);
                for (int storageIndex = 1; storageIndex < storageLimit; storageIndex++)
                {
                    StorageComponent storage = null;
                    try
                    {
                        storage = factoryStorage.storagePool[storageIndex];
                    }
                    catch
                    {
                        continue;
                    }
                    if (storage == null || storage.id != storageIndex)
                    {
                        continue;
                    }
                    int entityId = storage.entityId;
                    if (entityId <= 0 || factory.entityPool == null
                        || entityId >= factory.entityCursor || entityId >= factory.entityPool.Length)
                    {
                        continue;
                    }
                    EntityData entity = factory.entityPool[entityId];
                    if (entity.id != entityId)
                    {
                        continue;
                    }

                    string key = planet.id + ":" + storageIndex;
                    if (previous == null || !previous.TryGetValue(key, out StorageInfo info) || info == null)
                    {
                        info = new StorageInfo();
                    }
                    info.Key = key;
                    info.PlanetId = planet.id;
                    info.StorageId = storageIndex;
                    info.EntityId = entityId;
                    info.ProtoId = entity.protoId;
                    info.Planet = planet;
                    info.Star = planet.star;
                    info.Storage = storage;
                    info.BuildingName = entity.protoId > 0
                        ? ItemDb.Name(entity.protoId)
                        : Locale.T("储物箱", "Storage");
                    try
                    {
                        info.Refresh();
                    }
                    catch (Exception ex)
                    {
                        Log.Warn("读取储物箱 #" + storageIndex + " 失败: " + ex.Message);
                        continue;
                    }

                    if (!groupById.TryGetValue(planet.id, out PlanetGroup group))
                    {
                        group = new PlanetGroup();
                        group.Planet = planet;
                        group.Star = planet.star;
                        group.PlanetId = planet.id;
                        groupById[planet.id] = group;
                        groups.Add(group);
                    }
                    group.Storages.Add(info);
                    group.TotalItems += info.TotalCount;
                }
            }

            groups.Sort(CompareGroups);
            for (int i = 0; i < groups.Count; i++)
            {
                groups[i].Storages.Sort(CompareStorages);
            }
            return groups;
        }

        private static int CompareGroups(PlanetGroup a, PlanetGroup b)
        {
            PlanetData localPlanet = null;
            try
            {
                localPlanet = GameMain.localPlanet;
            }
            catch
            {
            }
            bool aIsLocal = localPlanet != null && a.Planet == localPlanet;
            bool bIsLocal = localPlanet != null && b.Planet == localPlanet;
            if (aIsLocal != bIsLocal)
            {
                return aIsLocal ? -1 : 1;
            }
            int aStar = a.Star != null ? a.Star.index : 0;
            int bStar = b.Star != null ? b.Star.index : 0;
            if (aStar != bStar)
            {
                return aStar.CompareTo(bStar);
            }
            int aOrbit = a.Planet != null ? a.Planet.orbitIndex : 0;
            int bOrbit = b.Planet != null ? b.Planet.orbitIndex : 0;
            if (aOrbit != bOrbit)
            {
                return aOrbit.CompareTo(bOrbit);
            }
            return a.PlanetId.CompareTo(b.PlanetId);
        }

        private static int CompareStorages(StorageInfo a, StorageInfo b)
        {
            return a.EntityId.CompareTo(b.EntityId);
        }
    }
}

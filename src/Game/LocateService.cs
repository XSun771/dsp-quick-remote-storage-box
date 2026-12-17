using System;
using UnityEngine;

namespace QuickRemoteStorageBox.Game
{
    public enum LocateOutcome
    {
        Marked,
        Travel,
        Missing,
        Unavailable,
        MarkerFailed
    }

    public sealed class LocateResult
    {
        public LocateOutcome Outcome;
        public string StarName = "";
        public string PlanetName = "";
    }

    public static class LocateService
    {
        public static LocateResult TryLocate(StorageInfo box)
        {
            LocateResult result = new LocateResult
            {
                Outcome = LocateOutcome.Unavailable,
                StarName = box != null ? box.StarName : "",
                PlanetName = box != null ? box.PlanetName : ""
            };
            if (box == null)
            {
                return result;
            }
            try
            {
                GameData data = GameMain.data;
                Player mainPlayer = GameMain.mainPlayer;
                if (data == null || mainPlayer == null)
                {
                    result.Outcome = LocateOutcome.Unavailable;
                    return result;
                }
                PlanetData localPlanet = GameMain.localPlanet;
                bool sailing = mainPlayer.sailing;
                bool isLocal = localPlanet != null
                    && localPlanet.id == box.PlanetId
                    && !sailing;

                PlanetData planet = null;
                if (box.Planet != null && box.Planet.id == box.PlanetId)
                {
                    planet = box.Planet;
                }
                PlanetFactory factory = FindFactory(box.PlanetId);
                if (factory != null && factory.planet != null && factory.planet.id == box.PlanetId)
                {
                    planet = factory.planet;
                }
                if (planet != null)
                {
                    if (!string.IsNullOrEmpty(planet.displayName))
                    {
                        result.PlanetName = planet.displayName;
                    }
                    if (planet.star != null && !string.IsNullOrEmpty(planet.star.displayName))
                    {
                        result.StarName = planet.star.displayName;
                    }
                }

                if (factory == null)
                {
                    // A different planet may legitimately have no loaded factory
                    // (for example when the player is in space). Do not treat that
                    // as a missing device.
                    result.Outcome = isLocal ? LocateOutcome.Unavailable : LocateOutcome.Travel;
                    return result;
                }

                FactoryStorage factoryStorage = factory.factoryStorage;
                if (factoryStorage == null || factoryStorage.storagePool == null
                    || factory.entityPool == null
                    || factoryStorage.storageCursor > factoryStorage.storagePool.Length)
                {
                    result.Outcome = isLocal ? LocateOutcome.Unavailable : LocateOutcome.Travel;
                    return result;
                }

                int storageId = box.StorageId;
                if (storageId <= 0 || storageId >= factoryStorage.storageCursor
                    || storageId >= factoryStorage.storagePool.Length)
                {
                    result.Outcome = LocateOutcome.Missing;
                    return result;
                }
                StorageComponent storage = factoryStorage.storagePool[storageId];
                if (storage == null || storage.id != storageId)
                {
                    result.Outcome = LocateOutcome.Missing;
                    return result;
                }

                int entityId = storage.entityId;
                if (entityId <= 0 || entityId >= factory.entityCursor
                    || entityId >= factory.entityPool.Length)
                {
                    result.Outcome = LocateOutcome.Missing;
                    return result;
                }
                EntityData entity = factory.entityPool[entityId];
                if (entity.id != entityId)
                {
                    result.Outcome = LocateOutcome.Missing;
                    return result;
                }
                if (storage.grids == null)
                {
                    result.Outcome = isLocal ? LocateOutcome.Unavailable : LocateOutcome.Travel;
                    return result;
                }

                if (!isLocal)
                {
                    result.Outcome = LocateOutcome.Travel;
                    return result;
                }

                UIRoot root = UIRoot.instance;
                UIGame uiGame = root != null ? root.uiGame : null;
                UIGlobemap globemap = uiGame != null ? uiGame.globemap : null;
                WarningSystem warningSystem = data.warningSystem;
                if (globemap == null || warningSystem == null || planet == null)
                {
                    result.Outcome = LocateOutcome.MarkerFailed;
                    return result;
                }

                Vector3 localPos = ComputeLocalPos(planet, entity.pos);
                if (localPos.sqrMagnitude < 1f)
                {
                    result.Outcome = LocateOutcome.MarkerFailed;
                    return result;
                }
                int detailId = entity.protoId > 0 ? entity.protoId : WarningData.LOCATION_SIGNALID;
                globemap.SetLocationTracking(box.PlanetId, localPos, detailId);
                if (!HasMarker(warningSystem, box.PlanetId, localPos, detailId))
                {
                    result.Outcome = LocateOutcome.MarkerFailed;
                    return result;
                }
                result.Outcome = LocateOutcome.Marked;
                return result;
            }
            catch (Exception ex)
            {
                Log.Warn("定位目标解析失败: " + ex.Message);
                result.Outcome = LocateOutcome.Unavailable;
                return result;
            }
        }

        private static PlanetFactory FindFactory(int planetId)
        {
            GameData data = GameMain.data;
            if (data == null || data.factories == null || data.factoryCount <= 0)
            {
                return null;
            }
            int count = Math.Min(data.factoryCount, data.factories.Length);
            for (int i = 0; i < count; i++)
            {
                PlanetFactory factory = data.factories[i];
                if (factory != null && factory.planet != null && factory.planet.id == planetId)
                {
                    return factory;
                }
            }
            return null;
        }

        private static Vector3 ComputeLocalPos(PlanetData planet, Vector3 position)
        {
            Vector3 normalized = position.normalized;
            float radius = planet.realRadius;
            if (planet.type != EPlanetType.Gas && planet.data != null)
            {
                radius = planet.data.QueryModifiedHeight(position);
            }
            return normalized * (radius + 0.2f);
        }

        private static bool HasMarker(WarningSystem warningSystem, int planetId,
            Vector3 localPos, int detailId)
        {
            if (warningSystem.warningPool == null)
            {
                return false;
            }
            int count = Math.Min(warningSystem.warningCursor, warningSystem.warningPool.Length);
            for (int i = 1; i < count; i++)
            {
                WarningData warning = warningSystem.warningPool[i];
                if (warning.id == i
                    && warning.signalId == WarningData.LOCATION_SIGNALID
                    && warning.state == 1
                    && warning.astroId == planetId
                    && warning.detailId1 == detailId
                    && (warning.localPos - localPos).sqrMagnitude < 0.0001f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

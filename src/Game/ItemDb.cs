using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuickRemoteStorageBox.Game
{
    public static class ItemDb
    {
        private static readonly Dictionary<int, ItemProto> Protos = new Dictionary<int, ItemProto>();
        private static readonly Dictionary<int, Sprite> Icons = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, int> Categories = new Dictionary<int, int>();
        private static readonly Dictionary<int, string> TypeTexts = new Dictionary<int, string>();

        public static void Clear()
        {
            Protos.Clear();
            Icons.Clear();
            Categories.Clear();
            TypeTexts.Clear();
        }

        public static ItemProto Get(int itemId)
        {
            if (itemId <= 0)
            {
                return null;
            }
            if (Protos.TryGetValue(itemId, out ItemProto proto))
            {
                return proto;
            }
            proto = null;
            try
            {
                if (LDB.items != null)
                {
                    proto = LDB.items.Select(itemId);
                }
            }
            catch (Exception ex)
            {
                Log.Warn("读取物品原型失败 #" + itemId + ": " + ex.Message);
            }
            Protos[itemId] = proto;
            return proto;
        }

        public static Sprite Icon(int itemId)
        {
            if (itemId <= 0)
            {
                return null;
            }
            if (Icons.TryGetValue(itemId, out Sprite icon))
            {
                return icon;
            }
            icon = null;
            try
            {
                ItemProto proto = Get(itemId);
                if (proto != null)
                {
                    icon = proto.iconSprite;
                }
            }
            catch (Exception ex)
            {
                Log.Warn("读取物品图标失败 #" + itemId + ": " + ex.Message);
            }
            Icons[itemId] = icon;
            return icon;
        }

        public static string Name(int itemId)
        {
            ItemProto proto = Get(itemId);
            if (proto == null)
            {
                return "#" + itemId;
            }
            if (!string.IsNullOrEmpty(proto.name))
            {
                return proto.name;
            }
            return "#" + itemId;
        }

        public static int GridOrder(int itemId)
        {
            ItemProto proto = Get(itemId);
            if (proto == null)
            {
                return int.MaxValue;
            }
            try
            {
                return proto.GridIndex > 0 ? proto.GridIndex : int.MaxValue;
            }
            catch
            {
                return int.MaxValue;
            }
        }

        public static bool IsBuilding(int itemId)
        {
            ItemProto proto = Get(itemId);
            if (proto == null)
            {
                return false;
            }
            try
            {
                switch (proto.GridIndex / 1000)
                {
                    case 2:
                        return true;
                    case 1:
                        return false;
                    default:
                        return proto.CanBuild;
                }
            }
            catch
            {
                return false;
            }
        }

        public static int Category(int itemId)
        {
            if (Categories.TryGetValue(itemId, out int category))
            {
                return category;
            }
            ItemProto proto = Get(itemId);
            category = proto != null ? (int)proto.Type : 0;
            Categories[itemId] = category;
            return category;
        }

        public static string TypeText(int itemId)
        {
            if (TypeTexts.TryGetValue(itemId, out string text))
            {
                return text;
            }
            ItemProto proto = Get(itemId);
            text = null;
            if (proto != null)
            {
                try
                {
                    text = proto.typeString;
                }
                catch
                {
                    text = null;
                }
            }
            if (string.IsNullOrEmpty(text))
            {
                text = Locale.CategoryName(Category(itemId));
            }
            TypeTexts[itemId] = text;
            return text;
        }
    }
}

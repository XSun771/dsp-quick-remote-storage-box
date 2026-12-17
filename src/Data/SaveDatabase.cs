using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BepInEx;
using Newtonsoft.Json;
using QuickRemoteStorageBox.Game;

namespace QuickRemoteStorageBox.Data
{
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class DeviceRecord
    {
        [JsonProperty("customName")]
        public string CustomName = "";

        [JsonProperty("firstAccessUtc", NullValueHandling = NullValueHandling.Ignore)]
        public string FirstAccessUtc;

        [JsonProperty("lastNonEmptyItemIds")]
        public List<int> LastNonEmptyItemIds = new List<int>();
    }

    [JsonObject(MemberSerialization.OptIn)]
    internal sealed class SaveFileData
    {
        [JsonProperty("schemaVersion")]
        public int SchemaVersion = SaveDatabase.SchemaVersionValue;

        [JsonProperty("save")]
        public string Save = "";

        [JsonProperty("devices")]
        public Dictionary<string, DeviceRecord> Devices = new Dictionary<string, DeviceRecord>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Per-save device metadata: custom names, first-access timestamps, the last
    /// non-empty item-id list, and missing-record cleanup for the current save.
    /// </summary>
    public static class SaveDatabase
    {
        internal const int SchemaVersionValue = 1;

        private static readonly HashSet<string> Keys = new HashSet<string>(StringComparer.Ordinal);
        private static readonly HashSet<string> ReservedNames = new HashSet<string>(
            new[] { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" },
            StringComparer.OrdinalIgnoreCase);

        private static Dictionary<string, DeviceRecord> _devices;
        private static string _loadedSave;
        private static string _path;
        private static string _backupPath;
        private static bool _initialized;
        private static bool _blocked;

        public static string LoadedSaveName
        {
            get { return _loadedSave; }
        }

        public static string CurrentFilePath
        {
            get { return _path; }
        }

        private static string ReadGameSaveName()
        {
            try
            {
                if (GameMain.data == null)
                {
                    return null;
                }
                string name = GameMain.data.gameName;
                return string.IsNullOrWhiteSpace(name) ? null : name;
            }
            catch
            {
                return null;
            }
        }

        private static string GetSafeFileName(string saveName)
        {
            if (string.IsNullOrWhiteSpace(saveName))
            {
                return null;
            }
            char[] invalid = Path.GetInvalidFileNameChars();
            StringBuilder builder = new StringBuilder(saveName.Length);
            for (int i = 0; i < saveName.Length; i++)
            {
                char c = saveName[i];
                builder.Append(Array.IndexOf(invalid, c) >= 0 ? '_' : c);
            }
            string safe = builder.ToString().Trim().TrimEnd('.');
            if (safe.Length == 0)
            {
                return null;
            }
            if (ReservedNames.Contains(safe))
            {
                safe = "_" + safe;
            }
            if (safe.Length > 120)
            {
                safe = safe.Substring(0, 120);
            }
            return safe;
        }

        private static string BuildPath(string saveName)
        {
            try
            {
                string fileName = GetSafeFileName(saveName);
                string configRoot = Paths.ConfigPath;
                if (fileName == null || string.IsNullOrEmpty(configRoot))
                {
                    return null;
                }
                return Path.Combine(configRoot, Plugin.Guid, "saves", fileName + ".json");
            }
            catch
            {
                return null;
            }
        }

        private static void Unload()
        {
            _devices = null;
            _loadedSave = null;
            _path = null;
            _backupPath = null;
            _initialized = false;
            _blocked = false;
        }

        private static void Apply(SaveFileData file)
        {
            _devices = new Dictionary<string, DeviceRecord>(StringComparer.Ordinal);
            if (file.Devices == null)
            {
                return;
            }
            foreach (KeyValuePair<string, DeviceRecord> pair in file.Devices)
            {
                if (string.IsNullOrEmpty(pair.Key))
                {
                    continue;
                }
                DeviceRecord record = pair.Value ?? new DeviceRecord();
                if (record.CustomName == null)
                {
                    record.CustomName = "";
                }
                if (record.LastNonEmptyItemIds == null)
                {
                    record.LastNonEmptyItemIds = new List<int>();
                }
                if (string.IsNullOrWhiteSpace(record.FirstAccessUtc))
                {
                    record.FirstAccessUtc = null;
                }
                _devices[pair.Key] = record;
            }
        }

        private static bool TryLoadFile(string path, string expectedSave, out SaveFileData data, out bool unsupported)
        {
            data = null;
            unsupported = false;
            if (!File.Exists(path))
            {
                return false;
            }
            string text;
            try
            {
                text = File.ReadAllText(path, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Log.Warn("读取存档数据库失败：" + path + "：" + ex.Message);
                return false;
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warn("存档数据库为空：" + path);
                return false;
            }
            try
            {
                SaveFileData parsed = JsonConvert.DeserializeObject<SaveFileData>(text);
                if (parsed == null)
                {
                    Log.Warn("存档数据库 JSON 为空对象：" + path);
                    return false;
                }
                if (parsed.SchemaVersion > SchemaVersionValue)
                {
                    unsupported = true;
                    Log.Error("存档数据库版本过新，已停止读写：" + path + "（schemaVersion=" + parsed.SchemaVersion + "）");
                    return false;
                }
                if (parsed.SchemaVersion != SchemaVersionValue)
                {
                    Log.Warn("存档数据库版本无效：" + path + "（schemaVersion=" + parsed.SchemaVersion + "）");
                    return false;
                }
                if (!string.Equals(parsed.Save, expectedSave, StringComparison.Ordinal))
                {
                    Log.Warn("存档数据库 save 字段与当前存档不一致：" + path);
                    return false;
                }
                if (parsed.Devices == null)
                {
                    parsed.Devices = new Dictionary<string, DeviceRecord>(StringComparer.Ordinal);
                }
                data = parsed;
                return true;
            }
            catch (Exception ex)
            {
                Log.Warn("存档数据库 JSON 解析失败：" + path + "：" + ex.Message);
                return false;
            }
        }

        private static void Quarantine(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return;
                }
                string stamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
                string target = path + ".corrupt-" + stamp;
                int suffix = 1;
                while (File.Exists(target))
                {
                    target = path + ".corrupt-" + stamp + "-" + suffix;
                    suffix++;
                }
                File.Move(path, target);
                Log.Warn("已保留损坏的存档数据库：" + target);
            }
            catch (Exception ex)
            {
                Log.Warn("无法保留损坏的存档数据库：" + ex.Message);
            }
        }

        private static bool EnsureLoaded()
        {
            string saveName = ReadGameSaveName();
            if (saveName == null)
            {
                Unload();
                return false;
            }
            if (_initialized && string.Equals(_loadedSave, saveName, StringComparison.Ordinal))
            {
                return !_blocked;
            }

            Unload();
            _loadedSave = saveName;
            _initialized = true;
            _devices = new Dictionary<string, DeviceRecord>(StringComparer.Ordinal);
            _path = BuildPath(saveName);
            if (_path == null)
            {
                _blocked = true;
                Log.Warn("无法确定当前存档数据库路径：saveName=" + saveName);
                return false;
            }
            _backupPath = _path + ".bak";
            if (!File.Exists(_path))
            {
                return true;
            }

            bool unsupported;
            if (TryLoadFile(_path, saveName, out SaveFileData file, out unsupported))
            {
                Apply(file);
                return true;
            }
            if (unsupported)
            {
                _blocked = true;
                return false;
            }

            Log.Warn("主存档数据库不可用，尝试读取备份：" + _path);
            Quarantine(_path);
            if (TryLoadFile(_backupPath, saveName, out file, out unsupported))
            {
                Apply(file);
                Log.Warn("已从备份恢复存档数据库：" + _backupPath);
                return true;
            }
            if (unsupported)
            {
                _blocked = true;
                return false;
            }
            Log.Error("存档数据库与备份均无法读取，将从空数据库开始：" + _path);
            return true;
        }

        private static bool TryGetAccess(DeviceRecord record, out DateTimeOffset access)
        {
            access = default(DateTimeOffset);
            if (record == null || string.IsNullOrWhiteSpace(record.FirstAccessUtc))
            {
                return false;
            }
            return DateTimeOffset.TryParse(
                record.FirstAccessUtc,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out access);
        }

        private static bool IsRecordEmpty(DeviceRecord record)
        {
            return record == null
                || (string.IsNullOrEmpty(record.FirstAccessUtc)
                    && string.IsNullOrEmpty(record.CustomName)
                    && (record.LastNonEmptyItemIds == null || record.LastNonEmptyItemIds.Count == 0));
        }

        private static bool PruneMissing(HashSet<string> currentKeys)
        {
            if (currentKeys == null || _devices == null)
            {
                return false;
            }
            List<string> remove = null;
            foreach (string key in _devices.Keys)
            {
                if (!currentKeys.Contains(key))
                {
                    if (remove == null)
                    {
                        remove = new List<string>();
                    }
                    remove.Add(key);
                }
            }
            if (remove == null)
            {
                return false;
            }
            for (int i = 0; i < remove.Count; i++)
            {
                _devices.Remove(remove[i]);
            }
            return true;
        }

        private static bool SaveToDisk()
        {
            if (_blocked || !_initialized || _devices == null || string.IsNullOrEmpty(_path) || _loadedSave == null)
            {
                return false;
            }
            string temp = _path + ".tmp";
            try
            {
                SaveFileData file = new SaveFileData
                {
                    SchemaVersion = SchemaVersionValue,
                    Save = _loadedSave,
                    Devices = _devices
                };
                string json = JsonConvert.SerializeObject(file, Formatting.Indented);
                string directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(temp, json, new UTF8Encoding(false));
                if (File.Exists(_path))
                {
                    if (File.Exists(_backupPath))
                    {
                        File.Delete(_backupPath);
                    }
                    File.Replace(temp, _path, _backupPath, true);
                }
                else
                {
                    File.Move(temp, _path);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("写入存档数据库失败：" + _path + "：" + ex);
                try
                {
                    if (File.Exists(temp))
                    {
                        File.Delete(temp);
                    }
                }
                catch
                {
                }
                return false;
            }
        }

        private static bool IsLoadedForCurrentSave()
        {
            if (!_initialized || _blocked || _devices == null)
            {
                return false;
            }
            string saveName = ReadGameSaveName();
            return saveName != null && string.Equals(saveName, _loadedSave, StringComparison.Ordinal);
        }

        private static List<int> NormalizeContentIds(IEnumerable<int> ids)
        {
            HashSet<int> seen = new HashSet<int>();
            List<int> list = new List<int>();
            if (ids != null)
            {
                foreach (int id in ids)
                {
                    if (id > 0 && seen.Add(id))
                    {
                        list.Add(id);
                    }
                }
            }
            StorageContent.SortItemIds(list);
            return list;
        }

        private static void ApplyContent(string key, IEnumerable<int> ids)
        {
            if (_devices == null || string.IsNullOrEmpty(key) || ids == null)
            {
                return;
            }
            List<int> normalized = NormalizeContentIds(ids);
            if (normalized.Count == 0)
            {
                return;
            }
            if (!_devices.TryGetValue(key, out DeviceRecord record))
            {
                record = new DeviceRecord();
                _devices[key] = record;
            }
            record.LastNonEmptyItemIds = normalized;
        }

        private static DeviceRecord GetOrCreateRecord(string key)
        {
            if (!_devices.TryGetValue(key, out DeviceRecord record))
            {
                record = new DeviceRecord();
                _devices[key] = record;
            }
            return record;
        }

        private static void UpdateAllContent()
        {
            if (GameMain.data == null || GameMain.mainPlayer == null || !GameMain.isRunning)
            {
                return;
            }
            if (!EnsureLoaded() || _blocked)
            {
                return;
            }
            Dictionary<string, List<int>> contents = new Dictionary<string, List<int>>();
            if (!StorageScanner.TryCollectAllContents(contents))
            {
                Log.Warn("储物箱全量扫描不完整，跳过本次数据库内容更新与缺失记录清理。");
                return;
            }
            foreach (KeyValuePair<string, List<int>> pair in contents)
            {
                if (pair.Value != null && pair.Value.Count > 0)
                {
                    ApplyContent(pair.Key, pair.Value);
                }
            }
            Keys.Clear();
            foreach (string key in contents.Keys)
            {
                Keys.Add(key);
            }
            PruneMissing(Keys);
            SaveToDisk();
        }

        public static void OnPanelOpened()
        {
            UpdateAllContent();
        }

        public static void OnPanelClosed()
        {
            UpdateAllContent();
        }

        public static void OnHoverContent(string key, List<int> currentIds)
        {
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return;
            }
            bool hasContent = currentIds != null && currentIds.Count > 0;
            if (hasContent)
            {
                ApplyContent(key, currentIds);
            }
            if (hasContent || _devices.ContainsKey(key))
            {
                SaveToDisk();
            }
        }

        public static void OnNativeStorageClosed(string key, List<int> currentIds)
        {
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return;
            }
            bool hasContent = currentIds != null && currentIds.Count > 0;
            if (hasContent)
            {
                ApplyContent(key, currentIds);
            }
            if (hasContent || _devices.ContainsKey(key))
            {
                SaveToDisk();
            }
        }

        /// <summary>
        /// Confirms that a displayed device is missing via a complete all-factory
        /// scan and removes its record only in that case. Incomplete scans and
        /// devices on unloaded planets never cause deletion.
        /// </summary>
        public static bool TryRemoveMissingDevice(string key, out bool confirmedMissing)
        {
            confirmedMissing = false;
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return false;
            }
            if (GameMain.data == null || GameMain.mainPlayer == null)
            {
                return false;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return false;
            }
            Dictionary<string, List<int>> contents = new Dictionary<string, List<int>>();
            if (!StorageScanner.TryCollectAllContents(contents))
            {
                Log.Warn("定位目标缺失，但储物箱全量扫描不完整，暂不删除记录：" + key);
                return false;
            }
            if (contents.ContainsKey(key))
            {
                return false;
            }
            confirmedMissing = true;
            if (!_devices.Remove(key))
            {
                return false;
            }
            SaveToDisk();
            return true;
        }

        public static bool TryGetFirstAccess(string key, out DateTimeOffset access)
        {
            access = default(DateTimeOffset);
            if (string.IsNullOrEmpty(key) || !IsLoadedForCurrentSave())
            {
                return false;
            }
            if (!_devices.TryGetValue(key, out DeviceRecord record))
            {
                return false;
            }
            return TryGetAccess(record, out access);
        }

        public static string GetCustomName(string key)
        {
            if (string.IsNullOrEmpty(key) || !IsLoadedForCurrentSave())
            {
                return "";
            }
            if (!_devices.TryGetValue(key, out DeviceRecord record) || record.CustomName == null)
            {
                return "";
            }
            return record.CustomName;
        }

        public static bool TryGetLastNonEmptyItemIds(string key, out List<int> ids)
        {
            ids = null;
            if (string.IsNullOrEmpty(key) || !IsLoadedForCurrentSave())
            {
                return false;
            }
            if (!_devices.TryGetValue(key, out DeviceRecord record)
                || record.LastNonEmptyItemIds == null
                || record.LastNonEmptyItemIds.Count == 0)
            {
                return false;
            }
            ids = new List<int>(record.LastNonEmptyItemIds);
            return true;
        }

        public static bool SetCustomName(string key, string name)
        {
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return false;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return false;
            }
            string safeName = TextUtil.TruncateTextElements(name ?? "", 30);
            if (!_devices.TryGetValue(key, out DeviceRecord record))
            {
                if (safeName.Length == 0)
                {
                    return false;
                }
                record = new DeviceRecord();
                _devices[key] = record;
            }
            bool changed = !string.Equals(record.CustomName ?? "", safeName, StringComparison.Ordinal);
            record.CustomName = safeName;
            if (IsRecordEmpty(record))
            {
                _devices.Remove(key);
            }
            SaveToDisk();
            return changed;
        }

        public static bool OnStorageOpened(string key, List<int> currentIds)
        {
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return false;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return false;
            }
            DeviceRecord record = GetOrCreateRecord(key);
            bool firstAccessAdded = false;
            if (!TryGetAccess(record, out DateTimeOffset _))
            {
                record.FirstAccessUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
                firstAccessAdded = true;
            }
            if (currentIds != null && currentIds.Count > 0)
            {
                ApplyContent(key, currentIds);
            }
            SaveToDisk();
            return firstAccessAdded;
        }

        public static bool RemoveAccess(string key)
        {
            if (string.IsNullOrEmpty(key) || !GameMain.isRunning)
            {
                return false;
            }
            if (!EnsureLoaded() || _blocked || _devices == null)
            {
                return false;
            }
            if (!_devices.TryGetValue(key, out DeviceRecord record))
            {
                return false;
            }
            if (string.IsNullOrEmpty(record.FirstAccessUtc) && !TryGetAccess(record, out DateTimeOffset _))
            {
                return false;
            }
            record.FirstAccessUtc = null;
            if (IsRecordEmpty(record))
            {
                _devices.Remove(key);
            }
            SaveToDisk();
            return true;
        }
    }
}

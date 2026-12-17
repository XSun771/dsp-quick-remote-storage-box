using System;
using System.Collections.Generic;
using QuickRemoteStorageBox.Data;
using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class MainWindow
    {
        private const int Cols = 12;

        private static bool _closeRequested;
        private static bool _settingsOpen;
        private static bool _contextMenuOpen;
        private static string _contextMenuKey;
        private static StorageInfo _contextMenuTarget;
        private static string _contextMenuStarName;
        private static string _contextMenuPlanetName;
        private static Vector2 _contextMenuPosition;
        private static string _locateMessage;
        private static bool _locateMessageError;
        private static float _locateMessageUntil;
        private static float _swallowClicksUntil;
        private static bool _dragging;
        private static Vector2 _dragLast;
        private static bool _resizing;
        private static Vector2 _resizeStartMouse;
        private static float _resizeStartW;
        private static float _resizeStartH;
        private static string _lastStorageHoverKey;

        public static bool PointerOverWindow { get; private set; }

        public static void Tick()
        {
            AppState st = AppState.Instance;
            try
            {
                NativeStorage.Tick();
                if (GameMain.data == null || GameMain.mainPlayer == null)
                {
                    RenameUi.Discard();
                    if (st.Open)
                    {
                        st.Close();
                    }
                    ResetInputState();
                    ResetPointer();
                    return;
                }

                if (ModConfig.Hotkey != null && !VFInput.inputing && !RenameUi.Focused
                    && ModConfig.Hotkey.Value.IsDown())
                {
                    if (st.Open)
                    {
                        RenameUi.CommitAndClose();
                        st.Close();
                    }
                    else
                    {
                        st.OpenPanel();
                    }
                }

                if (!st.Open)
                {
                    RenameUi.Discard();
                    ResetInputState();
                    ResetPointer();
                    return;
                }

                bool paused = false;
                bool fullscreen = false;
                try
                {
                    paused = GameMain.isPaused;
                }
                catch
                {
                }
                try
                {
                    fullscreen = VFInput.inFullscreenGUI;
                }
                catch
                {
                }

                st.Visible = !paused && !fullscreen;
                if (!st.Visible)
                {
                    RenameUi.OnPanelHidden();
                    ResetInputState();
                    ResetPointer();
                    return;
                }

                st.Scale = Mathf.Clamp((float)Screen.height / 1080f, 0.75f, 1.5f);
                UpdatePointerOverWindow(st);
                UiBlocker.SetBlocking(PointerOverWindow);
                st.TickRefresh();
            }
            catch (Exception ex)
            {
                UiBlocker.SetBlocking(false);
                Log.Error("Update 异常: " + ex);
            }
        }

        public static void ResetInputState()
        {
            _dragging = false;
            _resizing = false;
            _settingsOpen = false;
            _contextMenuOpen = false;
            _contextMenuKey = null;
            _contextMenuTarget = null;
            _contextMenuStarName = null;
            _contextMenuPlanetName = null;
            _lastStorageHoverKey = null;
            _locateMessage = null;
            _locateMessageError = false;
            _locateMessageUntil = 0f;
        }

        private static void ResetPointer()
        {
            PointerOverWindow = false;
            UiBlocker.SetBlocking(false);
        }

        private static void UpdatePointerOverWindow(AppState st)
        {
            try
            {
                float scale = st.Scale > 0.01f ? st.Scale : 1f;
                Vector3 mouse = Input.mousePosition;
                Vector2 point = new Vector2(mouse.x / scale, (Screen.height - mouse.y) / scale);
                PointerOverWindow = new Rect(st.X, st.Y, st.W, st.H).Contains(point)
                    || (RenameUi.IsOpen && RenameUi.GetWindowRect(st, scale).Contains(point));
            }
            catch
            {
                PointerOverWindow = false;
            }
        }

        public static void Draw()
        {
            AppState st = AppState.Instance;
            if (!st.Open || !st.Visible)
            {
                return;
            }
            Matrix4x4 previousMatrix = GUI.matrix;
            try
            {
                UiKit.Ensure();
                float scale = Mathf.Clamp((float)Screen.height / 1080f, 0.75f, 1.5f);
                st.Scale = scale;
                GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

                float screenWidth = Screen.width / scale;
                float screenHeight = Screen.height / scale;
                PanelLayout.ClampWindowSize(ref st.W, ref st.H, screenWidth, screenHeight);
                if (!st.PositionInitialized)
                {
                    st.X = Mathf.Max(0f, Mathf.Round((screenWidth - st.W) * 0.5f));
                    st.Y = Mathf.Max(0f, Mathf.Round((screenHeight - st.H) * 0.5f));
                    st.PositionInitialized = true;
                }
                st.X = Mathf.Clamp(st.X, 0f, Mathf.Max(0f, screenWidth - st.W));
                st.Y = Mathf.Clamp(st.Y, 0f, Mathf.Max(0f, screenHeight - st.H));

                RenameUi.PreDrawInput(st, scale);

                if (Event.current != null && Event.current.type == EventType.KeyDown)
                {
                    KeyCode key = Event.current.keyCode;
                    bool escape = key == KeyCode.Escape;
                    bool enter = key == KeyCode.Return || key == KeyCode.KeypadEnter;
                    if (escape && RenameUi.IsOpen)
                    {
                        EscapeGuard.Suppress();
                        if (!IsImeComposing())
                        {
                            RenameUi.CommitAndClose();
                            Event.current.Use();
                        }
                    }
                    else if (enter && RenameUi.IsOpen)
                    {
                        if (!IsImeComposing())
                        {
                            RenameUi.CommitAndClose();
                            Event.current.Use();
                        }
                    }
                    else if (escape)
                    {
                        EscapeGuard.Suppress();
                        if (_settingsOpen)
                        {
                            _settingsOpen = false;
                            _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
                        }
                        else if (_contextMenuOpen)
                        {
                            _contextMenuOpen = false;
                            _contextMenuKey = null;
                            _contextMenuTarget = null;
                            _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
                        }
                        else
                        {
                            _closeRequested = true;
                        }
                        Event.current.Use();
                    }
                }

                if (RenameUi.IsOpen)
                {
                    RenameUi.Draw(st, scale);
                }

                GUI.BeginGroup(new Rect(st.X, st.Y, st.W, st.H));
                try
                {
                    DrawPanel(st, scale);
                }
                finally
                {
                    GUI.EndGroup();
                }

                if (_closeRequested)
                {
                    _closeRequested = false;
                    RenameUi.CommitAndClose();
                    _settingsOpen = false;
                    _contextMenuOpen = false;
                    _contextMenuKey = null;
                    _contextMenuTarget = null;
                    st.Close();
                }

                if (PointerOverWindow && Event.current != null)
                {
                    VFInput.onGUI = true;
                }
            }
            catch (Exception ex)
            {
                Log.Error("面板绘制异常: " + ex);
            }
            finally
            {
                GUI.matrix = previousMatrix;
            }
        }

        private static void DrawPanel(AppState st, float scale)
        {
            GUI.Box(new Rect(0f, 0f, st.W, st.H), GUIContent.none, UiKit.Panel);

            Rect closeRect = new Rect(st.W - 30f, 3f, 20f, 20f);
            Rect settingsRect = new Rect(closeRect.x - 24f, 3f, 20f, 20f);
            Rect dragArea = new Rect(0f, 0f, Mathf.Max(0f, settingsRect.x - 4f), 24f);
            Rect grip = new Rect(st.W - 18f, st.H - 18f, 18f, 18f);

            HandleInput(st, dragArea, closeRect, settingsRect, grip, scale);

            if (GUI.Button(settingsRect, GUIContent.none, UiKit.Close))
            {
                _settingsOpen = !_settingsOpen;
                _contextMenuOpen = false;
                _contextMenuKey = null;
                _contextMenuTarget = null;
            }
            DrawSettingsGlyph(settingsRect, _settingsOpen);

            if (GUI.Button(closeRect, "×", UiKit.Close))
            {
                _closeRequested = true;
            }

            DrawTabs(st, new Rect(10f, 24f, st.W - 20f, 28f));
            UiKit.Divider(new Rect(10f, 51f, st.W - 20f, 1f));
            PanelMetrics metrics = PanelLayout.Measure(st.W, st.H);
            DrawGrid(st, new Rect(10f, 52f, st.W - 20f, metrics.ViewHeight));
            if (st.IsDropTab)
            {
                DrawDropStatus(st);
            }
            else
            {
                DrawLocateStatus(st);
            }
            DrawResizeGrip(grip);
            if (_settingsOpen)
            {
                DrawSettingsPopup(st);
            }
            if (_contextMenuOpen)
            {
                DrawContextMenu(st);
            }
        }

        private static void HandleInput(AppState st, Rect dragArea, Rect close, Rect settings, Rect grip, float scale)
        {
            Event current = Event.current;
            if (current == null)
            {
                return;
            }
            if (RenameUi.IsOpen && RenameUi.ContainsScreenPoint(st, ScreenMouse(scale), scale))
            {
                return;
            }
            if (current.type == EventType.MouseDown && current.button == 0
                && Time.realtimeSinceStartup < _swallowClicksUntil)
            {
                _swallowClicksUntil = 0f;
                current.Use();
                return;
            }
            if (_contextMenuOpen)
            {
                if (current.type == EventType.MouseDown)
                {
                    if (current.button == 0)
                    {
                        Rect menu = ContextMenuRect(st);
                        int count = ContextMenuItemCount(st);
                        for (int i = 0; i < count; i++)
                        {
                            Rect row = ContextMenuRow(menu, i);
                            if (row.Contains(current.mousePosition))
                            {
                                string key = _contextMenuKey;
                                StorageInfo target = _contextMenuTarget;
                                string starName = _contextMenuStarName;
                                string planetName = _contextMenuPlanetName;
                                _contextMenuOpen = false;
                                _contextMenuKey = null;
                                _contextMenuTarget = null;
                                _contextMenuStarName = null;
                                _contextMenuPlanetName = null;
                                _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
                                current.Use();
                                InvokeContextMenuItem(st, key, target, starName, planetName, i);
                                return;
                            }
                        }
                    }
                    _contextMenuOpen = false;
                    _contextMenuKey = null;
                    _contextMenuTarget = null;
                    _contextMenuStarName = null;
                    _contextMenuPlanetName = null;
                    _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
                    current.Use();
                }
                return;
            }
            if (_settingsOpen)
            {
                if (current.type == EventType.MouseDown && current.button != 0)
                {
                    current.Use();
                    return;
                }
                if (current.type == EventType.MouseDown && current.button == 0)
                {
                    Rect popup = SettingsPopupRect(st);
                    Rect first = SettingRow(popup, 0);
                    if (first.Contains(current.mousePosition))
                    {
                        ApplyScope(st, true);
                        current.Use();
                        return;
                    }
                    Rect second = SettingRow(popup, 1);
                    if (second.Contains(current.mousePosition))
                    {
                        ApplyScope(st, false);
                        current.Use();
                        return;
                    }
                    _settingsOpen = false;
                    _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
                    current.Use();
                }
                return;
            }
            if (_resizing)
            {
                if (current.type == EventType.MouseDrag)
                {
                    Vector2 mouse = ScreenMouse(scale);
                    float screenWidth = Screen.width / Mathf.Max(0.01f, scale);
                    float screenHeight = Screen.height / Mathf.Max(0.01f, scale);
                    float width = _resizeStartW + (mouse.x - _resizeStartMouse.x);
                    float height = _resizeStartH + (mouse.y - _resizeStartMouse.y);
                    PanelLayout.ClampWindowSize(ref width, ref height, screenWidth, screenHeight);
                    st.W = width;
                    st.H = height;
                    st.X = Mathf.Clamp(st.X, 0f, Mathf.Max(0f, screenWidth - st.W));
                    st.Y = Mathf.Clamp(st.Y, 0f, Mathf.Max(0f, screenHeight - st.H));
                    current.Use();
                }
                else if (current.type == EventType.MouseUp || current.rawType == EventType.MouseUp)
                {
                    _resizing = false;
                    st.SaveWindowPosition();
                }
                return;
            }
            if (current.type == EventType.MouseDown && current.button == 0
                && grip.Contains(current.mousePosition))
            {
                _resizing = true;
                _resizeStartMouse = ScreenMouse(scale);
                _resizeStartW = st.W;
                _resizeStartH = st.H;
                current.Use();
                return;
            }
            if (!_dragging)
            {
                if (current.type == EventType.MouseDown && current.button == 0
                    && dragArea.Contains(current.mousePosition)
                    && !close.Contains(current.mousePosition)
                    && !settings.Contains(current.mousePosition))
                {
                    _dragging = true;
                    _dragLast = ScreenMouse(scale);
                    current.Use();
                }
                return;
            }
            if (current.type == EventType.MouseDrag)
            {
                Vector2 mouse = ScreenMouse(scale);
                st.X += mouse.x - _dragLast.x;
                st.Y += mouse.y - _dragLast.y;
                _dragLast = mouse;
                float screenWidth = Screen.width / Mathf.Max(0.01f, scale);
                float screenHeight = Screen.height / Mathf.Max(0.01f, scale);
                st.X = Mathf.Clamp(st.X, 0f, Mathf.Max(0f, screenWidth - st.W));
                st.Y = Mathf.Clamp(st.Y, 0f, Mathf.Max(0f, screenHeight - st.H));
                current.Use();
            }
            else if (current.type == EventType.MouseUp || current.rawType == EventType.MouseUp)
            {
                _dragging = false;
                st.SaveWindowPosition();
            }
        }

        private static bool IsImeComposing()
        {
            try
            {
                return !string.IsNullOrEmpty(Input.compositionString);
            }
            catch
            {
                return false;
            }
        }

        private static Vector2 ScreenMouse(float scale)
        {
            Vector3 mouse = Input.mousePosition;
            return new Vector2(mouse.x / scale, ((float)Screen.height - mouse.y) / scale);
        }

        private static Vector2 PanelMouse(AppState st)
        {
            Vector2 mouse = ScreenMouse(st.Scale > 0.01f ? st.Scale : 1f);
            return new Vector2(mouse.x - st.X, mouse.y - st.Y);
        }

        private static Rect SettingsPopupRect(AppState st)
        {
            float width = Mathf.Min(340f, Mathf.Max(180f, st.W - 20f));
            const float height = 104f;
            return new Rect(st.W - 10f - width, 26f, width, height);
        }

        private static Rect SettingRow(Rect popup, int index)
        {
            return new Rect(popup.x + 10f, popup.y + 34f + (float)index * 36f, popup.width - 20f, 30f);
        }

        private static void ApplyScope(AppState st, bool allPlanets)
        {
            _settingsOpen = false;
            _swallowClicksUntil = Time.realtimeSinceStartup + 0.25f;
            if (st.ShowAllPlanets == allPlanets)
            {
                return;
            }
            st.ShowAllPlanets = allPlanets;
            if (ModConfig.ShowAllPlanets != null)
            {
                ModConfig.ShowAllPlanets.Value = allPlanets;
            }
            try
            {
                st.OnScopeChanged();
            }
            catch (Exception ex)
            {
                Log.Error("切换显示范围失败: " + ex);
            }
        }

        private static void DrawSettingsPopup(AppState st)
        {
            Rect popup = SettingsPopupRect(st);
            GUI.Box(popup, GUIContent.none, UiKit.Box);
            GUI.Label(new Rect(popup.x + 12f, popup.y + 7f, popup.width - 24f, 18f),
                Locale.T("显示范围", "Display scope"), UiKit.PopupTitle);
            DrawSettingRow(SettingRow(popup, 0),
                Locale.T("显示所有星球的储物箱、掉落物", "All planets: boxes and drops"), st.ShowAllPlanets);
            DrawSettingRow(SettingRow(popup, 1),
                Locale.T("只显示当前星球的储物箱、掉落物", "Only the current planet"), !st.ShowAllPlanets);
        }

        private static void DrawSettingRow(Rect rect, string text, bool selected)
        {
            GUI.Box(rect, GUIContent.none, selected ? UiKit.RowSel : UiKit.Chip);
            Rect dot = new Rect(rect.x + 9f, rect.y + (rect.height - 10f) * 0.5f, 10f, 10f);
            Color previous = GUI.color;
            GUI.color = selected ? UiKit.Accent : UiKit.Muted;
            GUI.DrawTexture(dot, UiKit.WhiteTex);
            GUI.color = previous;
            GUI.Label(new Rect(rect.x + 26f, rect.y, rect.width - 32f, rect.height), text,
                selected ? UiKit.OptionTextOn : UiKit.OptionText);
        }

        private static int ContextMenuItemCount(AppState st)
        {
            return st.Tab == AppState.TabVisited ? 3 : 2;
        }

        private static Rect ContextMenuRect(AppState st)
        {
            const float width = 190f;
            const float rowHeight = 28f;
            const float gap = 4f;
            int count = ContextMenuItemCount(st);
            float height = 12f + (float)count * rowHeight + (float)(count - 1) * gap;
            float x = Mathf.Clamp(_contextMenuPosition.x + 2f, 0f, Mathf.Max(0f, st.W - width - 4f));
            float y = Mathf.Clamp(_contextMenuPosition.y + 2f, 0f, Mathf.Max(0f, st.H - height - 4f));
            return new Rect(x, y, width, height);
        }

        private static Rect ContextMenuRow(Rect menu, int index)
        {
            const float rowHeight = 28f;
            const float gap = 4f;
            return new Rect(menu.x + 6f, menu.y + 6f + (float)index * (rowHeight + gap),
                menu.width - 12f, rowHeight);
        }

        private static string ContextMenuLabel(int index)
        {
            if (index == 0)
            {
                return Locale.T("重命名", "Rename");
            }
            if (index == 1)
            {
                return Locale.T("定位", "Locate");
            }
            return Locale.T("移出访问记录", "Remove from visited");
        }

        private static void InvokeContextMenuItem(AppState st, string key, StorageInfo target,
            string starName, string planetName, int index)
        {
            if (index == 0)
            {
                if (!string.IsNullOrEmpty(key))
                {
                    RenameUi.Begin(key);
                }
                return;
            }
            if (index == 1)
            {
                LocateDevice(st, key, target, starName, planetName);
                return;
            }
            if (index == 2 && st.Tab == AppState.TabVisited && !string.IsNullOrEmpty(key))
            {
                st.RemoveVisited(key);
            }
        }

        private static void LocateDevice(AppState st, string key, StorageInfo target,
            string fallbackStarName, string fallbackPlanetName)
        {
            LocateResult result = LocateService.TryLocate(target);
            string star = !string.IsNullOrEmpty(result.StarName) ? result.StarName : fallbackStarName;
            string planet = !string.IsNullOrEmpty(result.PlanetName) ? result.PlanetName : fallbackPlanetName;
            if (string.IsNullOrEmpty(star))
            {
                star = "?";
            }
            if (string.IsNullOrEmpty(planet))
            {
                planet = "?";
            }
            if (result.Outcome == LocateOutcome.Marked)
            {
                Log.Info("定位成功：" + key + " -> " + star + " - " + planet);
                _closeRequested = true;
                return;
            }
            if (result.Outcome == LocateOutcome.Travel)
            {
                string text = string.Format(
                    Locale.T("请前往 {0} - {1}", "Please travel to {0} - {1}"), star, planet);
                ShowLocateMessage(text, false);
                Log.Info("定位提示：" + text);
                return;
            }
            if (result.Outcome == LocateOutcome.Missing)
            {
                bool removed = false;
                bool confirmedMissing = false;
                try
                {
                    removed = SaveDatabase.TryRemoveMissingDevice(key, out confirmedMissing);
                }
                catch (Exception ex)
                {
                    Log.Warn("定位目标缺失时清理记录失败: " + ex.Message);
                }
                string text = string.Format(
                    Locale.T("目标设备已不存在：{0} - {1}", "Target device no longer exists: {0} - {1}"),
                    star, planet);
                ShowLocateMessage(text, true);
                Log.Warn("定位目标不存在：" + key + "；" + (removed
                    ? "已删除记录"
                    : (confirmedMissing ? "无记录可删除" : "尚未确认可安全删除")));
                try
                {
                    st.Scan(false);
                }
                catch (Exception ex)
                {
                    Log.Warn("定位目标缺失后刷新界面失败: " + ex.Message);
                }
                return;
            }
            if (result.Outcome == LocateOutcome.MarkerFailed)
            {
                string text = string.Format(
                    Locale.T("无法设置目的地标记：{0} - {1}", "Could not set destination marker: {0} - {1}"),
                    star, planet);
                ShowLocateMessage(text, true);
                Log.Warn("定位标记设置失败：" + key + " -> " + star + " - " + planet);
                return;
            }
            string unavailable = string.Format(
                Locale.T("无法定位：目标设备暂时不可用（{0} - {1}）",
                    "Cannot locate: target device is temporarily unavailable ({0} - {1})"),
                star, planet);
            ShowLocateMessage(unavailable, true);
            Log.Warn("定位目标暂时不可用：" + key + " -> " + star + " - " + planet);
        }

        private static void ShowLocateMessage(string text, bool error)
        {
            _locateMessage = text;
            _locateMessageError = error;
            _locateMessageUntil = Time.realtimeSinceStartup + 10f;
        }

        private static void DrawContextMenu(AppState st)
        {
            Rect menu = ContextMenuRect(st);
            GUI.Box(menu, GUIContent.none, UiKit.Box);
            int count = ContextMenuItemCount(st);
            for (int i = 0; i < count; i++)
            {
                Rect row = ContextMenuRow(menu, i);
                bool hovered = Event.current != null && row.Contains(Event.current.mousePosition);
                GUI.Box(row, GUIContent.none, hovered ? UiKit.RowSel : UiKit.Chip);
                GUI.Label(new Rect(row.x + 12f, row.y, row.width - 20f, row.height),
                    ContextMenuLabel(i), UiKit.OptionTextOn);
            }
        }

        private static void DrawSettingsGlyph(Rect rect, bool active)
        {
            Color previous = GUI.color;
            GUI.color = active ? UiKit.Accent : UiKit.Muted;
            float x = rect.x + 5f;
            float width = rect.width - 10f;
            for (int i = 0; i < 3; i++)
            {
                float y = rect.y + 6f + (float)i * 4f;
                GUI.DrawTexture(new Rect(x, y, width, 1.5f), UiKit.WhiteTex);
                float knob = i == 0 ? 0.25f : (i == 1 ? 0.68f : 0.44f);
                GUI.DrawTexture(new Rect(x + width * knob, y - 1.5f, 3f, 4.5f), UiKit.WhiteTex);
            }
            GUI.color = previous;
        }

        private static void DrawResizeGrip(Rect grip)
        {
            Color previous = GUI.color;
            GUI.color = new Color(UiKit.Accent.r, UiKit.Accent.g, UiKit.Accent.b, 0.55f);
            for (int i = 0; i < 3; i++)
            {
                float len = 6f + (float)i * 4f;
                GUI.DrawTexture(new Rect(grip.xMax - 3f - len, grip.yMax - 3f - (float)i * 4f,
                    len, 1.5f), UiKit.WhiteTex);
                GUI.DrawTexture(new Rect(grip.xMax - 3f - (float)i * 4f, grip.yMax - 3f - len,
                    1.5f, len), UiKit.WhiteTex);
            }
            GUI.color = previous;
        }

        private static void DrawTabs(AppState st, Rect area)
        {
            if (st.Tabs.Count == 0)
            {
                return;
            }
            int buttonCount = st.Tabs.Count + (st.IsDropTab ? 1 : 0);
            float tabWidth = Mathf.Clamp(
                (area.width - 6f * (float)(buttonCount - 1)) / (float)buttonCount, 40f, 104f);
            int fontSize = tabWidth < 66f ? 9 : (tabWidth < 86f ? 10 : 11);
            UiKit.Tab.fontSize = fontSize;
            UiKit.TabOn.fontSize = fontSize;
            float x = area.x;
            float y = area.y + 2f;
            for (int i = 0; i < st.Tabs.Count; i++)
            {
                bool selected = st.TabIndex == i;
                if (GUI.Button(new Rect(x, y, tabWidth, 22f), TabLabel(st.Tabs[i]),
                    selected ? UiKit.TabOn : UiKit.Tab))
                {
                    st.SelectTab(i);
                }
                x += tabWidth + 6f;
            }
            if (st.IsDropTab && GUI.Button(new Rect(area.xMax - tabWidth, y, tabWidth, 22f),
                Locale.T("全部拿取", "Take all"), UiKit.TabOn))
            {
                st.Drops.TakeAll(st.IsBuildingDropTab, st.ScopePlanetId);
            }
        }

        private static string TabLabel(int tab)
        {
            switch (tab)
            {
                case AppState.TabVisited:
                    return Locale.T("远程访问过的", "Visited");
                case 0:
                    return Locale.T("建筑", "Buildings");
                case 1:
                    return Locale.T("原材料", "Materials");
                case 2:
                    return Locale.T("混合", "Mixed");
                case 3:
                    return Locale.T("空箱", "Empty");
                case AppState.TabDropsBuilding:
                    return Locale.T("建筑掉落", "Bldg drops");
                case AppState.TabDropsMaterial:
                    return Locale.T("材料掉落", "Mat drops");
                default:
                    return "?";
            }
        }

        private static string EmptyHint(AppState st, bool drops)
        {
            if (!st.ShowAllPlanets && st.LocalPlanetId < 0)
            {
                return Locale.T("当前不在星球上：只显示当前星球的物品", "Not on a planet: current-planet scope");
            }
            if (!drops)
            {
                return Locale.T("没有储物箱", "No storage boxes");
            }
            return Locale.T("地面上没有掉落物", "No drops on the ground");
        }

        private static string VisitedHint(AppState st)
        {
            if (!st.ShowAllPlanets && st.LocalPlanetId < 0)
            {
                return Locale.T("当前不在星球上：只显示当前星球的物品", "Not on a planet: current-planet scope");
            }
            if (!st.ShowAllPlanets)
            {
                return Locale.T("当前星球没有远程访问过的储物箱", "No visited storage boxes on this planet");
            }
            return Locale.T("还没有远程访问过的储物箱", "No visited storage boxes yet");
        }

        private static void DrawGrid(AppState st, Rect view)
        {
            if (st.IsDropTab)
            {
                _lastStorageHoverKey = null;
                DrawDropGrid(st, view);
                return;
            }
            int tab = st.Tab;
            List<StorageInfo> list;
            if (tab == AppState.TabVisited)
            {
                list = st.Visited;
            }
            else
            {
                if (tab < 0 || tab >= st.Categories.Length)
                {
                    _lastStorageHoverKey = null;
                    return;
                }
                list = st.Categories[tab];
            }
            if (list.Count == 0)
            {
                _lastStorageHoverKey = null;
                GUI.Label(view,
                    tab == AppState.TabVisited ? VisitedHint(st) : EmptyHint(st, false),
                    UiKit.Hint);
                return;
            }
            PanelMetrics metrics = PanelLayout.Measure(st.W, st.H);
            float pitch = metrics.Pitch;
            float cell = metrics.Cell;
            int visibleRows = metrics.VisibleRows;
            int rowCount = (list.Count + Cols - 1) / Cols;
            float contentHeight = Mathf.Max(view.height, rowCount * pitch - 4f);
            float maxScroll = Mathf.Max(0f, contentHeight - view.height);
            st.BoxScroll.y = Mathf.Clamp(st.BoxScroll.y, 0f, maxScroll);
            Rect contentRect = new Rect(0f, 0f, metrics.ContentWidth, contentHeight);
            st.BoxScroll = GUI.BeginScrollView(view, st.BoxScroll, contentRect, false, rowCount > visibleRows);
            StorageInfo hoveredBox = null;
            try
            {
                int firstRow = Mathf.Clamp(
                    Mathf.FloorToInt(st.BoxScroll.y / pitch), 0, Mathf.Max(0, rowCount - 1));
                int endRow = Mathf.Min(rowCount, firstRow + visibleRows + 1);
                for (int row = firstRow; row < endRow; row++)
                {
                    for (int col = 0; col < Cols; col++)
                    {
                        GUI.Box(new Rect(col * pitch, row * pitch, cell, cell),
                            GUIContent.none, UiKit.SlotEmpty);
                    }
                }
                for (int row = firstRow; row < endRow; row++)
                {
                    for (int col = 0; col < Cols; col++)
                    {
                        int index = row * Cols + col;
                        if (index >= list.Count)
                        {
                            break;
                        }
                        Rect rect = new Rect(col * pitch, row * pitch, cell, cell);
                        StorageInfo box = list[index];
                        DrawCell(st, rect, box, cell);
                        if (box != null && Event.current != null && rect.Contains(Event.current.mousePosition))
                        {
                            hoveredBox = box;
                        }
                    }
                }
            }
            finally
            {
                GUI.EndScrollView();
            }
            bool blocked = _settingsOpen || _contextMenuOpen || RenameUi.IsOpen;
            if (hoveredBox != null && !blocked && !_closeRequested
                && view.Contains(PanelMouse(st)))
            {
                HandleStorageHover(st, hoveredBox);
            }
            else
            {
                _lastStorageHoverKey = null;
            }
        }

        private static void DrawCell(AppState st, Rect rect, StorageInfo box, float cell)
        {
            bool rightClicked = box != null
                && Event.current != null
                && Event.current.type == EventType.MouseDown
                && Event.current.button == 1
                && rect.Contains(Event.current.mousePosition);
            if (rightClicked)
            {
                _contextMenuOpen = true;
                _contextMenuKey = box.Key;
                _contextMenuTarget = box;
                _contextMenuStarName = box.StarName;
                _contextMenuPlanetName = box.PlanetName;
                _contextMenuPosition = PanelMouse(st);
                _settingsOpen = false;
                _swallowClicksUntil = 0f;
                Event.current.Use();
            }
            else if (GUI.Button(rect, GUIContent.none, UiKit.Slot))
            {
                OpenBox(st, box);
            }
            float inset = Mathf.Max(2f, cell * 0.0833f);
            UiKit.DrawStorageIcon(
                new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f), box);
            if (box != null && box.ShowCount && box.TotalCount > 0)
            {
                UiKit.DrawCount(rect, box.TotalCount);
            }
            if (box != null && st.Selected != null && st.Selected.Key == box.Key)
            {
                UiKit.DrawCorners(rect,
                    new Color(UiKit.Accent.r, UiKit.Accent.g, UiKit.Accent.b, 0.85f),
                    Mathf.Max(5f, cell * 0.15f), Mathf.Max(1.5f, cell * 0.033f));
            }
        }

        private static void HandleStorageHover(AppState st, StorageInfo box)
        {
            if (box == null || box.Storage == null)
            {
                _lastStorageHoverKey = null;
                return;
            }
            List<int> currentIds;
            try
            {
                currentIds = StorageContent.ReadItemIds(box.Storage);
            }
            catch (Exception ex)
            {
                Log.Warn("读取储物箱当前内容失败：" + ex.Message);
                _lastStorageHoverKey = null;
                return;
            }
            if (!string.Equals(_lastStorageHoverKey, box.Key, StringComparison.Ordinal))
            {
                _lastStorageHoverKey = box.Key;
                try
                {
                    SaveDatabase.OnHoverContent(box.Key, currentIds);
                }
                catch (Exception ex)
                {
                    Log.Warn("记录悬停储物箱内容失败：" + ex.Message);
                }
            }
            string name = SaveDatabase.GetCustomName(box.Key);
            string material = "";
            if (currentIds.Count > 0)
            {
                material = StorageContent.BuildMaterialLine(currentIds, false);
            }
            else if (SaveDatabase.TryGetLastNonEmptyItemIds(box.Key, out List<int> history))
            {
                material = StorageContent.BuildMaterialLine(history, true);
            }
            string text = "";
            if (!string.IsNullOrEmpty(name))
            {
                text = name;
            }
            if (!string.IsNullOrEmpty(material))
            {
                if (text.Length > 0)
                {
                    text += "\n";
                }
                text += material;
            }
            if (text.Length == 0)
            {
                return;
            }
            DrawStorageTooltip(st, text);
        }

        private static void DrawStorageTooltip(AppState st, string text)
        {
            GUIContent content = new GUIContent(text);
            float width = Mathf.Min(480f, st.W - 24f);
            width = Mathf.Max(120f, width);
            float height = UiKit.Tooltip.CalcHeight(content, width);
            Vector2 mouse = PanelMouse(st);
            float x = mouse.x + 16f;
            float y = mouse.y + 12f;
            if (x + width > st.W - 6f)
            {
                x = st.W - 6f - width;
            }
            if (y + height > st.H - 6f)
            {
                y = mouse.y - height - 8f;
            }
            x = Mathf.Max(4f, x);
            y = Mathf.Max(4f, y);
            GUI.Box(new Rect(x, y, width, height), content, UiKit.Tooltip);
        }

        private static void DrawDropGrid(AppState st, Rect view)
        {
            DropState drops = st.Drops;
            List<DropEntry> list = st.IsBuildingDropTab ? drops.Building : drops.Material;
            if (list.Count == 0)
            {
                GUI.Label(view,
                    drops.TypeCount > 0
                        ? Locale.T("这个分类下没有掉落物", "No drops in this category")
                        : EmptyHint(st, true), UiKit.Hint);
                drops.HoverItemId = 0;
                drops.HoverCount = 0;
                return;
            }
            PanelMetrics metrics = PanelLayout.Measure(st.W, st.H);
            float pitch = metrics.Pitch;
            float cell = metrics.Cell;
            int visibleRows = metrics.VisibleRows;
            int rowCount = (list.Count + Cols - 1) / Cols;
            float contentHeight = Mathf.Max(view.height, rowCount * pitch - 4f);
            float maxScroll = Mathf.Max(0f, contentHeight - view.height);
            drops.Scroll.y = Mathf.Clamp(drops.Scroll.y, 0f, maxScroll);
            Rect contentRect = new Rect(0f, 0f, metrics.ContentWidth, contentHeight);
            drops.Scroll = GUI.BeginScrollView(view, drops.Scroll, contentRect, false, rowCount > visibleRows);
            int clickedItemId = 0;
            int hoverItemId = 0;
            long hoverCount = 0L;
            try
            {
                int firstRow = Mathf.Clamp(
                    Mathf.FloorToInt(drops.Scroll.y / pitch), 0, Mathf.Max(0, rowCount - 1));
                int endRow = Mathf.Min(rowCount, firstRow + visibleRows + 1);
                for (int row = firstRow; row < endRow; row++)
                {
                    for (int col = 0; col < Cols; col++)
                    {
                        GUI.Box(new Rect(col * pitch, row * pitch, cell, cell),
                            GUIContent.none, UiKit.SlotEmpty);
                    }
                }
                float inset = Mathf.Max(2f, cell * 0.0833f);
                for (int row = firstRow; row < endRow; row++)
                {
                    for (int col = 0; col < Cols; col++)
                    {
                        int index = row * Cols + col;
                        if (index >= list.Count)
                        {
                            break;
                        }
                        DropEntry entry = list[index];
                        Rect rect = new Rect(col * pitch, row * pitch, cell, cell);
                        if (GUI.Button(rect, GUIContent.none, UiKit.Slot))
                        {
                            clickedItemId = entry.ItemId;
                        }
                        UiKit.DrawItemIcon(
                            new Rect(rect.x + inset, rect.y + inset,
                                rect.width - inset * 2f, rect.height - inset * 2f), entry.ItemId);
                        UiKit.DrawCount(rect, entry.Count);
                        if (Event.current != null && rect.Contains(Event.current.mousePosition))
                        {
                            hoverItemId = entry.ItemId;
                            hoverCount = entry.Count;
                        }
                    }
                }
            }
            finally
            {
                GUI.EndScrollView();
            }
            drops.HoverItemId = hoverItemId;
            drops.HoverCount = hoverCount;
            if (hoverItemId > 0)
            {
                DrawDropTooltip(st, hoverItemId, hoverCount);
            }
            if (clickedItemId > 0)
            {
                drops.Take(clickedItemId, st.ScopePlanetId);
            }
        }

        private static void DrawDropTooltip(AppState st, int itemId, long count)
        {
            string name = ItemDb.Name(itemId);
            string type = ItemDb.TypeText(itemId);
            string text = name + "\n" + type + " · " + Locale.Exact(count) + Locale.T(" 个", " items");
            if (itemId == 1099)
            {
                text += "\n" + Locale.T("（沙土：拿取后存入沙土池）", "(soil pile: goes to the sand pool)");
            }
            text += "\n" + Locale.T("点击 → 全部拿取", "Click -> take all");
            GUIContent content = new GUIContent(text);
            float width = Mathf.Min(300f, st.W - 24f);
            float height = UiKit.Tooltip.CalcHeight(content, width);
            Vector2 mouse = Event.current.mousePosition;
            float x = mouse.x + 16f;
            float y = mouse.y + 12f;
            if (x + width > st.W - 6f)
            {
                x = st.W - 6f - width;
            }
            if (y + height > st.H - 6f)
            {
                y = mouse.y - height - 8f;
            }
            x = Mathf.Max(4f, x);
            y = Mathf.Max(4f, y);
            GUI.Box(new Rect(x, y, width, height), content, UiKit.Tooltip);
        }

        private static void DrawDropStatus(AppState st)
        {
            string status = st.Drops.CurrentStatus;
            if (string.IsNullOrEmpty(status))
            {
                return;
            }
            GUIContent content = new GUIContent(status);
            float width = Mathf.Min(460f, st.W - 32f);
            float height = UiKit.Tooltip.CalcHeight(content, width);
            float x = Mathf.Round((st.W - width) * 0.5f);
            GUI.Box(new Rect(x, st.H - height - 22f, width, height), content,
                st.Drops.StatusError ? UiKit.ToastBad : UiKit.Toast);
        }

        private static void DrawLocateStatus(AppState st)
        {
            if (string.IsNullOrEmpty(_locateMessage)
                || Time.realtimeSinceStartup > _locateMessageUntil)
            {
                return;
            }
            GUIContent content = new GUIContent(_locateMessage);
            float width = Mathf.Min(480f, st.W - 32f);
            float height = UiKit.Tooltip.CalcHeight(content, width);
            float x = Mathf.Round((st.W - width) * 0.5f);
            GUI.Box(new Rect(x, st.H - height - 22f, width, height), content,
                _locateMessageError ? UiKit.ToastBad : UiKit.Toast);
        }

        private static void OpenBox(AppState st, StorageInfo box)
        {
            if (box == null)
            {
                return;
            }
            if (box.StorageId <= 0)
            {
                Log.Warn("储物箱已失效，重新扫描: storageId=" + box.StorageId);
                st.Scan(true);
                return;
            }
            if (NativeStorage.TryOpen(box))
            {
                st.Selected = box;
                try
                {
                    List<int> currentIds = StorageContent.ReadItemIds(box.Storage);
                    if (SaveDatabase.OnStorageOpened(box.Key, currentIds))
                    {
                        Log.Info("记录首次访问：" + box.Key);
                    }
                }
                catch (Exception ex)
                {
                    Log.Warn("记录首次访问失败：" + ex.Message);
                }
                _closeRequested = true;
                return;
            }
            string reason = NativeStorage.LastFailure;
            if (string.IsNullOrEmpty(reason))
            {
                reason = "unknown";
            }
            Log.Error("远程储物箱打开失败：" + reason);
        }
    }
}

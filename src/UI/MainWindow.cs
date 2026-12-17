using System;
using System.Collections.Generic;
using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class MainWindow
    {
        private const int Cols = 12;
        private static bool _closeRequested;

        public static bool PointerOverWindow { get; private set; }

        public static void Tick()
        {
            AppState st = AppState.Instance;
            try
            {
                NativeStorage.Tick();
                if (GameMain.data == null || GameMain.mainPlayer == null)
                {
                    if (st.Open)
                    {
                        st.Close();
                    }
                    ResetPointer();
                    return;
                }

                if (ModConfig.Hotkey != null && !VFInput.inputing && ModConfig.Hotkey.Value.IsDown())
                {
                    st.Toggle();
                }

                if (!st.Open)
                {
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
                    ResetPointer();
                    return;
                }

                st.Scale = Mathf.Clamp((float)Screen.height / 1080f, 0.75f, 1.5f);
                UpdatePointerOverWindow(st);
                UiBlocker.SetBlocking(PointerOverWindow);
            }
            catch (Exception ex)
            {
                UiBlocker.SetBlocking(false);
                Log.Error("Update 异常: " + ex);
            }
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
                PointerOverWindow = new Rect(st.X, st.Y, st.W, st.H).Contains(point);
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

                if (Event.current != null
                    && Event.current.type == EventType.KeyDown
                    && Event.current.keyCode == KeyCode.Escape)
                {
                    _closeRequested = true;
                    EscapeGuard.Suppress();
                    Event.current.Use();
                }

                GUI.BeginGroup(new Rect(st.X, st.Y, st.W, st.H));
                try
                {
                    DrawPanel(st);
                }
                finally
                {
                    GUI.EndGroup();
                }

                if (_closeRequested)
                {
                    _closeRequested = false;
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

        private static void DrawPanel(AppState st)
        {
            GUI.Box(new Rect(0f, 0f, st.W, st.H), GUIContent.none, UiKit.Panel);

            Rect closeRect = new Rect(st.W - 30f, 4f, 20f, 20f);
            if (GUI.Button(closeRect, "×", UiKit.Close))
            {
                _closeRequested = true;
            }

            DrawTabs(st, new Rect(10f, 24f, st.W - 20f, 28f));
            UiKit.Divider(new Rect(10f, 51f, st.W - 20f, 1f));
            PanelMetrics metrics = PanelLayout.Measure(st.W, st.H);
            DrawGrid(st, new Rect(10f, 52f, st.W - 20f, metrics.ViewHeight), metrics);
        }

        private static void DrawTabs(AppState st, Rect area)
        {
            if (st.Tabs.Count == 0)
            {
                return;
            }
            int count = st.Tabs.Count;
            float tabWidth = Mathf.Clamp((area.width - 6f * (count - 1)) / count, 40f, 104f);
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
        }

        private static string TabLabel(int tab)
        {
            switch (tab)
            {
                case StorageInfo.CatBuilding:
                    return Locale.T("建筑", "Buildings");
                case StorageInfo.CatMaterial:
                    return Locale.T("原材料", "Materials");
                case StorageInfo.CatMixed:
                    return Locale.T("混合", "Mixed");
                case StorageInfo.CatEmpty:
                    return Locale.T("空箱", "Empty");
                default:
                    return "?";
            }
        }

        private static void DrawGrid(AppState st, Rect view, PanelMetrics metrics)
        {
            int tab = st.Tab;
            if (tab < 0 || tab >= st.Categories.Length)
            {
                return;
            }
            List<StorageInfo> list = st.Categories[tab];
            if (list.Count == 0)
            {
                GUI.Label(view, Locale.T("没有储物箱", "No storage boxes"), UiKit.Hint);
                return;
            }

            float pitch = metrics.Pitch;
            float cell = metrics.Cell;
            int visibleRows = metrics.VisibleRows;
            int rowCount = (list.Count + Cols - 1) / Cols;
            float contentHeight = Mathf.Max(view.height, rowCount * pitch - 4f);
            float maxScroll = Mathf.Max(0f, contentHeight - view.height);
            if (st.BoxScroll.y > maxScroll)
            {
                st.BoxScroll.y = maxScroll;
            }
            if (st.BoxScroll.y < 0f)
            {
                st.BoxScroll.y = 0f;
            }

            Rect contentRect = new Rect(0f, 0f, metrics.ContentWidth, contentHeight);
            st.BoxScroll = GUI.BeginScrollView(
                view, st.BoxScroll, contentRect, false, rowCount > visibleRows);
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
                        if (GUI.Button(rect, GUIContent.none, UiKit.Slot))
                        {
                            OpenBox(st, box);
                        }
                        float inset = Mathf.Max(2f, cell * 0.0833f);
                        UiKit.DrawStorageIcon(
                            new Rect(rect.x + inset, rect.y + inset,
                                rect.width - inset * 2f, rect.height - inset * 2f), box);
                        if (box.ShowCount && box.TotalCount > 0)
                        {
                            UiKit.DrawCount(rect, box.TotalCount);
                        }
                    }
                }
            }
            finally
            {
                GUI.EndScrollView();
            }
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
                st.Scan();
                return;
            }
            if (NativeStorage.TryOpen(box))
            {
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

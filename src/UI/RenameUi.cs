using System;
using QuickRemoteStorageBox.Data;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class RenameUi
    {
        private const string ControlName = "QuickRemoteStorageBox.RenameField";
        private const float WindowWidth = 420f;
        private const float WindowHeight = 104f;
        private const float ButtonWidth = 84f;
        private const float ButtonHeight = 26f;
        private const float Padding = 12f;
        private const float FieldTop = 32f;
        private const float FieldHeight = 28f;
        private const float ButtonTop = 68f;

        private static bool _open;
        private static string _key = "";
        private static string _draft = "";
        private static bool _focusRequested;
        private static bool _blurRequested;
        private static bool _suppressFocus;
        private static bool _focused;

        public static bool IsOpen
        {
            get { return _open; }
        }

        public static bool Focused
        {
            get { return _focused; }
        }

        public static string TargetKey
        {
            get { return _key; }
        }

        public static void Begin(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            if (_open)
            {
                CommitAndClose();
            }
            _key = key;
            _draft = SaveDatabase.GetCustomName(key);
            _open = true;
            _focusRequested = true;
            _blurRequested = false;
            _suppressFocus = false;
            _focused = true;
        }

        public static void CommitAndClose()
        {
            if (!_open)
            {
                return;
            }
            string key = _key;
            string draft = _draft;
            ResetState();
            try
            {
                SaveDatabase.SetCustomName(key, draft);
            }
            catch (Exception ex)
            {
                Log.Warn("保存自定义名称失败：" + ex.Message);
            }
        }

        public static void CancelAndClose()
        {
            if (!_open)
            {
                return;
            }
            ResetState();
        }

        public static void Discard()
        {
            ResetState();
        }

        public static void OnPanelHidden()
        {
            if (!_open)
            {
                return;
            }
            _focusRequested = false;
            _blurRequested = true;
            _suppressFocus = true;
            _focused = false;
        }

        public static void PreDrawInput(AppState st, float scale)
        {
            if (!_open)
            {
                return;
            }
            Event current = Event.current;
            if (current == null || current.type != EventType.MouseDown)
            {
                return;
            }
            Vector2 point = ScreenLogicalMouse(scale);
            if (current.button == 0 && FieldScreenRect(st, scale).Contains(point))
            {
                _suppressFocus = false;
                _focusRequested = true;
                _blurRequested = false;
                _focused = true;
            }
            else
            {
                _suppressFocus = true;
                _focusRequested = false;
                _blurRequested = true;
                _focused = false;
            }
        }

        public static bool ContainsScreenPoint(AppState st, Vector2 point, float scale)
        {
            if (!_open)
            {
                return false;
            }
            return GetWindowRect(st, scale).Contains(point);
        }

        public static Rect GetWindowRect(AppState st, float scale)
        {
            float screenWidth = Screen.width / Mathf.Max(0.01f, scale);
            float screenHeight = Screen.height / Mathf.Max(0.01f, scale);
            float width = Mathf.Min(WindowWidth, Mathf.Max(140f, screenWidth - 16f));
            float height = WindowHeight;
            float x = Mathf.Clamp(st.X + (st.W - width) * 0.5f, 8f,
                Mathf.Max(8f, screenWidth - width - 8f));
            float y = st.Y + st.H + 8f;
            if (y + height > screenHeight - 8f)
            {
                float above = st.Y - height - 8f;
                if (above >= 8f)
                {
                    y = above;
                }
                else
                {
                    y = Mathf.Clamp(st.Y + st.H - height - 8f, 8f,
                        Mathf.Max(8f, screenHeight - height - 8f));
                }
            }
            if (y < 8f)
            {
                y = 8f;
            }
            return new Rect(x, y, width, height);
        }

        public static void Draw(AppState st, float scale)
        {
            if (!_open)
            {
                return;
            }
            Rect window = GetWindowRect(st, scale);
            float width = window.width;
            Rect titleRect = new Rect(Padding, 8f, width - Padding * 2f - 28f, 18f);
            Rect closeRect = new Rect(width - 30f, 4f, 20f, 20f);
            Rect fieldRect = new Rect(Padding, FieldTop, width - Padding * 2f, FieldHeight);
            Rect saveRect = new Rect(width - Padding - ButtonWidth, ButtonTop, ButtonWidth, ButtonHeight);
            Rect cancelRect = new Rect(saveRect.x - 8f - ButtonWidth, ButtonTop, ButtonWidth, ButtonHeight);

            GUI.BeginGroup(window);
            bool closed = false;
            try
            {
                GUI.Box(new Rect(0f, 0f, width, window.height), GUIContent.none, UiKit.Panel);
                GUI.Label(titleRect, Locale.T("重命名", "Rename"), UiKit.PopupTitle);

                if (GUI.Button(closeRect, "×", UiKit.Close))
                {
                    CommitAndClose();
                    closed = true;
                }

                if (!closed)
                {
                    if (_blurRequested)
                    {
                        _blurRequested = false;
                        GUI.FocusControl("");
                    }
                    GUI.SetNextControlName(ControlName);
                    string next = GUI.TextField(fieldRect, _draft, 4096, UiKit.TextField);
                    if (_focusRequested)
                    {
                        _focusRequested = false;
                        GUI.FocusControl(ControlName);
                    }
                    if (!string.Equals(next, _draft, StringComparison.Ordinal))
                    {
                        int oldCount = TextUtil.CountTextElements(_draft);
                        int newCount = TextUtil.CountTextElements(next);
                        if (oldCount < 30 || newCount <= oldCount)
                        {
                            _draft = TextUtil.TruncateTextElements(next, 30);
                        }
                    }
                    _focused = !_suppressFocus && string.Equals(
                        GUI.GetNameOfFocusedControl(), ControlName, StringComparison.Ordinal);

                    if (GUI.Button(saveRect, Locale.T("保存", "Save"), UiKit.TabOn))
                    {
                        CommitAndClose();
                        closed = true;
                    }
                    else if (GUI.Button(cancelRect, Locale.T("取消", "Cancel"), UiKit.Tab))
                    {
                        CancelAndClose();
                        closed = true;
                    }
                }
            }
            finally
            {
                GUI.EndGroup();
            }
        }

        private static void ResetState()
        {
            _open = false;
            _key = "";
            _draft = "";
            _focusRequested = false;
            _blurRequested = false;
            _suppressFocus = false;
            _focused = false;
        }

        private static Vector2 ScreenLogicalMouse(float scale)
        {
            Vector3 mouse = Input.mousePosition;
            return new Vector2(mouse.x / Mathf.Max(0.01f, scale),
                ((float)Screen.height - mouse.y) / Mathf.Max(0.01f, scale));
        }

        private static Rect FieldScreenRect(AppState st, float scale)
        {
            Rect window = GetWindowRect(st, scale);
            return new Rect(window.x + Padding, window.y + FieldTop,
                window.width - Padding * 2f, FieldHeight);
        }
    }
}

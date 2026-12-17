using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class UiKit
    {
        public static readonly Color BgTop = new Color(0.043f, 0.07f, 0.098f, 0.965f);
        public static readonly Color BgBottom = new Color(0.024f, 0.043f, 0.065f, 0.965f);
        public static readonly Color PanelTop = new Color(0.055f, 0.094f, 0.124f, 0.93f);
        public static readonly Color PanelBottom = new Color(0.039f, 0.07f, 0.094f, 0.93f);
        public static readonly Color EdgeColor = new Color(0.11f, 0.235f, 0.275f, 0.95f);
        public static readonly Color EdgeSoft = new Color(0.08f, 0.155f, 0.19f, 0.9f);
        public static readonly Color Accent = new Color(0.36f, 0.87f, 0.965f, 1f);
        public static readonly Color AccentDim = new Color(0.14f, 0.38f, 0.44f, 1f);
        public static readonly Color TextColor = new Color(0.86f, 0.945f, 0.975f, 1f);
        public static readonly Color Muted = new Color(0.5f, 0.65f, 0.71f, 1f);
        public static readonly Color Dim = new Color(0.32f, 0.44f, 0.5f, 1f);
        public static readonly Color Good = new Color(0.47f, 0.95f, 0.7f, 1f);
        public static readonly Color Bad = new Color(1f, 0.5f, 0.48f, 1f);
        public static readonly Color Warn = new Color(1f, 0.8f, 0.4f, 1f);

        public static GUIStyle Panel;
        public static GUIStyle Box;
        public static GUIStyle Tab;
        public static GUIStyle TabOn;
        public static GUIStyle Slot;
        public static GUIStyle SlotEmpty;
        public static GUIStyle Close;
        public static GUIStyle Hint;
        public static GUIStyle Count;
        public static GUIStyle CountShadow;
        public static GUIStyle IconFallback;
        public static GUIStyle Tooltip;
        public static GUIStyle Toast;
        public static GUIStyle ToastBad;
        public static GUIStyle PopupTitle;
        public static GUIStyle OptionText;
        public static GUIStyle OptionTextOn;
        public static GUIStyle RowSel;
        public static GUIStyle Chip;
        public static GUIStyle TextField;

        public static Texture2D WhiteTex { get; private set; }

        private static Texture2D _windowTex;
        private static Texture2D _panelTex;
        private static Texture2D _slotTex;
        private static Texture2D _slotEmptyTex;
        private static Texture2D _slotHoverTex;
        private static Texture2D _buttonTex;
        private static Texture2D _buttonHoverTex;
        private static Texture2D _buttonActiveTex;
        private static Texture2D _buttonOnTex;
        private static Texture2D _buttonOnHoverTex;
        private static Texture2D _chipTex;
        private static Texture2D _rowSelTex;
        private static Texture2D _tooltipTex;
        private static Texture2D _toastTex;
        private static Texture2D _toastBadTex;
        private static Texture2D _barTex;
        private static Texture2D _thumbTex;
        private static Texture2D _thumbHoverTex;
        private static Texture2D _fieldTex;
        private static Texture2D _fieldFocusTex;

        private static bool _built;
        private static bool _builtZh;

        public static void Ensure()
        {
            if (_built && _builtZh == Locale.IsZh)
            {
                if (Fonts.UiFont != null && GUI.skin.font != Fonts.UiFont)
                {
                    GUI.skin.font = Fonts.UiFont;
                }
                return;
            }
            _built = true;
            _builtZh = Locale.IsZh;
            Fonts.Ensure(Locale.IsZh);
            if (Fonts.UiFont != null)
            {
                GUI.skin.font = Fonts.UiFont;
            }
            Build();
        }

        private static void Build()
        {
            BuildTextures();
            BuildStyles();
            ApplyScrollbarSkin();
        }

        private static void BuildTextures()
        {
            if (_windowTex == null)
            {
                _windowTex = Chamfer(96, 16, BgTop, BgBottom, EdgeColor, 1f);
                _panelTex = Chamfer(64, 10, PanelTop, PanelBottom, EdgeSoft, 1f);
                _slotTex = Chamfer(58, 8,
                    new Color(0.07f, 0.128f, 0.16f, 1f),
                    new Color(0.04f, 0.08f, 0.104f, 1f), EdgeSoft, 1f);
                _slotHoverTex = Chamfer(58, 8,
                    new Color(0.11f, 0.22f, 0.26f, 1f),
                    new Color(0.055f, 0.12f, 0.15f, 1f), Accent, 1.6f);
                _slotEmptyTex = Chamfer(58, 8,
                    new Color(0.03f, 0.055f, 0.072f, 0.92f),
                    new Color(0.02f, 0.04f, 0.055f, 0.92f),
                    new Color(0.055f, 0.1f, 0.12f, 0.75f), 1f);
                _buttonTex = Chamfer(48, 8,
                    new Color(0.075f, 0.145f, 0.18f, 1f),
                    new Color(0.05f, 0.1f, 0.125f, 1f), EdgeColor, 1f);
                _buttonHoverTex = Chamfer(48, 8,
                    new Color(0.115f, 0.24f, 0.29f, 1f),
                    new Color(0.075f, 0.17f, 0.205f, 1f), Accent, 1.4f);
                _buttonActiveTex = Chamfer(48, 8,
                    new Color(0.135f, 0.28f, 0.33f, 1f),
                    new Color(0.09f, 0.2f, 0.24f, 1f), Accent, 1.4f);
                _buttonOnTex = Chamfer(48, 8,
                    new Color(0.095f, 0.31f, 0.37f, 1f),
                    new Color(0.07f, 0.23f, 0.28f, 1f), Accent, 1.6f);
                _buttonOnHoverTex = Chamfer(48, 8,
                    new Color(0.12f, 0.37f, 0.43f, 1f),
                    new Color(0.085f, 0.27f, 0.32f, 1f), Accent, 1.8f);
                _chipTex = Chamfer(32, 6,
                    new Color(0.06f, 0.12f, 0.15f, 1f),
                    new Color(0.042f, 0.085f, 0.108f, 1f), EdgeSoft, 1f);
                _rowSelTex = Chamfer(40, 6,
                    new Color(0.075f, 0.24f, 0.29f, 0.85f),
                    new Color(0.06f, 0.2f, 0.245f, 0.85f), Accent, 1.4f);
                _tooltipTex = Chamfer(64, 8,
                    new Color(0.045f, 0.08f, 0.1f, 0.99f),
                    new Color(0.035f, 0.062f, 0.08f, 0.99f),
                    new Color(0.24f, 0.5f, 0.58f, 1f), 1f);
                _toastTex = Chamfer(40, 6,
                    new Color(0.035f, 0.075f, 0.095f, 0.97f),
                    new Color(0.028f, 0.06f, 0.076f, 0.97f), Accent, 1f);
                _toastBadTex = Chamfer(40, 6,
                    new Color(0.11f, 0.045f, 0.045f, 0.97f),
                    new Color(0.085f, 0.035f, 0.035f, 0.97f), Bad, 1f);
                _barTex = Solid(new Color(0.03f, 0.06f, 0.08f, 0.65f));
                _thumbTex = Chamfer(16, 4,
                    new Color(0.18f, 0.42f, 0.48f, 0.95f),
                    new Color(0.12f, 0.3f, 0.35f, 0.95f),
                    new Color(0.3f, 0.65f, 0.72f, 1f), 1f);
                _thumbHoverTex = Chamfer(16, 4,
                    new Color(0.25f, 0.56f, 0.62f, 1f),
                    new Color(0.17f, 0.4f, 0.45f, 1f), Accent, 1.2f);
                _fieldTex = Chamfer(48, 8,
                    new Color(0.025f, 0.05f, 0.068f, 1f),
                    new Color(0.02f, 0.04f, 0.055f, 1f),
                    new Color(0.1f, 0.22f, 0.26f, 1f), 1f);
                _fieldFocusTex = Chamfer(48, 8,
                    new Color(0.03f, 0.062f, 0.082f, 1f),
                    new Color(0.022f, 0.046f, 0.062f, 1f), Accent, 1.4f);
            }
            WhiteTex = Solid(Color.white);
        }

        private static void BuildStyles()
        {
            Panel = new GUIStyle();
            Panel.normal.background = _windowTex;
            Panel.hover.background = _windowTex;
            Panel.active.background = _windowTex;
            Panel.border = new RectOffset(20, 20, 20, 20);
            Panel.padding = new RectOffset(0, 0, 0, 0);
            Panel.margin = new RectOffset(0, 0, 0, 0);

            Box = new GUIStyle(GUI.skin.box);
            Box.font = Fonts.UiFont;
            Box.normal.background = _panelTex;
            Box.border = new RectOffset(14, 14, 14, 14);
            Box.padding = new RectOffset(8, 8, 8, 8);
            Box.margin = new RectOffset(0, 0, 0, 0);

            Tab = MakeButtonStyle(_buttonTex, _buttonHoverTex, _buttonActiveTex,
                Muted, 11, TextAnchor.MiddleCenter);
            TabOn = MakeButtonStyle(_buttonOnTex, _buttonOnHoverTex, _buttonOnHoverTex,
                new Color(0.9f, 0.995f, 1f, 1f), 11, TextAnchor.MiddleCenter);
            TabOn.fontStyle = FontStyle.Bold;

            Slot = MakeButtonStyle(_slotTex, _slotHoverTex, _slotHoverTex,
                TextColor, 1, TextAnchor.MiddleCenter);
            Slot.padding = new RectOffset(0, 0, 0, 0);

            SlotEmpty = new GUIStyle();
            SlotEmpty.normal.background = _slotEmptyTex;
            SlotEmpty.hover.background = _slotEmptyTex;
            SlotEmpty.active.background = _slotEmptyTex;
            SlotEmpty.border = new RectOffset(10, 10, 10, 10);
            SlotEmpty.padding = new RectOffset(0, 0, 0, 0);
            SlotEmpty.margin = new RectOffset(0, 0, 0, 0);

            Close = MakeButtonStyle(_chipTex, _buttonHoverTex, _buttonActiveTex,
                Muted, 13, TextAnchor.MiddleCenter);
            Close.padding = new RectOffset(0, 2, 0, 2);

            Hint = MakeLabelStyle(Muted, 13, TextAnchor.MiddleLeft, true);
            Count = MakeLabelStyle(new Color(0.82f, 0.96f, 1f, 1f), 11, TextAnchor.LowerRight, false);
            Count.fontStyle = FontStyle.Bold;
            CountShadow = MakeLabelStyle(new Color(0f, 0f, 0f, 0.75f), 11, TextAnchor.LowerRight, false);
            CountShadow.fontStyle = FontStyle.Bold;
            IconFallback = MakeLabelStyle(Dim, 18, TextAnchor.MiddleCenter, false);
            IconFallback.fontStyle = FontStyle.Bold;

            Tooltip = MakeLabelStyle(TextColor, 12, TextAnchor.UpperLeft, true);
            Tooltip.normal.background = _tooltipTex;
            Tooltip.border = new RectOffset(10, 10, 10, 10);
            Tooltip.padding = new RectOffset(9, 9, 7, 7);

            Toast = MakeLabelStyle(TextColor, 12, TextAnchor.MiddleLeft, true);
            Toast.normal.background = _toastTex;
            Toast.border = new RectOffset(10, 10, 10, 10);
            Toast.padding = new RectOffset(11, 11, 7, 7);

            ToastBad = MakeLabelStyle(new Color(1f, 0.86f, 0.84f, 1f), 12, TextAnchor.MiddleLeft, true);
            ToastBad.normal.background = _toastBadTex;
            ToastBad.border = new RectOffset(10, 10, 10, 10);
            ToastBad.padding = new RectOffset(11, 11, 7, 7);

            PopupTitle = MakeLabelStyle(Accent, 12, TextAnchor.MiddleLeft, false);
            PopupTitle.fontStyle = FontStyle.Bold;
            OptionText = MakeLabelStyle(Muted, 11, TextAnchor.MiddleLeft, false);
            OptionTextOn = MakeLabelStyle(TextColor, 11, TextAnchor.MiddleLeft, false);

            RowSel = new GUIStyle();
            RowSel.normal.background = _rowSelTex;
            RowSel.hover.background = _rowSelTex;
            RowSel.active.background = _rowSelTex;
            RowSel.border = new RectOffset(8, 8, 8, 8);
            RowSel.padding = new RectOffset(0, 0, 0, 0);

            Chip = new GUIStyle();
            Chip.normal.background = _chipTex;
            Chip.hover.background = _buttonHoverTex;
            Chip.active.background = _buttonActiveTex;
            Chip.border = new RectOffset(8, 8, 8, 8);
            Chip.padding = new RectOffset(0, 0, 0, 0);

            TextField = new GUIStyle(GUI.skin.textField);
            TextField.font = Fonts.UiFont;
            TextField.fontSize = 12;
            TextField.alignment = TextAnchor.MiddleLeft;
            TextField.clipping = TextClipping.Clip;
            TextField.wordWrap = false;
            TextField.normal.background = _fieldTex;
            TextField.hover.background = _fieldTex;
            TextField.active.background = _fieldFocusTex;
            TextField.focused.background = _fieldFocusTex;
            TextField.normal.textColor = TextColor;
            TextField.hover.textColor = TextColor;
            TextField.active.textColor = Color.white;
            TextField.focused.textColor = Color.white;
            TextField.border = new RectOffset(10, 10, 10, 10);
            TextField.padding = new RectOffset(8, 8, 3, 3);
            TextField.margin = new RectOffset(0, 0, 0, 0);
        }

        private static void ApplyScrollbarSkin()
        {
            try
            {
                GUIStyle vertical = GUI.skin.verticalScrollbar;
                if (vertical != null)
                {
                    vertical.normal.background = _barTex;
                    vertical.hover.background = _barTex;
                    vertical.active.background = _barTex;
                    vertical.fixedWidth = 10f;
                    vertical.border = new RectOffset(0, 0, 0, 0);
                }
                GUIStyle thumb = GUI.skin.verticalScrollbarThumb;
                if (thumb != null)
                {
                    thumb.normal.background = _thumbTex;
                    thumb.hover.background = _thumbHoverTex;
                    thumb.active.background = _thumbHoverTex;
                    thumb.fixedWidth = 10f;
                    thumb.border = new RectOffset(4, 4, 4, 4);
                }
                BlankScrollButton(GUI.skin.verticalScrollbarUpButton);
                BlankScrollButton(GUI.skin.verticalScrollbarDownButton);
            }
            catch (System.Exception ex)
            {
                Log.Warn("滚动条样式设置失败（忽略）: " + ex.Message);
            }
        }

        private static void BlankScrollButton(GUIStyle style)
        {
            if (style == null)
            {
                return;
            }
            style.normal.background = null;
            style.hover.background = null;
            style.active.background = null;
            style.border = new RectOffset(0, 0, 0, 0);
        }

        private static GUIStyle MakeLabelStyle(Color color, int fontSize, TextAnchor alignment, bool wrap)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.font = Fonts.UiFont;
            style.fontSize = fontSize;
            style.alignment = alignment;
            style.wordWrap = wrap;
            style.clipping = TextClipping.Clip;
            style.normal.textColor = color;
            style.padding = new RectOffset(0, 0, 0, 0);
            style.margin = new RectOffset(0, 0, 0, 0);
            return style;
        }

        private static GUIStyle MakeButtonStyle(
            Texture2D normal,
            Texture2D hover,
            Texture2D active,
            Color textColor,
            int fontSize,
            TextAnchor alignment)
        {
            GUIStyle style = new GUIStyle(GUI.skin.button);
            style.font = Fonts.UiFont;
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Normal;
            style.alignment = alignment;
            style.wordWrap = false;
            style.richText = false;
            style.clipping = TextClipping.Clip;
            style.border = new RectOffset(10, 10, 10, 10);
            style.padding = new RectOffset(4, 4, 2, 2);
            style.normal.background = normal;
            style.hover.background = hover;
            style.active.background = active;
            style.focused.background = normal;
            style.normal.textColor = textColor;
            style.hover.textColor = Color.white;
            style.active.textColor = Color.white;
            style.focused.textColor = textColor;
            return style;
        }

        private static Texture2D Solid(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply(false, true);
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        private static Texture2D Chamfer(int size, int cut, Color top, Color bottom, Color edge, float edgeWidth)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.hideFlags = HideFlags.HideAndDontSave;
            Color32[] pixels = new Color32[size * size];
            float half = size * 0.5f;
            float safeCut = Mathf.Min(cut, half - 1f);
            float cutBase = 2f * half - safeCut;
            for (int y = 0; y < size; y++)
            {
                float t = (float)y / (size - 1f);
                Color fill = Color.Lerp(bottom, top, t);
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - half);
                    float dy = Mathf.Abs(y + 0.5f - half);
                    float box = Mathf.Max(dx, dy) - (half - 1f);
                    float diagonal = (dx + dy - cutBase) * 0.70710677f;
                    float distance = Mathf.Max(box, diagonal);
                    float alpha = Mathf.Clamp01(0.5f - distance);
                    Color color = (edgeWidth > 0f && distance > 0f - edgeWidth) ? edge : fill;
                    byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(color.a * alpha) * 255f);
                    pixels[y * size + x] = new Color32(
                        (byte)Mathf.RoundToInt(Mathf.Clamp01(color.r) * 255f),
                        (byte)Mathf.RoundToInt(Mathf.Clamp01(color.g) * 255f),
                        (byte)Mathf.RoundToInt(Mathf.Clamp01(color.b) * 255f),
                        a);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        public static void Divider(Rect rect)
        {
            Color previous = GUI.color;
            GUI.color = new Color(0.11f, 0.235f, 0.275f, 0.75f);
            GUI.DrawTexture(rect, WhiteTex);
            GUI.color = previous;
        }

        public static void DrawCorners(Rect rect, Color color, float length, float thickness)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, length, thickness), WhiteTex);
            GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, length), WhiteTex);
            GUI.DrawTexture(new Rect(rect.xMax - length, rect.y, length, thickness), WhiteTex);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, length), WhiteTex);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, length, thickness), WhiteTex);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - length, thickness, length), WhiteTex);
            GUI.DrawTexture(new Rect(rect.xMax - length, rect.yMax - thickness, length, thickness), WhiteTex);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.yMax - length, thickness, length), WhiteTex);
            GUI.color = previous;
        }

        public static void DrawItemIcon(Rect rect, int itemId)
        {
            Sprite sprite = ItemDb.Icon(itemId);
            if (sprite != null && DrawSprite(rect, sprite))
            {
                return;
            }
            Color previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.06f);
            GUI.DrawTexture(rect, WhiteTex);
            GUI.color = previous;
            GUI.Label(rect, "?", IconFallback);
        }

        public static void DrawStorageIcon(Rect rect, StorageInfo box)
        {
            if (box == null || rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            if (box.TopItems.Count == 1)
            {
                DrawItemIcon(rect, box.TopItems[0].ItemId);
                return;
            }
            if (box.TopItems.Count >= 2)
            {
                int count = Mathf.Min(4, box.TopItems.Count);
                if (count == 2)
                {
                    float half = rect.width * 0.5f;
                    DrawItemIcon(
                        new Rect(rect.x, rect.y + rect.height * 0.08f, half - 1f, rect.height * 0.84f),
                        box.TopItems[0].ItemId);
                    DrawItemIcon(
                        new Rect(rect.x + half + 1f, rect.y + rect.height * 0.08f, half - 1f, rect.height * 0.84f),
                        box.TopItems[1].ItemId);
                    return;
                }
                float width = rect.width * 0.5f;
                float height = rect.height * 0.5f;
                DrawItemIcon(new Rect(rect.x, rect.y, width - 1f, height - 1f), box.TopItems[0].ItemId);
                DrawItemIcon(new Rect(rect.x + width + 1f, rect.y, width - 1f, height - 1f), box.TopItems[1].ItemId);
                DrawItemIcon(new Rect(rect.x, rect.y + height + 1f, width - 1f, height - 1f), box.TopItems[2].ItemId);
                if (count >= 4)
                {
                    DrawItemIcon(
                        new Rect(rect.x + width + 1f, rect.y + height + 1f, width - 1f, height - 1f),
                        box.TopItems[3].ItemId);
                }
                return;
            }
            DrawItemIcon(rect, box.ProtoId);
        }

        public static bool DrawSprite(Rect rect, Sprite sprite)
        {
            if (sprite == null || rect.width <= 0.5f || rect.height <= 0.5f)
            {
                return false;
            }
            Texture2D texture;
            Rect textureRect;
            try
            {
                texture = sprite.texture;
                textureRect = sprite.textureRect;
            }
            catch
            {
                return false;
            }
            if (texture == null || texture.width <= 0 || texture.height <= 0)
            {
                return false;
            }
            if (textureRect.width <= 0.5f || textureRect.height <= 0.5f)
            {
                textureRect = new Rect(0f, 0f, texture.width, texture.height);
            }
            float aspect = textureRect.width / textureRect.height;
            Rect destination = rect;
            if (aspect > 1.02f)
            {
                destination.height = rect.width / aspect;
                destination.y = rect.y + (rect.height - destination.height) * 0.5f;
            }
            else if (aspect < 0.98f)
            {
                destination.width = rect.height * aspect;
                destination.x = rect.x + (rect.width - destination.width) * 0.5f;
            }
            Rect uv = new Rect(
                textureRect.x / texture.width,
                textureRect.y / texture.height,
                textureRect.width / texture.width,
                textureRect.height / texture.height);
            Color previous = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTextureWithTexCoords(destination, texture, uv, true);
            GUI.color = previous;
            return true;
        }

        public static void DrawCount(Rect cellRect, long count)
        {
            float scale = Mathf.Max(0.5f, cellRect.height / 60f);
            int fontSize = Mathf.Clamp(Mathf.RoundToInt(11f * scale), 7, 24);
            Count.fontSize = fontSize;
            CountShadow.fontSize = fontSize;
            string text = Locale.Compact(count);
            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.42f);
            GUI.DrawTexture(new Rect(
                cellRect.x + 3f * scale,
                cellRect.yMax - 15f * scale,
                cellRect.width - 6f * scale,
                13f * scale), WhiteTex);
            GUI.color = previous;
            Rect labelRect = new Rect(
                cellRect.x + 2f * scale,
                cellRect.yMax - 18f * scale,
                cellRect.width - 6f * scale,
                16f * scale);
            GUI.Label(new Rect(labelRect.x + Mathf.Max(1f, scale), labelRect.y + Mathf.Max(1f, scale),
                labelRect.width, labelRect.height), text, CountShadow);
            GUI.Label(labelRect, text, Count);
        }
    }
}

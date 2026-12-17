using QuickRemoteStorageBox.Game;
using UnityEngine;

namespace QuickRemoteStorageBox.UI
{
    public static class UiKit
    {
        public static readonly Color BgColor = new Color(0.043f, 0.07f, 0.098f, 0.965f);
        public static readonly Color EdgeColor = new Color(0.11f, 0.235f, 0.275f, 0.95f);
        public static readonly Color EdgeSoft = new Color(0.08f, 0.155f, 0.19f, 0.9f);
        public static readonly Color Accent = new Color(0.36f, 0.87f, 0.965f, 1f);
        public static readonly Color TextColor = new Color(0.86f, 0.945f, 0.975f, 1f);
        public static readonly Color Muted = new Color(0.5f, 0.65f, 0.71f, 1f);

        public static GUIStyle Panel;
        public static GUIStyle Tab;
        public static GUIStyle TabOn;
        public static GUIStyle Slot;
        public static GUIStyle SlotEmpty;
        public static GUIStyle Close;
        public static GUIStyle Hint;
        public static GUIStyle Count;
        public static GUIStyle CountShadow;
        public static GUIStyle IconFallback;

        public static Texture2D WhiteTex { get; private set; }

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
            WhiteTex = MakeBoxTexture(Color.white, Color.white);

            Panel = new GUIStyle();
            Panel.normal.background = MakeBoxTexture(BgColor, EdgeColor);
            Panel.border = new RectOffset(1, 1, 1, 1);
            Panel.padding = new RectOffset(0, 0, 0, 0);

            Tab = MakeButtonStyle(
                new Color(0.06f, 0.12f, 0.15f, 1f),
                new Color(0.08f, 0.2f, 0.24f, 1f),
                new Color(0.085f, 0.22f, 0.27f, 1f),
                EdgeSoft,
                Accent,
                Muted,
                11,
                TextAnchor.MiddleCenter);
            Tab.hover.textColor = TextColor;
            Tab.active.textColor = TextColor;

            TabOn = MakeButtonStyle(
                new Color(0.095f, 0.31f, 0.37f, 1f),
                new Color(0.12f, 0.37f, 0.43f, 1f),
                new Color(0.085f, 0.28f, 0.34f, 1f),
                Accent,
                Accent,
                new Color(0.93f, 0.995f, 1f, 1f),
                11,
                TextAnchor.MiddleCenter);

            Slot = MakeButtonStyle(
                new Color(0.07f, 0.128f, 0.16f, 1f),
                new Color(0.11f, 0.22f, 0.26f, 1f),
                new Color(0.06f, 0.12f, 0.15f, 1f),
                EdgeSoft,
                Accent,
                TextColor,
                1,
                TextAnchor.MiddleCenter);
            Slot.padding = new RectOffset(0, 0, 0, 0);

            SlotEmpty = new GUIStyle();
            SlotEmpty.normal.background = MakeBoxTexture(
                new Color(0.03f, 0.055f, 0.072f, 0.92f),
                new Color(0.055f, 0.1f, 0.12f, 0.75f));
            SlotEmpty.border = new RectOffset(1, 1, 1, 1);
            SlotEmpty.padding = new RectOffset(0, 0, 0, 0);

            Close = MakeButtonStyle(
                new Color(0.06f, 0.12f, 0.15f, 1f),
                new Color(0.11f, 0.24f, 0.29f, 1f),
                new Color(0.08f, 0.2f, 0.24f, 1f),
                EdgeSoft,
                Accent,
                TextColor,
                13,
                TextAnchor.MiddleCenter);
            Close.padding = new RectOffset(0, 0, 0, 0);

            Hint = MakeLabelStyle(Muted, 13, TextAnchor.MiddleLeft, true);
            Count = MakeLabelStyle(TextColor, 11, TextAnchor.LowerRight, false);
            CountShadow = MakeLabelStyle(new Color(0f, 0f, 0f, 0.75f), 11, TextAnchor.LowerRight, false);
            IconFallback = MakeLabelStyle(Muted, 18, TextAnchor.MiddleCenter, false);
        }

        private static GUIStyle MakeLabelStyle(Color color, int fontSize, TextAnchor alignment, bool wrap)
        {
            GUIStyle style = new GUIStyle();
            style.font = Fonts.UiFont;
            style.fontSize = fontSize;
            style.alignment = alignment;
            style.wordWrap = wrap;
            style.clipping = TextClipping.Clip;
            style.normal.textColor = color;
            return style;
        }

        private static GUIStyle MakeButtonStyle(
            Color normalFill,
            Color hoverFill,
            Color activeFill,
            Color border,
            Color hoverBorder,
            Color textColor,
            int fontSize,
            TextAnchor alignment)
        {
            GUIStyle style = new GUIStyle();
            style.font = Fonts.UiFont;
            style.fontSize = fontSize;
            style.alignment = alignment;
            style.wordWrap = false;
            style.richText = false;
            style.clipping = TextClipping.Clip;
            style.border = new RectOffset(1, 1, 1, 1);
            style.padding = new RectOffset(4, 4, 2, 2);
            style.normal.background = MakeBoxTexture(normalFill, border);
            style.hover.background = MakeBoxTexture(hoverFill, hoverBorder);
            style.active.background = MakeBoxTexture(activeFill, hoverBorder);
            style.focused.background = style.normal.background;
            style.normal.textColor = textColor;
            style.hover.textColor = textColor;
            style.active.textColor = textColor;
            style.focused.textColor = textColor;
            return style;
        }

        private static Texture2D MakeBoxTexture(Color fill, Color border)
        {
            const int size = 4;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.hideFlags = HideFlags.HideAndDontSave;
            Color32[] pixels = new Color32[size * size];
            Color32 border32 = border;
            Color32 fill32 = fill;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = (x == 0 || y == 0 || x == size - 1 || y == size - 1)
                        ? border32
                        : fill32;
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

using System;
using UnityEngine;
using UnityEngine.UI;

namespace QuickRemoteStorageBox.UI
{
    public static class UiBlocker
    {
        private static GameObject _root;
        private static bool _failed;
        private static bool _active;

        public static void Ensure()
        {
            if (_root != null || _failed)
            {
                return;
            }
            try
            {
                _root = new GameObject("QuickRemoteStorageBox.InputBlocker");
                UnityEngine.Object.DontDestroyOnLoad(_root);
                _root.hideFlags = HideFlags.HideAndDontSave;
                Canvas canvas = _root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 32000;
                _root.AddComponent<GraphicRaycaster>();
                GameObject mask = new GameObject("Mask");
                mask.hideFlags = HideFlags.HideAndDontSave;
                mask.transform.SetParent(_root.transform, false);
                Image image = mask.AddComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0f);
                image.raycastTarget = true;
                RectTransform rect = image.rectTransform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);
                _root.SetActive(false);
            }
            catch (Exception ex)
            {
                _failed = true;
                Log.Warn("创建输入遮罩失败: " + ex.Message);
                if (_root != null)
                {
                    UnityEngine.Object.Destroy(_root);
                    _root = null;
                }
            }
        }

        public static void SetBlocking(bool on)
        {
            Ensure();
            if (_root != null && _active != on)
            {
                _active = on;
                _root.SetActive(on);
            }
        }

        public static void Dispose()
        {
            if (_root != null)
            {
                UnityEngine.Object.Destroy(_root);
                _root = null;
            }
            _active = false;
        }
    }
}

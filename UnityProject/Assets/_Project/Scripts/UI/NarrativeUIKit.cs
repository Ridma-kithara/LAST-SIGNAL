using System;
using LastSignal.Menu;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// Small runtime UI factory shared by the narrative systems. It matches the
    /// Phase 6 HUD palette (phosphor cyan on deep sea green) and scales from
    /// 1080p to 4K through a reference-resolution canvas plus the player's UI
    /// scale setting.
    /// </summary>
    public static class NarrativeUIKit
    {
        public static readonly Color Panel = new Color(0.035f, 0.075f, 0.085f, 0.94f);
        public static readonly Color PanelLight = new Color(0.06f, 0.12f, 0.13f, 0.96f);
        public static readonly Color Paper = new Color(0.86f, 0.93f, 0.92f, 1f);
        public static readonly Color Muted = new Color(0.56f, 0.68f, 0.69f, 1f);
        public static readonly Color Accent = new Color(0.36f, 0.82f, 0.95f, 1f);
        public static readonly Color Warning = new Color(0.95f, 0.66f, 0.32f, 1f);
        public static readonly Color Danger = new Color(0.92f, 0.38f, 0.34f, 1f);
        public static readonly Color Good = new Color(0.52f, 0.86f, 0.62f, 1f);

        private static Font cachedFont;

        public static Font Font
        {
            get
            {
                if (cachedFont != null) return cachedFont;
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (cachedFont == null)
                    cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (cachedFont == null)
                    cachedFont = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);
                return cachedFont;
            }
        }

        public static Canvas CreateCanvas(Transform parent, string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.scaleFactor *= Mathf.Clamp(SettingsService.UiScale, 0.75f, 1.5f);
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("SYSTEM_EventSystem", typeof(EventSystem),
                typeof(StandaloneInputModule));
            UnityEngine.Object.DontDestroyOnLoad(go);
        }

        public static RectTransform CreateRect(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            RectTransform rect = CreateRect(parent, name, anchorMin, anchorMax,
                position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = true;
            return rect;
        }

        public static Image CreateImage(Transform parent, string name, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            RectTransform rect = CreateRect(parent, name, anchorMin, anchorMax,
                position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static Text CreateText(Transform parent, string name, string value,
            int size, TextAnchor alignment, Color color)
        {
            RectTransform rect = CreateRect(parent, name, Vector2.zero, Vector2.zero,
                Vector2.zero, new Vector2(400f, 30f));
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Font;
            text.fontSize = size;
            text.text = value ?? "";
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label,
            int size, Vector2 position, Vector2 dimensions, Action onClick)
        {
            RectTransform rect = CreateRect(parent, name, new Vector2(0f, 1f),
                new Vector2(0f, 1f), position, dimensions);
            rect.pivot = new Vector2(0.5f, 1f);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(0.10f, 0.18f, 0.20f, 0.96f);
            image.raycastTarget = true;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.72f, 0.92f, 0.96f, 1f);
            colors.pressedColor = new Color(0.45f, 0.74f, 0.82f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.38f, 0.44f, 0.46f, 0.55f);
            button.colors = colors;
            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;

            Text text = CreateText(rect, "Label", label, size, TextAnchor.MiddleLeft,
                Paper);
            RectTransform textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18f, 4f);
            textRect.offsetMax = new Vector2(-12f, -4f);
            text.verticalOverflow = VerticalWrapMode.Truncate;

            button.onClick.AddListener(() =>
            {
                LastSignal.Core.AudioCue.Ui("Click");
                onClick?.Invoke();
            });
            return button;
        }

        public static void Stretch(RectTransform rect, float inset = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        public static void AddRule(Transform parent, Color color, float y,
            float inset = 0f)
        {
            Image rule = CreateImage(parent, "Rule", color, new Vector2(0f, 1f),
                new Vector2(1f, 1f), new Vector2(0f, y), new Vector2(-inset * 2f, 1f));
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);
        }

        /// <summary>High-contrast caption colours for the accessibility preset.</summary>
        public static Color CaptionColor
        {
            get
            {
                return SettingsService.HighContrast
                    ? Color.white
                    : new Color(0.94f, 0.97f, 0.96f, 1f);
            }
        }

        public static int SubtitleSize(int baseSize)
        {
            return Mathf.RoundToInt(baseSize *
                Mathf.Clamp(SettingsService.SubtitleScale, 0.8f, 1.8f));
        }
    }
}

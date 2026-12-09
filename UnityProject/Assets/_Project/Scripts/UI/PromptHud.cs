using System;
using LastSignal.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Screen-space HUD for the Phase 4 island: interaction prompt, toast
    /// feedback, carrying state and a crosshair that brightens when something
    /// is targetable. Builds its own uGUI hierarchy on Awake so the scene stays
    /// minimal and the HUD is identical in editor, build and tests.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PromptHud : MonoBehaviour, IInteractionHud
    {
        [SerializeField] private Color promptBackground = new Color(0.04f, 0.05f, 0.045f, 0.74f);
        [SerializeField] private Color accent = new Color(0.93f, 0.72f, 0.36f, 1f);
        [SerializeField] private Color idleCrosshair = new Color(1f, 1f, 1f, 0.30f);

        private Text promptLabel;
        private Text stateLabel;
        private Text toastLabel;
        private Text controlsLabel;
        private Image promptPanel;
        private Image crosshair;
        private CanvasGroup toastGroup;
        private float toastUntil;
        private float toastFade = 0.35f;
        private bool built;

        public string PromptText => promptLabel != null ? promptLabel.text : string.Empty;
        public string ToastText => toastLabel != null ? toastLabel.text : string.Empty;
        public string StateText => stateLabel != null ? stateLabel.text : string.Empty;
        public bool PromptVisible => promptPanel != null && promptPanel.gameObject.activeSelf;

        private void Awake() => BuildIfMissing();

        private void Update()
        {
            if (toastGroup == null) return;
            float remaining = toastUntil - Time.unscaledTime;
            float alpha = remaining <= 0f
                ? 0f
                : (remaining < toastFade ? remaining / toastFade : 1f);
            toastGroup.alpha = Mathf.MoveTowards(toastGroup.alpha, alpha,
                Time.unscaledDeltaTime * 3.5f);
            if (crosshair != null && crosshair.gameObject.activeSelf)
            {
                float pulse = 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 5f);
                crosshair.rectTransform.localScale = Vector3.one * pulse;
            }
        }

        /// <summary>Shows or clears the interaction prompt.</summary>
        public void SetPrompt(InteractionPrompt prompt)
        {
            SetPrompt(prompt.Text, prompt.IsValid);
        }

        /// <summary>Interface form used by gameplay without a UI reference.</summary>
        public void SetPrompt(string text, bool visible)
        {
            BuildIfMissing();
            bool show = visible && !string.IsNullOrEmpty(text);
            if (promptPanel != null) promptPanel.gameObject.SetActive(show);
            if (promptLabel != null)
                promptLabel.text = show ? text : string.Empty;
            SetTargetAvailable(show);
        }

        /// <summary>Highlights the crosshair when a target is within reach.</summary>
        public void SetTargetAvailable(bool available)
        {
            if (crosshair == null) return;
            crosshair.color = available ? accent : idleCrosshair;
            crosshair.rectTransform.sizeDelta = available
                ? new Vector2(10f, 10f)
                : new Vector2(6f, 6f);
        }

        /// <summary>Displays a temporary message in the top-centre toast.</summary>
        public void ShowToast(string message, float seconds = 2.2f)
        {
            BuildIfMissing();
            if (toastLabel == null) return;
            toastLabel.text = message ?? string.Empty;
            toastUntil = Time.unscaledTime + Mathf.Max(seconds, 0.4f);
            if (toastGroup != null) toastGroup.alpha = 1f;
        }

        /// <summary>Updates the persistent status line (e.g. carrying state).</summary>
        public void SetState(string message)
        {
            BuildIfMissing();
            if (stateLabel != null) stateLabel.text = message ?? string.Empty;
        }

        /// <summary>Builds the HUD hierarchy if it is not present yet.</summary>
        public void BuildIfMissing()
        {
            if (built) return;
            built = true;

            Font font = LoadFont();
            var canvasObject = new GameObject("HUD_Canvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            crosshair = CreateImage(canvasObject.transform, "Crosshair", idleCrosshair,
                new Vector2(6f, 6f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f));

            promptPanel = CreateImage(canvasObject.transform, "PromptPanel", promptBackground,
                new Vector2(560f, 66f), new Vector2(0.5f, 0f), new Vector2(0f, 132f));
            promptLabel = CreateText(promptPanel.transform, "PromptLabel", font, 26,
                TextAnchor.MiddleCenter, Color.white);
            Stretch(promptLabel.rectTransform, 18f, 8f);

            var toastPanel = CreateImage(canvasObject.transform, "ToastPanel",
                new Color(0.05f, 0.055f, 0.05f, 0.68f), new Vector2(880f, 58f),
                new Vector2(0.5f, 1f), new Vector2(0f, -104f));
            toastGroup = toastPanel.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;
            toastLabel = CreateText(toastPanel.transform, "ToastLabel", font, 24,
                TextAnchor.MiddleCenter, accent);
            Stretch(toastLabel.rectTransform, 20f, 8f);

            stateLabel = CreateText(canvasObject.transform, "StateLabel", font, 21,
                TextAnchor.LowerLeft, new Color(0.92f, 0.91f, 0.86f, 0.92f));
            var stateRect = stateLabel.rectTransform;
            stateRect.anchorMin = new Vector2(0f, 0f);
            stateRect.anchorMax = new Vector2(0f, 0f);
            stateRect.pivot = new Vector2(0f, 0f);
            stateRect.anchoredPosition = new Vector2(42f, 54f);
            stateRect.sizeDelta = new Vector2(760f, 34f);

            controlsLabel = CreateText(canvasObject.transform, "ControlsLabel", font, 19,
                TextAnchor.LowerLeft, new Color(0.85f, 0.85f, 0.8f, 0.72f));
            var controlsRect = controlsLabel.rectTransform;
            controlsRect.anchorMin = new Vector2(0f, 0f);
            controlsRect.anchorMax = new Vector2(0f, 0f);
            controlsRect.pivot = new Vector2(0f, 0f);
            controlsRect.anchoredPosition = new Vector2(42f, 24f);
            controlsRect.sizeDelta = new Vector2(1000f, 28f);
            controlsLabel.text =
                "WASD move    Shift sprint    Space jump    Mouse look    E interact    Q cycle target";

            promptPanel.gameObject.SetActive(false);
        }

        private static Font LoadFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null)
                font = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);
            return font;
        }

        private static Image CreateImage(Transform parent, string name, Color color,
            Vector2 size, Vector2 anchor, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            var rect = image.rectTransform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return image;
        }

        private static Text CreateText(Transform parent, string name, Font font, int size,
            TextAnchor alignment, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Stretch(RectTransform rect, float horizontal, float vertical)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(horizontal, vertical);
            rect.offsetMax = new Vector2(-horizontal, -vertical);
        }
    }
}

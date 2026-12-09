using System;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// Short canon-safe context sequence shown between "New Game" and the
    /// island. Every line restates an approved premise fact from Story Bible
    /// v1.5 (§D.1, §H.1 M1); no later twist is revealed and no new event is
    /// invented. The in-engine C01 then carries the crash and island
    /// presentation before control is handed to the player.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IntroSequence : MonoBehaviour
    {
        private sealed class Card
        {
            public readonly string Title;
            public readonly string Body;
            public Card(string title, string body) { Title = title; Body = body; }
        }

        private static readonly Card[] Cards =
        {
            new Card("VESSA ISLAND",
                "A storm-battered tropical island, crossed by abandoned research\n" +
                "infrastructure and a cave system that carries sound through rock."),
            new Card("ROWAN HALE",
                "A rescue-beacon technician. The Northway Maritime Survey contract\n" +
                "passed within forty kilometres of the island. She told herself it was a job."),
            new Card("THE FIRST NIGHT",
                "The aircraft went down in a squall off the south-west coast. Rowan wakes\n" +
                "in a flooding cockpit with broken ribs and a lacerated forearm. Maren is still with her."),
            new Card("SURVIVE",
                "Escape the cockpit. Reach the beach. Treat the wound.\n" +
                "Find shelter before dark."),
        };

        [SerializeField] private float secondsPerCard = 6.5f;
        [SerializeField] private float fadeSeconds = 0.45f;

        private Action onComplete;
        private CanvasGroup group;
        private Text titleLabel;
        private Text bodyLabel;
        private Text progressLabel;
        private Image cardBackground;
        private int index;
        private float cardStarted;
        private bool playing;
        private bool finished;

        public bool IsPlaying => playing;
        public int CardIndex => index;
        public static int CardCount => Cards.Length;

        /// <summary>Builds the overlay (once) and starts the sequence.</summary>
        public void Play(Action completed)
        {
            onComplete = completed;
            BuildIfMissing();
            index = 0;
            finished = false;
            playing = true;
            group.alpha = 0f;
            gameObject.SetActive(true);
            ShowCard(0);
        }

        /// <summary>Ends the sequence immediately and runs the callback once.</summary>
        public void Skip()
        {
            if (!playing || finished) return;
            Finish();
        }

        private void Update()
        {
            if (!playing || finished) return;

            float elapsed = Time.unscaledTime - cardStarted;
            float alpha = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeSeconds));
            group.alpha = alpha;

            bool advance = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) ||
                           Input.GetKeyDown(KeyCode.Return) || elapsed >= secondsPerCard;
            if (Input.GetKeyDown(KeyCode.Escape)) { Skip(); return; }
            if (advance)
            {
                if (index + 1 >= Cards.Length) Finish();
                else ShowCard(index + 1);
            }
        }

        private void ShowCard(int cardIndex)
        {
            index = cardIndex;
            Card card = Cards[cardIndex];
            if (titleLabel != null) titleLabel.text = card.Title;
            if (bodyLabel != null) bodyLabel.text = card.Body;
            if (progressLabel != null)
                progressLabel.text = (cardIndex + 1) + " / " + Cards.Length +
                                     "     ·     CLICK OR SPACE — CONTINUE     ·     ESC — SKIP";
            cardStarted = Time.unscaledTime;

            // Quick title lift so each card reads as a beat, not a static page.
            if (titleLabel != null)
            {
                var rect = titleLabel.rectTransform;
                rect.anchoredPosition = new Vector2(0f, -6f);
            }
        }

        private void Finish()
        {
            finished = true;
            playing = false;
            if (group != null) group.alpha = 0f;
            gameObject.SetActive(false);
            var callback = onComplete;
            onComplete = null;
            callback?.Invoke();
        }

        private void BuildIfMissing()
        {
            if (group != null) return;

            Font font = LoadFont();
            var canvasObject = new GameObject("INTRO_Canvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            group = canvasObject.GetComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;

            var backdrop = CreateImage(canvasObject.transform, "INTRO_Backdrop",
                new Color(0.015f, 0.022f, 0.026f, 0.97f));
            Stretch(backdrop.rectTransform);

            // Cinematic letterbox bars.
            CreateBar(canvasObject.transform, "INTRO_BarTop", true);
            CreateBar(canvasObject.transform, "INTRO_BarBottom", false);

            cardBackground = CreateImage(canvasObject.transform, "INTRO_Card",
                new Color(0.035f, 0.055f, 0.065f, 0.92f),
                new Vector2(1040f, 380f), new Vector2(0.5f, 0.5f), Vector2.zero);

            titleLabel = CreateText(cardBackground.transform, "INTRO_Title", font, 44,
                TextAnchor.MiddleCenter, new Color(0.86f, 0.95f, 0.99f));
            var titleRect = titleLabel.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -54f);
            titleRect.sizeDelta = new Vector2(-60f, 64f);

            bodyLabel = CreateText(cardBackground.transform, "INTRO_Body", font, 26,
                TextAnchor.MiddleCenter, new Color(0.82f, 0.86f, 0.86f, 0.95f));
            var bodyRect = bodyLabel.rectTransform;
            bodyRect.anchorMin = new Vector2(0f, 0f);
            bodyRect.anchorMax = new Vector2(1f, 1f);
            bodyRect.offsetMin = new Vector2(48f, 86f);
            bodyRect.offsetMax = new Vector2(-48f, -96f);

            progressLabel = CreateText(canvasObject.transform, "INTRO_Progress", font, 17,
                TextAnchor.MiddleCenter, new Color(0.62f, 0.72f, 0.75f, 0.85f));
            var progressRect = progressLabel.rectTransform;
            progressRect.anchorMin = new Vector2(0.5f, 0f);
            progressRect.anchorMax = new Vector2(0.5f, 0f);
            progressRect.pivot = new Vector2(0.5f, 0f);
            progressRect.anchoredPosition = new Vector2(0f, 118f);
            progressRect.sizeDelta = new Vector2(1100f, 30f);

            Canvas.ForceUpdateCanvases();
        }

        private static Font LoadFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);
            return font;
        }

        private static Image CreateImage(Transform parent, string name, Color color,
            Vector2 size = default, Vector2 anchor = default, Vector2 position = default)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            var rect = image.rectTransform;
            rect.sizeDelta = size;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            return image;
        }

        private static void CreateBar(Transform parent, string name, bool top)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = Color.black;
            var rect = (RectTransform)go.transform;
            float y = top ? 1f : 0f;
            rect.anchorMin = new Vector2(0f, y);
            rect.anchorMax = new Vector2(1f, y);
            rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rect.sizeDelta = new Vector2(0f, 96f);
            rect.anchoredPosition = Vector2.zero;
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
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}

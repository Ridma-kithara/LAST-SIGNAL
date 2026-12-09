using System;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// D25 cinematic menu prologue. Runs after the three startup idents and
    /// before the player is handed the menu:
    ///
    ///   stage 0  emblem     a thin crimson rule draws under the studio marks
    ///   stage 1  title      LAST SIGNAL resolves in, with its tagline
    ///   stage 2  menu       the card dissolves and the menu is live
    ///
    /// The sequence is a real, skippable timeline rather than a fade: it owns
    /// its own stage clock, exposes the stage for the built-player check, and
    /// honours reduced motion by shortening rather than removing the beat.
    /// All graphics are non-raycast so menu input is never blocked, and the
    /// whole overlay is destroyed when the sequence finishes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuTitleSequence : MonoBehaviour
    {
        public const int StageCount = 3;
        public const string TitleText = "LAST SIGNAL";
        public const string SubtitleText = "AN ISLAND THAT REMEMBERS";

        private const float EmblemSeconds = 1.5f;
        private const float TitleInSeconds = 1.1f;
        private const float TitleHoldSeconds = 1.9f;
        private const float MenuFadeSeconds = 1.2f;
        private const float SkipGrace = 0.8f;

        private CanvasGroup group;
        private Image scrim;
        private Image rule;
        private Text title;
        private Text subtitle;
        private Text eyebrow;
        private float elapsed;
        private bool playing;
        private bool complete;
        private int stage = -1;

        public int Stage => Mathf.Clamp(stage, 0, StageCount - 1);
        public bool IsPlaying => playing;
        public bool IsComplete => complete;
        public float Elapsed => elapsed;
        public float TotalDuration =>
            EmblemSeconds + TitleInSeconds + TitleHoldSeconds + MenuFadeSeconds;
        public string ResolvedTitle => title != null ? title.text : TitleText;
        public string ResolvedSubtitle => subtitle != null ? subtitle.text : SubtitleText;

        /// <summary>Builds the overlay under the menu canvas. Safe to call once.</summary>
        public void Build(Transform canvas, Font font, bool reducedMotion)
        {
            if (group != null) return;

            var root = new GameObject("MENU_TitleSequence", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.SetAsLastSibling();

            group = root.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = false;
            group.interactable = false;

            scrim = MakeImage(root.transform, "MENU_TitleScrim",
                new Color(0.008f, 0.022f, 0.030f, 0.72f));
            Stretch(scrim.rectTransform);

            eyebrow = MakeText(root.transform, "MENU_TitleEyebrow", font, 18,
                TextAnchor.MiddleCenter, new Color(0.55f, 0.76f, 0.82f, 0f));
            Place(eyebrow.rectTransform, new Vector2(0f, 74f), new Vector2(1200f, 34f));
            eyebrow.text = "R K   V A N T A G E   G A M E S   ·   N E X U S   F O R G E";

            rule = MakeImage(root.transform, "MENU_TitleRule",
                new Color(0.72f, 0.16f, 0.19f, 0f));
            var ruleRect = rule.rectTransform;
            ruleRect.anchorMin = new Vector2(0.5f, 0.5f);
            ruleRect.anchorMax = new Vector2(0.5f, 0.5f);
            ruleRect.pivot = new Vector2(0.5f, 0.5f);
            ruleRect.sizeDelta = new Vector2(0f, 3f);
            ruleRect.anchoredPosition = new Vector2(0f, 30f);

            title = MakeText(root.transform, "MENU_TitleCard", font, 96,
                TextAnchor.MiddleCenter, new Color(0.93f, 0.95f, 0.96f, 0f));
            Place(title.rectTransform, new Vector2(0f, -40f), new Vector2(1600f, 150f));
            title.text = Spaced(TitleText, 2);
            title.fontStyle = FontStyle.Bold;

            subtitle = MakeText(root.transform, "MENU_TitleTagline", font, 22,
                TextAnchor.MiddleCenter, new Color(0.60f, 0.70f, 0.73f, 0f));
            Place(subtitle.rectTransform, new Vector2(0f, -140f), new Vector2(1200f, 40f));
            subtitle.text = SubtitleText;

            if (reducedMotion)
            {
                elapsed = TotalDuration;
                Apply(1f);
                Finish();
            }
        }

        /// <summary>Starts the timeline. Idempotent; calling again resumes.</summary>
        public void Play()
        {
            if (complete) return;
            playing = true;
            elapsed = 0f;
        }

        /// <summary>Jumps to the end (used by Skip and by the built-player check).</summary>
        public void Skip()
        {
            if (complete) return;
            elapsed = TotalDuration;
            Apply(1f);
            Finish();
        }

        private void Update()
        {
            if (!playing || complete) return;
            elapsed += Time.unscaledDeltaTime;

            if (elapsed > SkipGrace && SkipRequested())
            {
                Skip();
                return;
            }

            if (elapsed >= TotalDuration)
            {
                Apply(1f);
                Finish();
                return;
            }
            Apply(0f);
        }

        private void Apply(float forced)
        {
            float emblemEnd = EmblemSeconds;
            float titleInEnd = EmblemSeconds + TitleInSeconds;
            float holdEnd = titleInEnd + TitleHoldSeconds;
            float total = holdEnd + MenuFadeSeconds;

            float emblem = forced > 0f ? 0f :
                Smooth(elapsed / Mathf.Max(0.01f, EmblemSeconds)) *
                (1f - Smooth((elapsed - emblemEnd + 0.45f) / 0.45f));
            float titleIn = forced > 0f ? 1f :
                Smooth((elapsed - emblemEnd) / Mathf.Max(0.01f, TitleInSeconds));
            float outFade = forced > 0f ? 1f :
                Smooth((elapsed - holdEnd) / Mathf.Max(0.01f, MenuFadeSeconds));
            float card = titleIn * (1f - outFade);
            float scrimAlpha = forced > 0f ? 0f : Mathf.Lerp(0.72f, 0f, outFade);
            float ruleWidth = forced > 0f ? 0f : Mathf.Lerp(0f, 520f, emblem);

            stage = elapsed < emblemEnd ? 0 : elapsed < holdEnd ? 1 : 2;

            if (scrim != null)
                scrim.color = new Color(0.008f, 0.022f, 0.030f, scrimAlpha);
            if (rule != null)
            {
                rule.color = new Color(0.72f, 0.16f, 0.19f, emblem * (1f - outFade));
                rule.rectTransform.sizeDelta = new Vector2(ruleWidth, 3f);
            }
            if (eyebrow != null)
                eyebrow.color = new Color(0.55f, 0.76f, 0.82f, emblem * 0.9f);
            if (title != null)
            {
                title.color = new Color(0.93f, 0.95f, 0.96f, card);
                float scale = Mathf.Lerp(0.965f, 1f, titleIn);
                title.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
            if (subtitle != null)
            {
                float sub = Smooth((elapsed - emblemEnd - 0.35f) /
                                   Mathf.Max(0.01f, TitleInSeconds)) * (1f - outFade);
                subtitle.color = new Color(0.60f, 0.70f, 0.73f, sub);
            }
            if (group != null)
                group.alpha = Mathf.Clamp01(1f - outFade * 0.98f);
            if (elapsed >= total && forced <= 0f) Finish();
        }

        private void Finish()
        {
            if (complete) return;
            complete = true;
            playing = false;
            stage = StageCount - 1;
            if (group != null) group.alpha = 0f;
            if (scrim != null) scrim.enabled = false;
            if (rule != null) rule.enabled = false;
            if (title != null) title.enabled = false;
            if (subtitle != null) subtitle.enabled = false;
            if (eyebrow != null) eyebrow.enabled = false;
        }

        private static bool SkipRequested()
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.JoystickButton0))
                return true;
            for (int i = 0; i < 3; i++)
                if (Input.GetMouseButtonDown(i)) return true;
            return false;
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        private static string Spaced(string value, int gap)
        {
            if (string.IsNullOrEmpty(value)) return "";
            var builder = new System.Text.StringBuilder(value.Length * (gap + 1));
            for (int i = 0; i < value.Length; i++)
            {
                builder.Append(value[i]);
                if (value[i] != ' ' && i < value.Length - 1)
                    builder.Append(' ', gap);
            }
            return builder.ToString();
        }

        private static Image MakeImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text MakeText(Transform parent, string name, Font font, int size,
            TextAnchor anchor, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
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

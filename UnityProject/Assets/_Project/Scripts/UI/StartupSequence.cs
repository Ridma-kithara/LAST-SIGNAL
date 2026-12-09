using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace LastSignal.Menu
{
    /// <summary>
    /// D24 boot ident sequence for LAST SIGNAL. Three real stages play in the
    /// approved order:
    ///   1. RK VANTAGE GAMES reveal (video, supplied 5.0 s master)
    ///   2. NEXUS FORGE reveal (video, supplied 5.0 s master)
    ///   3. LAST SIGNAL game-name reveal (video, supplied 3.2 s master)
    /// then the animated main menu fades in.
    ///
    /// Each stage uses the owner-supplied H.264 animation from
    /// <c>Logos/</c> (copied into Resources/Branding/Video). If a video cannot
    /// be prepared on a host the stage falls back to the static mark and the
    /// shared <see cref="LogoReveal"/> fade, so the boot path never depends on
    /// codec availability. Skip is accepted after a short grace period and
    /// advances one stage at a time; SkipIntros still jumps straight to menu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StartupSequence : MonoBehaviour
    {
        public event Action OnCompleted;

        public const int StageCount = 3;

        private static readonly string[] VideoResources =
        {
            "Branding/Video/RK_VANTAGE_LogoReveal",
            "Branding/Video/NEXUS_FORGE_LogoReveal",
            "Branding/Video/LAST_SIGNAL_LogoReveal"
        };

        private static readonly string[] MarkResources =
        {
            "Branding/Studio/STUDIO_RK_VANTAGE_Logo_dark_4K",
            "Branding/Team/TEAM_NEXUS_FORGE_Logo_dark_4K",
            "Branding/LAST_SIGNAL_Logo_Transparent"
        };

        private static readonly string[] StageNames =
        {
            "RK VANTAGE GAMES",
            "NEXUS FORGE",
            "LAST SIGNAL"
        };

        private const float DefaultFadeIn = 0.45f;
        private const float DefaultFadeOut = 0.35f;
        private const float ReducedFadeIn = 0.15f;
        private const float ReducedFadeOut = 0.15f;
        private const float MenuFadeSeconds = 0.8f;
        private const float SkipGrace = 0.6f;

        private CanvasGroup group;
        private Canvas identCanvas;
        private CanvasGroup identGroup;
        private RawImage videoImage;
        private Image identImage;
        private Text identCaption;
        private LogoReveal reveal;
        private AudioSource identAudioSource;
        private VideoPlayer videoPlayer;
        private RenderTexture videoTarget;
        private AudioClip[] stings = new AudioClip[StageCount];
        private Sprite[] marks = new Sprite[StageCount];
        public MainMenuController menu;
        private Coroutine run;
        private Coroutine fadeMenuCoroutine;
        private bool finished;
        private int identIndex;
        private float stageStartedAt;
        private bool skipRequested;

        public bool IsPlaying { get; private set; }

        /// <summary>Index of the ident currently on screen (0 = RK, 1 = NEXUS,
        /// 2 = LAST SIGNAL).</summary>
        public int IdentIndex => identIndex;

        public string CurrentStageName =>
            identIndex >= 0 && identIndex < StageNames.Length ? StageNames[identIndex] : "";

        /// <summary>True once the current ident resolves either its video or its
        /// static mark. The built-player check asserts this for all 3 stages.</summary>
        public bool MarkAvailable =>
            (videoPlayer != null && videoPlayer.isPrepared && videoPlayer.texture != null) ||
            (identImage != null && identImage.sprite != null);

        public bool VideoAvailable => videoPlayer != null && videoPlayer.isPrepared;

        private void SetMenuAlpha(float value)
        {
            var groupRef = menu != null ? menu.CanvasGroup : null;
            if (groupRef != null) groupRef.alpha = value;
        }

        private void Start()
        {
            StartSequence();
        }

        private void OnDestroy()
        {
            if (fadeMenuCoroutine != null) StopCoroutine(fadeMenuCoroutine);
            ReleaseVideo();
        }

        /// <summary>Public hook used by tests and by the boot scene to restart.</summary>
        public void Play()
        {
            StartSequence();
        }

        /// <summary>Skips the current ident and advances one stage.</summary>
        public void SkipCurrent()
        {
            if (!IsPlaying) return;
            skipRequested = true;
        }

        private void StartSequence()
        {
            if (finished) return;
            if (!isActiveAndEnabled) return;

            if (SettingsService.SkipIntros)
            {
                finished = true;
                IsPlaying = false;
                SetMenuAlpha(1f);
                OnCompleted?.Invoke();
                return;
            }

            if (menu == null) menu = GetComponent<MainMenuController>();
            if (menu == null || menu.CanvasGroup == null)
            {
                finished = true;
                IsPlaying = false;
                SetMenuAlpha(1f);
                OnCompleted?.Invoke();
                return;
            }

            group = menu.CanvasGroup;
            group.alpha = 0f;
            BuildStageCanvas();
            LoadStageMedia();

            finished = false;
            IsPlaying = true;
            identIndex = 0;
            run = StartCoroutine(RunStages());
        }

        private void BuildStageCanvas()
        {
            var identGo = new GameObject("STARTUP_Ident", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            identGo.transform.SetParent(transform, false);
            identCanvas = identGo.GetComponent<Canvas>();
            identCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            identCanvas.sortingOrder = 100;
            var scaler = identGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            identGroup = identGo.GetComponent<CanvasGroup>();
            identGroup.alpha = 1f;

            // Solid black backing keeps video letterboxing clean.
            var backGo = new GameObject("STARTUP_Back", typeof(RectTransform), typeof(Image));
            backGo.transform.SetParent(identGo.transform, false);
            var back = backGo.GetComponent<Image>();
            back.color = new Color(0.008f, 0.011f, 0.014f, 1f);
            back.raycastTarget = false;
            Stretch(back.rectTransform);

            var videoGo = new GameObject("STARTUP_Video", typeof(RectTransform), typeof(RawImage));
            videoGo.transform.SetParent(identGo.transform, false);
            videoImage = videoGo.GetComponent<RawImage>();
            videoImage.color = Color.white;
            videoImage.raycastTarget = false;
            Stretch(videoImage.rectTransform);

            var imageGo = new GameObject("STARTUP_Ident_Image", typeof(RectTransform), typeof(Image));
            imageGo.transform.SetParent(identGo.transform, false);
            identImage = imageGo.GetComponent<Image>();
            identImage.preserveAspect = true;
            identImage.raycastTarget = false;
            identImage.enabled = false;
            var rect = identImage.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1600f, 900f);

            Font captionFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var captionGo = new GameObject("STARTUP_Caption", typeof(RectTransform), typeof(Text));
            captionGo.transform.SetParent(identGo.transform, false);
            var caption = captionGo.GetComponent<Text>();
            caption.font = captionFont;
            caption.fontSize = 20;
            caption.alignment = TextAnchor.MiddleCenter;
            caption.color = new Color(0.62f, 0.70f, 0.76f, 0.7f);
            var captionRect = caption.rectTransform;
            captionRect.anchorMin = new Vector2(0.5f, 0f);
            captionRect.anchorMax = new Vector2(0.5f, 0f);
            captionRect.pivot = new Vector2(0.5f, 0f);
            captionRect.anchoredPosition = new Vector2(0f, 54f);
            captionRect.sizeDelta = new Vector2(1400f, 40f);
            identCaption = caption;

            identAudioSource = identGo.AddComponent<AudioSource>();
            identAudioSource.playOnAwake = false;
            identAudioSource.spatialBlend = 0f;
            identAudioSource.loop = false;

            reveal = identGo.AddComponent<LogoReveal>();
            videoPlayer = identGo.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.aspectRatio = VideoAspectRatio.FitVertically;
            videoTarget = RenderTexture.GetTemporary(1920, 1080, 0,
                RenderTextureFormat.ARGB32);
            videoTarget.name = "STARTUP_VideoTarget";
            videoPlayer.targetTexture = videoTarget;
            videoImage.texture = videoTarget;
            videoImage.enabled = false;
        }

        private void LoadStageMedia()
        {
            stings[0] = Resources.Load<AudioClip>("Boot/STING_RK_VANTAGE");
            stings[1] = Resources.Load<AudioClip>("Boot/STING_NEXUS_FORGE");
            stings[2] = Resources.Load<AudioClip>("Boot/STING_LAST_SIGNAL");
            for (int i = 0; i < StageCount; i++)
                marks[i] = LoadMark(MarkResources[i]);
        }

        private IEnumerator RunStages()
        {
            for (int stage = 0; stage < StageCount; stage++)
            {
                identIndex = stage;
                yield return RunStage(stage);
                if (finished || !IsPlaying) yield break;
            }

            finished = true;
            IsPlaying = false;
            run = null;
            ReleaseVideo();
            if (identCanvas != null)
            {
                Destroy(identCanvas.gameObject);
                identCanvas = null;
            }
            if (fadeMenuCoroutine != null) StopCoroutine(fadeMenuCoroutine);
            fadeMenuCoroutine = StartCoroutine(FadeMenuIn());
            OnCompleted?.Invoke();
        }

        private IEnumerator RunStage(int stage)
        {
            stageStartedAt = Time.unscaledTime;
            float fadeIn = SettingsService.ReducedMotion ? ReducedFadeIn : DefaultFadeIn;
            float fadeOut = SettingsService.ReducedMotion ? ReducedFadeOut : DefaultFadeOut;
            float glow = SettingsService.ReducedMotion ? 0.12f : 0.55f;

            if (identCaption != null)
                identCaption.text = StageNames[stage] + "   ·   CLICK OR PRESS ANY KEY TO SKIP";

            VideoClip clip = Resources.Load<VideoClip>(VideoResources[stage]);
            bool tryVideo = clip != null && videoPlayer != null;

            if (tryVideo)
            {
                videoPlayer.clip = clip;
                videoPlayer.Prepare();
                float prepared = 0f;
                while (!videoPlayer.isPrepared && prepared < 2.5f)
                {
                    prepared += Time.unscaledDeltaTime;
                    if (Skipped()) { AdvanceFromStage(); yield break; }
                    yield return null;
                }
                if (videoPlayer.isPrepared)
                {
                    videoPlayer.frame = 0;
                    videoPlayer.Play();
                    videoImage.enabled = true;
                    identImage.enabled = false;
                    if (identAudioSource != null && stings[stage] != null)
                    {
                        identAudioSource.clip = stings[stage];
                        identAudioSource.Play();
                    }
                    yield return FadeStage(0f, 1f, fadeIn);
                    if (Skipped()) { AdvanceFromStage(); yield break; }

                    double duration = clip.length > 0.1 ? clip.length : 6.0;
                    double started = Time.unscaledTimeAsDouble;
                    while (!finished && videoPlayer != null &&
                           (videoPlayer.isPlaying || videoPlayer.frame + 1 < (long)clip.frameCount) &&
                           Time.unscaledTimeAsDouble - started < duration + 1.5)
                    {
                        if (Skipped()) { AdvanceFromStage(); yield break; }
                        yield return null;
                    }
                    if (videoPlayer != null) videoPlayer.Pause();
                    yield return FadeStage(1f, 0f, fadeOut);
                    videoImage.enabled = false;
                    videoPlayer.clip = null;
                    yield break;
                }
            }

            // ---- static-mark fallback (also used when a codec is unavailable)
            identImage.enabled = true;
            videoImage.enabled = false;
            Sprite mark = marks[stage];
            identImage.sprite = mark;
            if (mark != null)
            {
                float sw = mark.texture.width;
                float sh = mark.texture.height;
                float width = stage == 2 ? 1150f : 1600f;
                identImage.rectTransform.sizeDelta =
                    new Vector2(width, Mathf.Max(1f, width * sh / sw));
            }
            identGroup.alpha = 0f;
            reveal.Mark = mark;
            reveal.Source = identAudioSource;
            reveal.Sting = stings[stage];
            reveal.FadeInSeconds = Mathf.Max(0.15f, fadeIn);
            reveal.HoldSeconds = SettingsService.ReducedMotion ? 0.6f : 1.5f;
            reveal.FadeOutSeconds = Mathf.Max(0.15f, fadeOut);
            reveal.GlowStrength = glow;
            reveal.Configure(mark, reveal.HoldSeconds);
            reveal.Play();

            while (reveal != null && reveal.IsPlaying)
            {
                if (Skipped()) { AdvanceFromStage(); yield break; }
                yield return null;
            }
            identGroup.alpha = 0f;
        }

        private void AdvanceFromStage()
        {
            skipRequested = false;
            if (!IsPlaying) return;
            if (identAudioSource != null) identAudioSource.Stop();
            if (videoPlayer != null) { videoPlayer.Pause(); videoPlayer.clip = null; }
            if (reveal != null) reveal.Skip();
            // RunStages continues with the next stage after RunStage returns.
        }

        private IEnumerator FadeStage(float from, float to, float seconds)
        {
            float elapsed = 0f;
            if (identGroup != null) identGroup.alpha = from;
            while (elapsed < seconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds));
                float eased = from < to ? 1f - Mathf.Pow(1f - t, 3f) : t * t;
                if (identGroup != null)
                    identGroup.alpha = Mathf.Lerp(from, to, eased);
                if (Skipped()) yield break;
                yield return null;
            }
            if (identGroup != null) identGroup.alpha = to;
        }

        private bool Skipped()
        {
            if (skipRequested) return true;
            if (Time.unscaledTime - stageStartedAt < SkipGrace) return false;
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0) ||
                Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton0))
                return true;
            return false;
        }

        private static Sprite LoadMark(string resourcePath)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null) return null;
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private void ReleaseVideo()
        {
            if (videoPlayer != null)
            {
                videoPlayer.Stop();
                videoPlayer.targetTexture = null;
            }
            if (videoTarget != null)
            {
                RenderTexture.ReleaseTemporary(videoTarget);
                videoTarget = null;
            }
        }

        private IEnumerator FadeMenuIn()
        {
            float elapsed = 0f;
            float from = group != null ? group.alpha : 0f;
            while (elapsed < MenuFadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / MenuFadeSeconds);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                if (group != null) group.alpha = Mathf.Lerp(from, 1f, eased);
                yield return null;
            }
            if (group != null) group.alpha = 1f;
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

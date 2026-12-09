using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// Reusable logo reveal for title stings and studio identifications.
    /// Works with any supplied sprite, so the same component will play the
    /// owner-supplied RK VANTAGE GAMES and NEXUS FORGE marks once those files
    /// exist - nothing about either mark is baked in here.
    ///
    /// Reveal: fade up, settle from a slight over-scale, glow bloom, hold, fade.
    /// Set <see cref="OnCompleted"/> and call <see cref="Play"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class LogoReveal : MonoBehaviour
    {
        [Header("Content")]
        [SerializeField] private Image target;
        [SerializeField] private Sprite logoSprite;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip sting;

        [Header("Timing")]
        [SerializeField, Min(0.05f)] private float fadeInSeconds = 0.9f;
        [SerializeField, Min(0.05f)] private float holdSeconds = 1.6f;
        [SerializeField, Min(0.05f)] private float fadeOutSeconds = 0.7f;

        [Header("Motion")]
        [SerializeField] private float startScale = 1.06f;
        [SerializeField] private float endScale = 1.0f;
        [SerializeField] private float glowStrength = 0.55f;

        private CanvasGroup group;
        private Color baseColor = Color.white;

        public event Action OnCompleted;

        /// <summary>True while the reveal is running.</summary>
        public bool IsPlaying { get; private set; }

        /// <summary>Public accessors so a boot orchestrator can drive the shared
        /// ident timing (and reduced-motion presets) without duplicating the
        /// reveal animation.</summary>
        public float FadeInSeconds { get => fadeInSeconds; set => fadeInSeconds = Mathf.Max(0.05f, value); }
        public float HoldSeconds { get => holdSeconds; set => holdSeconds = Mathf.Max(0.05f, value); }
        public float FadeOutSeconds { get => fadeOutSeconds; set => fadeOutSeconds = Mathf.Max(0.05f, value); }
        public float GlowStrength { get => glowStrength; set => glowStrength = Mathf.Max(0f, value); }
        public Sprite Mark { get => logoSprite; set => logoSprite = value; }
        public AudioSource Source { get => audioSource; set => audioSource = value; }
        public AudioClip Sting { get => sting; set => sting = value; }

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            if (target == null) target = GetComponentInChildren<Image>();
            if (target != null) baseColor = target.color;
        }

        public void Configure(Sprite sprite, float hold = 1.6f)
        {
            logoSprite = sprite;
            holdSeconds = Mathf.Max(0.05f, hold);
            if (target != null && sprite != null) target.sprite = sprite;
        }

        /// <summary>Plays the reveal. Safe to call again after completion.</summary>
        public void Play()
        {
            if (!isActiveAndEnabled) gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Run());
        }

        /// <summary>Ends the reveal immediately and raises OnCompleted once.</summary>
        public void Skip()
        {
            if (!IsPlaying) return;
            StopAllCoroutines();
            IsPlaying = false;
            if (group != null) group.alpha = 0f;
            OnCompleted?.Invoke();
        }

        private IEnumerator Run()
        {
            IsPlaying = true;
            if (group == null) group = GetComponent<CanvasGroup>();
            if (target != null && logoSprite != null) target.sprite = logoSprite;
            group.alpha = 0f;

            if (audioSource != null && sting != null)
            {
                audioSource.clip = sting;
                audioSource.Play();
            }

            float elapsed = 0f;
            while (elapsed < fadeInSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fadeInSeconds);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                group.alpha = eased;
                ApplyFrame(Mathf.Lerp(startScale, endScale, eased),
                    baseColor, glowStrength * (1f - eased) + 0.12f);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < holdSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * 2.4f);
                ApplyFrame(endScale, baseColor, Mathf.Lerp(0.12f, glowStrength, pulse));
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < fadeOutSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fadeOutSeconds);
                group.alpha = 1f - t;
                ApplyFrame(endScale, baseColor, glowStrength * (1f - t));
                yield return null;
            }

            group.alpha = 0f;
            IsPlaying = false;
            OnCompleted?.Invoke();
        }

        private void ApplyFrame(float scale, Color color, float glow)
        {
            if (target != null)
            {
                target.rectTransform.localScale = new Vector3(scale, scale, 1f);
                target.color = new Color(color.r, color.g, color.b,
                    color.a * Mathf.Clamp01(1f + glow));
            }
        }
    }
}

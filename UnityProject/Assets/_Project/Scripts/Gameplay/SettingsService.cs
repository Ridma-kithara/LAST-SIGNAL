using System;
using LastSignal.Core;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Menu
{
    /// <summary>
    /// Player-facing options that the Phase 4 build can actually honour.
    /// Values are persisted in PlayerPrefs and applied immediately so the menu
    /// never shows a switch that does nothing. Audio buses beyond the master
    /// level are deliberately absent until the project ships an AudioMixer.
    /// </summary>
    public static class SettingsService
    {
        private const string KeyMaster = "ls.settings.master";
        private const string KeyQuality = "ls.settings.quality";
        private const string KeyFullscreen = "ls.settings.fullscreen";
        private const string KeyWidth = "ls.settings.width";
        private const string KeyHeight = "ls.settings.height";
        private const string KeySensitivity = "ls.settings.sensitivity";
        private const string KeyInvertY = "ls.settings.inverty";
        private const string KeySkipIntros = "ls.settings.skipintros";
        private const string KeySubtitles = "ls.settings.subtitles";
        private const string KeyUiScale = "ls.settings.uiscale";
        private const string KeyReducedMotion = "ls.settings.reducedmotion";
        private const string KeySubtitleScale = "ls.settings.subtitlescale";
        private const string KeyHighContrast = "ls.settings.highcontrast";

        public static event Action Changed;

        public static float MasterVolume { get; private set; } = 0.85f;
        public static int QualityLevel { get; private set; } = 2; // Low/Medium/High/Ultra preset
        public static bool Fullscreen { get; private set; } = true;
        public static int ResolutionWidth { get; private set; } = 1600;
        public static int ResolutionHeight { get; private set; } = 900;
        public static float LookSensitivity { get; private set; } = 1.0f;
        public static bool InvertY { get; private set; }
        public static bool SkipIntros { get; private set; }
        public static bool Subtitles { get; private set; } = true;
        public static float UiScale { get; private set; } = 1f;
        public static bool ReducedMotion { get; private set; } = false;
        public static float SubtitleScale { get; private set; } = 1f;
        public static bool HighContrast { get; private set; } = false;

        // D22 graphics overrides are owned by D22GraphicsSettings so the island
        // world and the menu apply exactly the same values.
        public static float RenderScale => D22GraphicsSettings.RenderScale;
        public static int TextureQuality => D22GraphicsSettings.TextureQuality;
        public static int ShadowQuality => D22GraphicsSettings.ShadowQuality;
        public static int AntiAliasing => D22GraphicsSettings.AntiAliasing;
        public static bool VSync => D22GraphicsSettings.VSync;
        public static bool PostProcessing => D22GraphicsSettings.PostProcessing;
        public static bool MotionBlur => D22GraphicsSettings.MotionBlur;
        public static bool DepthOfField => D22GraphicsSettings.DepthOfField;

        private static bool loaded;

        /// <summary>True when the player has explicitly chosen a quality preset.</summary>
        public static bool HasSavedQuality => PlayerPrefs.HasKey(KeyQuality);

        /// <summary>
        /// Adopts the hardware-detected tier for this session without writing a
        /// preference. Used when the scene's quality controller auto-detects a
        /// tier so the settings panel always shows what is actually rendering.
        /// </summary>
        public static void AdoptQualityLevel(int level)
        {
            QualityLevel = Mathf.Clamp(level, 0, 3);
            NotifyChanged("settings");
        }

        /// <summary>Reads persisted values once and applies them.</summary>
        public static void Load()
        {
            if (loaded) return;
            loaded = true;

            MasterVolume = PlayerPrefs.GetFloat(KeyMaster, MasterVolume);
            QualityLevel = Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, 2), 0, 3);
            Fullscreen = PlayerPrefs.GetInt(KeyFullscreen, 1) == 1;
            ResolutionWidth = PlayerPrefs.GetInt(KeyWidth, 1600);
            ResolutionHeight = PlayerPrefs.GetInt(KeyHeight, 900);
            LookSensitivity = PlayerPrefs.GetFloat(KeySensitivity, 1.0f);
            InvertY = PlayerPrefs.GetInt(KeyInvertY, 0) == 1;
            SkipIntros = PlayerPrefs.GetInt(KeySkipIntros, 0) == 1;
            Subtitles = PlayerPrefs.GetInt(KeySubtitles, 1) == 1;
            UiScale = Mathf.Clamp(PlayerPrefs.GetFloat(KeyUiScale, 1f), 0.75f, 1.5f);
            ReducedMotion = PlayerPrefs.GetInt(KeyReducedMotion, 0) == 1;
            SubtitleScale = Mathf.Clamp(
                PlayerPrefs.GetFloat(KeySubtitleScale, 1f), 0.8f, 1.8f);
            HighContrast = PlayerPrefs.GetInt(KeyHighContrast, 0) == 1;
            D22GraphicsSettings.Load();
            Apply();
        }

        public static void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            AudioListener.volume = MasterVolume;
            Commit(KeyMaster, MasterVolume);
        }

        public static void SetQuality(int level)
        {
            QualityLevel = Mathf.Clamp(level, 0, 3);
            QualityTierController.ApplyQuality(QualityLevel);
            Commit(KeyQuality, QualityLevel);
        }

        public static void SetFullscreen(bool value)
        {
            Fullscreen = value;
            Screen.fullScreen = value;
            Commit(KeyFullscreen, value ? 1 : 0);
        }

        public static void SetResolution(int width, int height)
        {
            ResolutionWidth = Mathf.Max(640, width);
            ResolutionHeight = Mathf.Max(360, height);
            Screen.SetResolution(ResolutionWidth, ResolutionHeight, Fullscreen);
            Commit(KeyWidth, ResolutionWidth);
            Commit(KeyHeight, ResolutionHeight);
        }

        public static void SetLookSensitivity(float value)
        {
            LookSensitivity = Mathf.Clamp(value, 0.2f, 2.5f);
            Commit(KeySensitivity, LookSensitivity);
        }

        public static void SetInvertY(bool value)
        {
            InvertY = value;
            Commit(KeyInvertY, value ? 1 : 0);
        }

        public static void SetSkipIntros(bool value)
        {
            SkipIntros = value;
            Commit(KeySkipIntros, value ? 1 : 0);
        }

        public static void SetSubtitles(bool value)
        {
            Subtitles = value;
            Commit(KeySubtitles, value ? 1 : 0);
        }

        /// <summary>
        /// Scales the whole Phase 6 UI from 75% to 150%. Layout is authored at
        /// 1920x1080, so the same value also makes 4K UI physically larger
        /// without changing any panel's content.
        /// </summary>
        public static void SetUiScale(float value)
        {
            UiScale = Mathf.Clamp(value, 0.75f, 1.5f);
            Commit(KeyUiScale, UiScale);
        }

        /// <summary>
        /// Reduced motion for boot idents and camera/UI motion. When true the
        /// startup reveal collapses to short fades with no glow settle/hold.
        /// </summary>
        public static void SetReducedMotion(bool value)
        {
            ReducedMotion = value;
            PlayerPrefs.SetInt(KeyReducedMotion, value ? 1 : 0);
            PlayerPrefs.Save();
            NotifyChanged("settings");
        }

        /// <summary>Scales dialogue, radio and frame-console captions.</summary>
        public static void SetSubtitleScale(float value)
        {
            SubtitleScale = Mathf.Clamp(value, 0.8f, 1.8f);
            Commit(KeySubtitleScale, SubtitleScale);
        }

        /// <summary>High-contrast captions and panel outlines (WCAG-oriented preset).</summary>
        public static void SetHighContrast(bool value)
        {
            HighContrast = value;
            Commit(KeyHighContrast, value ? 1 : 0);
        }

        public static void SetRenderScale(float value)
        {
            D22GraphicsSettings.SetRenderScale(value);
            NotifyChanged("graphics");
        }

        public static void SetTextureQuality(float value)
        {
            D22GraphicsSettings.SetTextureQuality(Mathf.RoundToInt(value));
            NotifyChanged("graphics");
        }

        public static void SetShadowQuality(float value)
        {
            D22GraphicsSettings.SetShadowQuality(Mathf.RoundToInt(value));
            NotifyChanged("graphics");
        }

        public static void SetAntiAliasing(float value)
        {
            D22GraphicsSettings.SetAntiAliasing(Mathf.RoundToInt(value));
            NotifyChanged("graphics");
        }

        public static void SetVSync(bool value)
        {
            D22GraphicsSettings.SetVSync(value);
            NotifyChanged("graphics");
        }

        public static void SetPostProcessing(bool value)
        {
            D22GraphicsSettings.SetPostProcessing(value);
            NotifyChanged("graphics");
        }

        public static void SetMotionBlur(bool value)
        {
            D22GraphicsSettings.SetMotionBlur(value);
            NotifyChanged("graphics");
        }

        public static void SetDepthOfField(bool value)
        {
            D22GraphicsSettings.SetDepthOfField(value);
            NotifyChanged("graphics");
        }

        /// <summary>Applies every current setting to the engine.</summary>
        public static void Apply()
        {
            AudioListener.volume = MasterVolume;
            QualityLevel = Mathf.Clamp(QualityLevel, 0, 3);
            D22GraphicsSettings.Load();
            QualityTierController.ApplyQuality(QualityLevel);
            Screen.fullScreen = Fullscreen;
            if (!Application.isEditor)
                Screen.SetResolution(ResolutionWidth, ResolutionHeight, Fullscreen);
        }

        public static void ResetToDefaults()
        {
            MasterVolume = 0.85f;
            QualityLevel = 2;
            Fullscreen = true;
            LookSensitivity = 1.0f;
            InvertY = false;
            SkipIntros = false;
            Subtitles = true;
            UiScale = 1f;
            ReducedMotion = false;
            SubtitleScale = 1f;
            HighContrast = false;
            PlayerPrefs.DeleteKey(KeyMaster);
            PlayerPrefs.DeleteKey(KeyQuality);
            PlayerPrefs.DeleteKey(KeyFullscreen);
            PlayerPrefs.DeleteKey(KeyWidth);
            PlayerPrefs.DeleteKey(KeyHeight);
            PlayerPrefs.DeleteKey(KeySensitivity);
            PlayerPrefs.DeleteKey(KeyInvertY);
            PlayerPrefs.DeleteKey(KeySkipIntros);
            PlayerPrefs.DeleteKey(KeySubtitles);
            PlayerPrefs.DeleteKey(KeyUiScale);
            PlayerPrefs.DeleteKey(KeyReducedMotion);
            PlayerPrefs.DeleteKey(KeySubtitleScale);
            PlayerPrefs.DeleteKey(KeyHighContrast);
            D22GraphicsSettings.ResetToDefaults();
            PlayerPrefs.Save();
            Apply();
            NotifyChanged("settings");
        }

        private static void Commit(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
            NotifyChanged("settings");
        }

        private static void Commit(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
            NotifyChanged("settings");
        }

        private static void NotifyChanged(string key)
        {
            Changed?.Invoke();
            GameEventBus.Publish(new SettingsChangedEvent(key));
        }
    }
}

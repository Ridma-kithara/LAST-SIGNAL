using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.World
{
    /// <summary>
    /// D22 player-facing graphics controls. Every value here changes a real
    /// engine or URP setting and is persisted; nothing is exposed unless the
    /// built player can honour it. The quality preset still owns the rendering
    /// budget (shadow distance, cascades, shadow-map size, LOD bias); D22 adds
    /// the per-player overrides that URP supports at runtime.
    /// </summary>
    public static class D22GraphicsSettings
    {
        private const string KeyRenderScale = "ls.d22.renderscale";
        private const string KeyTextureQuality = "ls.d22.texturequality";
        private const string KeyShadowQuality = "ls.d22.shadowquality";
        private const string KeyAntiAliasing = "ls.d22.antialiasing";
        private const string KeyVSync = "ls.d22.vsync";
        private const string KeyPostProcessing = "ls.d22.postprocessing";
        private const string KeyMotionBlur = "ls.d22.motionblur";
        private const string KeyDepthOfField = "ls.d22.dof";

        public static readonly string[] TextureQualityNames = { "Full", "High", "Medium", "Low" };
        public static readonly string[] ShadowQualityNames = { "Off", "Hard", "Soft" };
        public static readonly string[] AntiAliasingNames = { "Off", "FXAA", "SMAA" };

        /// <summary>Render scale in the URP asset, 0.5 to 1.0.</summary>
        public static float RenderScale { get; private set; } = 1f;
        /// <summary>0 full, 1 high, 2 medium, 3 low (maps to the mip limit).</summary>
        public static int TextureQuality { get; private set; }
        /// <summary>0 off, 1 hard shadows only, 2 soft shadows.</summary>
        public static int ShadowQuality { get; private set; } = 2;
        /// <summary>0 off, 1 FXAA, 2 SMAA.</summary>
        public static int AntiAliasing { get; private set; } = 2;
        public static bool VSync { get; private set; } = true;
        public static bool PostProcessing { get; private set; } = true;
        public static bool MotionBlur { get; private set; }
        public static bool DepthOfField { get; private set; }

        private static bool loaded;

        public static void Load()
        {
            if (loaded) return;
            loaded = true;
            RenderScale = Mathf.Clamp(PlayerPrefs.GetFloat(KeyRenderScale, 1f), 0.5f, 1f);
            TextureQuality = Mathf.Clamp(PlayerPrefs.GetInt(KeyTextureQuality, 0), 0, 3);
            ShadowQuality = Mathf.Clamp(PlayerPrefs.GetInt(KeyShadowQuality, 2), 0, 2);
            AntiAliasing = Mathf.Clamp(PlayerPrefs.GetInt(KeyAntiAliasing, 2), 0, 2);
            VSync = PlayerPrefs.GetInt(KeyVSync, 1) == 1;
            PostProcessing = PlayerPrefs.GetInt(KeyPostProcessing, 1) == 1;
            MotionBlur = PlayerPrefs.GetInt(KeyMotionBlur, 0) == 1;
            DepthOfField = PlayerPrefs.GetInt(KeyDepthOfField, 0) == 1;
        }

        public static void SetRenderScale(float value)
        {
            RenderScale = Mathf.Clamp(value, 0.5f, 1f);
            Commit(KeyRenderScale, RenderScale);
            Apply();
        }

        public static void SetTextureQuality(int value)
        {
            TextureQuality = Mathf.Clamp(value, 0, 3);
            Commit(KeyTextureQuality, TextureQuality);
            Apply();
        }

        public static void SetShadowQuality(int value)
        {
            ShadowQuality = Mathf.Clamp(value, 0, 2);
            Commit(KeyShadowQuality, ShadowQuality);
            Apply();
        }

        public static void SetAntiAliasing(int value)
        {
            AntiAliasing = Mathf.Clamp(value, 0, 2);
            Commit(KeyAntiAliasing, AntiAliasing);
            Apply();
        }

        public static void SetVSync(bool value)
        {
            VSync = value;
            Commit(KeyVSync, value ? 1 : 0);
            Apply();
        }

        public static void SetPostProcessing(bool value)
        {
            PostProcessing = value;
            Commit(KeyPostProcessing, value ? 1 : 0);
            Apply();
        }

        public static void SetMotionBlur(bool value)
        {
            MotionBlur = value;
            Commit(KeyMotionBlur, value ? 1 : 0);
            Apply();
        }

        public static void SetDepthOfField(bool value)
        {
            DepthOfField = value;
            Commit(KeyDepthOfField, value ? 1 : 0);
            Apply();
        }

        /// <summary>
        /// Applies every D22 override. Safe to call before the island world has
        /// loaded: camera and volume work is deferred until they exist.
        /// </summary>
        public static void Apply()
        {
            Load();

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = RenderScale;
                urp.supportsHDR = true;
            }

            QualitySettings.globalTextureMipmapLimit = TextureQuality;
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            QualitySettings.shadows = ShadowQuality == 0
                ? UnityEngine.ShadowQuality.Disable
                : ShadowQuality == 1
                    ? UnityEngine.ShadowQuality.HardOnly
                    : UnityEngine.ShadowQuality.All;

            var cameras = Object.FindObjectsByType<Camera>();
            for (int i = 0; i < cameras.Length; i++)
            {
                var data = cameras[i] != null
                    ? cameras[i].GetUniversalAdditionalCameraData()
                    : null;
                if (data == null) continue;
                ApplyToCamera(data);
            }

            ApplyVolume(D21VisualQuality.Instance);
        }

        /// <summary>Applies the camera-owned options. Used by D21VisualQuality.</summary>
        public static void ApplyToCamera(UniversalAdditionalCameraData data)
        {
            if (data == null) return;
            Load();
            data.renderPostProcessing = PostProcessing;
            switch (AntiAliasing)
            {
                case 0:
                    data.antialiasing = AntialiasingMode.None;
                    break;
                case 1:
                    data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    break;
                default:
                    data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                    data.antialiasingQuality = AntialiasingQuality.High;
                    break;
            }
        }

        /// <summary>Applies the volume-owned options to the live profile.</summary>
        public static void ApplyVolume(D21VisualQuality quality)
        {
            if (quality == null) return;
            Load();
            quality.ApplyUserPostOptions(PostProcessing, MotionBlur, DepthOfField);
        }

        /// <summary>
        /// Enables or disables the SSAO renderer feature at runtime. The feature
        /// is authored into the renderer asset; this only switches its pass so
        /// Low/Medium presets do not pay for it on weaker hardware.
        /// </summary>
        public static void SetAmbientOcclusion(bool enabled)
        {
            var feature = FindAmbientOcclusion();
            if (feature != null) feature.SetActive(enabled);
        }

        public static bool AmbientOcclusionActive
        {
            get
            {
                var feature = FindAmbientOcclusion();
                return feature != null && feature.isActive;
            }
        }

        private static ScreenSpaceAmbientOcclusion FindAmbientOcclusion()
        {
            if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp)
                return null;
            if (urp.rendererDataList.Length == 0) return null;
            if (urp.rendererDataList[0] is not UniversalRendererData data) return null;
            var features = data.rendererFeatures;
            if (features == null) return null;
            for (int i = 0; i < features.Count; i++)
            {
                if (features[i] is ScreenSpaceAmbientOcclusion ssao) return ssao;
            }
            return null;
        }

        public static void ResetToDefaults()
        {
            RenderScale = 1f;
            TextureQuality = 0;
            ShadowQuality = 2;
            AntiAliasing = 2;
            VSync = true;
            PostProcessing = true;
            MotionBlur = false;
            DepthOfField = false;
            PlayerPrefs.DeleteKey(KeyRenderScale);
            PlayerPrefs.DeleteKey(KeyTextureQuality);
            PlayerPrefs.DeleteKey(KeyShadowQuality);
            PlayerPrefs.DeleteKey(KeyAntiAliasing);
            PlayerPrefs.DeleteKey(KeyVSync);
            PlayerPrefs.DeleteKey(KeyPostProcessing);
            PlayerPrefs.DeleteKey(KeyMotionBlur);
            PlayerPrefs.DeleteKey(KeyDepthOfField);
            PlayerPrefs.Save();
            Apply();
        }

        private static void Commit(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        private static void Commit(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}

using LastSignal.Menu;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.World
{
    /// <summary>
    /// Hardware-aware quality presets. Four PC profiles scale render resolution,
    /// MSAA, shadow range, cascade count, shadow-map size, LOD bias and texture
    /// streaming. The preset never claims a frame rate: it only bounds the
    /// rendering budget, and the detected tier is a starting point that the
    /// player can override from Settings.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class QualityTierController : MonoBehaviour
    {
        public static readonly string[] PresetNames = { "Low", "Medium", "High", "Ultra" };

        [SerializeField] private int forcedTier = -1;
        [SerializeField] private bool applyOnAwake = true;

        public int ActiveTier { get; private set; } = -1;
        public string ActiveTierName => TierName(ActiveTier);

        private void Awake()
        {
            if (!applyOnAwake) return;
            if (forcedTier >= 0)
            {
                Apply(forcedTier);
                return;
            }
            if (SettingsService.HasSavedQuality)
            {
                SettingsService.Load();
                Apply(SettingsService.QualityLevel);
                return;
            }
            Apply(DetectTier());
            // Keep the settings readout in step with the tier the scene really
            // applied; this is a session default, not a written preference.
            SettingsService.AdoptQualityLevel(ActiveTier);
        }

        public static int DetectTier()
        {
            int memory = SystemInfo.graphicsMemorySize;
            if (memory <= 0) return 2; // unknown hardware: start at High
            if (memory >= 7500) return 3;
            if (memory >= 5500) return 2;
            if (memory >= 3000) return 1;
            return 0;
        }

        public static string TierName(int tier)
        {
            return PresetNames[Mathf.Clamp(tier, 0, PresetNames.Length - 1)];
        }

        public void Apply(int tier)
        {
            ActiveTier = Mathf.Clamp(tier, 0, PresetNames.Length - 1);
            ApplyQuality(ActiveTier);
            Debug.Log(string.Format(
                "[QUALITY] preset {0} ({1}); GPU {2}, {3} MB, screen {4}x{5}",
                ActiveTier, ActiveTierName, SystemInfo.graphicsDeviceName,
                SystemInfo.graphicsMemorySize, Screen.width, Screen.height));
        }

        /// <summary>
        /// Applies a preset without requiring a controller in the loaded scene.
        /// The menu uses this so the settings panel works in the boot scene too.
        /// </summary>
        public static void ApplyQuality(int tier)
        {
            tier = Mathf.Clamp(tier, 0, PresetNames.Length - 1);
            float renderScale;
            int msaa;
            float shadowDistance;
            int cascades;
            int shadowmap;
            float lodBias;
            int mipLimit;
            int targetFrameRate;

            switch (tier)
            {
                case 3: // Ultra
                    renderScale = 1.0f;
                    msaa = 4;
                    shadowDistance = 150f;
                    cascades = 4;
                    shadowmap = 4096;
                    lodBias = 2.2f;
                    mipLimit = 0;
                    targetFrameRate = 240;
                    break;
                case 2: // High
                    renderScale = 1.0f;
                    msaa = 4;
                    shadowDistance = 110f;
                    cascades = 3;
                    shadowmap = 4096;
                    lodBias = 1.8f;
                    mipLimit = 0;
                    targetFrameRate = 144;
                    break;
                case 1: // Medium
                    renderScale = 0.85f;
                    msaa = 2;
                    shadowDistance = 70f;
                    cascades = 2;
                    shadowmap = 2048;
                    lodBias = 1.2f;
                    mipLimit = 1;
                    targetFrameRate = 90;
                    break;
                default: // Low
                    renderScale = 0.67f;
                    msaa = 1;
                    shadowDistance = 40f;
                    cascades = 1;
                    shadowmap = 1024;
                    lodBias = 0.8f;
                    mipLimit = 2;
                    targetFrameRate = 60;
                    break;
            }

            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset pipeline)
            {
                pipeline.renderScale = renderScale;
                pipeline.msaaSampleCount = msaa;
                pipeline.shadowDistance = shadowDistance;
                pipeline.shadowCascadeCount = cascades;
                pipeline.mainLightShadowmapResolution = shadowmap;
            }

            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowCascades = cascades;
            QualitySettings.lodBias = lodBias;
            QualitySettings.antiAliasing = msaa;
            QualitySettings.globalTextureMipmapLimit = mipLimit;
            QualitySettings.shadows = tier == 0
                ? UnityEngine.ShadowQuality.HardOnly
                : UnityEngine.ShadowQuality.All;

            // Streaming keeps the 2K terrain/foliage set and the 4K hero radio
            // textures inside a bounded runtime budget. The importer already
            // marks every texture streamable; this turns the runtime half on.
            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsAddAllCameras = true;
            QualitySettings.streamingMipmapsMemoryBudget = tier >= 2 ? 1024f : 512f;
            QualitySettings.streamingMipmapsMaxLevelReduction = tier == 0 ? 3 : 2;

            Application.targetFrameRate = targetFrameRate;

            // D22: re-assert the player's explicit graphics overrides after the
            // preset writes its own budget, so choosing a preset never silently
            // discards a saved render-scale, AA, texture or shadow choice.
            D22GraphicsSettings.Apply();
            // SSAO is a High/Ultra cost. Low and Medium keep the cheaper path.
            D22GraphicsSettings.SetAmbientOcclusion(tier >= 2);
        }
    }
}

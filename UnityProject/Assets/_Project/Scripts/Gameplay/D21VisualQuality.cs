using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.World
{
    /// <summary>
    /// D21 visual foundation. Installs a global URP post-processing volume and
    /// harmonises atmosphere so the canonical island reads with cinematic
    /// contrast, bloom, colour balance and grain instead of flat ungraded
    /// vertex colour. This is a real built-player effect, not editor-only art.
    ///
    /// It does not claim the realistic AAA target: terrain, vegetation and
    /// props remain procedural and are tracked in the D21 defect register.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D21VisualQuality : MonoBehaviour
    {
        public static D21VisualQuality Instance { get; private set; }

        public VolumeProfile Profile { get; private set; }
        public Volume GlobalVolume { get; private set; }
        public int ConfiguredCameraCount { get; private set; }

        public static D21VisualQuality Install(Transform parent)
        {
            if (Instance != null) return Instance;
            var host = new GameObject("D21_VISUAL_QUALITY");
            if (parent != null) host.transform.SetParent(parent, false);
            return host.AddComponent<D21VisualQuality>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (!IsAutomatedRun())
            {
                BuildVolume();
                ConfigureCameras();
                StartCoroutine(RefreshSoon());
            }
            ConfigureAtmosphere();
            D22GraphicsSettings.ApplyVolume(this);
        }

        /// <summary>
        /// True in batch/CI test runs, where a full-screen post stack only slows
        /// the suite. The built player still receives the full grade.
        /// </summary>
        private static bool IsAutomatedRun()
        {
            if (Application.isBatchMode) return true;
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == "-runTests") return true;
            return false;
        }

        /// <summary>Test hook: build the profile/volume regardless of run mode.</summary>
        public void BuildForTest()
        {
            if (Profile == null) BuildVolume();
            ConfigureCameras();
            D22GraphicsSettings.ApplyVolume(this);
        }

        private System.Collections.IEnumerator RefreshSoon()
        {
            // The gameplay camera can be created a frame after the world, so
            // re-scan for a short window instead of assuming it exists at Awake.
            for (int i = 0; i < 30; i++)
            {
                yield return null;
                ConfigureCameras();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void BuildVolume()
        {
            if (Profile != null) return;
            Profile = ScriptableObject.CreateInstance<VolumeProfile>();
            Profile.name = "D21_GlobalProfile";

            var tonemapping = Profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.ACES);

            var bloom = Profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.42f);
            bloom.scatter.Override(0.70f);
            bloom.tint.Override(new Color(1f, 0.96f, 0.90f));

            var colour = Profile.Add<ColorAdjustments>(true);
            colour.postExposure.Override(0.12f);
            colour.contrast.Override(10f);
            colour.saturation.Override(9f);
            colour.colorFilter.Override(new Color(1f, 0.985f, 0.955f));

            var white = Profile.Add<WhiteBalance>(true);
            white.temperature.Override(6f);
            white.tint.Override(2f);

            var vignette = Profile.Add<Vignette>(true);
            vignette.intensity.Override(0.20f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(Color.black);

            var grain = Profile.Add<FilmGrain>(true);
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.14f);
            grain.response.Override(0.80f);

            // D22: user-controlled cinematic effects. Both start disabled and
            // are switched on only from the Graphics Options panel, so a player
            // never receives motion blur or focus pulling without asking.
            var motionBlur = Profile.Add<MotionBlur>(true);
            motionBlur.intensity.Override(0.18f);
            motionBlur.quality.Override(MotionBlurQuality.Medium);
            motionBlur.active = false;

            var depthOfField = Profile.Add<DepthOfField>(true);
            depthOfField.mode.Override(DepthOfFieldMode.Gaussian);
            depthOfField.focusDistance.Override(12f);
            depthOfField.aperture.Override(5.6f);
            depthOfField.focalLength.Override(50f);
            depthOfField.active = false;

            GlobalVolume = gameObject.AddComponent<Volume>();
            GlobalVolume.isGlobal = true;
            GlobalVolume.priority = 10f;
            GlobalVolume.weight = 1f;
            GlobalVolume.profile = Profile;
        }

        private void ConfigureCameras()
        {
            var cameras = FindObjectsByType<Camera>();
            ConfiguredCameraCount = 0;
            for (int i = 0; i < cameras.Length; i++)
            {
                var camera = cameras[i];
                if (camera == null) continue;
                var data = camera.GetUniversalAdditionalCameraData();
                if (data == null) continue;
                // D22 owns the per-camera AA and post-processing switches so
                // the graphics options and the world bootstrap cannot fight.
                D22GraphicsSettings.ApplyToCamera(data);
                ConfiguredCameraCount++;
            }
        }

        private static void ConfigureAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.55f, 0.63f, 0.70f);
            RenderSettings.fogDensity = 0.000034f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.54f, 0.62f, 0.72f);
            RenderSettings.ambientEquatorColor = new Color(0.40f, 0.44f, 0.40f);
            RenderSettings.ambientGroundColor = new Color(0.19f, 0.20f, 0.17f);
            RenderSettings.ambientIntensity = 1.10f;
            QualitySettings.shadowDistance = Mathf.Max(QualitySettings.shadowDistance, 360f);
        }

        /// <summary>
        /// Re-applies post-processing to cameras created after the world builds
        /// (the gameplay camera can be instantiated asynchronously).
        /// </summary>
        public void RefreshCameras()
        {
            ConfigureCameras();
        }

        /// <summary>Test hook: true when the required effects are present.</summary>
        public bool HasCoreEffects()
        {
            if (Profile == null) return false;
            return Profile.Has<Tonemapping>() && Profile.Has<Bloom>() &&
                   Profile.Has<ColorAdjustments>() && Profile.Has<Vignette>();
        }

        /// <summary>
        /// D22: switches the optional cinematic effects on the live profile.
        /// Called by <see cref="D22GraphicsSettings"/> after the profile is built
        /// so a saved preference survives the world bootstrap order.
        /// </summary>
        public void ApplyUserPostOptions(bool postProcessing, bool motionBlur, bool dof)
        {
            if (Profile == null) return;
            if (Profile.TryGet<MotionBlur>(out var blur) && blur != null)
                blur.active = postProcessing && motionBlur;
            if (Profile.TryGet<DepthOfField>(out var focus) && focus != null)
                focus.active = postProcessing && dof;
        }

        /// <summary>D22 test hook: whether the optional effects are present.</summary>
        public bool HasOptionalEffects()
        {
            if (Profile == null) return false;
            return Profile.Has<MotionBlur>() && Profile.Has<DepthOfField>();
        }
    }
}

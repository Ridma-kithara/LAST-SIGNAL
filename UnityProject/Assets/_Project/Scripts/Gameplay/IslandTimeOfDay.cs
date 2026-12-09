using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.World
{
    /// <summary>
    /// Deterministic tropical day/night cycle for the Phase 5 island. It drives
    /// the sun and moon, the custom sky, ambient trilight, fog and exposure.
    /// Night is dark and tense but never a permanent black screen: the moon,
    /// ambient floor and horror-zone grading keep silhouettes readable.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IslandTimeOfDay : MonoBehaviour
    {
        [Header("Clock")]
        [Range(0f, 24f)] [SerializeField] private float startHour = 9.4f;
        [Min(1f)] [SerializeField] private float realMinutesPerDay = 24f;
        [SerializeField] private bool paused;
        [SerializeField] private bool applyOnAwake = true;

        [Header("References")]
        [SerializeField] private Light sun;
        [SerializeField] private Light moon;
        [SerializeField] private Material skyMaterial;

        [Header("Day")]
        [SerializeField] private Color daySun = new Color(1f, 0.84f, 0.66f);
        [SerializeField] private Color duskSun = new Color(1f, 0.42f, 0.20f);
        [SerializeField] private Color dayFog = new Color(0.70f, 0.65f, 0.56f);
        [SerializeField] private Color duskFog = new Color(0.62f, 0.43f, 0.33f);

        [Header("Night")]
        [SerializeField] private Color nightSun = new Color(0.43f, 0.55f, 0.78f);
        [SerializeField] private Color nightFog = new Color(0.030f, 0.048f, 0.080f);
        [SerializeField, Min(0f)] private float nightAmbientFloor = 0.55f;
        [SerializeField, Min(0f)] private float nightFogDensity = 0.00105f;
        [SerializeField, Min(0f)] private float moonIntensity = 0.55f;

        private float hour;
        private float applyTimer;
        private bool initialised;

        /// <summary>Maximum dread from any active horror zone, 0..1.</summary>
        public static float GlobalDread { get; set; }

        public float Hour => hour;
        public float DayFraction => hour / 24f;
        public float DayFactor { get; private set; }
        public float NightFactor { get; private set; }
        public float DuskFactor { get; private set; }
        public bool IsNight => hour < 6f || hour >= 18.5f;
        public bool IsPaused => paused;
        public Light Sun => sun;
        public Light Moon => moon;
        public Material SkyMaterial => skyMaterial;
        public string PhaseName
        {
            get
            {
                if (hour >= 5.5f && hour < 8.5f) return "Dawn";
                if (hour >= 8.5f && hour < 16.5f) return "Day";
                if (hour >= 16.5f && hour < 19.5f) return "Dusk";
                return "Night";
            }
        }

        private void Awake()
        {
            Cache();
            hour = Mathf.Repeat(startHour, 24f);
            if (applyOnAwake) ApplyLighting();
            initialised = true;
        }

        private void Update()
        {
            if (!paused)
            {
                float hoursPerSecond = 24f / Mathf.Max(60f, realMinutesPerDay * 60f);
                hour = Mathf.Repeat(hour + Time.deltaTime * hoursPerSecond, 24f);
            }

            applyTimer -= Time.deltaTime;
            if (applyTimer <= 0f)
            {
                applyTimer = 0.15f;
                ApplyLighting();
            }
        }

        private void Cache()
        {
            if (sun == null)
            {
                Light[] lights = FindObjectsByType<Light>();
                foreach (Light light in lights)
                {
                    if (light.type != LightType.Directional) continue;
                    if (light.name.Contains("Fill")) continue;
                    if (sun == null) sun = light;
                    else if (moon == null) moon = light;
                }
            }
            if (moon == null)
            {
                Light[] lights = FindObjectsByType<Light>();
                foreach (Light light in lights)
                {
                    if (light != sun && light.type == LightType.Directional)
                    {
                        moon = light;
                        break;
                    }
                }
            }
            if (skyMaterial == null && RenderSettings.skybox != null)
                skyMaterial = RenderSettings.skybox;
        }

        /// <summary>Sets the clock directly; used by tests, save/load and fast travel.</summary>
        public void SetHour(float value, bool applyNow = true)
        {
            hour = Mathf.Repeat(value, 24f);
            if (applyNow) ApplyLighting();
        }

        public void AdvanceHours(float hours)
        {
            SetHour(hour + hours, true);
        }

        public void SetPaused(bool value)
        {
            paused = value;
        }

        /// <summary>Editor wiring hook; does not change the clock value.</summary>
        public void Configure(Light sunLight, Light moonLight, Material sky)
        {
            sun = sunLight;
            moon = moonLight;
            skyMaterial = sky;
            hour = Mathf.Repeat(startHour, 24f);
            initialised = true;
            ApplyLighting();
        }

        [ContextMenu("Apply Lighting")]
        public void ApplyLighting()
        {
            if (!initialised) Cache();

            float solar = Mathf.Sin((hour - 6f) / 12f * Mathf.PI);
            DayFactor = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(solar));
            NightFactor = 1f - DayFactor;
            float twilight = 1f - Mathf.Clamp01((Mathf.Abs(solar) - 0.03f) / 0.32f);
            DuskFactor = Mathf.Clamp01(twilight);

            if (sun != null)
            {
                float elevation = solar * 72f;
                float azimuth = (hour / 24f) * 360f + 168f;
                sun.transform.rotation = Quaternion.Euler(elevation, azimuth, 0f);
                sun.color = Color.Lerp(daySun, nightSun, NightFactor);
                sun.color = Color.Lerp(sun.color, duskSun, DuskFactor * 0.82f);
                sun.intensity = Mathf.Lerp(0.008f, 2.05f, DayFactor);
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = Mathf.Lerp(0.55f, 0.74f, DayFactor);
            }

            if (moon != null)
            {
                // A directional light shines along its forward axis. Positive X
                // pitches the moon down toward the island; the previous -24
                // pointed it up from below the horizon and left night black.
                moon.transform.rotation = Quaternion.Euler(38f, (hour / 24f) * 360f - 12f, 0f);
                moon.color = new Color(0.48f, 0.60f, 0.84f);
                moon.intensity = NightFactor * moonIntensity;
                moon.shadows = LightShadows.None;
            }

            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(
                new Color(0.24f, 0.34f, 0.46f),
                new Color(0.100f, 0.130f, 0.200f), NightFactor);
            RenderSettings.ambientEquatorColor = Color.Lerp(
                new Color(0.30f, 0.30f, 0.22f),
                new Color(0.085f, 0.095f, 0.110f), NightFactor);
            RenderSettings.ambientGroundColor = Color.Lerp(
                new Color(0.10f, 0.09f, 0.07f),
                new Color(0.025f, 0.030f, 0.040f), NightFactor);
            RenderSettings.ambientIntensity = Mathf.Lerp(1.30f, nightAmbientFloor, NightFactor);

            float dread = Mathf.Clamp01(GlobalDread);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Color.Lerp(
                Color.Lerp(dayFog, duskFog, DuskFactor * 0.70f), nightFog, NightFactor);
            RenderSettings.fogDensity = Mathf.Lerp(0.00062f, nightFogDensity, NightFactor) +
                                         dread * 0.00055f +
                                         IslandWeather.GlobalStorm * 0.00085f;
            RenderSettings.reflectionIntensity = Mathf.Lerp(0.85f, 0.32f, NightFactor);

            if (skyMaterial != null)
            {
                skyMaterial.SetColor("_TopColor", Color.Lerp(
                    new Color(0.022f, 0.080f, 0.205f),
                    new Color(0.002f, 0.006f, 0.020f), NightFactor));
                skyMaterial.SetColor("_MidColor", Color.Lerp(
                    new Color(0.15f, 0.31f, 0.52f),
                    new Color(0.012f, 0.026f, 0.060f), NightFactor));
                skyMaterial.SetColor("_HorizonColor", Color.Lerp(
                    new Color(0.72f, 0.64f, 0.54f),
                    new Color(0.060f, 0.085f, 0.125f), NightFactor));
                skyMaterial.SetColor("_HazeColor", Color.Lerp(
                    new Color(1.00f, 0.78f, 0.54f),
                    new Color(0.16f, 0.19f, 0.26f), NightFactor));
                skyMaterial.SetColor("_GroundColor", Color.Lerp(
                    new Color(0.050f, 0.115f, 0.160f),
                    new Color(0.005f, 0.010f, 0.018f), NightFactor));
                skyMaterial.SetColor("_SunColor", Color.Lerp(
                    new Color(1f, 0.78f, 0.50f),
                    new Color(0.52f, 0.64f, 0.88f), NightFactor));
                skyMaterial.SetVector("_SunDirection", sun != null
                    ? -sun.transform.forward
                    : new Vector3(0.28f, 0.55f, -0.78f));
                skyMaterial.SetFloat("_SunSize", Mathf.Lerp(0.012f, 0.006f, NightFactor));
                skyMaterial.SetFloat("_SunGlow", Mathf.Lerp(2.1f, 0.8f, NightFactor));
                skyMaterial.SetFloat("_Exposure", Mathf.Lerp(1.02f, 0.72f, NightFactor));
                skyMaterial.SetColor("_CloudColor", Color.Lerp(
                    new Color(1.00f, 0.94f, 0.86f),
                    new Color(0.12f, 0.15f, 0.21f), NightFactor));
                skyMaterial.SetColor("_CloudShadowColor", Color.Lerp(
                    new Color(0.50f, 0.53f, 0.58f),
                    new Color(0.030f, 0.040f, 0.060f), NightFactor));
                skyMaterial.SetFloat("_CloudCoverage", Mathf.Lerp(0.44f, 0.62f, NightFactor));
                skyMaterial.SetFloat("_CloudOpacity", Mathf.Lerp(0.60f, 0.72f, NightFactor));
            }

            Shader.SetGlobalFloat("_LS_NightFactor", NightFactor);
            Shader.SetGlobalFloat("_LS_Dread", dread);
        }
    }
}

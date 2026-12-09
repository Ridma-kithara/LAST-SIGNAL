using LastSignal.Player;
using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Tropical weather for the Phase 5 island: trade-wind gusts, a wet-season
    /// squall cycle and the shader globals that let every foliage material bend
    /// and darken together. The player position is pushed into the foliage
    /// shader so walking through a fern parts it instead of clipping through.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IslandWeather : MonoBehaviour
    {
        [Header("Wind")]
        [SerializeField, Range(0f, 3f)] private float baseWind = 0.55f;
        [SerializeField, Range(0f, 2f)] private float gustAmplitude = 0.35f;
        [SerializeField, Min(0.01f)] private float gustFrequency = 0.11f;
        [SerializeField] private Vector3 windDirection = new Vector3(0.85f, 0f, 0.35f);

        [Header("Squall")]
        [SerializeField, Range(0f, 1f)] private float startingWetness;
        [SerializeField, Min(10f)] private float squallIntervalMin = 95f;
        [SerializeField, Min(10f)] private float squallIntervalMax = 210f;
        [SerializeField, Min(2f)] private float squallDuration = 22f;
        [SerializeField, Range(0f, 1f)] private float squallChance = 0.55f;

        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private ParticleSystem rain;
        [SerializeField] private AudioSource windAudio;
        [SerializeField] private AudioSource rainAudio;
        [SerializeField] private AudioClip windClip;
        [SerializeField] private AudioClip rainClip;

        private float wetness;
        private float rainIntensity;
        private float stormTimer;
        private float stormRemaining;
        private float noiseTime;
        private float playerPush;
        private bool storming;

        /// <summary>Global storm strength used by the time-of-day fog pass.</summary>
        public static float GlobalStorm { get; private set; }

        public float WindStrength { get; private set; }
        public float Wetness => wetness;
        public float RainIntensity => rainIntensity;
        public bool IsStorming => storming;
        public Vector3 WindDirection => windDirection.normalized;
        public Transform Player => player;
        public float PlayerPush => playerPush;
        public ParticleSystem RainSystem => rain;

        private void Awake()
        {
            Cache();
            wetness = startingWetness;
            stormTimer = Random.Range(squallIntervalMin, squallIntervalMax);
        }

        private void Update()
        {
            if (player == null) Cache();
            float dt = Time.deltaTime;
            noiseTime += dt * gustFrequency;

            stormTimer -= dt;
            if (!storming && stormTimer <= 0f)
            {
                if (Random.value <= squallChance)
                {
                    storming = true;
                    stormRemaining = squallDuration;
                }
                stormTimer = Random.Range(squallIntervalMin, squallIntervalMax);
            }

            if (storming)
            {
                stormRemaining -= dt;
                if (stormRemaining <= 0f)
                {
                    storming = false;
                    stormTimer = Random.Range(squallIntervalMin, squallIntervalMax);
                }
            }

            float gust = Mathf.Sin(noiseTime * 6.2f) * 0.5f +
                         Mathf.Sin(noiseTime * 2.1f + 1.7f) * 0.5f;
            WindStrength = Mathf.Max(0f, baseWind + gust * gustAmplitude +
                                        (storming ? 1.15f : 0f));
            GlobalStorm = storming ? 1f : 0f;

            float targetWetness = storming ? 1f : 0.06f;
            wetness = Mathf.MoveTowards(wetness, targetWetness,
                (storming ? 0.22f : 0.035f) * dt);
            float targetRain = storming ? 1f : 0f;
            rainIntensity = Mathf.MoveTowards(rainIntensity, targetRain,
                (storming ? 0.55f : 0.18f) * dt);

            playerPush = player != null ? Mathf.Clamp01(1f - wetness * 0.25f) : 0f;
            PushGlobals();
            UpdateParticles();
            UpdateAudio();
        }

        private void Cache()
        {
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            if (rain == null)
            {
                ParticleSystem[] systems = FindObjectsByType<ParticleSystem>();
                foreach (ParticleSystem system in systems)
                {
                    if (system.name.Contains("Rain"))
                    {
                        rain = system;
                        break;
                    }
                }
            }
            if (windAudio == null && windClip != null && Application.isPlaying)
            {
                windAudio = gameObject.AddComponent<AudioSource>();
                windAudio.clip = windClip;
                windAudio.loop = true;
                windAudio.spatialBlend = 0f;
                windAudio.volume = 0f;
                windAudio.Play();
            }
            if (rainAudio == null && rainClip != null && Application.isPlaying)
            {
                rainAudio = gameObject.AddComponent<AudioSource>();
                rainAudio.clip = rainClip;
                rainAudio.loop = true;
                rainAudio.spatialBlend = 0f;
                rainAudio.volume = 0f;
                rainAudio.Play();
            }
        }

        private void PushGlobals()
        {
            Shader.SetGlobalFloat("_LS_WindMultiplier", WindStrength);
            Shader.SetGlobalFloat("_LS_Wetness", wetness);
            Shader.SetGlobalFloat("_LS_Storm", GlobalStorm);
            Shader.SetGlobalFloat("_LS_PlayerPush", 0.42f * playerPush);
            Shader.SetGlobalFloat("_LS_PlayerRadius", 1.25f);
            Shader.SetGlobalVector("_LS_PlayerPosition", player != null
                ? player.position
                : new Vector3(0f, -1000f, 0f));
        }

        private void UpdateParticles()
        {
            if (rain == null) return;
            if (player != null)
                rain.transform.position = player.position + Vector3.up * 26f;
            var emission = rain.emission;
            emission.rateOverTime = Mathf.Lerp(0f, 900f, rainIntensity);
            if (rainIntensity > 0.01f && !rain.isPlaying) rain.Play();
            if (rainIntensity <= 0.005f && rain.isPlaying) rain.Stop();
        }

        private void UpdateAudio()
        {
            if (windAudio != null)
                windAudio.volume = Mathf.Lerp(0.04f, 0.22f, WindStrength / 2.2f);
            if (rainAudio != null)
                rainAudio.volume = Mathf.Lerp(0f, 0.34f, rainIntensity);
        }

        /// <summary>Test and save/load hook for a specific weather state.</summary>
        public void SetWeather(float wind, float wet, bool storm)
        {
            WindStrength = Mathf.Max(0f, wind);
            wetness = Mathf.Clamp01(wet);
            storming = storm;
            rainIntensity = storm ? 1f : 0f;
            GlobalStorm = storm ? 1f : 0f;
            PushGlobals();
            UpdateParticles();
            UpdateAudio();
        }

        public void Configure(Transform playerTransform, AudioClip wind, AudioClip rainSfx)
        {
            player = playerTransform;
            windClip = wind;
            rainClip = rainSfx;
            Cache();
        }

        /// <summary>Scene-authoring hook; assigns references without creating sources.</summary>
        public void ConfigureForScene(Transform playerTransform, AudioClip wind, AudioClip rainSfx,
            ParticleSystem rainSystem)
        {
            player = playerTransform;
            windClip = wind;
            rainClip = rainSfx;
            rain = rainSystem;
        }
    }
}

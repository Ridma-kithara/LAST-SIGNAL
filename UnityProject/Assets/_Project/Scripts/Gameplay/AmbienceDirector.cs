using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Layered island soundscape. Day and night jungle beds cross-fade with the
    /// clock; coast and stream beds are placed in the world and fall off with
    /// distance. Horror zones duck the natural bed and lift a low tension layer,
    /// so the island is not permanently scored as a horror game.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AmbienceDirector : MonoBehaviour
    {
        [Header("Clips")]
        [SerializeField] private AudioClip dayJungle;
        [SerializeField] private AudioClip nightJungle;
        [SerializeField] private AudioClip coastWind;
        [SerializeField] private AudioClip stream;
        [SerializeField] private AudioClip frogs;
        [SerializeField] private AudioClip insects;
        [SerializeField] private AudioClip dreadLayer;

        [Header("World anchors")]
        [SerializeField] private Vector3 coastAnchor = new Vector3(0f, 2f, -96f);
        [SerializeField] private Vector3 streamAnchor = new Vector3(0f, 3.2f, -46f);
        [SerializeField] private float coastRange = 66f;
        [SerializeField] private float streamRange = 34f;

        [Header("Mix")]
        [SerializeField, Range(0f, 1f)] private float dayVolume = 0.38f;
        [SerializeField, Range(0f, 1f)] private float nightVolume = 0.32f;
        [SerializeField, Range(0f, 1f)] private float coastVolume = 0.34f;
        [SerializeField, Range(0f, 1f)] private float streamVolume = 0.30f;
        [SerializeField, Range(0f, 1f)] private float dreadVolume = 0.30f;

        private IslandTimeOfDay clock;
        private Transform player;
        private AudioSource daySource;
        private AudioSource nightSource;
        private AudioSource coastSource;
        private AudioSource streamSource;
        private AudioSource dreadSource;
        private bool built;

        public float DayLevel { get; private set; }
        public float NightLevel { get; private set; }
        public float DreadLevel { get; private set; }
        public bool IsBuilt => built;
        public AudioClip DayClip => dayJungle;
        public AudioClip NightClip => nightJungle;
        public AudioClip CoastClip => coastWind;
        public AudioClip StreamClip => stream;
        public AudioClip DreadClip => dreadLayer;

        private void Awake()
        {
            clock = FindAnyObjectByType<IslandTimeOfDay>();
            var motor = FindAnyObjectByType<LastSignal.Player.ThirdPersonController>();
            if (motor != null) player = motor.transform;
            Build();
        }

        private void Build()
        {
            if (built) return;
            built = true;
            daySource = CreateSource("AMB_Day", dayJungle, 0f, 0f, 0f);
            nightSource = CreateSource("AMB_Night", nightJungle, 0f, 0f, 0f);
            coastSource = CreateWorldSource("AMB_Coast", coastWind, coastAnchor, coastRange);
            streamSource = CreateWorldSource("AMB_Stream", stream, streamAnchor, streamRange);
            dreadSource = CreateSource("AMB_Dread", dreadLayer, 0f, 0f, 0f);
        }

        private AudioSource CreateSource(string name, AudioClip clip, float x, float y,
            float z, bool spatial = false)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            child.transform.localPosition = new Vector3(x, y, z);
            var source = child.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = spatial ? 1f : 0f;
            source.volume = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            if (clip != null) source.Play();
            return source;
        }

        private AudioSource CreateWorldSource(string name, AudioClip clip, Vector3 position,
            float range)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            child.transform.position = position;
            var source = child.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.volume = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 3f;
            source.maxDistance = range;
            if (clip != null) source.Play();
            return source;
        }

        private void Update()
        {
            if (!built) Build();
            if (clock == null) clock = FindAnyObjectByType<IslandTimeOfDay>();
            if (player == null)
            {
                var motor = FindAnyObjectByType<LastSignal.Player.ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }

            float night = clock != null ? clock.NightFactor : 0f;
            float dread = Mathf.Clamp01(IslandTimeOfDay.GlobalDread);
            float duck = Mathf.Lerp(1f, 0.38f, dread);

            DayLevel = Mathf.MoveTowards(DayLevel, dayVolume * (1f - night) * duck,
                Time.deltaTime * 0.8f);
            NightLevel = Mathf.MoveTowards(NightLevel, nightVolume * night * duck,
                Time.deltaTime * 0.8f);
            DreadLevel = Mathf.MoveTowards(DreadLevel, dreadVolume * dread,
                Time.deltaTime * 0.7f);

            if (daySource != null) daySource.volume = DayLevel;
            if (nightSource != null) nightSource.volume = NightLevel;
            if (dreadSource != null) dreadSource.volume = DreadLevel;

            if (player != null)
            {
                if (coastSource != null)
                {
                    float distance = Vector3.Distance(player.position, coastAnchor);
                    coastSource.volume = coastVolume *
                        Mathf.Clamp01(1f - distance / coastRange) * duck;
                }
                if (streamSource != null)
                {
                    float distance = Vector3.Distance(player.position, streamAnchor);
                    streamSource.volume = streamVolume *
                        Mathf.Clamp01(1f - distance / streamRange) * duck;
                }
            }
        }

        public void Configure(AudioClip day, AudioClip night, AudioClip coast, AudioClip streamClip,
            AudioClip frogClip, AudioClip insectClip, AudioClip dreadClip)
        {
            dayJungle = day;
            nightJungle = night;
            coastWind = coast;
            stream = streamClip;
            frogs = frogClip;
            insects = insectClip;
            dreadLayer = dreadClip;
            built = false;
            Build();
        }

        /// <summary>Scene-authoring hook; assigns clips without creating sources.</summary>
        public void ConfigureClips(AudioClip day, AudioClip night, AudioClip coast,
            AudioClip streamClip, AudioClip frogClip, AudioClip insectClip, AudioClip dreadClip)
        {
            dayJungle = day;
            nightJungle = night;
            coastWind = coast;
            stream = streamClip;
            frogs = frogClip;
            insects = insectClip;
            dreadLayer = dreadClip;
        }

        /// <summary>Editor/test hook; assigns the world anchors used by the mix.</summary>
        public void SetAnchors(Vector3 coast, Vector3 streamPoint)
        {
            coastAnchor = coast;
            streamAnchor = streamPoint;
        }
    }
}

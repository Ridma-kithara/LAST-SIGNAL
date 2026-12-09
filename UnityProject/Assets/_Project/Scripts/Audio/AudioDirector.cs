using System;
using System.Collections.Generic;
using LastSignal.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Audio
{
    /// <summary>
    /// Runtime audio owner for the playable build. It loads the original
    /// synthesised score and sound library from Resources, cross-fades the menu
    /// and island beds, and exposes small helpers for UI, Foley and radio cues.
    ///
    /// The clips are original procedural productions built by
    /// <c>UnityProject/Tools/Audio/generate_d18_audio.py</c>. They are not
    /// licensed third-party samples and they are not presented as final voice
    /// performance or a final orchestral soundtrack.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioDirector : MonoBehaviour
    {
        public enum MusicTrack
        {
            None,
            Menu,
            Island,
            Tension,
            Ending
        }

        public enum UiCue
        {
            Click,
            Hover,
            Confirm,
            Back,
            Error,
            Toggle,
            Pause,
            Save,
            Objective,
            Mission
        }

        public static AudioDirector Instance { get; private set; }

        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.34f;
        [SerializeField, Range(0f, 1f)] private float uiVolume = 0.55f;
        [SerializeField, Range(0f, 1f)] private float foleyVolume = 0.75f;
        [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.22f;

        private AudioSource musicA;
        private AudioSource musicB;
        private AudioSource uiSource;
        private AudioSource ambienceSource;
        private AudioSource radioSource;
        private MusicTrack activeMusic = MusicTrack.None;
        private float fade = 1f;
        private bool usingA = true;
        private readonly Dictionary<string, AudioClip> clipCache =
            new Dictionary<string, AudioClip>(StringComparer.Ordinal);
        private readonly System.Random random = new System.Random(0x4C415354);
        private IDisposable audioCueSubscription;

        public MusicTrack ActiveMusic => activeMusic;
        public bool HasMusicSource => musicA != null && musicB != null;
        public float EffectiveMusicVolume => musicVolume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_AudioDirector");
            DontDestroyOnLoad(host);
            host.AddComponent<AudioDirector>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildSources();
            audioCueSubscription = GameEventBus.Subscribe<AudioCueEvent>(OnAudioCue);
            SceneManager.sceneLoaded += OnSceneLoaded;
            if (SceneManager.GetActiveScene().isLoaded) ApplySceneMusic();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            audioCueSubscription?.Dispose();
            audioCueSubscription = null;
            if (Instance == this) Instance = null;
        }

        private void OnAudioCue(AudioCueEvent cue)
        {
            switch (cue.Channel)
            {
                case AudioCue.ChannelUi:
                    if (Enum.TryParse(cue.Cue, true, out UiCue ui))
                        PlayUiInternal(ui);
                    break;
                case AudioCue.ChannelFoley:
                    PlayFoleyInternal(cue.Cue, cue.Volume);
                    break;
                case AudioCue.ChannelFootstep:
                    PlayFootstepInternal(cue.Cue);
                    break;
                case AudioCue.ChannelRadio:
                    PlayRadioInternal(cue.Cue, cue.Volume);
                    break;
                case AudioCue.ChannelOneShot:
                    PlayOneShotInternal(cue.Cue, cue.Volume);
                    break;
            }
        }

        private void PlayFoleyInternal(string name, float volume)
        {
            AudioClip clip = Load("Audio/Foley/FOLEY_" + name);
            if (clip != null) uiSource.PlayOneShot(clip, foleyVolume * volume);
        }

        private void PlayRadioInternal(string name, float volume)
        {
            AudioClip clip = Load("Audio/Radio/" + name);
            if (clip != null)
                radioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private void PlayOneShotInternal(string path, float volume)
        {
            AudioClip clip = Load(path);
            if (clip != null) uiSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private void BuildSources()
        {
            musicA = CreateSource("MUS_A", true);
            musicB = CreateSource("MUS_B", true);
            uiSource = CreateSource("UI_OneShot", false);
            ambienceSource = CreateSource("AMB_Extra", true);
            radioSource = CreateSource("RADIO_OneShot", false);
        }

        private AudioSource CreateSource(string name, bool loop)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.volume = 0f;
            return source;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplySceneMusic();
        }

        private void ApplySceneMusic()
        {
            string scene = SceneManager.GetActiveScene().name;
            if (string.Equals(scene, "MainMenu", StringComparison.Ordinal))
            {
                SetMusic(MusicTrack.Menu);
                PlayAmbience("Audio/Weather/WX_WaveLoop", 0.12f);
            }
            else if (string.Equals(scene, "Island_Phase6", StringComparison.Ordinal) ||
                     string.Equals(scene, "Island_Phase5", StringComparison.Ordinal))
            {
                SetMusic(MusicTrack.Island);
                PlayAmbience("Audio/Weather/WX_WaveLoop", 0.10f);
            }
            else
            {
                SetMusic(MusicTrack.None);
            }
        }

        private void Update()
        {
            if (musicA == null || musicB == null) return;
            fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / 1.4f);
            AudioSource incoming = usingA ? musicA : musicB;
            AudioSource outgoing = usingA ? musicB : musicA;
            incoming.volume = musicVolume * fade;
            outgoing.volume = musicVolume * (1f - fade);
        }

        public void SetMusic(MusicTrack track)
        {
            if (activeMusic == track && HasMusicSource) return;
            activeMusic = track;
            if (track == MusicTrack.None)
            {
                if (musicA != null) musicA.Stop();
                if (musicB != null) musicB.Stop();
                return;
            }
            AudioClip clip = Load("Audio/Music/" + MusicFile(track));
            if (clip == null) return;

            usingA = !usingA;
            AudioSource incoming = usingA ? musicA : musicB;
            AudioSource outgoing = usingA ? musicB : musicA;
            incoming.clip = clip;
            incoming.volume = 0f;
            incoming.Play();
            fade = 0f;
            if (outgoing != null && outgoing.isPlaying)
                outgoing.volume = musicVolume;
        }

        private static string MusicFile(MusicTrack track)
        {
            switch (track)
            {
                case MusicTrack.Menu: return "MUS_Menu";
                case MusicTrack.Island: return "MUS_Island";
                case MusicTrack.Tension: return "MUS_Tension";
                case MusicTrack.Ending: return "MUS_Ending";
                default: return "";
            }
        }

        private void PlayAmbience(string path, float volume)
        {
            if (ambienceSource == null) return;
            AudioClip clip = Load(path);
            if (clip == null) return;
            if (ambienceSource.clip == clip && ambienceSource.isPlaying)
            {
                ambienceSource.volume = volume * ambienceVolume * 4f;
                return;
            }
            ambienceSource.clip = clip;
            ambienceSource.volume = volume * ambienceVolume * 4f;
            ambienceSource.Play();
        }

        public static void PlayUi(UiCue cue)
        {
            if (Instance == null) return;
            Instance.PlayUiInternal(cue);
        }

        private void PlayUiInternal(UiCue cue)
        {
            if (uiSource == null) return;
            AudioClip clip = Load("Audio/UI/UI_" + cue);
            if (clip == null) return;
            uiSource.PlayOneShot(clip, uiVolume);
        }

        public static void PlayFootstep(string surface)
        {
            if (Instance == null) return;
            Instance.PlayFootstepInternal(surface);
        }

        private void PlayFootstepInternal(string surface)
        {
            if (uiSource == null) return;
            string family = string.IsNullOrEmpty(surface) ? "Grass" : surface;
            int count = family == "Grass" ? 4 : family == "Dirt" ? 3 :
                family == "Rock" ? 3 : family == "Wood" ? 2 : 2;
            int index = random.Next(1, count + 1);
            AudioClip clip = Load("Audio/Foley/FOLEY_" + family + "_" + index);
            if (clip == null) return;
            uiSource.PlayOneShot(clip, foleyVolume * 0.42f);
        }

        public static void PlayFoley(string name, float volume = 1f)
        {
            if (Instance == null) return;
            AudioClip clip = Instance.Load("Audio/Foley/FOLEY_" + name);
            if (clip != null)
                Instance.uiSource.PlayOneShot(clip, Instance.foleyVolume * volume);
        }

        public static void PlayRadio(string name, float volume = 1f)
        {
            if (Instance == null || Instance.radioSource == null) return;
            AudioClip clip = Instance.Load("Audio/Radio/" + name);
            if (clip != null) Instance.radioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        public static void PlayOneShot(string resourcePath, float volume = 1f)
        {
            if (Instance == null) return;
            AudioClip clip = Instance.Load(resourcePath);
            if (clip != null) Instance.uiSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        public AudioClip Load(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (clipCache.TryGetValue(resourcePath, out AudioClip cached)) return cached;
            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            clipCache[resourcePath] = clip;
            return clip;
        }

        public void SetVolumes(float music, float ui, float foley)
        {
            musicVolume = Mathf.Clamp01(music);
            uiVolume = Mathf.Clamp01(ui);
            foleyVolume = Mathf.Clamp01(foley);
        }
    }
}

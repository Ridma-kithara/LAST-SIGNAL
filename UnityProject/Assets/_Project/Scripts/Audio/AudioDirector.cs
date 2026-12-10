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

        // Base mix levels. The player-facing Music / SFX / Ambient buses scale
        // these, while Master is applied by AudioListener.volume in
        // AudioBusSettings, so every slider changes the real mix.
        private const float BaseMusic = 0.34f;
        private const float BaseUi = 0.55f;
        private const float BaseFoley = 0.75f;
        private const float BaseAmbience = 0.55f;

        private float musicVolume = BaseMusic;
        private float uiVolume = BaseUi;
        private float foleyVolume = BaseFoley;
        private float ambienceVolume = BaseAmbience;
        private float ambienceLevel = 0.35f;
        private float nextListenerCheck;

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
            AudioBusSettings.Load();
            AudioBusSettings.Changed += ApplyBusVolumes;
            ApplyBusVolumes();
            audioCueSubscription = GameEventBus.Subscribe<AudioCueEvent>(OnAudioCue);
            SceneManager.sceneLoaded += OnSceneLoaded;
            if (SceneManager.GetActiveScene().isLoaded) ApplySceneMusic();
        }

        private void OnDestroy()
        {
            AudioBusSettings.Changed -= ApplyBusVolumes;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            audioCueSubscription?.Dispose();
            audioCueSubscription = null;
            if (Instance == this) Instance = null;
        }

        private void ApplyBusVolumes()
        {
            musicVolume = BaseMusic * AudioBusSettings.MusicVolume;
            uiVolume = BaseUi * AudioBusSettings.SfxVolume;
            foleyVolume = BaseFoley * AudioBusSettings.SfxVolume;
            ambienceVolume = BaseAmbience * AudioBusSettings.AmbientVolume;
            if (ambienceSource != null && ambienceSource.isPlaying)
                ambienceSource.volume = ambienceLevel * ambienceVolume;
            if (musicA != null && musicA.isPlaying && usingA)
                musicA.volume = musicVolume * fade;
            if (musicB != null && musicB.isPlaying && !usingA)
                musicB.volume = musicVolume * fade;
        }

        /// <summary>Read-only view of the live bus levels for tests and the HUD.</summary>
        public float EffectiveAmbienceVolume => ambienceVolume;
        public float EffectiveSfxVolume => foleyVolume;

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
                    PlayFootstepInternal(cue.Cue, cue.Volume);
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
                PlayAmbience("Audio/Weather/WX_WaveLoop", 0.45f);
            }
            else if (string.Equals(scene, "Island_Phase6", StringComparison.Ordinal) ||
                     string.Equals(scene, "Island_Phase5", StringComparison.Ordinal))
            {
                SetMusic(MusicTrack.Island);
                PlayAmbience("Audio/Weather/WX_WaveLoop", 0.32f);
            }
            else
            {
                SetMusic(MusicTrack.None);
            }
        }

        private void Update()
        {
            // The island scenes were authored without a listener. Re-assert one
            // after every scene change and after any camera swap, so music,
            // ambience, footsteps and combat never fall silent again.
            if (Time.unscaledTime >= nextListenerCheck)
            {
                nextListenerCheck = Time.unscaledTime + 2f;
                AudioListenerGuard.EnsureListener();
            }
            if (musicA == null || musicB == null) return;
            fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / 1.4f);
            // Duck the score under authored dialogue and cinematics without
            // stopping it; the island bed resumes as soon as the gate clears.
            float gate = (CinematicGate.Active || DialogueGate.Active) ? 0.45f : 1f;
            AudioSource incoming = usingA ? musicA : musicB;
            AudioSource outgoing = usingA ? musicB : musicA;
            incoming.volume = musicVolume * fade * gate;
            outgoing.volume = musicVolume * (1f - fade) * gate;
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
            ambienceLevel = Mathf.Clamp01(volume);
            ambienceSource.volume = ambienceLevel * ambienceVolume;
            if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;
            ambienceSource.clip = clip;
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

        private void PlayFootstepInternal(string surface, float volume = 1f)
        {
            if (uiSource == null) return;
            string family = string.IsNullOrEmpty(surface) ? "Grass" : surface;
            int count = family == "Grass" ? 4 : family == "Dirt" ? 3 :
                family == "Rock" ? 3 : family == "Wood" ? 2 : 2;
            int index = random.Next(1, count + 1);
            AudioClip clip = Load("Audio/Foley/FOLEY_" + family + "_" + index);
            if (clip == null) return;
            uiSource.PlayOneShot(clip, foleyVolume * 0.42f * Mathf.Clamp01(volume));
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

        /// <summary>
        /// Plays a one-shot at a world position so patrol footsteps, gunshots
        /// and wildlife calls are placed rather than glued to the listener.
        /// </summary>
        public static void PlayWorldOneShot(string resourcePath, Vector3 position,
            float volume = 1f)
        {
            if (Instance == null) return;
            AudioClip clip = Instance.Load(resourcePath);
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, position, Mathf.Clamp01(volume));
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

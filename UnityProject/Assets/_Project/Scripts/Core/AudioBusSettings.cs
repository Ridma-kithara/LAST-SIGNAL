using System;
using UnityEngine;

namespace LastSignal.Core
{
    /// <summary>
    /// Persisted mixer-style volume buses. Master scales the whole listener;
    /// Music, SFX and Ambient are applied by the audio director to its own
    /// sources, so every slider changes the mix that the player actually hears.
    /// Values live in Core so both the settings UI and the audio assembly can
    /// read them without an assembly cycle.
    /// </summary>
    public static class AudioBusSettings
    {
        public const string KeyMaster = "ls.audio.master";
        public const string KeyMusic = "ls.audio.music";
        public const string KeySfx = "ls.audio.sfx";
        public const string KeyAmbient = "ls.audio.ambient";

        public const float DefaultMaster = 0.85f;
        public const float DefaultMusic = 0.80f;
        public const float DefaultSfx = 0.95f;
        public const float DefaultAmbient = 0.75f;

        public static event Action Changed;

        public static float MasterVolume { get; private set; } = DefaultMaster;
        public static float MusicVolume { get; private set; } = DefaultMusic;
        public static float SfxVolume { get; private set; } = DefaultSfx;
        public static float AmbientVolume { get; private set; } = DefaultAmbient;

        private static bool loaded;

        public static void Load()
        {
            if (loaded) return;
            loaded = true;
            MasterVolume = PlayerPrefs.GetFloat(KeyMaster, DefaultMaster);
            MusicVolume = PlayerPrefs.GetFloat(KeyMusic, DefaultMusic);
            SfxVolume = PlayerPrefs.GetFloat(KeySfx, DefaultSfx);
            AmbientVolume = PlayerPrefs.GetFloat(KeyAmbient, DefaultAmbient);
            ApplyMaster();
            Changed?.Invoke();
        }

        public static void SetMaster(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            ApplyMaster();
            PlayerPrefs.SetFloat(KeyMaster, MasterVolume);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void SetMusic(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void SetSfx(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeySfx, SfxVolume);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void SetAmbient(float value)
        {
            AmbientVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyAmbient, AmbientVolume);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void ResetToDefaults()
        {
            MasterVolume = DefaultMaster;
            MusicVolume = DefaultMusic;
            SfxVolume = DefaultSfx;
            AmbientVolume = DefaultAmbient;
            PlayerPrefs.SetFloat(KeyMaster, MasterVolume);
            PlayerPrefs.SetFloat(KeyMusic, MusicVolume);
            PlayerPrefs.SetFloat(KeySfx, SfxVolume);
            PlayerPrefs.SetFloat(KeyAmbient, AmbientVolume);
            PlayerPrefs.Save();
            ApplyMaster();
            Changed?.Invoke();
        }

        private static void ApplyMaster()
        {
            AudioListener.volume = MasterVolume;
        }
    }
}

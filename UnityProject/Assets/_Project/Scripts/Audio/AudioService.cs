using UnityEngine;

namespace LastSignal.Audio
{
    /// <summary>
    /// Minimal audio playback primitive owned by the audio assembly. Mixer and
    /// snapshot authoring remain separate phase-gated work; this service keeps
    /// one-shot radio and ambience cues out of gameplay code.
    /// </summary>
    public static class AudioService
    {
        public static void PlayOneShot(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, Mathf.Clamp01(volume));
        }
    }
}

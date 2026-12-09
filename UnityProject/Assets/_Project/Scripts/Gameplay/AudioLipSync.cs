using System;
using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Lightweight amplitude/spectrum lip sync for Rowan dialogue. It samples
    /// the AudioSource output and maps energy plus a crude spectral centroid to
    /// the shared viseme set, so the same controller works with any dialogue
    /// clip without a baked track.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioLipSync : MonoBehaviour
    {
        [SerializeField] private FacialRigController facial;
        [SerializeField] private float sensitivity = 2.4f;
        [SerializeField] private float smoothing = 14f;
        [SerializeField] private float noiseFloor = 0.015f;

        private AudioSource source;
        private readonly float[] samples = new float[512];
        private float amplitude;
        private float centroid;
        private float silenceTimer;

        public FacialRigController Facial => facial;
        public float Amplitude => amplitude;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            if (facial == null) facial = GetComponent<FacialRigController>();
            if (facial == null) facial = GetComponentInChildren<FacialRigController>(true);
        }

        public void Configure(FacialRigController rig, AudioSource audioSource = null)
        {
            facial = rig;
            source = audioSource != null ? audioSource : GetComponent<AudioSource>();
        }

        public void Play(AudioClip clip, bool loop = false)
        {
            if (source == null) source = GetComponent<AudioSource>();
            if (source == null || clip == null) return;
            source.clip = clip;
            source.loop = loop;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = 1.5f;
            source.maxDistance = 18f;
            source.Play();
        }

        public void Stop()
        {
            if (source != null) source.Stop();
            if (facial != null) facial.SetViseme("Sil", 0f);
            amplitude = 0f;
        }

        /// <summary>Deterministic evaluation used by tests and cutscene tools.</summary>
        public void Evaluate(float energy, float spectralCentroid, float deltaTime)
        {
            if (facial == null) return;
            float target = Mathf.Clamp01((energy - noiseFloor) * sensitivity);
            float step = Mathf.Clamp01(deltaTime * smoothing);
            amplitude = Mathf.Lerp(amplitude, target, step);
            string viseme = ChooseViseme(amplitude, spectralCentroid);
            if (amplitude < 0.02f)
            {
                silenceTimer += deltaTime;
                if (silenceTimer > 0.06f) viseme = "Sil";
            }
            else
            {
                silenceTimer = 0f;
            }
            facial.SetViseme(viseme, Mathf.Max(0.08f, amplitude));
        }

        private static string ChooseViseme(float level, float centroid)
        {
            if (level < 0.08f) return "Sil";
            if (centroid > 0.72f) return level > 0.55f ? "SS" : "ih";
            if (centroid > 0.55f) return level > 0.60f ? "E" : "ih";
            if (centroid < 0.28f) return level > 0.55f ? "oh" : "ou";
            return level > 0.62f ? "aa" : "E";
        }

        private void Update()
        {
            if (source == null || !source.isPlaying)
            {
                if (amplitude > 0.001f) Evaluate(0f, 0.5f, Time.deltaTime);
                return;
            }
            source.GetOutputData(samples, 0);
            float sum = 0f;
            float weighted = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float s = samples[i];
                float a = Mathf.Abs(s);
                sum += a;
                weighted += a * i;
            }
            float energy = sum / samples.Length;
            float centroid = sum > 0.00001f
                ? weighted / (sum * samples.Length)
                : 0.5f;
            Evaluate(energy, centroid, Time.deltaTime);
        }
    }
}

#if UNITY_EDITOR || DEBUG
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// Development-only frame-time probe for the four quality tiers. Activated
    /// explicitly with -perfProbe so a normal player launch is untouched. It
    /// measures the authored spawn view; it is not a worst-case benchmark.
    /// </summary>
    public sealed class PlayerPerfProbe : MonoBehaviour
    {
        private const int WarmupFrames = 60;
        private const int SampleFrames = 300;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-perfProbe") < 0) return;
            var host = new GameObject("PERF_PlayerPerfProbe");
            DontDestroyOnLoad(host);
            host.AddComponent<PlayerPerfProbe>();
        }

        private System.Collections.IEnumerator Start()
        {
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            ApplyRequestedResolution();

            string sceneName = RequestedScene();
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                SceneManager.LoadScene(sceneName);
                yield return null;
            }
            Debug.Log("[PERF] scene=" + sceneName);

            for (int i = 0; i < 30; i++) yield return null;

            for (int tier = 0; tier < QualityTierController.PresetNames.Length; tier++)
            {
                QualityTierController.ApplyQuality(tier);
                Application.targetFrameRate = 1000;
                for (int i = 0; i < WarmupFrames; i++) yield return null;
                var samples = new List<float>(SampleFrames);
                for (int i = 0; i < SampleFrames; i++)
                {
                    yield return null;
                    samples.Add(Time.unscaledDeltaTime * 1000f);
                }
                samples.Sort();
                float average = samples.Average();
                float p95 = samples[Mathf.Clamp(
                    Mathf.CeilToInt(samples.Count * 0.95f) - 1, 0, samples.Count - 1)];
                float worst = samples[samples.Count - 1];
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[PERF] tier={0} screen={1}x{2} frames={3} avgMs={4:F2} p95Ms={5:F2} worstMs={6:F2} fps={7:F1}",
                    QualityTierController.TierName(tier), Screen.width, Screen.height,
                    samples.Count, average, p95, worst, 1000f / average));
            }

            Debug.Log("[PERF] COMPLETE");
            Application.Quit(0);
        }

        private static string RequestedScene()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-perfScene");
            if (index >= 0 && index + 1 < args.Length)
            {
                string requested = args[index + 1];
                if (requested == "Island_Phase4" || requested == "Island_Phase5" ||
                    requested == "Island_Phase6")
                    return requested;
            }
            return "Island_Phase4";
        }

        private static void ApplyRequestedResolution()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-perfRes");
            if (index < 0 || index + 1 >= args.Length) return;
            string value = args[index + 1].ToLowerInvariant();
            string[] parts = value.Split('x');
            if (parts.Length != 2) return;
            if (int.TryParse(parts[0], out int width) &&
                int.TryParse(parts[1], out int height))
                Screen.SetResolution(width, height, false);
        }
    }
}
#endif

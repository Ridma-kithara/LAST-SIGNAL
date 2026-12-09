using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using LastSignal.UI;
using LastSignal.Survival;
using LastSignal.World;
using Debug = UnityEngine.Debug;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// D24 built-player performance probe. Run the shipped player with
    /// <c>-verifyPerf</c> to load the island, warm up, then sample real frame
    /// times for 30 seconds and write a JSON report with the hardware,
    /// resolution, quality tier and frame-time percentiles. It also records a
    /// few engine markers so the report shows where the main-thread time goes.
    /// It measures the release binary itself, not the editor.
    /// </summary>
    public sealed class D24PerformanceProbe : MonoBehaviour
    {
        private const string EvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D24";
        private const float WarmupSeconds = 3f;
        private const float SampleSeconds = 30f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyPerf") < 0)
                return;
            var host = new GameObject("VERIFY_PERF_D24");
            DontDestroyOnLoad(host);
            host.AddComponent<D24PerformanceProbe>();
        }

        private IEnumerator Start()
        {
            Directory.CreateDirectory(EvidenceDir);
            Application.runInBackground = true;

            // Deterministic profiling profile: no vSync cap, explicit tier and
            // resolution, so results can be compared across runs/machines.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 1000;
            int tier = ReadInt("-perfTier", 2);
            QualityTierController.ApplyQuality(tier);
            ApplyRequestedResolution();

            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                SceneManager.LoadScene("Island_Phase6", LoadSceneMode.Single);
                yield return null;
            }

            // The island's own settings apply on scene load, so re-assert the
            // profiling profile afterwards. Measure the renderer, not vSync.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 1000;
            QualityTierController.ApplyQuality(tier);
            ApplyRequestedResolution();
            Application.targetFrameRate = 1000;

            // Optional diagnostic trims isolate CPU cost without changing the
            // shipped game. Only used with an explicit -perfTrim argument.
            string trim = ReadString("-perfTrim");
            if (trim == "wildlife" || trim == "all")
            {
                foreach (var animal in FindObjectsByType<D24WildlifeBehaviour>())
                    Destroy(animal.gameObject);
            }
            if (trim == "cast" || trim == "all")
            {
                foreach (var marker in FindObjectsByType<D23CastMarker>())
                    if (marker != null) Destroy(marker.gameObject);
            }
            if (trim == "ui" || trim == "all")
            {
                foreach (var ui in FindObjectsByType<Phase6UI>())
                    if (ui != null) Destroy(ui.gameObject);
            }
            if (trim == "terrain" || trim == "all")
            {
                foreach (var streamer in FindObjectsByType<D20TerrainStreamer>())
                    if (streamer != null) Destroy(streamer);
            }
            if (trim == "visuals" || trim == "all")
            {
                foreach (var visuals in FindObjectsByType<D20WorldVisuals>())
                    if (visuals != null) Destroy(visuals);
            }
            if (trim == "campaign" || trim == "all")
            {
                foreach (var world in FindObjectsByType<D23CampaignWorld>())
                    if (world != null) Destroy(world);
            }

            // Let streaming, wildlife and the weather settle.
            for (float warm = 0f; warm < WarmupSeconds; warm += Time.unscaledDeltaTime)
                yield return null;

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 1000;

            var samples = new List<float>(4096);
            int frames = 0;
            float longest = 0f;

            var playerLoop = new MarkerSampler(ProfilerCategory.Internal, "PlayerLoop");
            var scripts = new MarkerSampler(ProfilerCategory.Internal,
                "Update.ScriptRunBehaviourUpdate");
            var present = new MarkerSampler(ProfilerCategory.Render,
                "Gfx.WaitForPresentOnGfxThread");
            var canvases = new MarkerSampler(ProfilerCategory.Render,
                "Canvas.SendWillRenderCanvases");

            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.Elapsed.TotalSeconds < SampleSeconds)
            {
                float dt = Time.unscaledDeltaTime;
                if (dt > 0f && dt < 0.5f)
                {
                    samples.Add(dt * 1000f);
                    frames++;
                    if (dt > longest) longest = dt;
                    playerLoop.Sample();
                    scripts.Sample();
                    present.Sample();
                    canvases.Sample();
                }
                yield return null;
            }
            stopwatch.Stop();

            samples.Sort();
            float total = 0f;
            foreach (float value in samples) total += value;
            float average = samples.Count > 0 ? total / samples.Count : 0f;
            float p50 = Percentile(samples, 0.50f);
            float p95 = Percentile(samples, 0.95f);
            float p99 = Percentile(samples, 0.99f);
            float fps = average > 0f ? 1000f / average : 0f;

            int wildlife = FindObjectsByType<D24WildlifeBehaviour>().Length;
            bool playerPresent = D24WildlifeBehaviour.HasPlayer;
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"D24\",\n");
            json.Append("  \"built_player\": true,\n");
            json.Append("  \"scene\": \"Island_Phase6\",\n");
            json.Append("  \"warmup_seconds\": ").Append(WarmupSeconds).Append(",\n");
            json.Append("  \"sample_seconds\": ").Append(SampleSeconds).Append(",\n");
            json.Append("  \"frames\": ").Append(frames).Append(",\n");
            json.Append("  \"average_fps\": ").Append(fps.ToString("F1", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"average_frame_ms\": ").Append(average.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"p50_frame_ms\": ").Append(p50.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"p95_frame_ms\": ").Append(p95.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"p99_frame_ms\": ").Append(p99.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"longest_frame_ms\": ").Append((longest * 1000f).ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"player_loop_ms\": ").Append(playerLoop.AverageMs.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"scripts_update_ms\": ").Append(scripts.AverageMs.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"gfx_wait_present_ms\": ").Append(present.AverageMs.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"canvas_update_ms\": ").Append(canvases.AverageMs.ToString("F2", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"diagnostic_trim\": \"").Append(Escape(trim ?? "none")).Append("\",\n");
            json.Append("  \"wildlife\": ").Append(wildlife).Append(",\n");
            json.Append("  \"player_present\": ").Append(playerPresent ? "true" : "false").Append(",\n");
            json.Append("  \"managed_memory_mb\": ").Append((GC.GetTotalMemory(false) / 1048576f).ToString("F1", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("  \"hardware\": {\n");
            json.Append("    \"os\": \"").Append(Escape(SystemInfo.operatingSystem)).Append("\",\n");
            json.Append("    \"cpu\": \"").Append(Escape(SystemInfo.processorType)).Append("\",\n");
            json.Append("    \"cpu_cores\": ").Append(SystemInfo.processorCount).Append(",\n");
            json.Append("    \"ram_mb\": ").Append(SystemInfo.systemMemorySize).Append(",\n");
            json.Append("    \"gpu\": \"").Append(Escape(SystemInfo.graphicsDeviceName)).Append("\",\n");
            json.Append("    \"gpu_memory_mb\": ").Append(SystemInfo.graphicsMemorySize).Append(",\n");
            json.Append("    \"gpu_api\": \"").Append(Escape(SystemInfo.graphicsDeviceType.ToString())).Append("\"\n");
            json.Append("  },\n");
            json.Append("  \"settings\": {\n");
            json.Append("    \"quality_tier\": ").Append(tier).Append(",\n");
            json.Append("    \"quality_tier_name\": \"")
                .Append(Escape(QualityTierController.TierName(tier))).Append("\",\n");
            json.Append("    \"unity_quality_level\": ")
                .Append(QualitySettings.GetQualityLevel()).Append(",\n");
            json.Append("    \"resolution\": \"").Append(Screen.width).Append('x')
                .Append(Screen.height).Append("\",\n");
            json.Append("    \"fullscreen\": ").Append(Screen.fullScreen ? "true" : "false").Append(",\n");
            json.Append("    \"vSync\": ").Append(QualitySettings.vSyncCount).Append(",\n");
            json.Append("    \"display_refresh_hz\": ")
                .Append(Screen.currentResolution.refreshRateRatio.value
                    .ToString("F1", CultureInfo.InvariantCulture)).Append(",\n");
            json.Append("    \"target_frame_rate\": ").Append(Application.targetFrameRate).Append(",\n");
            json.Append("    \"render_pipeline\": \"")
                .Append(Escape(GraphicsSettings.currentRenderPipeline != null
                    ? GraphicsSettings.currentRenderPipeline.name : "built-in")).Append("\"\n");
            json.Append("  }\n");
            json.Append("}\n");

            string suffix = trim == null ? string.Empty : "_" + trim;
            string path = Path.Combine(EvidenceDir, "D24_PERFORMANCE_" + tier + "_" +
                Screen.width + "x" + Screen.height + suffix + ".json");
            File.WriteAllText(path, json.ToString());
            Debug.Log("[D24-PERF] " + fps.ToString("F1") + " fps avg, p95 " +
                      p95.ToString("F2") + " ms, loop " +
                      playerLoop.AverageMs.ToString("F1") + " ms, scripts " +
                      scripts.AverageMs.ToString("F1") + " ms, " + frames +
                      " frames -> " + path);
            Debug.Log("[D24-PERF] COMPLETE " + path);

            playerLoop.Dispose();
            scripts.Dispose();
            present.Dispose();
            canvases.Dispose();
            Application.Quit(0);
        }

        private sealed class MarkerSampler
        {
            private readonly ProfilerRecorder recorder;
            private double ticks;
            private long samples;

            public MarkerSampler(ProfilerCategory category, string marker)
            {
                recorder = ProfilerRecorder.StartNew(category, marker);
            }

            public double AverageMs => samples > 0 ? ticks / samples / 1000000.0 : -1.0;

            public void Sample()
            {
                if (!recorder.Valid) return;
                ticks += recorder.LastValue;
                samples++;
            }

            public void Dispose() => recorder.Dispose();
        }

        private static string ReadString(string flag)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        private static int ReadInt(string flag, int fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, flag);
            if (index >= 0 && index + 1 < args.Length &&
                int.TryParse(args[index + 1], out int value))
                return value;
            return fallback;
        }

        private static void ApplyRequestedResolution()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-perfRes");
            if (index < 0 || index + 1 >= args.Length) return;
            string[] parts = args[index + 1].ToLowerInvariant().Split('x');
            if (parts.Length != 2) return;
            if (int.TryParse(parts[0], out int width) &&
                int.TryParse(parts[1], out int height))
                Screen.SetResolution(width, height, false);
        }

        private static float Percentile(List<float> sorted, float fraction)
        {
            if (sorted.Count == 0) return 0f;
            int index = Mathf.Clamp(Mathf.FloorToInt(sorted.Count * fraction),
                0, sorted.Count - 1);
            return sorted[index];
        }

        private static string Escape(string value)
        {
            return string.IsNullOrEmpty(value)
                ? string.Empty
                : value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

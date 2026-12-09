using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Development player build for the Phase 5 island. It is deliberately
    /// macOS-only on this machine: Windows and RTX 5050 execution remain part of
    /// final Windows verification, and this report never claims them.
    /// </summary>
    public static class Phase5Build
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string BuildRoot = ProjectRoot + "/Builds/Phase5";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/PHASE_5_BUILD_REPORT.json";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase5.unity",
            "Assets/_Project/Scenes/AssetVerification.unity",
        };

        [MenuItem("LAST SIGNAL/Phase 5 - Build macOS (Development)")]
        public static void BuildMacDevelopment()
        {
            BrandingPlayerSettings.Apply();

            // This editor install only ships the x64 macOS player payload;
            // requesting the ARM64 slice fails to copy UnityPlayer.dylib.
            EditorUserBuildSettings.SetPlatformSettings(
                "OSXUniversal", "Architecture", "x64");
            EditorUserBuildSettings.SetPlatformSettings(
                "StandaloneOSX", "Architecture", "x64");

            string output = BuildRoot + "/macOS/LAST SIGNAL.app";
            Directory.CreateDirectory(Path.GetDirectoryName(output) ?? BuildRoot);

            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development,
            };

            var stopwatch = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            stopwatch.Stop();

            BuildSummary summary = report.summary;
            bool bundleExists = Directory.Exists(output);
            bool dataExists = Directory.Exists(output + "/Contents/Resources/Data");
            string executable = output + "/Contents/MacOS/LAST SIGNAL";
            bool executableExists = File.Exists(executable);

            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"Phase 5\",\n");
            json.Append("  \"target\": \"StandaloneOSX\",\n");
            json.Append("  \"architecture\": \"x86_64\",\n");
            json.Append("  \"development\": true,\n");
            json.Append("  \"result\": \"").Append(summary.result).Append("\",\n");
            json.Append("  \"outputPath\": \"").Append(Escape(output)).Append("\",\n");
            json.Append("  \"totalSizeBytes\": ").Append(summary.totalSize).Append(",\n");
            json.Append("  \"totalTimeSeconds\": ")
                .Append(Math.Round(summary.totalTime.TotalSeconds, 2)).Append(",\n");
            json.Append("  \"totalErrors\": ").Append(summary.totalErrors).Append(",\n");
            json.Append("  \"totalWarnings\": ").Append(summary.totalWarnings).Append(",\n");
            json.Append("  \"wallClockSeconds\": ")
                .Append(Math.Round(stopwatch.Elapsed.TotalSeconds, 2)).Append(",\n");
            json.Append("  \"bundleExists\": ").Append(bundleExists ? "true" : "false").Append(",\n");
            json.Append("  \"dataFolderExists\": ").Append(dataExists ? "true" : "false").Append(",\n");
            json.Append("  \"executableExists\": ").Append(executableExists ? "true" : "false").Append(",\n");
            json.Append("  \"scenes\": [");
            for (int i = 0; i < Scenes.Length; i++)
            {
                if (i > 0) json.Append(", ");
                json.Append('"').Append(Scenes[i]).Append('"');
            }
            json.Append("],\n");
            json.Append("  \"notes\": \"macOS development build only; Windows, RTX 5050 and true-4K profiling are not claimed\"\n");
            json.Append("}\n");

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath) ?? ProjectRoot);
            File.WriteAllText(ReportPath, json.ToString());
            Debug.Log("[PHASE5] Build " + summary.result + " | " +
                      (summary.totalSize / (1024 * 1024)) + " MB | " +
                      Math.Round(summary.totalTime.TotalSeconds, 1) + " s | " + ReportPath);
            if (summary.result != BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        private static string Escape(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

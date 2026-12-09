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
    /// Development player builds for the Phase 4 follow-up. Both macOS and
    /// Windows standalone support modules are installed on this machine, so the
    /// script can produce both. It writes a machine-readable build report and
    /// inspects the produced bundle for the application icon and data files.
    /// </summary>
    public static class Phase4Build
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string BuildRoot = ProjectRoot + "/Builds";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/PHASE_4_FINAL_BUILD_REPORT.json";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase4.unity",
            "Assets/_Project/Scenes/AssetVerification.unity",
        };

        [MenuItem("LAST SIGNAL/Phase 4 - Build macOS (Development)")]
        public static void BuildMacDevelopment()
        {
            Build(BuildTarget.StandaloneOSX,
                BuildRoot + "/macOS/LAST SIGNAL.app", true);
        }

        [MenuItem("LAST SIGNAL/Phase 4 - Build Windows (Development)")]
        public static void BuildWindowsDevelopment()
        {
            Build(BuildTarget.StandaloneWindows64,
                BuildRoot + "/Windows/LAST SIGNAL/LAST SIGNAL.exe", true);
        }

        [MenuItem("LAST SIGNAL/Phase 4 - Build Both (Development)")]
        public static void BuildBoth()
        {
            BrandingPlayerSettings.Apply();
            Build(BuildTarget.StandaloneOSX,
                BuildRoot + "/macOS/LAST SIGNAL.app", true);
            Build(BuildTarget.StandaloneWindows64,
                BuildRoot + "/Windows/LAST SIGNAL/LAST SIGNAL.exe", true);
        }

        private static void Build(BuildTarget target, string output, bool development)
        {
            BrandingPlayerSettings.Apply();
            if (target == BuildTarget.StandaloneOSX)
            {
                // This editor install only ships the x64 macOS player payload;
                // requesting the ARM64 slice fails to copy UnityPlayer.dylib.
                Debug.Log("[ARCH] PlayerSettings=" +
                    PlayerSettings.GetArchitecture(NamedBuildTarget.Standalone) +
                    " OSXUniversal=" + EditorUserBuildSettings.GetPlatformSettings(
                        "OSXUniversal", "Architecture") +
                    " StandaloneOSX=" + EditorUserBuildSettings.GetPlatformSettings(
                        "StandaloneOSX", "Architecture"));
                EditorUserBuildSettings.SetPlatformSettings(
                    "OSXUniversal", "Architecture", "x64");
                EditorUserBuildSettings.SetPlatformSettings(
                    "StandaloneOSX", "Architecture", "x64");
            }
            Directory.CreateDirectory(Path.GetDirectoryName(output) ?? BuildRoot);

            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = target,
                options = development ? BuildOptions.Development : BuildOptions.None,
            };

            var stopwatch = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            stopwatch.Stop();

            BuildSummary summary = report.summary;
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"target\": \"").Append(target).Append("\",\n");
            json.Append("  \"development\": ").Append(development ? "true" : "false").Append(",\n");
            json.Append("  \"result\": \"").Append(summary.result).Append("\",\n");
            json.Append("  \"outputPath\": \"").Append(Escape(output)).Append("\",\n");
            json.Append("  \"totalSizeBytes\": ").Append(summary.totalSize).Append(",\n");
            json.Append("  \"totalTimeSeconds\": ")
                .Append(Math.Round(summary.totalTime.TotalSeconds, 2)).Append(",\n");
            json.Append("  \"totalErrors\": ").Append(summary.totalErrors).Append(",\n");
            json.Append("  \"totalWarnings\": ").Append(summary.totalWarnings).Append(",\n");
            json.Append("  \"scenes\": [");
            for (int i = 0; i < Scenes.Length; i++)
            {
                if (i > 0) json.Append(", ");
                json.Append('"').Append(Scenes[i]).Append('"');
            }
            json.Append("],\n");
            json.Append("  \"wallClockSeconds\": ")
                .Append(Math.Round(stopwatch.Elapsed.TotalSeconds, 2)).Append(",\n");
            json.Append("  \"icon\": {");

            bool first = true;
            if (target == BuildTarget.StandaloneOSX)
            {
                string app = output;
                string plist = app + "/Contents/Info.plist";
                string resources = app + "/Contents/Resources";
                string icns = Path.Combine(resources, "PlayerIcon.icns");
                first = AppendIconField(json, first, "bundleExists", Directory.Exists(app));
                first = AppendIconField(json, first, "infoPlistExists", File.Exists(plist));
                first = AppendIconField(json, first, "playerIconIcnsExists", File.Exists(icns));
                string plistIcon = ReadPlistValue(plist, "CFBundleIconFile");
                first = AppendIconField(json, first, "CFBundleIconFile", plistIcon);
                string dataFolder = app + "/Contents/Resources/Data";
                first = AppendIconField(json, first, "dataFolderExists",
                    Directory.Exists(dataFolder));
            }
            else
            {
                string exe = output;
                string dataFolder = Path.Combine(Path.GetDirectoryName(exe) ?? "", "LAST SIGNAL_Data");
                first = AppendIconField(json, first, "exeExists", File.Exists(exe));
                first = AppendIconField(json, first, "dataFolderExists",
                    Directory.Exists(dataFolder));
                first = AppendIconField(json, first, "unityPlayerExists",
                    File.Exists(Path.Combine(Path.GetDirectoryName(exe) ?? "", "UnityPlayer.dll")));
            }
            json.Append("},\n");
            json.Append("  \"errors\": [");
            bool firstError = true;
            foreach (BuildStep step in report.steps)
            {
                foreach (BuildStepMessage message in step.messages)
                {
                    if (message.type != LogType.Error &&
                        message.type != LogType.Exception) continue;
                    if (!firstError) json.Append(", ");
                    firstError = false;
                    json.Append('"').Append(Escape(message.content)).Append('"');
                }
            }
            json.Append("]\n}\n");

            string reportDir = Path.GetDirectoryName(ReportPath);
            if (!string.IsNullOrEmpty(reportDir)) Directory.CreateDirectory(reportDir);
            string targetReport = ReportPath.Replace(".json",
                "_" + (target == BuildTarget.StandaloneOSX ? "macos" : "windows") + ".json");
            File.WriteAllText(targetReport, json.ToString());
            Debug.Log("[BUILD] " + target + " -> " + summary.result +
                      " in " + Math.Round(stopwatch.Elapsed.TotalSeconds, 1) + "s; report " +
                      targetReport);
        }

        private static bool AppendIconField(StringBuilder json, bool first, string key,
            object value)
        {
            if (!first) json.Append(", ");
            json.Append('"').Append(key).Append("\": ");
            if (value is bool b) json.Append(b ? "true" : "false");
            else json.Append('"').Append(Escape(value?.ToString() ?? "")).Append('"');
            return false;
        }

        private static string ReadPlistValue(string path, string key)
        {
            if (!File.Exists(path)) return "";
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "/usr/bin/plutil",
                        Arguments = "-extract " + key + " raw \"" + path + "\"",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                    },
                };
                process.Start();
                string output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit(5000);
                return output;
            }
            catch (Exception error)
            {
                return "plutil failed: " + error.Message;
            }
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

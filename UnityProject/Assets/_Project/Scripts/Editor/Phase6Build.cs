using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Development player build for the Phase 6 island. macOS-only on this
    /// machine: Windows, RTX 5050 and true-4K profiling are not claimed here.
    /// The build also writes a warning audit so every compiler/player warning can
    /// be reviewed instead of being hidden behind the summary count.
    /// </summary>
    public static class Phase6Build
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string BuildRoot = ProjectRoot + "/Builds/Phase6";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/PHASE_6_BUILD_REPORT.json";
        private const string WarningPath =
            ProjectRoot + "/Documentation/04_Audit/PHASE_6_BUILD_WARNINGS.txt";
        private const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity",
        };

        [MenuItem("LAST SIGNAL/Phase 6 - Build macOS (Development)")]
        public static void BuildMacDevelopment()
        {
            BrandingPlayerSettings.Apply();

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

            int auditedWarnings = 0;
            int auditedErrors = 0;
            var warningLog = new StringBuilder();
            warningLog.AppendLine("PHASE 6 macOS BUILD WARNING AUDIT");
            warningLog.AppendLine("Generated: " + DateTime.UtcNow.ToString("o"));
            warningLog.AppendLine("Result: " + summary.result);
            warningLog.AppendLine("Summary warnings: " + summary.totalWarnings);
            warningLog.AppendLine("Summary errors: " + summary.totalErrors);
            warningLog.AppendLine();
            foreach (BuildStep step in report.steps)
            {
                foreach (BuildStepMessage message in step.messages)
                {
                    if (message.type != LogType.Warning && message.type != LogType.Error)
                        continue;
                    if (message.type == LogType.Warning) auditedWarnings++;
                    else auditedErrors++;
                    warningLog.Append('[').Append(message.type).Append("] ")
                        .Append(step.name).Append(": ")
                        .AppendLine(message.content);
                }
            }
            warningLog.AppendLine();
            warningLog.AppendLine("Audited warning entries: " + auditedWarnings);
            warningLog.AppendLine("Audited error entries: " + auditedErrors);
            Directory.CreateDirectory(Path.GetDirectoryName(WarningPath) ?? ProjectRoot);
            File.WriteAllText(WarningPath, warningLog.ToString());

            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"Phase 6\",\n");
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
            json.Append("  \"auditedWarningEntries\": ").Append(auditedWarnings).Append(",\n");
            json.Append("  \"auditedErrorEntries\": ").Append(auditedErrors).Append(",\n");
            json.Append("  \"wallClockSeconds\": ")
                .Append(Math.Round(stopwatch.Elapsed.TotalSeconds, 2)).Append(",\n");
            json.Append("  \"bundleExists\": ").Append(bundleExists ? "true" : "false").Append(",\n");
            json.Append("  \"dataFolderExists\": ").Append(dataExists ? "true" : "false").Append(",\n");
            json.Append("  \"executableExists\": ").Append(executableExists ? "true" : "false").Append(",\n");
            json.Append("  \"scene\": \"").Append(ScenePath).Append("\",\n");
            json.Append("  \"sceneSha256\": \"").Append(Sha256(ScenePath)).Append("\",\n");
            json.Append("  \"scenes\": [");
            for (int i = 0; i < Scenes.Length; i++)
            {
                if (i > 0) json.Append(", ");
                json.Append('"').Append(Scenes[i]).Append('"');
            }
            json.Append("],\n");
            json.Append("  \"notes\": \"macOS x86_64 development build only; Windows, RTX 5050 and true-4K profiling are not claimed\"\n");
            json.Append("}\n");

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath) ?? ProjectRoot);
            File.WriteAllText(ReportPath, json.ToString());
            Debug.Log("[PHASE6] Build " + summary.result + " | " +
                      (summary.totalSize / (1024 * 1024)) + " MB | " +
                      Math.Round(summary.totalTime.TotalSeconds, 1) + " s | warnings=" +
                      summary.totalWarnings + " audited=" + auditedWarnings + " | " + ReportPath);
            if (summary.result != BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        private static string Sha256(string assetPath)
        {
            string full = Path.Combine(ProjectRoot, "UnityProject", assetPath);
            if (!File.Exists(full)) return "";
            using (var stream = File.OpenRead(full))
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(stream);
                var text = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) text.Append(b.ToString("x2"));
                return text.ToString();
            }
        }

        private static string Escape(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

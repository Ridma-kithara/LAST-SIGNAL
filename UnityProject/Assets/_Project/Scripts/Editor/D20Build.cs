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
    /// D20 macOS development build. It writes to Builds/D20 so the D19 build is
    /// preserved, and records its own report under Evidence/P01 instead of
    /// overwriting the Phase 6 build report.
    /// </summary>
    public static class D20Build
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string BuildRoot = ProjectRoot + "/Builds/D20";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/Evidence/P01/D20_BUILD_REPORT.json";
        private const string WarningPath =
            ProjectRoot + "/Documentation/04_Audit/Evidence/P01/D20_BUILD_WARNINGS.txt";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity",
        };

        [MenuItem("LAST SIGNAL/D20 - Build macOS (Development)")]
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
            bool executableExists = File.Exists(output + "/Contents/MacOS/LAST SIGNAL");

            int auditedWarnings = 0;
            int auditedErrors = 0;
            var warningLog = new StringBuilder();
            warningLog.AppendLine("D20 macOS BUILD WARNING AUDIT");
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
            File.WriteAllText(WarningPath, warningLog.ToString());

            long size = 0;
            if (bundleExists)
            {
                try
                {
                    string[] files = Directory.GetFiles(output, "*", SearchOption.AllDirectories);
                    for (int i = 0; i < files.Length; i++) size += new FileInfo(files[i]).Length;
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[D20BUILD] size scan failed: " + exception.Message);
                }
            }

            var json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"milestone\": \"D20\",");
            json.AppendLine("  \"generatedUtc\": \"" + DateTime.UtcNow.ToString("o") + "\",");
            json.AppendLine("  \"result\": \"" + summary.result + "\",");
            json.AppendLine("  \"target\": \"StandaloneOSX x64 (development)\",");
            json.AppendLine("  \"output\": \"" + output.Replace("\\", "/") + "\",");
            json.AppendLine("  \"bundleExists\": " + (bundleExists ? "true" : "false") + ",");
            json.AppendLine("  \"executableExists\": " + (executableExists ? "true" : "false") + ",");
            json.AppendLine("  \"totalErrors\": " + summary.totalErrors + ",");
            json.AppendLine("  \"totalWarnings\": " + summary.totalWarnings + ",");
            json.AppendLine("  \"auditedErrors\": " + auditedErrors + ",");
            json.AppendLine("  \"auditedWarnings\": " + auditedWarnings + ",");
            json.AppendLine("  \"totalSizeBytes\": " + size + ",");
            json.AppendLine("  \"elapsedSeconds\": " + stopwatch.Elapsed.TotalSeconds.ToString("F1"));
            json.AppendLine("}");
            File.WriteAllText(ReportPath, json.ToString());

            Debug.Log("[D20BUILD] result=" + summary.result +
                      " errors=" + summary.totalErrors +
                      " warnings=" + summary.totalWarnings +
                      " bundle=" + bundleExists +
                      " executable=" + executableExists +
                      " sizeBytes=" + size +
                      " output=" + output);
        }
    }
}

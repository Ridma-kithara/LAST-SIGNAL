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
    /// D23 build. Keeps every platform in its own folder under the release root
    /// so a D23 player can never be mistaken for the D22 baseline. This host can
    /// execute the macOS Intel build and the macOS Apple Silicon IL2CPP build;
    /// the Windows target is authored but runtime verification needs external
    /// hardware, which the D23 report states explicitly.
    /// </summary>
    public static class D23Build
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        public const string ReleaseRoot = "/Users/ridma/Games/LAST_SIGNAL_BUILDS/D23";
        public const string EvidenceDir =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D23";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity"
        };

        [MenuItem("LAST SIGNAL/D23 - Build macOS Intel")]
        public static void BuildMacIntel()
        {
            BuildMac("Intel", "x64", "LAST_SIGNAL_D23_macOS_Intel.app");
        }

        [MenuItem("LAST SIGNAL/D23 - Build macOS Apple Silicon")]
        public static void BuildMacAppleSilicon()
        {
            var target = NamedBuildTarget.Standalone;
            ScriptingImplementation previous = PlayerSettings.GetScriptingBackend(target);
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            try
            {
                BuildMac("AppleSilicon", "ARM64",
                    "LAST_SIGNAL_D23_macOS_AppleSilicon.app");
            }
            finally
            {
                PlayerSettings.SetScriptingBackend(target, previous);
            }
        }

        [MenuItem("LAST SIGNAL/D23 - Build Windows x64")]
        public static void BuildWindows()
        {
            BrandingPlayerSettings.Apply();
            string folder = ReleaseRoot + "/Windows/LAST_SIGNAL_D23_Windows_x64";
            Directory.CreateDirectory(folder);
            string output = folder + "/LAST SIGNAL.exe";
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };
            BuildAndReport("Windows", "x64", output, options,
                () => File.Exists(output) &&
                      Directory.Exists(folder + "/LAST SIGNAL_Data"));
        }

        private static void BuildMac(string platform, string architecture, string appName)
        {
            BrandingPlayerSettings.Apply();
            EditorUserBuildSettings.SetPlatformSettings(
                "OSXUniversal", "Architecture", architecture);
            EditorUserBuildSettings.SetPlatformSettings(
                "StandaloneOSX", "Architecture", architecture);

            string folder = ReleaseRoot + "/macOS/" + platform;
            Directory.CreateDirectory(folder);
            string output = folder + "/" + appName;
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            };
            BuildAndReport("macOS " + platform, architecture, output, options,
                () => Directory.Exists(output) &&
                      File.Exists(output + "/Contents/MacOS/LAST SIGNAL"));
        }

        private static void BuildAndReport(string platform, string architecture,
            string output, BuildPlayerOptions options, Func<bool> exists)
        {
            Directory.CreateDirectory(EvidenceDir);
            var stopwatch = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            stopwatch.Stop();
            bool built = report.summary.result == BuildResult.Succeeded && exists();
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"D23\",\n");
            json.Append("  \"platform\": \"").Append(platform).Append("\",\n");
            json.Append("  \"architecture\": \"").Append(architecture).Append("\",\n");
            json.Append("  \"output\": \"").Append(output.Replace("\\", "\\\\"))
                .Append("\",\n");
            json.Append("  \"result\": \"").Append(built ? "SUCCESS" : "FAILED")
                .Append("\",\n");
            json.Append("  \"errors\": ").Append(report.summary.totalErrors).Append(",\n");
            json.Append("  \"warnings\": ").Append(report.summary.totalWarnings).Append(",\n");
            json.Append("  \"size_bytes\": ").Append(report.summary.totalSize).Append(",\n");
            json.Append("  \"seconds\": ").Append(stopwatch.Elapsed.TotalSeconds
                .ToString("F1")).Append(",\n");
            json.Append("  \"runtime_tested\": ").Append(
                platform == "macOS Intel" ? "true" : "false").Append("\n");
            json.Append("}");
            string safe = platform.Replace(' ', '_');
            File.WriteAllText(EvidenceDir + "/D23_BUILD_" + safe + ".json", json.ToString());
            Debug.Log("[D23-BUILD] " + platform + " " + (built ? "SUCCESS" : "FAILED") +
                      " errors=" + report.summary.totalErrors);
            if (!built)
                throw new InvalidOperationException("D23 build failed for " + platform);
        }
    }
}

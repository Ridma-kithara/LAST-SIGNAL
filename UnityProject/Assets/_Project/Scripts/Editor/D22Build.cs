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
    /// D22 multi-platform build. Each platform writes to its own folder under
    /// the owner-requested release root, so an Intel, Apple Silicon and Windows
    /// build can never be confused with one another. Every build records its
    /// own report; no platform is reported as successful unless the player
    /// executable and data folder actually exist.
    /// </summary>
    public static class D22Build
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        public const string ReleaseRoot = "/Users/ridma/Games/LAST_SIGNAL_BUILDS";
        public const string EvidenceDir =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D22";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity",
        };

        [MenuItem("LAST SIGNAL/D22 - Build All Platforms")]
        public static void BuildAll()
        {
            BuildMacIntel();
            BuildMacAppleSilicon();
            BuildWindows();
            WriteReadme();
        }

        [MenuItem("LAST SIGNAL/D22 - Build macOS Intel (x64)")]
        public static void BuildMacIntel()
        {
            BuildMac("Intel", "x64", "LAST_SIGNAL_D22_macOS_Intel.app");
        }

        [MenuItem("LAST SIGNAL/D22 - Build macOS Apple Silicon (ARM64)")]
        public static void BuildMacAppleSilicon()
        {
            // This Unity install ships the ARM64 IL2CPP development player but
            // not the ARM64 Mono one. Build ARM64 through IL2CPP and restore the
            // project's Mono backend afterwards so the other targets are
            // unaffected. The report records the backend actually used.
            var target = NamedBuildTarget.Standalone;
            ScriptingImplementation previous = PlayerSettings.GetScriptingBackend(target);
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            try
            {
                BuildMac("AppleSilicon", "ARM64", "LAST_SIGNAL_D22_macOS_AppleSilicon.app");
            }
            finally
            {
                PlayerSettings.SetScriptingBackend(target, previous);
            }
        }

        [MenuItem("LAST SIGNAL/D22 - Build Windows x64")]
        public static void BuildWindows()
        {
            BrandingPlayerSettings.Apply();
            string folder = ReleaseRoot + "/Windows/LAST_SIGNAL_D22_Windows_x64";
            Directory.CreateDirectory(folder);
            string output = folder + "/LAST SIGNAL.exe";

            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development,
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
                options = BuildOptions.Development,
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

            BuildSummary summary = report.summary;
            bool present = exists();
            long size = 0;
            try
            {
                string root = output;
                if (File.Exists(output)) root = Path.GetDirectoryName(output) ?? output;
                string[] files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
                for (int i = 0; i < files.Length; i++) size += new FileInfo(files[i]).Length;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[D22BUILD] size scan failed: " + exception.Message);
            }

            var json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"milestone\": \"D22\",");
            json.AppendLine("  \"platform\": \"" + platform + "\",");
            json.AppendLine("  \"architecture\": \"" + architecture + "\",");
            json.AppendLine("  \"scriptingBackend\": \"" +
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone) + "\",");
            json.AppendLine("  \"generatedUtc\": \"" + DateTime.UtcNow.ToString("o") + "\",");
            json.AppendLine("  \"result\": \"" + summary.result + "\",");
            json.AppendLine("  \"output\": \"" + output.Replace("\\", "/") + "\",");
            json.AppendLine("  \"playerPresent\": " + (present ? "true" : "false") + ",");
            json.AppendLine("  \"totalErrors\": " + summary.totalErrors + ",");
            json.AppendLine("  \"totalWarnings\": " + summary.totalWarnings + ",");
            json.AppendLine("  \"totalSizeBytes\": " + size + ",");
            json.AppendLine("  \"elapsedSeconds\": " + stopwatch.Elapsed.TotalSeconds.ToString("F1"));
            json.AppendLine("}");

            string safe = platform.Replace(' ', '_');
            string reportPath = EvidenceDir + "/D22_BUILD_" + safe + ".json";
            File.WriteAllText(reportPath, json.ToString());

            Debug.Log("[D22BUILD] platform=" + platform + " arch=" + architecture +
                      " result=" + summary.result +
                      " errors=" + summary.totalErrors +
                      " warnings=" + summary.totalWarnings +
                      " present=" + present +
                      " sizeBytes=" + size +
                      " output=" + output);
        }

        [MenuItem("LAST SIGNAL/D22 - Write Release README")]
        public static void WriteReadme()
        {
            Directory.CreateDirectory(ReleaseRoot + "/README");
            Directory.CreateDirectory(ReleaseRoot + "/Reports");
            Directory.CreateDirectory(ReleaseRoot + "/Screenshots");
            Directory.CreateDirectory(ReleaseRoot + "/Videos");
            Directory.CreateDirectory(ReleaseRoot + "/Checksums");

            string readme =
                "LAST SIGNAL - D22 RELEASE BUILDS\n" +
                "================================\n\n" +
                "Studio: RK VANTAGE GAMES / NEXUS FORGE\n" +
                "Engine: Unity 6 URP " + Application.unityVersion + "\n" +
                "Built: " + DateTime.UtcNow.ToString("u") + "\n\n" +
                "FOLDERS\n" +
                "  macOS/Intel          LAST_SIGNAL_D22_macOS_Intel.app (x86_64)\n" +
                "  macOS/AppleSilicon   LAST_SIGNAL_D22_macOS_AppleSilicon.app (ARM64)\n" +
                "  Windows              LAST_SIGNAL_D22_Windows_x64/LAST SIGNAL.exe\n\n" +
                "HOW TO PLAY (macOS)\n" +
                "  1. Open the .app for your Mac's architecture.\n" +
                "  2. If macOS blocks an unsigned development build, right-click the\n" +
                "     .app and choose Open, or allow it in System Settings > Privacy\n" +
                "     & Security. The build is not code-signed or notarised.\n" +
                "  3. Choose NEW GAME or CONTINUE. Settings > Graphics Options changes\n" +
                "     render scale, texture quality, shadows, anti-aliasing, V-Sync,\n" +
                "     post-processing, motion blur and depth of field.\n\n" +
                "HOW TO PLAY (Windows)\n" +
                "  1. Copy the whole LAST_SIGNAL_D22_Windows_x64 folder to the PC.\n" +
                "  2. Run LAST SIGNAL.exe. Keep the _Data folder beside the .exe.\n" +
                "  3. Microsoft Visual C++ 2015-2022 x64 runtime must be installed.\n\n" +
                "SAVES AND LOGS\n" +
                "  Unity stores saves and PlayerPrefs in the platform's standard\n" +
                "  per-user application data location for company/product name.\n" +
                "  Use -logFile <path> on launch to capture a log.\n\n" +
                "KNOWN LIMITATIONS\n" +
                "  - Development builds, not signed release masters.\n" +
                "  - Apple Silicon and Windows runtime testing require that hardware.\n" +
                "  - Campaign acts II-V, the full cast, wildlife and C03-C10/C15-C18\n" +
                "    remain incomplete; see the D22 reports.\n\n" +
                "EVIDENCE\n" +
                "  Reports, checksums and captures are under this release root and in\n" +
                "  LAST_SIGNAL/Documentation/04_Audit/Evidence/D22.\n";
            File.WriteAllText(ReleaseRoot + "/README/README.txt", readme);
            File.WriteAllText(ReleaseRoot + "/README/D22_PLATFORM_README.txt", readme);
        }
    }
}

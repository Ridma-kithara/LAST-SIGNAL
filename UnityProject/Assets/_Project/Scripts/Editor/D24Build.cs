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
    /// D24 release build. Produces fresh, non-development players from the
    /// actual D24 project:
    ///   macOS Intel x86_64  -> D24/macOS/Intel/LAST SIGNAL.app
    ///   Windows x64 (Mono)  -> D24/Windows/x64/LAST SIGNAL.exe (+ data)
    ///   macOS Apple Silicon -> D24/macOS/AppleSilicon/LAST SIGNAL.app (IL2CPP)
    /// and a distributable Windows ZIP under D24/Packages.
    /// The built-player verification code ships in every build so the release
    /// binary itself can be exercised with -verifyD24 / -verifyD23.
    /// </summary>
    public static class D24Build
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        public const string ReleaseRoot = "/Users/ridma/Games/LAST_SIGNAL_BUILDS/D24";
        public const string EvidenceDir =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D24";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity"
        };

        [MenuItem("LAST SIGNAL/D24 - Build All Platforms")]
        public static void BuildAll()
        {
            BuildWindows();
            BuildMacIntel();
            BuildMacAppleSilicon();
            PackageWindows();
        }

        [MenuItem("LAST SIGNAL/D24 - Build macOS Intel")]
        public static void BuildMacIntel()
        {
            SetBackend(ScriptingImplementation.Mono2x);
            BuildMac("Intel", "x64", "LAST SIGNAL.app", ScriptingImplementation.Mono2x);
        }

        [MenuItem("LAST SIGNAL/D24 - Build macOS Apple Silicon")]
        public static void BuildMacAppleSilicon()
        {
            SetBackend(ScriptingImplementation.IL2CPP);
            try
            {
                BuildMac("AppleSilicon.noindex", "ARM64", "LAST SIGNAL.app",
                    ScriptingImplementation.IL2CPP);
            }
            finally
            {
                SetBackend(ScriptingImplementation.Mono2x);
            }
        }

        [MenuItem("LAST SIGNAL/D24 - Build Windows x64")]
        public static void BuildWindows()
        {
            SetBackend(ScriptingImplementation.Mono2x);
            BrandingPlayerSettings.Apply();
            string folder = ReleaseRoot + "/Windows/x64";
            Directory.CreateDirectory(folder);
            string output = folder + "/LAST SIGNAL.exe";
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildAndReport("Windows x64", "x64", output, options,
                () => File.Exists(output) &&
                      File.Exists(folder + "/UnityPlayer.dll") &&
                      Directory.Exists(folder + "/LAST SIGNAL_Data") &&
                      File.Exists(folder + "/LAST SIGNAL_Data/globalgamemanagers"),
                runtimeTested: false);
        }

        private static void BuildMac(string platform, string architecture, string appName,
            ScriptingImplementation backend)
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
                options = BuildOptions.None
            };
            BuildAndReport("macOS " + platform + " (" + backend + ")", architecture,
                output, options,
                () => Directory.Exists(output) &&
                      File.Exists(output + "/Contents/MacOS/LAST SIGNAL"),
                runtimeTested: platform == "Intel");
        }

        private static void SetBackend(ScriptingImplementation backend)
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, backend);
        }

        private static void BuildAndReport(string platform, string architecture,
            string output, BuildPlayerOptions options, Func<bool> exists,
            bool runtimeTested)
        {
            Directory.CreateDirectory(EvidenceDir);
            var stopwatch = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            stopwatch.Stop();
            bool built = report.summary.result == BuildResult.Succeeded && exists();
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"D24\",\n");
            json.Append("  \"platform\": \"").Append(platform).Append("\",\n");
            json.Append("  \"architecture\": \"").Append(architecture).Append("\",\n");
            json.Append("  \"configuration\": \"release\",\n");
            json.Append("  \"output\": \"").Append(output.Replace("\\", "\\\\"))
                .Append("\",\n");
            json.Append("  \"result\": \"").Append(built ? "SUCCESS" : "FAILED")
                .Append("\",\n");
            json.Append("  \"errors\": ").Append(report.summary.totalErrors).Append(",\n");
            json.Append("  \"warnings\": ").Append(report.summary.totalWarnings).Append(",\n");
            json.Append("  \"size_bytes\": ").Append(report.summary.totalSize).Append(",\n");
            json.Append("  \"seconds\": ").Append(stopwatch.Elapsed.TotalSeconds
                .ToString("F1")).Append(",\n");
            json.Append("  \"runtime_tested_on_host\": ").Append(
                runtimeTested ? "true" : "false").Append("\n");
            json.Append("}");
            string safe = platform.Replace(' ', '_').Replace("(", "").Replace(")", "");
            File.WriteAllText(EvidenceDir + "/D24_BUILD_" + safe + ".json",
                json.ToString());
            Debug.Log("[D24-BUILD] " + platform + " " + (built ? "SUCCESS" : "FAILED") +
                      " errors=" + report.summary.totalErrors + " warnings=" +
                      report.summary.totalWarnings);
            if (!built)
                throw new InvalidOperationException("D24 build failed for " + platform);
        }

        [MenuItem("LAST SIGNAL/D24 - Package Windows ZIP")]
        public static void PackageWindowsMenu()
        {
            PackageWindows();
        }

        private static void PackageWindows()
        {
            string windows = ReleaseRoot + "/Windows/x64";
            string packages = ReleaseRoot + "/Packages";
            Directory.CreateDirectory(packages);
            string zip = packages + "/LAST_SIGNAL_D24_Windows_x64.zip";
            string staging = packages + "/staging/LAST SIGNAL";
            if (Directory.Exists(packages + "/staging"))
                Directory.Delete(packages + "/staging", true);
            Directory.CreateDirectory(staging);
            CopyDirectory(windows, staging);

            if (File.Exists(zip)) File.Delete(zip);
            var start = new ProcessStartInfo
            {
                FileName = "/usr/bin/ditto",
                Arguments = "-c -k --norsrc --noextattr --noacl --keepParent \"" +
                            staging + "\" \"" + zip + "\"",
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };
            using (Process process = Process.Start(start))
            {
                process.WaitForExit();
                string error = process.StandardError.ReadToEnd();
                Debug.Log("[D24-BUILD] Windows ZIP " +
                          (process.ExitCode == 0 ? "created" : "FAILED") +
                          (string.IsNullOrEmpty(error) ? "" : " " + error));
            }
            Directory.Delete(packages + "/staging", true);
        }

        private static void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);
            foreach (string file in Directory.GetFiles(source))
                File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
            foreach (string directory in Directory.GetDirectories(source))
                CopyDirectory(directory, Path.Combine(destination,
                    Path.GetFileName(directory)));
        }
    }
}

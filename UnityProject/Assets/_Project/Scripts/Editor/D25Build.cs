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
    /// D25 release build. Produces fresh, non-development players from the D25
    /// project into the consolidated project tree (not the retired staging
    /// root):
    ///   macOS Intel x86_64  -> Builds/macOS/Intel/LAST SIGNAL.app
    ///   macOS Apple Silicon -> Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app
    ///   Windows x64 (Mono)  -> Builds/Windows/x64/LAST SIGNAL.exe (+ data)
    /// and a distributable Windows ZIP under Builds/Release.
    ///
    /// D24 players are archived before this runs; the D25 Intel app is the only
    /// LAST SIGNAL application bundle that Spotlight is meant to return.
    /// The built-player verification code ships in every build so the release
    /// binary itself can be exercised with -verifyD25 / -verifyD23 / -verifyD24.
    /// </summary>
    public static class D25Build
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        public const string ReleaseRoot = ProjectRoot + "/Builds";
        public const string EvidenceDir =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D25";

        private static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Island_Phase6.unity",
            "Assets/_Project/Scenes/AssetVerification.unity"
        };

        [MenuItem("LAST SIGNAL/D25 - Build All Platforms")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(EvidenceDir);
            BuildWindows();
            BuildMacIntel();
            BuildMacAppleSilicon();
            PackageWindows();
            WriteBuildNotes();
        }

        [MenuItem("LAST SIGNAL/D25 - Build macOS Intel")]
        public static void BuildMacIntel()
        {
            SetBackend(ScriptingImplementation.Mono2x);
            BuildMac("Intel", "x64", "LAST SIGNAL.app", ScriptingImplementation.Mono2x);
        }

        [MenuItem("LAST SIGNAL/D25 - Build macOS Apple Silicon")]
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

        [MenuItem("LAST SIGNAL/D25 - Build Windows x64")]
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
                runtimeTested: false);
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
            json.Append("  \"phase\": \"D25\",\n");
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
            File.WriteAllText(EvidenceDir + "/D25_BUILD_" + safe + ".json",
                json.ToString());
            Debug.Log("[D25-BUILD] " + platform + " " + (built ? "SUCCESS" : "FAILED") +
                      " errors=" + report.summary.totalErrors + " warnings=" +
                      report.summary.totalWarnings);
            if (!built)
                throw new InvalidOperationException("D25 build failed for " + platform);
        }

        [MenuItem("LAST SIGNAL/D25 - Package Windows ZIP")]
        public static void PackageWindowsMenu()
        {
            PackageWindows();
        }

        private static void PackageWindows()
        {
            string windows = ReleaseRoot + "/Windows/x64";
            string release = ReleaseRoot + "/Release";
            Directory.CreateDirectory(release);
            string zip = release + "/LAST_SIGNAL_D25_Windows_x64.zip";
            string staging = release + "/staging/LAST SIGNAL";
            if (Directory.Exists(release + "/staging"))
                Directory.Delete(release + "/staging", true);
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
                Debug.Log("[D25-BUILD] Windows ZIP " +
                          (process.ExitCode == 0 ? "created" : "FAILED") +
                          (string.IsNullOrEmpty(error) ? "" : " " + error));
            }
            Directory.Delete(release + "/staging", true);
        }

        private static void WriteBuildNotes()
        {
            string release = ReleaseRoot + "/Release";
            Directory.CreateDirectory(release);
            var notes = new StringBuilder();
            notes.AppendLine("# LAST SIGNAL — D25 build notes");
            notes.AppendLine();
            notes.AppendLine("**Built:** " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                             " (host time)");
            notes.AppendLine("**Engine:** Unity 6000.6.7f1, URP");
            notes.AppendLine("**Configuration:** release (no development build)");
            notes.AppendLine();
            notes.AppendLine("## Outputs");
            notes.AppendLine();
            notes.AppendLine("| Platform | Path | Runtime tested on this host |");
            notes.AppendLine("|---|---|---|");
            notes.AppendLine("| macOS Intel x86_64 | `Builds/macOS/Intel/LAST SIGNAL.app` | yes — launched after build, see `D25_RUNTIME_INTEL.json` |");
            notes.AppendLine("| macOS Apple Silicon ARM64 | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | no |");
            notes.AppendLine("| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` | no |");
            notes.AppendLine("| Windows package | `Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip` | no |");
            notes.AppendLine();
            notes.AppendLine("Windows and Apple Silicon were built and manifest-verified but " +
                             "never launched: there is no Windows or Apple Silicon host in " +
                             "this environment. They are not claimed as runtime-tested.");
            notes.AppendLine();
            notes.AppendLine("## Verification commands shipped in the player");
            notes.AppendLine();
            notes.AppendLine("```");
            notes.AppendLine("./\"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL\" -verifyD25");
            notes.AppendLine("./\"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL\" -verifyD23");
            notes.AppendLine("./\"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL\" -verifyD24");
            notes.AppendLine("```");
            notes.AppendLine();
            notes.AppendLine("Signing: the macOS builds are unsigned and not notarised. " +
                             "No certificate or owner approval is available here.");
            File.WriteAllText(release + "/BUILD_NOTES_D25.md", notes.ToString());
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

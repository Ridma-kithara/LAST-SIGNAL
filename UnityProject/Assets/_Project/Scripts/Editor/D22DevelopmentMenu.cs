using System.IO;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Development-only D22 reference and visual QA menu. It links the audits
    /// and captures to the developer, and can rerun the baseline audit, the URP
    /// renderer setup and the multi-platform build. Nothing here is exposed to
    /// the shipped player or its UI.
    /// </summary>
    public static class D22DevelopmentMenu
    {
        private const string AuditRoot =
            D22Build.ProjectRoot + "/Documentation/04_Audit";
        private const string EvidenceRoot =
            D22Build.ProjectRoot + "/Documentation/04_Audit/Evidence/D22";

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Reference Analysis", priority = 1)]
        public static void OpenReferenceAnalysis()
        {
            Reveal(AuditRoot + "/D22_ALAN_WAKE_REFERENCE_ANALYSIS_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Visual Comparison", priority = 2)]
        public static void OpenVisualComparison()
        {
            Reveal(AuditRoot + "/D22_VISUAL_COMPARISON_REPORT_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Character Coverage", priority = 3)]
        public static void OpenCharacterCoverage()
        {
            Reveal(AuditRoot + "/D22_CHARACTER_COVERAGE_REGISTER_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Animal Coverage", priority = 4)]
        public static void OpenAnimalCoverage()
        {
            Reveal(AuditRoot + "/D22_ANIMAL_COVERAGE_REGISTER_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Object Coverage", priority = 5)]
        public static void OpenObjectCoverage()
        {
            Reveal(AuditRoot + "/D22_STORY_OBJECT_COVERAGE_REGISTER_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Cinematic Coverage", priority = 6)]
        public static void OpenCinematicCoverage()
        {
            Reveal(AuditRoot + "/D22_CINEMATIC_AND_ENDING_COVERAGE_REPORT_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Graphics Performance", priority = 7)]
        public static void OpenGraphicsPerformance()
        {
            Reveal(AuditRoot + "/D22_GRAPHICS_AND_PERFORMANCE_REPORT_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Platform Build Report", priority = 8)]
        public static void OpenPlatformBuildReport()
        {
            Reveal(AuditRoot + "/D22_PLATFORM_BUILD_REPORT_v1.0.md");
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Visual QA Captures", priority = 20)]
        public static void OpenCaptures()
        {
            Reveal(EvidenceRoot);
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Open Release Builds", priority = 21)]
        public static void OpenReleaseBuilds()
        {
            Reveal(D22Build.ReleaseRoot);
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Run Baseline Audit", priority = 40)]
        public static void RunBaselineAudit()
        {
            D22BaselineAudit.Run();
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Configure URP Renderer", priority = 41)]
        public static void ConfigureRenderer()
        {
            D22RendererSetup.Configure();
        }

        [MenuItem("LAST SIGNAL/D22 Reference & Visual QA/Build All Platforms", priority = 42)]
        public static void BuildAllPlatforms()
        {
            D22Build.BuildAll();
        }

        private static void Reveal(string path)
        {
            if (!File.Exists(path) && !Directory.Exists(path))
            {
                Debug.LogWarning("[D22QA] not found yet: " + path);
                return;
            }
            EditorUtility.RevealInFinder(path);
        }
    }
}

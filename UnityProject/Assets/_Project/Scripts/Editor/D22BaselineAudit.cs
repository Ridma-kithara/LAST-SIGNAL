using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Debug = UnityEngine.Debug;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// D22 baseline audit. It records the actual engine, render pipeline,
    /// quality settings, available build targets and content inventory before
    /// any D22 change so later claims can be compared against a real baseline.
    /// It never writes to authoritative story documents.
    /// </summary>
    public static class D22BaselineAudit
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D22/D22_BASELINE_AUDIT.json";

        private const string PipelinePath =
            "Assets/_Project/Settings/URP/URP_AssetTest_Pipeline.asset";
        private const string RendererPath =
            "Assets/_Project/Settings/URP/URP_AssetTest_Renderer.asset";

        [MenuItem("LAST SIGNAL/D22 - Baseline Audit")]
        public static void Run()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath) ?? ProjectRoot);

            var json = new StringBuilder();
            json.AppendLine("{");

            Append(json, "milestone", "D22", true);
            Append(json, "generatedUtc", DateTime.UtcNow.ToString("o"), true);
            Append(json, "unityVersion", Application.unityVersion, true);
            Append(json, "platform", Application.platform.ToString(), true);
            Append(json, "graphicsDevice", SystemInfo.graphicsDeviceName, true);
            Append(json, "graphicsMemoryMB", SystemInfo.graphicsMemorySize.ToString(), true);
            Append(json, "processor", SystemInfo.processorType, true);

            var defaultPipeline = GraphicsSettings.defaultRenderPipeline;
            var qualityPipeline = QualitySettings.renderPipeline;
            var currentPipeline = GraphicsSettings.currentRenderPipeline;
            Append(json, "graphicsDefaultPipeline",
                defaultPipeline != null ? defaultPipeline.name : "NONE", true);
            Append(json, "qualityPipeline",
                qualityPipeline != null ? qualityPipeline.name : "NONE", true);
            Append(json, "currentPipeline",
                currentPipeline != null ? currentPipeline.name : "NONE", true);
            Append(json, "urpActive", (currentPipeline is UniversalRenderPipelineAsset).ToString(), true);
            Append(json, "pipelineAssetExists",
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath) != null
                    ? "true" : "false", true);

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            int featureCount = renderer != null && renderer.rendererFeatures != null
                ? renderer.rendererFeatures.Count : -1;
            Append(json, "rendererAssetExists", renderer != null ? "true" : "false", true);
            Append(json, "rendererFeatureCount", featureCount.ToString(), true);

            if (renderer != null && renderer.rendererFeatures != null)
            {
                json.Append("  \"rendererFeatures\": [");
                for (int i = 0; i < renderer.rendererFeatures.Count; i++)
                {
                    if (i > 0) json.Append(", ");
                    json.Append('"').Append(renderer.rendererFeatures[i] != null
                        ? renderer.rendererFeatures[i].GetType().Name : "NULL").Append('"');
                }
                json.AppendLine("],");
            }

            Append(json, "activeQualityLevel", QualitySettings.GetQualityLevel().ToString(), true);
            Append(json, "activeQualityName", QualitySettings.names[QualitySettings.GetQualityLevel()], true);
            Append(json, "renderScale",
                GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp
                    ? urp.renderScale.ToString("F2") : "N/A", true);
            Append(json, "shadowDistance", QualitySettings.shadowDistance.ToString("F1"), true);
            Append(json, "msaa", QualitySettings.antiAliasing.ToString(), true);
            Append(json, "textureStreaming", QualitySettings.streamingMipmapsActive.ToString(), true);

            json.Append("  \"buildTargets\": {");
            bool first = true;
            foreach (BuildTarget target in new[]
                     {
                         BuildTarget.StandaloneOSX, BuildTarget.StandaloneWindows64
                     })
            {
                if (!first) json.Append(", ");
                first = false;
                json.Append('"').Append(target).Append("\": ")
                    .Append(BuildPipeline.IsBuildTargetSupported(
                        BuildPipeline.GetBuildTargetGroup(target), target)
                        ? "true" : "false");
            }
            json.AppendLine("},");

            Append(json, "sceneCount", EditorBuildSettings.scenes.Length.ToString(), true);
            json.Append("  \"scenes\": [");
            for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
            {
                if (i > 0) json.Append(", ");
                json.Append('"').Append(EditorBuildSettings.scenes[i].path).Append('"');
            }
            json.AppendLine("],");

            Append(json, "prefabCount", CountAssets("t:Prefab"), true);
            Append(json, "materialCount", CountAssets("t:Material"), true);
            Append(json, "textureCount", CountAssets("t:Texture2D"), true);
            Append(json, "animationClipCount", CountAssets("t:AnimationClip"), true);
            Append(json, "audioClipCount", CountAssets("t:AudioClip"), true);
            Append(json, "scriptCount", CountAssets("t:MonoScript"), true);

            Append(json, "documentsFinalPresent",
                Directory.Exists(ProjectRoot + "/Documentation/Final").ToString(), true);
            Append(json, "d21ManifestPresent",
                File.Exists(ProjectRoot +
                    "/Documentation/04_Audit/Evidence/P01/D21_EVIDENCE_MANIFEST.sha256")
                    .ToString(), true);
            Append(json, "referenceInstallPresent",
                Directory.Exists("/Users/ridma/Games/aw1_remastered").ToString(), false);

            json.AppendLine("}");

            File.WriteAllText(ReportPath, json.ToString());
            Debug.Log("[D22AUDIT] wrote " + ReportPath);
            Debug.Log("[D22AUDIT] urpActive=" + (currentPipeline is UniversalRenderPipelineAsset) +
                      " default=" + (defaultPipeline != null ? defaultPipeline.name : "NONE") +
                      " quality=" + (qualityPipeline != null ? qualityPipeline.name : "NONE") +
                      " rendererFeatures=" + featureCount);
        }

        private static string CountAssets(string filter)
        {
            return AssetDatabase.FindAssets(filter, new[] { "Assets" }).Length.ToString();
        }

        private static void Append(StringBuilder json, string key, string value, bool comma)
        {
            json.Append("  \"").Append(key).Append("\": \"").Append(value).Append('"');
            if (comma) json.Append(',');
            json.AppendLine();
        }
    }
}

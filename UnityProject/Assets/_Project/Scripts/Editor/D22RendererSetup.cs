using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Debug = UnityEngine.Debug;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// D22 adds a real screen-space ambient occlusion renderer feature to the
    /// project's URP renderer. It runs as an editor pass so the feature is a
    /// persisted sub-asset that ships in every build, not a runtime-only object
    /// that only exists in the editor.
    /// </summary>
    public static class D22RendererSetup
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string PipelinePath =
            "Assets/_Project/Settings/URP/URP_AssetTest_Pipeline.asset";
        private const string RendererPath =
            "Assets/_Project/Settings/URP/URP_AssetTest_Renderer.asset";
        private const string ReportPath =
            ProjectRoot + "/Documentation/04_Audit/Evidence/D22/D22_RENDERER_SETUP.json";

        [MenuItem("LAST SIGNAL/D22 - Configure URP Renderer")]
        public static void Configure()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath) ?? ProjectRoot);

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                PipelinePath);
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (pipeline == null || renderer == null)
            {
                Debug.LogError("[D22RENDER] URP pipeline or renderer asset missing.");
                return;
            }

            var ssao = FindFeature(renderer);
            bool added = false;
            if (ssao == null)
            {
                ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                ssao.name = "D22_ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(ssao, renderer);
                renderer.rendererFeatures.Add(ssao);
                added = true;
            }

            var so = new SerializedObject(ssao);
            SetFloat(so, "m_Settings.Intensity", 1.8f);
            SetFloat(so, "m_Settings.Radius", 0.12f);
            SetFloat(so, "m_Settings.Falloff", 100f);
            SetBool(so, "m_Settings.Downsample", true);
            SetBool(so, "m_Settings.AfterOpaque", false);
            SetInt(so, "m_Settings.Source", 1);       // DepthNormals
            SetInt(so, "m_Settings.Samples", 1);      // Medium (8 samples)
            SetInt(so, "m_Settings.NormalSamples", 1); // Medium
            SetInt(so, "m_Settings.BlurQuality", 0);  // High (bilateral)
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(ssao);
            EditorUtility.SetDirty(renderer);
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            int featureCount = renderer.rendererFeatures != null
                ? renderer.rendererFeatures.Count : 0;

            var json = new StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"milestone\": \"D22\",");
            json.AppendLine("  \"generatedUtc\": \"" + DateTime.UtcNow.ToString("o") + "\",");
            json.AppendLine("  \"renderer\": \"" + RendererPath + "\",");
            json.AppendLine("  \"featureCount\": " + featureCount + ",");
            json.AppendLine("  \"ssaoAddedThisRun\": " + (added ? "true" : "false") + ",");
            json.Append("  \"features\": [");
            for (int i = 0; i < featureCount; i++)
            {
                if (i > 0) json.Append(", ");
                json.Append('"').Append(renderer.rendererFeatures[i] != null
                    ? renderer.rendererFeatures[i].GetType().Name : "NULL").Append('"');
            }
            json.AppendLine("]");
            json.AppendLine("}");
            File.WriteAllText(ReportPath, json.ToString());

            Debug.Log("[D22RENDER] featureCount=" + featureCount + " added=" + added);
        }

        private static ScreenSpaceAmbientOcclusion FindFeature(UniversalRendererData renderer)
        {
            if (renderer.rendererFeatures == null) return null;
            for (int i = 0; i < renderer.rendererFeatures.Count; i++)
            {
                if (renderer.rendererFeatures[i] is ScreenSpaceAmbientOcclusion found)
                    return found;
            }
            return null;
        }

        private static void SetFloat(SerializedObject so, string path, float value)
        {
            var property = so.FindProperty(path);
            if (property != null) property.floatValue = value;
            else Debug.LogWarning("[D22RENDER] missing property " + path);
        }

        private static void SetBool(SerializedObject so, string path, bool value)
        {
            var property = so.FindProperty(path);
            if (property != null) property.boolValue = value;
            else Debug.LogWarning("[D22RENDER] missing property " + path);
        }

        private static void SetInt(SerializedObject so, string path, int value)
        {
            var property = so.FindProperty(path);
            if (property != null) property.intValue = value;
            else Debug.LogWarning("[D22RENDER] missing property " + path);
        }
    }
}

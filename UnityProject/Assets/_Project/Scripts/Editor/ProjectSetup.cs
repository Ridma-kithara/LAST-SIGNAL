using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// One-shot Phase 2 setup: URP configuration, official asset import, material
    /// wiring, prefab creation, and the asset-verification test scene.
    /// Run with:
    ///   Unity -batchmode -projectPath UnityProject \
    ///         -executeMethod LastSignal.EditorTools.ProjectSetup.RunAll -quit
    /// </summary>
    public static class ProjectSetup
    {
        const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject";
        const string StagingRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Assets_External/GAMORA_Official";
        const string AuditDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit";

        const string AssetRoot = "Assets/ThirdParty/GAMORA_Official";
        const string CrateDir = AssetRoot + "/Wooden_Crate";
        const string CableDir = AssetRoot + "/Power_Cable";
        const string BridgeDir = AssetRoot + "/Bridge";
        const string RadioDir = AssetRoot + "/Prototype_Alternative/PolyHaven_Vintage_Radio_Transceiver";
        const string PrefabDir = AssetRoot + "/Prefabs";
        const string MaterialDir = AssetRoot + "/Materials";
        const string SettingsDir = "Assets/_Project/Settings/URP";
        const string SceneDir = "Assets/_Project/Scenes";
        const string ScenePath = SceneDir + "/AssetVerification.unity";

        static readonly StringBuilder Log = new StringBuilder();
        static readonly List<string> Warnings = new List<string>();

        [MenuItem("LAST SIGNAL/Phase 2 - Full Asset Setup")]
        public static void RunAll()
        {
            try
            {
                L("LAST SIGNAL Phase 2 setup started " + DateTime.UtcNow.ToString("u"));
                L("Unity " + Application.unityVersion + " | " + Application.platform);

                ConfigureProject();
                SetupUrp();
                CopyAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                ConfigureModelsAndTextures();
                CreateMaterials();
                CreatePrefabs();
                BuildTestScene();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                CapturePreview();
                WriteReport();
                L("LAST_SIGNAL_SETUP_OK");
                Debug.Log("LAST_SIGNAL_SETUP_OK");
            }
            catch (Exception e)
            {
                L("FATAL: " + e);
                WriteReport();
                Debug.LogError("LAST_SIGNAL_SETUP_FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        // ---------------------------------------------------------------- project

        static void ConfigureProject()
        {
            PlayerSettings.companyName = "NEXUS FORGE";
            PlayerSettings.productName = "LAST SIGNAL";
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
                L("Colour space set to Linear.");
            }
            else
            {
                L("Colour space already Linear.");
            }
            EnsureFolder("Assets/_Project", "Settings");
            EnsureFolder("Assets/_Project/Settings", "URP");
            EnsureFolder("Assets/_Project", "Scenes");
            EnsureFolder(AssetRoot, "Prefabs");
            EnsureFolder(AssetRoot, "Materials");
        }

        static void SetupUrp()
        {
            var rendererPath = SettingsDir + "/URP_AssetTest_Renderer.asset";
            var pipelinePath = SettingsDir + "/URP_AssetTest_Pipeline.asset";

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name = "URP_AssetTest_Renderer";
                AssetDatabase.CreateAsset(renderer, rendererPath);
                L("Created URP renderer asset: " + rendererPath);
            }

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.name = "URP_AssetTest_Pipeline";
                pipeline.msaaSampleCount = 4;
                pipeline.shadowDistance = 40f;
                pipeline.supportsHDR = true;
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
                L("Created URP pipeline asset: " + pipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            L("URP pipeline assigned to GraphicsSettings + QualitySettings.");
        }

        // ----------------------------------------------------------------- import

        static void CopyAssets()
        {
            // Wooden Crate (Max3d) - FBX + PNG maps from the inner source package.
            var crateSrc = StagingRoot + "/Wooden_Crate/Extracted/source/FBX/Crate";
            Copy(crateSrc + "/Crate.fbx", CrateDir + "/Crate.fbx");
            Copy(crateSrc + "/textures/Crate_Albedo.png", CrateDir + "/Textures/Crate_Albedo.png");
            Copy(crateSrc + "/textures/Crate_Normal.png", CrateDir + "/Textures/Crate_Normal.png");
            Copy(crateSrc + "/textures/Crate_AO.png", CrateDir + "/Textures/Crate_AO.png");
            Copy(crateSrc + "/textures/Crate_Metalness.png", CrateDir + "/Textures/Crate_Metalness.png");
            Copy(crateSrc + "/textures/Crate_Roughness.png", CrateDir + "/Textures/Crate_Roughness.png");

            // Power Cable (Quixel Megascans, mid tier 2K).
            var cableSrc = StagingRoot + "/Power_Cable/Extracted";
            Copy(cableSrc + "/Power_Cable_vgyiea1aw_Mid.fbx", CableDir + "/Power_Cable_vgyiea1aw_Mid.fbx");
            foreach (var f in Directory.GetFiles(cableSrc, "*.jpg"))
                Copy(f, CableDir + "/Textures/" + Path.GetFileName(f));

            // Bridge (kakoyto) - separate FBX + textures from the additional-files zip.
            Copy(StagingRoot + "/Bridge/Extracted/bridge.fbx", BridgeDir + "/bridge.fbx");
            foreach (var name in new[]
                     {
                         "Bridge_BaseColor.jpg", "Bridge_Normal.jpg",
                         "Bucket_BaseColor.jpg", "Bucket_Metallic.jpg", "Bucket_Normal.jpg"
                     })
                Copy(StagingRoot + "/Bridge/Extracted/" + name, BridgeDir + "/Textures/" + name);

            // Poly Haven prototype alternative - clearly not an official asset.
            var radioSrc = StagingRoot +
                           "/Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/Original";
            Copy(radioSrc + "/vintage_radio_transceiver_2k.fbx",
                RadioDir + "/vintage_radio_transceiver_2k.fbx");
            foreach (var f in Directory.GetFiles(radioSrc + "/textures"))
                Copy(f, RadioDir + "/Textures/" + Path.GetFileName(f));
        }

        static void Copy(string src, string dstAssetPath)
        {
            if (!File.Exists(src))
            {
                Warnings.Add("Missing source file: " + src);
                L("WARNING missing source: " + src);
                return;
            }
            var dst = Path.Combine(ProjectRoot, dstAssetPath);
            var dir = Path.GetDirectoryName(dst);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            if (File.Exists(dst) && new FileInfo(dst).Length == new FileInfo(src).Length)
            {
                L("Copy skipped (same size): " + dstAssetPath);
                return;
            }
            File.Copy(src, dst, true);
            L("Copied " + new FileInfo(src).Length.ToString("N0") + " B -> " + dstAssetPath);
        }

        static void ConfigureModelsAndTextures()
        {
            foreach (var model in new[]
                     {
                         CrateDir + "/Crate.fbx",
                         CableDir + "/Power_Cable_vgyiea1aw_Mid.fbx",
                         BridgeDir + "/bridge.fbx",
                         RadioDir + "/vintage_radio_transceiver_2k.fbx"
                     })
            {
                var mi = AssetImporter.GetAtPath(model) as ModelImporter;
                if (mi == null)
                {
                    Warnings.Add("ModelImporter missing for " + model);
                    continue;
                }
                mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.importAnimation = false;
                mi.animationType = ModelImporterAnimationType.None;
                mi.importBlendShapes = false;
                mi.importCameras = false;
                mi.importLights = false;
                mi.importVisibility = false;
                mi.meshCompression = ModelImporterMeshCompression.Off;
                mi.isReadable = false;
                mi.SaveAndReimport();
                L("Model configured: " + model);
            }

            foreach (var tex in Directory.GetFiles(Path.Combine(ProjectRoot, AssetRoot),
                         "*.png", SearchOption.AllDirectories)
                     .Concat(Directory.GetFiles(Path.Combine(ProjectRoot, AssetRoot),
                         "*.jpg", SearchOption.AllDirectories)))
            {
                var assetPath = "Assets" + tex.Substring(Path.Combine(ProjectRoot, "Assets").Length)
                    .Replace('\\', '/');
                var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (ti == null) continue;

                var n = Path.GetFileName(assetPath).ToLowerInvariant();
                bool isNormal = n.Contains("_normal") || n.Contains("_nor_") || n.Contains("nor_gl");
                bool isColor = n.Contains("albedo") || n.Contains("basecolor") ||
                               n.Contains("_diff_") || n.Contains("diff_");

                if (isNormal)
                {
                    ti.textureType = TextureImporterType.NormalMap;
                    ti.sRGBTexture = false;
                }
                else
                {
                    ti.textureType = TextureImporterType.Default;
                    ti.sRGBTexture = isColor;
                }
                ti.maxTextureSize = 2048;
                ti.mipmapEnabled = true;
                ti.SaveAndReimport();
                L("Texture configured: " + assetPath + " (normal=" + isNormal + ", sRGB=" + ti.sRGBTexture + ")");
            }
        }

        // --------------------------------------------------------------- materials

        static void CreateMaterials()
        {
            MakeMaterial("M_Crate", CrateDir + "/Textures/Crate_Albedo.png",
                CrateDir + "/Textures/Crate_Normal.png", CrateDir + "/Textures/Crate_AO.png",
                0.18f, 0f);
            MakeMaterial("M_PowerCable", CableDir + "/Textures/Power_Cable_vgyiea1aw_Mid_2K_BaseColor.jpg",
                CableDir + "/Textures/Power_Cable_vgyiea1aw_Mid_2K_Normal.jpg",
                CableDir + "/Textures/Power_Cable_vgyiea1aw_Mid_2K_AO.jpg", 0.38f, 0.15f);
            MakeMaterial("M_Bridge", BridgeDir + "/Textures/Bridge_BaseColor.jpg",
                BridgeDir + "/Textures/Bridge_Normal.jpg", null, 0.25f, 0f);
            MakeMaterial("M_Bucket", BridgeDir + "/Textures/Bucket_BaseColor.jpg",
                BridgeDir + "/Textures/Bucket_Normal.jpg", null, 0.3f, 0.55f);
            MakeMaterial("M_Radio_Prototype", RadioDir + "/Textures/vintage_radio_transceiver_diff_2k.jpg",
                RadioDir + "/Textures/vintage_radio_transceiver_nor_gl_2k.png", null, 0.35f, 0.2f);
            MakeMaterial("M_Radio_Accessories",
                RadioDir + "/Textures/vintage_radio_transceiver_accessories_diff_2k.png",
                RadioDir + "/Textures/vintage_radio_transceiver_accessories_nor_gl_2k.png", null, 0.3f, 0.4f);
        }

        static Material MakeMaterial(string name, string albedo, string normal, string ao,
            float smoothness, float metallic)
        {
            var path = MaterialDir + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
                L("Created material: " + path);
            }
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);

            var albedoTex = AssetDatabase.LoadAssetAtPath<Texture2D>(albedo);
            if (albedoTex != null) mat.SetTexture("_BaseMap", albedoTex);
            else Warnings.Add("Missing albedo for " + name + ": " + albedo);

            var normalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(normal);
            if (normalTex != null)
            {
                mat.SetTexture("_BumpMap", normalTex);
                mat.EnableKeyword("_NORMALMAP");
            }
            else Warnings.Add("Missing normal for " + name + ": " + normal);

            if (!string.IsNullOrEmpty(ao))
            {
                var aoTex = AssetDatabase.LoadAssetAtPath<Texture2D>(ao);
                if (aoTex != null)
                {
                    mat.SetTexture("_OcclusionMap", aoTex);
                    mat.EnableKeyword("_OCCLUSIONMAP");
                    mat.SetFloat("_OcclusionStrength", 1f);
                }
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ----------------------------------------------------------------- prefabs

        class AssetSpec
        {
            public string Key, Label, ModelPath, PrefabPath, MaterialPath;
            public float TargetSize;
            public bool Prototype;
        }

        static readonly List<AssetSpec> Specs = new List<AssetSpec>
        {
            new AssetSpec
            {
                Key = "crate", Label = "Wooden Crate Low-poly PBR (Max3d)",
                ModelPath = CrateDir + "/Crate.fbx", PrefabPath = PrefabDir + "/Wooden_Crate.prefab",
                MaterialPath = MaterialDir + "/M_Crate.mat", TargetSize = 1.2f
            },
            new AssetSpec
            {
                Key = "cable", Label = "Power Cable (Quixel Megascans)",
                ModelPath = CableDir + "/Power_Cable_vgyiea1aw_Mid.fbx",
                PrefabPath = PrefabDir + "/Power_Cable.prefab",
                MaterialPath = MaterialDir + "/M_PowerCable.mat", TargetSize = 1.5f
            },
            new AssetSpec
            {
                Key = "bridge", Label = "Bridge (kakoyto, CC BY 4.0)",
                ModelPath = BridgeDir + "/bridge.fbx", PrefabPath = PrefabDir + "/Bridge.prefab",
                MaterialPath = MaterialDir + "/M_Bridge.mat", TargetSize = 2.4f
            },
            new AssetSpec
            {
                Key = "radio", Label = "Vintage Radio Transceiver (Poly Haven, PROTOTYPE ONLY)",
                ModelPath = RadioDir + "/vintage_radio_transceiver_2k.fbx",
                PrefabPath = PrefabDir + "/Prototype_Vintage_Radio.prefab",
                MaterialPath = MaterialDir + "/M_Radio_Prototype.mat",
                TargetSize = 1.2f, Prototype = true
            }
        };

        static void CreatePrefabs()
        {
            foreach (var spec in Specs)
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(spec.ModelPath);
                if (model == null)
                {
                    Warnings.Add("Model failed to load: " + spec.ModelPath);
                    continue;
                }
                var mat = AssetDatabase.LoadAssetAtPath<Material>(spec.MaterialPath);
                var bucketMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/M_Bucket.mat");
                var accessoriesMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/M_Radio_Accessories.mat");
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
                inst.name = spec.Key;

                if (spec.Key == "bridge")
                {
                    // The converted bridge.fbx ships inside a small diorama; Earth and
                    // Water are environment meshes, not part of the bridge asset.
                    foreach (var t in inst.GetComponentsInChildren<Transform>(true).ToArray())
                    {
                        if (t == null || t == inst.transform) continue;
                        var n = t.name.ToLowerInvariant();
                        if (n == "earth" || n == "water")
                        {
                            L("  excluding environment mesh '" + t.name + "' from Bridge prefab");
                            UnityEngine.Object.DestroyImmediate(t.gameObject);
                        }
                    }
                }

                var renderers = inst.GetComponentsInChildren<Renderer>(true);
                foreach (var r in renderers)
                {
                    var assigned = mat;
                    var meshName = r is MeshRenderer mr && mr.GetComponent<MeshFilter>() != null &&
                                   mr.GetComponent<MeshFilter>().sharedMesh != null
                        ? mr.GetComponent<MeshFilter>().sharedMesh.name
                        : "";
                    var key = (r.gameObject.name + "|" + meshName).ToLowerInvariant();
                    if (spec.Key == "bridge" && bucketMat != null && key.Contains("bucket"))
                        assigned = bucketMat;
                    if (spec.Key == "radio" && accessoriesMat != null && key.Contains("accessor"))
                        assigned = accessoriesMat;

                    var mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
                    for (int i = 0; i < mats.Length; i++) mats[i] = assigned;
                    r.sharedMaterials = mats;
                    L("  renderer '" + r.gameObject.name + "' mesh='" + meshName + "' -> " + assigned.name);
                }

                var prefab = PrefabUtility.SaveAsPrefabAsset(inst, spec.PrefabPath);
                UnityEngine.Object.DestroyImmediate(inst);

                var b = GetBounds(prefab);
                int tris = 0;
                foreach (var mf in prefab.GetComponentsInChildren<MeshFilter>(true))
                    if (mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;

                L(string.Format(
                    "Prefab {0}: renderers={1}, triangles={2:N0}, rawBounds={3} (w={4:F3} h={5:F3} d={6:F3})",
                    spec.PrefabPath, renderers.Length, tris, b.center.ToString("F3"),
                    b.size.x, b.size.y, b.size.z));
            }
        }

        // ------------------------------------------------------------------ scene

        static void BuildTestScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.08f, 0.10f);
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 200f;
            camGo.transform.position = new Vector3(0f, 2.2f, -8f);
            camGo.transform.LookAt(new Vector3(0f, 0.8f, 0f));

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.45f;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            var fillGo = new GameObject("Fill Light");
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.5f;
            fill.color = new Color(0.75f, 0.82f, 1f);
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.38f, 0.42f);
            RenderSettings.fog = false;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(2.2f, 1f, 2.2f);
            var groundMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/M_Ground.mat");
            if (groundMat == null)
            {
                groundMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                groundMat.SetColor("_BaseColor", new Color(0.16f, 0.17f, 0.19f));
                groundMat.SetFloat("_Smoothness", 0.12f);
                AssetDatabase.CreateAsset(groundMat, MaterialDir + "/M_Ground.mat");
            }
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;

            var xs = new[] { -3.4f, -1.15f, 1.2f, 3.45f };
            for (int i = 0; i < Specs.Count; i++)
            {
                var spec = Specs[i];
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(spec.PrefabPath);
                if (prefab == null) continue;
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                inst.name = spec.Key == "radio"
                    ? "PROTOTYPE_Vintage_Radio_Not_Official"
                    : "OFFICIAL_" + char.ToUpperInvariant(spec.Key[0]) + spec.Key.Substring(1);
                FitToSize(inst, spec.TargetSize, new Vector3(xs[i], 0f, 0f));

                var marker = new GameObject(inst.name + "_Info");
                marker.transform.SetParent(inst.transform, false);
                marker.transform.localPosition = new Vector3(0f, GetBounds(inst).size.y + 0.1f, 0f);
                marker.SetActive(false);
            }

            EnsureFolder("Assets/_Project", "Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            L("Saved scene: " + ScenePath);
        }

        static void FitToSize(GameObject go, float targetMax, Vector3 groundPos)
        {
            var b = GetBounds(go);
            float max = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            if (max <= 0.0001f)
            {
                Warnings.Add("Zero-size bounds for " + go.name);
                go.transform.position = groundPos;
                return;
            }
            go.transform.localScale *= targetMax / max;
            b = GetBounds(go);
            go.transform.position += new Vector3(
                groundPos.x - b.center.x,
                groundPos.y - b.min.y,
                groundPos.z - b.center.z);
        }

        static Bounds GetBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            var b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        // ---------------------------------------------------------------- capture

        static void CapturePreview()
        {
            try
            {
                var cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
                if (cam == null) { Warnings.Add("No camera for preview capture."); return; }
                const int w = 1600, h = 900;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                cam.targetTexture = null;
                var bytes = tex.EncodeToPNG();
                var outPath = Path.Combine(AuditDir, "asset_verification_scene.png");
                Directory.CreateDirectory(AuditDir);
                File.WriteAllBytes(outPath, bytes);
                L("Preview captured: " + outPath + " (" + bytes.Length.ToString("N0") + " B)");
                UnityEngine.Object.DestroyImmediate(tex);
                rt.Release();
            }
            catch (Exception e)
            {
                Warnings.Add("Preview capture failed: " + e.Message);
                L("WARNING preview capture failed: " + e);
            }
        }

        // ----------------------------------------------------------------- report

        static void WriteReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("LAST SIGNAL - UNITY PHASE 2 IMPORT / TEST SCENE REPORT");
            sb.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            sb.AppendLine("Unity: " + Application.unityVersion + " (" + Application.platform + ")");
            sb.AppendLine("Project: " + ProjectRoot);
            sb.AppendLine("URP pipeline: " + SettingsDir + "/URP_AssetTest_Pipeline.asset");
            sb.AppendLine("Scene: " + ScenePath);
            sb.AppendLine();
            sb.AppendLine("Warnings: " + Warnings.Count);
            foreach (var w in Warnings) sb.AppendLine("  - " + w);
            sb.AppendLine();
            sb.AppendLine("---- LOG ----");
            sb.Append(Log);
            Directory.CreateDirectory(AuditDir);
            File.WriteAllText(Path.Combine(AuditDir, "UNITY_IMPORT_TEST_REPORT.txt"), sb.ToString());
            File.WriteAllText(Path.Combine(ProjectRoot, "SetupReport.txt"), sb.ToString());
        }

        // --------------------------------------------------------------- validation

        [MenuItem("LAST SIGNAL/Phase 2 - Validate Setup")]
        public static void ValidateAll()
        {
            var results = new StringBuilder();
            int failures = 0;

            void Check(bool ok, string message)
            {
                results.AppendLine((ok ? "PASS  " : "FAIL  ") + message);
                L((ok ? "PASS  " : "FAIL  ") + message);
                if (!ok) failures++;
            }

            results.AppendLine("LAST SIGNAL - UNITY PHASE 2 VALIDATION");
            results.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            results.AppendLine("Unity: " + Application.unityVersion);
            results.AppendLine();

            Check(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset,
                "GraphicsSettings.defaultRenderPipeline is a URP asset");
            Check(QualitySettings.renderPipeline is UniversalRenderPipelineAsset,
                "QualitySettings.renderPipeline is a URP asset");
            Check(PlayerSettings.colorSpace == ColorSpace.Linear, "Colour space is Linear");

            foreach (var spec in Specs)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(spec.PrefabPath);
                Check(prefab != null, "Prefab exists: " + spec.PrefabPath);
                if (prefab == null) continue;

                var renderers = prefab.GetComponentsInChildren<Renderer>(true);
                Check(renderers.Length > 0, spec.Key + ": has renderers (" + renderers.Length + ")");

                int untextured = 0, wrongShader = 0, noMat = 0;
                foreach (var r in renderers)
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) { noMat++; continue; }
                        if (m.shader == null || !m.shader.name.Contains("Universal Render Pipeline/Lit"))
                            wrongShader++;
                        if (m.GetTexture("_BaseMap") == null) untextured++;
                    }
                }
                Check(noMat == 0, spec.Key + ": no missing materials");
                Check(wrongShader == 0, spec.Key + ": all materials use URP/Lit");
                Check(untextured == 0, spec.Key + ": every material has a _BaseMap texture");

                var b = GetBounds(prefab);
                Check(b.size.x > 0.001f && b.size.y > 0.001f && b.size.z > 0.001f,
                    string.Format("{0}: non-zero bounds ({1:F3} x {2:F3} x {3:F3} m)",
                        spec.Key, b.size.x, b.size.y, b.size.z));
            }

            foreach (var normal in new[]
                     {
                         CrateDir + "/Textures/Crate_Normal.png",
                         CableDir + "/Textures/Power_Cable_vgyiea1aw_Mid_2K_Normal.jpg",
                         BridgeDir + "/Textures/Bridge_Normal.jpg",
                         RadioDir + "/Textures/vintage_radio_transceiver_nor_gl_2k.png"
                     })
            {
                var ti = AssetImporter.GetAtPath(normal) as TextureImporter;
                Check(ti != null && ti.textureType == TextureImporterType.NormalMap,
                    "Normal map imported as NormalMap: " + normal);
                Check(ti != null && !ti.sRGBTexture, "Normal map is linear: " + normal);
            }

            Check(File.Exists(Path.Combine(ProjectRoot, ScenePath)), "Test scene file exists");

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Check(scene.IsValid(), "Test scene opened");
            Check(GameObject.Find("OFFICIAL_Crate") != null, "Scene contains OFFICIAL_Crate");
            Check(GameObject.Find("OFFICIAL_Cable") != null, "Scene contains OFFICIAL_Cable");
            Check(GameObject.Find("OFFICIAL_Bridge") != null, "Scene contains OFFICIAL_Bridge");
            Check(GameObject.Find("PROTOTYPE_Vintage_Radio_Not_Official") != null,
                "Scene contains prototype radio, clearly labelled");
            Check(GameObject.Find("Main Camera") != null, "Scene contains Main Camera");
            Check(GameObject.Find("Directional Light") != null, "Scene contains Directional Light");
            Check(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset,
                "Scene renders through URP at runtime");

            results.AppendLine();
            results.AppendLine(failures == 0 ? "RESULT: ALL CHECKS PASSED" : "RESULT: " + failures + " CHECK(S) FAILED");
            var outPath = Path.Combine(AuditDir, "UNITY_VALIDATION_REPORT.txt");
            Directory.CreateDirectory(AuditDir);
            File.WriteAllText(outPath, results.ToString());
            L("Validation report: " + outPath);
            if (failures > 0)
            {
                Debug.LogError("LAST_SIGNAL_VALIDATION_FAILED");
                EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("LAST_SIGNAL_VALIDATION_OK");
            }
        }

        // ------------------------------------------------------------------ utils

        static void EnsureFolder(string parent, string child)
        {
            EnsureFolderPath(parent);
            if (!AssetDatabase.IsValidFolder(parent + "/" + child))
                AssetDatabase.CreateFolder(parent, child);
        }

        static void EnsureFolderPath(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            var cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        static void L(string msg)
        {
            Log.AppendLine(msg);
            Debug.Log("[LAST_SIGNAL] " + msg);
        }
    }
}

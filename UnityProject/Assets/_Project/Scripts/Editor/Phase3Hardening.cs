using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Provenance;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Phase 3 asset-production hardening. Builds self-contained wrapper prefabs
    /// from the Phase 2 import prefabs, adds geometry-appropriate colliders,
    /// provenance records, a minimal interaction foundation, a radio LOD proxy,
    /// packed URP metallic-gloss materials and a rebuilt verification scene.
    ///
    /// Run with:
    ///   Unity -batchmode -projectPath UnityProject \
    ///         -executeMethod LastSignal.EditorTools.Phase3Hardening.RunAll -quit
    /// </summary>
    public static class Phase3Hardening
    {
        const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject";
        const string AuditDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit";

        const string AssetRoot = "Assets/ThirdParty/GAMORA_Official";
        const string SourcePrefabDir = AssetRoot + "/Prefabs";
        const string MaterialDir = AssetRoot + "/Materials";
        const string WrapperDir = "Assets/_Project/Prefabs/Official";
        const string DataDir = "Assets/_Project/Data/Provenance";
        const string GeneratedTexDir = "Assets/_Project/Art/Textures/Generated";
        const string ScenePath = "Assets/_Project/Scenes/AssetVerification.unity";

        const string CrateWrapper = WrapperDir + "/PRP_Crate_Wooden_A.prefab";
        const string CableWrapper = WrapperDir + "/PRP_Cable_Power_A.prefab";
        const string BridgeWrapper = WrapperDir + "/STR_Bridge_Kakoyto_A.prefab";
        const string RadioWrapper = WrapperDir + "/PRP_Radio_Vintage_Prototype_A.prefab";

        static readonly StringBuilder Log = new StringBuilder();
        static readonly List<string> Warnings = new List<string>();

        enum ColliderKind
        {
            Box,
            MeshConvex,
            SegmentedBox,
            Bridge
        }

        sealed class ProvenanceValues
        {
            public string AssetKey;
            public string DisplayName;
            public string Publisher;
            public string Licence;
            public string LicenceUrl;
            public string SourceUrl;
            public string Attribution;
            public string OriginalArchive;
            public string OriginalSha256;
            public string AcquisitionStatus;
            public string IntegrationStatus;
            public bool IsOfficial;
            public string Notes;
        }

        sealed class WrapperSpec
        {
            public string Key;
            public string SourcePrefab;
            public string WrapperName;
            public string WrapperPath;
            public string ProvenanceFileName;
            public float TargetMaxSize;
            public ColliderKind Collider;
            public bool AddInteraction;
            public string TargetName;
            public string Verb;
            public float HoldDuration;
            public int Priority;
            public bool AddRadioLod;
            public bool MarkStatic;
            public ProvenanceValues Provenance;
        }

        static readonly List<WrapperSpec> Specs = new List<WrapperSpec>
        {
            new WrapperSpec
            {
                Key = "crate",
                SourcePrefab = SourcePrefabDir + "/Wooden_Crate.prefab",
                WrapperName = "PRP_Crate_Wooden_A",
                WrapperPath = CrateWrapper,
                ProvenanceFileName = "PROV_Wooden_Crate.asset",
                TargetMaxSize = 0.6f,
                Collider = ColliderKind.Box,
                AddInteraction = true,
                TargetName = "crate",
                Verb = "Search",
                HoldDuration = 1.2f,
                Priority = 10,
                Provenance = new ProvenanceValues
                {
                    AssetKey = "wooden_crate",
                    DisplayName = "Wooden Crate Low-poly PBR",
                    Publisher = "Max3d",
                    Licence = "Fab Standard License (Personal)",
                    LicenceUrl = "https://www.fab.com/eula",
                    SourceUrl = "https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb",
                    Attribution = "Not required under the Fab Standard License.",
                    OriginalArchive = "wooden-crate-low-poly-pbr.zip",
                    OriginalSha256 = "67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061",
                    AcquisitionStatus = "ACQUIRED_AND_VERIFIED",
                    IntegrationStatus = "HARDENED_PREFAB_AND_TESTED",
                    IsOfficial = true,
                    Notes = "Scaled to a 0.6 m cube so two crates make the 1.2 m step described in Production Bible H.2.3. BoxCollider follows the crate silhouette. No LOD: 268 triangles is below the point where a LOD group helps."
                }
            },
            new WrapperSpec
            {
                Key = "cable",
                SourcePrefab = SourcePrefabDir + "/Power_Cable.prefab",
                WrapperName = "PRP_Cable_Power_A",
                WrapperPath = CableWrapper,
                ProvenanceFileName = "PROV_Power_Cable.asset",
                Collider = ColliderKind.SegmentedBox,
                AddInteraction = true,
                TargetName = "cable",
                Verb = "Splice",
                HoldDuration = 2.0f,
                Priority = 30,
                Provenance = new ProvenanceValues
                {
                    AssetKey = "power_cable",
                    DisplayName = "Power Cable",
                    Publisher = "Quixel Megascans",
                    Licence = "Fab Standard License (Personal)",
                    LicenceUrl = "https://www.fab.com/eula",
                    SourceUrl = "https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7",
                    Attribution = "Not required under the Fab Standard License.",
                    OriginalArchive = "power_cable_vgyiea1aw_mid.zip",
                    OriginalSha256 = "ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281",
                    AcquisitionStatus = "ACQUIRED_AND_VERIFIED",
                    IntegrationStatus = "HARDENED_PREFAB_AND_TESTED",
                    IsOfficial = true,
                    Notes = "Raw bounds 0.584 x 0.093 x 0.321 m match the documented 0.58 x 0.32 x 0.09 m within 5%. Three segmented box colliders derived from the mesh vertices approximate the plug-and-cord silhouette without exceeding Unity's 256-polygon convex-hull limit. Gloss map packed to metallic-gloss alpha; no metalness map was supplied, so metallic is zero. No LOD: 4,962 triangles on a small prop."
                }
            },
            new WrapperSpec
            {
                Key = "bridge",
                SourcePrefab = SourcePrefabDir + "/Bridge.prefab",
                WrapperName = "STR_Bridge_Kakoyto_A",
                WrapperPath = BridgeWrapper,
                ProvenanceFileName = "PROV_Bridge.asset",
                Collider = ColliderKind.Bridge,
                MarkStatic = true,
                Provenance = new ProvenanceValues
                {
                    AssetKey = "bridge",
                    DisplayName = "Bridge",
                    Publisher = "kakoyto",
                    Licence = "CC BY 4.0",
                    LicenceUrl = "https://creativecommons.org/licenses/by/4.0/",
                    SourceUrl = "https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974",
                    Attribution = "\"Bridge\" by kakoyto, licensed under CC BY 4.0 (https://creativecommons.org/licenses/by/4.0/). Changes: imported to Unity 6 URP; textures resized to 2048; URP Lit materials authored in Unity; Earth and Water diorama meshes excluded; metallic-gloss map generated for the bucket.",
                    OriginalArchive = "bridge.zip; bridge.fbx",
                    OriginalSha256 = "b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c; 0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8",
                    AcquisitionStatus = "ACQUIRED_AND_VERIFIED",
                    IntegrationStatus = "HARDENED_PREFAB_AND_TESTED",
                    IsOfficial = true,
                    Notes = "MeshCollider non-convex on the static bridge deck; convex collider on the bucket. Earth and Water diorama meshes excluded. No LOD: 5,036 triangles is already a low-poly structure."
                }
            },
            new WrapperSpec
            {
                Key = "radio",
                SourcePrefab = SourcePrefabDir + "/Prototype_Vintage_Radio.prefab",
                WrapperName = "PRP_Radio_Vintage_Prototype_A",
                WrapperPath = RadioWrapper,
                ProvenanceFileName = "PROV_Radio_Prototype.asset",
                Collider = ColliderKind.Box,
                AddRadioLod = true,
                Provenance = new ProvenanceValues
                {
                    AssetKey = "military_radio_prototype_alternative",
                    DisplayName = "Vintage Radio Transceiver (Poly Haven) - PROTOTYPE ONLY",
                    Publisher = "Poly Haven (Mateusz Sadek)",
                    Licence = "CC0 1.0",
                    LicenceUrl = "https://polyhaven.com/license",
                    SourceUrl = "https://polyhaven.com/a/vintage_radio_transceiver",
                    Attribution = "CC0 1.0; credit retained voluntarily: Vintage Radio Transceiver by Mateusz Sadek, Poly Haven.",
                    OriginalArchive = "vintage_radio_transceiver_2k.fbx",
                    OriginalSha256 = "739abdfe223e8e7250b4f67ef70d23af04d929e274e17bd537adc2831069e9b4",
                    AcquisitionStatus = "ALTERNATIVE_FOR_PROTOTYPE_ONLY",
                    IntegrationStatus = "IMPORTED_AS_PROTOTYPE_ONLY",
                    IsOfficial = false,
                    Notes = "NOT an official GAMORA asset and does not satisfy requirement 7. It is a prototype stand-in only. LOD0 is the full 42,350-triangle model; LOD1 is a single box impostor for distance. The official Military Radio remains PAID_NOT_ACQUIRED."
                }
            }
        };

        [MenuItem("LAST SIGNAL/Phase 3 - Harden Assets")]
        public static void RunAll()
        {
            try
            {
                L("LAST SIGNAL Phase 3 hardening started " + DateTime.UtcNow.ToString("u"));
                L("Unity " + Application.unityVersion + " | " + Application.platform);

                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                EnsureFolders();
                ConfigureGeneratedTextures();
                UpgradeMaterials();

                // The cable's segmented collider is built from its vertices, so
                // the source mesh must be readable for the duration of the build.
                SetModelReadable(AssetRoot + "/Power_Cable/Power_Cable_vgyiea1aw_Mid.fbx", true);

                foreach (var spec in Specs)
                {
                    var record = CreateOrUpdateProvenance(spec);
                    CreateWrapper(spec, record);
                }

                SetModelReadable(AssetRoot + "/Power_Cable/Power_Cable_vgyiea1aw_Mid.fbx", false);

                RebuildScene();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                WritePerformanceBaseline();
                CapturePreview();
                WriteHardeningReport();

                L("LAST_SIGNAL_PHASE3_OK");
                Debug.Log("LAST_SIGNAL_PHASE3_OK");
            }
            catch (Exception e)
            {
                L("FATAL: " + e);
                WriteHardeningReport();
                Debug.LogError("LAST_SIGNAL_PHASE3_FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        // --------------------------------------------------------------- folders

        static void EnsureFolders()
        {
            EnsureFolderPath(WrapperDir);
            EnsureFolderPath(DataDir);
            EnsureFolderPath(GeneratedTexDir);
            EnsureFolderPath("Assets/_Project/Scenes");
        }

        static void EnsureFolderPath(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            var current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        // --------------------------------------------------------------- textures

        static void SetModelReadable(string modelPath, bool readable)
        {
            var importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
            if (importer == null)
            {
                Warnings.Add("ModelImporter missing: " + modelPath);
                return;
            }
            if (importer.isReadable == readable) return;
            importer.isReadable = readable;
            importer.SaveAndReimport();
            L("Model readable=" + readable + ": " + modelPath);
        }

        static void ConfigureGeneratedTextures()
        {
            if (!AssetDatabase.IsValidFolder(GeneratedTexDir))
            {
                Warnings.Add("Generated texture folder missing: " + GeneratedTexDir);
                return;
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { GeneratedTexDir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    Warnings.Add("TextureImporter missing for " + path);
                    continue;
                }

                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = path.EndsWith("TEX_Radio_Prototype_LOD_1x1.png");
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = false;
                importer.maxTextureSize = 2048;
                importer.mipmapEnabled = true;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
                L("Generated texture configured linear: " + path);
            }
        }

        // -------------------------------------------------------------- materials

        static void UpgradeMaterials()
        {
            ConfigurePackedMaterial("M_Crate", GeneratedTexDir + "/TEX_Crate_MetallicGloss_512.png");
            ConfigurePackedMaterial("M_PowerCable", GeneratedTexDir + "/TEX_Cable_Power_MetallicGloss_2K.png");
            ConfigurePackedMaterial("M_Bucket", GeneratedTexDir + "/TEX_Bucket_Metal_MetallicGloss_2K.png");
            ConfigurePackedMaterial("M_Radio_Prototype", GeneratedTexDir + "/TEX_Radio_Vintage_MetallicGloss_2K.png");
            ConfigurePackedMaterial("M_Radio_Accessories", GeneratedTexDir + "/TEX_Radio_Accessories_MetallicGloss_2K.png");

            // The bridge's main timber has no metalness or roughness map in the
            // package, so it keeps explicit scalar values.
            ConfigureScalarMaterial("M_Bridge", 0.25f, 0f);
            ConfigureScalarMaterial("M_Ground", 0.12f, 0f);

            CreateOrUpdateLodMaterial();
        }

        static void ConfigurePackedMaterial(string materialName, string packedTexturePath)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/" + materialName + ".mat");
            if (mat == null)
            {
                Warnings.Add("Material missing: " + materialName);
                return;
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(packedTexturePath);
            if (texture == null)
            {
                Warnings.Add("Packed map missing for " + materialName + ": " + packedTexturePath);
                return;
            }

            mat.SetTexture("_MetallicGlossMap", texture);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.SetFloat("_Metallic", 1f);
            mat.SetFloat("_Smoothness", 1f);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            L("Packed metallic-gloss assigned: " + materialName + " <- " + packedTexturePath);
        }

        static void ConfigureScalarMaterial(string materialName, float smoothness, float metallic)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/" + materialName + ".mat");
            if (mat == null)
            {
                Warnings.Add("Material missing: " + materialName);
                return;
            }

            mat.SetTexture("_MetallicGlossMap", null);
            mat.DisableKeyword("_METALLICSPECGLOSSMAP");
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            L("Scalar material configured: " + materialName);
        }

        static void CreateOrUpdateLodMaterial()
        {
            var path = MaterialDir + "/M_Radio_Prototype_LOD.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }

            // Average sRGB colour of the radio diffuse map, computed by
            // Tools/generate_packed_maps.py from the original texture. A 1x1
            // texture keeps the proxy valid under the same material checks as
            // the detailed materials.
            var baseMap = AssetDatabase.LoadAssetAtPath<Texture2D>(
                GeneratedTexDir + "/TEX_Radio_Prototype_LOD_1x1.png");
            if (baseMap != null) mat.SetTexture("_BaseMap", baseMap);
            else Warnings.Add("Missing LOD proxy base map.");
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Smoothness", 0.25f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            L("LOD proxy material configured: " + path);
        }

        // ------------------------------------------------------------- provenance

        static AssetProvenanceRecord CreateOrUpdateProvenance(WrapperSpec spec)
        {
            var path = DataDir + "/" + spec.ProvenanceFileName;
            var record = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(path);
            if (record == null)
            {
                record = ScriptableObject.CreateInstance<AssetProvenanceRecord>();
                AssetDatabase.CreateAsset(record, path);
                L("Created provenance record: " + path);
            }

            var values = spec.Provenance;
            record.assetKey = values.AssetKey;
            record.displayName = values.DisplayName;
            record.publisher = values.Publisher;
            record.licence = values.Licence;
            record.licenceUrl = values.LicenceUrl;
            record.sourceUrl = values.SourceUrl;
            record.attribution = values.Attribution;
            record.originalArchive = values.OriginalArchive;
            record.originalSha256 = values.OriginalSha256;
            record.acquisitionStatus = values.AcquisitionStatus;
            record.integrationStatus = values.IntegrationStatus;
            record.isOfficialGamoraAsset = values.IsOfficial;
            record.notes = values.Notes;
            EditorUtility.SetDirty(record);
            return record;
        }

        // --------------------------------------------------------------- wrappers

        static void CreateWrapper(WrapperSpec spec, AssetProvenanceRecord record)
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(spec.SourcePrefab);
            if (source == null)
            {
                Warnings.Add("Source prefab missing: " + spec.SourcePrefab);
                return;
            }

            var root = new GameObject(spec.WrapperName);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            instance.transform.SetParent(root.transform, false);

            // A self-contained wrapper is easier to validate and cannot silently
            // inherit a future edit to the Phase 2 import prefab.
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;

            if (spec.Key == "bridge")
            {
                foreach (var t in instance.GetComponentsInChildren<Transform>(true).ToArray())
                {
                    if (t == instance.transform) continue;
                    var n = t.name.ToLowerInvariant();
                    if (n == "earth" || n == "water")
                    {
                        L("  excluding diorama mesh '" + t.name + "' from " + spec.WrapperName);
                        UnityEngine.Object.DestroyImmediate(t.gameObject);
                    }
                }
            }

            // The imported FBX roots carry their own file scale. Apply a measured
            // multiplier rather than an absolute scale, or the asset shrinks.
            var initialBounds = GetBounds(instance);
            float currentMax = Mathf.Max(initialBounds.size.x,
                Mathf.Max(initialBounds.size.y, initialBounds.size.z));
            if (spec.TargetMaxSize > 0f && currentMax > 0.0001f)
            {
                float factor = spec.TargetMaxSize / currentMax;
                instance.transform.localScale *= factor;
                L(string.Format("  scaled {0} by {1:F4} ({2:F3} m -> {3:F3} m)",
                    spec.Key, factor, currentMax, spec.TargetMaxSize));
            }

            var bounds = GetBounds(instance);
            instance.transform.position += new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);
            bounds = GetBounds(instance);

            AddColliders(root, instance, spec, bounds);
            ApplyShadows(instance);

            if (spec.AddRadioLod)
                AddRadioLod(root, instance, bounds);

            var provenance = root.AddComponent<AssetProvenance>();
            provenance.Configure(record);

            if (spec.AddInteraction)
            {
                var interactable = root.AddComponent<SimpleInteractable>();
                interactable.Configure(spec.TargetName, spec.Verb, 2.5f, spec.HoldDuration, spec.Priority);
            }

            if (spec.MarkStatic)
                MarkStatic(root);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, spec.WrapperPath);
            UnityEngine.Object.DestroyImmediate(root);

            var prefabBounds = GetBounds(prefab);
            int triangles = CountTriangles(prefab);
            int renderers = prefab.GetComponentsInChildren<Renderer>(true).Length;
            int colliders = prefab.GetComponentsInChildren<Collider>(true).Length;
            var lodGroup = prefab.GetComponent<LODGroup>();
            int lodCount = lodGroup != null ? lodGroup.GetLODs().Length : 0;

            L(string.Format(
                "Wrapper {0}: renderers={1}, triangles={2:N0}, colliders={3}, LODs={4}, bounds={5:F3} x {6:F3} x {7:F3} m",
                spec.WrapperPath, renderers, triangles, colliders, lodCount,
                prefabBounds.size.x, prefabBounds.size.y, prefabBounds.size.z));
        }

        static void AddColliders(GameObject root, GameObject visual, WrapperSpec spec, Bounds bounds)
        {
            foreach (var existing in root.GetComponentsInChildren<Collider>(true))
                UnityEngine.Object.DestroyImmediate(existing);

            switch (spec.Collider)
            {
                case ColliderKind.Box:
                    var rootBox = root.AddComponent<BoxCollider>();
                    rootBox.center = bounds.center;
                    rootBox.size = bounds.size;
                    L("  box collider " + spec.Key + " size=" + bounds.size.ToString("F3"));
                    break;

                case ColliderKind.MeshConvex:
                    foreach (var filter in visual.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if (filter.sharedMesh == null) continue;
                        var collider = filter.gameObject.AddComponent<MeshCollider>();
                        collider.sharedMesh = filter.sharedMesh;
                        collider.convex = true;
                        L("  convex mesh collider on " + filter.gameObject.name);
                    }
                    break;

                case ColliderKind.SegmentedBox:
                    AddSegmentedBoxColliders(visual, 3);
                    break;

                case ColliderKind.Bridge:
                    foreach (var filter in visual.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if (filter.sharedMesh == null) continue;

                        if (filter.gameObject.name.ToLowerInvariant().Contains("bridge"))
                        {
                            // The walkable deck keeps an accurate non-convex mesh
                            // collider; it is static and has no hull limit.
                            var collider = filter.gameObject.AddComponent<MeshCollider>();
                            collider.sharedMesh = filter.sharedMesh;
                            collider.convex = false;
                            L("  non-convex mesh collider on " + filter.gameObject.name);
                        }
                        else
                        {
                            // The bucket is decorative. A box avoids the convex hull
                            // limit and is cheaper than a hull.
                            var meshBounds = filter.sharedMesh.bounds;
                            var bucketBox = filter.gameObject.AddComponent<BoxCollider>();
                            bucketBox.center = meshBounds.center;
                            bucketBox.size = meshBounds.size + Vector3.one * 0.002f;
                            L("  box collider on decorative " + filter.gameObject.name);
                        }
                    }
                    break;
            }
        }

        static void AddSegmentedBoxColliders(GameObject visual, int segments)
        {
            foreach (var filter in visual.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null)
                {
                    Warnings.Add("Segmented collider skipped: no mesh on " + filter.gameObject.name);
                    continue;
                }
                if (!mesh.isReadable)
                {
                    Warnings.Add("Segmented collider skipped: mesh not readable on " + filter.gameObject.name);
                    continue;
                }

                var vertices = mesh.vertices;
                var meshBounds = mesh.bounds;

                int axis = 0;
                if (meshBounds.size.y > meshBounds.size.x && meshBounds.size.y >= meshBounds.size.z) axis = 1;
                else if (meshBounds.size.z > meshBounds.size.x && meshBounds.size.z > meshBounds.size.y) axis = 2;

                float min = meshBounds.min[axis];
                float max = meshBounds.max[axis];
                float step = (max - min) / segments;

                for (int segment = 0; segment < segments; segment++)
                {
                    float low = min + segment * step;
                    float high = segment == segments - 1 ? max : low + step;
                    bool any = false;
                    var segmentMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                    var segmentMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);

                    foreach (var vertex in vertices)
                    {
                        float coordinate = vertex[axis];
                        if (coordinate < low - 0.0001f || coordinate > high + 0.0001f) continue;
                        segmentMin = Vector3.Min(segmentMin, vertex);
                        segmentMax = Vector3.Max(segmentMax, vertex);
                        any = true;
                    }

                    if (!any) continue;

                    var box = filter.gameObject.AddComponent<BoxCollider>();
                    box.center = (segmentMin + segmentMax) * 0.5f;
                    box.size = segmentMax - segmentMin + Vector3.one * 0.002f;
                }

                L("  segmented box colliders on " + filter.gameObject.name + " (" + segments + " segments)");
            }
        }

        static void ApplyShadows(GameObject visual)
        {
            foreach (var renderer in visual.GetComponentsInChildren<Renderer>(true))
            {
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
        }

        static void AddRadioLod(GameObject root, GameObject visual, Bounds bounds)
        {
            var lod0 = visual.GetComponentsInChildren<Renderer>(true);
            if (lod0.Length == 0)
            {
                Warnings.Add("Radio LOD0 has no renderers.");
                return;
            }

            var proxy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var proxyCollider = proxy.GetComponent<Collider>();
            if (proxyCollider != null) UnityEngine.Object.DestroyImmediate(proxyCollider);
            proxy.name = "LOD1_BoxProxy";
            proxy.transform.SetParent(root.transform, false);
            proxy.transform.localPosition = new Vector3(0f, bounds.size.y * 0.5f, 0f);
            proxy.transform.localScale = bounds.size;

            var proxyRenderer = proxy.GetComponent<MeshRenderer>();
            proxyRenderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(
                MaterialDir + "/M_Radio_Prototype_LOD.mat");
            proxyRenderer.shadowCastingMode = ShadowCastingMode.Off;
            proxyRenderer.receiveShadows = true;

            var group = root.AddComponent<LODGroup>();
            group.SetLODS(new[]
            {
                new LOD(0.10f, lod0),
                new LOD(0.03f, new Renderer[] { proxyRenderer })
            });
            group.RecalculateBounds();
            L("  radio LOD group: LOD0=" + lod0.Length + " renderers, LOD1=1 box proxy");
        }

        static void MarkStatic(GameObject root)
        {
            var flags = StaticEditorFlags.BatchingStatic
                        | StaticEditorFlags.OccludeeStatic
                        | StaticEditorFlags.OccluderStatic
                        | StaticEditorFlags.ReflectionProbeStatic
                        | StaticEditorFlags.NavigationStatic;

            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(transform.gameObject, flags);

            L("  static flags applied to bridge wrapper");
        }

        // ------------------------------------------------------------------ scene

        static void RebuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.07f, 0.08f, 0.10f);
            camera.fieldOfView = 45f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 200f;
            cameraObject.transform.position = new Vector3(0f, 2.8f, -8.5f);
            cameraObject.transform.LookAt(new Vector3(0f, 1.0f, 2.0f));

            var sunObject = new GameObject("Directional Light");
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.45f;
            sun.color = new Color(1f, 0.96f, 0.9f);
            sun.shadows = LightShadows.Soft;
            sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            var fillObject = new GameObject("Fill Light");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.5f;
            fill.color = new Color(0.75f, 0.82f, 1f);
            fill.shadows = LightShadows.None;
            fillObject.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.38f, 0.42f);
            RenderSettings.fog = false;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(3f, 1f, 3f);
            var groundMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + "/M_Ground.mat");
            if (groundMaterial != null)
                ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

            PlaceWrapper(BridgeWrapper, "OFFICIAL_Bridge", new Vector3(0f, 0f, 5.5f), Quaternion.identity);
            PlaceWrapper(CrateWrapper, "OFFICIAL_Crate", new Vector3(-2.6f, 0f, 0.2f), Quaternion.Euler(0f, 12f, 0f));
            PlaceWrapper(CableWrapper, "OFFICIAL_Cable", new Vector3(-0.9f, 0f, 0.5f), Quaternion.Euler(0f, 20f, 0f));
            PlaceWrapper(RadioWrapper, "PROTOTYPE_Vintage_Radio_Not_Official", new Vector3(1.4f, 0f, 0.3f), Quaternion.Euler(0f, -18f, 0f));

            var probe = new GameObject("PlayerProbe");
            probe.transform.position = new Vector3(-2.6f, 0.9f, -1.3f);
            var sensor = probe.AddComponent<InteractionSensor>();
            sensor.Configure(probe.transform, 2.5f, true, 0.35f);

            AddLabel("OFFICIAL - Crate", new Vector3(-3.1f, 1.10f, 0.2f));
            AddLabel("OFFICIAL - Cable", new Vector3(-0.7f, 0.80f, 0.5f));
            AddLabel("OFFICIAL - Bridge", new Vector3(0f, 2.7f, 5.5f));
            AddLabel("PROTOTYPE - Poly Haven radio (not official)", new Vector3(1.8f, 1.15f, 0.3f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            L("Saved Phase 3 scene: " + ScenePath);
        }

        static GameObject PlaceWrapper(string prefabPath, string name, Vector3 position, Quaternion rotation)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Warnings.Add("Wrapper prefab missing for scene: " + prefabPath);
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name;
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            return instance;
        }

        static void AddLabel(string text, Vector3 position)
        {
            var label = new GameObject("Label_" + text);
            var mesh = label.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.fontSize = 32;
            mesh.characterSize = 0.035f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = Color.white;
            label.transform.position = position;
            // TextMesh's readable face points toward -Z, which is the camera side.
            label.transform.rotation = Quaternion.identity;
        }

        // --------------------------------------------------------------- capture

        static void CapturePreview()
        {
            try
            {
                var camera = UnityEngine.Object.FindFirstObjectByType<Camera>();
                if (camera == null)
                {
                    Warnings.Add("No camera for preview capture.");
                    return;
                }

                const int width = 1600, height = 900;
                var renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
                camera.targetTexture = renderTexture;
                camera.Render();
                RenderTexture.active = renderTexture;
                var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply();
                RenderTexture.active = null;
                camera.targetTexture = null;

                var bytes = texture.EncodeToPNG();
                var output = Path.Combine(AuditDir, "phase3_asset_hardening_scene.png");
                Directory.CreateDirectory(AuditDir);
                File.WriteAllBytes(output, bytes);
                L("Preview captured: " + output + " (" + bytes.Length.ToString("N0") + " B)");

                UnityEngine.Object.DestroyImmediate(texture);
                renderTexture.Release();
            }
            catch (Exception e)
            {
                Warnings.Add("Preview capture failed: " + e.Message);
                L("WARNING preview capture failed: " + e);
            }
        }

        // ---------------------------------------------------------------- report

        static void WritePerformanceBaseline()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int objects = 0, renderers = 0, triangles = 0;
            var materials = new HashSet<Material>();
            var textures = new HashSet<Texture>();

            foreach (var root in scene.GetRootGameObjects())
            {
                objects += root.GetComponentsInChildren<Transform>(true).Length;
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (!IsLod0Renderer(renderer)) continue;
                    renderers++;
                    foreach (var material in renderer.sharedMaterials)
                        if (material != null) materials.Add(material);
                    var filter = renderer.GetComponent<MeshFilter>();
                    if (filter != null && filter.sharedMesh != null)
                        triangles += filter.sharedMesh.triangles.Length / 3;
                }
            }

            foreach (var material in materials)
            {
                foreach (var property in material.GetTexturePropertyNames())
                {
                    var texture = material.GetTexture(property);
                    if (texture != null) textures.Add(texture);
                }
            }

            float textureMb = 0f;
            foreach (var texture in textures)
                textureMb += texture.width * texture.height * 4f * 1.33f / (1024f * 1024f);

            var sb = new StringBuilder();
            sb.AppendLine("LAST SIGNAL - PHASE 3 PERFORMANCE BASELINE");
            sb.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            sb.AppendLine("Unity: " + Application.unityVersion + " (" + Application.platform + ")");
            sb.AppendLine("Scene: " + ScenePath);
            sb.AppendLine();
            sb.AppendLine("Scene GameObjects (including inactive LOD1 proxies): " + objects);
            sb.AppendLine("Visible LOD0 renderers: " + renderers);
            sb.AppendLine("Visible LOD0 triangles: " + triangles.ToString("N0"));
            sb.AppendLine("Distinct materials: " + materials.Count);
            sb.AppendLine("Distinct textures: " + textures.Count);
            sb.AppendLine("Estimated uncompressed texture memory: " + textureMb.ToString("F1") + " MB");
            sb.AppendLine();
            sb.AppendLine("Per-wrapper totals:");
            foreach (var spec in Specs)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(spec.WrapperPath);
                if (prefab == null) continue;
                var lodGroup = prefab.GetComponent<LODGroup>();
                int prefabTriangles = 0;
                foreach (var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (filter.sharedMesh == null) continue;
                    if (lodGroup != null && lodGroup.GetLODs().Length > 1
                        && lodGroup.GetLODs()[1].renderers.Contains(filter.GetComponent<Renderer>()))
                        continue;
                    prefabTriangles += filter.sharedMesh.triangles.Length / 3;
                }
                var bounds = GetBounds(prefab);
                sb.AppendLine(string.Format(
                    "  {0}: {1:N0} triangles, {2} colliders, {3} LODs, bounds {4:F3} x {5:F3} x {6:F3} m",
                    spec.WrapperName, prefabTriangles,
                    prefab.GetComponentsInChildren<Collider>(true).Length,
                    lodGroup != null ? lodGroup.GetLODs().Length : 0,
                    bounds.size.x, bounds.size.y, bounds.size.z));
            }
            sb.AppendLine();
            sb.AppendLine("Notes:");
            sb.AppendLine("  - Texture memory is an uncompressed RGBA32-with-mips estimate, not a");
            sb.AppendLine("    platform measurement. Real memory is lower after compression.");
            sb.AppendLine("  - No frame-rate target is claimed here. The PlayMode test records a");
            sb.AppendLine("    batchmode editor frame interval as an observation only.");
            sb.AppendLine("  - No player build, device profile or thermal measurement was run.");

            Directory.CreateDirectory(AuditDir);
            File.WriteAllText(Path.Combine(AuditDir, "PHASE_3_PERFORMANCE_BASELINE.txt"), sb.ToString());
            L("Performance baseline written.");
        }

        static bool IsLod0Renderer(Renderer renderer)
        {
            var group = renderer.GetComponentInParent<LODGroup>();
            if (group == null) return true;
            var lods = group.GetLODs();
            return lods.Length > 0 && lods[0].renderers.Contains(renderer);
        }

        static void WriteHardeningReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("LAST SIGNAL - PHASE 3 ASSET HARDENING LOG");
            sb.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            sb.AppendLine("Unity: " + Application.unityVersion + " (" + Application.platform + ")");
            sb.AppendLine("Project: " + ProjectRoot);
            sb.AppendLine("Scene: " + ScenePath);
            sb.AppendLine();
            sb.AppendLine("Warnings: " + Warnings.Count);
            foreach (var warning in Warnings) sb.AppendLine("  - " + warning);
            sb.AppendLine();
            sb.AppendLine("---- LOG ----");
            sb.Append(Log);

            Directory.CreateDirectory(AuditDir);
            File.WriteAllText(Path.Combine(AuditDir, "PHASE_3_HARDENING_LOG.txt"), sb.ToString());
            File.WriteAllText(Path.Combine(ProjectRoot, "Phase3Report.txt"), sb.ToString());
        }

        // ------------------------------------------------------------- validation

        [MenuItem("LAST SIGNAL/Phase 3 - Validate Hardened Assets")]
        public static void ValidateAll()
        {
            var results = new StringBuilder();
            int failures = 0;

            void Check(bool ok, string message)
            {
                results.AppendLine((ok ? "PASS  " : "FAIL  ") + message);
                if (!ok) failures++;
            }

            results.AppendLine("LAST SIGNAL - PHASE 3 VALIDATION");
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
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(spec.WrapperPath);
                Check(prefab != null, "Wrapper prefab exists: " + spec.WrapperPath);
                if (prefab == null) continue;

                var provenance = prefab.GetComponent<AssetProvenance>();
                Check(provenance != null && provenance.HasRecord,
                    spec.Key + ": provenance component with record");
                if (provenance != null && provenance.Record != null)
                {
                    var record = provenance.Record;
                    Check(!string.IsNullOrEmpty(record.assetKey)
                          && !string.IsNullOrEmpty(record.displayName)
                          && !string.IsNullOrEmpty(record.publisher)
                          && !string.IsNullOrEmpty(record.licence)
                          && !string.IsNullOrEmpty(record.originalArchive)
                          && !string.IsNullOrEmpty(record.originalSha256),
                        spec.Key + ": provenance identity and hash fields populated");
                    Check(record.isOfficialGamoraAsset == spec.Provenance.IsOfficial,
                        spec.Key + ": official flag matches expectation");
                }

                var colliders = prefab.GetComponentsInChildren<Collider>(true);
                Check(colliders.Length > 0, spec.Key + ": has collider(s) (" + colliders.Length + ")");

                switch (spec.Collider)
                {
                    case ColliderKind.Box:
                        Check(colliders.Any(c => c is BoxCollider), spec.Key + ": has a BoxCollider");
                        break;
                    case ColliderKind.MeshConvex:
                        Check(colliders.Any(c => c is MeshCollider mc && mc.convex),
                            spec.Key + ": has a convex MeshCollider");
                        break;
                    case ColliderKind.SegmentedBox:
                        Check(colliders.Count(c => c is BoxCollider) >= 2,
                            spec.Key + ": has segmented BoxColliders (" + colliders.Length + ")");
                        Check(!colliders.Any(c => c is MeshCollider),
                            spec.Key + ": uses no convex MeshCollider (avoids the 256-polygon limit)");
                        break;
                    case ColliderKind.Bridge:
                        Check(colliders.Any(c => c is MeshCollider mc && !mc.convex),
                            spec.Key + ": has a non-convex MeshCollider");
                        break;
                }

                var bounds = GetBounds(prefab);
                Check(bounds.size.x > 0.001f && bounds.size.y > 0.001f && bounds.size.z > 0.001f,
                    string.Format("{0}: non-zero bounds ({1:F3} x {2:F3} x {3:F3} m)",
                        spec.Key, bounds.size.x, bounds.size.y, bounds.size.z));

                if (spec.Key == "crate")
                {
                    float max = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
                    Check(Mathf.Abs(max - 0.6f) <= 0.03f,
                        string.Format("crate: gameplay scale is 0.6 m (measured {0:F3} m)", max));
                }

                if (spec.Key == "cable")
                {
                    var measured = new[] { bounds.size.x, bounds.size.y, bounds.size.z };
                    var documented = new[] { 0.58f, 0.32f, 0.09f };
                    Array.Sort(measured);
                    Array.Sort(documented);
                    bool within = true;
                    for (int i = 0; i < 3; i++)
                    {
                        if (Mathf.Abs(measured[i] - documented[i]) / documented[i] > 0.05f)
                            within = false;
                    }
                    Check(within, "cable: measured bounds match documented size within 5%");
                }

                int missingMaterials = 0;
                int wrongShader = 0;
                int missingBaseMap = 0;
                foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var material in renderer.sharedMaterials)
                    {
                        if (material == null) { missingMaterials++; continue; }
                        if (material.shader == null || !material.shader.name.Contains("Universal Render Pipeline/Lit"))
                            wrongShader++;
                        if (material.GetTexture("_BaseMap") == null) missingBaseMap++;
                    }
                }
                Check(missingMaterials == 0, spec.Key + ": no missing materials");
                Check(wrongShader == 0, spec.Key + ": all materials use URP/Lit");
                Check(missingBaseMap == 0, spec.Key + ": every material has a _BaseMap");

                var lodGroup = prefab.GetComponent<LODGroup>();
                if (spec.AddRadioLod)
                {
                    Check(lodGroup != null, "radio: has a LODGroup");
                    if (lodGroup != null)
                    {
                        var lods = lodGroup.GetLODs();
                        Check(lods.Length == 2, "radio: LODGroup has two levels");
                        Check(lods.Length > 0 && lods[0].renderers.Length > 1,
                            "radio: LOD0 keeps the full multi-renderer model");
                        Check(lods.Length > 1 && lods[1].renderers.Length == 1,
                            "radio: LOD1 is a single proxy renderer");
                    }
                }
                else
                {
                    Check(lodGroup == null, spec.Key + ": no pointless LODGroup");
                }

                if (spec.AddInteraction)
                {
                    var interactable = prefab.GetComponent<SimpleInteractable>();
                    Check(interactable != null, spec.Key + ": has SimpleInteractable");
                    if (interactable != null)
                    {
                        var prompt = interactable.GetPrompt();
                        Check(prompt.IsValid, spec.Key + ": prompt is valid");
                        Check(prompt.Text == spec.Verb + " " + spec.TargetName,
                            spec.Key + ": prompt is '" + prompt.Text + "'");
                        Check(!prompt.Text.ToLowerInvariant().Contains("use"),
                            spec.Key + ": prompt does not say 'Use'");
                        Check(interactable.InteractionRange > 0f, spec.Key + ": interaction range > 0");
                        Check(prompt.HoldDuration > 0f, spec.Key + ": hold duration > 0");
                    }
                }

                Check(prefab.GetComponentsInChildren<Transform>(true)
                        .All(t => t.GetComponents<Component>().All(c => c != null)),
                    spec.Key + ": no missing scripts");
            }

            Check(File.Exists(Path.Combine(ProjectRoot, ScenePath)), "Verification scene exists");
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Check(scene.IsValid(), "Verification scene opens");
            Check(GameObject.Find("OFFICIAL_Crate") != null, "Scene contains OFFICIAL_Crate");
            Check(GameObject.Find("OFFICIAL_Cable") != null, "Scene contains OFFICIAL_Cable");
            Check(GameObject.Find("OFFICIAL_Bridge") != null, "Scene contains OFFICIAL_Bridge");
            Check(GameObject.Find("PROTOTYPE_Vintage_Radio_Not_Official") != null,
                "Scene contains labelled prototype radio");
            Check(GameObject.Find("PlayerProbe") != null, "Scene contains PlayerProbe");
            Check(UnityEngine.Object.FindFirstObjectByType<InteractionSensor>() != null,
                "Scene contains an InteractionSensor");
            Check(GameObject.Find("Main Camera") != null, "Scene contains Main Camera");
            Check(GameObject.Find("Directional Light") != null, "Scene contains Directional Light");
            Check(EditorBuildSettings.scenes.Any(s => s.path == ScenePath && s.enabled),
                "Verification scene is in build settings");

            foreach (var path in new[]
                     {
                         GeneratedTexDir + "/TEX_Crate_MetallicGloss_512.png",
                         GeneratedTexDir + "/TEX_Cable_Power_MetallicGloss_2K.png",
                         GeneratedTexDir + "/TEX_Bucket_Metal_MetallicGloss_2K.png",
                         GeneratedTexDir + "/TEX_Radio_Vintage_MetallicGloss_2K.png",
                         GeneratedTexDir + "/TEX_Radio_Accessories_MetallicGloss_2K.png"
                     })
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Check(importer != null && !importer.sRGBTexture,
                    "Packed map is linear: " + path);
            }

            foreach (var path in new[]
                     {
                         "Assets/ThirdParty/GAMORA_Official/Prefabs/Wooden_Crate.prefab",
                         "Assets/ThirdParty/GAMORA_Official/Prefabs/Power_Cable.prefab",
                         "Assets/ThirdParty/GAMORA_Official/Prefabs/Bridge.prefab",
                         "Assets/ThirdParty/GAMORA_Official/Prefabs/Prototype_Vintage_Radio.prefab"
                     })
            {
                Check(AssetDatabase.LoadAssetAtPath<GameObject>(path) != null,
                    "Original Phase 2 import prefab preserved: " + path);
            }

            var bridgeRecord = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(
                DataDir + "/PROV_Bridge.asset");
            Check(bridgeRecord != null
                  && bridgeRecord.attribution.Contains("CC BY 4.0")
                  && bridgeRecord.attribution.Contains("kakoyto"),
                "Bridge attribution names CC BY 4.0 and kakoyto");

            var radioRecord = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(
                DataDir + "/PROV_Radio_Prototype.asset");
            Check(radioRecord != null
                  && !radioRecord.isOfficialGamoraAsset
                  && radioRecord.acquisitionStatus == "ALTERNATIVE_FOR_PROTOTYPE_ONLY",
                "Radio remains labelled prototype-only and non-official");

            results.AppendLine();
            results.AppendLine(failures == 0
                ? "RESULT: ALL CHECKS PASSED"
                : "RESULT: " + failures + " CHECK(S) FAILED");

            var outputPath = Path.Combine(AuditDir, "PHASE_3_VALIDATION_REPORT.txt");
            Directory.CreateDirectory(AuditDir);
            File.WriteAllText(outputPath, results.ToString());

            if (failures > 0)
            {
                Debug.LogError("LAST_SIGNAL_PHASE3_VALIDATION_FAILED");
                EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("LAST_SIGNAL_PHASE3_VALIDATION_OK");
            }
        }

        // ------------------------------------------------------------------ stats

        static int CountTriangles(GameObject root)
        {
            int triangles = 0;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
                if (filter.sharedMesh != null) triangles += filter.sharedMesh.triangles.Length / 3;
            return triangles;
        }

        static Bounds GetBounds(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.zero);
            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        static void L(string message)
        {
            Log.AppendLine(message);
            Debug.Log("[LAST_SIGNAL] " + message);
        }
    }
}

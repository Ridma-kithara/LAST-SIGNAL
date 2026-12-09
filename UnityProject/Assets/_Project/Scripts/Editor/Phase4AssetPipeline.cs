using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using LastSignal.Provenance;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Imports the Blender-authored Phase 4 library into Unity: copies the FBX
    /// exports, configures model and texture importers, builds shared URP Lit
    /// materials from the custom texture set, assembles prefabs with colliders
    /// and LODs, and records provenance for every asset.
    /// </summary>
    public static class Phase4AssetPipeline
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";

        /// <summary>Absolute path of the Unity project (ProjectRoot/UnityProject).</summary>
        public const string UnityProjectPath =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject";

        public const string ModelRoot = "Assets/_Project/Art/Custom/Models";
        public const string MaterialRoot = "Assets/_Project/Art/Custom/Materials";
        public const string TextureRoot = "Assets/_Project/Art/Textures/Custom";
        public const string TerrainLayerRoot = "Assets/_Project/Art/Custom/TerrainLayers";
        public const string PrefabRoot = "Assets/_Project/Prefabs/Props/Phase4";
        public const string ProvenanceRoot = "Assets/_Project/Data/Provenance/Phase4";
        public const string RegisterPath =
            "Assets_Custom/Exports/PHASE4_CUSTOM_ASSET_REGISTER.json";
        public const string ExternalRegisterPath =
            "Assets_Custom/Exports/PHASE4_EXTERNAL_ASSET_REGISTER.json";

        public const string GroundLayerName = "Ground";
        public const string PlayerLayerName = "Player";
        public const string InteractableLayerName = "Interactable";

        [Serializable]
        public sealed class AssetEntry
        {
            public string name;
            public string category;
            public string blend;
            public string fbx;
            public string lod1_fbx;
            public string lod2_fbx;
            public float width_m;
            public float depth_m;
            public float height_m;
            public int triangles;
            public int lod1_triangles;
            public int lod2_triangles;
            public string[] materials;
            public bool external;
            public string publisher;
            public string licence;
            public string source_url;
        }

        [Serializable]
        public sealed class Register
        {
            public string generated_by;
            public string blender;
            public string units;
            public AssetEntry[] assets;
        }

        private sealed class MaterialSpec
        {
            public string blenderName;
            public string texture;
            public string texturePrefix = "TEX_Custom_";
            public string fullTexture;
            public string lodTexture;
            public float roughness;
            public float metallic;
            public float bumpScale = 0.85f;
            public Color tint = Color.white;
            public Color emission = Color.black;
            public float emissionStrength;
            public string metallicMap;
            public bool foliage;
            public bool doubleSided;
            public float cutoff = 0.35f;
            public float windStrength;
            public float windSpeed = 1.4f;
            public float translucency = 0.22f;
        }

        private static readonly MaterialSpec[] MaterialSpecs =
        {
            new MaterialSpec
            {
                blenderName = "MAT_Bark", fullTexture = "TEX_Bark_Jungle_2K",
                roughness = 0.88f, tint = new Color(0.42f, 0.36f, 0.29f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Bark_Jungle", fullTexture = "TEX_Bark_Jungle_2K",
                roughness = 0.9f, bumpScale = 0.9f,
                tint = new Color(0.38f, 0.33f, 0.26f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Bark_Palm", fullTexture = "TEX_Bark_Palm_2K",
                roughness = 0.88f, bumpScale = 0.85f,
                tint = new Color(0.58f, 0.50f, 0.40f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_Leaf", fullTexture = "TEX_Foliage_LeafAtlas_2K",
                foliage = true, doubleSided = true, roughness = 0.78f, bumpScale = 0f,
                cutoff = 0.34f, windStrength = 0.075f, windSpeed = 1.35f,
                translucency = 0.30f, tint = new Color(0.60f, 0.76f, 0.40f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_Bush", fullTexture = "TEX_Foliage_LeafAtlas_2K",
                foliage = true, doubleSided = true, roughness = 0.80f, bumpScale = 0f,
                cutoff = 0.34f, windStrength = 0.06f, windSpeed = 1.55f,
                translucency = 0.30f, tint = new Color(0.52f, 0.72f, 0.38f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_Palm", fullTexture = "TEX_Foliage_PalmAtlas_2K",
                foliage = true, doubleSided = true, roughness = 0.74f, bumpScale = 0f,
                cutoff = 0.32f, windStrength = 0.14f, windSpeed = 1.1f,
                translucency = 0.32f, tint = new Color(0.56f, 0.74f, 0.36f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_PalmDead", fullTexture = "TEX_Foliage_PalmAtlas_2K",
                foliage = true, doubleSided = true, roughness = 0.82f, bumpScale = 0f,
                cutoff = 0.32f, windStrength = 0.16f, windSpeed = 1.0f,
                translucency = 0.18f, tint = new Color(0.48f, 0.40f, 0.26f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_Fern", fullTexture = "TEX_Foliage_FernAtlas_1K",
                foliage = true, doubleSided = true, roughness = 0.80f, bumpScale = 0f,
                cutoff = 0.32f, windStrength = 0.09f, windSpeed = 1.6f,
                translucency = 0.30f, tint = new Color(0.50f, 0.72f, 0.36f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Foliage_Grass", fullTexture = "TEX_Foliage_Grass_512",
                foliage = true, doubleSided = true, roughness = 0.84f, bumpScale = 0f,
                cutoff = 0.30f, windStrength = 0.05f, windSpeed = 1.9f,
                translucency = 0.30f, tint = new Color(0.56f, 0.76f, 0.38f)
            },
            new MaterialSpec { blenderName = "MAT_Leaf", texture = "Leaf", roughness = 0.72f, bumpScale = 0.45f },
            new MaterialSpec { blenderName = "MAT_Grass", texture = "Grass", roughness = 0.86f, bumpScale = 0.22f },
            new MaterialSpec
            {
                blenderName = "MAT_Rock_Basalt", fullTexture = "TEX_Terrain_Rock_2K",
                roughness = 0.92f, bumpScale = 1.0f,
                tint = new Color(0.52f, 0.52f, 0.48f)
            },
            new MaterialSpec { blenderName = "MAT_Sand", fullTexture = "TEX_Terrain_Sand_2K", roughness = 0.96f, bumpScale = 0.45f },
            new MaterialSpec { blenderName = "MAT_Wood_Timber", fullTexture = "TEX_Wood_Planks_1K", roughness = 0.84f },
            new MaterialSpec { blenderName = "MAT_Driftwood", fullTexture = "TEX_Wood_Planks_1K", roughness = 0.9f },
            new MaterialSpec { blenderName = "MAT_Concrete", fullTexture = "TEX_Concrete_1K", roughness = 0.9f },
            new MaterialSpec { blenderName = "MAT_Metal_Painted", fullTexture = "TEX_Metal_Plate_1K", roughness = 0.5f, metallic = 0.65f },
            new MaterialSpec { blenderName = "MAT_Metal_Rust", fullTexture = "TEX_Metal_Rust_1K", roughness = 0.86f, metallic = 0.2f },
            new MaterialSpec { blenderName = "MAT_Thatch", texture = "Thatch", roughness = 0.92f },
            new MaterialSpec { blenderName = "MAT_Dirt", fullTexture = "TEX_Terrain_Mud_2K", roughness = 0.97f },
            new MaterialSpec
            {
                blenderName = "MAT_Emissive_Red", texture = "Metal", roughness = 0.4f,
                emission = new Color(1f, 0.12f, 0.06f), emissionStrength = 7f
            },
            // Poly Haven CC0 scans. Fern and grass are opaque geometry (no
            // alpha cards), so they use the full Lit path with normal maps and
            // double-sided culling. The rock uses the converted ARM mask for
            // metallic/smoothness/occlusion.
            new MaterialSpec
            {
                blenderName = "MAT_PH_Fern", fullTexture = "TEX_PH_Fern_2K",
                roughness = 0.76f, bumpScale = 1.0f, doubleSided = true,
                tint = new Color(0.82f, 0.90f, 0.66f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_PH_Grass", fullTexture = "TEX_PH_Grass_2K",
                roughness = 0.80f, bumpScale = 1.0f, doubleSided = true,
                tint = new Color(0.85f, 0.92f, 0.70f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_PH_Rock", fullTexture = "TEX_PH_Rock_2K",
                metallicMap = "TEX_PH_Rock_Mask",
                roughness = 0.90f, bumpScale = 1.0f
            },
            // Original field radio: 4K hero textures with 1K LOD variants.
            new MaterialSpec
            {
                blenderName = "MAT_Radio_Paint_4K", texture = "Paint_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Paint_1K",
                roughness = 0.58f, metallic = 0.18f, bumpScale = 0.7f,
                tint = new Color(0.92f, 0.95f, 0.86f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_Metal_4K", texture = "Metal_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Metal_1K",
                roughness = 0.34f, metallic = 0.88f, bumpScale = 0.55f
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_Rubber_4K", texture = "Rubber_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Rubber_1K",
                roughness = 0.90f, metallic = 0.0f, bumpScale = 0.9f,
                tint = new Color(0.85f, 0.85f, 0.82f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_Label_4K", texture = "Label_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Label_1K",
                roughness = 0.62f, metallic = 0.0f, bumpScale = 0.25f,
                tint = new Color(0.72f, 0.70f, 0.60f)
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_Screen", texture = "Metal_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Metal_1K",
                roughness = 0.42f, metallic = 0.0f, bumpScale = 0.1f,
                tint = new Color(0.012f, 0.03f, 0.018f),
                emission = new Color(0.04f, 0.18f, 0.08f), emissionStrength = 0.6f
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_DisplayInk", texture = "Metal_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Metal_1K",
                roughness = 0.30f, metallic = 0.0f, bumpScale = 0.1f,
                tint = new Color(0.20f, 0.60f, 0.30f),
                emission = new Color(0.42f, 1.0f, 0.58f), emissionStrength = 8f
            },
            new MaterialSpec
            {
                blenderName = "MAT_Radio_DarkPlastic", texture = "Rubber_4K",
                texturePrefix = "TEX_Radio_", lodTexture = "TEX_Radio_Rubber_1K",
                roughness = 0.78f, metallic = 0.05f, bumpScale = 0.7f,
                tint = new Color(0.55f, 0.55f, 0.52f)
            },
        };

        private static readonly Dictionary<string, Material> materialLookup =
            new Dictionary<string, Material>();

        public static int LayerGround { get; private set; }
        public static int LayerPlayer { get; private set; }
        public static int LayerInteractable { get; private set; }

        // ------------------------------------------------------------------ run

        public static void Run()
        {
            EnsureFolders();
            Register custom = LoadRegister();
            Register external = LoadExternalRegister();
            Register[] all = { custom, external };
            EnsureLayers();
            foreach (Register register in all) CopyModels(register);
            AssetDatabase.Refresh();
            ConfigureTextures();
            foreach (Register register in all) ConfigureModels(register);
            CreateSharedMaterials();
            CreateTerrainLayers();
            foreach (Register register in all) CreatePrefabs(register);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[PHASE4] Asset pipeline complete: " + custom.assets.Length +
                      " in-house + " + external.assets.Length + " external assets.");
        }

        // -------------------------------------------------------------- helpers

        public static Register LoadRegister()
        {
            string absolute = Path.Combine(ProjectRoot, RegisterPath);
            if (!File.Exists(absolute))
                throw new FileNotFoundException("Missing Phase 4 asset register", absolute);
            Register register = JsonUtility.FromJson<Register>(File.ReadAllText(absolute));
            if (register?.assets == null || register.assets.Length == 0)
                throw new InvalidOperationException("Phase 4 register contains no assets.");
            return register;
        }

        public static Register LoadExternalRegister()
        {
            string absolute = Path.Combine(ProjectRoot, ExternalRegisterPath);
            if (!File.Exists(absolute))
            {
                Debug.LogWarning("[PHASE4] No external asset register at " + absolute);
                return new Register { assets = Array.Empty<AssetEntry>() };
            }
            Register register = JsonUtility.FromJson<Register>(File.ReadAllText(absolute));
            if (register?.assets == null)
                register = new Register { assets = Array.Empty<AssetEntry>() };
            return register;
        }

        public static void EnsureFolders()
        {
            foreach (string folder in new[]
                     {
                         ModelRoot, MaterialRoot, TextureRoot, TerrainLayerRoot,
                         PrefabRoot, ProvenanceRoot, "Assets/_Project/Art/Custom",
                         "Assets/_Project/Scenes",
                     })
                EnsureAssetFolder(folder);
        }

        public static void EnsureAssetFolder(string assetFolder)
        {
            if (AssetDatabase.IsValidFolder(assetFolder)) return;
            string parent = Path.GetDirectoryName(assetFolder);
            if (string.IsNullOrEmpty(parent)) return;
            parent = parent.Replace('\\', '/');
            EnsureAssetFolder(parent);
            string leaf = Path.GetFileName(assetFolder);
            if (!string.IsNullOrEmpty(leaf))
                AssetDatabase.CreateFolder(parent, leaf);
        }

        public static void EnsureLayers()
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (asset == null || asset.Length == 0) return;
            var tagManager = new SerializedObject(asset[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            LayerGround = EnsureLayer(layers, 8, GroundLayerName);
            LayerInteractable = EnsureLayer(layers, 9, InteractableLayerName);
            LayerPlayer = EnsureLayer(layers, 10, PlayerLayerName);
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static int EnsureLayer(SerializedProperty layers, int index, string name)
        {
            if (layers == null || index >= layers.arraySize) return 0;
            SerializedProperty slot = layers.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(slot.stringValue)) slot.stringValue = name;
            return index;
        }

        private static int LayerIndex(string name)
        {
            int index = LayerMask.NameToLayer(name);
            return index < 0 ? 0 : index;
        }

        // --------------------------------------------------------------- models

        private static void CopyModels(Register register)
        {
            foreach (AssetEntry entry in register.assets)
            {
                CopyModel(entry.fbx, entry);
                if (!string.IsNullOrEmpty(entry.lod1_fbx))
                    CopyModel(entry.lod1_fbx, entry, "_LOD1");
                if (!string.IsNullOrEmpty(entry.lod2_fbx))
                    CopyModel(entry.lod2_fbx, entry, "_LOD2");
            }
        }

        private static void CopyModel(string relative, AssetEntry entry, string suffix = "")
        {
            string source = Path.Combine(ProjectRoot, relative);
            if (!File.Exists(source))
                throw new FileNotFoundException("Missing FBX export", source);
            string destinationFolder = Path.Combine(UnityProjectPath, ModelRoot, entry.category);
            Directory.CreateDirectory(destinationFolder);
            string destination = Path.Combine(destinationFolder, entry.name + suffix + ".fbx");
            File.Copy(source, destination, true);
            string assetPath = ModelRoot + "/" + entry.category + "/" + entry.name + suffix + ".fbx";
            AssetDatabase.ImportAsset(assetPath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }

        private static void ConfigureTextures()
        {
            string absolute = Path.Combine(UnityProjectPath, TextureRoot);
            if (!Directory.Exists(absolute)) return;
            foreach (string file in Directory.GetFiles(absolute, "*.png"))
            {
                string assetPath = TextureRoot + "/" + Path.GetFileName(file);
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                string stem = Path.GetFileNameWithoutExtension(file);
                bool normal = stem.EndsWith("_N") || stem.Contains("Water_Normal");
                bool mask = stem.EndsWith("_Mask");
                bool foliage = stem.Contains("_Foliage_");
                bool radio = stem.Contains("_Radio_");
                bool highResolution = stem.Contains("_Terrain_") ||
                                      stem.Contains("_Bark_") ||
                                      stem.Contains("_PH_") ||
                                      foliage;
                importer.textureType = normal
                    ? TextureImporterType.NormalMap
                    : TextureImporterType.Default;
                importer.sRGBTexture = !normal && !mask;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = foliage && !normal && !mask;
                if (radio)
                {
                    importer.maxTextureSize = stem.Contains("_4K") ? 4096 : 1024;
                    importer.textureCompression = TextureImporterCompression.CompressedHQ;
                }
                else if (highResolution)
                {
                    importer.maxTextureSize = 2048;
                    importer.textureCompression = TextureImporterCompression.CompressedHQ;
                }
                else
                {
                    importer.maxTextureSize = 1024;
                    importer.textureCompression = TextureImporterCompression.CompressedHQ;
                }
                importer.mipmapEnabled = true;
                importer.streamingMipmaps = true;
                importer.mipMapBias = 0f;
                importer.wrapMode = foliage ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 8;
                importer.SaveAndReimport();
            }
        }

        private static void ConfigureModels(Register register)
        {
            foreach (AssetEntry entry in register.assets)
            {
                ConfigureModel(ModelRoot + "/" + entry.category + "/" + entry.name + ".fbx");
                if (!string.IsNullOrEmpty(entry.lod1_fbx))
                    ConfigureModel(ModelRoot + "/" + entry.category + "/" + entry.name + "_LOD1.fbx");
                if (!string.IsNullOrEmpty(entry.lod2_fbx))
                    ConfigureModel(ModelRoot + "/" + entry.category + "/" + entry.name + "_LOD2.fbx");
            }
        }

        private static void ConfigureModel(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning("[PHASE4] Missing model importer for " + assetPath);
                return;
            }

            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importBlendShapes = false;
            importer.importVisibility = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.optimizeMeshPolygons = true;
            importer.optimizeMeshVertices = true;
            importer.weldVertices = true;
            importer.addCollider = false;
            importer.isReadable = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
        }

        // ------------------------------------------------------------ materials

        private static void CreateSharedMaterials()
        {
            materialLookup.Clear();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException("URP Lit shader is missing.");

            foreach (MaterialSpec spec in MaterialSpecs)
            {
                CreateMaterial(spec, false);
                if (!string.IsNullOrEmpty(spec.lodTexture))
                    CreateMaterial(spec, true);
            }
        }

        private static void CreateMaterial(MaterialSpec spec, bool lodVariant)
        {
            Shader shader = Shader.Find(spec.foliage ? "LAST SIGNAL/Foliage" : "Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException(
                    "Required shader missing for " + spec.blenderName +
                    (spec.foliage ? " (LAST SIGNAL/Foliage)" : " (URP Lit)"));
            string suffix = lodVariant ? "_1K" : "";
            string name = "Phase4_" + spec.blenderName + suffix;
            string path = MaterialRoot + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = name;

            string baseTexture = lodVariant
                ? spec.lodTexture
                : (!string.IsNullOrEmpty(spec.fullTexture)
                    ? spec.fullTexture
                    : spec.texturePrefix + spec.texture +
                      (spec.texturePrefix == "TEX_Custom_" ? "_512" : ""));
            Texture2D baseMap = LoadTexture(baseTexture);
            Texture2D normalMap = spec.foliage ? null : LoadTexture(baseTexture + "_N");
            material.SetTexture("_BaseMap", baseMap);
            material.SetColor("_BaseColor", spec.tint);

            if (spec.foliage)
            {
                material.SetFloat("_Cutoff", spec.cutoff);
                material.SetFloat("_Smoothness", Mathf.Clamp01(1f - spec.roughness));
                material.SetFloat("_Metallic", 0f);
                material.SetFloat("_WindStrength", spec.windStrength);
                material.SetFloat("_WindSpeed", spec.windSpeed);
                material.SetFloat("_Translucency", spec.translucency);
                material.SetFloat("_NormalStrength", 0f);
                material.SetFloat("_Cull", spec.doubleSided ? 0f : 2f);
                material.SetFloat("_AlphaClip", 1f);
                material.EnableKeyword("_ALPHATEST_ON");
                material.renderQueue = (int)RenderQueue.AlphaTest;
                material.enableInstancing = true;
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.doubleSidedGI = spec.doubleSided;
            }
            else
            {
                material.SetTexture("_BumpMap", normalMap);
                if (normalMap != null) material.EnableKeyword("_NORMALMAP");
                else material.DisableKeyword("_NORMALMAP");
                Texture2D metallicMap = string.IsNullOrEmpty(spec.metallicMap)
                    ? null
                    : LoadTexture(spec.metallicMap);
                material.SetTexture("_MetallicGlossMap", metallicMap);
                material.SetTexture("_OcclusionMap", metallicMap);
                if (metallicMap != null)
                {
                    material.EnableKeyword("_METALLICSPECGLOSSMAP");
                    material.EnableKeyword("_OCCLUSIONMAP");
                }
                else
                {
                    material.DisableKeyword("_METALLICSPECGLOSSMAP");
                    material.DisableKeyword("_OCCLUSIONMAP");
                }
                material.SetFloat("_BumpScale", spec.bumpScale);
                material.SetFloat("_Smoothness", Mathf.Clamp01(1f - spec.roughness));
                material.SetFloat("_Metallic", spec.metallic);
                material.SetFloat("_Surface", 0f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_AlphaClip", 0f);
                material.SetFloat("_Cull", spec.doubleSided ? 0f : (float)CullMode.Back);
                material.SetFloat("_ReceiveShadows", 1f);
                material.SetFloat("_WorkflowMode", 1f);
                material.enableInstancing = true;
                material.globalIlluminationFlags =
                    MaterialGlobalIlluminationFlags.RealtimeEmissive;

                if (spec.emissionStrength > 0f)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", spec.emission * spec.emissionStrength);
                }
                else
                {
                    material.DisableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", Color.black);
                }

                material.renderQueue = (int)RenderQueue.Geometry;
            }

            EditorUtility.SetDirty(material);
            if (!lodVariant) materialLookup[spec.blenderName] = material;
        }

        private static Material GetLodMaterial(Material source)
        {
            if (source == null) return null;
            if (!source.name.Contains("_4K")) return source;
            string lodName = source.name.Replace("_4K", "_1K");
            var material = AssetDatabase.LoadAssetAtPath<Material>(
                MaterialRoot + "/" + lodName + ".mat");
            return material != null ? material : source;
        }

        private static Texture2D LoadTexture(string name)
        {
            string path = TextureRoot + "/" + name + ".png";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null) Debug.LogWarning("[PHASE4] Missing texture: " + path);
            return texture;
        }

        public static Material GetMaterial(string blenderMaterialName)
        {
            if (materialLookup.Count == 0)
            {
                foreach (MaterialSpec spec in MaterialSpecs)
                {
                    var material = AssetDatabase.LoadAssetAtPath<Material>(
                        MaterialRoot + "/Phase4_" + spec.blenderName + ".mat");
                    if (material != null) materialLookup[spec.blenderName] = material;
                }
            }
            materialLookup.TryGetValue(blenderMaterialName, out Material found);
            return found;
        }

        // -------------------------------------------------------- terrain layers

        private static void CreateTerrainLayers()
        {
            // Eight layers give the shoreline and forest floor room to read as
            // distinct materials. URP renders layers 4-7 through the terrain add
            // pass; the material layer count below must match.
            CreateTerrainLayer("TL_WetSand", "TEX_Terrain_WetSand_2K", 3.5f,
                new Color(0.70f, 0.63f, 0.50f), 0.14f, 0.9f);
            CreateTerrainLayer("TL_Sand", "TEX_Terrain_Sand_2K", 5.5f,
                new Color(1.18f, 1.07f, 0.88f), 0.05f, 0.95f);
            CreateTerrainLayer("TL_Grass", "TEX_Terrain_GrassLush_2K", 4.5f,
                new Color(0.52f, 0.80f, 0.30f), 0.04f, 1.05f);
            CreateTerrainLayer("TL_ForestFloor", "TEX_Terrain_Forest_2K", 5.0f,
                new Color(0.34f, 0.47f, 0.21f), 0.04f, 0.95f);
            CreateTerrainLayer("TL_Mud", "TEX_Terrain_Mud_2K", 5.5f,
                new Color(0.50f, 0.42f, 0.30f), 0.10f, 0.8f);
            CreateTerrainLayer("TL_Rock", "TEX_Terrain_Rock_2K", 9.0f,
                new Color(0.54f, 0.54f, 0.50f), 0.05f, 0.9f);
            CreateTerrainLayer("TL_Cliff", "TEX_Terrain_Cliff_2K", 12.0f,
                new Color(0.50f, 0.48f, 0.44f), 0.05f, 0.95f);
            CreateTerrainLayer("TL_Moss", "TEX_Terrain_Moss_2K", 4.5f,
                new Color(0.32f, 0.54f, 0.21f), 0.04f, 0.9f);
        }

        private static void CreateTerrainLayer(string name, string textureName, float tile,
            Color tint, float smoothness, float normalScale)
        {
            string path = TerrainLayerRoot + "/" + name + ".terrainlayer";
            var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (layer == null)
            {
                layer = new TerrainLayer();
                AssetDatabase.CreateAsset(layer, path);
            }
            layer.diffuseTexture = LoadTexture(textureName);
            layer.normalMapTexture = LoadTexture(textureName + "_N");
            layer.tileSize = new Vector2(tile, tile);
            layer.tileOffset = new Vector2(0.37f * name.Length, 0.61f * name.Length);
            layer.diffuseRemapMax = tint;
            layer.diffuseRemapMin = Vector4.zero;
            // Constant smoothness keeps the terrain from mirroring the bright
            // sky through the albedo alpha channel.
            layer.smoothnessSource = (TerrainLayerSmoothnessSource)0;
            layer.smoothness = smoothness;
            layer.metallic = 0f;
            layer.normalScale = normalScale;
            layer.specular = new Color(0.02f, 0.02f, 0.02f, 1f);
            EditorUtility.SetDirty(layer);
        }

        // -------------------------------------------------------------- prefabs

        private static void CreatePrefabs(Register register)
        {
            foreach (AssetEntry entry in register.assets)
                CreatePrefab(entry);
        }

        private static void CreatePrefab(AssetEntry entry)
        {
            string modelPath = ModelRoot + "/" + entry.category + "/" + entry.name + ".fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null)
            {
                Debug.LogError("[PHASE4] Could not load model " + modelPath);
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = entry.name;
            instance.transform.position = Vector3.zero;
            Quaternion sourceRotation = instance.transform.rotation;
            instance.transform.rotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;

            // External FBX files carry a -90 degree axis-conversion rotation on
            // their root. Scatter code writes a yaw onto the prefab root, which
            // would discard that conversion and lay the plant on its side. Push
            // the conversion down to the mesh children so the prefab root is
            // safe to rotate.
            if (entry.external &&
                Quaternion.Angle(sourceRotation, Quaternion.identity) > 0.01f)
            {
                foreach (Transform child in instance.transform)
                    child.rotation = sourceRotation * child.rotation;
            }

            ApplyMaterials(instance, entry);
            AddCollider(instance, entry);
            Renderer[] lod0 = CaptureRenderers(instance);
            if (!string.IsNullOrEmpty(entry.lod1_fbx))
                AddLod(instance, entry, lod0);
            AddProvenance(instance, entry);

            string prefabPath = PrefabRoot + "/" + entry.name + ".prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            UnityEngine.Object.DestroyImmediate(instance);

            Bounds bounds = CalculateBounds(prefab);
            if (bounds.size.y > 0.01f)
            {
                float ratio = bounds.size.y / Mathf.Max(entry.height_m, 0.01f);
                if (ratio < 0.9f || ratio > 1.1f)
                    Debug.LogWarning(string.Format(
                        "[PHASE4] {0} imported height {1:F3} m differs from Blender {2:F3} m",
                        entry.name, bounds.size.y, entry.height_m));
            }
        }

        private static void ApplyMaterials(GameObject root, AssetEntry entry)
        {
            string[] names = entry.materials ?? Array.Empty<string>();
            foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                int count = renderer.sharedMaterials.Length;
                var materials = new Material[count];
                for (int i = 0; i < count; i++)
                {
                    string blenderName = names.Length == 0
                        ? "MAT_Rock_Basalt"
                        : names[Mathf.Min(i, names.Length - 1)];
                    materials[i] = GetMaterial(blenderName);
                }
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                if (entry.category == "Vegetation" && entry.name.Contains("Grass"))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private static Renderer[] CaptureRenderers(GameObject root)
        {
            return root.GetComponentsInChildren<MeshRenderer>(true);
        }

        private static void AddCollider(GameObject root, AssetEntry entry)
        {
            bool vegetation = entry.category == "Vegetation";
            bool ground = !vegetation && entry.category != "Environment";

            if (vegetation)
            {
                // Low ground cover is walked through; every tree, palm and
                // mangrove still gets a trunk collider.
                if (entry.name.Contains("Fern") || entry.name.Contains("Bush") ||
                    entry.name.Contains("Grass")) return;

                var capsule = root.AddComponent<CapsuleCollider>();
                float radius = Mathf.Clamp(Mathf.Max(entry.width_m, entry.depth_m) * 0.09f, 0.16f, 0.35f);
                capsule.radius = radius;
                capsule.height = Mathf.Max(entry.height_m, 1f);
                capsule.center = new Vector3(0f, entry.height_m * 0.5f, 0f);
                return;
            }

            if (entry.category == "Environment") return;

            if (entry.external)
            {
                Mesh mesh = FindMesh(root);
                MeshFilter filter = root.GetComponentInChildren<MeshFilter>(true);
                if (mesh != null && filter != null)
                {
                    var externalCollider = filter.gameObject.AddComponent<MeshCollider>();
                    externalCollider.sharedMesh = mesh;
                    externalCollider.convex = false;
                }
                if (ground) SetLayerRecursive(root, LayerGround != 0 ? LayerGround : 8);
                return;
            }

            var meshCollider = root.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = FindMesh(root);
            meshCollider.convex = false;

            if (ground) SetLayerRecursive(root, LayerGround != 0 ? LayerGround : 8);
        }

        private static Mesh FindMesh(GameObject root)
        {
            MeshFilter filter = root.GetComponentInChildren<MeshFilter>(true);
            return filter != null ? filter.sharedMesh : null;
        }

        private static void AddLod(GameObject root, AssetEntry entry, Renderer[] lod0)
        {
            Renderer lod1 = CreateLodRenderer(root, entry, "LOD1", "_LOD1.fbx", 0.38f);
            Renderer lod2 = CreateLodRenderer(root, entry, "LOD2", "_LOD2.fbx", 0.15f);
            if (lod1 == null) return;

            var group = root.AddComponent<LODGroup>();
            float near = 0.60f, mid = 0.22f, far = 0.05f;
            // Small ground cover is a few pixels tall at gameplay distance.
            // The generic 0.60/0.22/0.05 thresholds switched a 1 m grass clump
            // to its 2-triangle proxy within a few metres, which erased the
            // entire field from the mid-ground. Keep LOD0 much longer for the
            // understory; the triangle budget is still small.
            if (entry.name.Contains("Grass"))
            {
                near = 0.030f; mid = 0.012f; far = 0.003f;
            }
            else if (entry.name.Contains("Fern"))
            {
                near = 0.060f; mid = 0.024f; far = 0.006f;
            }
            else if (entry.name.Contains("Bush"))
            {
                near = 0.110f; mid = 0.045f; far = 0.012f;
            }
            else if (entry.name.Contains("_PH_"))
            {
                // Scanned ground cover needs its dense mesh close to the
                // camera; rocks keep LOD0 a little longer because silhouette
                // matters more than triangle count.
                near = entry.name.StartsWith("ROCK_") ? 0.18f : 0.10f;
                mid = entry.name.StartsWith("ROCK_") ? 0.060f : 0.035f;
                far = 0.010f;
            }
            else if (entry.name.StartsWith("ROCK_"))
            {
                near = 0.18f; mid = 0.060f; far = 0.015f;
            }
            if (lod2 != null)
            {
                group.SetLODs(new[]
                {
                    new LOD(near, lod0),
                    new LOD(mid, new Renderer[] { lod1 }),
                    new LOD(far, new Renderer[] { lod2 }),
                });
            }
            else
            {
                group.SetLODs(new[]
                {
                    new LOD(near, lod0),
                    new LOD(Mathf.Min(far, 0.06f), new Renderer[] { lod1 }),
                });
            }
            group.RecalculateBounds();
        }

        private static Renderer CreateLodRenderer(GameObject root, AssetEntry entry,
            string lodName, string suffix, float screenRelativeTransitionHeight)
        {
            string lodPath = ModelRoot + "/" + entry.category + "/" + entry.name + suffix;
            var lodModel = AssetDatabase.LoadAssetAtPath<GameObject>(lodPath);
            if (lodModel == null) return null;

            var lodInstance = (GameObject)PrefabUtility.InstantiatePrefab(lodModel);
            MeshFilter sourceFilter = lodInstance.GetComponentInChildren<MeshFilter>(true);
            if (sourceFilter == null)
            {
                UnityEngine.Object.DestroyImmediate(lodInstance);
                return null;
            }

            var lodObject = new GameObject(lodName);
            lodObject.transform.SetParent(root.transform, false);
            // Preserve the FBX axis-conversion rotation. External LOD meshes
            // use the same rotated vertex basis as LOD0; dropping it makes the
            // proxy lie flat while LOD0 stands upright.
            lodObject.transform.localRotation = sourceFilter.transform.rotation;
            var filter = lodObject.AddComponent<MeshFilter>();
            filter.sharedMesh = sourceFilter.sharedMesh;
            var renderer = lodObject.AddComponent<MeshRenderer>();
            var reference = root.GetComponentInChildren<MeshRenderer>(true);
            Material[] sourceMaterials = reference != null
                ? reference.sharedMaterials
                : sourceFilter.GetComponent<MeshRenderer>().sharedMaterials;
            var lodMaterials = new Material[sourceMaterials.Length];
            for (int i = 0; i < sourceMaterials.Length; i++)
                lodMaterials[i] = GetLodMaterial(sourceMaterials[i]);
            renderer.sharedMaterials = lodMaterials;
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
            UnityEngine.Object.DestroyImmediate(lodInstance);
            return renderer;
        }

        private static void AddProvenance(GameObject root, AssetEntry entry)
        {
            string recordPath = ProvenanceRoot + "/PROV_" + entry.name + ".asset";
            var record = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(recordPath);
            if (record == null)
            {
                record = ScriptableObject.CreateInstance<AssetProvenanceRecord>();
                AssetDatabase.CreateAsset(record, recordPath);
            }

            bool external = entry.external;
            record.assetKey = (external ? "EXTERNAL_" : "CUSTOM_") + entry.name;
            record.displayName = entry.name;
            record.publisher = external && !string.IsNullOrEmpty(entry.publisher)
                ? entry.publisher
                : "LAST SIGNAL (in-house)";
            bool radio = entry.name.StartsWith("PROP_Radio_");
            bool qualityFoliage = entry.name.Contains("_HD_");
            record.licence = external
                ? (string.IsNullOrEmpty(entry.licence)
                    ? "CC0 1.0 Universal (public domain dedication)"
                    : entry.licence)
                : qualityFoliage
                    ? "Project-owned original geometry; Poly Haven CC0 1.0 textures"
                    : "Project-owned original asset";
            record.licenceUrl = external || qualityFoliage
                ? "https://creativecommons.org/publicdomain/zero/1.0/"
                : string.Empty;
            record.sourceUrl = external
                ? entry.source_url
                : qualityFoliage
                    ? "https://polyhaven.com/a/coast_sand_01 (texture provenance: Assets_External/PolyHaven/LICENCE_AND_SOURCES.json)"
                    : string.Empty;
            record.attribution = external
                ? "Poly Haven model under CC0 1.0; glTF converted to FBX and decimated " +
                  "to LOD1/LOD2 in Blender 4.5 LTS. Source and licence records live " +
                  "under Assets_External/PolyHaven."
                : radio
                    ? "Original in-house design authored procedurally in Blender 4.5 LTS by " +
                      "UnityProject/Tools/Blender/generate_radio.py."
                    : qualityFoliage
                        ? "Original geometry and alpha-card art authored in Blender 4.5 LTS by " +
                          "UnityProject/Tools/Blender/generate_foliage_assets.py; tree bark and " +
                          "terrain textures sourced under CC0 1.0 from Poly Haven with a full " +
                          "provenance record in Assets_External/PolyHaven."
                        : "Authored procedurally in Blender 4.5 LTS by " +
                          "UnityProject/Tools/Blender/generate_environment_assets.py.";
            record.originalArchive = entry.blend;
            record.originalSha256 = HashFile(Path.Combine(ProjectRoot, entry.blend));
            record.acquisitionStatus = external ? "DOWNLOADED_CC0" : "CREATED_IN_HOUSE";
            record.integrationStatus = external
                ? "PHASE4_FINAL_QUALITY_INTEGRATED"
                : "PHASE4_FOLLOWUP_INTEGRATED";
            record.isOfficialGamoraAsset = false;
            record.notes = external
                ? "Poly Haven CC0 source: " + entry.source_url +
                  "; converted to FBX with LOD0/1/2; 2K PBR textures; " +
                  entry.width_m + " x " + entry.depth_m + " x " + entry.height_m +
                  " m; " + entry.triangles + " / " + entry.lod1_triangles + " / " +
                  entry.lod2_triangles + " triangles."
                : radio
                ? "Original LAST SIGNAL field receiver; not the GAMORA Fab Military Radio " +
                  "(official asset remains PAID_NOT_ACQUIRED). Category: " + entry.category +
                  "; " + entry.triangles + " / " + entry.lod1_triangles + " / " +
                  entry.lod2_triangles + " triangles (LOD0/1/2); 4K hero textures with 1K " +
                  "LOD variants; " + entry.width_m + " x " + entry.depth_m + " x " +
                  entry.height_m + " m."
                : "Category: " + entry.category + "; " + entry.triangles +
                  " / " + entry.lod1_triangles + " / " + entry.lod2_triangles +
                  " triangles (LOD0/1/2); " + entry.width_m + " x " + entry.depth_m +
                  " x " + entry.height_m + " m; " + (qualityFoliage
                      ? "2K alpha-card foliage and CC0 Poly Haven bark; original card art."
                      : "textures from the custom procedural library.");
            EditorUtility.SetDirty(record);

            var provenance = root.GetComponent<AssetProvenance>();
            if (provenance == null) provenance = root.AddComponent<AssetProvenance>();
            provenance.Configure(record);
        }

        public static string HashFile(string path)
        {
            if (!File.Exists(path)) return string.Empty;
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public static void SetLayerRecursive(GameObject root, int layer)
        {
            root.layer = layer;
            foreach (Transform child in root.transform)
                SetLayerRecursive(child.gameObject, layer);
        }

        private static bool IsLodProxy(Transform transform)
        {
            // LOD proxies are direct children named LOD1/LOD2; the renderer sits
            // on the proxy object itself, so walking up from its parent is not
            // enough.
            Transform current = transform;
            while (current != null)
            {
                if (current.name == "LOD1" || current.name == "LOD2") return true;
                if (current.GetComponent<LODGroup>() != null) return false;
                current = current.parent;
            }
            return false;
        }

        public static Bounds CalculateBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool has = false;
            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
            Matrix4x4 toRoot = root.transform.worldToLocalMatrix;
            foreach (Renderer renderer in renderers)
            {
                if (IsLodProxy(renderer.transform)) continue;
                Bounds local = renderer.localBounds;
                Matrix4x4 matrix = toRoot * renderer.transform.localToWorldMatrix;
                Vector3 center = matrix.MultiplyPoint3x4(local.center);
                Vector3 extents = local.extents;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = local.center + new Vector3(
                        (i & 1) == 0 ? -extents.x : extents.x,
                        (i & 2) == 0 ? -extents.y : extents.y,
                        (i & 4) == 0 ? -extents.z : extents.z);
                    Vector3 point = matrix.MultiplyPoint3x4(corner);
                    if (!has)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        has = true;
                    }
                    else bounds.Encapsulate(point);
                }
                if (!has)
                {
                    bounds = new Bounds(center, Vector3.zero);
                    has = true;
                }
            }
            return bounds;
        }
    }
}

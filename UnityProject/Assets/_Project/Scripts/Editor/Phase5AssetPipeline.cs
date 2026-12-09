using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LastSignal.Provenance;
using LastSignal.Player;
using LastSignal.World;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Phase 5 asset pipeline. Imports the exotic-species vegetation library,
    /// the rigged wildlife library and the Rowan character, builds URP
    /// materials from the project-owned Phase 5 texture set, assembles LOD
    /// prefabs, authors one animator controller per rig, and writes species
    /// profiles and provenance records for every asset.
    /// </summary>
    public static class Phase5AssetPipeline
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        public const string UnityProjectPath =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject";

        public const string ModelRoot = "Assets/_Project/Art/Phase5/Models";
        public const string MaterialRoot = "Assets/_Project/Art/Phase5/Materials";
        public const string PrefabRoot = "Assets/_Project/Prefabs/Props/Phase5";
        public const string DataRoot = "Assets/_Project/Data";
        public const string SpeciesRoot = DataRoot + "/Species";
        public const string AnimatorRoot = "Assets/_Project/Animations";
        public const string ProvenanceRoot = DataRoot + "/Provenance";
        public const string TextureRoot = "Assets/_Project/Art/Textures/Phase5";
        public const string Phase4TextureRoot = "Assets/_Project/Art/Textures/Custom";
        public const string AudioRoot = "Assets/_Project/Audio/Phase5";
        public const string WildlifeRegisterPath =
            "Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json";
        public const string VegetationRegisterPath =
            "Assets_Custom/Exports/PHASE5_VEGETATION_REGISTER.json";
        public const string CharacterRegisterPath =
            "Assets_Custom/Exports/P01_CHARACTER_REGISTER.json";
        public const string CharacterTextureRoot =
            "Assets/_Project/Art/Textures/P01/Character";

        public const string WildlifeLayerName = "Wildlife";
        public static int LayerWildlife { get; private set; }
        public static int LayerPlayer { get; private set; }

        [Serializable] public sealed class WildlifeAsset
        {
            public string name;
            public string category;
            public string rig;
            public string scientific_name;
            public string common_names;
            public string origin;
            public string habitat;
            public string blend;
            public string fbx;
            public string lod1_fbx;
            public string lod2_fbx;
            public bool combined_lods;
            public int bones;
            public string[] animations;
            public float width_m;
            public float depth_m;
            public float height_m;
            public int triangles;
            public int lod1_triangles;
            public int lod2_triangles;
            public string[] materials;
            public string provenance;
        }

        [Serializable] public sealed class VegetationAsset
        {
            public string name;
            public string category;
            public string scientific_name;
            public string common_names;
            public string origin;
            public string habitat;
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
            public string provenance;
        }

        [Serializable] public sealed class CharacterAsset
        {
            public string name;
            public string category;
            public string role;
            public float height_m;
            public string blend;
            public string fbx;
            public string p01_version;
            public bool combined_lods;
            public int lod_count;
            public int[] lod_triangles;
            public int bones;
            public int finger_bones;
            public int fingers_per_hand;
            public int hit_volumes;
            public int shape_key_count;
            public string[] shape_keys;
            public string[] actions;
            public string[] materials;
            public string provenance;
        }

        [Serializable] private sealed class WildlifeRegister { public WildlifeAsset[] assets; }
        [Serializable] private sealed class VegetationRegister { public VegetationAsset[] assets; }
        [Serializable] private sealed class CharacterRegister { public CharacterAsset[] assets; }

        private static readonly Dictionary<string, Material> Materials =
            new Dictionary<string, Material>();
        private static readonly Dictionary<string, Material> FallbackMaterials =
            new Dictionary<string, Material>();

        public static void Run()
        {
            EnsureFolders();
            EnsureLayers();
            WildlifeRegister wildlife = LoadJson<WildlifeRegister>(WildlifeRegisterPath);
            VegetationRegister vegetation = LoadJson<VegetationRegister>(VegetationRegisterPath);
            CharacterRegister character = LoadJson<CharacterRegister>(CharacterRegisterPath);
            if (wildlife?.assets == null || vegetation?.assets == null ||
                character?.assets == null || character.assets.Length == 0)
                throw new InvalidOperationException("Phase 5 registers are missing or empty.");

            CopyModels(wildlife, vegetation, character);
            AssetDatabase.Refresh();
            ConfigureTextures();
            ConfigureCharacterTextures();
            ConfigureAnimatedModels(wildlife.assets);
            ConfigureVegetationModels(vegetation.assets);
            ConfigureCharacterModel(character.assets[0]);

            CreateVegetationMaterials(vegetation.assets);
            CreateWildlifeMaterials(wildlife.assets);
            CreateCharacterMaterials(character.assets[0]);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            CreateVegetationPrefabs(vegetation.assets);
            Dictionary<string, SpeciesProfile> profiles = CreateSpeciesProfiles(wildlife.assets);
            CreateWildlifePrefabs(wildlife.assets, profiles);
            CreateCharacterPrefab(character.assets[0]);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[PHASE5] Asset pipeline complete: " + vegetation.assets.Length +
                      " vegetation, " + wildlife.assets.Length + " wildlife, " +
                      character.assets.Length + " character.");
        }

        /// <summary>
        /// P01 character-only rebuild. Reimports the Rowan FBX, rebuilds the four
        /// P01 materials and recreates the character prefab without touching the
        /// wildlife, vegetation or scene assets.
        /// </summary>
        public static void RunP01Character()
        {
            EnsureFolders();
            EnsureLayers();
            CharacterRegister character = LoadJson<CharacterRegister>(CharacterRegisterPath);
            if (character?.assets == null || character.assets.Length == 0)
                throw new InvalidOperationException("P01 character register is missing.");
            CopyModels(new WildlifeRegister { assets = Array.Empty<WildlifeAsset>() },
                new VegetationRegister { assets = Array.Empty<VegetationAsset>() },
                character);
            AssetDatabase.Refresh();
            ConfigureCharacterTextures();
            ConfigureCharacterModel(character.assets[0]);
            CreateCharacterMaterials(character.assets[0]);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            CreateCharacterPrefab(character.assets[0]);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P01] Character pipeline complete.");
        }

        private static T LoadJson<T>(string relative)
        {
            string absolute = Path.Combine(ProjectRoot, relative);
            if (!File.Exists(absolute))
                throw new FileNotFoundException("Missing Phase 5 register", absolute);
            T value = JsonUtility.FromJson<T>(File.ReadAllText(absolute));
            if (value == null) throw new InvalidOperationException("Could not parse " + relative);
            return value;
        }

        private static void EnsureFolders()
        {
            foreach (string folder in new[]
                     {
                         ModelRoot, ModelRoot + "/Vegetation", ModelRoot + "/Wildlife",
                         ModelRoot + "/Character", MaterialRoot, PrefabRoot, DataRoot,
                         SpeciesRoot, AnimatorRoot, ProvenanceRoot,
                         "Assets/_Project/Prefabs", "Assets/_Project/Scenes",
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
            if (!string.IsNullOrEmpty(leaf)) AssetDatabase.CreateFolder(parent, leaf);
        }

        public static void EnsureLayers()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) return;
            var tagManager = new SerializedObject(assets[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            LayerWildlife = EnsureLayer(layers, 11, WildlifeLayerName);
            LayerPlayer = LayerIndex("Player");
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

        // ------------------------------------------------------------------ copy

        private static void CopyModels(WildlifeRegister wildlife, VegetationRegister vegetation,
            CharacterRegister character)
        {
            foreach (VegetationAsset asset in vegetation.assets)
            {
                CopyModel(asset.fbx, ModelRoot + "/Vegetation/" + asset.name + ".fbx");
                if (!string.IsNullOrEmpty(asset.lod1_fbx))
                    CopyModel(asset.lod1_fbx, ModelRoot + "/Vegetation/" + asset.name + "_LOD1.fbx");
                if (!string.IsNullOrEmpty(asset.lod2_fbx))
                    CopyModel(asset.lod2_fbx, ModelRoot + "/Vegetation/" + asset.name + "_LOD2.fbx");
            }
            foreach (WildlifeAsset asset in wildlife.assets)
                CopyModel(asset.fbx, ModelRoot + "/Wildlife/" + asset.name + ".fbx");
            foreach (CharacterAsset asset in character.assets)
                CopyModel(asset.fbx, ModelRoot + "/Character/" + asset.name + ".fbx");
        }

        private static void CopyModel(string relative, string destinationAsset)
        {
            string source = Path.Combine(ProjectRoot, relative);
            if (!File.Exists(source))
                throw new FileNotFoundException("Missing Phase 5 FBX export", source);
            string destination = Path.Combine(UnityProjectPath, destinationAsset);
            Directory.CreateDirectory(Path.GetDirectoryName(destination) ?? UnityProjectPath);
            File.Copy(source, destination, true);
            AssetDatabase.ImportAsset(destinationAsset,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }

        // -------------------------------------------------------------- textures

        private static void ConfigureTextures()
        {
            string absolute = Path.Combine(UnityProjectPath, TextureRoot);
            if (!Directory.Exists(absolute)) return;
            foreach (string file in Directory.GetFiles(absolute, "*.png", SearchOption.AllDirectories))
            {
                string assetPath = TextureRoot + "/" +
                                   file.Substring(absolute.Length + 1).Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                string stem = Path.GetFileNameWithoutExtension(file);
                bool normal = stem.EndsWith("_Normal");
                bool leaf = stem.StartsWith("TEX_Leaf_");
                importer.textureType = normal
                    ? TextureImporterType.NormalMap
                    : TextureImporterType.Default;
                importer.sRGBTexture = !normal;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = leaf && !normal;
                importer.maxTextureSize = 1024;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.mipmapEnabled = true;
                importer.streamingMipmaps = true;
                importer.wrapMode = leaf ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 8;
                importer.SaveAndReimport();
            }
        }

        // ---------------------------------------------------------------- models

        private static void ConfigureVegetationModels(IEnumerable<VegetationAsset> assets)
        {
            foreach (VegetationAsset asset in assets)
            {
                ConfigureVegetationModel(ModelRoot + "/Vegetation/" + asset.name + ".fbx");
                if (!string.IsNullOrEmpty(asset.lod1_fbx))
                    ConfigureVegetationModel(ModelRoot + "/Vegetation/" + asset.name + "_LOD1.fbx");
                if (!string.IsNullOrEmpty(asset.lod2_fbx))
                    ConfigureVegetationModel(ModelRoot + "/Vegetation/" + asset.name + "_LOD2.fbx");
            }
        }

        private static void ConfigureVegetationModel(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null) return;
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

        private static void ConfigureAnimatedModels(IEnumerable<WildlifeAsset> assets)
        {
            foreach (WildlifeAsset asset in assets)
            {
                string path = asset.category == "Character"
                    ? ModelRoot + "/Character/" + asset.name + ".fbx"
                    : ModelRoot + "/Wildlife/" + asset.name + ".fbx";
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null)
                {
                    Debug.LogWarning("[PHASE5] Missing animated importer " + path);
                    continue;
                }

                importer.globalScale = 1f;
                importer.useFileScale = true;
                importer.importAnimation = true;
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.importBlendShapes = false;
                importer.importVisibility = false;
                importer.importCameras = false;
                importer.importLights = false;
                importer.importNormals = ModelImporterNormals.Import;
                importer.importTangents = ModelImporterTangents.CalculateMikk;
                importer.meshCompression = ModelImporterMeshCompression.Off;
                importer.optimizeMeshPolygons = true;
                importer.optimizeMeshVertices = true;
                importer.optimizeGameObjects = false;
                importer.weldVertices = true;
                importer.addCollider = false;
                importer.isReadable = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
                var clips = importer.defaultClipAnimations;
                var configured = new List<ModelImporterClipAnimation>();
                foreach (ModelImporterClipAnimation clip in clips)
                {
                    string canonical = CanonicalClip(clip.takeName, clip.name);
                    if (string.IsNullOrEmpty(canonical)) continue;
                    clip.name = canonical;
                    bool oneShot = canonical == "Jump" || canonical == "Interact" ||
                                   canonical == "Reach" || canonical == "Call" ||
                                   canonical == "Flap" || canonical == "Claw" ||
                                   canonical == "TongueFlick";
                    clip.loopTime = !oneShot;
                    clip.wrapMode = oneShot ? WrapMode.ClampForever : WrapMode.Loop;
                    configured.Add(clip);
                }
                if (configured.Count > 0) importer.clipAnimations = configured.ToArray();
                importer.SaveAndReimport();
            }
        }

        private static void ConfigureCharacterTextures()
        {
            string absoluteRoot = Path.Combine(ProjectRoot, CharacterTextureRoot);
            if (!Directory.Exists(absoluteRoot)) return;
            foreach (string absolute in Directory.GetFiles(absoluteRoot, "*.png"))
            {
                string assetPath = CharacterTextureRoot + "/" + Path.GetFileName(absolute);
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                string file = Path.GetFileNameWithoutExtension(absolute);
                bool normal = file.EndsWith("_Normal");
                bool data = file.EndsWith("_Roughness") ||
                            file.EndsWith("_MetallicSmoothness");
                importer.textureType = normal ? TextureImporterType.NormalMap
                    : TextureImporterType.Default;
                importer.sRGBTexture = !normal && !data;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = false;
                importer.mipmapEnabled = true;
                importer.maxTextureSize = file.Contains("_4K") ? 4096
                    : file.Contains("_2K") ? 2048 : 1024;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 8;
                importer.isReadable = false;
                importer.SaveAndReimport();
            }
        }

        private static void ConfigureCharacterModel(CharacterAsset asset)
        {
            string path = ModelRoot + "/Character/" + asset.name + ".fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
                throw new FileNotFoundException("Missing character importer " + path);

            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importAnimation = true;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importBlendShapes = true;
            importer.importVisibility = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.optimizeMeshPolygons = true;
            importer.optimizeMeshVertices = true;
            importer.optimizeGameObjects = false;
            importer.weldVertices = true;
            importer.addCollider = false;
            importer.isReadable = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            // Bind the explicit human mapping to the real skeleton. Supplying an
            // empty skeleton list lets Unity silently auto-remap bones to mesh
            // transforms (which bound a foot to a trouser part and produced an
            // invalid avatar), so the skeleton and the mapping are set together
            // and auto-remapping is disabled.
            importer.autoGenerateAvatarMappingIfUnspecified = false;
            importer.humanDescription = BuildHumanDescription(BuildSkeleton(path));
            var clips = importer.defaultClipAnimations;
            var configured = new List<ModelImporterClipAnimation>();
            foreach (ModelImporterClipAnimation clip in clips)
            {
                string canonical = CanonicalClip(clip.takeName, clip.name);
                if (string.IsNullOrEmpty(canonical)) continue;
                clip.name = canonical;
                bool oneShot = canonical == "Jump" || canonical == "Interact" ||
                               canonical == "Reach";
                clip.loopTime = !oneShot;
                clip.wrapMode = oneShot ? WrapMode.ClampForever : WrapMode.Loop;
                configured.Add(clip);
            }
            if (configured.Count > 0) importer.clipAnimations = configured.ToArray();
            importer.SaveAndReimport();
            Debug.Log("[P01] Character imported as Humanoid with " +
                      (configured.Count) + " clips.");
        }

        public static HumanDescription BuildHumanDescription(SkeletonBone[] skeleton)
        {
            var human = new List<HumanBone>();
            void Add(string bone, string humanName)
            {
                var item = new HumanBone
                {
                    boneName = bone,
                    humanName = humanName,
                    limit = new HumanLimit { useDefaultValues = true },
                };
                human.Add(item);
            }

            Add("Hips", "Hips");
            Add("Spine", "Spine");
            Add("Chest", "Chest");
            Add("UpperChest", "UpperChest");
            Add("Neck", "Neck");
            Add("Head", "Head");
            Add("Jaw", "Jaw");
            // EyeL/EyeR are intentionally left as generic bones. Mapping them
            // to the Humanoid LeftEye/RightEye slots makes Unity apply a
            // pre-rotation that spins the authored eyeball geometry sideways,
            // showing sclera instead of the iris. The eye bones still animate
            // the eyeballs through normal transform curves.

            foreach (string side in new[] { "L", "R" })
            {
                string s = side;
                string u = side == "L" ? "Left" : "Right";
                Add("Clavicle" + s, u + "Shoulder");
                Add("UpperArm" + s, u + "UpperArm");
                Add("LowerArm" + s, u + "LowerArm");
                Add("Hand" + s, u + "Hand");
                Add("UpperLeg" + s, u + "UpperLeg");
                Add("LowerLeg" + s, u + "LowerLeg");
                Add("Foot" + s, u + "Foot");
                Add("Toe" + s, u + "Toes");

                Add("Thumb" + s + "1", u + " Thumb Proximal");
                Add("Thumb" + s + "2", u + " Thumb Intermediate");
                Add("Thumb" + s + "3", u + " Thumb Distal");
                string[] fingers = { "Index", "Middle", "Ring", "Pinky" };
                string[] humanFingers = { "Index", "Middle", "Ring", "Little" };
                for (int f = 0; f < fingers.Length; f++)
                {
                    Add(fingers[f] + s + "1", u + " " + humanFingers[f] + " Proximal");
                    Add(fingers[f] + s + "2", u + " " + humanFingers[f] + " Intermediate");
                    Add(fingers[f] + s + "3", u + " " + humanFingers[f] + " Distal");
                }
            }

            return new HumanDescription
            {
                human = human.ToArray(),
                skeleton = skeleton ?? Array.Empty<SkeletonBone>(),
                armStretch = 0.05f,
                legStretch = 0.05f,
                feetSpacing = 0f,
                hasTranslationDoF = false,
            };
        }

        public static SkeletonBone[] BuildSkeleton(string path)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null) return Array.Empty<SkeletonBone>();
            var animator = model.GetComponentInChildren<Animator>(true);
            Transform root = animator != null ? animator.transform : model.transform;
            var bones = new List<SkeletonBone>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                bones.Add(new SkeletonBone
                {
                    name = t.name,
                    position = t.localPosition,
                    rotation = t.localRotation,
                    scale = t.localScale,
                });
            }
            return bones.ToArray();
        }

        private static string CanonicalClip(string takeName, string clipName)
        {
            string name = string.IsNullOrEmpty(clipName) ? takeName : clipName;
            if (string.IsNullOrEmpty(name)) return string.Empty;
            int split = name.LastIndexOf('|');
            return split >= 0 ? name.Substring(split + 1) : name;
        }

        // -------------------------------------------------------------- materials

        private static void CreateVegetationMaterials(IEnumerable<VegetationAsset> assets)
        {
            var leafTints = new Dictionary<string, Color>
            {
                { "Hora", new Color(0.44f, 0.60f, 0.30f) },
                { "Na", new Color(0.50f, 0.68f, 0.33f) },
                { "Jakfruit", new Color(0.39f, 0.58f, 0.27f) },
                { "Coconut", new Color(0.50f, 0.66f, 0.30f) },
                { "FishtailPalm", new Color(0.55f, 0.70f, 0.34f) },
                { "Kapok", new Color(0.47f, 0.63f, 0.29f) },
                { "Mangrove", new Color(0.41f, 0.64f, 0.35f) },
                { "TreeFern", new Color(0.45f, 0.68f, 0.33f) },
                { "Understory", new Color(0.50f, 0.71f, 0.33f) },
                { "KingFern", new Color(0.53f, 0.72f, 0.37f) },
                { "SeaHibiscus", new Color(0.58f, 0.70f, 0.37f) },
                { "Liana", new Color(0.43f, 0.66f, 0.35f) },
            };
            var barkTints = new Dictionary<string, Color>
            {
                { "Hora", new Color(0.38f, 0.33f, 0.26f) },
                { "Na", new Color(0.43f, 0.39f, 0.32f) },
                { "Jakfruit", new Color(0.35f, 0.30f, 0.23f) },
                { "Coconut", new Color(0.58f, 0.50f, 0.40f) },
                { "FishtailPalm", new Color(0.54f, 0.46f, 0.36f) },
                { "Kapok", new Color(0.47f, 0.43f, 0.37f) },
                { "Mangrove", new Color(0.39f, 0.35f, 0.29f) },
                { "TreeFern", new Color(0.35f, 0.29f, 0.23f) },
            };

            foreach (VegetationAsset asset in assets)
            {
                foreach (string materialName in asset.materials ?? Array.Empty<string>())
                {
                    if (Materials.ContainsKey(materialName)) continue;
                    if (materialName.StartsWith("MAT_Leaf_"))
                    {
                        string species = materialName.Substring("MAT_Leaf_".Length);
                        Texture2D atlas = LoadTexture(TextureRoot + "/Vegetation/TEX_Leaf_" +
                                                      species + "_1K.png");
                        Color tint;
                        if (!leafTints.TryGetValue(species, out tint)) tint = Color.white;
                        Materials[materialName] = CreateFoliageMaterial(materialName, atlas, tint,
                            WindForSpecies(species));
                    }
                    else if (materialName.StartsWith("MAT_Bark_"))
                    {
                        string species = materialName.Substring("MAT_Bark_".Length);
                        bool palm = species == "Coconut" || species == "FishtailPalm";
                        Color tint;
                        if (!barkTints.TryGetValue(species, out tint))
                            tint = new Color(0.42f, 0.37f, 0.30f);
                        Materials[materialName] = CreateBarkMaterial(materialName, palm, tint);
                    }
                }
            }

            Materials["MAT_Fruit"] = CreatePlainMaterial("MAT_Fruit",
                new Color(0.36f, 0.28f, 0.12f), 0.60f, 0f, Color.black);
            Materials["MAT_Flower"] = CreatePlainMaterial("MAT_Flower",
                new Color(0.86f, 0.72f, 0.24f), 0.58f, 0f, Color.black);
        }

        private static float WindForSpecies(string species)
        {
            if (species == "Coconut" || species == "FishtailPalm") return 0.11f;
            if (species == "TreeFern" || species == "KingFern") return 0.075f;
            if (species == "Understory" || species == "SeaHibiscus") return 0.055f;
            if (species == "Liana") return 0.065f;
            return 0.045f;
        }

        private static Material CreateFoliageMaterial(string name, Texture2D atlas, Color tint,
            float wind)
        {
            Shader shader = Shader.Find("LAST SIGNAL/Foliage");
            if (shader == null) throw new InvalidOperationException("LAST SIGNAL/Foliage missing.");
            string path = MaterialRoot + "/P5_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P5_" + name;
            material.SetTexture("_BaseMap", atlas);
            material.SetColor("_BaseColor", tint);
            material.SetFloat("_Cutoff", 0.32f);
            material.SetFloat("_Smoothness", 0.24f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_NormalStrength", 0f);
            material.SetFloat("_WindStrength", wind);
            material.SetFloat("_WindSpeed", 1.35f);
            material.SetFloat("_Translucency", 0.30f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_AlphaClip", 1f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.renderQueue = (int)RenderQueue.AlphaTest;
            material.enableInstancing = true;
            material.doubleSidedGI = true;
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateBarkMaterial(string name, bool palm, Color tint)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit missing.");
            string path = MaterialRoot + "/P5_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P5_" + name;
            string bark = palm ? "TEX_Bark_Palm_2K" : "TEX_Bark_Jungle_2K";
            material.SetTexture("_BaseMap", LoadTexture(Phase4TextureRoot + "/" + bark + ".png"));
            material.SetTexture("_BumpMap", LoadTexture(Phase4TextureRoot + "/" + bark + "_N.png"));
            if (material.GetTexture("_BumpMap") != null) material.EnableKeyword("_NORMALMAP");
            material.SetColor("_BaseColor", tint);
            material.SetFloat("_BumpScale", 0.9f);
            material.SetFloat("_Smoothness", 0.12f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_Surface", 0f);
            material.enableInstancing = true;
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void CreateWildlifeMaterials(IEnumerable<WildlifeAsset> assets)
        {
            var textureByMaterial = new Dictionary<string, string>
            {
                { "MAT_Fur_Macaque", "Creatures/TEX_Fur_Macaque_1K" },
                { "MAT_Fur_Boar", "Creatures/TEX_Fur_Boar_1K" },
                { "MAT_Fur_Deer", "Creatures/TEX_Fur_Deer_1K" },
                { "MAT_Skin_Lizard", "Creatures/TEX_Skin_Lizard_1K" },
                { "MAT_Feather_Junglefowl", "Creatures/TEX_Feather_Junglefowl_1K" },
                { "MAT_Feather_Hornbill", "Creatures/TEX_Feather_Hornbill_1K" },
                { "MAT_Shell_Crab", "Creatures/TEX_Shell_Crab_1K" },
                { "MAT_Wing_Butterfly", "Creatures/TEX_Wing_Butterfly_1K" },
            };
            var tintByMaterial = new Dictionary<string, Color>
            {
                { "MAT_Fur_Macaque", new Color(1f, 0.94f, 0.84f) },
                { "MAT_Fur_Boar", new Color(0.72f, 0.70f, 0.66f) },
                { "MAT_Fur_Deer", new Color(1f, 0.90f, 0.78f) },
                { "MAT_Skin_Lizard", new Color(0.82f, 0.88f, 0.72f) },
                { "MAT_Feather_Junglefowl", new Color(1f, 0.86f, 0.70f) },
                { "MAT_Feather_Hornbill", new Color(0.86f, 0.90f, 0.92f) },
                { "MAT_Shell_Crab", new Color(0.86f, 0.84f, 0.78f) },
                { "MAT_Wing_Butterfly", new Color(1f, 0.92f, 0.64f) },
            };

            foreach (WildlifeAsset asset in assets)
            {
                foreach (string materialName in asset.materials ?? Array.Empty<string>())
                {
                    if (!textureByMaterial.ContainsKey(materialName) ||
                        Materials.ContainsKey(materialName)) continue;
                    string stem = textureByMaterial[materialName];
                    Texture2D albedo = LoadTexture(TextureRoot + "/" + stem + "_Albedo.png");
                    Texture2D normal = LoadTexture(TextureRoot + "/" + stem + "_Normal.png");
                    Materials[materialName] = CreateLitMaterial(materialName, albedo, normal,
                        tintByMaterial[materialName], 0.58f, false,
                        materialName == "MAT_Wing_Butterfly");
                }
            }
        }

        private static void CreateCharacterMaterials(CharacterAsset asset)
        {
            var defs = new Dictionary<string, string>
            {
                { "MAT_Rowan_Body", "TEX_Rowan_Body_2K" },
                { "MAT_Rowan_Head", "TEX_Rowan_Head_4K" },
                { "MAT_Rowan_Hair", "TEX_Rowan_Hair_2K" },
                { "MAT_Rowan_Gear", "TEX_Rowan_Gear_1K" },
            };
            string[] required = { "MAT_Rowan_Body", "MAT_Rowan_Head",
                                  "MAT_Rowan_Hair", "MAT_Rowan_Gear" };

            foreach (string materialName in required)
            {
                Texture2D albedo = LoadTexture(
                    CharacterTextureRoot + "/" + defs[materialName] + "_Albedo.png");
                Texture2D normal = LoadTexture(
                    CharacterTextureRoot + "/" + defs[materialName] + "_Normal.png");
                Texture2D roughness = LoadTexture(
                    CharacterTextureRoot + "/" + defs[materialName] + "_Roughness.png");
                // P01 authors a separate roughness map (no packed metallic-smoothness
                // texture). Pass null rather than probing for a file that is not part
                // of the delivered set, which would log a false "missing texture".
                Texture2D packed = null;
                bool shared = materialName == "MAT_Rowan_Hair" ||
                              materialName == "MAT_Rowan_Gear";
                Materials[materialName] = shared
                    ? CreateSharedCharacterMaterial(materialName, albedo, normal,
                        roughness, packed, materialName == "MAT_Rowan_Hair")
                    : CreateCharacterLitMaterial(materialName, albedo, normal,
                        roughness, packed);
            }
        }

        private static Material CreateCharacterLitMaterial(string name, Texture2D albedo,
            Texture2D normal, Texture2D roughness, Texture2D packed)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit missing.");
            string path = MaterialRoot + "/P01_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P01_" + name;
            material.SetTexture("_BaseMap", albedo);
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", normal);
            if (normal != null) material.EnableKeyword("_NORMALMAP");
            else material.DisableKeyword("_NORMALMAP");
            material.SetFloat("_BumpScale", name.Contains("Head") ? 0.95f : 0.8f);
            if (packed != null)
            {
                material.SetTexture("_MetallicGlossMap", packed);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                material.SetFloat("_Metallic", 0f);
                material.SetFloat("_Smoothness", 0.5f);
            }
            else
            {
                material.SetFloat("_Smoothness", name.Contains("Head") ? 0.24f : 0.28f);
            }
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_Surface", 0f);
            material.enableInstancing = true;
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateSharedCharacterMaterial(string name, Texture2D albedo,
            Texture2D normal, Texture2D roughness, Texture2D packed, bool hair)
        {
            Shader shader = Shader.Find("LAST SIGNAL/Character Surface");
            if (shader == null)
                throw new InvalidOperationException(
                    "LAST SIGNAL/Character Surface shader missing.");
            string path = MaterialRoot + "/P01_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P01_" + name;
            material.SetTexture("_BaseMap", albedo);
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", normal);
            if (normal != null) material.EnableKeyword("_NORMALMAP");
            else material.DisableKeyword("_NORMALMAP");
            material.SetFloat("_BumpScale", hair ? 0.85f : 0.95f);
            material.SetTexture("_RoughnessMap", roughness);
            if (packed != null) material.SetTexture("_MetallicGlossMap", packed);
            material.SetFloat("_SurfaceType", hair ? 0f : 1f);
            material.SetFloat("_Smoothness", hair ? 0.16f : 0.24f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_HairSheen", hair ? 0.28f : 0.10f);
            material.SetFloat("_WornContrast", hair ? 0.25f : 0.45f);
            material.SetFloat("_Cull", hair ? 0f : 2f);
            material.enableInstancing = true;
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateLitMaterial(string name, Texture2D albedo, Texture2D normal,
            Color tint, float smoothness, bool doubleSided, bool alpha)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit missing.");
            string path = MaterialRoot + "/P5_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P5_" + name;
            material.SetTexture("_BaseMap", albedo);
            material.SetTexture("_BumpMap", normal);
            if (normal != null) material.EnableKeyword("_NORMALMAP");
            else material.DisableKeyword("_NORMALMAP");
            material.SetColor("_BaseColor", tint);
            material.SetFloat("_BumpScale", 0.75f);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Cull", doubleSided ? 0f : 2f);
            material.SetFloat("_Surface", 0f);
            material.SetFloat("_AlphaClip", alpha ? 1f : 0f);
            if (alpha) material.EnableKeyword("_ALPHATEST_ON");
            material.enableInstancing = true;
            material.renderQueue = (int)RenderQueue.Geometry;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreatePlainMaterial(string name, Color color, float roughness,
            float metallic, Color emission)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit missing.");
            string path = MaterialRoot + "/P5_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "P5_" + name;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 1f - roughness);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Cull", 2f);
            material.enableInstancing = true;
            if (emission.maxColorComponent > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission * 2.2f);
            }
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D LoadTexture(string assetPath)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture == null) Debug.LogWarning("[PHASE5] Missing texture " + assetPath);
            return texture;
        }

        // --------------------------------------------------------------- prefabs

        private static void CreateVegetationPrefabs(IEnumerable<VegetationAsset> assets)
        {
            foreach (VegetationAsset asset in assets)
                CreateVegetationPrefab(asset);
        }

        private static void CreateVegetationPrefab(VegetationAsset asset)
        {
            var root = new GameObject(asset.name);
            var lodRenderers = new List<Renderer[]>();
            for (int lod = 0; lod < 3; lod++)
            {
                string suffix = lod == 0 ? "" : "_LOD" + lod;
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(
                    ModelRoot + "/Vegetation/" + asset.name + suffix + ".fbx");
                if (model == null) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
                instance.name = "LOD" + lod;
                instance.transform.SetParent(root.transform, false);
                ApplyVegetationMaterials(instance, asset);
                RemoveColliders(instance);
                lodRenderers.Add(instance.GetComponentsInChildren<Renderer>(true));
            }

            if (lodRenderers.Count > 0)
            {
                var group = root.AddComponent<LODGroup>();
                var lods = new List<LOD>();
                float[] heights = { 0.55f, 0.20f, 0.055f };
                for (int i = 0; i < lodRenderers.Count; i++)
                    lods.Add(new LOD(heights[Mathf.Min(i, heights.Length - 1)], lodRenderers[i]));
                group.SetLODs(lods.ToArray());
                group.fadeMode = LODFadeMode.CrossFade;
                group.animateCrossFading = true;
                group.RecalculateBounds();
            }

            if (IsTree(asset.name))
            {
                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.radius = Mathf.Clamp(
                    Mathf.Max(asset.width_m, asset.depth_m) * 0.055f, 0.12f, 0.36f);
                capsule.height = Mathf.Max(1f, asset.height_m * 0.92f);
                capsule.center = new Vector3(0f, capsule.height * 0.5f, 0f);
            }

            var species = root.AddComponent<VegetationSpecies>();
            species.Configure(asset.name, asset.common_names, asset.scientific_name,
                asset.origin, asset.habitat, VegetationLayer(asset.name), asset.height_m,
                LeafAtlasForMaterial(asset.materials), asset.provenance);
            AddProvenance(root, "VEGETATION", asset.name, asset.blend, asset.provenance);

            string path = PrefabRoot + "/" + asset.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static bool IsTree(string name)
        {
            return name.Contains("Hora") || name.Contains("Na_") || name.Contains("Jakfruit") ||
                   name.Contains("Coconut") || name.Contains("FishtailPalm") ||
                   name.Contains("Kapok") || name.Contains("Mangrove") ||
                   name.Contains("TreeFern") || name.Contains("SeaHibiscus");
        }

        private static string VegetationLayer(string name)
        {
            if (name.Contains("Hora") || name.Contains("Kapok")) return "Emergent";
            if (name.Contains("Na_") || name.Contains("Jakfruit") ||
                name.Contains("Coconut") || name.Contains("FishtailPalm")) return "Canopy";
            if (name.Contains("Mangrove") || name.Contains("SeaHibiscus")) return "Coastal";
            if (name.Contains("TreeFern") || name.Contains("KingFern")) return "Fern";
            if (name.Contains("Liana")) return "Vine";
            return "Understory";
        }

        private static string LeafAtlasForMaterial(string[] materials)
        {
            if (materials == null) return string.Empty;
            foreach (string material in materials)
            {
                if (material.StartsWith("MAT_Leaf_"))
                {
                    return "TEX_Leaf_" + material.Substring("MAT_Leaf_".Length) + "_1K";
                }
            }
            return string.Empty;
        }

        private static Dictionary<string, SpeciesProfile> CreateSpeciesProfiles(
            IEnumerable<WildlifeAsset> assets)
        {
            var result = new Dictionary<string, SpeciesProfile>();
            foreach (WildlifeAsset asset in assets)
            {
                string path = SpeciesRoot + "/SPEC_" + asset.name.Replace("ANI_", "") + ".asset";
                var profile = AssetDatabase.LoadAssetAtPath<SpeciesProfile>(path);
                if (profile == null)
                {
                    profile = ScriptableObject.CreateInstance<SpeciesProfile>();
                    AssetDatabase.CreateAsset(profile, path);
                }
                ConfigureProfile(profile, asset);
                EditorUtility.SetDirty(profile);
                result[asset.name] = profile;
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        private static void ConfigureProfile(SpeciesProfile profile, WildlifeAsset asset)
        {
            profile.speciesId = "SPEC_" + asset.name.Replace("ANI_", "");
            profile.displayName = asset.common_names;
            profile.scientificName = asset.scientific_name;
            profile.commonNames = asset.common_names;
            profile.origin = asset.origin;
            profile.habitat = asset.habitat;
            profile.provenance = asset.provenance;
            profile.bodyHeight = asset.height_m;
            profile.bodyLength = Mathf.Max(asset.width_m, asset.depth_m);
            profile.uiTint = new Color(0.56f, 0.72f, 0.52f);

            switch (asset.name)
            {
                case "ANI_ToqueMacaque_A":
                    profile.role = WildlifeRole.Frugivore;
                    profile.activity = WildlifeActivity.Diurnal;
                    profile.diet = "fruit, leaves, flowers, insects";
                    profile.conservationStatus = "Endangered (IUCN)";
                    profile.massKg = 4.5f;
                    profile.walkSpeed = 0.9f;
                    profile.runSpeed = 3.2f;
                    profile.fleeSpeed = 4.1f;
                    profile.turnSpeed = 300f;
                    profile.sightRange = 24f;
                    profile.sightAngle = 150f;
                    profile.hearingRange = 18f;
                    profile.fleeDistance = 10f;
                    profile.defendDistance = 1.8f;
                    profile.aggression = 0.28f;
                    profile.groupMin = 8;
                    profile.groupMax = 20;
                    profile.groupRadius = 22f;
                    profile.territoryRadius = 55f;
                    profile.forestAffinity = 1f;
                    profile.waterAffinity = 0.1f;
                    profile.canFly = false;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Eat";
                    profile.fleeClip = "Flee";
                    profile.lookClip = "Look";
                    profile.callClip = "Look";
                    profile.specialClip = "Climb";
                    profile.callSfx = LoadAudio("SFX_MacaqueCall.wav");
                    profile.fleeSfx = LoadAudio("SFX_MacaqueCall.wav");
                    break;
                case "ANI_WildBoar_A":
                    profile.role = WildlifeRole.Omnivore;
                    profile.activity = WildlifeActivity.Crepuscular;
                    profile.diet = "roots, tubers, fallen fruit, carrion, invertebrates";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 65f;
                    profile.walkSpeed = 1.1f;
                    profile.runSpeed = 4.2f;
                    profile.fleeSpeed = 5.0f;
                    profile.turnSpeed = 210f;
                    profile.sightRange = 18f;
                    profile.sightAngle = 120f;
                    profile.hearingRange = 20f;
                    profile.fleeDistance = 9f;
                    profile.defendDistance = 2.6f;
                    profile.aggression = 0.62f;
                    profile.groupMin = 3;
                    profile.groupMax = 8;
                    profile.groupRadius = 18f;
                    profile.territoryRadius = 45f;
                    profile.forestAffinity = 0.75f;
                    profile.waterAffinity = 0.45f;
                    profile.maxSlope = 24f;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Eat";
                    profile.fleeClip = "Flee";
                    profile.lookClip = "Look";
                    profile.callClip = "Look";
                    profile.callSfx = LoadAudio("SFX_BoarGrunt.wav");
                    profile.fleeSfx = LoadAudio("SFX_BoarGrunt.wav");
                    break;
                case "ANI_AxisDeer_A":
                    profile.role = WildlifeRole.Grazer;
                    profile.activity = WildlifeActivity.Crepuscular;
                    profile.diet = "grass, leaves, fruit";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 48f;
                    profile.walkSpeed = 1.2f;
                    profile.runSpeed = 5.0f;
                    profile.fleeSpeed = 6.4f;
                    profile.turnSpeed = 260f;
                    profile.sightRange = 28f;
                    profile.sightAngle = 160f;
                    profile.hearingRange = 24f;
                    profile.fleeDistance = 15f;
                    profile.defendDistance = 2.0f;
                    profile.aggression = 0.04f;
                    profile.groupMin = 5;
                    profile.groupMax = 12;
                    profile.groupRadius = 26f;
                    profile.territoryRadius = 60f;
                    profile.forestAffinity = 0.55f;
                    profile.coastAffinity = 0.2f;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Eat";
                    profile.fleeClip = "Flee";
                    profile.lookClip = "Look";
                    profile.callClip = "Look";
                    profile.callSfx = LoadAudio("SFX_DeerAlarm.wav");
                    profile.fleeSfx = LoadAudio("SFX_DeerAlarm.wav");
                    break;
                case "ANI_MonitorLizard_A":
                    profile.role = WildlifeRole.Carnivore;
                    profile.activity = WildlifeActivity.Diurnal;
                    profile.diet = "fish, frogs, crabs, eggs, carrion";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 6.5f;
                    profile.walkSpeed = 0.8f;
                    profile.runSpeed = 2.6f;
                    profile.fleeSpeed = 3.4f;
                    profile.turnSpeed = 190f;
                    profile.sightRange = 18f;
                    profile.sightAngle = 140f;
                    profile.hearingRange = 12f;
                    profile.fleeDistance = 8f;
                    profile.defendDistance = 2.2f;
                    profile.aggression = 0.52f;
                    profile.groupMin = 1;
                    profile.groupMax = 2;
                    profile.groupRadius = 8f;
                    profile.territoryRadius = 30f;
                    profile.waterAffinity = 1f;
                    profile.canSwim = true;
                    profile.habitatMinHeight = 0.1f;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Eat";
                    profile.fleeClip = "Flee";
                    profile.lookClip = "Look";
                    profile.callClip = "TongueFlick";
                    profile.specialClip = "Swim";
                    profile.callSfx = LoadAudio("SFX_WaterSplash.wav");
                    profile.fleeSfx = LoadAudio("SFX_WaterSplash.wav");
                    break;
                case "ANI_Junglefowl_A":
                    profile.role = WildlifeRole.Omnivore;
                    profile.activity = WildlifeActivity.Diurnal;
                    profile.diet = "seeds, insects, shoots, grit";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 0.9f;
                    profile.walkSpeed = 0.7f;
                    profile.runSpeed = 2.8f;
                    profile.fleeSpeed = 3.4f;
                    profile.turnSpeed = 330f;
                    profile.sightRange = 16f;
                    profile.sightAngle = 300f;
                    profile.hearingRange = 12f;
                    profile.fleeDistance = 7f;
                    profile.defendDistance = 1.0f;
                    profile.aggression = 0.08f;
                    profile.groupMin = 2;
                    profile.groupMax = 5;
                    profile.groupRadius = 10f;
                    profile.territoryRadius = 26f;
                    profile.forestAffinity = 0.8f;
                    profile.canFly = true;
                    profile.flightHeight = 2.2f;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Peck";
                    profile.fleeClip = "Run";
                    profile.lookClip = "Look";
                    profile.callClip = "Call";
                    profile.specialClip = "Fly";
                    profile.callSfx = LoadAudio("SFX_BirdCall_A.wav");
                    profile.fleeSfx = LoadAudio("SFX_BirdFlush.wav");
                    break;
                case "ANI_GreyHornbill_A":
                    profile.role = WildlifeRole.Frugivore;
                    profile.activity = WildlifeActivity.Diurnal;
                    profile.diet = "figs, fruit, insects, small vertebrates";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 0.3f;
                    profile.walkSpeed = 0.4f;
                    profile.runSpeed = 1.0f;
                    profile.fleeSpeed = 3.8f;
                    profile.turnSpeed = 280f;
                    profile.sightRange = 26f;
                    profile.sightAngle = 180f;
                    profile.hearingRange = 14f;
                    profile.fleeDistance = 11f;
                    profile.defendDistance = 0.8f;
                    profile.aggression = 0.03f;
                    profile.groupMin = 2;
                    profile.groupMax = 5;
                    profile.groupRadius = 18f;
                    profile.territoryRadius = 45f;
                    profile.forestAffinity = 0.9f;
                    profile.canFly = true;
                    profile.perches = true;
                    profile.flightHeight = 7f;
                    profile.idleClip = "PerchIdle";
                    profile.walkClip = "Walk";
                    profile.runClip = "Run";
                    profile.eatClip = "Peck";
                    profile.fleeClip = "Fly";
                    profile.lookClip = "Look";
                    profile.callClip = "Call";
                    profile.specialClip = "Fly";
                    profile.callSfx = LoadAudio("SFX_HornbillCall.wav");
                    profile.fleeSfx = LoadAudio("SFX_BirdFlush.wav");
                    break;
                case "ANI_LandCrab_A":
                    profile.role = WildlifeRole.Scavenger;
                    profile.activity = WildlifeActivity.Nocturnal;
                    profile.diet = "detritus, carrion, fruit, small invertebrates";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 0.35f;
                    profile.walkSpeed = 0.5f;
                    profile.runSpeed = 1.4f;
                    profile.fleeSpeed = 1.9f;
                    profile.turnSpeed = 360f;
                    profile.sightRange = 8f;
                    profile.sightAngle = 300f;
                    profile.hearingRange = 6f;
                    profile.fleeDistance = 4f;
                    profile.defendDistance = 1.0f;
                    profile.aggression = 0.12f;
                    profile.groupMin = 1;
                    profile.groupMax = 3;
                    profile.groupRadius = 6f;
                    profile.territoryRadius = 18f;
                    profile.coastAffinity = 1f;
                    profile.waterAffinity = 0.7f;
                    profile.idleClip = "Idle";
                    profile.walkClip = "Scuttle";
                    profile.runClip = "Scuttle";
                    profile.eatClip = "Idle";
                    profile.fleeClip = "Flee";
                    profile.lookClip = "Idle";
                    profile.callClip = "Claw";
                    profile.callSfx = LoadAudio("SFX_WaterSplash.wav");
                    profile.fleeSfx = LoadAudio("SFX_WaterSplash.wav");
                    break;
                case "ANI_BirdwingButterfly_A":
                    profile.role = WildlifeRole.Insectivore;
                    profile.activity = WildlifeActivity.Diurnal;
                    profile.diet = "nectar";
                    profile.conservationStatus = "Least Concern (IUCN)";
                    profile.massKg = 0.003f;
                    profile.walkSpeed = 0.8f;
                    profile.runSpeed = 1.2f;
                    profile.fleeSpeed = 1.9f;
                    profile.turnSpeed = 420f;
                    profile.sightRange = 7f;
                    profile.sightAngle = 320f;
                    profile.hearingRange = 2f;
                    profile.fleeDistance = 3f;
                    profile.defendDistance = 0.4f;
                    profile.aggression = 0f;
                    profile.groupMin = 1;
                    profile.groupMax = 3;
                    profile.groupRadius = 8f;
                    profile.territoryRadius = 14f;
                    profile.forestAffinity = 0.5f;
                    profile.canFly = true;
                    profile.flightHeight = 1.4f;
                    profile.idleClip = "Rest";
                    profile.walkClip = "Flutter";
                    profile.runClip = "Flutter";
                    profile.eatClip = "Rest";
                    profile.fleeClip = "Flutter";
                    profile.lookClip = "Rest";
                    profile.callClip = "Rest";
                    profile.specialClip = "Flutter";
                    profile.callSfx = LoadAudio("SFX_ButterflyWing.wav");
                    profile.fleeSfx = LoadAudio("SFX_ButterflyWing.wav");
                    break;
            }
        }

        private static AudioClip LoadAudio(string file)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "/" + file);
        }

        private static void CreateWildlifePrefabs(IEnumerable<WildlifeAsset> assets,
            Dictionary<string, SpeciesProfile> profiles)
        {
            foreach (WildlifeAsset asset in assets)
            {
                profiles.TryGetValue(asset.name, out SpeciesProfile profile);
                CreateWildlifePrefab(asset, profile);
            }
        }

        private static void CreateWildlifePrefab(WildlifeAsset asset, SpeciesProfile profile)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(
                ModelRoot + "/Wildlife/" + asset.name + ".fbx");
            if (model == null)
            {
                Debug.LogError("[PHASE5] Missing wildlife model " + asset.name);
                return;
            }

            var root = (GameObject)PrefabUtility.InstantiatePrefab(model);
            root.name = asset.name;
            ApplyMaterials(root, asset.materials);
            var controller = CreateAnimatorController(asset.name, asset.animations);
            var animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) animator = root.AddComponent<Animator>();
            if (animator.avatar == null)
            {
                Animator avatarSource = root.GetComponentInChildren<Animator>(true);
                if (avatarSource != null && avatarSource != animator)
                    animator.avatar = avatarSource.avatar;
            }
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            var skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer renderer in skinned)
            {
                renderer.updateWhenOffscreen = false;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            AddSkinnedLods(root, skinned);

            if (!asset.name.Contains("Butterfly"))
            {
                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.direction = 1;
                capsule.height = Mathf.Max(0.2f, asset.height_m);
                capsule.radius = Mathf.Clamp(
                    Mathf.Max(asset.width_m, asset.depth_m) * 0.12f, 0.07f, 0.34f);
                capsule.center = new Vector3(0f, capsule.height * 0.5f, 0f);
            }

            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.minDistance = 2f;
            source.maxDistance = 34f;
            source.dopplerLevel = 0.3f;

            var agent = root.AddComponent<WildlifeAgent>();
            agent.Configure(profile, null, null);
            Phase4AssetPipeline.SetLayerRecursive(root,
                LayerWildlife != 0 ? LayerWildlife : 11);
            AddProvenance(root, "WILDLIFE", asset.name, asset.blend, asset.provenance);

            string path = PrefabRoot + "/" + asset.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void CreateCharacterPrefab(CharacterAsset asset)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(
                ModelRoot + "/Character/" + asset.name + ".fbx");
            if (model == null) throw new FileNotFoundException("Missing character model " + asset.name);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(model);
            root.name = asset.name;
            ApplyCharacterMaterials(root);
            var controller = CreateAnimatorController(asset.name, asset.actions);
            var animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) animator = root.AddComponent<Animator>();
            if (animator.avatar == null)
            {
                Animator source = root.GetComponentInChildren<Animator>(true);
                if (source != null && source != animator) animator.avatar = source.avatar;
            }
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            var skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer renderer in skinned)
            {
                renderer.updateWhenOffscreen = false;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            AddCharacterLods(root, skinned);
            AddCharacterHitVolumes(root);

            var facial = root.AddComponent<FacialRigController>();
            facial.Configure(root);
            var voice = root.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 1f;
            var lipSync = root.AddComponent<AudioLipSync>();
            lipSync.Configure(facial, voice);
            int shapes = facial.ShapeCount;
            Debug.Log("[P01] Rowan facial shapes imported: " + shapes);

            Transform handRight = FindBone(root.transform, "HandR");
            Transform handLeft = FindBone(root.transform, "HandL");
            Transform chest = FindBone(root.transform, "Chest");
            Transform gripRight = CreateAnchor(handRight, "GRIP_RightHand",
                PalmOffset(handRight, FindBone(root.transform, "MiddleR1")));
            Transform gripLeft = CreateAnchor(handLeft, "GRIP_LeftHand",
                PalmOffset(handLeft, FindBone(root.transform, "MiddleL1")));
            Transform twoHands = CreateAnchor(chest, "GRIP_TwoHands",
                new Vector3(0f, 0.06f, 0.22f));

            var rig = root.AddComponent<CharacterRigController>();
            rig.Configure(null, animator, gripLeft, gripRight, twoHands);
            AddProvenance(root, "CHARACTER", asset.name, asset.blend, asset.provenance);
            Phase4AssetPipeline.SetLayerRecursive(root,
                LayerPlayer != 0 ? LayerPlayer : 10);

            string path = PrefabRoot + "/" + asset.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static Transform FindBone(Transform root, string name)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child;
            return null;
        }

        private static Transform CreateAnchor(Transform parent, string name, Vector3 localPosition)
        {
            if (parent == null) return null;
            var anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = localPosition;
            anchor.transform.localRotation = Quaternion.identity;
            return anchor.transform;
        }

        /// <summary>Local offset from the wrist bone to the palm grip point.</summary>
        private static Vector3 PalmOffset(Transform hand, Transform finger)
        {
            if (hand == null) return Vector3.zero;
            Vector3 palm = hand.position;
            if (finger != null) palm = Vector3.Lerp(hand.position, finger.position, 0.55f);
            return hand.InverseTransformPoint(palm);
        }

        private static void AddSkinnedLods(GameObject root, SkinnedMeshRenderer[] skinned,
            float near = 0.55f, float mid = 0.20f, float far = 0.055f)
        {
            if (skinned == null || skinned.Length < 2) return;
            var lod0 = skinned.Where(r => r.name.Contains("_LOD0")).ToArray();
            var lod1 = skinned.Where(r => r.name.Contains("_LOD1")).ToArray();
            var lod2 = skinned.Where(r => r.name.Contains("_LOD2")).ToArray();
            if (lod0.Length == 0 || lod1.Length == 0) return;
            var group = root.GetComponent<LODGroup>();
            if (group == null) group = root.AddComponent<LODGroup>();
            if (group == null) return;
            if (lod2.Length > 0)
            {
                group.SetLODs(new[]
                {
                    new LOD(near, lod0),
                    new LOD(mid, lod1),
                    new LOD(far, lod2),
                });
            }
            else
            {
                group.SetLODs(new[]
                {
                    new LOD(near, lod0),
                    new LOD(far, lod1),
                });
            }
            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
            group.RecalculateBounds();
        }

        private static void AddCharacterLods(GameObject root, SkinnedMeshRenderer[] skinned)
        {
            if (skinned == null || skinned.Length == 0) return;
            var levels = new SkinnedMeshRenderer[4][];
            for (int lod = 0; lod < levels.Length; lod++)
            {
                int captured = lod;
                levels[lod] = skinned
                    .Where(r => r.name.EndsWith("_LOD" + captured,
                        StringComparison.Ordinal))
                    .ToArray();
            }
            var group = root.GetComponent<LODGroup>();
            if (group == null) group = root.AddComponent<LODGroup>();
            if (group == null) return;

            var lods = new List<LOD>();
            float[] thresholds = { 0.62f, 0.32f, 0.14f, 0.045f };
            for (int lod = 0; lod < levels.Length; lod++)
            {
                if (levels[lod].Length == 0) continue;
                lods.Add(new LOD(thresholds[lod], levels[lod]));
            }
            if (lods.Count == 0) return;
            group.SetLODs(lods.ToArray());
            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
            group.RecalculateBounds();
            Debug.Log("[P01] Rowan LOD group has " + lods.Count + " levels.");
        }

        /// <summary>
        /// Six authored hit volumes for combat, interaction and cover checks. The
        /// movement capsule is added to the player root by the island builder.
        /// </summary>
        private static void AddCharacterHitVolumes(GameObject root)
        {
            Transform hips = FindBone(root.transform, "Hips");
            void Sphere(string name, Transform parent, Vector3 center, float radius)
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent != null ? parent : root.transform, false);
                go.transform.localPosition = center;
                var collider = go.AddComponent<SphereCollider>();
                collider.radius = radius;
                collider.isTrigger = true;
            }

            void Capsule(string name, Transform parent, Vector3 center,
                float height, float radius)
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent != null ? parent : root.transform, false);
                go.transform.localPosition = center;
                var collider = go.AddComponent<CapsuleCollider>();
                collider.direction = 1;
                collider.height = height;
                collider.radius = radius;
                collider.isTrigger = true;
            }

            Transform head = FindBone(root.transform, "Head");
            Transform chest = FindBone(root.transform, "Chest");
            Transform abdomen = FindBone(root.transform, "Spine");
            Transform armRight = FindBone(root.transform, "UpperArmR");
            Transform armLeft = FindBone(root.transform, "UpperArmL");

            Sphere("HIT_Head", head, new Vector3(0f, 0.095f, 0f), 0.115f);
            Capsule("HIT_Torso", chest, new Vector3(0f, 0.060f, 0f), 0.34f, 0.155f);
            Capsule("HIT_Abdomen", abdomen, new Vector3(0f, 0.030f, 0f), 0.22f, 0.135f);
            Capsule("HIT_Pelvis", hips, new Vector3(0f, -0.020f, 0f), 0.20f, 0.135f);
            Capsule("HIT_ArmR", armRight, new Vector3(0f, -0.135f, 0f), 0.28f, 0.062f);
            Capsule("HIT_ArmL", armLeft, new Vector3(0f, -0.135f, 0f), 0.28f, 0.062f);
        }

        private static AnimatorController CreateAnimatorController(string assetName,
            string[] animations)
        {
            string path = AnimatorRoot + "/" + assetName + ".controller";
            AssetDatabase.DeleteAsset(path);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            if (controller == null) return null;
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            var states = new Dictionary<string, AnimatorState>();
            foreach (string animation in animations ?? Array.Empty<string>())
            {
                AnimationClip clip = FindClip(assetName, animation);
                if (clip == null)
                {
                    Debug.LogWarning("[PHASE5] Missing clip " + animation + " on " + assetName);
                    continue;
                }
                AnimatorState state = machine.AddState(animation);
                state.motion = clip;
                states[animation] = state;
            }
            if (states.TryGetValue("Idle", out AnimatorState idle)) machine.defaultState = idle;
            else if (states.Count > 0) machine.defaultState = states.Values.First();
            return controller;
        }

        private static AnimationClip FindClip(string assetName, string animation)
        {
            string path = assetName.StartsWith("CHR_")
                ? ModelRoot + "/Character/" + assetName + ".fbx"
                : ModelRoot + "/Wildlife/" + assetName + ".fbx";
            foreach (UnityEngine.Object item in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (item is AnimationClip clip && clip.name.Split('|').Last() == animation)
                    return clip;
            }
            return null;
        }

        private static void ApplyVegetationMaterials(GameObject root, VegetationAsset asset)
        {
            Material bark = null;
            Material leaf = null;
            foreach (string materialName in asset.materials ?? Array.Empty<string>())
            {
                Materials.TryGetValue(materialName, out Material material);
                if (materialName.StartsWith("MAT_Bark_")) bark = material;
                else if (materialName.StartsWith("MAT_Leaf_")) leaf = material;
            }

            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                string part = renderer.gameObject.name.ToUpperInvariant();
                Material material;
                if (part.Contains("_BARK")) material = bark;
                else if (part.Contains("_LEAF")) material = leaf;
                else if (part.Contains("_FRUIT")) material = Materials["MAT_Fruit"];
                else if (part.Contains("_FLOWER")) material = Materials["MAT_Flower"];
                else material = leaf != null ? leaf : bark;
                if (material == null) continue;

                var materials = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (int i = 0; i < materials.Length; i++) materials[i] = material;
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
        }

        /// <summary>
        /// Character materials are assigned by authored part name because the
        /// FBX is imported with material import disabled; relying on the imported
        /// material name would collapse every part onto the importer default.
        /// </summary>
        private static void ApplyCharacterMaterials(GameObject root)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                string part = renderer.name.ToLowerInvariant();
                string materialName = part.Contains("_head") ? "MAT_Rowan_Head"
                    : part.Contains("_hair") ? "MAT_Rowan_Hair"
                    : part.Contains("_gear") ? "MAT_Rowan_Gear"
                    : "MAT_Rowan_Body";
                if (!Materials.TryGetValue(materialName, out Material material) ||
                    material == null)
                    throw new InvalidOperationException("Missing " + materialName);
                int slots = Mathf.Max(1, renderer.sharedMaterials.Length);
                var materials = new Material[slots];
                for (int i = 0; i < slots; i++) materials[i] = material;
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
        }

        private static void ApplyMaterials(GameObject root, string[] materialNames)
        {
            string[] names = materialNames ?? Array.Empty<string>();
            int index = 0;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                Material[] imported = renderer.sharedMaterials;
                var materials = new Material[Mathf.Max(1, imported.Length)];
                for (int i = 0; i < materials.Length; i++)
                {
                    Material material = ResolveImportedMaterial(
                        i < imported.Length ? imported[i] : null);
                    if (material == null && names.Length > 0)
                    {
                        string name = names[Mathf.Min(index, names.Length - 1)];
                        Materials.TryGetValue(name, out material);
                    }
                    materials[i] = material;
                    index++;
                }
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
        }

        private static Material ResolveImportedMaterial(Material imported)
        {
            if (imported == null) return null;
            string name = imported.name;
            int dot = name.IndexOf('.');
            if (dot > 0 && int.TryParse(name.Substring(dot + 1), out _))
                name = name.Substring(0, dot);
            int space = name.LastIndexOf(' ');
            if (space > 0 && int.TryParse(name.Substring(space + 1), out _))
                name = name.Substring(0, space);
            if (Materials.TryGetValue(name, out Material mapped)) return mapped;
            return FallbackMaterial(name);
        }

        private static Material FallbackMaterial(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (FallbackMaterials.TryGetValue(name, out Material cached)) return cached;

            Color color;
            float smoothness = 0.35f;
            switch (name)
            {
                case "MAT_Eye_Dark": color = new Color(0.015f, 0.012f, 0.010f); smoothness = 0.72f; break;
                case "MAT_Claw": color = new Color(0.055f, 0.050f, 0.042f); smoothness = 0.30f; break;
                case "MAT_Beak": color = new Color(0.17f, 0.15f, 0.11f); smoothness = 0.42f; break;
                case "MAT_Horn": color = new Color(0.22f, 0.19f, 0.14f); smoothness = 0.34f; break;
                case "MAT_Antler": color = new Color(0.31f, 0.27f, 0.20f); smoothness = 0.30f; break;
                case "MAT_Face_Macaque": color = new Color(0.36f, 0.26f, 0.23f); smoothness = 0.46f; break;
                case "MAT_Tongue": color = new Color(0.42f, 0.17f, 0.20f); smoothness = 0.55f; break;
                case "MAT_Crest_Junglefowl": color = new Color(0.46f, 0.08f, 0.06f); smoothness = 0.40f; break;
                default: color = new Color(0.34f, 0.32f, 0.28f); break;
            }

            Material material = CreatePlainMaterial(name, color, 1f - smoothness, 0f, Color.black);
            FallbackMaterials[name] = material;
            return material;
        }

        private static void RemoveColliders(GameObject root)
        {
            foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
                UnityEngine.Object.DestroyImmediate(collider);
        }

        private static void AddProvenance(GameObject root, string category, string name,
            string blend, string note)
        {
            string recordPath = ProvenanceRoot + "/PROV5_" + name + ".asset";
            var record = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(recordPath);
            if (record == null)
            {
                record = ScriptableObject.CreateInstance<AssetProvenanceRecord>();
                AssetDatabase.CreateAsset(record, recordPath);
            }
            record.assetKey = "PHASE5_" + name;
            record.displayName = name;
            record.publisher = "LAST SIGNAL (in-house)";
            record.licence = "Project-owned original procedural asset";
            record.licenceUrl = string.Empty;
            record.sourceUrl = string.Empty;
            record.attribution = "Authored in Blender 4.5 LTS by the LAST SIGNAL Phase 5 " +
                                 "procedural asset tools.";
            record.originalArchive = blend;
            record.originalSha256 = HashFile(Path.Combine(ProjectRoot, blend));
            record.acquisitionStatus = "CREATED_IN_HOUSE";
            record.integrationStatus = "PHASE5_INTEGRATED";
            record.isOfficialGamoraAsset = false;
            record.notes = note + " Category: " + category +
                           ". Original species interpretation; not a scan.";
            EditorUtility.SetDirty(record);
            var provenance = root.GetComponent<AssetProvenance>();
            if (provenance == null) provenance = root.AddComponent<AssetProvenance>();
            provenance.Configure(record);
        }

        private static string HashFile(string path)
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
    }
}

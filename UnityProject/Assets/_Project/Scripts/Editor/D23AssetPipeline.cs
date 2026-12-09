using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LastSignal.Provenance;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// D23 Blender-to-Unity asset pipeline. Copies the D23 character, wildlife
    /// and prop FBX exports into the Unity project, imports the humanoid and
    /// generic rigs with their action clips, builds tinted URP materials from
    /// the project-owned P01 and Phase 5 texture sets, assembles LOD prefabs in
    /// Resources for the runtime cast/wildlife/prop loaders, and records
    /// provenance for every asset.
    ///
    /// This stage deliberately does not claim hero-art parity. It proves the
    /// Blender assets are real imported, rigged, textured Unity assets with
    /// clips and LODs, and it fails loudly if any of that is missing.
    /// </summary>
    public static class D23AssetPipeline
    {
        public const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        // Unity's AssetDatabase works relative to the Unity project folder; the
        // Blender exports and registers live one level above it.
        public const string UnityRoot = ProjectRoot + "/UnityProject";
        private const string ModelRoot = "Assets/_Project/Art/D23/Models";
        private const string MaterialRoot = "Assets/_Project/Art/D23/Materials";
        private const string AnimatorRoot = "Assets/_Project/Animations/D23";
        private const string ResourcesRoot = "Assets/_Project/Resources/D23";
        private const string ProvenanceRoot = "Assets/_Project/Data/Provenance/D23";
        private const string CharTexRoot =
            "Assets/_Project/Art/Textures/P01/Character";
        private const string CreatureTexRoot =
            "Assets/_Project/Art/Textures/Phase5/Creatures";
        private const string EvidenceDir =
            "Documentation/04_Audit/Evidence/D23";
        private const string D24EvidenceDir =
            "Documentation/04_Audit/Evidence/D24";
        private const string CharacterRegisterPath =
            "Assets_Custom/Exports/D23_CHARACTER_REGISTER.json";
        private const string D24CharacterRegisterPath =
            "Assets_Custom/Exports/D24_CHARACTER_REGISTER.json";
        private const string D24ModelRoot = "Assets/_Project/Art/D24/Models";
        private const string D24ResourcesRoot = "Assets/_Project/Resources/D24";
        private const string D24MaterialRoot = "Assets/_Project/Art/D24/Materials";
        private const string WildlifeRegisterPath =
            "Assets_Custom/Exports/D23_WILDLIFE_REGISTER.json";
        private const string PropRegisterPath =
            "Assets_Custom/Exports/D23_PROP_REGISTER.json";

        [Serializable]
        public sealed class CharacterRecord
        {
            public string name;
            public string character;
            public string role;
            public float height_m;
            public string blend;
            public string fbx;
            public string[] actions;
            public string[] limitations;
            public float[] skin_tint;
            public float[] hair_tint;
            public float[] gear_tint;
            public float[] beard_tint;
            public float[] under_tint;
            public float[] outer_tint;
            public float[] trousers_tint;
            public float[] footwear_tint;
            public float[] accent_tint;
            public float[] metal_tint;
            public float[] leather_tint;
            public string[] materials;
            public string provenance;
        }

        [Serializable]
        private sealed class CharacterRegister
        {
            public CharacterRecord[] assets;
        }

        [Serializable]
        public sealed class WildlifeRecord
        {
            public string name;
            public string common_names;
            public string blend;
            public string fbx;
            public string[] animations;
            public float width_m;
            public float depth_m;
            public float height_m;
            public string provenance;
        }

        [Serializable]
        private sealed class WildlifeRegister
        {
            public WildlifeRecord[] assets;
        }

        [Serializable]
        public sealed class PropRecord
        {
            public string name;
            public string title;
            public string category;
            public string purpose;
            public string blend;
            public string fbx;
            public float width_m;
            public float depth_m;
            public float height_m;
            public string provenance;
        }

        [Serializable]
        private sealed class PropRegister
        {
            public PropRecord[] assets;
        }

        private static readonly Dictionary<string, Material> Materials =
            new Dictionary<string, Material>();

        [MenuItem("LAST SIGNAL/D23 - Build Blender Assets Into Unity")]
        public static void BuildAll()
        {
            CharacterRegister characters = Load<CharacterRegister>(CharacterRegisterPath);
            WildlifeRegister wildlife = Load<WildlifeRegister>(WildlifeRegisterPath);
            PropRegister props = Load<PropRegister>(PropRegisterPath);
            if (characters?.assets == null || characters.assets.Length == 0)
                throw new InvalidOperationException("D23 character register is empty.");
            if (wildlife?.assets == null || wildlife.assets.Length == 0)
                throw new InvalidOperationException("D23 wildlife register is empty.");
            if (props?.assets == null || props.assets.Length == 0)
                throw new InvalidOperationException("D23 prop register is empty.");

            int failures = 0;
            var summary = new StringBuilder();
            summary.Append("{\n  \"phase\": \"D23\",\n");
            summary.Append("  \"characters\": ").Append(characters.assets.Length)
                .Append(",\n  \"wildlife\": ").Append(wildlife.assets.Length)
                .Append(",\n  \"props\": ").Append(props.assets.Length).Append(",\n");
            summary.Append("  \"assets\": [\n");
            var entries = new List<string>();

            foreach (CharacterRecord record in characters.assets)
            {
                try
                {
                    entries.Add(BuildCharacter(record));
                }
                catch (Exception error)
                {
                    failures++;
                    Debug.LogError("[D23-ASSETS] Character " + record.name + " failed: " +
                                   error);
                }
            }
            foreach (WildlifeRecord record in wildlife.assets)
            {
                try
                {
                    entries.Add(BuildWildlife(record));
                }
                catch (Exception error)
                {
                    failures++;
                    Debug.LogError("[D23-ASSETS] Wildlife " + record.name + " failed: " +
                                   error);
                }
            }
            foreach (PropRecord record in props.assets)
            {
                try
                {
                    entries.Add(BuildProp(record));
                }
                catch (Exception error)
                {
                    failures++;
                    Debug.LogError("[D23-ASSETS] Prop " + record.name + " failed: " +
                                   error);
                }
            }

            summary.Append(string.Join(",\n", entries));
            summary.Append("\n  ],\n  \"failures\": ").Append(failures).Append(",\n");
            summary.Append("  \"result\": \"").Append(failures == 0 ? "PASS" : "FAIL")
                .Append("\"\n}\n");
            Directory.CreateDirectory(Path.Combine(ProjectRoot, EvidenceDir));
            File.WriteAllText(Path.Combine(ProjectRoot, EvidenceDir,
                "D23_ASSET_PIPELINE_MANIFEST.json"), summary.ToString());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[D23-ASSETS] characters=" + characters.assets.Length +
                      " wildlife=" + wildlife.assets.Length +
                      " props=" + props.assets.Length + " failures=" + failures);
            if (failures > 0)
                throw new InvalidOperationException(
                    "D23 asset pipeline reported " + failures + " failures.");
        }

        [MenuItem("LAST SIGNAL/D23 - Debug One Character")]
        public static void DebugOneCharacter()
        {
            CharacterRegister register = Load<CharacterRegister>(CharacterRegisterPath);
            BuildCharacter(register.assets[0]);
        }

        [MenuItem("LAST SIGNAL/D24 - Build Characters Into Unity")]
        public static void BuildD24Characters()
        {
            CharacterRegister register = Load<CharacterRegister>(D24CharacterRegisterPath);
            if (register?.assets == null || register.assets.Length == 0)
                throw new InvalidOperationException("D24 character register is empty.");
            int failures = 0;
            var entries = new List<string>();
            foreach (CharacterRecord record in register.assets)
            {
                try
                {
                    entries.Add(BuildCharacter(record, D24ModelRoot,
                        D24ResourcesRoot, D24MaterialRoot));
                }
                catch (Exception error)
                {
                    failures++;
                    Debug.LogError("[D24-ASSETS] Character " + record.name +
                                   " failed: " + error);
                }
            }
            string manifest = "{\n  \"phase\": \"D24\",\n  \"characters\": " +
                              register.assets.Length + ",\n  \"failures\": " +
                              failures + ",\n  \"assets\": [\n" +
                              string.Join(",\n", entries) +
                              "\n  ],\n  \"result\": \"" +
                              (failures == 0 ? "PASS" : "FAIL") + "\"\n}\n";
            string dir = Path.Combine(ProjectRoot, D24EvidenceDir);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "D24_CHARACTER_PIPELINE_MANIFEST.json"),
                manifest);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[D24-ASSETS] characters=" + register.assets.Length +
                      " failures=" + failures);
            if (failures > 0)
                throw new InvalidOperationException(
                    "D24 character pipeline reported " + failures + " failures.");
        }

        // ------------------------------------------------------------------ copy

        private static string CopyModel(string sourceRelative, string destinationAsset)
        {
            string source = Path.Combine(ProjectRoot, sourceRelative);
            string destination = Path.Combine(UnityRoot, destinationAsset);
            if (!File.Exists(source))
                throw new FileNotFoundException("Missing Blender export " + source);
            // The folder must be registered through the AssetDatabase first.
            // A folder created only by System.IO is not picked up by Refresh in
            // a batch executeMethod, so ImportAsset reports the new file as
            // missing even though it is on disk.
            EnsureFolder(Path.GetDirectoryName(destinationAsset));
            // D24: the Blender export is the source of truth. Always copy so a
            // regenerated .blend/.fbx cannot leave a stale model in Unity.
            File.Copy(source, destination, true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(destinationAsset,
                ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            return destinationAsset;
        }

        // -------------------------------------------------------------- characters

        private static string BuildCharacter(CharacterRecord record,
            string modelRoot = ModelRoot, string resourcesRoot = ResourcesRoot,
            string materialRoot = MaterialRoot)
        {
            string assetPath = modelRoot + "/Character/" + record.name + ".fbx";
            RemoveResourcesFbx(resourcesRoot + "/Characters/" + record.name + ".fbx");
            CopyModel(record.fbx, assetPath);
            ConfigureCharacterModel(assetPath);

            Dictionary<string, Material> map = CharacterMaterials(record, materialRoot);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null) throw new InvalidOperationException("Missing " + assetPath);

            string prefabPath = resourcesRoot + "/Characters/" + record.name + ".prefab";
            AssetDatabase.DeleteAsset(prefabPath);
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(model);
            root.name = record.name;
            // D24: flatten the model instance into a plain prefab. A variant
            // stores controller overrides against FBX fileIDs that change on
            // every re-export, which silently dropped animators on some cast.
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);
            ApplyMaterials(root, map);

            int skinCount = 0;
            foreach (SkinnedMeshRenderer renderer in
                     root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                renderer.updateWhenOffscreen = false;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
                skinCount++;
            }
            if (skinCount < 3)
                throw new InvalidOperationException(record.name + " has only " +
                    skinCount + " skinned LOD meshes.");

            AddLodGroup(root, new[] { 0.50f, 0.18f, 0.06f });
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.height = Mathf.Max(1.2f, record.height_m);
            capsule.radius = 0.26f;
            capsule.center = new Vector3(0f, capsule.height * 0.5f, 0f);

            Animator animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = CreateController(record.name,
                record.actions, assetPath);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            AddProvenance(root, "CHARACTER", record.name, record.blend,
                record.provenance);
            EnsureFolder(resourcesRoot + "/Characters");
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            RemoveResourcesFbx(resourcesRoot + "/Characters/" + record.name + ".fbx");

            return Entry(record.name, "Character", prefabPath, record.blend,
                skinCount + " skinned LOD meshes", record.actions.Length);
        }

        private static void ConfigureCharacterModel(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new FileNotFoundException("No importer " + path);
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
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            importer.autoGenerateAvatarMappingIfUnspecified = false;
            importer.humanDescription = Phase5AssetPipeline.BuildHumanDescription(
                Phase5AssetPipeline.BuildSkeleton(path));
            importer.clipAnimations = ConfigureClips(importer.defaultClipAnimations);
            importer.SaveAndReimport();
            RequireAvatar(path);
        }

        private static void RequireAvatar(string path)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Animator animator = model != null
                ? model.GetComponentInChildren<Animator>(true) : null;
            if (animator == null || animator.avatar == null || !animator.avatar.isValid)
                throw new InvalidOperationException(
                    "Humanoid avatar did not import for " + path);
        }

        private static ModelImporterClipAnimation[] ConfigureClips(
            ModelImporterClipAnimation[] source)
        {
            var configured = new List<ModelImporterClipAnimation>();
            foreach (ModelImporterClipAnimation clip in source)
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
            return configured.ToArray();
        }

        private static string CanonicalClip(string takeName, string clipName)
        {
            string name = string.IsNullOrEmpty(clipName) ? takeName : clipName;
            if (string.IsNullOrEmpty(name)) return string.Empty;
            int split = name.LastIndexOf('|');
            return split >= 0 ? name.Substring(split + 1) : name;
        }

        // ---------------------------------------------------------------- wildlife

        private static string BuildWildlife(WildlifeRecord record)
        {
            string assetPath = ModelRoot + "/Wildlife/" + record.name + ".fbx";
            CopyModel(record.fbx, assetPath);
            ConfigureRigidModel(assetPath, true);
            Dictionary<string, Material> map = WildlifeMaterials();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null) throw new InvalidOperationException("Missing " + assetPath);

            string prefabPath = ResourcesRoot + "/Wildlife/" + record.name + ".prefab";
            AssetDatabase.DeleteAsset(prefabPath);
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(model);
            root.name = record.name;
            // D24: flatten the model instance into a plain prefab. A variant
            // stores controller overrides against FBX fileIDs that change on
            // every re-export, which silently dropped animators on some cast.
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);
            ApplyMaterials(root, map);
            foreach (SkinnedMeshRenderer renderer in
                     root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                renderer.updateWhenOffscreen = false;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }

            AddLodGroup(root, new[] { 0.45f, 0.16f, 0.05f });
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.height = Mathf.Max(0.16f, record.height_m);
            capsule.radius = Mathf.Clamp(
                Mathf.Max(record.width_m, record.depth_m) * 0.16f, 0.04f, 0.45f);
            capsule.center = new Vector3(0f, capsule.height * 0.5f, 0f);

            Animator animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = CreateController(record.name,
                record.animations, assetPath);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            AddProvenance(root, "WILDLIFE", record.name, record.blend,
                record.provenance);
            EnsureFolder(ResourcesRoot + "/Wildlife");
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            RemoveResourcesFbx(ResourcesRoot + "/Wildlife/" + record.name + ".fbx");

            return Entry(record.name, "Wildlife", prefabPath, record.blend,
                "Rigged generic wildlife", record.animations.Length);
        }

        private static void ConfigureRigidModel(string path, bool animated)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new FileNotFoundException("No importer " + path);
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importAnimation = animated;
            importer.animationType = animated
                ? ModelImporterAnimationType.Generic
                : ModelImporterAnimationType.None;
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
            if (animated)
            {
                ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
                foreach (ModelImporterClipAnimation clip in clips)
                {
                    clip.loopTime = true;
                    clip.wrapMode = WrapMode.Loop;
                }
                importer.clipAnimations = clips;
            }
            importer.SaveAndReimport();
        }

        // ------------------------------------------------------------------- props

        private static string BuildProp(PropRecord record)
        {
            string assetPath = ModelRoot + "/Props/" + record.name + ".fbx";
            CopyModel(record.fbx, assetPath);
            ConfigureRigidModel(assetPath, false);
            Dictionary<string, Material> map = PropMaterials();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null) throw new InvalidOperationException("Missing " + assetPath);

            string prefabPath = ResourcesRoot + "/Props/" + record.name + ".prefab";
            AssetDatabase.DeleteAsset(prefabPath);
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(model);
            root.name = record.name;
            // D24: flatten the model instance into a plain prefab. A variant
            // stores controller overrides against FBX fileIDs that change on
            // every re-export, which silently dropped animators on some cast.
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);
            ApplyMaterials(root, map);
            foreach (MeshRenderer renderer in
                     root.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }

            AddLodGroup(root, new[] { 0.35f, 0.12f, 0.04f });
            var box = root.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, record.height_m * 0.5f, 0f);
            box.size = new Vector3(Mathf.Max(0.02f, record.width_m),
                Mathf.Max(0.02f, record.height_m),
                Mathf.Max(0.02f, record.depth_m));
            box.isTrigger = true;

            AddProvenance(root, "PROP", record.name, record.blend,
                record.provenance);
            EnsureFolder(ResourcesRoot + "/Props");
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);

            return Entry(record.name, record.category, prefabPath, record.blend,
                "Static prop with runtime equip animation", 0);
        }

        // --------------------------------------------------------------- materials

        private static Dictionary<string, Material> CharacterMaterials(
            CharacterRecord record, string materialRoot = MaterialRoot)
        {
            Color skin = Tint(record.skin_tint, new Color(0.72f, 0.54f, 0.42f));
            Color hair = Tint(record.hair_tint, new Color(0.16f, 0.12f, 0.09f));
            Color gear = Tint(record.gear_tint, new Color(0.30f, 0.32f, 0.28f));
            Color beard = Tint(record.beard_tint, hair);
            Color under = Tint(record.under_tint, gear);
            Color outer = Tint(record.outer_tint, gear);
            Color trousers = Tint(record.trousers_tint, gear);
            Color footwear = Tint(record.footwear_tint, gear);
            Color accent = Tint(record.accent_tint, gear);
            Color metal = Tint(record.metal_tint, new Color(0.55f, 0.55f, 0.55f));
            Color leather = Tint(record.leather_tint, gear);
            string shortName = record.name.Replace("CHR_", "");
            const string cloth = "TEX_D24_Fabric_1K";
            var map = new Dictionary<string, Material>
            {
                { "MAT_" + shortName + "_Body",
                    EnsureCharacterMaterial(shortName + "_Body", skin,
                        "TEX_Rowan_Body_2K", 0.62f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Head",
                    EnsureCharacterMaterial(shortName + "_Head", skin,
                        "TEX_Rowan_Head_4K", 0.58f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Hair",
                    EnsureCharacterMaterial(shortName + "_Hair", hair,
                        "TEX_Rowan_Hair_2K", 0.66f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Beard",
                    EnsureCharacterMaterial(shortName + "_Beard", beard,
                        "TEX_Rowan_Hair_2K", 0.72f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Under",
                    EnsureCharacterMaterial(shortName + "_Under", under,
                        cloth, 0.78f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Outer",
                    EnsureCharacterMaterial(shortName + "_Outer", outer,
                        cloth, 0.70f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Trousers",
                    EnsureCharacterMaterial(shortName + "_Trousers", trousers,
                        cloth, 0.80f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Footwear",
                    EnsureCharacterMaterial(shortName + "_Footwear", footwear,
                        "TEX_Rowan_Gear_1K", 0.66f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Accent",
                    EnsureCharacterMaterial(shortName + "_Accent", accent,
                        cloth, 0.56f, 0f, materialRoot) },
                { "MAT_" + shortName + "_Metal",
                    EnsureCharacterMaterial(shortName + "_Metal", metal,
                        cloth, 0.34f, 0.85f, materialRoot) },
                { "MAT_" + shortName + "_Leather",
                    EnsureCharacterMaterial(shortName + "_Leather", leather,
                        "TEX_Rowan_Gear_1K", 0.58f, 0f, materialRoot) },
            };
            Materials.Clear();
            foreach (KeyValuePair<string, Material> pair in map)
                Materials[pair.Key] = pair.Value;
            return map;
        }

        private static Material EnsureCharacterMaterial(string key, Color tint,
            string textureStem, float smoothness, float metallic = 0f,
            string materialRoot = MaterialRoot)
        {
            string path = materialRoot + "/Character/MAT_" + key + ".mat";
            Material material = EditorAsset<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (material == null)
            {
                EnsureFolder(Path.GetDirectoryName(path));
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "MAT_" + key;
            material.SetTexture("_BaseMap", Tex(textureStem + "_Albedo.png",
                CharTexRoot));
            material.SetColor("_BaseColor", tint);
            material.SetTexture("_BumpMap", Tex(textureStem + "_Normal.png",
                CharTexRoot));
            material.SetFloat("_BumpScale", 0.85f);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Cull", 2f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Dictionary<string, Material> WildlifeMaterials()
        {
            var defs = new Dictionary<string, Material>
            {
                { "MAT_Fur_Goat", WildlifeMaterial("Fur_Goat",
                    new Color(0.62f, 0.54f, 0.42f), 0.80f,
                    "TEX_Fur_Deer_1K") },
                { "MAT_Fur_Rat", WildlifeMaterial("Fur_Rat",
                    new Color(0.34f, 0.30f, 0.25f), 0.82f,
                    "TEX_Fur_Macaque_1K") },
                { "MAT_Feather_Gull", WildlifeMaterial("Feather_Gull",
                    new Color(0.94f, 0.94f, 0.90f), 0.70f,
                    "TEX_Feather_Hornbill_1K") },
                { "MAT_Skin_Eel", WildlifeMaterial("Skin_Eel",
                    new Color(0.50f, 0.46f, 0.30f), 0.55f,
                    "TEX_Skin_Lizard_1K") },
                { "MAT_Fin_Eel", SolidMaterial("Fin_Eel",
                    new Color(0.44f, 0.38f, 0.22f), 0.60f, 0f) },
                { "MAT_Eye_Dark", SolidMaterial("Eye_Dark",
                    new Color(0.03f, 0.025f, 0.02f), 0.16f, 0f) },
                { "MAT_Beak", SolidMaterial("Beak",
                    new Color(0.52f, 0.42f, 0.24f), 0.42f, 0f) },
                { "MAT_Claw", SolidMaterial("Claw",
                    new Color(0.26f, 0.22f, 0.17f), 0.50f, 0f) },
                { "MAT_Horn", SolidMaterial("Horn",
                    new Color(0.70f, 0.66f, 0.54f), 0.44f, 0f) },
            };
            Materials.Clear();
            foreach (KeyValuePair<string, Material> pair in defs)
                Materials[pair.Key] = pair.Value;
            return defs;
        }

        private static Material WildlifeMaterial(string key, Color tint,
            float smoothness, string textureStem)
        {
            string path = MaterialRoot + "/Wildlife/MAT_" + key + ".mat";
            Material material = EditorAsset<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (material == null)
            {
                EnsureFolder(Path.GetDirectoryName(path));
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "MAT_" + key;
            material.SetTexture("_BaseMap", Tex(textureStem + "_Albedo.png",
                CreatureTexRoot));
            material.SetColor("_BaseColor", tint);
            material.SetTexture("_BumpMap", Tex(textureStem + "_Normal.png",
                CreatureTexRoot));
            material.SetFloat("_BumpScale", 0.8f);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Cull", 2f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Dictionary<string, Material> PropMaterials()
        {
            var colors = new Dictionary<string, Color>
            {
                { "Metal_Dark", new Color(0.11f, 0.12f, 0.13f) },
                { "Metal_Steel", new Color(0.55f, 0.57f, 0.59f) },
                { "Metal_Brass", new Color(0.66f, 0.50f, 0.22f) },
                { "Plastic_Yellow", new Color(0.78f, 0.60f, 0.12f) },
                { "Plastic_Black", new Color(0.07f, 0.075f, 0.08f) },
                { "Plastic_Red", new Color(0.56f, 0.11f, 0.09f) },
                { "Rubber", new Color(0.05f, 0.05f, 0.05f) },
                { "Ceramic", new Color(0.82f, 0.80f, 0.74f) },
                { "Paper", new Color(0.84f, 0.80f, 0.66f) },
                { "Paper_Ink", new Color(0.12f, 0.13f, 0.12f) },
                { "Canvas", new Color(0.40f, 0.38f, 0.30f) },
                { "Glass_Valve", new Color(0.64f, 0.72f, 0.74f) },
                { "Copper", new Color(0.68f, 0.35f, 0.18f) },
            };
            var metallic = new Dictionary<string, float>
            {
                { "Metal_Dark", 0.85f }, { "Metal_Steel", 0.9f },
                { "Metal_Brass", 0.8f }, { "Copper", 0.95f },
                { "Glass_Valve", 0.1f },
            };
            var smoothness = new Dictionary<string, float>
            {
                { "Metal_Dark", 0.58f }, { "Metal_Steel", 0.66f },
                { "Metal_Brass", 0.62f }, { "Copper", 0.65f },
                { "Glass_Valve", 0.92f }, { "Paper", 0.12f },
                { "Paper_Ink", 0.10f }, { "Canvas", 0.08f },
                { "Rubber", 0.14f },
            };
            var renamed = new Dictionary<string, Material>();
            foreach (KeyValuePair<string, Color> pair in colors)
            {
                Material material = EnsurePropMaterial(pair.Key, pair.Value,
                    smoothness.TryGetValue(pair.Key, out float s) ? s : 0.42f,
                    metallic.TryGetValue(pair.Key, out float m) ? m : 1f);
                renamed[pair.Key] = material;
            }
            Materials.Clear();
            foreach (KeyValuePair<string, Material> pair in renamed)
                Materials[pair.Key] = pair.Value;
            return renamed;
        }

        private static Material EnsurePropMaterial(string key, Color color,
            float smoothness, float metallic)
        {
            string path = MaterialRoot + "/Props/MAT_" + key + ".mat";
            Material material = EditorAsset<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (material == null)
            {
                EnsureFolder(Path.GetDirectoryName(path));
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = key;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Cull", 2f);
            if (key == "Glass_Valve")
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material SolidMaterial(string key, Color color,
            float smoothness, float metallic)
        {
            string path = MaterialRoot + "/Shared/MAT_" + key + ".mat";
            Material material = EditorAsset<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (material == null)
            {
                EnsureFolder(Path.GetDirectoryName(path));
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.name = "MAT_" + key;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Cull", 2f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void ApplyMaterials(GameObject root,
            Dictionary<string, Material> map)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                Material[] slots = renderer.sharedMaterials;
                if (slots == null || slots.Length == 0) continue;
                for (int i = 0; i < slots.Length; i++)
                {
                    string name = slots[i] != null ? slots[i].name : string.Empty;
                    if (map.TryGetValue(name, out Material material) &&
                        material != null)
                        slots[i] = material;
                }
                renderer.sharedMaterials = slots;
            }
        }

        private static Texture2D Tex(string file, string folder)
        {
            string path = folder + "/" + file;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null) Debug.LogWarning("[D23-ASSETS] Missing texture " + path);
            return texture;
        }

        private static Color Tint(float[] values, Color fallback)
        {
            if (values == null || values.Length < 3) return fallback;
            return new Color(values[0], values[1], values[2], 1f);
        }

        // ------------------------------------------------------------------ prefabs

        private static void AddLodGroup(GameObject root, float[] heights)
        {
            var groups = new List<Renderer>[3];
            for (int i = 0; i < groups.Length; i++) groups[i] = new List<Renderer>();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                int lod = renderer.name.Contains("_LOD2") ? 2
                    : renderer.name.Contains("_LOD1") ? 1 : 0;
                groups[lod].Add(renderer);
            }
            if (groups[0].Count == 0) return;
            LODGroup group = root.GetComponent<LODGroup>();
            if (group == null) group = root.AddComponent<LODGroup>();
            var lods = new List<LOD>();
            for (int i = 0; i < 3; i++)
            {
                if (groups[i].Count == 0) continue;
                lods.Add(new LOD(heights[Mathf.Min(i, heights.Length - 1)],
                    groups[i].ToArray()));
            }
            group.SetLODs(lods.ToArray());
            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
            group.RecalculateBounds();
        }

        private static AnimatorController CreateController(string assetName,
            string[] actions, string modelPath)
        {
            string path = AnimatorRoot + "/" + assetName + ".controller";
            AssetDatabase.DeleteAsset(path);
            EnsureFolder(Path.GetDirectoryName(path));
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            var states = new Dictionary<string, AnimatorState>();
            foreach (string action in actions ?? Array.Empty<string>())
            {
                AnimationClip clip = FindClip(modelPath, action);
                if (clip == null)
                {
                    Debug.LogWarning("[D23-ASSETS] Missing clip " + action + " in " +
                                     assetName);
                    continue;
                }
                AnimatorState state = machine.AddState(action);
                state.motion = clip;
                states[action] = state;
            }
            if (states.TryGetValue("Idle", out AnimatorState idle))
                machine.defaultState = idle;
            else if (states.Count > 0) machine.defaultState = states.Values.First();
            if (states.Count == 0)
                throw new InvalidOperationException(
                    "No animation clips imported for " + assetName);
            return controller;
        }

        private static AnimationClip FindClip(string modelPath, string action)
        {
            foreach (UnityEngine.Object item in
                     AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                if (item is AnimationClip clip &&
                    clip.name.Split('|').Last() == action)
                    return clip;
            }
            return null;
        }

        // --------------------------------------------------------------- provenance

        private static void AddProvenance(GameObject root, string category,
            string name, string blend, string note)
        {
            string recordPath = ProvenanceRoot + "/PROV23_" + name + ".asset";
            EnsureFolder(Path.GetDirectoryName(recordPath));
            var record = EditorAsset<AssetProvenanceRecord>(recordPath);
            if (record == null)
            {
                record = ScriptableObject.CreateInstance<AssetProvenanceRecord>();
                AssetDatabase.CreateAsset(record, recordPath);
            }
            record.assetKey = "D23_" + name;
            record.displayName = name;
            record.publisher = "LAST SIGNAL (in-house)";
            record.licence = "Project-owned original procedural asset";
            record.sourceUrl = string.Empty;
            record.attribution =
                "Authored in Blender 4.5 LTS by the LAST SIGNAL D23 tools.";
            record.originalArchive = blend ?? string.Empty;
            record.originalSha256 = HashFile(Path.Combine(ProjectRoot,
                blend ?? string.Empty));
            record.acquisitionStatus = "CREATED_IN_HOUSE";
            record.integrationStatus = "D23_INTEGRATED";
            record.isOfficialGamoraAsset = false;
            record.notes = (note ?? string.Empty) + " Category: " + category +
                           ". Original in-house interpretation; not a scan.";
            EditorUtility.SetDirty(record);
            var provenance = root.GetComponent<AssetProvenance>();
            if (provenance == null) provenance = root.AddComponent<AssetProvenance>();
            provenance.Configure(record);
        }

        private static string HashFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return string.Empty;
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // ------------------------------------------------------------------ helpers

        private static void RemoveResourcesFbx(string assetPath)
        {
            if (File.Exists(Path.Combine(UnityRoot, assetPath)))
                AssetDatabase.DeleteAsset(assetPath);
        }

        /// <summary>Creates each missing segment through the AssetDatabase so a
        /// following CreateAsset call targets a folder Unity already knows.</summary>
        private static void EnsureFolder(string assetFolder)
        {
            if (string.IsNullOrEmpty(assetFolder)) return;
            string[] parts = assetFolder.Replace('\\', '/').Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static T Load<T>(string relative) where T : class
        {
            string path = Path.Combine(ProjectRoot, relative);
            if (!File.Exists(path))
                throw new FileNotFoundException("Missing register " + path);
            return JsonUtility.FromJson<T>(File.ReadAllText(path));
        }

        private static T EditorAsset<T>(string assetPath) where T : UnityEngine.Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(assetPath);
        }

        private static string Entry(string name, string category, string prefab,
            string blend, string detail, int clips)
        {
            var builder = new StringBuilder();
            builder.Append("    { \"name\": \"").Append(name)
                .Append("\", \"category\": \"").Append(category)
                .Append("\", \"prefab\": \"").Append(prefab)
                .Append("\", \"source_blend\": \"").Append(blend)
                .Append("\", \"detail\": \"").Append(detail.Replace("\"", "'"))
                .Append("\", \"clips\": ").Append(clips).Append(" }");
            return builder.ToString();
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.Provenance;
using LastSignal.World;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Phase 5 verification. Proves the Phase 4 scene is byte-identical, the 12
    /// vegetation species and 8 wildlife species are distinct authored assets,
    /// Rowan's rig and hand anchors are on the skeleton, and the Phase 5 scene
    /// wires the clock, weather, ambience, wildlife and horror zones. Behavioural
    /// checks drive the real components; the PlayMode suite covers movement and
    /// animation over time.
    /// </summary>
    public static class Phase5Validation
    {
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase5.unity";
        public const string Phase4ScenePath = "Assets/_Project/Scenes/Island_Phase4.unity";
        public const string ReportPath = "Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt";
        public const string Phase4SceneHash =
            "3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b";

        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";

        private static readonly StringBuilder Results = new StringBuilder();
        private static int failures;
        private static int passes;

        [Serializable] private sealed class VegetationRegister
        {
            public Phase5AssetPipeline.VegetationAsset[] assets;
        }

        [Serializable] private sealed class WildlifeRegister
        {
            public Phase5AssetPipeline.WildlifeAsset[] assets;
        }

        [Serializable] private sealed class CharacterRegister
        {
            public Phase5AssetPipeline.CharacterAsset[] assets;
        }

        [Serializable] private sealed class TextureRecord
        {
            public string file;
            public int width;
            public int height;
            public string sha256;
        }

        [Serializable] private sealed class TextureRegister
        {
            public TextureRecord[] textures;
        }

        [Serializable] private sealed class AudioRecord
        {
            public string file;
            public float duration_seconds;
            public bool loop;
            public string sha256;
        }

        [Serializable] private sealed class AudioRegister
        {
            public AudioRecord[] clips;
        }

        [Serializable] private sealed class AtlasRecord
        {
            public string file;
            public int width;
            public int height;
            public string sha256;
        }

        [Serializable] private sealed class AtlasRegister
        {
            public AtlasRecord[] atlases;
        }

        [MenuItem("LAST SIGNAL/Phase 5 - Validate")]
        public static void ValidateAll()
        {
            Results.Clear();
            failures = 0;
            passes = 0;

            Results.AppendLine("LAST SIGNAL - PHASE 5 VALIDATION");
            Results.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            Results.AppendLine("Unity: " + Application.unityVersion);
            Results.AppendLine("Scene: " + ScenePath);
            Results.AppendLine();

            CheckFrozenBaseline();
            CheckRegisters();
            CheckVegetationLibrary();
            CheckWildlifeLibrary();
            CheckCharacter();
            CheckScene();
            CheckBehaviour();

            // Discard in-memory edits made by the behavioural checks.
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Results.AppendLine();
            Results.AppendLine("SUMMARY: " + passes + " passed, " + failures + " failed, " +
                               (passes + failures) + " total");
            Results.AppendLine(failures == 0
                ? "RESULT: PHASE 5 VALIDATION PASSED"
                : "RESULT: PHASE 5 VALIDATION FAILED");

            string absolute = Path.Combine(ProjectRoot, ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolute) ?? ProjectRoot);
            File.WriteAllText(absolute, Results.ToString());
            Debug.Log("[PHASE5] Validation wrote " + absolute + " (" + passes + " pass / " +
                      failures + " fail)");
            if (Application.isBatchMode && failures > 0) EditorApplication.Exit(1);
        }

        // ------------------------------------------------------------- baseline

        private static void CheckFrozenBaseline()
        {
            Section("Frozen Phase 4 baseline");

            string phase4Scene = Path.Combine(ProjectRoot, "UnityProject", Phase4ScenePath);
            Check(File.Exists(phase4Scene), "Phase 4 scene exists");
            Check(File.Exists(phase4Scene) &&
                  Sha256(phase4Scene) == Phase4SceneHash,
                "Phase 4 scene SHA-256 unchanged (" + Phase4SceneHash.Substring(0, 12) + "...)");

            string report = Path.Combine(ProjectRoot,
                "Documentation/04_Audit/PHASE_4_FINAL_QUALITY_UPGRADE_REPORT.md");
            Check(File.Exists(report), "Phase 4 final report preserved");
            Check(File.Exists(report) &&
                  File.ReadAllText(report).Contains("PARTIALLY COMPLETE"),
                "Phase 4 final verdict remains PARTIALLY COMPLETE");

            string backup = Path.Combine(ProjectRoot,
                "_backups/phase5_pre_20261202_003641.tar.gz");
            Check(File.Exists(backup) && new FileInfo(backup).Length > 250L * 1024 * 1024,
                "Pre-Phase 5 backup exists (" +
                (File.Exists(backup) ? new FileInfo(backup).Length / (1024 * 1024) : 0) + " MB)");

            string phase5Scene = Path.Combine(ProjectRoot, "UnityProject", ScenePath);
            Check(File.Exists(phase5Scene), "Phase 5 scene exists as a separate file");
            Check(File.Exists(phase5Scene) &&
                  Sha256(phase5Scene) != Phase4SceneHash,
                "Phase 5 scene is a distinct file from Phase 4");
        }

        // ------------------------------------------------------------- registers

        private static void CheckRegisters()
        {
            Section("Registers and provenance");

            var vegetation = Load<VegetationRegister>(
                "Assets_Custom/Exports/PHASE5_VEGETATION_REGISTER.json");
            Check(vegetation != null && vegetation.assets != null &&
                  vegetation.assets.Length == 12,
                "Vegetation register lists 12 species");
            if (vegetation?.assets != null)
            {
                Check(vegetation.assets.Select(a => a.scientific_name).Distinct().Count() == 12,
                    "12 unique scientific names in the vegetation register");
                int missingSource = 0;
                int missingExport = 0;
                int badProvenance = 0;
                foreach (var asset in vegetation.assets)
                {
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.blend))) missingSource++;
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.fbx))) missingExport++;
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.lod1_fbx))) missingExport++;
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.lod2_fbx))) missingExport++;
                    if (string.IsNullOrEmpty(asset.provenance) ||
                        !asset.provenance.Contains("not a scan")) badProvenance++;
                }
                Check(missingSource == 0, "Every vegetation species has an editable .blend");
                Check(missingExport == 0, "Every vegetation species has LOD0/1/2 FBX exports");
                Check(badProvenance == 0,
                    "Every vegetation record states it is an original interpretation, not a scan");
                Check(vegetation.assets.All(a => a.triangles > a.lod1_triangles &&
                                                 a.lod1_triangles > a.lod2_triangles),
                    "Every vegetation LOD chain reduces triangles monotonically");
                Check(vegetation.assets.Select(a => a.triangles).Distinct().Count() == 12,
                    "All 12 vegetation species have distinct triangle budgets");
            }

            var wildlife = Load<WildlifeRegister>(
                "Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json");
            Check(wildlife != null && wildlife.assets != null && wildlife.assets.Length == 8,
                "Wildlife register lists 8 species");
            if (wildlife?.assets != null)
            {
                Check(wildlife.assets.Select(a => a.scientific_name).Distinct().Count() == 8,
                    "8 unique scientific names in the wildlife register");
                Check(wildlife.assets.All(a => a.rig == "Generic"),
                    "All wildlife rigs are Generic with authored bone chains");
                Check(wildlife.assets.All(a => a.bones >= 6 && a.bones <= 40),
                    "Wildlife bone counts are within the authored range");
                Check(wildlife.assets.All(a => a.animations != null && a.animations.Length >= 2),
                    "Every wildlife species has at least two actions");
                Check(wildlife.assets.Select(a => a.triangles).Distinct().Count() == 8,
                    "All 8 wildlife species have distinct triangle budgets");
                int missing = 0;
                foreach (var asset in wildlife.assets)
                {
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.blend))) missing++;
                    if (!File.Exists(Path.Combine(ProjectRoot, asset.fbx))) missing++;
                }
                Check(missing == 0, "Every wildlife species has .blend and FBX sources");
                Check(wildlife.assets.All(a => !string.IsNullOrEmpty(a.provenance) &&
                                               a.provenance.Contains("not a scan")),
                    "Every wildlife record states it is an original interpretation, not a scan");
            }

            var character = Load<CharacterRegister>(
                "Assets_Custom/Exports/P01_CHARACTER_REGISTER.json");
            Check(character != null && character.assets != null &&
                  character.assets.Length == 1, "Character register lists Rowan");
            if (character?.assets != null && character.assets.Length > 0)
            {
                var rowan = character.assets[0];
                Check(rowan.name == "CHR_Rowan_Phase5", "Character id is CHR_Rowan_Phase5");
                Check(Mathf.Abs(rowan.height_m - 1.72f) < 0.02f,
                    "Rowan is authored at human scale (" + rowan.height_m + " m)");
                Check(rowan.bones == 180, "Rowan register records 180 bones");
                Check(rowan.finger_bones == 30 && rowan.fingers_per_hand == 5,
                    "Rowan has 30 finger bones across five fingers per hand");
                Check(rowan.lod_count == 4 && rowan.lod_triangles != null &&
                      rowan.lod_triangles.Length == 4,
                    "Rowan register records four LODs");
                Check(rowan.materials != null && rowan.materials.Length == 4,
                    "Rowan register records four materials");
                Check(rowan.shape_key_count == 40 &&
                      rowan.shape_keys != null && rowan.shape_keys.Length == 40,
                    "Rowan register records 40 facial blend shapes");
                Check(rowan.hit_volumes == 6,
                    "Rowan register records six hit volumes");
                Check(rowan.actions != null && rowan.actions.Length == 9,
                    "Rowan register records the nine canonical actions");
                Check(File.Exists(Path.Combine(ProjectRoot, rowan.blend)) &&
                      File.Exists(Path.Combine(ProjectRoot, rowan.fbx)),
                    "Rowan .blend and FBX sources exist");
                Check(!string.IsNullOrEmpty(rowan.provenance) &&
                      rowan.provenance.Contains("No scanned likeness"),
                    "Rowan provenance rejects scanned likeness and story additions");
            }

            var textures = Load<TextureRegister>(
                "UnityProject/Assets/_Project/Art/Textures/Phase5/PHASE5_TEXTURE_REGISTER.json");
            Check(textures != null && textures.textures != null &&
                  textures.textures.Length == 27,
                "Texture register lists 27 creature/character maps");
            if (textures?.textures != null)
            {
                int missing = 0;
                int badHash = 0;
                foreach (var texture in textures.textures)
                {
                    string path = Path.Combine(ProjectRoot, texture.file);
                    if (!File.Exists(path))
                    {
                        missing++;
                        continue;
                    }
                    if (!string.IsNullOrEmpty(texture.sha256) &&
                        Sha256(path) != texture.sha256) badHash++;
                }
                Check(missing == 0, "Every registered Phase 5 texture exists");
                Check(badHash == 0, "Every registered Phase 5 texture hash matches");
            }

            var audio = Load<AudioRegister>(
                "UnityProject/Assets/_Project/Audio/Phase5/PHASE5_AUDIO_REGISTER.json");
            Check(audio != null && audio.clips != null && audio.clips.Length >= 16,
                "Audio register lists at least 16 original clips");
            if (audio?.clips != null)
            {
                int missing = 0;
                int badHash = 0;
                foreach (var clip in audio.clips)
                {
                    string path = Path.Combine(ProjectRoot, clip.file);
                    if (!File.Exists(path))
                    {
                        missing++;
                        continue;
                    }
                    if (!string.IsNullOrEmpty(clip.sha256) && Sha256(path) != clip.sha256)
                        badHash++;
                }
                Check(missing == 0, "Every registered Phase 5 audio clip exists");
                Check(badHash == 0, "Every registered Phase 5 audio clip hash matches");
                Check(audio.clips.Any(c => c.loop) && audio.clips.Any(c => !c.loop),
                    "Audio set includes both loops and one-shots");
            }

            var atlases = Load<AtlasRegister>(
                "UnityProject/Assets/_Project/Art/Textures/Phase5/Vegetation/" +
                "PHASE5_LEAF_ATLAS_REGISTER.json");
            Check(atlases != null && atlases.atlases != null &&
                  atlases.atlases.Length == 12, "Leaf atlas register lists 12 atlases");
            if (atlases?.atlases != null)
            {
                Check(atlases.atlases.All(a => a.width == 1024 && a.height == 1024),
                    "All leaf atlases are authored at 1024 x 1024");
                int missing = 0;
                int badHash = 0;
                foreach (var atlas in atlases.atlases)
                {
                    string path = Path.Combine(ProjectRoot, atlas.file);
                    if (!File.Exists(path))
                    {
                        missing++;
                        continue;
                    }
                    if (!string.IsNullOrEmpty(atlas.sha256) && Sha256(path) != atlas.sha256)
                        badHash++;
                }
                Check(missing == 0, "Every leaf atlas file exists");
                Check(badHash == 0, "Every leaf atlas hash matches");
            }
        }

        // ------------------------------------------------------------ vegetation

        private static void CheckVegetationLibrary()
        {
            Section("Vegetation library");

            var vegetation = Load<VegetationRegister>(
                "Assets_Custom/Exports/PHASE5_VEGETATION_REGISTER.json");
            if (vegetation?.assets == null)
            {
                Check(false, "Vegetation register unavailable");
                return;
            }

            int prefabCount = 0;
            int lodOk = 0;
            int colliderOk = 0;
            int metadataOk = 0;
            int materialOk = 0;
            int provenanceOk = 0;
            var lodTriangles = new List<int>();

            foreach (var asset in vegetation.assets)
            {
                string path = Phase5AssetPipeline.PrefabRoot + "/" + asset.name + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;
                prefabCount++;

                var group = prefab.GetComponent<LODGroup>();
                if (group != null && group.lodCount == 3)
                {
                    LOD[] lods = group.GetLODs();
                    bool descending = lods[0].screenRelativeTransitionHeight >
                                      lods[1].screenRelativeTransitionHeight &&
                                      lods[1].screenRelativeTransitionHeight >
                                      lods[2].screenRelativeTransitionHeight;
                    int t0 = LodTriangles(lods[0]);
                    int t1 = LodTriangles(lods[1]);
                    int t2 = LodTriangles(lods[2]);
                    if (descending && t0 > t1 && t1 > t2 && t0 > 0)
                    {
                        lodOk++;
                        lodTriangles.Add(t0);
                    }
                }

                bool needsCollider = IsTree(asset.name);
                bool hasCollider = prefab.GetComponent<Collider>() != null;
                if (needsCollider == hasCollider) colliderOk++;

                var species = prefab.GetComponent<VegetationSpecies>();
                if (species != null && !string.IsNullOrEmpty(species.SpeciesId) &&
                    !string.IsNullOrEmpty(species.ScientificName) &&
                    !string.IsNullOrEmpty(species.CommonName) &&
                    !string.IsNullOrEmpty(species.Origin) &&
                    !string.IsNullOrEmpty(species.Habitat) &&
                    !string.IsNullOrEmpty(species.Layer) &&
                    !string.IsNullOrEmpty(species.LeafAtlas) &&
                    species.MatureHeight > 0.1f)
                    metadataOk++;

                if (PrefabMaterialsValid(prefab)) materialOk++;
                var provenance = prefab.GetComponent<AssetProvenance>();
                if (provenance != null && provenance.HasRecord &&
                    !provenance.Record.isOfficialGamoraAsset)
                    provenanceOk++;
            }

            Check(prefabCount == 12, "12 Phase 5 vegetation prefabs built (" + prefabCount + ")");
            Check(lodOk == 12, "All vegetation prefabs have 3 monotonic LOD levels (" +
                               lodOk + "/12)");
            Check(lodTriangles.Distinct().Count() == 12,
                "Vegetation LOD0 meshes are distinct across all 12 species");
            Check(colliderOk == 12,
                "Tree species have trunk colliders and understory species do not (" +
                colliderOk + "/12)");
            Check(metadataOk == 12, "All vegetation prefabs carry botanical metadata (" +
                                    metadataOk + "/12)");
            Check(materialOk == 12, "All vegetation prefabs use non-null URP materials (" +
                                    materialOk + "/12)");
            Check(provenanceOk == 12, "All vegetation prefabs carry provenance records (" +
                                      provenanceOk + "/12)");

            Shader foliage = Shader.Find("LAST SIGNAL/Foliage");
            Check(foliage != null, "LAST SIGNAL/Foliage shader compiles and is available");
            if (foliage != null)
            {
                var properties = new HashSet<string>();
                for (int i = 0; i < foliage.GetPropertyCount(); i++)
                    properties.Add(foliage.GetPropertyName(i));
                Check(properties.Contains("_WindStrength") &&
                      properties.Contains("_WindSpeed") &&
                      properties.Contains("_Translucency"),
                    "Foliage shader exposes wind and translucency properties");
                string source = File.ReadAllText(Path.Combine(ProjectRoot,
                    "UnityProject/Assets/_Project/Art/Shaders/Foliage.shader"));
                Check(source.Contains("_LS_WindMultiplier") &&
                      source.Contains("_LS_Wetness") &&
                      source.Contains("_LS_PlayerPush") &&
                      source.Contains("_LS_Dread"),
                    "Foliage shader responds to global wind, wetness, dread and player push");
            }

            string[] leafFiles = Directory.GetFiles(Path.Combine(ProjectRoot,
                "UnityProject/Assets/_Project/Art/Textures/Phase5/Vegetation"),
                "TEX_Leaf_*_1K.png");
            Check(leafFiles.Length == 12, "12 leaf atlas textures present (" +
                                          leafFiles.Length + ")");
            int atlasImportOk = 0;
            foreach (string file in leafFiles)
            {
                string assetPath = file.Substring(
                    Path.Combine(ProjectRoot, "UnityProject").Length)
                    .TrimStart('/').Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null && importer.maxTextureSize == 1024) atlasImportOk++;
            }
            Check(atlasImportOk == 12, "All leaf atlases import at 1024 max size (" +
                                       atlasImportOk + "/12)");
        }

        // -------------------------------------------------------------- wildlife

        private static void CheckWildlifeLibrary()
        {
            Section("Wildlife library");

            var wildlife = Load<WildlifeRegister>(
                "Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json");
            if (wildlife?.assets == null)
            {
                Check(false, "Wildlife register unavailable");
                return;
            }

            int prefabCount = 0;
            int lodOk = 0;
            int animatorOk = 0;
            int clipOk = 0;
            int colliderOk = 0;
            int metadataOk = 0;
            int materialOk = 0;
            int provenanceOk = 0;
            int audioOk = 0;
            var activities = new HashSet<WildlifeActivity>();
            var scientific = new HashSet<string>();
            var triangles = new List<int>();

            foreach (var asset in wildlife.assets)
            {
                string path = Phase5AssetPipeline.PrefabRoot + "/" + asset.name + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;
                prefabCount++;

                var group = prefab.GetComponent<LODGroup>();
                if (group != null && group.lodCount == 3)
                {
                    LOD[] lods = group.GetLODs();
                    int t0 = LodTriangles(lods[0]);
                    int t1 = LodTriangles(lods[1]);
                    int t2 = LodTriangles(lods[2]);
                    if (lods[0].screenRelativeTransitionHeight >
                        lods[1].screenRelativeTransitionHeight &&
                        lods[1].screenRelativeTransitionHeight >
                        lods[2].screenRelativeTransitionHeight &&
                        t0 > t1 && t1 > t2)
                    {
                        lodOk++;
                        triangles.Add(t0);
                    }
                }

                Animator animator = prefab.GetComponentInChildren<Animator>(true);
                var controller = animator != null
                    ? animator.runtimeAnimatorController as AnimatorController
                    : null;
                if (animator != null && animator.avatar != null && controller != null)
                    animatorOk++;

                var agent = prefab.GetComponent<WildlifeAgent>();
                var profile = agent != null ? agent.Profile : null;
                if (profile != null)
                {
                    scientific.Add(profile.scientificName);
                    activities.Add(profile.activity);
                    string[] clips =
                    {
                        profile.idleClip, profile.walkClip, profile.runClip, profile.eatClip,
                        profile.fleeClip, profile.lookClip, profile.callClip, profile.specialClip,
                    };
                    bool allClips = controller != null && clips.Where(c =>
                            !string.IsNullOrEmpty(c))
                        .All(c => controller.layers[0].stateMachine.states
                            .Any(s => s.state.name == c));
                    if (allClips && !string.IsNullOrEmpty(profile.scientificName) &&
                        !string.IsNullOrEmpty(profile.commonNames) &&
                        !string.IsNullOrEmpty(profile.habitat) &&
                        !string.IsNullOrEmpty(profile.diet) &&
                        !string.IsNullOrEmpty(profile.conservationStatus) &&
                        !string.IsNullOrEmpty(profile.provenance) &&
                        profile.sightRange > 0f && profile.hearingRange > 0f &&
                        profile.fleeDistance > 0f && profile.walkSpeed > 0f &&
                        profile.fleeSpeed >= profile.walkSpeed &&
                        profile.groupMin >= 1 && profile.groupMax >= profile.groupMin &&
                        profile.callSfx != null && profile.fleeSfx != null)
                        metadataOk++;
                    if (allClips) clipOk++;
                }

                bool needsCollider = !asset.name.Contains("Butterfly");
                bool hasCollider = prefab.GetComponent<Collider>() != null;
                if (needsCollider == hasCollider) colliderOk++;

                if (PrefabMaterialsValid(prefab)) materialOk++;
                var provenance = prefab.GetComponent<AssetProvenance>();
                if (provenance != null && provenance.HasRecord &&
                    !provenance.Record.isOfficialGamoraAsset)
                    provenanceOk++;

                var source = prefab.GetComponent<AudioSource>();
                if (source != null && !source.playOnAwake &&
                    Mathf.Approximately(source.spatialBlend, 1f))
                    audioOk++;
            }

            Check(prefabCount == 8, "8 Phase 5 wildlife prefabs built (" + prefabCount + ")");
            Check(lodOk == 8, "All wildlife prefabs have 3 monotonic skinned LODs (" +
                              lodOk + "/8)");
            Check(triangles.Distinct().Count() == 8,
                "Wildlife LOD0 meshes are distinct across all 8 species");
            Check(animatorOk == 8, "All wildlife prefabs have Avatar and Animator (" +
                                   animatorOk + "/8)");
            Check(clipOk == 8, "Every profile clip exists in its animator controller (" +
                               clipOk + "/8)");
            Check(colliderOk == 8,
                "All ground wildlife have colliders and the butterfly does not (" +
                colliderOk + "/8)");
            Check(metadataOk == 8,
                "All wildlife profiles carry scientific, habitat, diet and audio data (" +
                metadataOk + "/8)");
            Check(materialOk == 8, "All wildlife prefabs use non-null URP materials (" +
                                   materialOk + "/8)");
            Check(provenanceOk == 8, "All wildlife prefabs carry provenance records (" +
                                     provenanceOk + "/8)");
            Check(audioOk == 8, "All wildlife prefabs have 3D one-shot audio sources (" +
                                audioOk + "/8)");
            Check(scientific.Count == 8, "Eight unique scientific names in prefab profiles");
            Check(activities.Contains(WildlifeActivity.Diurnal) &&
                  activities.Contains(WildlifeActivity.Crepuscular) &&
                  activities.Contains(WildlifeActivity.Nocturnal),
                "Wildlife set covers diurnal, crepuscular and nocturnal activity");
            Check(activities.Count == 3, "All three activity classes are represented");
        }

        // -------------------------------------------------------------- character

        private static void CheckCharacter()
        {
            Section("Rowan character");

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Phase5AssetPipeline.PrefabRoot + "/CHR_Rowan_Phase5.prefab");
            Check(prefab != null, "Rowan prefab exists");
            if (prefab == null) return;

            Animator animator = prefab.GetComponentInChildren<Animator>(true);
            var controller = animator != null
                ? animator.runtimeAnimatorController as AnimatorController
                : null;
            Check(animator != null && animator.avatar != null,
                "Rowan has an imported Humanoid avatar");
            Check(animator != null && animator.avatar != null &&
                  animator.avatar.isHuman && animator.avatar.isValid,
                "Rowan avatar is a valid Unity Humanoid");
            Check(controller != null, "Rowan has an animator controller");
            if (controller != null)
            {
                var states = controller.layers[0].stateMachine.states
                    .Select(s => s.state.name).ToHashSet();
                Check(CharacterRigController.RequiredClips.All(states.Contains),
                    "All nine canonical actions exist as animator states");
            }

            var rig = prefab.GetComponent<CharacterRigController>();
            Check(rig != null, "Rowan carries CharacterRigController");
            if (rig != null)
            {
                Check(rig.HasHandAnchors, "Left and right hand grip anchors exist");
                Check(rig.TwoHandAnchor != null, "Two-handed chest anchor exists");
                Check(rig.RightHandAnchorError() < 0.02f,
                    "Right grip sits on the palm (" +
                    rig.RightHandAnchorError().ToString("F4") + " m error)");
                Check(rig.LeftHandAnchorError() < 0.02f,
                    "Left grip sits on the palm (" +
                    rig.LeftHandAnchorError().ToString("F4") + " m error)");
            }

            Transform rootBone = rig != null
                ? (rig.FindBone("Root") ?? rig.FindBone("Hips"))
                : null;
            int bones = rootBone != null
                ? rootBone.GetComponentsInChildren<Transform>(true)
                    .Count(t => !t.name.StartsWith("GRIP_") &&
                        !t.name.StartsWith("HIT_"))
                : 0;
            Check(bones == 180, "Skeleton exposes 180 bones from Root (" + bones + ")");
            int fingers = 0;
            if (animator != null)
            {
                foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
                {
                    if (bone.name.StartsWith("Thumb") || bone.name.StartsWith("Index") ||
                        bone.name.StartsWith("Middle") || bone.name.StartsWith("Ring") ||
                        bone.name.StartsWith("Pinky"))
                        fingers++;
                }
            }
            Check(fingers == 30, "Skeleton exposes 30 finger bones (" + fingers + ")");

            int hitVolumes = prefab.GetComponentsInChildren<Collider>(true)
                .Count(c => c.gameObject.name.StartsWith("HIT_"));
            Check(hitVolumes == 6, "Rowan has six authored hit volumes (" + hitVolumes + ")");

            var group = prefab.GetComponent<LODGroup>();
            Check(group != null && group.lodCount == 4, "Rowan prefab has four LODs");
            if (group != null && group.lodCount == 4)
            {
                LOD[] lods = group.GetLODs();
                Check(LodTriangles(lods[0]) > LodTriangles(lods[1]) &&
                      LodTriangles(lods[1]) > LodTriangles(lods[2]) &&
                      LodTriangles(lods[2]) > LodTriangles(lods[3]),
                    "Rowan LOD triangle counts descend (" + LodTriangles(lods[0]) + "/" +
                    LodTriangles(lods[1]) + "/" + LodTriangles(lods[2]) + "/" +
                    LodTriangles(lods[3]) + ")");
                Check(LodTriangles(lods[0]) <= 60000 &&
                      LodTriangles(lods[0]) >= 50000,
                    "Rowan LOD0 is at the 60,000 triangle budget (" +
                    LodTriangles(lods[0]) + ")");
                Check(LodTriangles(lods[3]) <= 6200,
                    "Rowan LOD3 is at the 6,000 triangle budget (" +
                    LodTriangles(lods[3]) + ")");
            }

            var facial = prefab.GetComponent<FacialRigController>();
            Check(facial != null, "Rowan carries FacialRigController");
            if (facial != null)
            {
                Check(facial.ShapeCount == 40,
                    "Rowan exposes 40 facial blend shapes (" + facial.ShapeCount + ")");
                Check(FacialRigController.Visemes.All(facial.HasShape) &&
                      FacialRigController.Expressions.All(facial.HasShape),
                    "Every viseme and expression resolves to a blend shape");
            }
            Check(prefab.GetComponent<AudioLipSync>() != null,
                "Rowan has an audio lip-sync driver");

            Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
            Bounds bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds();
            foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            Check(bounds.size.y > 1.55f && bounds.size.y < 1.90f,
                "Rowan's rendered height is human scale (" + bounds.size.y.ToString("F2") + " m)");
            Check(renderers.Any(r => r is SkinnedMeshRenderer),
                "Rowan uses skinned meshes");
            Check(PrefabMaterialsValid(prefab), "Rowan's materials are non-null URP materials");
            Check(prefab.layer == (Phase5AssetPipeline.LayerPlayer != 0
                    ? Phase5AssetPipeline.LayerPlayer : 10),
                "Rowan is on the Player layer");
            var provenance = prefab.GetComponent<AssetProvenance>();
            Check(provenance != null && provenance.HasRecord &&
                  !provenance.Record.isOfficialGamoraAsset,
                "Rowan carries an original-asset provenance record");
        }

        // ------------------------------------------------------------------ scene

        private static void CheckScene()
        {
            Section("Phase 5 island scene");

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject[] roots = scene.GetRootGameObjects();

            var plants = UnityEngine.Object.FindObjectsByType<VegetationSpecies>();
            Check(plants.Length >= 1600, "Phase 5 vegetation population present (" +
                                         plants.Length + ")");
            var bySpecies = plants.GroupBy(p => p.SpeciesId)
                .ToDictionary(g => g.Key, g => g.Count());
            Check(bySpecies.Count == 12, "All 12 species are planted in the scene (" +
                                         bySpecies.Count + ")");

            var minimums = new Dictionary<string, int>
            {
                { "VEG_Hora_A", 40 }, { "VEG_Kapok_A", 20 }, { "VEG_Na_A", 90 },
                { "VEG_Jakfruit_A", 50 }, { "VEG_Coconut_A", 50 },
                { "VEG_FishtailPalm_A", 28 }, { "VEG_Mangrove_A", 38 },
                { "VEG_SeaHibiscus_A", 60 }, { "VEG_TreeFern_A", 110 },
                { "VEG_KingFern_A", 250 }, { "VEG_UnderstoryShrub_A", 700 },
                { "VEG_Liana_A", 120 },
            };
            int underMin = 0;
            foreach (var pair in minimums)
                if (!bySpecies.TryGetValue(pair.Key, out int count) || count < pair.Value)
                    underMin++;
            Check(underMin == 0, "Every species meets its population floor");

            Check(plants.All(p => p.GetComponent<LODGroup>() != null),
                "Every planted vegetation instance has an LODGroup");
            var treeIds = new[]
            {
                "VEG_Hora_A", "VEG_Kapok_A", "VEG_Na_A", "VEG_Jakfruit_A",
                "VEG_Coconut_A", "VEG_FishtailPalm_A", "VEG_Mangrove_A",
                "VEG_TreeFern_A", "VEG_SeaHibiscus_A",
            };
            int treeCount = plants.Count(p => treeIds.Contains(p.SpeciesId));
            int treeColliders = plants.Count(p => treeIds.Contains(p.SpeciesId) &&
                                                   p.GetComponent<Collider>() != null);
            Check(treeCount == treeColliders,
                "Every planted tree has a trunk collider (" + treeColliders + "/" +
                treeCount + ")");

            Check(!roots.Any(r => r.name.StartsWith("VEG_Palm_HD_A") ||
                                  r.name.StartsWith("VEG_JungleTree_HD_A") ||
                                  r.name.StartsWith("VEG_JungleTree_HD_B") ||
                                  r.name.StartsWith("VEG_Mangrove_HD_A") ||
                                  r.name.StartsWith("VEG_Bush_HD_A") ||
                                  r.name.StartsWith("VEG_Fern_PH_A") ||
                                  r.name.StartsWith("VEG_GrassClump_PH_A")),
                "Legacy Phase 4 trees, shrubs and ferns are removed");
            Check(roots.Any(r => r.name.StartsWith("VEG_GrassClump_HD_A")),
                "Phase 4 grass ground cover is retained");

            var agents = UnityEngine.Object.FindObjectsByType<WildlifeAgent>();
            Check(agents.Length >= 130, "Wildlife population present (" + agents.Length + ")");
            var agentSpecies = agents.GroupBy(a => a.Profile != null ? a.Profile.speciesId : "NULL")
                .ToDictionary(g => g.Key, g => g.Count());
            Check(agentSpecies.Count == 8 && !agentSpecies.ContainsKey("NULL"),
                "All 8 species are present with assigned profiles (" +
                agentSpecies.Count + ")");
            Check(agents.All(a => a.GetComponentInChildren<Animator>(true) != null &&
                                  a.GetComponentInChildren<Animator>(true)
                                      .runtimeAnimatorController != null),
                "Every wildlife instance has an animator controller");
            Check(agents.All(a => a.Audio != null), "Every wildlife instance has an AudioSource");
            int butterflies = agents.Count(a => a.Profile != null &&
                                                 a.Profile.speciesId.Contains("Butterfly"));
            int butterflyColliders = agents.Count(a => a.Profile != null &&
                                                        a.Profile.speciesId.Contains("Butterfly") &&
                                                        a.GetComponent<Collider>() != null);
            Check(butterflies >= 18 && butterflyColliders == 0,
                "Butterflies are collider-free (" + butterflies + " agents)");
            Check(agents.Length - butterflies == agents.Count(a =>
                    !a.Profile.speciesId.Contains("Butterfly") &&
                    a.GetComponent<Collider>() != null),
                "Every ground wildlife agent has a body collider");

            var manager = UnityEngine.Object.FindAnyObjectByType<WildlifeManager>();
            Check(manager != null, "WildlifeManager present");
            if (manager != null)
            {
                manager.RegisterSceneAgents();
                Check(manager.TotalAgents == agents.Length && manager.SpeciesCount == 8,
                    "WildlifeManager registers " + manager.TotalAgents + " agents / " +
                    manager.SpeciesCount + " species");
            }

            GameObject player = GameObject.Find("PLAYER_Island");
            Check(player != null, "Phase 4 player root retained");
            if (player != null)
            {
                var controller = player.GetComponent<CharacterController>();
                Check(controller != null && Mathf.Abs(controller.height - 1.72f) < 0.01f,
                    "Player capsule resized to Rowan's 1.72 m height");
                Check(player.transform.Find("Avatar") == null,
                    "Primitive Phase 4 avatar removed");
                var rig = player.GetComponentInChildren<CharacterRigController>(true);
                Check(rig != null && rig.HasHandAnchors,
                    "Rowan rig is integrated under the player root");
                Check(player.GetComponentsInChildren<CharacterRigController>(true).Length == 1,
                    "Exactly one Rowan rig is present");
                Check(player.GetComponent<ThirdPersonController>() != null &&
                      player.GetComponent<PlayerInteractionBridge>() != null,
                    "Phase 4 controller and interaction bridge retained");

                var cameraRig = UnityEngine.Object.FindAnyObjectByType<ThirdPersonCameraRig>();
                Check(cameraRig != null, "Third-person camera rig retained");
                if (cameraRig != null)
                {
                    var serialized = new SerializedObject(cameraRig);
                    var target = serialized.FindProperty("target");
                    Check(target != null && target.objectReferenceValue == player.transform,
                        "Camera target is the Phase 5 player");
                }
            }

            var clock = UnityEngine.Object.FindAnyObjectByType<IslandTimeOfDay>();
            Check(clock != null, "IslandTimeOfDay present");
            if (clock != null)
            {
                Check(clock.Sun != null && clock.Moon != null && clock.SkyMaterial != null,
                    "Clock has sun, moon and sky references");
                var serializedClock = new SerializedObject(clock);
                var startHour = serializedClock.FindProperty("startHour");
                Check(startHour != null && Mathf.Abs(startHour.floatValue - 9.4f) < 0.01f,
                    "Clock authors the 09:24 start hour (" +
                    (startHour != null ? startHour.floatValue.ToString("F2") : "null") + ")");
            }

            var weather = UnityEngine.Object.FindAnyObjectByType<IslandWeather>();
            Check(weather != null, "IslandWeather present");
            if (weather != null)
            {
                Check(weather.RainSystem != null, "Weather owns a rain particle system");
                Check(weather.Player == player?.transform, "Weather follows the player");
            }

            var ambience = UnityEngine.Object.FindAnyObjectByType<AmbienceDirector>();
            Check(ambience != null, "AmbienceDirector present");
            if (ambience != null)
            {
                Check(ambience.DayClip != null && ambience.NightClip != null &&
                      ambience.CoastClip != null && ambience.StreamClip != null &&
                      ambience.DreadClip != null,
                    "Ambience has day, night, coast, stream and dread clips");
            }

            var zones = UnityEngine.Object.FindObjectsByType<HorrorAtmosphereZone>();
            Check(zones.Length == 5, "Five horror zones authored (" + zones.Length + ")");
            string[] canon =
            {
                "The Hollows", "Meridian Annex", "Lumen Station", "Cormorant Tower",
                "The Throat",
            };
            Check(canon.All(c => zones.Any(z => z.CanonLocation == c)),
                "All five canon landmark names are represented");
            Check(zones.All(z => z.Radius > 1f && z.Dread > 0f && z.LocalVolume != null &&
                                 !z.LocalVolume.isGlobal && z.LocalVolume.sharedProfile != null &&
                                 z.LocalVolume.GetComponent<Collider>() != null),
                "Every horror zone has a radius, dread weight, local Volume and trigger collider");
            int profiled = 0;
            foreach (var zone in zones)
            {
                var profile = zone.LocalVolume.sharedProfile;
                if (profile.TryGet<Vignette>(out _) &&
                    profile.TryGet<ColorAdjustments>(out _) &&
                    profile.TryGet<FilmGrain>(out _) &&
                    profile.TryGet<ChromaticAberration>(out _))
                    profiled++;
            }
            Check(profiled == 5,
                "Every horror profile grades vignette, colour, grain and aberration (" +
                profiled + "/5)");

            Check(roots.Any(r => r.name == "COM_RelayMast"), "Relay mast retained");
            Check(roots.Any(r => r.name == "HUD_Island"), "Phase 4 HUD retained");
            Check(roots.Any(r => r.name == "POST_GlobalVolume"), "Phase 4 global volume retained");
            Check(roots.Any(r => r.name == "TERRAIN_Island"), "Terrain retained");
            Check(roots.Any(r => r.name == "WATER_Ocean") &&
                  roots.Any(r => r.name == "WATER_Stream"), "Ocean and stream retained");
            Check(roots.Count(r => r.name.StartsWith("CRATE_Carry_")) >= 3,
                "Carry crates retained");

            int missingScripts = 0;
            int missingMaterials = 0;
            int missingMeshes = 0;
            foreach (GameObject root in roots)
            foreach (Component component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null)
                {
                    missingScripts++;
                    continue;
                }
                if (!(component is Renderer renderer)) continue;
                foreach (Material material in renderer.sharedMaterials)
                    if (material == null) missingMaterials++;
                if (component is MeshRenderer mesh &&
                    mesh.TryGetComponent(out MeshFilter filter) && filter.sharedMesh == null)
                    missingMeshes++;
            }
            Check(missingScripts == 0, "No missing scripts in the Phase 5 scene");
            Check(missingMaterials == 0, "No missing materials in the Phase 5 scene");
            Check(missingMeshes == 0, "No missing meshes in the Phase 5 scene");

            int badShaders = 0;
            foreach (GameObject root in roots)
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == null || material.shader == null) continue;
                if (!material.shader.name.StartsWith("Universal Render Pipeline") &&
                    !material.shader.name.StartsWith("LAST SIGNAL/"))
                    badShaders++;
            }
            Check(badShaders == 0, "Every scene material uses a URP or LAST SIGNAL shader (" +
                                   badShaders + " exceptions)");
        }

        // -------------------------------------------------------------- behaviour

        private static void CheckBehaviour()
        {
            Section("Behavioural checks");

            var clock = UnityEngine.Object.FindAnyObjectByType<IslandTimeOfDay>();
            var weather = UnityEngine.Object.FindAnyObjectByType<IslandWeather>();
            var zones = UnityEngine.Object.FindObjectsByType<HorrorAtmosphereZone>();

            if (clock != null)
            {
                clock.SetHour(12f);
                Check(clock.DayFactor > 0.9f && clock.NightFactor < 0.1f,
                    "Noon evaluates as full day (" + clock.DayFactor.ToString("F2") + ")");
                Check(clock.Sun != null && clock.Sun.intensity > 1.5f,
                    "Noon sun intensity is daylight strength (" +
                    (clock.Sun != null ? clock.Sun.intensity.ToString("F2") : "null") + ")");
                Check(RenderSettings.ambientIntensity > 1.0f,
                    "Noon ambient intensity is bright (" +
                    RenderSettings.ambientIntensity.ToString("F2") + ")");

                clock.SetHour(0f);
                Check(clock.NightFactor > 0.99f, "Midnight evaluates as full night");
                Check(clock.Sun != null && clock.Sun.intensity < 0.05f,
                    "Sun is effectively off at midnight");
                Check(clock.Moon != null && clock.Moon.intensity >= 0.19f,
                    "Moon provides a readable key light at midnight");
                Check(RenderSettings.ambientIntensity >= 0.239f,
                    "Night ambient floor prevents a black screen (" +
                    RenderSettings.ambientIntensity.ToString("F3") + ")");
                Check(RenderSettings.fog && RenderSettings.fogDensity >= 0.0009f,
                    "Night fog is dense but finite (" +
                    RenderSettings.fogDensity.ToString("F5") + ")");

                clock.SetHour(9.4f);
                Check(Mathf.Abs(clock.Hour - 9.4f) < 0.01f, "Clock restores to 09:24");
            }
            else
            {
                Check(false, "Clock unavailable for behavioural checks");
            }

            if (weather != null)
            {
                weather.SetWeather(1.4f, 0.8f, true);
                Check(weather.IsStorming && Mathf.Abs(weather.Wetness - 0.8f) < 0.01f,
                    "Storm state drives wetness to 0.8");
                Check(Mathf.Abs(Shader.GetGlobalFloat("_LS_WindMultiplier") - 1.4f) < 0.01f,
                    "Storm wind reaches the foliage shader");
                Check(Mathf.Abs(Shader.GetGlobalFloat("_LS_Wetness") - 0.8f) < 0.01f,
                    "Wetness reaches the foliage shader");
                Check(Mathf.Abs(Shader.GetGlobalFloat("_LS_Storm") - 1f) < 0.01f,
                    "Storm flag reaches the foliage shader");
                weather.SetWeather(0.55f, 0.1f, false);
                Check(!weather.IsStorming && Mathf.Abs(weather.Wetness - 0.1f) < 0.01f,
                    "Clear weather restores the base wind and dry leaves");
            }
            else
            {
                Check(false, "Weather unavailable for behavioural checks");
            }

            if (zones.Length > 0)
            {
                foreach (var zone in zones) zone.Register();
                foreach (var zone in zones) zone.Evaluate(Vector3.zero, 1f);
                var target = zones.FirstOrDefault(z => z.CanonLocation == "The Throat") ??
                             zones[0];
                target.Evaluate(target.transform.position, 5f);
                Check(target.Weight >= target.Dread * 0.3f,
                    "Standing inside a zone raises its dread weight (" +
                    target.Weight.ToString("F2") + ")");
                Check(target.LocalVolume != null &&
                      Mathf.Abs(target.LocalVolume.weight - target.Weight) < 0.001f,
                    "Local post-process volume follows the dread weight");
                Check(Mathf.Abs(HorrorAtmosphereZone.CurrentGlobalDread - target.Weight) <
                      0.001f,
                    "Global dread equals the strongest active zone");

                foreach (var zone in zones) zone.Evaluate(Vector3.zero, 10f);
                Check(target.Weight <= 0.001f &&
                      HorrorAtmosphereZone.CurrentGlobalDread <= 0.001f,
                    "Leaving the zone fades dread back to zero");
                Check(target.LocalVolume != null && target.LocalVolume.weight <= 0.001f,
                    "Local volume weight clears when the player leaves");
            }
            else
            {
                Check(false, "Horror zones unavailable for behavioural checks");
            }
        }

        // ----------------------------------------------------------------- helpers

        private static T Load<T>(string relative) where T : class
        {
            string path = Path.Combine(ProjectRoot, relative);
            if (!File.Exists(path))
            {
                Check(false, "Missing register " + relative);
                return null;
            }
            try
            {
                return JsonUtility.FromJson<T>(File.ReadAllText(path));
            }
            catch (Exception exception)
            {
                Check(false, "Could not parse " + relative + ": " + exception.Message);
                return null;
            }
        }

        private static bool IsTree(string name)
        {
            return name.Contains("Hora") || name.Contains("Na_") ||
                   name.Contains("Jakfruit") || name.Contains("Coconut") ||
                   name.Contains("FishtailPalm") || name.Contains("Kapok") ||
                   name.Contains("Mangrove") || name.Contains("TreeFern") ||
                   name.Contains("SeaHibiscus");
        }

        private static int LodTriangles(LOD lod)
        {
            int total = 0;
            foreach (Renderer renderer in lod.renderers)
            {
                if (renderer is SkinnedMeshRenderer skinned && skinned.sharedMesh != null)
                    total += skinned.sharedMesh.triangles.Length / 3;
                else if (renderer != null &&
                         renderer.TryGetComponent(out MeshFilter filter) &&
                         filter.sharedMesh != null)
                    total += filter.sharedMesh.triangles.Length / 3;
            }
            return total;
        }

        private static bool PrefabMaterialsValid(GameObject prefab)
        {
            foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null || material.shader == null) return false;
                    if (!material.shader.name.StartsWith("Universal Render Pipeline") &&
                        !material.shader.name.StartsWith("LAST SIGNAL/")) return false;
                }
            }
            return true;
        }

        private static string Sha256(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var hash = SHA256.Create())
                return string.Concat(hash.ComputeHash(stream)
                    .Select(b => b.ToString("x2")));
        }

        private static void Check(bool condition, string message)
        {
            if (condition) passes++;
            else failures++;
            Results.AppendLine((condition ? "PASS  " : "FAIL  ") + message);
            if (!condition) Debug.LogWarning("[PHASE5] FAIL " + message);
        }

        private static void Section(string title)
        {
            Results.AppendLine();
            Results.AppendLine("== " + title + " ==");
        }
    }
}

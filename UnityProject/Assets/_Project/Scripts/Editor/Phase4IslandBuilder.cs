using System;
using System.Collections.Generic;
using System.IO;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Random = System.Random;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Builds the Phase 4 playable island scene from the imported custom asset
    /// library: terrain, coast, stream, bridge, camp, relay plateau, vegetation,
    /// ocean, sky, post-processing, and a third-person player rig wired to the
    /// Phase 3 interaction sensor.
    /// </summary>
    public static class Phase4IslandBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase4.unity";
        public const string SkyPath = "Assets/_Project/Art/Custom/Materials/Phase4_Sky.mat";
        public const string OceanPath = "Assets/_Project/Art/Custom/Materials/Phase4_Ocean.mat";
        public const string StreamPath = "Assets/_Project/Art/Custom/Materials/Phase4_Stream.mat";
        public static readonly string StreamDepthPath =
            Phase4AssetPipeline.TextureRoot + "/TEX_Water_StreamDepth_512.png";

        /// <summary>Rail top above the walking deck on STR_Bridge_Kakoyto_A.</summary>
        public const float BridgeRailHeight = 0.89f;
        public const string TerrainMaterialPath =
            "Assets/_Project/Art/Custom/Materials/Phase4_Terrain.mat";
        public const string VolumePath =
            "Assets/_Project/Art/Custom/IslandVolumeProfile.asset";
        public const string EvidenceRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/Phase4";

        private const string OfficialRoot = "Assets/_Project/Prefabs/Official/";
        private const string CustomRoot = Phase4AssetPipeline.PrefabRoot + "/";

        private static readonly List<Vector3> Occupied = new List<Vector3>();

        [MenuItem("LAST SIGNAL/Phase 4 - Build Island Scene")]
        public static void BuildFromScratch()
        {
            Phase4AssetPipeline.Run();
            BuildScene();
        }

        [MenuItem("LAST SIGNAL/Phase 4 - Rebuild Scene Only")]
        public static void BuildScene()
        {
            Phase4AssetPipeline.EnsureFolders();
            Phase4AssetPipeline.EnsureLayers();
            Phase4AssetPipeline.Run();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Occupied.Clear();

            ConfigureLighting();
            Terrain terrain = BuildTerrain();
            BuildOcean();
            BuildStream();
            BuildBackground();
            BuildStructures();
            BuildInteractionDemo();
            BuildVegetation(terrain);
            BuildPlayerRig();
            BuildQualityController();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[PHASE4] Island scene written to " + ScenePath);
        }

        // ------------------------------------------------------------- lighting

        private static void ConfigureLighting()
        {
            var sunObject = new GameObject("SUN_Directional");
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.84f, 0.66f);
            sun.intensity = 2.05f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.74f;
            sun.shadowBias = 0.035f;
            sun.shadowNormalBias = 0.42f;
            sun.shadowNearPlane = 0.25f;
            sunObject.transform.rotation = Quaternion.Euler(26f, -48f, 0f);

            var fillObject = new GameObject("SUN_Fill");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.44f, 0.58f, 0.78f);
            fill.intensity = 0.27f;
            fill.shadows = LightShadows.None;
            fillObject.transform.rotation = Quaternion.Euler(18f, 152f, 0f);

            Shader skyShader = Shader.Find("LAST SIGNAL/Sky Gradient");
            if (skyShader == null)
            {
                Debug.LogWarning("[PHASE4] Sky gradient shader missing; using default skybox.");
            }
            else
            {
                var sky = AssetDatabase.LoadAssetAtPath<Material>(SkyPath);
                if (sky == null)
                {
                    sky = new Material(skyShader) { name = "Phase4_Sky" };
                    AssetDatabase.CreateAsset(sky, SkyPath);
                }
                sky.shader = skyShader;
                sky.SetColor("_TopColor", new Color(0.022f, 0.080f, 0.205f));
                sky.SetColor("_MidColor", new Color(0.15f, 0.31f, 0.52f));
                sky.SetColor("_HorizonColor", new Color(0.72f, 0.64f, 0.54f));
                sky.SetColor("_HazeColor", new Color(1.00f, 0.78f, 0.54f));
                sky.SetColor("_GroundColor", new Color(0.050f, 0.115f, 0.160f));
                sky.SetColor("_SunColor", new Color(1f, 0.78f, 0.50f));
                sky.SetVector("_SunDirection", -sunObject.transform.forward);
                sky.SetFloat("_SunSize", 0.012f);
                sky.SetFloat("_SunGlow", 2.1f);
                sky.SetFloat("_HorizonExponent", 1.7f);
                sky.SetFloat("_Exposure", 1.02f);
                sky.SetColor("_CloudColor", new Color(1.00f, 0.94f, 0.86f));
                sky.SetColor("_CloudShadowColor", new Color(0.50f, 0.53f, 0.58f));
                sky.SetFloat("_CloudCoverage", 0.44f);
                sky.SetFloat("_CloudScale", 2.2f);
                sky.SetFloat("_CloudOpacity", 0.60f);
                sky.SetFloat("_CloudSpeed", 0.008f);
                EditorUtility.SetDirty(sky);
                RenderSettings.skybox = sky;
                BuildSkyDome(sky);
            }

            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.34f, 0.46f);
            RenderSettings.ambientEquatorColor = new Color(0.30f, 0.30f, 0.22f);
            RenderSettings.ambientGroundColor = new Color(0.10f, 0.09f, 0.07f);
            RenderSettings.ambientIntensity = 1.30f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.70f, 0.65f, 0.56f);
            RenderSettings.fogDensity = 0.00062f;
            RenderSettings.reflectionIntensity = 0.85f;

            ConfigurePipelineShadows();
            BuildPostProcessing();
        }

        private static void BuildSkyDome(Material sky)
        {
            // A real sky dome is more reliable than relying on custom skybox
            // pass support across URP players. It also gives the water a bright
            // horizon to reflect. Unity's primitive sphere has a 0.5 m radius,
            // so the scale is doubled: radius 13000 m, inside the 20000 m far
            // plane and beyond the 8000 m ocean and the 8000 m ridge strip.
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "SKY_Dome";
            var collider = dome.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
            dome.transform.position = Vector3.zero;
            dome.transform.localScale = Vector3.one * 26000f;
            var renderer = dome.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = sky;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        private static void ConfigurePipelineShadows()
        {
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null) return;
            var serialized = new SerializedObject(pipeline);
            SetIfPresent(serialized, "m_ShadowDistance", 150f);
            SetIfPresentInt(serialized, "m_ShadowCascadeCount", 4);
            SetIfPresentInt(serialized, "m_MainLightShadowmapResolution", 4096);
            SetIfPresentBool(serialized, "m_SoftShadowsSupported", true);
            SetIfPresentBool(serialized, "m_RequireDepthTexture", true);
            SetIfPresentBool(serialized, "m_RequireOpaqueTexture", true);
            SetIfPresentInt(serialized, "m_OpaqueDownsampling", 0);
            SetIfPresentInt(serialized, "m_MSAA", 4);
            SetIfPresent(serialized, "m_RenderScale", 1f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }

        private static void SetIfPresent(SerializedObject serialized, string name, float value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.floatValue = value;
        }

        private static void SetIfPresentInt(SerializedObject serialized, string name, int value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.intValue = value;
        }

        private static void SetIfPresentBool(SerializedObject serialized, string name, bool value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.boolValue = value;
        }

        private static void BuildPostProcessing()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);
            if (profile != null && profile.components.Count == 0)
            {
                AssetDatabase.DeleteAsset(VolumePath);
                profile = null;
            }
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumePath);
            }

            AddVolumeComponent<Bloom>(profile, bloom =>
            {
                bloom.threshold.Override(1.05f);
                bloom.intensity.Override(0.28f);
                bloom.scatter.Override(0.62f);
                bloom.highQualityFiltering.Override(false);
            });
            AddVolumeComponent<Tonemapping>(profile,
                tonemapping => tonemapping.mode.Override(TonemappingMode.ACES));
            AddVolumeComponent<ColorAdjustments>(profile, adjustments =>
            {
                adjustments.contrast.Override(13f);
                adjustments.saturation.Override(10f);
                adjustments.postExposure.Override(0.06f);
            });
            AddVolumeComponent<Vignette>(profile, vignette =>
            {
                vignette.intensity.Override(0.30f);
                vignette.smoothness.Override(0.45f);
            });
            AddVolumeComponent<FilmGrain>(profile, grain =>
            {
                grain.type.Override(FilmGrainLookup.Thin1);
                grain.intensity.Override(0.16f);
                grain.response.Override(0.78f);
            });
            AddVolumeComponent<WhiteBalance>(profile, balance =>
            {
                balance.temperature.Override(8f);
                balance.tint.Override(-3f);
            });
            AddVolumeComponent<ChromaticAberration>(profile, aberration =>
            {
                aberration.intensity.Override(0.08f);
            });
            AddVolumeComponent<ShadowsMidtonesHighlights>(profile, tones =>
            {
                tones.shadows.Override(new Vector4(0.96f, 0.98f, 1.02f, 0f));
                tones.highlights.Override(new Vector4(1.03f, 1.01f, 0.97f, 0f));
            });

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var volumeObject = new GameObject("POST_GlobalVolume");
            var volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = profile;
        }

        /// <summary>
        /// Adds a volume override and, crucially, registers it as a sub-asset.
        /// VolumeProfile.Add alone leaves the component un-serialised, which made
        /// the profile load empty on the next editor session.
        /// </summary>
        private static void AddVolumeComponent<T>(VolumeProfile profile,
            Action<T> configure) where T : VolumeComponent
        {
            if (!profile.TryGet(out T component))
            {
                component = profile.Add<T>(true);
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            component.hideFlags = HideFlags.None;
            configure(component);
            EditorUtility.SetDirty(component);
        }

        // -------------------------------------------------------------- terrain

        private static Terrain BuildTerrain()
        {
            var data = new TerrainData
            {
                heightmapResolution = IslandLayout.HeightmapResolution,
                size = new Vector3(IslandLayout.Size, IslandLayout.TerrainHeight, IslandLayout.Size),
                baseMapResolution = 2048,
                alphamapResolution = 1024,
            };

            int resolution = data.heightmapResolution;
            var heights = new float[resolution, resolution];
            for (int iz = 0; iz < resolution; iz++)
            {
                float z = -IslandLayout.HalfSize + iz / (float)(resolution - 1) * IslandLayout.Size;
                for (int ix = 0; ix < resolution; ix++)
                {
                    float x = -IslandLayout.HalfSize + ix / (float)(resolution - 1) * IslandLayout.Size;
                    heights[iz, ix] = IslandLayout.NormalisedHeight(IslandLayout.Height(x, z));
                }
            }
            data.SetHeights(0, 0, heights);

            data.terrainLayers = new[]
            {
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_WetSand.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Sand.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Grass.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_ForestFloor.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Mud.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Rock.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Cliff.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(
                    Phase4AssetPipeline.TerrainLayerRoot + "/TL_Moss.terrainlayer"),
            };

            PaintSplatmap(data);

            var terrainObject = Terrain.CreateTerrainGameObject(data);
            terrainObject.name = "TERRAIN_Island";
            terrainObject.transform.position = new Vector3(-IslandLayout.HalfSize,
                IslandLayout.TerrainBase, -IslandLayout.HalfSize);
            terrainObject.layer = Phase4AssetPipeline.LayerGround;

            var terrain = terrainObject.GetComponent<Terrain>();
            terrain.drawInstanced = true;
            terrain.heightmapPixelError = 1.4f;
            terrain.basemapDistance = 520f;
            terrain.shadowCastingMode = ShadowCastingMode.On;

            // URP needs an explicit terrain material; without one the terrain
            // does not render in batch mode. Smoothness must stay near zero,
            // otherwise the terrain mirrors the blue sky as a pale sheen.
            Shader terrainShader = Shader.Find("Universal Render Pipeline/Terrain/Lit");
            if (terrainShader != null)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(TerrainMaterialPath);
                if (material == null)
                {
                    material = new Material(terrainShader) { name = "Phase4_Terrain" };
                    AssetDatabase.CreateAsset(material, TerrainMaterialPath);
                }
                material.shader = terrainShader;
                // URP Terrain/Lit exposes per-layer gloss through _Smoothness0..3
                // and ignores the single _Smoothness float. Left at the shader
                // default of 0.5 the ground mirrors the bright sky horizon as a
                // pale blue-grey wash across the whole island.
                material.SetFloat("_NumLayersCount", 8f);
                for (int i = 0; i < 8; i++)
                {
                    material.SetFloat("_Smoothness" + i, i == 0 ? 0.16f : 0.04f);
                    material.SetFloat("_Metallic" + i, 0f);
                }
                material.SetFloat("_EnableHeightBlend", 0f);
                material.SetFloat("_EnableInstancedPerPixelNormal", 1f);
                material.EnableKeyword("_TERRAIN_BLEND_DENSITY");
                material.enableInstancing = true;
                EditorUtility.SetDirty(material);
                terrain.materialTemplate = material;
            }
            else
            {
                terrain.materialTemplate = null;
            }

            return terrain;
        }

        private static void PaintSplatmap(TerrainData data)
        {
            // Splat decisions use a low-pass version of the height field. The raw
            // field carries half-metre noise; painting straight from it produces
            // contour bands of sand and rock across the grass.
            int resolution = data.alphamapResolution;
            const int layers = 8;
            var map = new float[resolution, resolution, layers];
            var weights = new float[layers];
            for (int iz = 0; iz < resolution; iz++)
            {
                float z = -IslandLayout.HalfSize + (iz + 0.5f) / resolution * IslandLayout.Size;
                for (int ix = 0; ix < resolution; ix++)
                {
                    float x = -IslandLayout.HalfSize + (ix + 0.5f) / resolution * IslandLayout.Size;

                    float height = BlurredHeight(x, z);
                    float slope = BlurredSlope(x, z);
                    float trail = IslandLayout.TrailWeight(x, z);

                    float patch = Mathf.PerlinNoise(x * 0.075f + 11.3f, z * 0.075f + 4.7f);
                    float macro = Mathf.PerlinNoise(x * 0.026f + 3.1f, z * 0.026f + 8.4f);
                    float forestNoise = Mathf.PerlinNoise(x * 0.045f + 21.7f, z * 0.045f + 15.2f);
                    float forest = Mathf.Clamp01(
                        IslandLayout.Gaussian(x + 78f, z - 6f, 48f) * 0.9f +
                        forestNoise * 0.45f * IslandLayout.Smooth(2.5f, 7f, height));

                    // Wet sand sits on the waterline; dry sand on the open
                    // beach; grass starts above the storm ridge.
                    float beachNoise = (Mathf.PerlinNoise(
                        x * 0.065f + 9.7f, z * 0.065f + 2.3f) - 0.5f) * 0.65f;
                    float beachHeight = height + beachNoise;
                    float wet = 1f - IslandLayout.Smooth(0.00f, 0.22f, beachHeight);
                    float sand = (1f - IslandLayout.Smooth(0.20f, 1.45f, beachHeight)) *
                                 IslandLayout.Smooth(-0.60f, 0.04f, beachHeight);
                    float grass = IslandLayout.Smooth(1.15f, 2.80f, beachHeight) *
                                  (1f - IslandLayout.Smooth(32f, 44f, slope));
                    float rock = Mathf.Max(IslandLayout.Smooth(30f, 43f, slope),
                        IslandLayout.Smooth(16f, 26f, height) * 0.72f);
                    rock = Mathf.Max(rock,
                        IslandLayout.Smooth(0.72f, 0.9f, patch) *
                        IslandLayout.Smooth(8f, 14f, height) * 0.42f);
                    float cliff = IslandLayout.Smooth(43f, 58f, slope) *
                                  IslandLayout.Smooth(0.42f, 0.62f, macro);
                    float mud = Mathf.Max(trail * 0.92f,
                        IslandLayout.Smooth(0.72f, 0.9f, patch) *
                        (1f - IslandLayout.Smooth(0.2f, 1.0f, height)) * 0.35f);
                    float moss = IslandLayout.Smooth(9f, 17f, height) *
                                 (1f - IslandLayout.Smooth(34f, 48f, slope)) *
                                 IslandLayout.Smooth(0.38f, 0.72f, macro) * 0.85f;
                    float forestFloor = forest * (1f - rock) *
                                        IslandLayout.Smooth(2.2f, 4.5f, height) *
                                        (1f - cliff);
                    // Broad meadow patches break the uniform olive carpet:
                    // some areas read as longer grass, some as forest litter
                    // or moss. This is splat-level variation, not a new layer.
                    float meadow = IslandLayout.Smooth(0.34f, 0.72f, macro) *
                                   IslandLayout.Smooth(1.5f, 3.2f, height) *
                                   (1f - trail);

                    weights[0] = Mathf.Clamp01(wet);
                    weights[1] = 0f;
                    weights[2] = 0f;
                    weights[3] = 0f;
                    weights[4] = 0f;
                    weights[5] = 0f;
                    weights[6] = 0f;
                    weights[7] = 0f;
                    weights[1] = Mathf.Clamp01(sand) * (1f - wet * 0.65f);
                    weights[2] = Mathf.Clamp01(grass) * (1f - forestFloor * 0.30f) * (1f - trail);
                    weights[3] = Mathf.Max(
                        Mathf.Clamp01(forestFloor) * 0.70f,
                        Mathf.Clamp01(meadow) * 0.26f) * (1f - trail);
                    weights[4] = Mathf.Clamp01(mud) * 0.60f * (1f - rock * 0.7f);
                    weights[5] = Mathf.Clamp01(rock);
                    weights[6] = Mathf.Clamp01(cliff);
                    weights[7] = Mathf.Max(
                        Mathf.Clamp01(moss),
                        Mathf.Clamp01(meadow) * 0.16f) * (1f - rock * 0.5f);

                    float total = 0f;
                    for (int l = 0; l < layers; l++) total += weights[l];
                    if (total < 0.0001f)
                    {
                        weights[2] = 1f;
                        total = 1f;
                    }
                    for (int l = 0; l < layers; l++)
                        map[ix, iz, l] = weights[l] / total;
                }
            }
            data.SetAlphamaps(0, 0, map);
        }

        private static float BlurredHeight(float x, float z)
        {
            const float r = 5f;
            return (IslandLayout.Height(x, z) * 2f +
                    IslandLayout.Height(x + r, z) +
                    IslandLayout.Height(x - r, z) +
                    IslandLayout.Height(x, z + r) +
                    IslandLayout.Height(x, z - r)) / 6f;
        }

        private static float BlurredSlope(float x, float z)
        {
            const float d = 8f;
            float dx = (BlurredHeight(x + d, z) - BlurredHeight(x - d, z)) / (2f * d);
            float dz = (BlurredHeight(x, z + d) - BlurredHeight(x, z - d)) / (2f * d);
            return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)) * Mathf.Rad2Deg;
        }

        // ---------------------------------------------------------------- ocean

        private const string WaterDepthPath =
            "Assets/_Project/Art/Textures/Custom/TEX_Water_Depth_512.png";

        private static void BuildWaterDepthMap()
        {
            const int resolution = 512;
            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32,
                false, true);
            float half = IslandLayout.Size * 0.5f;
            for (int y = 0; y < resolution; y++)
            {
                float z = -half + (y + 0.5f) / resolution * IslandLayout.Size;
                for (int x = 0; x < resolution; x++)
                {
                    float wx = -half + (x + 0.5f) / resolution * IslandLayout.Size;
                    bool border = x == 0 || y == 0 || x == resolution - 1 ||
                                  y == resolution - 1;
                    float depth = border ? 8f : Mathf.Clamp(
                        -IslandLayout.Height(wx, z), 0f, 8f);
                    texture.SetPixel(x, y, new Color(depth / 8f, 0f, 0f, 1f));
                }
            }
            texture.Apply();
            File.WriteAllBytes(WaterDepthPath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(WaterDepthPath,
                ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(WaterDepthPath) as TextureImporter;
            if (importer != null)
            {
                importer.sRGBTexture = false;
                importer.mipmapEnabled = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = resolution;
                importer.SaveAndReimport();
            }
            Debug.Log("[PHASE4] Water depth map baked to " + WaterDepthPath);
        }

        /// <summary>
        /// A narrow water ribbon in the east-west stream trench. The ocean
        /// shader is reused with a shallow, low-foam material; the baked ocean
        /// depth map is left unset so the stream does not inherit the 6 m
        /// seabed gradient. The bridge crosses this ribbon at z = -46.
        /// </summary>
        private static void BuildStream()
        {
            var ocean = AssetDatabase.LoadAssetAtPath<Material>(OceanPath);
            if (ocean == null)
            {
                Debug.LogWarning("[PHASE4] Ocean material missing; stream skipped.");
                return;
            }
            var material = AssetDatabase.LoadAssetAtPath<Material>(StreamPath);
            if (material == null)
            {
                material = new Material(ocean) { name = "Phase4_Stream" };
                AssetDatabase.CreateAsset(material, StreamPath);
            }
            material.shader = ocean.shader;
            material.CopyPropertiesFromMaterial(ocean);
            material.name = "Phase4_Stream";
            material.SetFloat("_DepthMapWorldSize", IslandLayout.Size);
            material.SetColor("_DeepColor", new Color(0.015f, 0.075f, 0.065f));
            material.SetColor("_ShallowColor", new Color(0.080f, 0.280f, 0.240f));
            material.SetColor("_HorizonColor", new Color(0.25f, 0.30f, 0.27f));
            material.SetColor("_FoamColor", new Color(0.90f, 0.94f, 0.90f));
            material.SetFloat("_FoamAmount", 0.06f);
            material.SetFloat("_FoamDistance", 0.15f);
            material.SetFloat("_DepthFade", 1.4f);
            material.SetFloat("_NormalStrength", 0.55f);
            material.SetFloat("_Smoothness", 0.78f);
            material.SetFloat("_FresnelPower", 5.0f);
            material.SetFloat("_WaveHeight", 0.008f);
            material.SetFloat("_SpecularIntensity", 0.45f);
            material.SetFloat("_Alpha", 0.94f);
            material.SetFloat("_RefractionStrength", 0.06f);

            const float y = 2.30f;

            // The ocean depth map is measured from sea level; the stream bed
            // sits above sea level, so that map reads zero and paints the
            // whole creek as foam. Bake a stream-local depth map relative to
            // the creek surface instead.
            const int depthResolution = 512;
            const float maxDepth = 2.5f;
            var depthTexture = new Texture2D(depthResolution, depthResolution,
                TextureFormat.RGBA32, false, true);
            float half = IslandLayout.Size * 0.5f;
            for (int iy = 0; iy < depthResolution; iy++)
            {
                float z = -half + (iy + 0.5f) / depthResolution * IslandLayout.Size;
                for (int ix = 0; ix < depthResolution; ix++)
                {
                    float x = -half + (ix + 0.5f) / depthResolution * IslandLayout.Size;
                    float d = Mathf.Clamp(y - IslandLayout.Height(x, z), 0f, maxDepth);
                    depthTexture.SetPixel(ix, iy,
                        new Color(d / maxDepth, 0f, 0f, 1f));
                }
            }
            depthTexture.Apply();
            File.WriteAllBytes(StreamDepthPath, depthTexture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(depthTexture);
            AssetDatabase.ImportAsset(StreamDepthPath,
                ImportAssetOptions.ForceUpdate);
            var depthImporter = AssetImporter.GetAtPath(StreamDepthPath) as TextureImporter;
            if (depthImporter != null)
            {
                depthImporter.sRGBTexture = false;
                depthImporter.mipmapEnabled = true;
                depthImporter.wrapMode = TextureWrapMode.Clamp;
                depthImporter.filterMode = FilterMode.Bilinear;
                depthImporter.textureCompression = TextureImporterCompression.Uncompressed;
                depthImporter.maxTextureSize = depthResolution;
                depthImporter.SaveAndReimport();
            }
            material.SetTexture("_DepthMap",
                AssetDatabase.LoadAssetAtPath<Texture2D>(StreamDepthPath));
            EditorUtility.SetDirty(material);

            const float halfWidth = 6.8f;
            const float halfLength = 68f;
            float z0 = IslandLayout.BridgeCentre.z - halfWidth;
            float z1 = IslandLayout.BridgeCentre.z + halfWidth;
            var mesh = new Mesh { name = "WATER_Stream_Mesh" };
            mesh.vertices = new[]
            {
                new Vector3(-halfLength, y, z0),
                new Vector3(-halfLength, y, z1),
                new Vector3(halfLength, y, z0),
                new Vector3(halfLength, y, z1),
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(1f, 0f), new Vector2(1f, 1f),
            };
            mesh.triangles = new[] { 0, 1, 2, 1, 3, 2 };
            mesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            mesh.RecalculateBounds();

            var stream = new GameObject("WATER_Stream");
            stream.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = stream.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            int waterLayer = LayerMask.NameToLayer("Water");
            stream.layer = waterLayer >= 0 ? waterLayer : 0;
            Debug.Log("[PHASE4] Stream water ribbon added at z = " +
                      IslandLayout.BridgeCentre.z);
        }

        private static void BuildOcean()
        {
            var ocean = new GameObject("WATER_Ocean");
            ocean.layer = 4; // built-in Water layer
            ocean.transform.position = new Vector3(0f, IslandLayout.SeaLevel, 0f);
            var filter = ocean.AddComponent<MeshFilter>();
            filter.sharedMesh = CreateOceanMesh(16000f, 600);
            var renderer = ocean.AddComponent<MeshRenderer>();

            Shader shader = Shader.Find("LAST SIGNAL/Water");
            if (shader == null)
            {
                Debug.LogWarning("[PHASE4] Water shader missing; using URP Lit.");
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            BuildWaterDepthMap();
            var material = AssetDatabase.LoadAssetAtPath<Material>(OceanPath);
            if (material == null)
            {
                material = new Material(shader) { name = "Phase4_Ocean" };
                AssetDatabase.CreateAsset(material, OceanPath);
            }
            material.shader = shader;
            material.SetTexture("_BaseMap",
                AssetDatabase.LoadAssetAtPath<Texture2D>(
                    Phase4AssetPipeline.TextureRoot + "/TEX_Custom_Water_512.png"));
            var waterNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(
                Phase4AssetPipeline.TextureRoot + "/TEX_Water_Normal_1K.png");
            material.SetTexture("_NormalMap", waterNormal);
            material.SetTexture("_DepthMap",
                AssetDatabase.LoadAssetAtPath<Texture2D>(
                    Phase4AssetPipeline.TextureRoot + "/TEX_Water_Depth_512.png"));
            material.SetFloat("_DepthMapWorldSize", IslandLayout.Size);
            if (shader.name == "LAST SIGNAL/Water")
            {
                material.SetColor("_DeepColor", new Color(0.020f, 0.105f, 0.165f));
                material.SetColor("_ShallowColor", new Color(0.100f, 0.460f, 0.440f));
                material.SetColor("_HorizonColor", new Color(0.30f, 0.37f, 0.40f));
                material.SetColor("_FoamColor", new Color(0.96f, 0.98f, 0.96f));
                material.SetFloat("_NormalStrength", 1.35f);
                material.SetFloat("_Smoothness", 0.84f);
                material.SetFloat("_FresnelPower", 3.8f);
                material.SetFloat("_WaveHeight", 0.04f);
                material.SetFloat("_WaveScale", 0.20f);
                material.SetFloat("_WaveSpeed", 0.55f);
                material.SetFloat("_FoamAmount", 0.34f);
                material.SetFloat("_FoamDistance", 0.62f);
                material.SetFloat("_DepthFade", 6.0f);
                material.SetFloat("_RefractionStrength", 0.12f);
                material.SetFloat("_SpecularIntensity", 0.70f);
                material.SetFloat("_Alpha", 0.998f);
            }
            else
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetColor("_BaseColor", new Color(0.10f, 0.32f, 0.35f, 0.92f));
                material.SetFloat("_Smoothness", 0.9f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            material.enableInstancing = true;
            // Force the transparent queue. Without this the material can keep
            // queue 2000, draw before the skybox pass, and disappear behind the
            // sky because the water does not write depth.
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);

            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            var surface = ocean.AddComponent<OceanSurface>();
            surface.Configure(renderer, IslandLayout.SeaLevel, true);
        }

        private static Mesh CreateOceanMesh(float size, int segments)
        {
            var mesh = new Mesh { name = "OceanGrid" };
            // 601 x 601 = 361k vertices. The default 16-bit index buffer wraps
            // past 65535 and collapses the ocean into a thin strip at the
            // horizon, so force 32-bit indices before assigning vertices.
            mesh.indexFormat = IndexFormat.UInt32;
            int side = segments + 1;
            var vertices = new Vector3[side * side];
            var uvs = new Vector2[side * side];
            var normals = new Vector3[side * side];
            var triangles = new int[segments * segments * 6];
            float step = size / segments;
            float half = size * 0.5f;
            for (int z = 0; z < side; z++)
            {
                for (int x = 0; x < side; x++)
                {
                    int index = z * side + x;
                    vertices[index] = new Vector3(-half + x * step, 0f, -half + z * step);
                    uvs[index] = new Vector2((float)x / segments, (float)z / segments);
                    normals[index] = Vector3.up;
                }
            }
            int t = 0;
            for (int z = 0; z < segments; z++)
            {
                for (int x = 0; x < segments; x++)
                {
                    int a = z * side + x;
                    int b = a + 1;
                    int c = a + side;
                    int d = c + 1;
                    triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                    triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
                }
            }
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        // ----------------------------------------------------------- background

        private static void BuildBackground()
        {
            // Three layered ridge ranges close the northern horizon. The near
            // range carries readable green-grey rock, the far ranges dissolve
            // into atmospheric haze. The south and west stay open ocean.
            BuildRidgeRange("BACKDROP_Ridge_Near", 1400f, 3600f, 600f, 70f,
                0.27f, 0.31f, 0.31f, 11, 4f);
            BuildRidgeRange("BACKDROP_Ridge_Mid", 2600f, 5200f, 900f, 120f,
                0.30f, 0.38f, 0.43f, 23, -6f);
            BuildRidgeRange("BACKDROP_Ridge_Far", 4200f, 8000f, 1400f, 180f,
                0.40f, 0.47f, 0.53f, 37, 8f);
        }

        private static void BuildRidgeRange(string name, float centreZ, float width,
            float depth, float height, float r, float g, float b, int seed, float yaw)
        {
            // The two outer ranges sit behind kilometres of humid air. A lit
            // material catches the sun on every ridge top and paints a hard
            // pale-cyan band across the horizon; unlit silhouettes tinted by
            // the warm fog read as distant land instead. The near range stays
            // lit because its green-grey texture is still legible.
            bool distant = centreZ > 2000f;
            Shader shader = Shader.Find(distant
                ? "Universal Render Pipeline/Unlit"
                : "Universal Render Pipeline/Lit");
            var material = CreateSimpleMaterial("Phase4_" + name, shader,
                new Color(r, g, b), 1f);
            if (!distant)
            {
                var cliff = AssetDatabase.LoadAssetAtPath<Texture2D>(
                    Phase4AssetPipeline.TextureRoot + "/TEX_Terrain_Cliff_2K.png");
                if (cliff != null)
                {
                    material.SetTexture("_BaseMap", cliff);
                    material.SetTextureScale("_BaseMap",
                        new Vector2(Mathf.Max(2f, width / 120f), 2f));
                    material.SetTextureOffset("_BaseMap", new Vector2(seed * 0.07f, 0f));
                }
            }
            material.SetFloat("_Smoothness", 0.05f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Cull", 0f);
            EditorUtility.SetDirty(material);

            const int nx = 120;
            const int nz = 14;
            var vertices = new Vector3[(nx + 1) * (nz + 1)];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[nx * nz * 6];
            for (int iz = 0; iz <= nz; iz++)
            {
                float tz = iz / (float)nz;
                float z = centreZ - depth * 0.5f + tz * depth;
                float depthProfile = Mathf.Pow(
                    Mathf.Max(0f, Mathf.Sin(tz * Mathf.PI)), 0.8f);
                for (int ix = 0; ix <= nx; ix++)
                {
                    float tx = ix / (float)nx;
                    float x = (tx - 0.5f) * width;
                    float nxNorm = tx * 2f - 1f;
                    float envelope = Mathf.Pow(
                        Mathf.Max(0f, Mathf.Cos(nxNorm * Mathf.PI * 0.5f)), 1.35f);
                    float ridge = Mathf.PerlinNoise(x * 0.0042f + seed * 7.13f, seed * 3.37f);
                    float detail = Mathf.PerlinNoise(x * 0.014f + seed * 2.1f, 4.2f);
                    float h = -5f + height * envelope * depthProfile *
                              (0.48f + 0.52f * ridge) + detail * 7f * envelope * depthProfile;
                    vertices[iz * (nx + 1) + ix] = new Vector3(x, h, z);
                    uvs[iz * (nx + 1) + ix] = new Vector2(tx, tz);
                }
            }
            int t = 0;
            for (int iz = 0; iz < nz; iz++)
            {
                for (int ix = 0; ix < nx; ix++)
                {
                    int v0 = iz * (nx + 1) + ix;
                    int v1 = v0 + 1;
                    int v2 = v0 + nx + 1;
                    int v3 = v2 + 1;
                    triangles[t++] = v0; triangles[t++] = v2; triangles[t++] = v1;
                    triangles[t++] = v1; triangles[t++] = v2; triangles[t++] = v3;
                }
            }

            var mesh = new Mesh { name = name + "_Mesh" };
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var ridgeObject = new GameObject(name);
            ridgeObject.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var filter = ridgeObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = ridgeObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        // ----------------------------------------------------------- structures

        private static void BuildStructures()
        {
            // Beach boardwalk from the spawn toward the camp.
            float[] boardwalkZ = { -86f, -82f, -78f, -74f };
            foreach (float z in boardwalkZ)
            {
                var walkway = PlaceCustom("STR_Timber_Walkway_A",
                    new Vector3(0f, IslandLayout.Height(0f, z) + 0.04f, z), 0f, null,
                    "STR_Boardwalk_" + z.ToString("F0"));
                if (walkway != null) MarkStatic(walkway);
            }

            // Camp: stilt hut, water tower, storage.
            float hutX = 8.5f, hutZ = -58f;
            var hut = PlaceCustom("STR_Timber_Stilt_A",
                new Vector3(hutX, IslandLayout.Height(hutX, hutZ), hutZ), -90f, null,
                "STR_CampHut");
            if (hut != null) MarkStatic(hut);

            float towerX = -9f, towerZ = -61f;
            var tower = PlaceCustom("STR_Timber_WaterTower_A",
                new Vector3(towerX, IslandLayout.Height(towerX, towerZ), towerZ), 18f, null,
                "STR_WaterTower");
            if (tower != null) MarkStatic(tower);

            // Relay compound on the plateau.
            var floorA = PlaceCustom("STR_Meridian_Floor_A",
                new Vector3(20f, 9.02f, -13f), 4f, null, "STR_RelayFloor_A");
            var floorB = PlaceCustom("STR_Meridian_Floor_A",
                new Vector3(24f, 9.02f, -15f), 4f, null, "STR_RelayFloor_B");
            if (floorA != null) MarkStatic(floorA);
            if (floorB != null) MarkStatic(floorB);

            var wall = PlaceCustom("STR_Meridian_Wall_A",
                new Vector3(26.5f, 9.0f, -11.5f), 96f, null, "STR_RelayWall");
            if (wall != null) MarkStatic(wall);

            // Rocky coastal elevation east of the camp.
            PlaceCustom("CLIFF_Basalt_A", new Vector3(54f, IslandLayout.Height(54f, 6f) - 1.2f, 6f),
                32f, null, "ROCK_Cliff_East");
            PlaceCustom("CLIFF_Basalt_A", new Vector3(64f, IslandLayout.Height(64f, 34f) - 1.5f, 34f),
                -18f, null, "ROCK_Cliff_North");

            // Communication equipment.
            var mast = PlaceCustom("COM_Relay_Mast_A", new Vector3(21f, 9f, -13f), 22f, null,
                "COM_RelayMast");
            if (mast != null) MarkStatic(mast);
            PlaceCustom("COM_Equipment_Cabinet_A", new Vector3(23.6f, 9.05f, -14.6f), -130f,
                null, "COM_Cabinet");
            PlaceCustom("COM_Antenna_Dish_A", new Vector3(27.4f, 9.05f, -17.2f), 210f, null,
                "COM_Dish");
            PlaceCustom("COM_Cable_Spool_A", new Vector3(18.6f, 9.05f, -15.2f), 40f, null,
                "COM_CableSpool");
            PlaceCustom("COM_Cable_Spool_A", new Vector3(4.2f, IslandLayout.Height(4.2f, -57f), -57f),
                130f, null, "PROP_CampSpool");

            // Rock outcrops breaking up the plateau and trail.
            PlaceCustom("ROCK_Basalt_A", new Vector3(13.5f, 8.7f, -7.5f), 40f, null,
                "ROCK_Outcrop_A");
            PlaceCustom("ROCK_Basalt_B", new Vector3(31.5f, 8.6f, -21f), -25f, null,
                "ROCK_Outcrop_B");
            PlaceCustom("ROCK_Basalt_A", new Vector3(7.5f, IslandLayout.Height(7.5f, -33f) - 0.3f, -33f),
                115f, null, "ROCK_Outcrop_Trail");
            PlaceCustom("ROCK_Basalt_A", new Vector3(-4.5f, IslandLayout.Height(-4.5f, -66f) - 0.25f, -66f),
                -18f, null, "ROCK_Outcrop_Camp");

            // Camp dressing.
            PlaceCustom("PROP_Driftwood_Log_A",
                new Vector3(-6f, IslandLayout.Height(-6f, -73f), -73f), 24f, null, "PROP_Log_Beach");
            PlaceCustom("PROP_Driftwood_Branch_A",
                new Vector3(6.5f, IslandLayout.Height(6.5f, -76f), -76f), -44f, null,
                "PROP_Branch_Beach");

            // Salvaged beach dressing: marker, plank stack and mooring buoy.
            PlaceCustom("PROP_Beach_Marker_A",
                new Vector3(-2.2f, IslandLayout.Height(-2.2f, -84f), -84f), 12f, null,
                "PROP_Beach_Marker");
            PlaceCustom("PROP_Beach_Planks_A",
                new Vector3(2.8f, IslandLayout.Height(2.8f, -80.5f), -80.5f), 205f, null,
                "PROP_Beach_Planks");
            PlaceCustom("PROP_Beach_Buoy_A",
                new Vector3(-9.5f, IslandLayout.Height(-9.5f, -78f), -78f), 40f, null,
                "PROP_Beach_Buoy");
        }

        // ------------------------------------------------------- interaction demo

        private static void BuildInteractionDemo()
        {
            // Official bridge across the stream, deck levelled to the pads.
            var bridge = PlaceOfficial("STR_Bridge_Kakoyto_A",
                new Vector3(0f, 0f, IslandLayout.BridgeCentre.z), 0f, "STR_Bridge_Stream");
            if (bridge != null)
            {
                var collider = bridge.GetComponentInChildren<MeshCollider>();
                if (collider != null)
                {
                    Bounds bounds = collider.bounds;
                    // MeshCollider.bounds is the rail top, roughly 0.89 m above
                    // the walking deck on this asset. Aligning bounds.max.y put
                    // the deck a metre below the banks and buried it in the
                    // stream trench. Keep the rail height explicit so the
                    // validation suite can measure the deck honestly.
                    float deckTop = bounds.max.y - BridgeRailHeight;
                    float delta = IslandLayout.BridgeCentre.y - deckTop;
                    bridge.transform.position += new Vector3(0f, delta, 0f);
                }
                Phase4AssetPipeline.SetLayerRecursive(bridge,
                    Phase4AssetPipeline.LayerGround);
                foreach (var renderer in bridge.GetComponentsInChildren<Renderer>())
                    renderer.shadowCastingMode = ShadowCastingMode.On;
                MarkStatic(bridge);
            }

            // Static searchable crate from the official wrapper (Phase 3 prompt).
            float cx = -3.2f, cz = -56.5f;
            PlaceOfficial("PRP_Crate_Wooden_A",
                new Vector3(cx, IslandLayout.Height(cx, cz), cz), 14f, "OFFICIAL_Crate_Camp");

            // Carryable crates: two side by side plus one loose, so the player can
            // stack a 1.2 m step. These are official crate visuals with the
            // Phase 4 CarryableCrate interaction behaviour.
            PlaceCarryableCrate(new Vector3(2.3f, -57.6f), 8f, "CRATE_Carry_A");
            PlaceCarryableCrate(new Vector3(3.1f, -58.6f), -12f, "CRATE_Carry_B");
            PlaceCarryableCrate(new Vector3(2.0f, -59.6f), 25f, "CRATE_Carry_C");
            PlaceCarryableCrate(new Vector3(24.4f, -12.2f), 90f, "CRATE_Carry_Relay");

            // Cable run beside the cabinet (Phase 3 "Splice cable" prompt).
            PlaceOfficial("PRP_Cable_Power_A", new Vector3(22.2f, 9.12f, -15.4f), 12f,
                "OFFICIAL_Cable_Relay_A");
            PlaceOfficial("PRP_Cable_Power_A", new Vector3(22.2f, 9.12f, -16.2f), -8f,
                "OFFICIAL_Cable_Relay_B");
            PlaceOfficial("PRP_Cable_Power_A",
                new Vector3(4.9f, IslandLayout.Height(4.9f, -57.4f) + 0.05f, -57.4f), 78f,
                "OFFICIAL_Cable_Camp");
            BuildFieldRadio();
        }

        private static void PlaceCarryableCrate(Vector3 xz, float yaw, string name)
        {
            float y = IslandLayout.Height(xz.x, xz.y);
            var crate = PlaceOfficial("PRP_Crate_Wooden_A",
                new Vector3(xz.x, y, xz.y), yaw, name);
            if (crate == null) return;

            var simple = crate.GetComponent<SimpleInteractable>();
            if (simple != null) UnityEngine.Object.DestroyImmediate(simple);
            var carryable = crate.AddComponent<CarryableCrate>();
            carryable.Configure("crate", "Lift", 2.6f, ~0, 3.2f);
        }

        // ------------------------------------------------------------ vegetation

        private static void BuildVegetation(Terrain terrain)
        {
            // Coastal palms first, then the broadleaf forest, then the dense
            // understory. Spacing is shared through Occupied so canopies and
            // trunks never interpenetrate.
            Scatter("VEG_Palm_HD_A", 46, 0.9f, 2.8f, 24f, 5.0f, -1f, 1.24f, 3, 0.10f);
            Scatter("VEG_JungleTree_HD_A", 170, 2.0f, 15f, 34f, 3.4f, -1f, 1.30f, 7, 0.42f);
            Scatter("VEG_JungleTree_HD_B", 120, 2.4f, 15f, 34f, 3.7f, -1f, 1.22f, 9, 0.42f);
            Scatter("VEG_Mangrove_HD_A", 32, -0.30f, 1.5f, 22f, 4.0f, -1f, 1.34f, 11, 0.12f);
            Scatter("ROCK_Basalt_A", 34, 0.4f, 16f, 44f, 5.8f, -1f, 1.60f, 19, 0f);
            Scatter("ROCK_Basalt_B", 26, 0.4f, 16f, 44f, 6.4f, -1f, 1.45f, 21, 0f);
            Scatter("ROCK_Coastal_A", 14, 0.2f, 3.0f, 30f, 3.8f, -1f, 1.70f, 23, 0f);
            Scatter("ROCK_PH_Outcrop_A", 26, 0.2f, 3.2f, 30f, 4.2f, -1f, 8.0f, 27, 0f);
            Scatter("VEG_Bush_HD_A", 1500, 1.0f, 20f, 38f, 1.25f, -1f, 1.75f, 13, 0.34f);
            Scatter("VEG_Fern_PH_A", 900, 1.0f, 16f, 36f, 1.45f, -1f, 1.10f, 15, 0.30f);
            Scatter("VEG_GrassClump_HD_A", 26000, 0.90f, 26f, 36f, 0f, -1f, 1.55f, 17, 0f);
            Scatter("VEG_GrassClump_PH_A", 260, 0.8f, 10f, 32f, 1.4f, -1f, 0.72f, 29, 0.15f);
            Scatter("VEG_GrassClump_HD_A", 5000, 0.55f, 1.75f, 30f, 0f, -104f, 1.55f, 31, 0f);
            ScatterShoreline("PROP_Driftwood_Log_A", 7, 1.05f, 25, 1.25f);
            ScatterShoreline("PROP_Driftwood_Branch_A", 9, 1.35f, 27, 1.20f);

            Debug.Log("[PHASE4] Vegetation instances placed: " + Occupied.Count);
        }

        private static void ScatterShoreline(string assetName, int count, float targetHeight,
            int seed, float maxScale)
        {
            var rng = new Random(seed);
            int placed = 0;
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.PI * 2f * (i + 0.5f) / count +
                              (float)(rng.NextDouble() - 0.5) * 0.22f;
                float radius = 30f;
                float step = 0.5f;
                float found = -1f;
                // March outward from the island centre until the beach reaches
                // the target height, then step back onto dry sand.
                while (radius < 124f)
                {
                    float h = IslandLayout.Height(Mathf.Cos(angle) * radius,
                                                  Mathf.Sin(angle) * radius);
                    if (h >= targetHeight)
                    {
                        found = radius;
                        break;
                    }
                    radius += step;
                }
                if (found < 0f) continue;
                found -= 1.4f;
                float x = Mathf.Cos(angle) * found;
                float z = Mathf.Sin(angle) * found;
                float y = IslandLayout.Height(x, z);
                if (y < 0.25f || IslandLayout.SlopeDegrees(x, z) > 26f) continue;
                float yaw = angle * Mathf.Rad2Deg + 90f +
                            (float)(rng.NextDouble() - 0.5) * 34f;
                var instance = PlaceCustom(assetName, new Vector3(x, y, z), yaw, null,
                    assetName + "_" + placed);
                if (instance == null) continue;
                instance.transform.localScale = Vector3.one *
                    Mathf.Lerp(0.85f, maxScale, (float)rng.NextDouble());
                Occupied.Add(new Vector3(x, y, z));
                placed++;
            }
            Debug.Log("[PHASE4] " + assetName + ": shoreline placed " + placed + "/" + count);
        }

        private static void Scatter(string assetName, int count, float minHeight, float maxHeight,
            float maxSlope, float spacing, float minZ, float maxScale, int seed,
            float clusterBias = 0f)
        {
            if (assetName == "VEG_ROCK" || count <= 0) return;
            var rng = new Random(seed);
            int placed = 0;
            for (int attempt = 0; attempt < count * 30 && placed < count; attempt++)
            {
                float x = (float)(rng.NextDouble() * 232.0 - 116.0);
                float z = (float)(rng.NextDouble() * 232.0 - 116.0);
                float height = IslandLayout.Height(x, z);
                if (height < minHeight || height > maxHeight) continue;
                if (IslandLayout.SlopeDegrees(x, z) > maxSlope) continue;
                if (IslandLayout.IsClearing(x, z)) continue;
                if (minZ > -0.5f && z < minZ) continue;

                if (clusterBias > 0f)
                {
                    float meadow = Mathf.PerlinNoise(x * 0.052f + seed * 3.1f,
                        z * 0.052f + seed * 1.7f);
                    float forest = IslandLayout.Gaussian(x + 78f, z - 6f, 58f);
                    float chance = Mathf.Clamp01(0.28f + meadow * 0.55f +
                                                 forest * clusterBias);
                    if ((float)rng.NextDouble() > chance) continue;
                }

                if (spacing > 0f)
                {
                    bool tooClose = false;
                    for (int i = 0; i < Occupied.Count; i++)
                    {
                        if ((Occupied[i] - new Vector3(x, height, z)).sqrMagnitude <
                            spacing * spacing)
                        {
                            tooClose = true;
                            break;
                        }
                    }
                    if (tooClose) continue;
                }

                float scale = Mathf.Lerp(0.82f, maxScale, (float)rng.NextDouble());
                var instance = PlaceCustom(assetName, new Vector3(x, height, z),
                    (float)rng.NextDouble() * 360f, null, assetName + "_" + placed);
                if (instance == null) continue;
                instance.transform.localScale = Vector3.one * scale;
                Occupied.Add(new Vector3(x, height, z));
                placed++;
            }
            if (placed < count)
                Debug.Log("[PHASE4] " + assetName + ": placed " + placed + "/" + count);
        }

        // ---------------------------------------------------------------- player

        private static void BuildPlayerRig()
        {
            var player = new GameObject("PLAYER_Island");
            player.layer = Phase4AssetPipeline.LayerPlayer;
            player.transform.position = IslandLayout.Spawn + Vector3.up * 0.15f;

            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.slopeLimit = 50f;
            controller.stepOffset = 0.46f;
            controller.skinWidth = 0.02f;
            controller.minMoveDistance = 0f;

            var motor = player.AddComponent<ThirdPersonController>();

            // Camera and rig.
            var cameraObject = new GameObject("CAMERA_ThirdPerson");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.nearClipPlane = 0.08f;
            camera.farClipPlane = 20000f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            var cameraData = cameraObject.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cameraData.antialiasingQuality = AntialiasingQuality.High;
            cameraData.renderShadows = true;
            cameraData.requiresDepthTexture = true;
            cameraData.requiresColorTexture = true;
            var rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            rig.Configure(player.transform, ~0, 4.6f, 1.5f);
            cameraObject.transform.position = IslandLayout.Spawn + new Vector3(0f, 2.4f, -5f);

            motor.Configure(cameraObject.transform, 1 << Phase4AssetPipeline.LayerGround);
            motor.ReadPlayerInput = true;

            // Save/restore + player options live on the player so the menu's
            // Continue flow can hand a position to the island scene.
            player.AddComponent<LastSignal.Game.PlayerAutoSave>();

            BuildAvatar(player, motor);

            // Interaction sensor + input bridge + HUD.
            var sensor = player.AddComponent<InteractionSensor>();
            var sensorOrigin = new GameObject("SensorOrigin");
            sensorOrigin.transform.SetParent(player.transform, false);
            sensorOrigin.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            sensor.Configure(sensorOrigin.transform, 2.6f, true, 0.15f);

            var hudObject = new GameObject("HUD_Island");
            var hud = hudObject.AddComponent<PromptHud>();

            var markerObject = new GameObject("FX_InteractionMarker");
            markerObject.transform.SetParent(player.transform, false);
            var marker = markerObject.AddComponent<InteractionMarker>();

            var bridge = player.AddComponent<PlayerInteractionBridge>();
            bridge.Configure(sensor, hud, marker, cameraObject.transform, sensorOrigin.transform);

            var safety = player.AddComponent<PlayerSafetyNet>();
            safety.Configure(motor, IslandLayout.Spawn + Vector3.up * 0.4f, -2.5f);

        }

        private static void BuildAvatar(GameObject player, ThirdPersonController motor)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            Material shirt = CreateSimpleMaterial("Phase4_Avatar_Shirt", shader,
                new Color(0.24f, 0.27f, 0.20f), 0.82f);
            Material skin = CreateSimpleMaterial("Phase4_Avatar_Skin", shader,
                new Color(0.62f, 0.45f, 0.32f), 0.7f);
            Material pack = CreateSimpleMaterial("Phase4_Avatar_Pack", shader,
                new Color(0.30f, 0.23f, 0.15f), 0.85f);
            Material boots = CreateSimpleMaterial("Phase4_Avatar_Boots", shader,
                new Color(0.13f, 0.12f, 0.11f), 0.9f);

            var avatar = new GameObject("Avatar");
            avatar.transform.SetParent(player.transform, false);

            var torso = CreatePart(avatar.transform, "Torso", PrimitiveType.Capsule,
                new Vector3(0f, 1.12f, 0f), new Vector3(0.42f, 0.30f, 0.30f), shirt);
            CreatePart(torso.transform, "Head", PrimitiveType.Sphere,
                new Vector3(0f, 0.54f, 0.01f), new Vector3(0.22f, 0.24f, 0.22f), skin);
            CreatePart(torso.transform, "Hat", PrimitiveType.Cylinder,
                new Vector3(0f, 0.64f, 0f), new Vector3(0.24f, 0.03f, 0.24f), pack);
            CreatePart(torso.transform, "Backpack", PrimitiveType.Cube,
                new Vector3(0f, 0.05f, -0.24f), new Vector3(0.32f, 0.36f, 0.18f), pack);
            CreatePart(torso.transform, "Belt", PrimitiveType.Cube,
                new Vector3(0f, -0.24f, 0f), new Vector3(0.42f, 0.07f, 0.32f), boots);

            Transform leftArmPivot = CreatePivot(avatar.transform, "ArmPivot_L",
                new Vector3(-0.27f, 1.42f, 0f));
            Transform rightArmPivot = CreatePivot(avatar.transform, "ArmPivot_R",
                new Vector3(0.27f, 1.42f, 0f));
            CreatePart(leftArmPivot, "Arm_L", PrimitiveType.Capsule,
                new Vector3(0f, -0.21f, 0f), new Vector3(0.10f, 0.22f, 0.10f), shirt);
            CreatePart(rightArmPivot, "Arm_R", PrimitiveType.Capsule,
                new Vector3(0f, -0.21f, 0f), new Vector3(0.10f, 0.22f, 0.10f), shirt);

            Transform leftLegPivot = CreatePivot(avatar.transform, "LegPivot_L",
                new Vector3(-0.14f, 0.86f, 0f));
            Transform rightLegPivot = CreatePivot(avatar.transform, "LegPivot_R",
                new Vector3(0.14f, 0.86f, 0f));
            CreatePart(leftLegPivot, "Leg_L", PrimitiveType.Capsule,
                new Vector3(0f, -0.28f, 0f), new Vector3(0.13f, 0.31f, 0.13f), boots);
            CreatePart(rightLegPivot, "Leg_R", PrimitiveType.Capsule,
                new Vector3(0f, -0.28f, 0f), new Vector3(0.13f, 0.31f, 0.13f), boots);

            var avatarAnimator = avatar.AddComponent<PlayerAvatar>();
            avatarAnimator.Configure(motor, torso.transform, leftArmPivot, rightArmPivot,
                leftLegPivot, rightLegPivot);
        }

        private static Material CreateSimpleMaterial(string name, Shader shader, Color color,
            float roughness)
        {
            string path = "Assets/_Project/Art/Custom/Materials/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 1f - roughness);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Transform CreatePivot(Transform parent, string name, Vector3 localPosition)
        {
            var pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = localPosition;
            return pivot.transform;
        }

        private static GameObject CreatePart(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        // ---------------------------------------------------------- field radio

        private static void BuildFieldRadio()
        {
            // Sits on the equipment cabinet at chest height, facing the approach.
            var radio = PlaceCustom("PROP_Radio_FieldReceiver_A",
                new Vector3(23.6f, 10.71f, -14.6f), 142f, null, "PROP_Radio_Relay");
            if (radio == null) return;

            var simple = radio.GetComponent<SimpleInteractable>();
            if (simple != null) UnityEngine.Object.DestroyImmediate(simple);
            var field = radio.AddComponent<FieldRadio>();
            field.Configure("relay receiver", "Toggle", 2.4f, 0f, 4);
            foreach (var renderer in radio.GetComponentsInChildren<Renderer>())
            {
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            Debug.Log("[PHASE4] Field radio placed at relay station.");
        }

        private static void BuildQualityController()
        {
            var system = new GameObject("SYSTEM_Quality");
            var controller = system.AddComponent<QualityTierController>();
            // Author the scene at the Ultra preset; the runtime controller
            // still detects the player's GPU on Awake, so shipping builds fall
            // back to the appropriate tier instead of being locked to Ultra.
            Debug.Log("[PHASE4] Quality tier controller added; detected tier " +
                      QualityTierController.DetectTier() + "; authoring at Ultra");
            controller.Apply(3);
        }

        // ------------------------------------------------------------- utilities

        private static GameObject PlaceCustom(string assetName, Vector3 position, float yaw,
            Transform parent, string name)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CustomRoot + assetName + ".prefab");
            if (prefab == null)
            {
                Debug.LogWarning("[PHASE4] Missing custom prefab " + assetName);
                return null;
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name ?? assetName;
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (parent != null) instance.transform.SetParent(parent, true);
            return instance;
        }

        private static GameObject PlaceOfficial(string assetName, Vector3 position, float yaw,
            string name)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(OfficialRoot + assetName + ".prefab");
            if (prefab == null)
            {
                Debug.LogWarning("[PHASE4] Missing official prefab " + assetName);
                return null;
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name ?? assetName;
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return instance;
        }

        private static void MarkStatic(GameObject root)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(child.gameObject,
                    StaticEditorFlags.BatchingStatic |
                    StaticEditorFlags.OccluderStatic |
                    StaticEditorFlags.OccludeeStatic);
            }
        }

        public static void AddSceneToBuildSettings(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ------------------------------------------------------------ screenshots

        /// <summary>
        /// Opens the authored island scene in the Editor without running the
        /// batch pipeline. Used for the final interactive verification pass.
        /// </summary>
        [MenuItem("LAST SIGNAL/Phase 4 - Open Island Scene")]
        public static void OpenIslandScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[PHASE4] Opened " + ScenePath);
        }

        [MenuItem("LAST SIGNAL/Phase 4 - Capture Island Screenshots")]
        public static void CaptureScreenshots()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(EvidenceRoot);

            // A batch-mode Render() straight after scene load can run before the
            // material textures have been uploaded, which tints the first frame.
            // Burn one discarded frame so every evidence shot is representative.
            CaptureView("00_warmup", new Vector3(-6f, 4.4f, -92f),
                new Vector3(2f, 2.2f, -64f), 55f);
            File.Delete(Path.Combine(EvidenceRoot, "00_warmup.png"));

            CaptureView("01_beach_spawn", new Vector3(-8f, 4.6f, -103f),
                new Vector3(2f, 1.5f, -72f), 55f);
            CaptureView("02_camp_hut", new Vector3(-4.5f, 4.8f, -68.5f),
                new Vector3(8.1f, 2.2f, -58f), 55f);
            CaptureView("03_bridge_crossing", new Vector3(10.5f, 7.4f, -55.8f),
                new Vector3(0f, 2.6f, -46f), 50f);
            CaptureView("04_relay_plateau", new Vector3(8f, 13.5f, -3f),
                new Vector3(22f, 11.5f, -14f), 55f);
            CaptureView("05_island_overview", new Vector3(82f, 56f, -150f),
                new Vector3(2f, 9f, -26f), 52f);
            CaptureView("06_forest_edge", new Vector3(-30f, 5.5f, -118f),
                new Vector3(2f, 4.0f, -85f), 55f);
            CaptureView("07_radio_closeup", new Vector3(22.55f, 11.0f, -16.5f),
                new Vector3(23.6f, 10.95f, -14.6f), 32f);
            CaptureView("08_shore_water", new Vector3(18f, 3.2f, -98f),
                new Vector3(-42f, 0.3f, -110f), 58f);

            // Final quality evidence: macro detail, shoreline water, the distant
            // ridge rings and a 4K full-island composition. The 4K file proves
            // output resolution only; it is not a performance profile.
            CaptureView("09_vegetation_closeup", new Vector3(2.0f, 3.2f, -70f),
                new Vector3(-9f, 2.4f, -65f), 48f);
            CaptureView("10_shoreline_water", new Vector3(34f, 3.2f, -112f),
                new Vector3(-34f, 0.4f, -86f), 60f);
            CaptureView("11_long_distance_ridges", new Vector3(120f, 34f, -130f),
                new Vector3(-90f, 10f, 60f), 50f);
            CaptureView("12_island_composition_4k", new Vector3(60f, 34f, -190f),
                new Vector3(2f, 9f, -18f), 50f, 3840, 2160);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[PHASE4] Screenshots written to " + EvidenceRoot);
        }

        private static void CaptureView(string name, Vector3 position, Vector3 target, float fov,
            int width = 1600, int height = 900)
        {
            var cameraObject = new GameObject("CAPTURE_" + name);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 20000f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            var cameraData = cameraObject.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cameraData.antialiasingQuality = AntialiasingQuality.High;
            cameraData.requiresDepthTexture = true;
            cameraData.requiresColorTexture = true;
            cameraObject.transform.position = position;
            cameraObject.transform.rotation = Quaternion.LookRotation(target - position, Vector3.up);

            var renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;

            string path = Path.Combine(EvidenceRoot, name + ".png");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Debug.Log("[PHASE4] Captured " + path);

            UnityEngine.Object.DestroyImmediate(texture);
            renderTexture.Release();
            UnityEngine.Object.DestroyImmediate(renderTexture);
            UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }
}

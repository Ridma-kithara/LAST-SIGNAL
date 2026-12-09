using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastSignal.Player;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Builds the Phase 5 island as a separate scene copied from the frozen
    /// Phase 4 scene. It removes the legacy tree/shrub library, plants the 12
    /// species Phase 5 vegetation set, swaps the primitive avatar for Rowan,
    /// and adds the wildlife, clock, weather, ambience and horror-zone systems.
    /// The Phase 4 scene is never opened for writing.
    /// </summary>
    public static class Phase5IslandBuilder
    {
        public const string Phase4ScenePath = "Assets/_Project/Scenes/Island_Phase4.unity";
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase5.unity";
        public const string PrefabRoot = "Assets/_Project/Prefabs/Props/Phase5";
        public const string SpeciesRoot = "Assets/_Project/Data/Species";
        public const string AudioRoot = "Assets/_Project/Audio/Phase5";
        public const string MaterialRoot = "Assets/_Project/Art/Phase5/Materials";
        public const string VolumeRoot = "Assets/_Project/Art/Phase5/Volume";

        private static readonly List<Vector3> Occupied = new List<Vector3>();
        private static readonly List<Vector3> TreeAnchors = new List<Vector3>();

        private sealed class SpeciesScatter
        {
            public string prefab;
            public int count;
            public float minHeight;
            public float maxHeight;
            public float maxSlope;
            public float spacing;
            public float minScale;
            public float maxScale;
            public int seed;
            public string region;
            public float regionRadius;
            public Vector2 regionCenter;
            public bool hostBased;
        }

        private sealed class WildlifeGroup
        {
            public string prefab;
            public string profile;
            public Vector2 centre;
            public int groups;
            public int groupMin;
            public int groupMax;
            public float radius;
            public float minHeight;
            public float maxHeight;
            public float maxSlope;
        }

        [MenuItem("LAST SIGNAL/Phase 5 - Build Island Scene")]
        public static void BuildFromScratch()
        {
            EnsureAssets();
            CopyScene();
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Occupied.Clear();
            TreeAnchors.Clear();

            RemoveLegacyVegetation(scene);
            Terrain terrain = UnityEngine.Object.FindAnyObjectByType<Terrain>();
            if (terrain == null) throw new InvalidOperationException("Phase 4 terrain missing.");

            BuildVegetation();
            GameObject player = GameObject.Find("PLAYER_Island");
            if (player == null) throw new InvalidOperationException("Phase 4 player missing.");
            IntegrateCharacter(player);

            IslandTimeOfDay clock = BuildTimeOfDay();
            IslandWeather weather = BuildWeather(player);
            BuildAmbience();
            WildlifeManager wildlife = BuildWildlife(player, clock);
            BuildHorrorZones(player);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Phase4IslandBuilder.AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[PHASE5] Scene written to " + ScenePath +
                      " | vegetation=" + Occupied.Count +
                      " | wildlife=" + (wildlife != null ? wildlife.TotalAgents : 0) +
                      " | clock=" + (clock != null) + " | weather=" + (weather != null));
        }

        private static void EnsureAssets()
        {
            string[] required =
            {
                PrefabRoot + "/CHR_Rowan_Phase5.prefab",
                PrefabRoot + "/ANI_ToqueMacaque_A.prefab",
                PrefabRoot + "/VEG_Hora_A.prefab",
                PrefabRoot + "/VEG_UnderstoryShrub_A.prefab",
            };
            foreach (string path in required)
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
                    throw new InvalidOperationException(
                        "Phase 5 prefab missing: " + path +
                        ". Run Phase5AssetPipeline.Run first.");
            }
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Phase4ScenePath) == null)
                throw new InvalidOperationException("Phase 4 scene missing.");
        }

        private static void CopyScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                AssetDatabase.DeleteAsset(ScenePath);
            if (!AssetDatabase.CopyAsset(Phase4ScenePath, ScenePath))
                throw new InvalidOperationException("Could not copy Phase 4 scene.");
            AssetDatabase.ImportAsset(ScenePath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }

        private static void RemoveLegacyVegetation(Scene scene)
        {
            string[] prefixes =
            {
                "VEG_Palm_HD_A", "VEG_JungleTree_HD_A", "VEG_JungleTree_HD_B",
                "VEG_Mangrove_HD_A", "VEG_Bush_HD_A", "VEG_Fern_PH_A",
                "VEG_GrassClump_PH_A",
            };
            var removed = new Dictionary<string, int>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                string prefix = prefixes.FirstOrDefault(p => root.name.StartsWith(p));
                if (prefix == null) continue;
                removed.TryGetValue(prefix, out int count);
                removed[prefix] = count + 1;
                UnityEngine.Object.DestroyImmediate(root);
            }
            foreach (var pair in removed)
                Debug.Log("[PHASE5] Removed legacy " + pair.Key + " x" + pair.Value);
            Debug.Log("[PHASE5] Legacy vegetation removed: " + removed.Values.Sum() +
                      " (Phase 4 grass ground cover retained).");
        }

        // ------------------------------------------------------------ vegetation

        private static void BuildVegetation()
        {
            var scatters = new[]
            {
                new SpeciesScatter { prefab = "VEG_Hora_A", count = 42, minHeight = 5f,
                    maxHeight = 34f, maxSlope = 34f, spacing = 12f, minScale = 0.82f,
                    maxScale = 1.12f, seed = 101, region = "forest", regionRadius = 74f,
                    regionCenter = new Vector2(-70f, 8f) },
                new SpeciesScatter { prefab = "VEG_Kapok_A", count = 20, minHeight = 5f,
                    maxHeight = 32f, maxSlope = 34f, spacing = 7.5f, minScale = 0.85f,
                    maxScale = 1.15f, seed = 103, region = "forest", regionRadius = 64f,
                    regionCenter = new Vector2(-52f, 24f) },
                new SpeciesScatter { prefab = "VEG_Na_A", count = 96, minHeight = 3f,
                    maxHeight = 30f, maxSlope = 36f, spacing = 7.2f, minScale = 0.82f,
                    maxScale = 1.18f, seed = 105, region = "forest", regionRadius = 88f,
                    regionCenter = new Vector2(-58f, 6f) },
                new SpeciesScatter { prefab = "VEG_Jakfruit_A", count = 52, minHeight = 3f,
                    maxHeight = 28f, maxSlope = 36f, spacing = 6.2f, minScale = 0.82f,
                    maxScale = 1.16f, seed = 107, region = "forest", regionRadius = 78f,
                    regionCenter = new Vector2(-38f, 22f) },
                new SpeciesScatter { prefab = "VEG_Coconut_A", count = 54, minHeight = 1.1f,
                    maxHeight = 6.5f, maxSlope = 24f, spacing = 6.4f, minScale = 0.85f,
                    maxScale = 1.18f, seed = 109, region = "coast", regionRadius = 110f,
                    regionCenter = new Vector2(0f, -84f) },
                new SpeciesScatter { prefab = "VEG_FishtailPalm_A", count = 28, minHeight = 1.2f,
                    maxHeight = 8f, maxSlope = 26f, spacing = 4.8f, minScale = 0.85f,
                    maxScale = 1.20f, seed = 111, region = "coast", regionRadius = 106f,
                    regionCenter = new Vector2(0f, -80f) },
                new SpeciesScatter { prefab = "VEG_Mangrove_A", count = 38, minHeight = 0.25f,
                    maxHeight = 3.4f, maxSlope = 20f, spacing = 5.6f, minScale = 0.82f,
                    maxScale = 1.12f, seed = 113, region = "stream", regionRadius = 44f,
                    regionCenter = new Vector2(0f, -46f) },
                new SpeciesScatter { prefab = "VEG_SeaHibiscus_A", count = 68, minHeight = 1.0f,
                    maxHeight = 7f, maxSlope = 26f, spacing = 4.8f, minScale = 0.82f,
                    maxScale = 1.16f, seed = 115, region = "coast", regionRadius = 112f,
                    regionCenter = new Vector2(0f, -82f) },
                new SpeciesScatter { prefab = "VEG_TreeFern_A", count = 118, minHeight = 2.5f,
                    maxHeight = 30f, maxSlope = 38f, spacing = 4.2f, minScale = 0.82f,
                    maxScale = 1.20f, seed = 117, region = "forest", regionRadius = 92f,
                    regionCenter = new Vector2(-54f, 10f) },
                new SpeciesScatter { prefab = "VEG_KingFern_A", count = 260, minHeight = 1.4f,
                    maxHeight = 30f, maxSlope = 40f, spacing = 2.8f, minScale = 0.85f,
                    maxScale = 1.30f, seed = 119, region = "forest", regionRadius = 100f,
                    regionCenter = new Vector2(-44f, 8f) },
                new SpeciesScatter { prefab = "VEG_UnderstoryShrub_A", count = 760,
                    minHeight = 1.0f, maxHeight = 30f, maxSlope = 40f, spacing = 2.3f,
                    minScale = 0.80f, maxScale = 1.30f, seed = 121, region = "any",
                    regionRadius = 112f, regionCenter = Vector2.zero },
                new SpeciesScatter { prefab = "VEG_Liana_A", count = 130, minHeight = 2f,
                    maxHeight = 32f, maxSlope = 40f, spacing = 0.4f, minScale = 0.85f,
                    maxScale = 1.15f, seed = 123, region = "any",
                    regionRadius = 112f, regionCenter = Vector2.zero, hostBased = true },
            };

            foreach (SpeciesScatter scatter in scatters)
                PlaceSpecies(scatter);
            Debug.Log("[PHASE5] Phase 5 vegetation placed: " + Occupied.Count);
        }

        private static void PlaceSpecies(SpeciesScatter spec)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/" + spec.prefab + ".prefab");
            if (prefab == null)
            {
                Debug.LogWarning("[PHASE5] Missing vegetation prefab " + spec.prefab);
                return;
            }

            var rng = new System.Random(spec.seed);
            var parent = new GameObject("VEG5_" + spec.prefab);
            int placed = 0;
            for (int attempt = 0; attempt < spec.count * 240 && placed < spec.count; attempt++)
            {
                Vector3 point;
                if (spec.hostBased)
                {
                    if (TreeAnchors.Count == 0) break;
                    Vector3 host = TreeAnchors[rng.Next(TreeAnchors.Count)];
                    float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                    float offset = (float)rng.NextDouble() * 0.45f;
                    point = host + new Vector3(Mathf.Cos(angle) * offset, 0f,
                        Mathf.Sin(angle) * offset);
                }
                else
                {
                    float x = (float)(rng.NextDouble() * 236.0 - 118.0);
                    float z = (float)(rng.NextDouble() * 236.0 - 118.0);
                    if (!InRegion(spec, x, z)) continue;
                    float height = IslandLayout.Height(x, z);
                    if (height < spec.minHeight || height > spec.maxHeight) continue;
                    if (IslandLayout.SlopeDegrees(x, z) > spec.maxSlope) continue;
                    if (IslandLayout.IsClearing(x, z)) continue;
                    if (TooCloseToSystems(x, z, 7f)) continue;
                    point = new Vector3(x, height, z);
                }

                if (spec.spacing > 0f)
                {
                    bool blocked = false;
                    float sqr = spec.spacing * spec.spacing;
                    for (int i = 0; i < Occupied.Count; i++)
                    {
                        if ((Occupied[i] - point).sqrMagnitude < sqr)
                        {
                            blocked = true;
                            break;
                        }
                    }
                    if (blocked) continue;
                }

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.name = "P5_" + spec.prefab + "_" + placed;
                instance.transform.SetParent(parent.transform, true);
                instance.transform.position = point;
                instance.transform.rotation = Quaternion.Euler(0f,
                    (float)rng.NextDouble() * 360f, 0f);
                float scale = Mathf.Lerp(spec.minScale, spec.maxScale,
                    (float)rng.NextDouble());
                instance.transform.localScale = Vector3.one * scale;
                Occupied.Add(point);
                if (IsCanopyHost(spec.prefab)) TreeAnchors.Add(point);
                placed++;
            }
            Debug.Log("[PHASE5] " + spec.prefab + ": " + placed + "/" + spec.count);
        }

        private static bool IsCanopyHost(string prefab)
        {
            return prefab == "VEG_Hora_A" || prefab == "VEG_Kapok_A" ||
                   prefab == "VEG_Na_A" || prefab == "VEG_Jakfruit_A" ||
                   prefab == "VEG_Coconut_A" || prefab == "VEG_FishtailPalm_A" ||
                   prefab == "VEG_Mangrove_A" || prefab == "VEG_SeaHibiscus_A";
        }

        private static bool InRegion(SpeciesScatter spec, float x, float z)
        {
            switch (spec.region)
            {
                case "coast":
                    return IslandLayout.Height(x, z) <= 6.2f;
                case "stream":
                    float streamDistance = Mathf.Sqrt(x * x + (z + 46f) * (z + 46f));
                    return streamDistance <= spec.regionRadius ||
                           IslandLayout.Height(x, z) <= 2.2f;
                case "forest":
                    float forest = IslandLayout.Gaussian(x - spec.regionCenter.x,
                        z - spec.regionCenter.y, spec.regionRadius);
                    return forest > 0.22f;
                default:
                    return true;
            }
        }

        private static bool TooCloseToSystems(float x, float z, float padding)
        {
            Vector2[] points =
            {
                new Vector2(IslandLayout.Spawn.x, IslandLayout.Spawn.z),
                new Vector2(IslandLayout.Camp.x, IslandLayout.Camp.z),
                new Vector2(IslandLayout.BridgeCentre.x, IslandLayout.BridgeCentre.z),
                new Vector2(IslandLayout.RelayPlateau.x, IslandLayout.RelayPlateau.z),
            };
            float[] radii = { 14f, 11f, 8f, 17f };
            for (int i = 0; i < points.Length; i++)
            {
                float dx = x - points[i].x;
                float dz = z - points[i].y;
                float radius = radii[i] + padding;
                if (dx * dx + dz * dz < radius * radius) return true;
            }
            return false;
        }

        // --------------------------------------------------------------- player

        private static void IntegrateCharacter(GameObject player)
        {
            Transform legacy = player.transform.Find("Avatar");
            if (legacy != null) UnityEngine.Object.DestroyImmediate(legacy.gameObject);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/CHR_Rowan_Phase5.prefab");
            if (prefab == null) throw new InvalidOperationException("Rowan prefab missing.");
            var avatar = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            avatar.name = "AVATAR_Rowan";
            avatar.transform.SetParent(player.transform, false);
            avatar.transform.localPosition = Vector3.zero;
            avatar.transform.localRotation = Quaternion.identity;
            Phase4AssetPipeline.SetLayerRecursive(avatar,
                Phase4AssetPipeline.LayerPlayer != 0 ? Phase4AssetPipeline.LayerPlayer : 10);

            var motor = player.GetComponent<ThirdPersonController>();
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.height = 1.72f;
                controller.radius = 0.30f;
                controller.center = new Vector3(0f, 0.86f, 0f);
                controller.stepOffset = 0.42f;
            }

            var rig = avatar.GetComponent<CharacterRigController>();
            Animator animator = avatar.GetComponentInChildren<Animator>(true);
            if (rig != null)
            {
                rig.Configure(motor, animator,
                    FindChild(avatar.transform, "GRIP_LeftHand"),
                    FindChild(avatar.transform, "GRIP_RightHand"),
                    FindChild(avatar.transform, "GRIP_TwoHands"));
            }

            ThirdPersonCameraRig cameraRig =
                UnityEngine.Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            if (cameraRig != null)
                cameraRig.Configure(player.transform, ~0, 4.6f, 1.58f);

            Debug.Log("[PHASE5] Rowan integrated: bones=" +
                      (animator != null && animator.avatar != null ? "avatar" : "no-avatar") +
                      " grips=" + (rig != null && rig.HasHandAnchors));
        }

        private static Transform FindChild(Transform root, string name)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child;
            return null;
        }

        // ----------------------------------------------------------------- clock

        private static IslandTimeOfDay BuildTimeOfDay()
        {
            Light sun = null;
            Light moon = null;
            foreach (Light light in UnityEngine.Object.FindObjectsByType<Light>())
            {
                if (light.type != LightType.Directional) continue;
                if (light.name.Contains("Fill")) moon = light;
                else if (sun == null) sun = light;
            }
            if (sun == null) throw new InvalidOperationException("Phase 4 sun missing.");

            var go = new GameObject("SYSTEM_TimeOfDay");
            var clock = go.AddComponent<IslandTimeOfDay>();
            clock.Configure(sun, moon, RenderSettings.skybox);
            Debug.Log("[PHASE5] Clock wired: sun=" + sun.name +
                      " moon=" + (moon != null ? moon.name : "none") +
                      " sky=" + (RenderSettings.skybox != null
                          ? RenderSettings.skybox.name : "none"));
            return clock;
        }

        // --------------------------------------------------------------- weather

        private static IslandWeather BuildWeather(GameObject player)
        {
            var go = new GameObject("SYSTEM_Weather");
            var weather = go.AddComponent<IslandWeather>();

            var rainGo = new GameObject("FX_Rain");
            rainGo.transform.SetParent(go.transform, false);
            var ps = rainGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 1.15f;
            main.startSpeed = 24f;
            main.startSize = 0.032f;
            main.startColor = new Color(0.66f, 0.76f, 0.88f, 0.38f);
            main.maxParticles = 7000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.9f;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(94f, 1f, 94f);
            var renderer = rainGo.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 8f;
            renderer.velocityScale = 0.16f;
            renderer.material = CreateRainMaterial();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            weather.ConfigureForScene(player.transform,
                LoadAudio("AMB_CoastalWind_Loop.wav"),
                LoadAudio("AMB_Rain_Loop.wav"), ps);
            Debug.Log("[PHASE5] Weather wired: rain particles=" + (ps != null));
            return weather;
        }

        private static Material CreateRainMaterial()
        {
            string path = MaterialRoot + "/P5_MAT_Rain.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            material = new Material(shader);
            material.name = "P5_MAT_Rain";
            material.SetColor("_BaseColor", new Color(0.68f, 0.78f, 0.90f, 0.34f));
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // -------------------------------------------------------------- ambience

        private static void BuildAmbience()
        {
            var go = new GameObject("SYSTEM_Ambience");
            var ambience = go.AddComponent<AmbienceDirector>();
            ambience.ConfigureClips(
                LoadAudio("AMB_DayJungle_Loop.wav"),
                LoadAudio("AMB_NightJungle_Loop.wav"),
                LoadAudio("AMB_CoastalWind_Loop.wav"),
                LoadAudio("AMB_Stream_Loop.wav"),
                LoadAudio("SFX_FrogChorus.wav"),
                LoadAudio("SFX_InsectSwarm.wav"),
                LoadAudio("AMB_Dread_Loop.wav"));
            ambience.SetAnchors(new Vector3(0f, 2f, -96f), new Vector3(0f, 3.2f, -46f));
        }

        private static AudioClip LoadAudio(string file)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "/" + file);
        }

        // -------------------------------------------------------------- wildlife

        private static WildlifeManager BuildWildlife(GameObject player, IslandTimeOfDay clock)
        {
            var root = new GameObject("WILDLIFE_Island");
            var manager = root.AddComponent<WildlifeManager>();
            manager.Configure(player.transform, clock);

            var groups = new[]
            {
                new WildlifeGroup { prefab = "ANI_ToqueMacaque_A", profile = "SPEC_ToqueMacaque_A",
                    centre = new Vector2(-72f, 8f), groups = 4, groupMin = 6, groupMax = 9,
                    radius = 24f, minHeight = 3f, maxHeight = 30f, maxSlope = 38f },
                new WildlifeGroup { prefab = "ANI_WildBoar_A", profile = "SPEC_WildBoar_A",
                    centre = new Vector2(-30f, -34f), groups = 4, groupMin = 3, groupMax = 5,
                    radius = 30f, minHeight = 1.2f, maxHeight = 24f, maxSlope = 32f },
                new WildlifeGroup { prefab = "ANI_AxisDeer_A", profile = "SPEC_AxisDeer_A",
                    centre = new Vector2(-30f, 4f), groups = 4, groupMin = 4, groupMax = 6,
                    radius = 34f, minHeight = 2.5f, maxHeight = 26f, maxSlope = 30f },
                new WildlifeGroup { prefab = "ANI_MonitorLizard_A", profile = "SPEC_MonitorLizard_A",
                    centre = new Vector2(0f, -46f), groups = 6, groupMin = 1, groupMax = 1,
                    radius = 18f, minHeight = 0.3f, maxHeight = 8f, maxSlope = 24f },
                new WildlifeGroup { prefab = "ANI_Junglefowl_A", profile = "SPEC_Junglefowl_A",
                    centre = new Vector2(-48f, -12f), groups = 8, groupMin = 2, groupMax = 4,
                    radius = 26f, minHeight = 1.5f, maxHeight = 24f, maxSlope = 34f },
                new WildlifeGroup { prefab = "ANI_GreyHornbill_A", profile = "SPEC_GreyHornbill_A",
                    centre = new Vector2(-64f, 16f), groups = 5, groupMin = 2, groupMax = 2,
                    radius = 30f, minHeight = 4f, maxHeight = 28f, maxSlope = 36f },
                new WildlifeGroup { prefab = "ANI_LandCrab_A", profile = "SPEC_LandCrab_A",
                    centre = new Vector2(8f, -78f), groups = 10, groupMin = 1, groupMax = 3,
                    radius = 20f, minHeight = 0.25f, maxHeight = 3.2f, maxSlope = 22f },
                new WildlifeGroup { prefab = "ANI_BirdwingButterfly_A",
                    profile = "SPEC_BirdwingButterfly_A",
                    centre = new Vector2(0f, -62f), groups = 12, groupMin = 1, groupMax = 3,
                    radius = 24f, minHeight = 0.8f, maxHeight = 9f, maxSlope = 26f },
            };

            int total = 0;
            foreach (WildlifeGroup group in groups)
                total += PlaceWildlifeGroup(root.transform, player, manager, group);
            manager.RegisterSceneAgents();
            Debug.Log("[PHASE5] Wildlife placed: " + total + " agents, species=" +
                      manager.SpeciesCount);
            return manager;
        }

        private static int PlaceWildlifeGroup(Transform root, GameObject player,
            WildlifeManager manager, WildlifeGroup group)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/" + group.prefab + ".prefab");
            var profile = AssetDatabase.LoadAssetAtPath<SpeciesProfile>(
                SpeciesRoot + "/" + group.profile + ".asset");
            if (prefab == null || profile == null)
            {
                Debug.LogWarning("[PHASE5] Missing wildlife asset " + group.prefab);
                return 0;
            }

            var container = new GameObject("WILDLIFE_" + group.prefab);
            container.transform.SetParent(root, false);
            var rng = new System.Random(group.prefab.GetHashCode() ^ 0x5F3759DF);
            int placed = 0;
            for (int g = 0; g < group.groups; g++)
            {
                int members = rng.Next(group.groupMin, group.groupMax + 1);
                Vector3 anchor = SampleGround(rng, group.centre, group.radius,
                    group.minHeight, group.maxHeight, group.maxSlope);
                for (int m = 0; m < members; m++)
                {
                    Vector3 point = SampleGround(rng,
                        new Vector2(anchor.x, anchor.z), profile.groupRadius * 0.55f,
                        group.minHeight, group.maxHeight, group.maxSlope);
                    if (Vector3.Distance(point, player.transform.position) < 14f) continue;
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                    instance.name = group.prefab + "_" + placed;
                    instance.transform.SetParent(container.transform, true);
                    float y = point.y;
                    if (profile.canFly) y += Mathf.Max(1.2f, profile.flightHeight);
                    instance.transform.position = new Vector3(point.x, y, point.z);
                    instance.transform.rotation = Quaternion.Euler(0f,
                        (float)rng.NextDouble() * 360f, 0f);
                    var agent = instance.GetComponent<WildlifeAgent>();
                    if (agent != null) agent.Configure(profile, manager, player.transform);
                    placed++;
                }
            }
            Debug.Log("[PHASE5] " + group.prefab + ": " + placed + " agents");
            return placed;
        }

        private static Vector3 SampleGround(System.Random rng, Vector2 centre, float radius,
            float minHeight, float maxHeight, float maxSlope)
        {
            for (int attempt = 0; attempt < 50; attempt++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float r = Mathf.Sqrt((float)rng.NextDouble()) * radius;
                float x = centre.x + Mathf.Cos(angle) * r;
                float z = centre.y + Mathf.Sin(angle) * r;
                float height = IslandLayout.Height(x, z);
                if (height < minHeight || height > maxHeight) continue;
                if (IslandLayout.SlopeDegrees(x, z) > maxSlope) continue;
                if (IslandLayout.IsClearing(x, z)) continue;
                return new Vector3(x, height, z);
            }
            float fallback = IslandLayout.Height(centre.x, centre.y);
            return new Vector3(centre.x, fallback, centre.y);
        }

        // ----------------------------------------------------------- horror zones

        private static void BuildHorrorZones(GameObject player)
        {
            VolumeProfile profile = CreateHorrorProfile();
            var root = new GameObject("SYSTEM_Horror");
            CreateZone(root.transform, profile, player, "DREAD_Hollows", "The Hollows",
                "Forest depression west of the trail; the first place the island sounds wrong.",
                new Vector2(-42f, -52f), 30f, 0.72f);
            CreateZone(root.transform, profile, player, "DREAD_MeridianAnnex", "Meridian Annex",
                "High eastern plateau; the old administration route watches the trail from above.",
                new Vector2(72f, 26f), 26f, 0.56f);
            CreateZone(root.transform, profile, player, "DREAD_LumenStation", "Lumen Station",
                "Relay plateau; the working installation is a small island of order.",
                new Vector2(22f, -14f), 15f, 0.34f);
            CreateZone(root.transform, profile, player, "DREAD_CormorantTower", "Cormorant Tower",
                "Coastal cliff approach; salt wind and a long drop.",
                new Vector2(78f, 18f), 22f, 0.62f);
            CreateZone(root.transform, profile, player, "DREAD_Throat", "The Throat",
                "Stream crossing; water disappears into stone below the bridge.",
                new Vector2(0f, -46f), 11f, 0.48f);
        }

        private static void CreateZone(Transform parent, VolumeProfile profile, GameObject player,
            string id, string canon, string note, Vector2 point, float radius, float dread)
        {
            float height = IslandLayout.Height(point.x, point.y);
            var go = new GameObject(id);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(point.x, height + 1.2f, point.y);

            var volumeGo = new GameObject("VOL_" + id);
            volumeGo.transform.SetParent(go.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = false;
            volume.priority = 20f;
            volume.sharedProfile = profile;

            // URP skips a non-global Volume with no collider. The trigger sphere
            // is what makes the local dread grade actually apply around the zone.
            var trigger = volumeGo.AddComponent<SphereCollider>();
            trigger.radius = radius;
            trigger.isTrigger = true;

            var zone = go.AddComponent<HorrorAtmosphereZone>();
            zone.Configure(id, canon, note, radius, dread, volume, player.transform);
        }

        private static VolumeProfile CreateHorrorProfile()
        {
            Directory.CreateDirectory(Path.Combine(
                "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/UnityProject",
                VolumeRoot));
            string path = VolumeRoot + "/Phase5_HorrorProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            Vignette vignette = AddVolumeComponent<Vignette>(profile);
            vignette.intensity.Override(0.42f);
            vignette.smoothness.Override(0.55f);
            ColorAdjustments color = AddVolumeComponent<ColorAdjustments>(profile);
            color.postExposure.Override(-0.32f);
            color.contrast.Override(14f);
            color.saturation.Override(-24f);
            color.colorFilter.Override(new Color(0.84f, 0.90f, 0.94f));
            FilmGrain grain = AddVolumeComponent<FilmGrain>(profile);
            grain.intensity.Override(0.52f);
            grain.response.Override(0.78f);
            grain.type.Override(FilmGrainLookup.Medium3);
            ChromaticAberration aberration = AddVolumeComponent<ChromaticAberration>(profile);
            aberration.intensity.Override(0.16f);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static T AddVolumeComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T component = profile.components.OfType<T>().FirstOrDefault();
            if (component != null) return component;
            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        /// <summary>
        /// Opens the authored Phase 5 scene in the interactive editor for the
        /// final visual verification pass. Used by the GUI evidence capture.
        /// </summary>
        [MenuItem("LAST SIGNAL/Phase 5 - Open Island Scene")]
        public static void OpenIslandScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[PHASE5] Opened " + ScenePath);
        }
    }
}

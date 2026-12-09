using System;
using System.Collections.Generic;
using System.IO;
using LastSignal.Game;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Builds the Phase 6 island as a separate scene copied from the frozen
    /// Phase 5 scene. It adds the survival, inventory, mission, survey, save,
    /// UI and wildlife-link systems, the canon dune shelter and camp storage,
    /// the wreck evidence set, gatherable resources and local hazards. Phase 5
    /// is never opened for writing; a rebuild always starts from its bytes.
    /// </summary>
    public static class Phase6IslandBuilder
    {
        public const string Phase5ScenePath = "Assets/_Project/Scenes/Island_Phase5.unity";
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        public const string ContentFolder = "Assets/_Project/Data/Items";
        public const string CatalogPath = ContentFolder + "/Phase6ContentCatalog.asset";
        public const string MaterialFolder = "Assets/_Project/Art/Phase6/Materials";

        private static Material timber;
        private static Material darkTimber;
        private static Material rust;
        private static Material cloth;
        private static Material canvas;
        private static Material stone;
        private static Material sand;
        private static Material water;
        private static Material leaf;
        private static Material fruit;
        private static Material shell;
        private static Material charcoal;
        private static Material metal;
        private static Material plastic;

        private static Phase6ContentCatalog catalog;
        private static Transform checkpointStart;

        [MenuItem("LAST SIGNAL/Phase 6 - Build Island Scene")]
        public static void BuildFromScratch()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Phase5ScenePath) == null)
                throw new InvalidOperationException("Phase 5 scene is missing: " + Phase5ScenePath);

            EnsureFolder(ContentFolder);
            EnsureFolder(MaterialFolder);
            catalog = EnsureCatalog();
            LoadMaterials();
            CopyScene();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject player = GameObject.Find("PLAYER_Island");
            if (player == null) throw new InvalidOperationException("Phase 5 player missing.");

            IslandTimeOfDay clock = UnityEngine.Object.FindAnyObjectByType<IslandTimeOfDay>();
            IslandWeather weather = UnityEngine.Object.FindAnyObjectByType<IslandWeather>();
            ThirdPersonCameraRig cameraRig =
                UnityEngine.Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            ThirdPersonController motor = player.GetComponent<ThirdPersonController>();
            if (motor == null) throw new InvalidOperationException("Player controller missing.");

            // Phase 5's autosave would overwrite the richer Phase 6 payload.
            PlayerAutoSave legacy = player.GetComponent<PlayerAutoSave>();
            if (legacy != null) legacy.enabled = false;

            checkpointStart = new GameObject("P6_CHECKPOINT_Start").transform;
            checkpointStart.position = IslandLayout.Spawn + Vector3.up * 0.2f;

            PlayerInventory inventory = player.AddComponent<PlayerInventory>();
            inventory.Configure(catalog);
            PlayerSurvival survival = player.AddComponent<PlayerSurvival>();
            survival.Configure(motor, inventory, clock, weather, cameraRig, checkpointStart);

            var linkObject = new GameObject("P6_WildlifeLink");
            linkObject.transform.SetParent(player.transform, false);
            linkObject.AddComponent<WildlifePlayerLink>();

            JournalService journal = new GameObject("SYSTEM_Journal")
                .AddComponent<JournalService>();

            CampaignStateService campaign = new GameObject("SYSTEM_Campaign")
                .AddComponent<CampaignStateService>();

            var missionObject = new GameObject("SYSTEM_Missions");
            MissionService missions = missionObject.AddComponent<MissionService>();
            missions.Configure(inventory, survival);

            MultitoolService multitool = player.AddComponent<MultitoolService>();
            GameObject toolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Phase7AToolBuilder.PrefabPath);
            MultitoolView toolView = null;
            if (toolPrefab != null)
            {
                GameObject toolInstance = (GameObject)PrefabUtility.InstantiatePrefab(
                    toolPrefab, cameraRig.transform);
                toolInstance.name = "P7A_MultitoolView";
                toolInstance.transform.localPosition = Vector3.zero;
                toolInstance.transform.localRotation = Quaternion.identity;
                toolView = toolInstance.GetComponent<MultitoolView>();
            }
            else
            {
                Debug.LogWarning("[PHASE7A] Multitool prefab missing; build it before the scene.");
            }
            multitool.Configure(inventory, toolView, cameraRig.GetComponent<Camera>());

            var mapObject = new GameObject("SYSTEM_Map");
            WorldMapService map = mapObject.AddComponent<WorldMapService>();
            map.Configure(player.transform, missions);

            var saveObject = new GameObject("SYSTEM_Save");
            Phase6SaveController save = saveObject.AddComponent<Phase6SaveController>();
            save.Configure(motor, inventory, survival, cameraRig, legacy,
                missions, journal, map, clock, weather, campaign, multitool);

            var uiObject = new GameObject("SYSTEM_Phase6UI");
            uiObject.AddComponent<Phase6UI>();

            BuildDuneShelter();
            BuildCampStation();
            BuildWreckEvidence();
            BuildMultitoolTargets();
            BuildResourceNodes();
            BuildHazardVolumes();
            ClearEncounterVegetation();
            Phase7AB3Wiring.Apply();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Phase4IslandBuilder.AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[PHASE6] Scene written to " + ScenePath +
                      " | items=" + catalog.items.Count +
                      " | recipes=" + catalog.recipes.Count +
                      " | journal=" + (journal != null) +
                      " | map=" + (map != null) +
                      " | missions=" + (missions != null));
        }

        // --------------------------------------------------------------- assets

        private static Phase6ContentCatalog EnsureCatalog()
        {
            var asset = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(CatalogPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<Phase6ContentCatalog>();
                asset.name = "Phase6ContentCatalog";
                AssetDatabase.CreateAsset(asset, CatalogPath);
            }
            asset.items = Phase6Content.BuildItems();
            asset.recipes = Phase6Content.BuildRecipes();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static void CopyScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                AssetDatabase.DeleteAsset(ScenePath);
            if (!AssetDatabase.CopyAsset(Phase5ScenePath, ScenePath))
                throw new InvalidOperationException("Could not copy Phase 5 scene to Phase 6.");
            AssetDatabase.ImportAsset(ScenePath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }

        private static void LoadMaterials()
        {
            timber = Material("P6_Timber", new Color(0.38f, 0.27f, 0.17f), 0.18f);
            darkTimber = Material("P6_DarkTimber", new Color(0.22f, 0.16f, 0.11f), 0.14f);
            rust = Material("P6_RustMetal", new Color(0.43f, 0.26f, 0.15f), 0.28f, 0.35f);
            cloth = Material("P6_Cloth", new Color(0.66f, 0.61f, 0.50f), 0.08f);
            canvas = Material("P6_Canvas", new Color(0.34f, 0.39f, 0.31f), 0.06f);
            stone = Material("P6_Stone", new Color(0.34f, 0.36f, 0.34f), 0.18f);
            sand = Material("P6_Sand", new Color(0.72f, 0.65f, 0.50f), 0.05f);
            water = Material("P6_Water", new Color(0.25f, 0.46f, 0.48f), 0.55f);
            leaf = Material("P6_Leaf", new Color(0.24f, 0.39f, 0.19f), 0.06f);
            fruit = Material("P6_Fruit", new Color(0.71f, 0.39f, 0.14f), 0.22f);
            shell = Material("P6_Shell", new Color(0.78f, 0.70f, 0.58f), 0.36f);
            charcoal = Material("P6_Charcoal", new Color(0.09f, 0.09f, 0.09f), 0.08f);
            metal = Material("P6_Metal", new Color(0.48f, 0.51f, 0.52f), 0.52f, 0.7f);
            plastic = Material("P6_Plastic", new Color(0.56f, 0.62f, 0.58f), 0.32f);
        }

        private static Material Material(string name, Color color, float smoothness,
            float metallic = 0f)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.color = color;
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        // ----------------------------------------------------------- undergrowth

        /// <summary>
        /// Removes the Phase 4 detail clumps that Phase 5 scatter places inside the
        /// new built structures. Trees and rocks are left alone; only grass, ferns
        /// and bushes are cleared so the shelter floor, camp bench, storage and
        /// wreck evidence read cleanly and do not have foliage through their floors.
        /// </summary>
        private static void ClearEncounterVegetation()
        {
            var clearings = new[]
            {
                new Vector3(-13f, 0f, -72f),   // dune shelter
                new Vector3(-2.4f, 0f, -55.9f),// camp station and bench
                new Vector3(8.5f, 0f, -58f),   // stilt hut
                new Vector3(-1.4f, 0f, -84.4f),// wreck evidence
                new Vector3(0f, 0f, -46f),     // bridge landing
            };
            float[] radii = { 5.6f, 7.2f, 4.8f, 8.0f, 6.4f };

            int removed = 0;
            var all = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go == null) continue;
                string name = go.name;
                bool detail = name.StartsWith("VEG_GrassClump") ||
                              name.StartsWith("VEG_Fern") ||
                              name.StartsWith("VEG_Bush");
                if (!detail) continue;

                Vector3 p = go.transform.position;
                for (int c = 0; c < clearings.Length; c++)
                {
                    float dx = p.x - clearings[c].x;
                    float dz = p.z - clearings[c].z;
                    if (dx * dx + dz * dz < radii[c] * radii[c])
                    {
                        UnityEngine.Object.DestroyImmediate(go);
                        removed++;
                        break;
                    }
                }
            }
            Debug.Log("[PHASE6] Undergrowth cleared from built sites: " + removed);
        }

        // -------------------------------------------------------------- shelter

        private static void BuildDuneShelter()
        {
            const float x = -13f;
            const float z = -72f;
            float ground = IslandLayout.Height(x, z);
            var root = new GameObject("P6_SHELTER_Dune");
            root.transform.position = new Vector3(x, ground, z);
            root.transform.rotation = Quaternion.Euler(0f, 14f, 0f);

            Part(root.transform, "Foundation", PrimitiveType.Cube,
                new Vector3(0f, 0.08f, 0f), new Vector3(5.6f, 0.16f, 4.4f), stone);
            Part(root.transform, "Floor", PrimitiveType.Cube,
                new Vector3(0f, 0.18f, 0f), new Vector3(5.2f, 0.08f, 4.0f), darkTimber);
            Part(root.transform, "BackWall", PrimitiveType.Cube,
                new Vector3(0f, 1.15f, -1.95f), new Vector3(5.2f, 2.2f, 0.16f), timber);
            Part(root.transform, "SideWallL", PrimitiveType.Cube,
                new Vector3(-2.55f, 1.05f, -0.1f), new Vector3(0.16f, 1.9f, 3.8f),
                darkTimber);
            Part(root.transform, "SideWallR", PrimitiveType.Cube,
                new Vector3(2.55f, 1.05f, -0.1f), new Vector3(0.16f, 1.9f, 3.8f),
                darkTimber);
            Part(root.transform, "Roof", PrimitiveType.Cube,
                new Vector3(0f, 2.12f, -0.1f), new Vector3(5.9f, 0.18f, 4.6f), rust,
                rotation: Quaternion.Euler(-7f, 0f, 0f));
            Part(root.transform, "RoofPatch", PrimitiveType.Cube,
                new Vector3(1.1f, 2.28f, 0.5f), new Vector3(2.1f, 0.06f, 1.5f), canvas,
                rotation: Quaternion.Euler(-7f, 0f, 0f));
            Part(root.transform, "Lintel", PrimitiveType.Cube,
                new Vector3(0f, 1.82f, 1.96f), new Vector3(5.5f, 0.26f, 0.24f), timber);
            Part(root.transform, "PostL", PrimitiveType.Cube,
                new Vector3(-2.55f, 0.95f, 1.9f), new Vector3(0.18f, 1.8f, 0.18f), timber);
            Part(root.transform, "PostR", PrimitiveType.Cube,
                new Vector3(2.55f, 0.95f, 1.9f), new Vector3(0.18f, 1.8f, 0.18f), timber);

            var bedroll = Part(root.transform, "Bedroll", PrimitiveType.Cube,
                new Vector3(-1.45f, 0.27f, -1.05f), new Vector3(1.9f, 0.14f, 0.85f), canvas);
            var bedCollider = bedroll.AddComponent<BoxCollider>();
            bedCollider.isTrigger = true;
            bedCollider.center = Vector3.zero;
            var shelter = bedroll.AddComponent<ShelterPoint>();
            Transform sleepAnchor = new GameObject("P6_SleepAnchor").transform;
            sleepAnchor.SetParent(root.transform, false);
            sleepAnchor.localPosition = new Vector3(-1.4f, 0.24f, -0.9f);
            shelter.ConfigureShelter("the dune shelter", sleepAnchor);
            shelter.Configure("the dune shelter", "Rest", 3f, 0f, 3);

            var zone = new GameObject("P6_ShelterZone");
            zone.transform.SetParent(root.transform, false);
            zone.transform.localPosition = new Vector3(0f, 1f, -0.1f);
            var zoneCollider = zone.AddComponent<BoxCollider>();
            zoneCollider.isTrigger = true;
            zoneCollider.size = new Vector3(4.7f, 2.1f, 3.5f);
            zone.AddComponent<ShelterZone>();

            var lintel = Part(root.transform, "LintelCarving", PrimitiveType.Cube,
                new Vector3(0f, 1.82f, 2.09f), new Vector3(1.9f, 0.22f, 0.03f), charcoal);
            // Readable mark: a wave and three vertical lines, as described in the
            // lore entry, so the inspectable lintel is legible in-world and in
            // evidence captures rather than an unmarked dark plate. The marks live
            // on an unscaled root because the lintel cube itself is non-uniformly
            // scaled (children of it would inherit that scale and distort).
            var marks = new GameObject("LintelMarks");
            marks.transform.SetParent(root.transform, false);
            marks.transform.localPosition = new Vector3(0f, 1.82f, 2.12f);
            Part(marks.transform, "WaveA", PrimitiveType.Cube,
                new Vector3(-0.62f, 0.005f, 0f), new Vector3(0.11f, 0.028f, 0.02f),
                shell, rotation: Quaternion.Euler(0f, 0f, 30f));
            Part(marks.transform, "WaveB", PrimitiveType.Cube,
                new Vector3(-0.54f, 0.035f, 0f), new Vector3(0.11f, 0.028f, 0.02f),
                shell, rotation: Quaternion.Euler(0f, 0f, -30f));
            Part(marks.transform, "WaveC", PrimitiveType.Cube,
                new Vector3(-0.46f, 0.005f, 0f), new Vector3(0.11f, 0.028f, 0.02f),
                shell, rotation: Quaternion.Euler(0f, 0f, 30f));
            for (int i = 0; i < 3; i++)
                Part(marks.transform, "Line" + (i + 1), PrimitiveType.Cube,
                    new Vector3(-0.22f + i * 0.2f, 0f, 0f),
                    new Vector3(0.035f, 0.15f, 0.02f), shell);
            var lintelCollider = lintel.AddComponent<BoxCollider>();
            lintelCollider.isTrigger = true;
            var lore = lintel.AddComponent<LoreInspectable>();
            lore.ConfigureLore("tide_keeper_lintel", "Tide Keeper lintel",
                "A wave and three vertical lines cut into the lintel. The same mark is " +
                "scratched into the wreck's cargo pod: a survey marker older than the camp.",
                "lore:tide_keeper");

            var props = new GameObject("P6_ShelterProps");
            props.transform.SetParent(root.transform, false);
            Part(props.transform, "Crate", PrimitiveType.Cube,
                new Vector3(1.75f, 0.48f, -1.2f), new Vector3(0.7f, 0.55f, 0.6f), timber);
            Part(props.transform, "CrateLid", PrimitiveType.Cube,
                new Vector3(1.75f, 0.8f, -1.2f), new Vector3(0.76f, 0.08f, 0.66f), rust);
            Part(props.transform, "FireRing", PrimitiveType.Cylinder,
                new Vector3(2.9f, 0.33f, 2.6f), new Vector3(0.9f, 0.12f, 0.9f), stone);
            Part(props.transform, "Fire", PrimitiveType.Cylinder,
                new Vector3(2.9f, 0.48f, 2.6f), new Vector3(0.45f, 0.05f, 0.45f),
                new Color(0.88f, 0.32f, 0.12f));
        }

        // ----------------------------------------------------------------- camp

        private static void BuildCampStation()
        {
            var root = new GameObject("P6_CAMP_Station");
            float hx = -2.4f;
            float hz = -55.9f;
            root.transform.position = new Vector3(hx, IslandLayout.Height(hx, hz), hz);
            root.transform.rotation = Quaternion.Euler(0f, -18f, 0f);

            // Keep the crate's base on the ground rather than centring it on the
            // terrain surface (which buried the lower half at this slope).
            var crate = Part(root.transform, "StorageCrate", PrimitiveType.Cube,
                new Vector3(0f, 0.36f, 0f), new Vector3(1.0f, 0.72f, 0.72f), timber);
            Part(crate.transform, "BandL", PrimitiveType.Cube,
                new Vector3(-0.34f, 0f, 0f), new Vector3(0.06f, 0.78f, 0.78f), rust);
            Part(crate.transform, "BandR", PrimitiveType.Cube,
                new Vector3(0.34f, 0f, 0f), new Vector3(0.06f, 0.78f, 0.78f), rust);
            var crateCollider = crate.AddComponent<BoxCollider>();
            crateCollider.isTrigger = true;
            var storage = crate.AddComponent<StorageContainer>();
            storage.ConfigureStorage("camp_storage");
            storage.Configure("camp storage", "Open", 2.8f, 0f, 1);

            var bench = new GameObject("P6_CRAFT_Bench");
            bench.transform.SetParent(root.transform, false);
            bench.transform.localPosition = new Vector3(5.4f, 0f, 0.8f);
            bench.transform.localRotation = Quaternion.Euler(0f, 24f, 0f);
            Part(bench.transform, "Top", PrimitiveType.Cube,
                new Vector3(0f, 0.78f, 0f), new Vector3(2.2f, 0.12f, 0.85f), timber);
            Part(bench.transform, "LegL", PrimitiveType.Cube,
                new Vector3(-0.85f, 0.38f, 0f), new Vector3(0.14f, 0.76f, 0.7f), darkTimber);
            Part(bench.transform, "LegR", PrimitiveType.Cube,
                new Vector3(0.85f, 0.38f, 0f), new Vector3(0.14f, 0.76f, 0.7f), darkTimber);
            Part(bench.transform, "Vise", PrimitiveType.Cube,
                new Vector3(-0.66f, 0.9f, 0.2f), new Vector3(0.28f, 0.16f, 0.24f), metal);
            Part(bench.transform, "Tools", PrimitiveType.Cube,
                new Vector3(0.55f, 0.9f, -0.18f), new Vector3(0.55f, 0.08f, 0.28f), metal);
            var benchCollider = bench.AddComponent<BoxCollider>();
            benchCollider.center = new Vector3(0f, 0.5f, 0f);
            benchCollider.size = new Vector3(2.3f, 1.0f, 1.0f);
            benchCollider.isTrigger = true;
            var station = bench.AddComponent<CraftingStation>();
            station.ConfigureStation(CraftStation.CampBench, "Tideline workbench");
            station.Configure("Tideline workbench", "Craft", 2.8f, 0f, 1);

            AddPickup("camp_map", new Vector3(1.2f, 1.12f, -0.1f),
                Quaternion.Euler(0f, 18f, 0f), root.transform);
        }

        // ---------------------------------------------------------------- wreck

        private static void BuildWreckEvidence()
        {
            var root = new GameObject("P6_WRECK_Evidence");
            root.transform.position = new Vector3(-1.4f, 0f, -84.4f);

            Part(root.transform, "Fuselage", PrimitiveType.Cube,
                new Vector3(-4.3f, 0.9f, -0.8f), new Vector3(5.0f, 1.7f, 2.2f), rust,
                rotation: Quaternion.Euler(0f, 18f, 12f));
            Part(root.transform, "WingPanel", PrimitiveType.Cube,
                new Vector3(3.2f, 0.45f, -1.4f), new Vector3(4.4f, 0.12f, 1.7f), metal,
                rotation: Quaternion.Euler(4f, -24f, 7f));
            Part(root.transform, "Tail", PrimitiveType.Cube,
                new Vector3(-6.2f, 1.6f, 2.1f), new Vector3(2.2f, 2.6f, 0.16f), rust,
                rotation: Quaternion.Euler(0f, 33f, 8f));
            Part(root.transform, "DebrisA", PrimitiveType.Cube,
                new Vector3(1.1f, 0.18f, 1.6f), new Vector3(1.2f, 0.1f, 0.6f), metal,
                rotation: Quaternion.Euler(0f, 37f, 0f));
            Part(root.transform, "DebrisB", PrimitiveType.Cube,
                new Vector3(-2.1f, 0.15f, 2.8f), new Vector3(1.6f, 0.08f, 0.5f), rust,
                rotation: Quaternion.Euler(0f, -22f, 0f));

            var pod = Part(root.transform, "CargoPod", PrimitiveType.Cube,
                new Vector3(4.0f, 0.72f, 2.3f), new Vector3(2.2f, 1.35f, 1.5f), rust,
                rotation: Quaternion.Euler(0f, -14f, 0f));
            Part(pod.transform, "PodBand", PrimitiveType.Cube,
                new Vector3(0f, 0.1f, 0f), new Vector3(2.3f, 0.12f, 1.6f), metal);
            var podCollider = pod.AddComponent<BoxCollider>();
            podCollider.isTrigger = true;
            var podEvent = pod.AddComponent<MissionEventInteractable>();
            podEvent.ConfigureEvent("wreck:cargo", "cargo pod", "Open", "wreck_cargo",
                "Cargo pod",
                "The pod is jammed but not locked. Inside: a sealed survey case, a coil of " +
                "cable and the same wave-and-three-lines mark cut into the lid.");

            var recorder = Part(root.transform, "CockpitRecorder", PrimitiveType.Cube,
                new Vector3(-2.7f, 0.42f, 0.7f), new Vector3(0.55f, 0.4f, 0.35f), plastic);
            Part(recorder.transform, "Screen", PrimitiveType.Cube,
                new Vector3(0f, 0.06f, 0.18f), new Vector3(0.3f, 0.16f, 0.02f), metal);
            var recorderCollider = recorder.AddComponent<BoxCollider>();
            recorderCollider.isTrigger = true;
            var recorderEvent = recorder.AddComponent<MissionEventInteractable>();
            recorderEvent.ConfigureEvent("wreck:recorder", "cockpit recorder", "Inspect",
                "wreck_recorder", "Cockpit recorder",
                "The recorder has no power. Two diversion requests are logged before the " +
                "final descent, and the cargo manifest lists a pod that is not on the plan.");

            AddPickup("safety_card", new Vector3(1.4f, 0.08f, 1.1f),
                Quaternion.Euler(76f, 22f, 0f), root.transform);
            AddPickup("multitool", new Vector3(-1.8f, 0.06f, -0.6f),
                Quaternion.Euler(0f, 41f, 0f), root.transform);
            AddPickup("emergency_flare", new Vector3(-0.3f, 0.06f, -1.9f),
                Quaternion.Euler(0f, -11f, 0f), root.transform);
            AddPickup("tidewatch", new Vector3(2.2f, 0.08f, -0.1f),
                Quaternion.Euler(0f, 64f, 0f), root.transform);
            AddPickup("flight_log", new Vector3(-3.9f, 0.08f, 1.5f),
                Quaternion.Euler(8f, -31f, 0f), root.transform);
            AddPickup("beacon", new Vector3(5.8f, 0.08f, -0.9f),
                Quaternion.Euler(0f, 9f, 0f), root.transform);
            AddPickup("first_aid_kit", new Vector3(0.8f, 0.08f, 2.7f),
                Quaternion.Euler(0f, -38f, 0f), root.transform);
        }

        // ------------------------------------------------------- multitool

        /// <summary>
        /// Three canon multitool targets plus one sheet-metal plate that must
        /// refuse the tool. They are ordinary interactables, so the existing
        /// sensor, prompt HUD and mission event bridge drive them.
        /// </summary>
        private static void BuildMultitoolTargets()
        {
            var root = new GameObject("P7A_MULTITOOL_TARGETS");
            root.transform.position = new Vector3(-1.4f, 0f, -84.4f);

            GameObject pryPanel = Part(root.transform, "P7A_Tool_PryPanel",
                PrimitiveType.Cube, new Vector3(0.6f, 1.2f, 2.4f),
                new Vector3(0.8f, 0.7f, 0.12f), rust,
                rotation: Quaternion.Euler(0f, 18f, 0f));
            AddToolTarget(pryPanel, "jammed_cockpit_panel", "jammed cockpit panel",
                MultitoolFunction.Pry, ToolTargetMaterial.Wood, 6f, "wreck:panel",
                "The jammed cockpit panel gives way.");

            GameObject cable = Part(root.transform, "P7A_Tool_Cable",
                PrimitiveType.Cube, new Vector3(2.4f, 0.8f, 1.6f),
                new Vector3(1.4f, 0.08f, 0.08f), metal,
                rotation: Quaternion.Euler(0f, -24f, 0f));
            AddToolTarget(cable, "cockpit_cable", "cockpit cable",
                MultitoolFunction.Cut, ToolTargetMaterial.Cable, 5f, "wreck:cable",
                "The cable is cut cleanly.");

            GameObject screwPanel = Part(root.transform, "P7A_Tool_ScrewPanel",
                PrimitiveType.Cube, new Vector3(-2.2f, 1.0f, 1.8f),
                new Vector3(0.5f, 0.5f, 0.08f), plastic,
                rotation: Quaternion.Euler(0f, 30f, 0f));
            AddToolTarget(screwPanel, "access_panel_screws", "access panel screws",
                MultitoolFunction.Screw, ToolTargetMaterial.Fastener, 4f,
                "wreck:access_panel", "The access panel comes free.");

            GameObject hullPlate = Part(root.transform, "P7A_Tool_HullPlate",
                PrimitiveType.Cube, new Vector3(1.5f, 1.4f, -0.6f),
                new Vector3(1.0f, 0.8f, 0.08f), metal,
                rotation: Quaternion.Euler(0f, -8f, 0f));
            AddToolTarget(hullPlate, "hull_plate", "hull plate",
                MultitoolFunction.Pry, ToolTargetMaterial.MetalPlate, 5f,
                "wreck:hull_plate", "");
        }

        private static void AddToolTarget(GameObject go, string id, string displayName,
            MultitoolFunction function, ToolTargetMaterial material, float wear,
            string eventKey, string successMessage)
        {
            var collider = go.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            var target = go.AddComponent<MultitoolTarget>();
            target.ConfigureTarget(id, displayName, function, material, wear, eventKey,
                successMessage);
        }

        private static void AddPickup(string itemId, Vector3 localPosition, Quaternion rotation,
            Transform parent)
        {
            var root = new GameObject("P6_PICKUP_" + itemId);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;
            root.transform.localRotation = rotation;
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.16f, 0f);
            collider.size = new Vector3(0.56f, 0.4f, 0.56f);
            collider.isTrigger = true;
            var pickup = root.AddComponent<ItemPickup>();
            pickup.ConfigurePickup(itemId, 1);
            BuildPickupVisual(root.transform, itemId);
        }

        private static void BuildPickupVisual(Transform root, string itemId)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            Color tint = item != null ? item.iconColor : Color.gray;
            var visual = new GameObject("Visual").transform;
            visual.SetParent(root, false);

            switch (itemId)
            {
                case "safety_card":
                    Part(visual, "Card", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f),
                        new Vector3(0.38f, 0.015f, 0.26f), canvas);
                    Part(visual, "Tape", PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f),
                        new Vector3(0.08f, 0.018f, 0.27f), rust);
                    break;
                case "multitool":
                    Part(visual, "Body", PrimitiveType.Cube, new Vector3(0f, 0.06f, 0f),
                        new Vector3(0.42f, 0.06f, 0.12f), metal);
                    Part(visual, "Handle", PrimitiveType.Cube, new Vector3(-0.24f, 0.06f, 0f),
                        new Vector3(0.2f, 0.08f, 0.14f), rust);
                    break;
                case "emergency_flare":
                    Part(visual, "Flare", PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 0f),
                        new Vector3(0.09f, 0.26f, 0.09f), rust);
                    Part(visual, "Cap", PrimitiveType.Cylinder, new Vector3(0f, 0.36f, 0f),
                        new Vector3(0.1f, 0.03f, 0.1f), metal);
                    break;
                case "tidewatch":
                    Part(visual, "Body", PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f),
                        new Vector3(0.34f, 0.18f, 0.42f), charcoal);
                    Part(visual, "Screen", PrimitiveType.Cube, new Vector3(0f, 0.11f, 0.215f),
                        new Vector3(0.25f, 0.1f, 0.02f), Emissive("P6_Screen",
                            new Color(0.40f, 0.82f, 0.77f)));
                    break;
                case "flight_log":
                    Part(visual, "Book", PrimitiveType.Cube, new Vector3(0f, 0.05f, 0f),
                        new Vector3(0.34f, 0.1f, 0.46f), tint);
                    Part(visual, "Pages", PrimitiveType.Cube, new Vector3(0.02f, 0.06f, 0f),
                        new Vector3(0.3f, 0.09f, 0.42f), canvas);
                    break;
                case "beacon":
                    Part(visual, "Case", PrimitiveType.Cube, new Vector3(0f, 0.14f, 0f),
                        new Vector3(0.5f, 0.28f, 0.38f), tint);
                    Part(visual, "Antenna", PrimitiveType.Cylinder, new Vector3(0.2f, 0.5f, 0f),
                        new Vector3(0.04f, 0.35f, 0.04f), metal);
                    break;
                case "first_aid_kit":
                    Part(visual, "Case", PrimitiveType.Cube, new Vector3(0f, 0.12f, 0f),
                        new Vector3(0.5f, 0.24f, 0.4f), canvas);
                    Part(visual, "CrossA", PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f),
                        new Vector3(0.22f, 0.02f, 0.06f), Emissive("P6_RedCross",
                            new Color(0.72f, 0.12f, 0.10f)));
                    Part(visual, "CrossB", PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f),
                        new Vector3(0.06f, 0.02f, 0.22f), Emissive("P6_RedCross",
                            new Color(0.72f, 0.12f, 0.10f)));
                    break;
                case "camp_map":
                    Part(visual, "Paper", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f),
                        new Vector3(0.44f, 0.015f, 0.32f), canvas);
                    Part(visual, "Mark", PrimitiveType.Cube, new Vector3(0.06f, 0.03f, 0.02f),
                        new Vector3(0.18f, 0.016f, 0.04f), rust,
                        rotation: Quaternion.Euler(0f, 24f, 0f));
                    break;
                default:
                    Part(visual, "Token", PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f),
                        new Vector3(0.3f, 0.16f, 0.3f), MaterialFor(tint, itemId));
                    break;
            }
        }

        private static Material MaterialFor(Color tint, string itemId)
        {
            string key = "P6_Item_" + itemId;
            string path = MaterialFolder + "/" + key + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = key };
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = tint;
            material.SetColor("_BaseColor", tint);
            material.SetFloat("_Smoothness", 0.3f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Emissive(string name, Color color)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            material.SetColor("_BaseColor", color);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.75f);
            EditorUtility.SetDirty(material);
            return material;
        }

        // ------------------------------------------------------------- resources

        private static void BuildResourceNodes()
        {
            AddNode("timber_wreck", "timber", 2, 3, 0.4f, -74.5f);
            AddNode("timber_wreck_b", "timber", 2, 2, 14.5f, -83.5f);
            AddNode("timber_dune", "timber", 1, 3, -17.5f, -69.5f);
            AddNode("timber_forest", "timber", 2, 4, -38.5f, -20.5f);
            AddNode("timber_camp", "timber", 1, 3, -7.5f, -63.5f);
            AddNode("cloth_wreck", "cloth", 1, 3, 2.0f, -70.5f);
            AddNode("cloth_dune", "cloth", 1, 2, -10.5f, -60.5f);
            AddNode("cloth_camp", "cloth", 1, 3, 5.4f, -55.0f);
            AddNode("scrap_wreck", "scrap", 1, 3, -4.5f, -80.5f);
            AddNode("scrap_wreck_b", "scrap", 1, 2, 5.0f, -87.0f);
            AddNode("scrap_east", "scrap", 1, 2, 12.5f, -72.5f);
            AddNode("container_wreck", "container", 1, 2, 18.0f, -77.0f);
            AddNode("charcoal_wreck", "charcoal", 1, 2, -16.0f, -74.0f);
            AddNode("charcoal_camp", "charcoal", 1, 3, -5.5f, -61.0f);
            AddNode("sand_beach_a", "sand", 2, 4, 8.0f, -76.0f);
            AddNode("sand_beach_b", "sand", 2, 4, -18.0f, -79.0f);
            AddNode("sand_stream", "sand", 1, 3, 4.5f, -42.0f);
            AddNode("shellfish_a", "shellfish", 1, 3, 12.0f, -80.0f);
            AddNode("shellfish_b", "shellfish", 1, 2, -9.0f, -86.0f);
            AddNode("shellfish_c", "shellfish", 1, 3, -24.0f, -64.0f);
            AddNode("roots_a", "edible_roots", 1, 3, -28.0f, -30.0f);
            AddNode("roots_b", "edible_roots", 1, 3, -44.0f, -16.0f);
            AddNode("fruit_a", "fruit", 1, 4, -36.0f, -12.0f);
            AddNode("fruit_b", "fruit", 1, 3, -52.0f, 4.0f);
            AddNode("cordage_a", "cordage", 1, 3, -46.0f, -4.0f);
            AddNode("cordage_b", "cordage", 1, 2, -58.0f, 10.0f);
            AddNode("cordage_dune", "cordage", 1, 2, -9.0f, -73.0f);
            AddNode("water_stream_a", "untreated_water", 1, 4, 7.0f, -45.0f);
            AddNode("water_stream_b", "untreated_water", 1, 4, -6.0f, -47.0f);
        }

        private static void AddNode(string id, string itemId, int amount, int yields,
            float x, float z)
        {
            float height = IslandLayout.Height(x, z);
            var root = new GameObject("P6_RES_" + id);
            root.transform.position = new Vector3(x, height, z);
            root.transform.rotation = Quaternion.Euler(0f, (x * 37f + z * 13f) % 360f, 0f);
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.4f, 0f);
            collider.size = new Vector3(1.0f, 0.85f, 1.0f);
            collider.isTrigger = true;
            var node = root.AddComponent<ResourceNode>();
            ItemDefinition item = Phase6Content.GetItem(itemId);
            node.ConfigureNode("P6_" + id, itemId, amount, yields,
                item != null ? item.displayName : itemId,
                itemId == "untreated_water" ? "Collect" : "Gather");
            BuildNodeVisual(root.transform, itemId);
        }

        private static void BuildNodeVisual(Transform root, string itemId)
        {
            var visual = new GameObject("Visual").transform;
            visual.SetParent(root, false);
            switch (itemId)
            {
                case "timber":
                    Part(visual, "LogA", PrimitiveType.Cylinder, new Vector3(-0.2f, 0.18f, 0f),
                        new Vector3(0.12f, 0.58f, 0.12f), timber,
                        rotation: Quaternion.Euler(0f, 0f, 82f));
                    Part(visual, "LogB", PrimitiveType.Cylinder, new Vector3(0.12f, 0.32f, 0.12f),
                        new Vector3(0.1f, 0.5f, 0.1f), darkTimber,
                        rotation: Quaternion.Euler(0f, 22f, 96f));
                    Part(visual, "LogC", PrimitiveType.Cylinder, new Vector3(0.05f, 0.1f, -0.2f),
                        new Vector3(0.09f, 0.42f, 0.09f), timber,
                        rotation: Quaternion.Euler(0f, -15f, 74f));
                    break;
                case "cloth":
                    Part(visual, "Bale", PrimitiveType.Cube, new Vector3(0f, 0.18f, 0f),
                        new Vector3(0.5f, 0.3f, 0.4f), canvas);
                    Part(visual, "Fold", PrimitiveType.Cube, new Vector3(0.02f, 0.36f, 0.02f),
                        new Vector3(0.42f, 0.08f, 0.34f), cloth);
                    break;
                case "scrap":
                    Part(visual, "PlateA", PrimitiveType.Cube, new Vector3(0f, 0.12f, 0f),
                        new Vector3(0.65f, 0.06f, 0.4f), rust,
                        rotation: Quaternion.Euler(7f, 18f, 8f));
                    Part(visual, "PlateB", PrimitiveType.Cube, new Vector3(0.14f, 0.27f, 0.06f),
                        new Vector3(0.5f, 0.05f, 0.32f), metal,
                        rotation: Quaternion.Euler(-12f, -22f, 4f));
                    break;
                case "sand":
                    Part(visual, "Mound", PrimitiveType.Sphere, new Vector3(0f, 0.02f, 0f),
                        new Vector3(0.95f, 0.45f, 0.95f), sand);
                    Part(visual, "MoundB", PrimitiveType.Sphere, new Vector3(0.3f, 0.01f, 0.2f),
                        new Vector3(0.5f, 0.3f, 0.5f), sand);
                    break;
                case "charcoal":
                    Part(visual, "CoalA", PrimitiveType.Sphere, new Vector3(-0.15f, 0.12f, 0f),
                        new Vector3(0.3f, 0.22f, 0.28f), charcoal);
                    Part(visual, "CoalB", PrimitiveType.Sphere, new Vector3(0.18f, 0.1f, 0.1f),
                        new Vector3(0.26f, 0.2f, 0.24f), charcoal);
                    Part(visual, "CoalC", PrimitiveType.Sphere, new Vector3(0f, 0.06f, -0.2f),
                        new Vector3(0.22f, 0.14f, 0.2f), charcoal);
                    break;
                case "container":
                    Part(visual, "Can", PrimitiveType.Cylinder, new Vector3(0f, 0.18f, 0f),
                        new Vector3(0.34f, 0.24f, 0.34f), plastic);
                    Part(visual, "Lid", PrimitiveType.Cylinder, new Vector3(0f, 0.43f, 0f),
                        new Vector3(0.37f, 0.04f, 0.37f), metal);
                    break;
                case "untreated_water":
                    Part(visual, "Pool", PrimitiveType.Cylinder, new Vector3(0f, 0.02f, 0f),
                        new Vector3(1.3f, 0.035f, 0.9f), water);
                    Part(visual, "RockA", PrimitiveType.Sphere, new Vector3(-0.6f, 0.08f, 0.25f),
                        new Vector3(0.3f, 0.2f, 0.26f), stone);
                    Part(visual, "RockB", PrimitiveType.Sphere, new Vector3(0.55f, 0.06f, -0.2f),
                        new Vector3(0.24f, 0.16f, 0.22f), stone);
                    break;
                case "edible_roots":
                    Part(visual, "RootA", PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f),
                        new Vector3(0.07f, 0.38f, 0.07f), timber,
                        rotation: Quaternion.Euler(0f, 0f, 18f));
                    Part(visual, "RootB", PrimitiveType.Cylinder, new Vector3(0.12f, 0.18f, 0.1f),
                        new Vector3(0.06f, 0.32f, 0.06f), darkTimber,
                        rotation: Quaternion.Euler(0f, 20f, -24f));
                    Part(visual, "Leaves", PrimitiveType.Sphere, new Vector3(0.1f, 0.42f, 0f),
                        new Vector3(0.36f, 0.18f, 0.3f), leaf);
                    break;
                case "fruit":
                    Part(visual, "Bush", PrimitiveType.Sphere, new Vector3(0f, 0.32f, 0f),
                        new Vector3(0.8f, 0.55f, 0.75f), leaf);
                    Part(visual, "FruitA", PrimitiveType.Sphere, new Vector3(-0.24f, 0.4f, 0.2f),
                        new Vector3(0.14f, 0.14f, 0.14f), fruit);
                    Part(visual, "FruitB", PrimitiveType.Sphere, new Vector3(0.22f, 0.34f, 0.12f),
                        new Vector3(0.12f, 0.12f, 0.12f), fruit);
                    Part(visual, "FruitC", PrimitiveType.Sphere, new Vector3(0.04f, 0.52f, -0.18f),
                        new Vector3(0.11f, 0.11f, 0.11f), fruit);
                    break;
                case "cordage":
                    Part(visual, "Coil", PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 0f),
                        new Vector3(0.32f, 0.06f, 0.32f), cloth);
                    Part(visual, "CoilB", PrimitiveType.Cylinder, new Vector3(0f, 0.17f, 0f),
                        new Vector3(0.26f, 0.05f, 0.26f), cloth);
                    Part(visual, "Strand", PrimitiveType.Cylinder, new Vector3(0.2f, 0.14f, 0.1f),
                        new Vector3(0.03f, 0.34f, 0.03f), darkTimber,
                        rotation: Quaternion.Euler(0f, 0f, 58f));
                    break;
                case "shellfish":
                    Part(visual, "Rock", PrimitiveType.Sphere, new Vector3(0f, 0.12f, 0f),
                        new Vector3(0.5f, 0.24f, 0.44f), stone);
                    Part(visual, "ShellA", PrimitiveType.Sphere, new Vector3(-0.12f, 0.28f, 0.1f),
                        new Vector3(0.16f, 0.05f, 0.13f), shell);
                    Part(visual, "ShellB", PrimitiveType.Sphere, new Vector3(0.14f, 0.27f, -0.08f),
                        new Vector3(0.14f, 0.05f, 0.11f), shell);
                    Part(visual, "ShellC", PrimitiveType.Sphere, new Vector3(0.04f, 0.29f, 0.16f),
                        new Vector3(0.12f, 0.04f, 0.1f), shell);
                    break;
                default:
                    Part(visual, "Token", PrimitiveType.Cube, new Vector3(0f, 0.15f, 0f),
                        new Vector3(0.4f, 0.3f, 0.4f), plastic);
                    break;
            }
        }

        // --------------------------------------------------------------- hazards

        private static void BuildHazardVolumes()
        {
            Hazard("P6_HAZARD_WreckMetal", SurvivalHazard.SharpMetal,
                "Torn fuselage. Mind the sharp edges.", 0.35f, -2.8f, -85.2f, 7.0f, 2.2f, 5.0f);
            Hazard("P6_HAZARD_StreamCold", SurvivalHazard.ColdWater,
                "The stream is colder than it looks.", 0f, 1.0f, -46.0f, 8.0f, 2.0f, 4.0f);
        }

        private static void Hazard(string name, SurvivalHazard kind, string message,
            float damage, float x, float z, float sizeX, float sizeY, float sizeZ)
        {
            float height = Mathf.Max(IslandLayout.Height(x, z), 0.2f);
            var go = new GameObject(name);
            go.transform.position = new Vector3(x, height + sizeY * 0.5f, z);
            var collider = go.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(sizeX, sizeY, sizeZ);
            var hazard = go.AddComponent<SurvivalHazardVolume>();
            hazard.Configure(kind, message, damage);
        }

        // --------------------------------------------------------------- helpers

        private static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Material material,
            Quaternion? rotation = null)
        {
            return Part(parent, name, type, localPosition, localScale,
                material != null ? material.color : Color.white, material, rotation);
        }

        private static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Color color,
            Quaternion? rotation = null)
        {
            return Part(parent, name, type, localPosition, localScale, color,
                MaterialFor(color, Sanitize(name)), rotation);
        }

        private static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Color color, Material material,
            Quaternion? rotation)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            if (rotation.HasValue) part.transform.localRotation = rotation.Value;
            var collider = part.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
            var renderer = part.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material != null
                    ? material
                    : MaterialFor(color, Sanitize(name));
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            return part;
        }

        private static string Sanitize(string value)
        {
            var builder = new System.Text.StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                builder.Append(char.IsLetterOrDigit(c) ? c : '_');
            }
            return builder.ToString();
        }
    }
}

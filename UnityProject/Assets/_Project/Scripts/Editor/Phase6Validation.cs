using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Game;
using LastSignal.Interaction;
using LastSignal.Menu;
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
    /// Phase 6 verification. It proves the frozen Phase 4/5 baseline is intact,
    /// the Phase 6 catalog and scene are real, every survival/inventory/mission/
    /// survey rule behaves, and the version-2 save round-trips through disk.
    /// The PlayMode suite and the built-player smoke test cover behaviour over
    /// time; this pass is the deterministic acceptance gate.
    /// </summary>
    public static class Phase6Validation
    {
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        public const string Phase5ScenePath = "Assets/_Project/Scenes/Island_Phase5.unity";
        public const string Phase4ScenePath = "Assets/_Project/Scenes/Island_Phase4.unity";
        public const string CatalogPath =
            "Assets/_Project/Data/Items/Phase6ContentCatalog.asset";
        public const string ReportPath =
            "Documentation/04_Audit/PHASE_6_VALIDATION_REPORT.txt";

        public const string Phase4SceneHash =
            "3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b";
        public const string Phase4ReportHash =
            "5c0daba4c34d5a514860f275ca167948c508c5d2aca69bcd80f307ee6514a897";
        public const string Phase5SceneHash =
            "6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141";

        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const int TestSlot = 3;

        private static readonly StringBuilder Results = new StringBuilder();
        private static int failures;
        private static int passes;
        private static readonly List<GameObject> Temporary = new List<GameObject>();

        [MenuItem("LAST SIGNAL/Phase 6 - Validate")]
        public static void ValidateAll()
        {
            Results.Clear();
            failures = 0;
            passes = 0;
            Temporary.Clear();

            Results.AppendLine("LAST SIGNAL - PHASE 6 VALIDATION");
            Results.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            Results.AppendLine("Unity: " + Application.unityVersion);
            Results.AppendLine("Scene: " + ScenePath);
            Results.AppendLine();

            CheckFrozenBaseline();
            CheckContent();
            CheckScene();
            CheckBehaviour();
            CheckSave();

            CleanupTemporary();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Results.AppendLine();
            Results.AppendLine("SUMMARY: " + passes + " passed, " + failures + " failed, " +
                               (passes + failures) + " total");
            Results.AppendLine(failures == 0
                ? "RESULT: PHASE 6 VALIDATION PASSED"
                : "RESULT: PHASE 6 VALIDATION FAILED");

            string absolute = Path.Combine(ProjectRoot, ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolute) ?? ProjectRoot);
            File.WriteAllText(absolute, Results.ToString());
            Debug.Log("[PHASE6] Validation wrote " + absolute + " (" + passes + " pass / " +
                      failures + " fail)");
            if (Application.isBatchMode && failures > 0) EditorApplication.Exit(1);
        }

        // ------------------------------------------------------------- baseline

        private static void CheckFrozenBaseline()
        {
            Section("Frozen Phase 4 and Phase 5 baseline");

            string phase4Scene = Path.Combine(ProjectRoot, "UnityProject", Phase4ScenePath);
            Check(File.Exists(phase4Scene), "Phase 4 scene exists");
            Check(File.Exists(phase4Scene) && Sha256(phase4Scene) == Phase4SceneHash,
                "Phase 4 scene SHA-256 unchanged");

            string phase4Report = Path.Combine(ProjectRoot,
                "Documentation/04_Audit/PHASE_4_FINAL_QUALITY_UPGRADE_REPORT.md");
            Check(File.Exists(phase4Report) &&
                  Sha256(phase4Report) == Phase4ReportHash,
                "Phase 4 final quality report SHA-256 unchanged");
            Check(File.Exists(phase4Report) &&
                  File.ReadAllText(phase4Report).Contains("PARTIALLY COMPLETE"),
                "Phase 4 final verdict remains PARTIALLY COMPLETE");

            string phase5Scene = Path.Combine(ProjectRoot, "UnityProject", Phase5ScenePath);
            Check(File.Exists(phase5Scene), "Phase 5 scene exists as a separate file");
            Check(File.Exists(phase5Scene) && Sha256(phase5Scene) == Phase5SceneHash,
                "Phase 5 scene SHA-256 unchanged");
            Check(File.Exists(phase5Scene) &&
                  new FileInfo(phase5Scene).Length > 60L * 1024 * 1024,
                "Phase 5 scene still holds the full island (" +
                (File.Exists(phase5Scene) ? new FileInfo(phase5Scene).Length / (1024 * 1024) : 0) +
                " MB)");

            string phase5Report = Path.Combine(ProjectRoot,
                "Documentation/04_Audit/PHASE_5_COMPLETION_REPORT.md");
            Check(File.Exists(phase5Report), "Phase 5 completion report preserved");
            Check(File.Exists(phase5Report) &&
                  File.ReadAllText(phase5Report).Contains("PARTIALLY COMPLETE"),
                "Phase 5 verdict remains PARTIALLY COMPLETE");

            string phase6Scene = Path.Combine(ProjectRoot, "UnityProject", ScenePath);
            Check(File.Exists(phase6Scene), "Phase 6 scene exists as a separate file");
            Check(File.Exists(phase6Scene) &&
                  new FileInfo(phase6Scene).Length > 60L * 1024 * 1024,
                "Phase 6 scene copy holds the full island (" +
                (File.Exists(phase6Scene) ? new FileInfo(phase6Scene).Length / (1024 * 1024) : 0) +
                " MB)");
            Check(File.Exists(phase6Scene) &&
                  Sha256(phase6Scene) != Phase5SceneHash,
                "Phase 6 scene is distinct from the frozen Phase 5 scene");

            string backup = Path.Combine(ProjectRoot,
                "_backups/phase6_pre_20261202_115150.tar.gz");
            Check(File.Exists(backup) && new FileInfo(backup).Length > 5L * 1024 * 1024,
                "Pre-Phase 6 source backup exists (" +
                (File.Exists(backup) ? new FileInfo(backup).Length / (1024 * 1024) : 0) + " MB)");

            var scenes = EditorBuildSettings.scenes;
            int phase5Index = Array.FindIndex(scenes, s => s.path == Phase5ScenePath);
            int phase6Index = Array.FindIndex(scenes, s => s.path == ScenePath);
            Check(phase5Index >= 0, "Phase 5 scene remains in build settings");
            Check(phase6Index > phase5Index && phase6Index >= 0,
                "Phase 6 scene is in build settings after Phase 5");
            Check(scenes.Any(s => s.path == "Assets/_Project/Scenes/MainMenu.unity"),
                "MainMenu remains the first shipped scene");
        }

        // -------------------------------------------------------------- content

        private static void CheckContent()
        {
            Section("Item, recipe and menu content");

            var catalog = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(CatalogPath);
            Check(catalog != null, "Phase 6 content catalog asset exists");
            if (catalog == null)
            {
                Check(false, "Catalog unavailable; content checks cannot continue");
                return;
            }

            Check(catalog.items != null && catalog.items.Count == 32,
                "Catalog authors 32 items (" + (catalog.items?.Count ?? 0) + ")");
            Check(catalog.recipes != null && catalog.recipes.Count == 3,
                "Catalog authors exactly 3 approved recipes (" +
                (catalog.recipes?.Count ?? 0) + ")");

            var ids = new HashSet<string>();
            int duplicateIds = 0;
            int badItems = 0;
            int badColors = 0;
            if (catalog.items != null)
            {
                foreach (ItemDefinition item in catalog.items)
                {
                    if (item == null || string.IsNullOrEmpty(item.id) ||
                        !ids.Add(item.id)) duplicateIds++;
                    if (item == null || string.IsNullOrEmpty(item.displayName) ||
                        string.IsNullOrEmpty(item.description) || item.maxStack <= 0 ||
                        item.weight < 0f || string.IsNullOrEmpty(item.glyph)) badItems++;
                    if (item != null && item.iconColor.a <= 0.01f) badColors++;
                }
            }
            Check(duplicateIds == 0, "Every item id is unique and non-empty");
            Check(badItems == 0, "Every item has a name, description, glyph, stack cap and weight");
            Check(badColors == 0, "Every item has a visible authored icon colour");

            ItemDefinition bandage = Phase6Content.GetItem("bandage");
            Check(bandage != null && bandage.category == ItemCategory.Medical &&
                  bandage.stopsBleeding && bandage.beltEligible,
                "Bandage is a belt-eligible medical item that stops bleeding");
            ItemDefinition water = Phase6Content.GetItem("water");
            Check(water != null && water.hydration > 0 && water.category == ItemCategory.Water,
                "Water restores hydration");
            ItemDefinition ration = Phase6Content.GetItem("ration");
            Check(ration != null && ration.calories > 0,
                "Field ration restores calories");
            ItemDefinition tidewatch = Phase6Content.GetItem("tidewatch");
            Check(tidewatch != null && tidewatch.category == ItemCategory.Quest &&
                  tidewatch.questItem && !tidewatch.droppable,
                "Tidewatch is a non-droppable canon quest item");
            Check(Phase6Content.GetItem("multitool") != null &&
                  Phase6Content.GetItem("emergency_flare") != null,
                "Multitool and emergency flare exist as recoverable items");
            Check(Phase6Content.GetItem("torch") != null &&
                  Phase6Content.GetRecipe("torch") == null,
                "Torch exists as an item but has no unapproved recipe");
            ItemDefinition spliceKit = Phase6Content.GetItem("splice_kit");
            Check(spliceKit != null && spliceKit.category == ItemCategory.Tool &&
                  spliceKit.beltEligible && spliceKit.maxStack >= 1 &&
                  spliceKit.weight > 0f,
                "Splice kit exists as a belt-eligible consumable tool item");

            int badRecipe = 0;
            foreach (CraftingRecipe recipe in catalog.recipes)
            {
                if (recipe == null || string.IsNullOrEmpty(recipe.id) ||
                    string.IsNullOrEmpty(recipe.outputItemId) ||
                    Phase6Content.GetItem(recipe.outputItemId) == null ||
                    recipe.ingredients == null || recipe.ingredients.Count == 0)
                {
                    badRecipe++;
                    continue;
                }
                foreach (RecipeIngredient ingredient in recipe.ingredients)
                    if (Phase6Content.GetItem(ingredient.itemId) == null ||
                        ingredient.amount <= 0) badRecipe++;
            }
            Check(badRecipe == 0,
                "Every recipe ingredient and output resolves to a catalog item");

            CraftingRecipe filter = Phase6Content.GetRecipe("water_filter");
            Check(filter != null && filter.station == CraftStation.CampBench &&
                  filter.ingredients.Count == 4,
                "Water filter is a four-part camp-bench recipe");
            CraftingRecipe splint = Phase6Content.GetRecipe("splint");
            Check(splint != null && splint.station == CraftStation.Field,
                "Splint is an approved field recipe");

            string menuScene = Path.Combine(ProjectRoot,
                "UnityProject/Assets/_Project/Scenes/MainMenu.unity");
            Check(File.Exists(menuScene) &&
                  File.ReadAllText(menuScene).Contains("islandScene: Island_Phase6"),
                "MainMenu serialises the Phase 6 island target");
            string menuController = Path.Combine(ProjectRoot,
                "UnityProject/Assets/_Project/Scripts/UI/MainMenuController.cs");
            Check(File.Exists(menuController) &&
                  File.ReadAllText(menuController).Contains("Island_Phase6"),
                "MainMenuController defaults to the Phase 6 island");
        }

        // ---------------------------------------------------------------- scene

        private static void CheckScene()
        {
            Section("Phase 6 island scene");

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject[] roots = scene.GetRootGameObjects();

            var inventory = UnityEngine.Object.FindAnyObjectByType<PlayerInventory>();
            var survival = UnityEngine.Object.FindAnyObjectByType<PlayerSurvival>();
            var missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
            var journal = UnityEngine.Object.FindAnyObjectByType<JournalService>();
            var map = UnityEngine.Object.FindAnyObjectByType<WorldMapService>();
            var save = UnityEngine.Object.FindAnyObjectByType<Phase6SaveController>();
            var ui = UnityEngine.Object.FindAnyObjectByType<Phase6UI>();
            var link = UnityEngine.Object.FindAnyObjectByType<WildlifePlayerLink>();
            GameObject player = GameObject.Find("PLAYER_Island");

            Check(player != null, "Phase 5 player root retained");
            Check(inventory != null, "PlayerInventory present");
            Check(survival != null, "PlayerSurvival present");
            Check(missions != null, "MissionService present");
            Check(journal != null, "JournalService present");
            Check(map != null, "WorldMapService present");
            Check(save != null, "Phase6SaveController present");
            Check(ui != null, "Phase6UI present");
            Check(link != null, "WildlifePlayerLink present");

            if (player != null)
            {
                Check(player.GetComponent<ThirdPersonController>() != null,
                    "Phase 4 third-person controller retained");
                Check(player.GetComponent<PlayerInteractionBridge>() != null,
                    "Phase 4 interaction bridge retained");
                Check(player.GetComponentInChildren<CharacterRigController>(true) != null,
                    "Rowan rig retained under the player root");
                var legacy = player.GetComponent<PlayerAutoSave>();
                Check(legacy != null && !legacy.enabled,
                    "Legacy Phase 5 PlayerAutoSave is disabled");
            }

            var catalog = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(CatalogPath);
            if (inventory != null)
            {
                var serialized = new SerializedObject(inventory);
                var content = serialized.FindProperty("contentCatalog");
                Check(content != null && content.objectReferenceValue == catalog,
                    "PlayerInventory is wired to the Phase 6 catalog");
                Check(inventory.PackCount == 12 && inventory.BeltCount == 4,
                    "Inventory serialises 12 pack and 4 belt slots");
            }

            if (survival != null)
            {
                var serialized = new SerializedObject(survival);
                Check(serialized.FindProperty("motor") != null &&
                      serialized.FindProperty("inventory") != null,
                    "PlayerSurvival exposes motor and inventory wiring");
            }

            var shelters = UnityEngine.Object.FindObjectsByType<ShelterPoint>();
            Check(shelters.Length == 1, "One canon dune shelter rest point authored");
            if (shelters.Length > 0)
            {
                ShelterPoint shelter = shelters[0];
                float distance = Vector2.Distance(
                    new Vector2(shelter.transform.position.x, shelter.transform.position.z),
                    new Vector2(-13f, -72f));
                Check(distance < 2.5f,
                    "Dune shelter sits at the canon (-13, -72) site (" +
                    distance.ToString("F1") + " m)");
                Check(shelter.ShelterName.Contains("dune"),
                    "Shelter carries the dune-shelter name");
                Check(UnityEngine.Object.FindAnyObjectByType<ShelterZone>() != null,
                    "Shelter has a working ShelterZone trigger");
            }
            Check(UnityEngine.Object.FindObjectsByType<LoreInspectable>().Length >= 1,
                "Tide Keeper lintel lore object authored");

            var storage = UnityEngine.Object.FindAnyObjectByType<StorageContainer>();
            Check(storage != null && storage.StorageId == "camp_storage",
                "Camp storage container present and identified");
            var bench = UnityEngine.Object.FindAnyObjectByType<CraftingStation>();
            Check(bench != null && bench.Station == CraftStation.CampBench,
                "Camp workbench present and tagged CampBench");

            var pickups = UnityEngine.Object.FindObjectsByType<ItemPickup>();
            Check(pickups.Length >= 8, "Wreck and camp pickups authored (" +
                                        pickups.Length + ")");
            int badPickups = 0;
            int triggerPickups = 0;
            var pickupItems = new HashSet<string>();
            foreach (ItemPickup pickup in pickups)
            {
                if (Phase6Content.GetItem(pickup.ItemId) == null) badPickups++;
                else pickupItems.Add(pickup.ItemId);
                Collider collider = pickup.GetComponent<Collider>();
                if (collider != null && collider.isTrigger) triggerPickups++;
            }
            Check(badPickups == 0, "Every pickup references a known catalog item");
            Check(triggerPickups == pickups.Length,
                "Every pickup has a trigger collider for the interaction sensor");
            Check(pickupItems.Count >= 8,
                "At least 8 distinct pickup item types are authored (" +
                pickupItems.Count + ")");
            Check(pickups.Any(p => p.ItemId == "multitool") &&
                  pickups.Any(p => p.ItemId == "emergency_flare"),
                "Multitool and flare are recovered from wreck pickups");
            Check(pickups.Count(p => p.ItemId == "splice_kit") >= 2,
                "Two authored splice-kit pickups support cable repair");

            // Phase 7A B3: the official wrappers must be driven by real
            // behaviours in the playable scene, not by event-only placeholders.
            var officialCrateObject = GameObject.Find("OFFICIAL_Crate_Camp");
            Check(officialCrateObject != null, "Official wooden crate placed in the playable scene");
            if (officialCrateObject != null)
            {
                Check(officialCrateObject.GetComponent<SearchableCrate>() != null,
                    "Official crate carries SearchableCrate");
                Check(officialCrateObject.GetComponent<SimpleInteractable>() == null,
                    "Official crate has no event-only placeholder prompt");
            }

            string[] officialCableNames =
            {
                "OFFICIAL_Cable_Camp", "OFFICIAL_Cable_Relay_A", "OFFICIAL_Cable_Relay_B"
            };
            int wiredCables = 0;
            for (int i = 0; i < officialCableNames.Length; i++)
            {
                var cableObject = GameObject.Find(officialCableNames[i]);
                if (cableObject == null) continue;
                if (cableObject.GetComponent<SpliceableCable>() != null &&
                    cableObject.GetComponent<SimpleInteractable>() == null)
                    wiredCables++;
            }
            Check(wiredCables == officialCableNames.Length,
                "All three official cable instances carry SpliceableCable (" +
                wiredCables + "/3)");

            var officialBridgeObject = GameObject.Find("STR_Bridge_Stream");
            Check(officialBridgeObject != null, "Official bridge placed in the playable scene");
            if (officialBridgeObject != null)
            {
                var traversal = officialBridgeObject.GetComponentInChildren<BridgeTraversal>(true);
                Check(traversal != null, "Official bridge carries BridgeTraversal");
                Check(traversal != null && traversal.CrossingTrigger != null,
                    "Official bridge has a deck crossing trigger");
                Check(traversal != null && traversal.MaximumLoad > 0f,
                    "Official bridge declares a positive load limit");
            }

            var events = UnityEngine.Object.FindObjectsByType<MissionEventInteractable>();
            Check(events.Length >= 2, "Cargo pod and cockpit recorder evidence objects exist");
            var eventLore = new HashSet<string>();
            foreach (MissionEventInteractable interactable in events)
            {
                var serialized = new SerializedObject(interactable);
                var lore = serialized.FindProperty("loreId");
                if (lore != null) eventLore.Add(lore.stringValue);
            }
            Check(eventLore.Contains("wreck_cargo") && eventLore.Contains("wreck_recorder"),
                "Cargo pod and recorder register their canon log entries");

            var nodes = UnityEngine.Object.FindObjectsByType<ResourceNode>();
            Check(nodes.Length >= 28, "Gatherable resource nodes authored (" +
                                       nodes.Length + ")");
            var nodeIds = new HashSet<string>();
            int badNodes = 0;
            foreach (ResourceNode node in nodes)
            {
                if (!nodeIds.Add(node.NodeId) || Phase6Content.GetItem(node.ItemId) == null ||
                    node.AmountPerGather <= 0 || node.MaxYields <= 0) badNodes++;
            }
            Check(badNodes == 0, "Every node has a unique id, known item and positive yield");

            var hazards = UnityEngine.Object.FindObjectsByType<SurvivalHazardVolume>();
            Check(hazards.Length >= 2, "Authored hazard volumes present (" +
                                        hazards.Length + ")");
            int badHazards = 0;
            foreach (SurvivalHazardVolume hazard in hazards)
            {
                Collider collider = hazard.GetComponent<Collider>();
                if (collider == null || !collider.isTrigger) badHazards++;
            }
            Check(badHazards == 0, "Every hazard is a trigger volume");

            if (map != null)
            {
                // The map builds its authored region and marker tables in Awake.
                // Invoke it once for inspection; the scene is reopened afterwards
                // and nothing is written to disk.
                map.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);
                map.SendMessage("Start", SendMessageOptions.DontRequireReceiver);
                Check(map.MapTexture != null, "Survey base texture generated");
                Check(map.FogTexture != null, "Fog-of-war mask generated");
                Check(map.Regions.Count >= 7,
                    "Survey authors at least 7 regions (" + map.Regions.Count + ")");
                Check(map.Markers.Count >= 25,
                    "Survey authors at least 25 markers (" + map.Markers.Count + ")");
                Check(map.FindMarker("shelter_dune") != null,
                    "Dune shelter appears on the survey map");
                Check(map.FindMarker("wreck_debris") != null,
                    "Wreck debris appears on the survey map");
                Check(map.RevealPercent > 0.001f,
                    "Standing at spawn reveals the player's own ground");
                string source = File.ReadAllText(Path.Combine(ProjectRoot,
                    "UnityProject/Assets/_Project/Scripts/Gameplay/WorldMapService.cs"));
                Check(!source.Contains("FastTravel") && !source.Contains("fastTravel"),
                    "Survey exposes no fast-travel network");
            }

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
            Check(missingScripts == 0, "No missing scripts in the Phase 6 scene");
            Check(missingMaterials == 0, "No missing materials in the Phase 6 scene");
            Check(missingMeshes == 0, "No missing meshes in the Phase 6 scene");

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
            Check(badShaders == 0,
                "Every Phase 6 scene material uses a URP or LAST SIGNAL shader");
        }

        // ------------------------------------------------------------ behaviour

        private static void CheckBehaviour()
        {
            Section("Survival, inventory, crafting, missions and survey behaviour");

            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());

            var bagObject = Temp("P6VAL_Bag");
            var bag = bagObject.AddComponent<PlayerInventory>();
            bag.Configure(Phase6Content.Catalog);
            bag.GrantStartingKit();
            Check(bag.Count("bandage") == 2 && bag.Count("water") == 1 &&
                  bag.Count("painkillers") == 1 && bag.Count("space_blanket") == 1,
                "Starting kit grants two bandages, water, painkillers and a blanket");
            Check(bag.Count("multitool") == 0 && bag.Count("emergency_flare") == 0,
                "Starting kit excludes the wreck-recovery items");

            Check(bag.TryAdd("timber", 11), "Timber accepts a full stack plus spill");
            Check(bag.Count("timber") == 11, "Both timber stacks count together");
            Check(bag.TryRemove("timber", 4) && bag.Count("timber") == 7,
                "Removing a partial stack works");
            Check(bag.TryAddToPack("scrap", 2) && bag.Count("scrap") == 2,
                "Pack-only add works for storage transfers");
            Check(bag.Weight > 0f && bag.WeightFraction > 0f,
                "Weight is derived from real item weights");

            var bodyObject = Temp("P6VAL_Body");
            var body = bodyObject.AddComponent<PlayerSurvival>();
            body.ConfigureForTests(1f);
            body.ApplyNewGameState();
            Check(Mathf.Abs(body.Health - 82f) < 0.01f, "New game starts at 82 health");
            Check(body.IsBleeding, "New game starts bleeding");
            Check(Mathf.Abs(body.Pain - 28f) < 0.01f, "New game starts with 28 pain");
            float startHealth = body.Health;
            body.Tick(5f, 12f, 0f, false, false, false);
            Check(body.Health < startHealth, "Bleeding costs health over time");
            Check(body.Hydration < 100f && body.Calories < 100f,
                "Hydration and calories drain over time");
            Check(body.Stamina > 90f, "Standing still regenerates stamina");
            Check(body.TryUse(Phase6Content.GetItem("bandage")),
                "Bandage can be applied");
            Check(!body.IsBleeding, "Bandage stops the bleed");
            body.SetInfected(true);
            Check(body.TryUse(Phase6Content.GetItem("antiseptic")),
                "Antiseptic can be applied");
            Check(!body.IsInfected, "Antiseptic clears infection");
            float painBefore = body.Pain;
            Check(body.TryUse(Phase6Content.GetItem("painkillers")),
                "Painkiller can be taken");
            Check(body.Pain < painBefore, "Painkiller reduces pain");
            float hydrationBefore = body.Hydration;
            Check(body.TryUse(Phase6Content.GetItem("water")),
                "Water can be drunk");
            Check(body.Hydration > hydrationBefore, "Water restores hydration");
            float caloriesBefore = body.Calories;
            Check(body.TryUse(Phase6Content.GetItem("ration")),
                "Ration can be eaten");
            Check(body.Calories > caloriesBefore, "Ration restores calories");
            body.AddHazard(SurvivalHazard.ColdWater);
            body.AddHazard(SurvivalHazard.ColdWater);
            Check(body.ActiveHazards.Count == 1,
                "Hazard flags do not duplicate");
            body.RemoveHazard(SurvivalHazard.ColdWater);
            Check(body.ActiveHazards.Count == 0, "Hazard flags clear on exit");
            body.SetRespawnPoint(new Vector3(-13f, 0.3f, -72f));
            Check(body.RestAtShelter(6) && Mathf.Abs(body.Rest - 100f) < 0.01f,
                "Resting at shelter restores rest");
            body.SetSheltered(true);
            Check(body.IsSheltered, "Shelter zone marks the player sheltered");
            body.SetSheltered(false);
            Check(!body.IsSheltered, "Leaving shelter clears the sheltered flag");

            var missionObject = Temp("P6VAL_Missions");
            var missionBag = missionObject.AddComponent<PlayerInventory>();
            missionBag.Configure(Phase6Content.Catalog);
            var missionBody = missionObject.AddComponent<PlayerSurvival>();
            missionBody.ConfigureForTests(1f);
            var missionService = missionObject.AddComponent<MissionService>();
            missionService.Configure(missionBag, missionBody);
            Check(missionService.StartMission("M1"), "M1 starts");
            Check(missionService.Active != null && missionService.Active.title == "DEAD AIR",
                "M1 uses the canon title DEAD AIR");
            Check(missionService.PrimaryCount == 3, "M1 has three primary objectives");
            missionBag.TryAdd("emergency_flare", 1);
            missionService.NotifyItem("emergency_flare");
            Check(missionService.IsObjectiveComplete("M1", "recover_flare"),
                "Recovering the flare ticks the optional objective");
            missionService.NotifyEvent("bandaged");
            missionService.NotifyEvent("beach");
            missionService.NotifyEvent("shelter:the dune shelter");
            Check(missionService.IsM1Complete, "M1 completes on its three primary beats");
            Check(missionService.Active != null && missionService.Active.id == "M2",
                "M1 hands over to M2");
            missionService.NotifyEvent("wreck:cargo");
            missionService.NotifyItem("tidewatch");
            missionService.NotifyItem("flight_log");
            Check(missionService.CompletedMissions.Contains("M2"),
                "M2 completes on its canon evidence");
            Check(missionService.Active == null, "No playable mission remains after M2");
            Check(!missionService.IsUnlocked("M3") &&
                  !missionService.StartMission("M3") &&
                  !missionService.StartMission("M6"),
                "M3-M6 remain locked without their authored set pieces");
            Check(missionService.Definitions.Count == 6,
                "All six canon missions are present in the journal");
            Check(missionService.FindDefinition("M3").title == "A PLACE TO BREATHE" &&
                  missionService.FindDefinition("M6").title == "THE FIRST RELAY",
                "Canon mission titles are preserved");

            var craftObject = Temp("P6VAL_Craft");
            var craftBag = craftObject.AddComponent<PlayerInventory>();
            craftBag.Configure(Phase6Content.Catalog);
            var kit = craftObject.AddComponent<FieldCraftingKit>();
            craftBag.TryAdd("cloth", 2);
            int bandages = craftBag.Count("bandage");
            Check(kit.TryCraft(Phase6Content.GetRecipe("bandage"), craftBag),
                "Field bandage recipe crafts");
            Check(craftBag.Count("bandage") == bandages + 2,
                "Field bandage recipe returns two bandages");
            craftBag.TryAdd("timber", 1);
            craftBag.TryAdd("cloth", 1);
            Check(kit.TryCraft(Phase6Content.GetRecipe("splint"), craftBag),
                "Field splint recipe crafts");
            craftBag.TryAdd("sand", 1);
            craftBag.TryAdd("charcoal", 1);
            craftBag.TryAdd("cloth", 1);
            craftBag.TryAdd("container", 1);
            var stationObject = Temp("P6VAL_Bench");
            var station = stationObject.AddComponent<CraftingStation>();
            station.ConfigureStation(CraftStation.CampBench, "Validation bench");
            Check(!kit.TryCraft(Phase6Content.GetRecipe("water_filter"), craftBag),
                "Field kit rejects the camp-bench water filter");
            Check(station.TryCraft(Phase6Content.GetRecipe("water_filter"), craftBag),
                "Camp bench crafts the water filter");
            Check(craftBag.Has("water_filter"), "Crafted water filter enters the pack");
            Check(!craftBag.Has("sand") && !craftBag.Has("charcoal") &&
                  !craftBag.Has("container"),
                "Water-filter ingredients are consumed");

            var storeObject = Temp("P6VAL_Storage");
            var store = storeObject.AddComponent<StorageContainer>();
            store.ConfigureStorage("validation_storage");
            craftBag.TryAdd("ration", 2);
            Check(store.Deposit(craftBag, "ration", 1),
                "Storage accepts a deposit");
            int index = store.Slots.ToList().FindIndex(s => s.itemId == "ration" && s.count > 0);
            Check(index >= 0, "Storage retains the deposited stack");
            Check(store.Withdraw(craftBag, index, 1),
                "Storage returns a withdrawn item");
            Check(craftBag.Count("ration") == 2, "Withdraw restores the pack count");

            if (UnityEngine.Object.FindAnyObjectByType<WorldMapService>() is WorldMapService sceneMap)
            {
                sceneMap.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);
                sceneMap.SendMessage("Start", SendMessageOptions.DontRequireReceiver);
                Vector3 shelter = new Vector3(-13f, 0f, -72f);
                sceneMap.DiscoverAt(shelter, 28f);
                Check(sceneMap.IsDiscovered(shelter),
                    "Discovery clears fog at the dune shelter");
                Check(sceneMap.SetWaypoint(shelter, "Dune shelter"),
                    "Waypoint can be set on discovered ground");
                Check(sceneMap.Waypoints.Count >= 1, "Waypoint is retained");
                Check(sceneMap.DistanceToWaypoint > 1f,
                    "Waypoint distance is measured from the player");
                Check(sceneMap.BearingToWaypoint >= 0f && sceneMap.BearingToWaypoint < 360f,
                    "Waypoint bearing is a real compass heading");
                Check(sceneMap.TrackCurrentObjective() || sceneMap.Missions == null ||
                      string.IsNullOrEmpty(sceneMap.Missions.CurrentObjectiveMarker),
                    "Current objective can be tracked on the survey");
                MapSnapshot snapshot = sceneMap.Capture();
                Check(snapshot.fogPngBase64.Length > 100,
                    "Fog state serialises as a PNG payload");
                Check(snapshot.discoveredMarkers.Count > 0,
                    "Discovered markers are captured");
                sceneMap.ClearWaypoints();
                sceneMap.Restore(snapshot);
                Check(sceneMap.Waypoints.Count >= 1,
                    "Waypoints survive a capture/restore cycle");
            }
            else
            {
                Check(false, "Survey map unavailable for behavioural checks");
            }

            float scale = LastSignal.Menu.SettingsService.UiScale;
            LastSignal.Menu.SettingsService.SetUiScale(0.1f);
            Check(Mathf.Abs(LastSignal.Menu.SettingsService.UiScale - 0.75f) < 0.001f,
                "UI scale clamps to the 0.75x floor");
            LastSignal.Menu.SettingsService.SetUiScale(3f);
            Check(Mathf.Abs(LastSignal.Menu.SettingsService.UiScale - 1.5f) < 0.001f,
                "UI scale clamps to the 1.5x ceiling");
            LastSignal.Menu.SettingsService.SetUiScale(scale);
        }

        // ----------------------------------------------------------------- save

        private static void CheckSave()
        {
            Section("Version-2 save, migration and recovery");

            string slotPath = SaveGameService.SlotPath(TestSlot);
            string backupPath = slotPath + ".bak";
            bool hadMain = File.Exists(slotPath);
            bool hadBackup = File.Exists(backupPath);
            string mainBackup = hadMain ? slotPath + ".validation_copy" : "";
            string backupBackup = hadBackup ? backupPath + ".validation_copy" : "";
            try
            {
                if (hadMain) File.Copy(slotPath, mainBackup, true);
                if (hadBackup) File.Copy(backupPath, backupBackup, true);
                SaveGameService.Delete(TestSlot);

                const string v1 =
                    "{\"version\":1,\"slot\":3,\"scene\":\"Island_Phase5\",\"position\":" +
                    "{\"x\":2.5,\"y\":1.4,\"z\":-61.0},\"yaw\":42.0,\"savedUtc\":\"\"," +
                    "\"playSeconds\":125.0}";
                File.WriteAllText(slotPath, v1);
                Check(SaveGameService.TryRead(TestSlot, out SaveData migrated),
                    "Version-1 save is readable");
                Check(migrated != null && migrated.version == SaveGameService.CurrentVersion,
                    "Version-1 save migrates to the current schema version");
                Check(migrated != null && migrated.scene == "Island_Phase6",
                    "Version-1 island target migrates to Phase 6");
                Check(migrated != null && migrated.phase6.world.migratedFromVersion1,
                    "Migration is flagged for the Phase 6 controller");

                SaveGameService.Delete(TestSlot);
                var sceneSave = UnityEngine.Object.FindAnyObjectByType<Phase6SaveController>();
                var scenePlayer = GameObject.Find("PLAYER_Island");
                var sceneBag = scenePlayer != null
                    ? scenePlayer.GetComponent<PlayerInventory>()
                    : null;
                var sceneBody = scenePlayer != null
                    ? scenePlayer.GetComponent<PlayerSurvival>()
                    : null;
                var sceneMap = UnityEngine.Object.FindAnyObjectByType<WorldMapService>();
                if (sceneSave != null && sceneBag != null && scenePlayer != null)
                {
                    // The builder wires this explicitly; Awake also re-applies
                    // the legacy autosave disable and safety fallbacks.
                    sceneSave.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);
                    sceneBag.GrantStartingKit();
                    sceneBag.TryAdd("timber", 3);
                    if (sceneBody != null) sceneBody.ApplyNewGameState();
                    if (sceneMap != null)
                    {
                        sceneMap.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);
                        sceneMap.SendMessage("Start", SendMessageOptions.DontRequireReceiver);
                        sceneMap.DiscoverAt(new Vector3(-13f, 0f, -72f), 28f);
                        sceneMap.SetWaypoint(new Vector3(-13f, 0f, -72f), "Dune shelter");
                    }
                    int slot = GameSession.CurrentSlot;
                    GameSession.CurrentSlot = TestSlot;
                    sceneSave.Save();
                    GameSession.CurrentSlot = slot;
                    Check(SaveGameService.Exists(TestSlot),
                        "Phase 6 controller writes a readable save");
                    Check(SaveGameService.TryRead(TestSlot, out SaveData written),
                        "Written save can be read back");
                    if (written != null)
                    {
                        Check(written.version == SaveGameService.CurrentVersion &&
                              written.scene == "Island_Phase6",
                            "Written save uses the current schema version for the Phase 6 scene");
                        Check(written.phase6 != null && written.phase6.world != null &&
                              written.phase6.world.introSeen,
                            "Written save carries the Phase 6 world payload");
                        Check(written.phase6.inventory != null &&
                              written.phase6.inventory.pack.Count == 12,
                            "Written save carries the 12-slot pack");
                        Check(written.phase6.map != null &&
                              written.phase6.map.waypoints.Count >= 1,
                            "Written save carries survey waypoints");
                        Check(written.phase6.map != null &&
                              !string.IsNullOrEmpty(written.phase6.map.fogPngBase64),
                            "Written save carries the fog mask");
                        Check(written.phase6.survival != null &&
                              written.phase6.survival.bleeding,
                            "Written save carries the crash injury");
                        Check(written.phase6.settings != null,
                            "Written save mirrors the settings block");
                        Check(written.phase6.campaign != null,
                            "Written save carries the campaign state block");
                        Check(written.phase6.tools != null &&
                              written.phase6.tools.tools.Count >= 1,
                            "Written save carries the multitool condition block");
                    }

                    // Corrupt the main file and prove the previous-good backup
                    // is still readable. The controller must never silently
                    // present a broken slot as valid.
                    slot = GameSession.CurrentSlot;
                    GameSession.CurrentSlot = TestSlot;
                    sceneSave.Save();
                    GameSession.CurrentSlot = slot;
                    File.WriteAllText(slotPath, "{ not valid json");
                    Check(SaveGameService.TryRead(TestSlot, out SaveData recovered),
                        "Corrupt main file falls back to the backup");
                    Check(recovered != null && recovered.scene == "Island_Phase6",
                        "Backup recovery returns the Phase 6 record");
                }
                else
                {
                    Check(false, "Save controller or player unavailable for round-trip");
                }
            }
            finally
            {
                SaveGameService.Delete(TestSlot);
                if (hadMain && File.Exists(mainBackup))
                {
                    File.Copy(mainBackup, slotPath, true);
                    File.Delete(mainBackup);
                }
                if (hadBackup && File.Exists(backupBackup))
                {
                    File.Copy(backupBackup, backupPath, true);
                    File.Delete(backupBackup);
                }
            }
        }

        // --------------------------------------------------------------- helpers

        private static GameObject Temp(string name)
        {
            var go = new GameObject(name);
            Temporary.Add(go);
            return go;
        }

        private static void CleanupTemporary()
        {
            for (int i = 0; i < Temporary.Count; i++)
                if (Temporary[i] != null) UnityEngine.Object.DestroyImmediate(Temporary[i]);
            Temporary.Clear();
        }

        private static void Section(string title)
        {
            Results.AppendLine();
            Results.AppendLine("== " + title + " ==");
        }

        private static void Check(bool condition, string message)
        {
            if (condition) passes++;
            else failures++;
            Results.AppendLine((condition ? "PASS  " : "FAIL  ") + message);
        }

        private static string Sha256(string path)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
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

#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LastSignal.Game;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// Development-build smoke test. Launch the player with <c>-smokeTest</c> to
    /// drive the real menu, start a game, write and read a save, reload it, check
    /// that settings persist, capture screenshots and quit with a process exit
    /// code. It touches only public runtime APIs, so it verifies the shipped
    /// player rather than editor-only code paths.
    /// </summary>
    public sealed class PlayerSmokeTest : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/Phase6";
        private static string evidenceDir = DefaultEvidenceDir;
        private const string IslandScene = "Island_Phase6";
        private const int TestSlot = 3;

        private int failures;
        private string backupPath;
        private bool hadBackup;
        private float originalVolume;
        private bool originalSkipIntros;
        private Vector3 savedPosition;
        private Vector3 spawnPosition;
        private float spawnYaw;
        private float savedToolCondition;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-smokeTest") < 0) return;
            var host = new GameObject("SMOKE_PlayerSmokeTest");
            DontDestroyOnLoad(host);
            host.AddComponent<PlayerSmokeTest>();
        }

        private IEnumerator Start()
        {
            // The terminal owns focus during automation; keep the player
            // rendering so the run does not depend on window focus.
            Application.runInBackground = true;
            ApplyEvidenceDirOverride();
            ApplyRequestedResolution();
            yield return null;
            Debug.Log("[SMOKE] start; product=" + Application.productName +
                      " version=" + Application.version +
                      " screen=" + Screen.width + "x" + Screen.height);
            BackupSlot();
            originalVolume = SettingsService.MasterVolume;
            originalSkipIntros = SettingsService.SkipIntros;
            SettingsService.SetSkipIntrosSession(true);

            yield return WaitForScene("MainMenu", 20f);
            var menu = FindAnyObjectByType<MainMenuController>();
            Check(menu != null, "menu controller present");
            Check(SceneManager.GetActiveScene().name == "MainMenu", "boot scene is MainMenu");
            Check(menu != null && menu.HasMenuButton("NEW GAME"), "NEW GAME button exists");
            Check(menu != null && menu.HasMenuButton("SETTINGS"), "SETTINGS button exists");
            Check(menu != null && menu.IslandScene == IslandScene,
                "menu targets the Phase 6 island");
            yield return Capture("phase6_build_menu");

            if (menu == null)
            {
                Finish();
                yield break;
            }

            menu.StartNewGameInSlot(TestSlot);
            yield return WaitForScene(IslandScene, 45f);
            yield return new WaitForSecondsRealtime(2.5f);

            var motor = FindAnyObjectByType<ThirdPersonController>();
            Check(motor != null, "third-person controller spawned in island scene");
            Check(SceneManager.GetActiveScene().name == IslandScene, "island scene loaded");

            Check(FindAnyObjectByType<IslandTimeOfDay>() != null, "day/night clock present");
            Check(FindAnyObjectByType<IslandWeather>() != null, "weather system present");
            int wildlifeManagers = 0;
            int wildlifeAgents = 0;
            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Exclude);
            for (int i = 0; i < behaviours.Length; i++)
            {
                string typeName = behaviours[i].GetType().Name;
                if (typeName == "WildlifeManager") wildlifeManagers++;
                else if (typeName == "WildlifeAgent") wildlifeAgents++;
            }
            Check(wildlifeManagers > 0, "wildlife manager present");
            Check(wildlifeAgents >= 130, "wildlife population present");
            Check(FindObjectsByType<VegetationSpecies>().Length >= 1600,
                "vegetation population present");
            Check(FindObjectsByType<HorrorAtmosphereZone>().Length == 5,
                "five horror zones present");
            Check(FindAnyObjectByType<CharacterRigController>() != null, "Rowan rig present");
            var playerRoot = GameObject.Find("PLAYER_Island");
            Check(playerRoot != null && playerRoot.transform.Find("Avatar") == null,
                "primitive avatar removed");

            var bag = FindAnyObjectByType<PlayerInventory>();
            Check(bag != null && bag.PackCount == 12 && bag.BeltCount == 4,
                "Phase 6 pack has 12 slots and a 4-slot belt");
            Check(bag != null && bag.Has("bandage"), "new record starts with the escape kit");
            var body = FindAnyObjectByType<PlayerSurvival>();
            Check(body != null, "survival body present");
            Check(body != null && body.IsBleeding, "new record starts with the crash laceration");
            var missions = FindAnyObjectByType<MissionService>();
            Check(missions != null && missions.Active != null && missions.Active.id == "M1",
                "M1 is the active operation");
            var map = FindAnyObjectByType<WorldMapService>();
            Check(map != null && map.MapTexture != null && map.FogTexture != null,
                "survey map and fog textures exist");
            Check(map != null && map.Regions.Count >= 7 && map.Markers.Count >= 25,
                "survey has regions and markers");
            Check(FindAnyObjectByType<Phase6UI>() != null, "Phase 6 HUD and panels present");
            Check(FindAnyObjectByType<Phase6SaveController>() != null, "Phase 6 save controller present");
            Check(FindObjectsByType<ResourceNode>().Length >= 25,
                "gatherable resource nodes present");
            Check(FindAnyObjectByType<ShelterPoint>() != null, "dune shelter rest point present");
            Check(FindAnyObjectByType<StorageContainer>() != null, "camp storage present");
            Check(FindAnyObjectByType<CraftingStation>() != null, "camp crafting bench present");

            // D19 Act I set pieces and playable mission data in the built player.
            Check(FindAnyObjectByType<D19CampaignWorld>() != null,
                "D19 campaign world installed in the built player");
            Check(GameObject.Find("D19_RoofRepair") != null,
                "D19 shelter roof repair present in the built player");
            Check(GameObject.Find("D19_WaterCollector") != null,
                "D19 Tideline water collector present in the built player");
            Check(GameObject.Find("D19_NPC_Nuwan") != null &&
                  GameObject.Find("D19_NPC_Miri") != null,
                "D19 Tideline NPCs present in the built player");
            Check(GameObject.Find("D19_CableSplice") != null &&
                  GameObject.Find("D19_AntennaAlign") != null,
                "D19 relay splice and antenna present in the built player");
            for (int i = 3; i <= 6; i++)
            {
                bool found = false;
                bool playable = false;
                for (int j = 0; missions != null && j < missions.Definitions.Count; j++)
                {
                    if (missions.Definitions[j] != null &&
                        missions.Definitions[j].id == "M" + i)
                    {
                        found = true;
                        playable = missions.Definitions[j].playable;
                        break;
                    }
                }
                Check(found && playable,
                    "D19 M" + i + " is present and playable in the built player");
            }

            // D20 canonical world layer in the built player.
            D20WorldBootstrap d20 = D20WorldBootstrap.Instance;
            Check(d20 != null && d20.Active,
                "D20 canonical world installed in the built player");
            Check(d20 != null && d20.Visuals != null && d20.Visuals.LandmarkCount == 15,
                "D20 all fifteen canonical landmarks exist in the built player");
            Check(d20 != null && d20.Visuals != null && d20.Visuals.Ocean != null &&
                  d20.Visuals.DistantIsland != null && d20.Visuals.Causeway != null,
                "D20 ocean, scenic HLOD and Act I causeway exist in the built player");
            Check(d20 != null && d20.Streamer != null &&
                  d20.Streamer.GeneratedChunkCount > 0 &&
                  d20.Streamer.IsActISlicePreserved(),
                "D20 terrain streams without rewriting the Act I slice");
            Check(Mathf.Abs(D20WorldLayout.Height(
                    D20WorldLayout.MountVessaPosition.x,
                    D20WorldLayout.MountVessaPosition.y) - 780f) < 0.01f,
                "D20 Mount Vessa measures 780 m in the built player");
            Check(D20WorldLayout.MeasureIslandAreaKm2(160) > 212f,
                "D20 island silhouette measures near 214 km² in the built player");

            // Record a deterministic spawn pose before panels move the cursor.
            // This pose is reused for the gameplay evidence and the frame-time
            // comparison so different runs measure the same view.
            var cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (motor != null)
            {
                spawnPosition = motor.transform.position;
                spawnYaw = motor.transform.eulerAngles.y;
                if (cameraRig != null) cameraRig.SnapBehind(spawnYaw);
            }
            yield return null;
            yield return null;
            yield return Capture("phase6_build_gameplay");

            var ui = FindAnyObjectByType<Phase6UI>();
            if (ui != null)
            {
                Check(!ui.IsOpen, "panels start closed");
                ui.OpenTab(Phase6UI.Tab.Map);
                yield return null;
                Check(ui.IsOpen && ui.ActiveTab == Phase6UI.Tab.Map, "map tab opens");
                Check(Mathf.Approximately(Time.timeScale, 0f), "opening the map pauses play");
                yield return Capture("phase6_survey_map");
                ui.OpenTab(Phase6UI.Tab.Inventory);
                yield return null;
                Check(ui.ActiveTab == Phase6UI.Tab.Inventory, "inventory tab opens");
                yield return Capture("phase6_panel_inventory");
                ui.OpenTab(Phase6UI.Tab.Crafting);
                yield return null;
                Check(ui.ActiveTab == Phase6UI.Tab.Crafting, "crafting tab opens");
                yield return Capture("phase6_panel_crafting");
                ui.OpenTab(Phase6UI.Tab.Journal);
                yield return null;
                Check(ui.ActiveTab == Phase6UI.Tab.Journal, "journal tab opens");
                yield return Capture("phase6_panel_journal");
                ui.OpenTab(Phase6UI.Tab.Missions);
                yield return null;
                Check(ui.ActiveTab == Phase6UI.Tab.Missions, "missions tab opens");
                yield return Capture("phase6_panel_missions");
                ui.OpenTab(Phase6UI.Tab.Settings);
                yield return null;
                Check(ui.ActiveTab == Phase6UI.Tab.Settings, "settings tab opens");
                yield return Capture("phase6_panel_settings");
                ui.Close();
                yield return null;
                Check(!ui.IsOpen && Mathf.Approximately(Time.timeScale, 1f),
                    "closing the panel resumes play");
            }

            if (map != null)
            {
                map.ClearWaypoints();
                bool tracked = map.SetWaypoint(new Vector3(-13f, 2.02f, -72f),
                    "Dune shelter");
                Check(tracked && map.Waypoints.Count == 1, "waypoint set for navigation");
                Check(map.DistanceToWaypoint > 0f, "waypoint distance available");
            }

            if (bag != null && playerRoot != null)
            {
                ResourceNode node = null;
                ResourceNode[] nodes = FindObjectsByType<ResourceNode>();
                for (int i = 0; i < nodes.Length; i++)
                {
                    if (nodes[i] == null) continue;
                    node = nodes[i];
                    break;
                }
                if (node != null)
                {
                    int before = bag.Count(node.ItemId);
                    int yields = node.YieldsRemaining;
                    node.Interact(playerRoot);
                    Check(node.YieldsRemaining == yields - 1, "resource node yields once");
                    Check(bag.Count(node.ItemId) >= before + node.AmountPerGather,
                        "gathered resource enters the pack");
                }
            }

            if (bag != null && body != null && bag.Has("water"))
            {
                float hydrationBefore = body.Hydration;
                bool consumed = bag.Use("water");
                Check(consumed && body.Hydration > hydrationBefore,
                    "water is consumed and restores hydration");
            }

            int craftedBandages = -1;
            if (bag != null && motor != null)
            {
                Check(bag.TryAdd("cloth", 2), "cloth added for the crafting test");
                CraftingRecipe recipe = Phase6Content.GetRecipe("bandage");
                Check(recipe != null, "approved bandage recipe is present");
                if (recipe != null)
                {
                    FieldCraftingKit kit = motor.GetComponent<FieldCraftingKit>();
                    if (kit == null) kit = motor.gameObject.AddComponent<FieldCraftingKit>();
                    int before = bag.Count("bandage");
                    bool crafted = kit.TryCraft(recipe, bag);
                    craftedBandages = bag.Count("bandage");
                    Check(crafted && craftedBandages == before + recipe.outputCount,
                        "approved field recipe crafts bandages");
                }
            }

            // Phase 7A B1: recover the multitool in the built player, use its
            // pry function on the wreck panel, confirm sheet metal is refused,
            // and capture the visible first-person model.
            var multitool = FindAnyObjectByType<MultitoolService>();
            var multitoolView = FindAnyObjectByType<MultitoolView>();
            var campaign = FindAnyObjectByType<CampaignStateService>();
            Check(multitool != null, "multitool service present");
            Check(multitoolView != null, "first-person multitool view present");
            Check(campaign != null, "campaign state service present");
            Check(multitool != null && !multitool.Owned,
                "multitool starts as a wreck pickup");

            MultitoolTarget pryTarget = null;
            MultitoolTarget cutTarget = null;
            MultitoolTarget screwTarget = null;
            MultitoolTarget plateTarget = null;
            foreach (MultitoolTarget target in
                     FindObjectsByType<MultitoolTarget>())
            {
                if (target.Material == ToolTargetMaterial.Wood &&
                    target.RequiredFunction == MultitoolFunction.Pry)
                    pryTarget = target;
                else if (target.Material == ToolTargetMaterial.Cable &&
                         target.RequiredFunction == MultitoolFunction.Cut)
                    cutTarget = target;
                else if (target.Material == ToolTargetMaterial.Fastener &&
                         target.RequiredFunction == MultitoolFunction.Screw)
                    screwTarget = target;
                else if (target.Material == ToolTargetMaterial.MetalPlate)
                    plateTarget = target;
            }
            Check(pryTarget != null, "wreck pry target present");
            Check(cutTarget != null, "wreck cut target present");
            Check(screwTarget != null, "wreck screw target present");
            Check(plateTarget != null, "sheet-metal plate present");

            if (bag != null && multitool != null)
            {
                Check(bag.TryAdd("multitool", 1),
                    "multitool recovered into the pack");
                yield return null;
                Check(multitool.Owned && multitool.Equipped,
                    "multitool acquired and equipped");
                Check(multitoolView != null && multitoolView.Visible,
                    "first-person model visible");
            }

            if (motor != null)
            {
                motor.Teleport(new Vector3(3.5f, 0.2f, -79.5f),
                    Quaternion.Euler(0f, -135f, 0f));
                cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (cameraRig != null) cameraRig.SnapBehind(-135f);
            }
            yield return null;
            yield return null;

            if (multitool != null && pryTarget != null)
            {
                float before = multitool.Condition;
                multitool.SelectFunction(MultitoolFunction.Pry);
                pryTarget.Interact(playerRoot);
                yield return null;
                Check(pryTarget.Complete,
                    "pry interaction completes on a real wreck target");
                Check(multitool.Condition < before,
                    "pry interaction consumes multitool condition");
                Check(multitoolView != null &&
                      multitoolView.LastPlayedFunction == MultitoolFunction.Pry,
                    "first-person model plays the pry motion");
            }

            if (multitool != null && cutTarget != null)
            {
                float before = multitool.Condition;
                multitool.SelectFunction(MultitoolFunction.Cut);
                cutTarget.Interact(playerRoot);
                yield return null;
                Check(cutTarget.Complete,
                    "cut interaction completes on a real wreck target");
                Check(multitool.Condition < before,
                    "cut interaction consumes multitool condition");
            }

            if (multitool != null && screwTarget != null)
            {
                float before = multitool.Condition;
                multitool.SelectFunction(MultitoolFunction.Screw);
                screwTarget.Interact(playerRoot);
                yield return null;
                Check(screwTarget.Complete,
                    "screw interaction completes on a real wreck target");
                Check(multitool.Condition < before,
                    "screw interaction consumes multitool condition");
            }

            if (multitool != null && plateTarget != null)
            {
                float before = multitool.Condition;
                multitool.SelectFunction(MultitoolFunction.Pry);
                plateTarget.Interact(playerRoot);
                yield return null;
                Check(!plateTarget.Complete, "sheet metal refuses the multitool");
                Check(Mathf.Abs(multitool.Condition - before) < 0.001f,
                    "sheet-metal refusal consumes no condition");
                Check(multitool.LastRefusal.ToLowerInvariant().Contains("metal"),
                    "refusal explains that sheet metal cannot be cut");
            }

            if (campaign != null) campaign.SetWorldFlag("p7a_b1_smoke");
            yield return Capture("phase7a_b1_multitool");

            // Phase 7A B3: exercise the official crate, cable and bridge in the
            // built player, not just in the editor. The crate supplies the
            // splice kit, the cable consumes it and wears the multitool, and
            // the bridge evaluates the carried load on its deck trigger.
            var officialCrate = FindAnyObjectByType<SearchableCrate>();
            Check(officialCrate != null, "official crate has SearchableCrate");
            if (officialCrate != null && motor != null)
            {
                motor.Teleport(officialCrate.transform.position +
                               new Vector3(0f, 0.1f, 1.7f),
                    Quaternion.Euler(0f, 180f, 0f));
                cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (cameraRig != null) cameraRig.SnapBehind(180f);
                yield return null;
                yield return null;

                int kitsBefore = bag != null ? bag.Count("splice_kit") : -1;
                officialCrate.Interact(playerRoot);
                yield return null;
                Check(officialCrate.IsSearched, "official crate searched in the built player");
                Check(campaign != null &&
                      campaign.HasWorldFlag("b3.crate.camp.searched"),
                    "crate search flag written in the built player");
                Check(bag != null && bag.Count("splice_kit") > kitsBefore,
                    "crate delivered a splice kit in the built player");
                yield return Capture("phase7a_b3_crate");
            }

            var officialCableObject = GameObject.Find("OFFICIAL_Cable_Camp");
            var officialCable = officialCableObject != null
                ? officialCableObject.GetComponent<SpliceableCable>()
                : null;
            Check(officialCable != null, "official cable has SpliceableCable");
            if (officialCable != null && motor != null && bag != null &&
                multitool != null && bag.Has("splice_kit"))
            {
                motor.Teleport(officialCable.transform.position +
                               new Vector3(0f, 0.1f, 1.8f),
                    Quaternion.Euler(0f, 180f, 0f));
                cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (cameraRig != null) cameraRig.SnapBehind(180f);
                yield return null;
                yield return null;

                int kitsBefore = bag.Count("splice_kit");
                float conditionBefore = multitool.Condition;
                officialCable.Interact(playerRoot);
                yield return null;
                Check(officialCable.IsSpliced, "official cable spliced in the built player");
                Check(bag.Count("splice_kit") == kitsBefore - 1,
                    "cable repair consumed one splice kit in the built player");
                Check(multitool.Condition < conditionBefore,
                    "cable repair consumed multitool condition in the built player");
                Check(campaign != null &&
                      campaign.HasWorldFlag("b3.cable.camp.spliced"),
                    "cable splice flag written in the built player");
                yield return Capture("phase7a_b3_cable");
            }

            var officialBridge = FindAnyObjectByType<BridgeTraversal>();
            Check(officialBridge != null, "official bridge has BridgeTraversal");
            if (officialBridge != null && motor != null && bag != null)
            {
                motor.Teleport(new Vector3(0f, IslandLayout.BridgeCentre.y + 1f,
                    IslandLayout.BridgeCentre.z - 8f), Quaternion.identity);
                cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (cameraRig != null) cameraRig.SnapBehind(0f);
                yield return null;
                yield return null;

                Check(officialBridge.TryCross(bag),
                    "bridge weight test allowed the carried load in the built player");
                Check(campaign != null &&
                      campaign.HasWorldFlag("b3.bridge.stream.crossed"),
                    "bridge cross flag written in the built player");
                yield return Capture("phase7a_b3_bridge");
            }

            // Restore the same pose and camera used for the gameplay capture so
            // the quality comparison is not biased by a rotated view.
            if (motor != null)
            {
                motor.Teleport(spawnPosition, Quaternion.Euler(0f, spawnYaw, 0f));
                cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                if (cameraRig != null) cameraRig.SnapBehind(spawnYaw);
            }
            yield return null;
            yield return null;
            ApplyRequestedQuality();
            yield return MeasurePerformance();

            var saveController = FindAnyObjectByType<Phase6SaveController>();
            float savedHealth = body != null ? body.Health : 0f;
            int savedBandages = bag != null ? bag.Count("bandage") : -1;
            if (motor != null)
            {
                savedPosition = motor.transform.position;
                if (saveController != null)
                {
                    saveController.Save();
                    Check(SaveGameService.TryRead(TestSlot, out SaveData rich) &&
                          rich.version == SaveGameService.CurrentVersion,
                        "current-schema save written by the Phase 6 controller");
                    Check(rich.phase6 != null && rich.phase6.inventory != null &&
                          rich.phase6.inventory.pack.Count == PlayerInventory.PackSlots,
                        "save carries the 12-slot pack");
                    Check(rich.phase6 != null && rich.phase6.map != null &&
                          rich.phase6.map.waypoints != null &&
                          rich.phase6.map.waypoints.Count >= 1,
                        "save carries the survey waypoint");
                    Check(rich.phase6 != null && rich.phase6.missions != null &&
                          rich.phase6.world != null && rich.phase6.world.introSeen,
                        "save carries mission progress and the Phase 6 world state");
                    Check(rich.phase6 != null && rich.phase6.survival != null &&
                          Mathf.Abs(rich.phase6.survival.health - savedHealth) < 0.5f,
                        "save carries the current survival state");
                    Check(rich.phase6 != null && rich.phase6.campaign != null &&
                          rich.phase6.campaign.worldFlags.Contains("p7a_b1_smoke"),
                        "save carries campaign world state");
                    Check(rich.phase6 != null && rich.phase6.campaign != null &&
                          rich.phase6.campaign.worldFlags.Contains("b3.crate.camp.searched") &&
                          rich.phase6.campaign.worldFlags.Contains("b3.cable.camp.spliced") &&
                          rich.phase6.campaign.worldFlags.Contains("b3.bridge.stream.crossed"),
                        "save carries the B3 crate, cable and bridge state");
                    Check(rich.phase6 != null && rich.phase6.tools != null &&
                          rich.phase6.tools.tools.Count >= 1 &&
                          multitool != null &&
                          Mathf.Abs(rich.phase6.tools.tools[0].condition -
                                    multitool.Condition) < 0.01f,
                        "save carries the multitool condition");
                    if (rich.phase6 != null && rich.phase6.tools != null &&
                        rich.phase6.tools.tools.Count >= 1)
                        savedToolCondition = rich.phase6.tools.tools[0].condition;
                    Check(Vector3.Distance(rich.position, savedPosition) < 0.01f,
                        "save read back at the recorded position");
                }
                else
                {
                    Check(false, "Phase 6 save controller available");
                }
            }

            // Settings persistence: write, reload from PlayerPrefs, verify.
            SettingsService.SetMasterVolume(0.42f);
            SettingsService.Load();
            Check(Mathf.Abs(SettingsService.MasterVolume - 0.42f) < 0.001f,
                "master volume persisted through PlayerPrefs");
            SettingsService.SetMasterVolume(originalVolume);
            float originalUiScale = SettingsService.UiScale;
            SettingsService.SetUiScale(1.25f);
            SettingsService.Load();
            Check(Mathf.Abs(SettingsService.UiScale - 1.25f) < 0.001f,
                "UI scale persisted through PlayerPrefs");
            SettingsService.SetUiScale(originalUiScale);

            // Return to the menu and exercise Continue/Load with the real slot.
            SceneManager.LoadScene("MainMenu");
            yield return WaitForScene("MainMenu", 20f);
            yield return new WaitForSecondsRealtime(0.5f);
            var menu2 = FindAnyObjectByType<MainMenuController>();
            Check(menu2 != null, "menu reloaded");
            if (menu2 != null)
            {
                Check(menu2.IsButtonEnabled("CONTINUE"), "CONTINUE enabled with a save present");
                bool loaded = menu2.LoadSlot(TestSlot);
                Check(loaded, "LoadSlot accepted the written save");
                yield return WaitForScene(IslandScene, 45f);
                yield return new WaitForSecondsRealtime(2f);
                var motor2 = FindAnyObjectByType<ThirdPersonController>();
                Check(motor2 != null, "island reloaded from the save");
                if (motor2 != null)
                    Check(Vector3.Distance(motor2.transform.position, savedPosition) < 2.5f,
                        "player restored near the saved position");
                var bag2 = FindAnyObjectByType<PlayerInventory>();
                Check(bag2 != null && savedBandages >= 0 &&
                      bag2.Count("bandage") == savedBandages,
                    "pack contents restored from the Phase 6 save");
                var map2 = FindAnyObjectByType<WorldMapService>();
                Check(map2 != null && map2.Waypoints.Count >= 1,
                    "survey waypoint restored from the Phase 6 save");
                var body2 = FindAnyObjectByType<PlayerSurvival>();
                Check(body2 != null && Mathf.Abs(body2.Health - savedHealth) < 10f,
                    "survival state restored from the Phase 6 save");
                var multitool2 = FindAnyObjectByType<MultitoolService>();
                Check(multitool2 != null && multitool2.Owned,
                    "multitool restored from the save");
                Debug.Log("[SMOKE] tool condition saved=" + savedToolCondition +
                          " loaded=" + (multitool2 != null ? multitool2.Condition : -1f));
                Check(multitool2 != null &&
                      Mathf.Abs(multitool2.Condition - savedToolCondition) < 0.5f,
                    "multitool condition restored from the save");
                var campaign2 = FindAnyObjectByType<CampaignStateService>();
                Check(campaign2 != null && campaign2.HasWorldFlag("p7a_b1_smoke"),
                    "campaign world state restored from the save");
                Check(campaign2 != null &&
                      campaign2.HasWorldFlag("b3.crate.camp.searched") &&
                      campaign2.HasWorldFlag("b3.cable.camp.spliced") &&
                      campaign2.HasWorldFlag("b3.bridge.stream.crossed"),
                    "B3 crate, cable and bridge state restored from the save");
                var crate2 = FindAnyObjectByType<SearchableCrate>();
                Check(crate2 != null && crate2.IsSearched,
                    "searched crate restored from the save");
                var cable2Object = GameObject.Find("OFFICIAL_Cable_Camp");
                var cable2 = cable2Object != null
                    ? cable2Object.GetComponent<SpliceableCable>()
                    : null;
                Check(cable2 != null && cable2.IsSpliced,
                    "spliced cable restored from the save");
                var bridge2 = FindAnyObjectByType<BridgeTraversal>();
                Check(bridge2 != null && bridge2.HasCrossed,
                    "weight-tested bridge crossing restored from the save");
                var view2 = FindAnyObjectByType<MultitoolView>();
                Check(view2 != null && view2.Visible,
                    "first-person model visible after reload");
            }

            SettingsService.SetSkipIntrosSession(originalSkipIntros);
            Finish();
        }

        private static void ApplyRequestedQuality()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-smokeQuality");
            if (index < 0 || index + 1 >= args.Length) return;
            string requested = args[index + 1].ToLowerInvariant();
            int tier;
            switch (requested)
            {
                case "low": tier = 0; break;
                case "medium": tier = 1; break;
                case "high": tier = 2; break;
                case "ultra": tier = 3; break;
                default: return;
            }
            QualityTierController.ApplyQuality(tier);
            SettingsService.AdoptQualityLevel(tier);
            Debug.Log("[SMOKE] quality override " + QualityTierController.TierName(tier));
        }

        private static void ApplyRequestedResolution()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] != "-smokeRes") continue;
                string[] parts = args[i + 1].Split('x', 'X');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int width) &&
                    int.TryParse(parts[1], out int height) &&
                    width >= 320 && height >= 240)
                {
                    Screen.SetResolution(width, height, false);
                }
            }
        }

        private IEnumerator MeasurePerformance()
        {
            // Five seconds of real player frames after a short warm-up. This is a
            // measurement of this machine and build only, not a platform claim.
            QualitySettings.vSyncCount = 0; // measure cost, not the display refresh
            Application.targetFrameRate = 1000; // remove the shipping 120 fps cap for measurement
            yield return new WaitForSecondsRealtime(1.5f);
            var samples = new List<float>(1024);
            float deadline = Time.realtimeSinceStartup + 5f;
            while (Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                float delta = Time.unscaledDeltaTime;
                if (delta > 0f) samples.Add(delta);
            }

            if (samples.Count == 0)
            {
                Check(false, "performance samples collected");
                yield break;
            }

            samples.Sort();
            float total = 0f;
            foreach (float value in samples) total += value;
            float average = total / samples.Count;
            int p95Index = Mathf.Clamp(
                Mathf.FloorToInt(samples.Count * 0.95f), 0, samples.Count - 1);
            float p95 = samples[p95Index];
            Debug.Log(string.Format(
                "[SMOKE] PERF resolution={0}x{1} frames={2} avgFps={3:F1} avgMs={4:F2} vsync=0 " +
                "p95Ms={5:F2} worstMs={6:F2} gpu={7} vram={8}MB tier={9}",
                Screen.width, Screen.height, samples.Count, 1f / average, average * 1000f,
                p95 * 1000f, samples[samples.Count - 1] * 1000f,
                SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize,
                QualitySettings.shadowDistance));
        }

        private IEnumerator WaitForScene(string name, float timeout)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (SceneManager.GetActiveScene().name != name &&
                   Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return null;
        }

        /// <summary>
        /// Allows a batch run to redirect smoke-test screenshots into another
        /// evidence package without changing the default Phase 6 output.
        /// Usage: -evidenceDir &lt;absolute path&gt;
        /// </summary>
        private static void ApplyEvidenceDirOverride()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] != "-evidenceDir") continue;
                if (!string.IsNullOrWhiteSpace(args[i + 1]))
                    evidenceDir = args[i + 1];
                return;
            }
        }

        private IEnumerator Capture(string label)
        {
            Directory.CreateDirectory(evidenceDir);
            string path = Path.Combine(evidenceDir, label + ".png");
            // Let deferred panel destruction, layout rebuild and the canvas
            // update settle before the frame is captured.
            yield return null;
            yield return null;
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForEndOfFrame();
            yield return new WaitForSecondsRealtime(0.4f);
            Check(File.Exists(path), "screenshot " + label);
        }

        private void Check(bool condition, string message)
        {
            if (condition)
            {
                Debug.Log("[SMOKE] PASS " + message);
                return;
            }
            failures++;
            Debug.LogError("[SMOKE] FAIL " + message);
        }

        private void BackupSlot()
        {
            backupPath = SaveGameService.SlotPath(TestSlot) + ".smokebak";
            string slotPath = SaveGameService.SlotPath(TestSlot);
            if (!File.Exists(slotPath)) return;
            try
            {
                File.Copy(slotPath, backupPath, true);
                hadBackup = true;
            }
            catch (Exception error)
            {
                Debug.LogWarning("[SMOKE] could not back up slot: " + error.Message);
            }
        }

        private void RestoreSlot()
        {
            string slotPath = SaveGameService.SlotPath(TestSlot);
            try
            {
                if (hadBackup && File.Exists(backupPath))
                {
                    File.Copy(backupPath, slotPath, true);
                    File.Delete(backupPath);
                }
                else if (File.Exists(slotPath))
                {
                    File.Delete(slotPath);
                }
            }
            catch (Exception error)
            {
                Debug.LogWarning("[SMOKE] could not restore slot: " + error.Message);
            }
        }

        private void Finish()
        {
            SettingsService.SetSkipIntrosSession(originalSkipIntros);
            RestoreSlot();
            int code = failures == 0 ? 0 : 1;
            Debug.Log("[SMOKE] COMPLETE failures=" + failures + " exit=" + code);
            Application.Quit(code);
        }
    }
}
#endif

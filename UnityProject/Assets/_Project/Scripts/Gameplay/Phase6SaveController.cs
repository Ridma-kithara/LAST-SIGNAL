using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Survival
{
    /// <summary>
    /// Owns the version-2 save for the Phase 6 scene. It restores the body,
    /// pack, containers, journal, missions, survey fog, harvested nodes and loose
    /// pickups in one ordered pass, then keeps the active slot current with a
    /// 30-second autosave and immediate saves at meaningful beats (rest, death
    /// recovery, mission change). Phase 4/5 version-1 saves are migrated by
    /// SaveGameService and receive the Phase 6 starting kit.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [DisallowMultipleComponent]
    public sealed class Phase6SaveController : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private ThirdPersonController motor;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerSurvival survival;
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private PlayerAutoSave legacyAutoSave;

        [Header("World")]
        [SerializeField] private MissionService missions;
        [SerializeField] private JournalService journal;
        [SerializeField] private WorldMapService map;
        [SerializeField] private IslandTimeOfDay clock;
        [SerializeField] private IslandWeather weather;
        [SerializeField] private CampaignStateService campaign;
        [SerializeField] private MultitoolService multitool;

        [Header("Autosave")]
        [SerializeField, Min(5f)] private float autosaveInterval = 30f;
        [SerializeField] private bool saveOnStart = true;

        private float carriedSeconds;
        private float sessionStart;
        private float nextSave;
        private bool saving;
        private bool restored;

        public bool HasLoaded { get; private set; }
        public bool RestoredFromDisk { get; private set; }
        public string LastStatus { get; private set; } = "";
        public float TotalSeconds =>
            carriedSeconds + Mathf.Max(0f, Time.unscaledTime - sessionStart);

        private void Awake()
        {
            if (motor == null) motor = FindAnyObjectByType<ThirdPersonController>();
            if (inventory == null) inventory = FindAnyObjectByType<PlayerInventory>();
            if (survival == null) survival = FindAnyObjectByType<PlayerSurvival>();
            if (cameraRig == null) cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (missions == null) missions = FindAnyObjectByType<MissionService>();
            if (journal == null) journal = FindAnyObjectByType<JournalService>();
            if (map == null) map = FindAnyObjectByType<WorldMapService>();
            if (clock == null) clock = FindAnyObjectByType<IslandTimeOfDay>();
            if (weather == null) weather = FindAnyObjectByType<IslandWeather>();
            if (campaign == null) campaign = FindAnyObjectByType<CampaignStateService>();
            if (multitool == null) multitool = FindAnyObjectByType<MultitoolService>();

            // Phase 5's autosave only knows the version-1 fields. It would erase
            // the Phase 6 payload every twenty seconds, so the richer controller
            // replaces it for this scene.
            if (legacyAutoSave == null) legacyAutoSave = GetComponent<PlayerAutoSave>();
            if (legacyAutoSave == null) legacyAutoSave = FindAnyObjectByType<PlayerAutoSave>();
            if (legacyAutoSave != null) legacyAutoSave.enabled = false;
        }

        /// <summary>
        /// Explicit scene wiring used by the editor builder. Awake still falls
        /// back to scene searches so a hand-built test scene works.
        /// </summary>
        public void Configure(ThirdPersonController controller, PlayerInventory bag,
            PlayerSurvival body, ThirdPersonCameraRig rig, PlayerAutoSave legacy,
            MissionService missionService, JournalService journalService,
            WorldMapService mapService, IslandTimeOfDay time, IslandWeather islandWeather,
            CampaignStateService campaignState = null, MultitoolService multitoolService = null)
        {
            motor = controller;
            inventory = bag;
            survival = body;
            cameraRig = rig;
            legacyAutoSave = legacy;
            missions = missionService;
            journal = journalService;
            map = mapService;
            clock = time;
            weather = islandWeather;
            campaign = campaignState;
            multitool = multitoolService;
        }

        private void Start()
        {
            sessionStart = Time.unscaledTime;
            RestoreOrBegin();
            restored = true;
            nextSave = Time.unscaledTime + autosaveInterval;

            if (survival != null)
            {
                survival.Respawned += OnRespawned;
                survival.ShelterReached += OnShelterReached;
            }
            if (missions != null)
            {
                missions.MissionStarted += OnMissionChanged;
                missions.MissionCompleted += OnMissionChanged;
                missions.ObjectiveChanged += OnMissionChanged;
            }

            if (saveOnStart) Save();
        }

        private void OnDestroy()
        {
            if (survival != null)
            {
                survival.Respawned -= OnRespawned;
                survival.ShelterReached -= OnShelterReached;
            }
            if (missions != null)
            {
                missions.MissionStarted -= OnMissionChanged;
                missions.MissionCompleted -= OnMissionChanged;
                missions.ObjectiveChanged -= OnMissionChanged;
            }
        }

        private void Update()
        {
            if (!restored || Time.unscaledTime < nextSave) return;
            nextSave = Time.unscaledTime + autosaveInterval;
            Save();
        }

        private void OnApplicationQuit()
        {
            if (restored) Save();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && restored) Save();
        }

        private void OnRespawned()
        {
            if (map != null && motor != null) map.RevealAt(motor.transform.position, 26f);
            Save();
        }

        private void OnShelterReached()
        {
            RequestAutoSave();
        }

        private void OnMissionChanged(MissionDefinition definition) => Save();
        private void OnMissionChanged(ObjectiveDefinition objective) => Save();

        /// <summary>Schedules a save within the next second instead of waiting.</summary>
        public void RequestAutoSave()
        {
            nextSave = Mathf.Min(nextSave, Time.unscaledTime + 0.75f);
        }

        public void Save()
        {
            if (saving || motor == null) return;
            // Never capture a record while an opening or transition cinematic
            // owns the camera. Otherwise quitting mid-intro would create a
            // "continue" point the player never actually reached.
            if (CinematicBlocksSave()) return;
            saving = true;
            try
            {
                var data = new SaveData
                {
                    slot = GameSession.CurrentSlot,
                    scene = SceneManager.GetActiveScene().name,
                    position = motor.transform.position,
                    yaw = motor.transform.eulerAngles.y,
                    playSeconds = TotalSeconds,
                    phase6 = Capture()
                };
                if (SaveGameService.Write(data))
                {
                    LastStatus = "Saved " + DateTime.Now.ToString("HH:mm:ss");
                    HasLoaded = true;
                }
                else
                {
                    LastStatus = "Save failed";
                    GameNotifications.Show("Could not write the save slot.");
                }
            }
            finally
            {
                saving = false;
            }
        }

        private Phase6SaveState Capture()
        {
            var state = new Phase6SaveState
            {
                survival = survival != null ? survival.Capture() : new SurvivalSnapshot(),
                inventory = inventory != null ? inventory.Capture() : new InventorySnapshot(),
                journal = journal != null ? journal.Capture() : new JournalSnapshot(),
                missions = missions != null ? missions.Capture() : new MissionSnapshot(),
                campaign = campaign != null ? campaign.Capture() : new CampaignSnapshot(),
                tools = new ToolSnapshot(),
                map = map != null ? map.Capture() : new MapSnapshot(),
                resources = ResourceNode.CaptureAll(),
                pickups = ItemPickup.CaptureAll(),
                world = new Phase6WorldSnapshot
                {
                    clockHour = clock != null ? clock.Hour : 9.4f,
                    clockPaused = clock != null && clock.IsPaused,
                    wetness = weather != null ? weather.Wetness : 0f,
                    wind = weather != null ? weather.WindStrength : 0.3f,
                    storm = weather != null && weather.IsStorming,
                    playSeconds = TotalSeconds,
                    introSeen = true
                },
                settings = CaptureSettings()
            };

            StorageContainer[] containers = FindObjectsByType<StorageContainer>();
            for (int i = 0; i < containers.Length; i++)
                if (containers[i] != null) state.storages.Add(containers[i].Capture());
            if (multitool != null && state.tools != null)
                state.tools.tools.Add(multitool.Capture());
            return state;
        }

        private static Phase6SettingsSnapshot CaptureSettings()
        {
            SettingsService.Load();
            return new Phase6SettingsSnapshot
            {
                masterVolume = SettingsService.MasterVolume,
                quality = SettingsService.QualityLevel,
                fullscreen = SettingsService.Fullscreen,
                width = SettingsService.ResolutionWidth,
                height = SettingsService.ResolutionHeight,
                lookSensitivity = SettingsService.LookSensitivity,
                invertY = SettingsService.InvertY,
                subtitles = SettingsService.Subtitles,
                uiScale = SettingsService.UiScale
            };
        }

        private void RestoreOrBegin()
        {
            bool hasFile = File.Exists(SaveGameService.SlotPath(GameSession.CurrentSlot));
            if (!SaveGameService.TryRead(GameSession.CurrentSlot, out SaveData data))
            {
                if (hasFile) QuarantineCorruptSlot();
                // A Continue/Load request must never degrade into a silent new
                // game. If the record cannot be restored, return to the menu
                // with the original file preserved for inspection.
                if (GameSession.PendingContinueTransition || GameSession.HasPendingRestore)
                {
                    GameSession.ClearContinueTransition();
                    GameSession.ClearRestore();
                    GameSession.PendingOpeningCinematic = false;
                    GameNotifications.Show("The signal log could not be restored. Returning to the menu.");
                    SceneManager.LoadScene("MainMenu");
                    return;
                }
                BeginNewGame();
                return;
            }

            RestoredFromDisk = true;

            // SaveData always carries a default Phase6SaveState so older JSON
            // can deserialize without a null reference. introSeen is only true
            // after this controller has captured a real Phase 6 world, which
            // distinguishes a genuine field record from a migrated or
            // externally-written version-2 file.
            bool hasPhase6Payload = data.phase6 != null && data.phase6.world != null &&
                                    data.phase6.world.introSeen &&
                                    !data.phase6.world.migratedFromVersion1;
            Phase6SaveState state = hasPhase6Payload ? data.phase6 : new Phase6SaveState();
            carriedSeconds = Mathf.Max(0f, data.playSeconds);
            GameSession.SessionSeconds = carriedSeconds;

            if (inventory != null) inventory.Restore(state.inventory);
            if (survival != null) survival.Restore(state.survival);
            if (missions != null) missions.Restore(state.missions);
            if (campaign != null) campaign.Restore(state.campaign);
            if (multitool != null && state.tools != null && state.tools.tools.Count > 0)
                multitool.Restore(state.tools.tools[0]);
            if (journal != null)
            {
                journal.Restore(state.journal);
                LoreInspectable.RefreshAllFromJournal();
            }
            if (map != null) map.Restore(state.map);

            if (state.world != null)
            {
                if (clock != null)
                {
                    clock.SetHour(state.world.clockHour);
                    clock.SetPaused(state.world.clockPaused);
                }
                weather?.SetWeather(state.world.wind, state.world.wetness, state.world.storm);
            }

            ResourceNode.RestoreAll(state.resources);
            RestoreStorages(state.storages);

            // The authored pickups are the baseline. Only a genuine Phase 6
            // payload may replace them; a migrated Phase 4/5 record must keep
            // the wreck evidence on the beach.
            if (hasPhase6Payload) ItemPickup.RestoreAll(state.pickups);

            bool migrated = !hasPhase6Payload ||
                            (state.world != null && state.world.migratedFromVersion1);
            if (migrated)
            {
                // Phase 5 carried a position and play time but not a body or a
                // pack. Give Rowan the canonical M1 kit and start the tutorial
                // objective rather than dropping her into an empty inventory.
                if (inventory != null && inventory.Count("bandage") == 0)
                    inventory.GrantStartingKit();
                if (missions != null && missions.Active == null && !missions.IsM1Complete)
                    missions.StartMission("M1");
                GameNotifications.Show("Legacy record migrated to the Phase 6 field kit.");
            }

            Vector3 position = GameSession.HasPendingRestore
                ? GameSession.PendingPosition
                : data.position;
            float yaw = GameSession.HasPendingRestore ? GameSession.PendingYaw : data.yaw;
            PlacePlayer(position, yaw);
            GameSession.ClearRestore();

            if (map != null && motor != null)
                map.DiscoverAt(motor.transform.position, 28f);
            if (string.IsNullOrEmpty(LastStatus)) LastStatus = "Loaded slot " + GameSession.CurrentSlot;
            if (missions != null && missions.Active == null && !missions.IsM1Complete &&
                missions.CompletedMissions.Count == 0)
                missions.StartMission("M1");
            GameNotifications.Show("Record recovered. " + LastStatus + ".");
        }

        private void BeginNewGame()
        {
            RestoredFromDisk = false;
            carriedSeconds = 0f;
            if (inventory != null) inventory.GrantStartingKit();
            if (survival != null) survival.ApplyNewGameState();
            PlacePlayer(IslandLayout.Spawn, 0f);
            // MissionService normally starts M1 in its own Start, but this
            // guard keeps the first objective alive if execution order changes.
            if (missions != null && missions.Active == null && !missions.IsM1Complete)
                missions.StartMission("M1");
            GameNotifications.Show("New record. Search the beach debris and reach shelter.");
            LastStatus = "New record";
        }

        private static bool CinematicBlocksSave()
        {
            return GameSession.CinematicBlockingSave;
        }

        private void PlacePlayer(Vector3 position, float yaw)
        {
            if (motor == null) return;
            Vector3 grounded = position;
            float ground = IslandLayout.Height(position.x, position.z);
            grounded.y = Mathf.Max(position.y, ground + 0.35f);
            motor.Teleport(grounded, Quaternion.Euler(0f, yaw, 0f));
            if (cameraRig != null)
            {
                cameraRig.SnapBehind(yaw);
                cameraRig.ApplyTransform();
            }
        }

        private void RestoreStorages(List<StorageSnapshot> snapshots)
        {
            if (snapshots == null) return;
            StorageContainer[] containers = FindObjectsByType<StorageContainer>();
            for (int i = 0; i < containers.Length; i++)
            {
                StorageContainer container = containers[i];
                if (container == null) continue;
                StorageSnapshot snapshot = snapshots.Find(s =>
                    s != null && s.id == container.StorageId);
                if (snapshot != null) container.Restore(snapshot);
            }
        }

        private void QuarantineCorruptSlot()
        {
            try
            {
                string path = SaveGameService.SlotPath(GameSession.CurrentSlot);
                string quarantine = path + ".corrupt-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
                File.Copy(path, quarantine, true);
                GameNotifications.Show("The save was unreadable and has been set aside.");
                LastStatus = "Unreadable save set aside";
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SAVE] Could not quarantine corrupt slot: " + exception.Message);
            }
        }
    }
}

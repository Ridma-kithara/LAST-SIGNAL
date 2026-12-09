using System;
using System.Collections;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Data;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;
using LastSignal.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastSignal.Survival
{
    /// <summary>
    /// Phase 6 player-facing layer. One runtime-built uGUI hierarchy provides the
    /// survival HUD, compass and objective readout, plus the map, inventory,
    /// crafting, journal, mission, storage and settings panels. Everything is
    /// authored at 1920x1080 with a scalable CanvasScaler, so the same layout is
    /// legible at 1080p and native 3840x2160. Keyboard and mouse drive the panels
    /// now; every action is exposed as a public method so a controller binding
    /// can call the same entry points later.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Phase6UI : MonoBehaviour
    {
        public enum Tab
        {
            Map,
            Inventory,
            Crafting,
            Journal,
            Missions,
            Settings
        }

        public static Phase6UI Instance { get; private set; }

        /// <summary>Read-only state used by smoke tests and future controller bindings.</summary>
        public bool IsOpen => open;
        public Tab ActiveTab => activeTab;

        private static readonly Color Ink = new Color(0.055f, 0.066f, 0.063f, 0.92f);
        private static readonly Color Panel = new Color(0.075f, 0.088f, 0.083f, 0.97f);
        private static readonly Color Card = new Color(0.105f, 0.120f, 0.113f, 0.98f);
        private static readonly Color Line = new Color(0.23f, 0.29f, 0.27f, 0.9f);
        private static readonly Color Paper = new Color(0.88f, 0.89f, 0.84f, 1f);
        private static readonly Color Muted = new Color(0.60f, 0.65f, 0.62f, 1f);
        private static readonly Color Amber = new Color(0.93f, 0.72f, 0.36f, 1f);
        private static readonly Color Cyan = new Color(0.47f, 0.80f, 0.82f, 1f);
        private static readonly Color Danger = new Color(0.84f, 0.35f, 0.29f, 1f);
        private static readonly Color Good = new Color(0.52f, 0.76f, 0.50f, 1f);

        [Header("Wiring")]
        [SerializeField] private ThirdPersonController motor;
        [SerializeField] private PlayerSurvival survival;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private MissionService missions;
        [SerializeField] private JournalService journal;
        [SerializeField] private WorldMapService map;
        [SerializeField] private IslandTimeOfDay clock;
        [SerializeField] private IslandWeather weather;
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private PlayerInteractionBridge interactionBridge;
        [SerializeField] private Phase6SaveController saveController;

        private Font font;
        private Canvas hudCanvas;
        private Canvas panelCanvas;
        private CanvasScaler hudScaler;
        private CanvasScaler panelScaler;
        private GameObject panelRoot;
        private RectTransform contentRoot;
        private Text tabTitle;
        private Text footer;
        private readonly List<Image> tabUnderlines = new List<Image>();
        private readonly List<Text> tabLabels = new List<Text>();
        private GameObject hudRoot;
        private GameObject promptHudCanvas;
        private bool built;
        private bool open;
        private float previousTimeScale = 1f;
        private Tab activeTab = Tab.Map;

        // HUD
        private readonly List<Image> vitalsFills = new List<Image>();
        private readonly RectTransform[] vitalFillRects = new RectTransform[6];
        private readonly Text[] vitalValues = new Text[6];
        private Text objectiveTitle;
        private Text objectiveText;
        private Text objectiveProgress;
        private Text regionText;
        private Text clockText;
        private Text conditionsText;
        private Text weightText;
        private Text toastText;
        private CanvasGroup toastGroup;
        private float toastUntil;
        private RectTransform compassMarks;
        private Text compassWaypoint;
        private Text compassDistance;
        private Text compassHeading;
        private float hudRefresh;

        // Map
        private RectTransform mapViewport;
        private RectTransform mapZoomRoot;
        private RawImage mapBase;
        private RawImage mapFog;
        private RectTransform playerMarker;
        private RectTransform waypointLayer;
        private RectTransform regionLayer;
        private readonly Dictionary<string, RectTransform> markerRects =
            new Dictionary<string, RectTransform>(StringComparer.Ordinal);
        private readonly List<GameObject> mapDynamic = new List<GameObject>();
        private Text mapCoordinates;
        private Text mapStatus;
        private Text mapWaypointList;
        private const float MapPixels = 640f;
        private float mapZoom = 1f;
        private Vector2 mapPan;
        private bool mapDragging;
        private bool mapDragMoved;
        private Vector2 mapDragStart;
        private Vector2 mapPanStart;

        // Inventory
        private MapMarkerKind? markerFilter;
        private int selectedPack = -1;
        private int selectedBelt = -1;
        private bool selectedFromBelt;
        private Text itemName;
        private Text itemMeta;
        private Text itemDescription;
        private Button useButton;
        private Button dropButton;
        private Button storeButton;
        private RectTransform packGrid;
        private RectTransform beltGrid;
        private RectTransform storageSection;
        private RectTransform storageGrid;
        private StorageContainer openStorage;
        private readonly List<GameObject> inventoryDynamic = new List<GameObject>();

        // Crafting
        private CraftingStation openBench;
        private bool benchAvailable;
        private FieldCraftingKit fieldKit;

        // Journal / missions
        private Text journalDetail;
        private Text missionDetail;

        private bool CursorBusy => open;

        private void Awake()
        {
            Instance = this;
            SettingsService.Load();
            font = LoadFont();
            ResolveWiring();
            EnsureEventSystem();
            BuildHud();
            BuildPanel();
            ApplyUiScale();
            SettingsService.Changed += ApplyUiScale;
            GameEventBus.Subscribe<NotificationEvent>(OnNotificationEvent);
            GameEventBus.Subscribe<OpenCraftingEvent>(OnOpenCrafting);
            GameEventBus.Subscribe<OpenStorageEvent>(OnOpenStorage);
            if (inventory != null) inventory.Changed += OnInventoryChanged;
            if (missions != null) missions.Changed += OnMissionsChanged;
            if (map != null) map.Changed += OnMapChanged;
            if (journal != null) journal.Changed += OnJournalChanged;
            if (survival != null) survival.Changed += OnSurvivalChanged;
            SetPanelVisible(false);
            SetCursorLocked(true);
        }

        private void Start()
        {
            RefreshAll();
            if (openStorage != null) OpenStorage(openStorage);
        }

        private void OnDestroy()
        {
            SettingsService.Changed -= ApplyUiScale;
            GameEventBus.Unsubscribe<NotificationEvent>(OnNotificationEvent);
            GameEventBus.Unsubscribe<OpenCraftingEvent>(OnOpenCrafting);
            GameEventBus.Unsubscribe<OpenStorageEvent>(OnOpenStorage);
            if (inventory != null) inventory.Changed -= OnInventoryChanged;
            if (missions != null) missions.Changed -= OnMissionsChanged;
            if (map != null) map.Changed -= OnMapChanged;
            if (journal != null) journal.Changed -= OnJournalChanged;
            if (survival != null) survival.Changed -= OnSurvivalChanged;
            if (open) Time.timeScale = previousTimeScale;
            if (Instance == this) Instance = null;
        }

        private void ResolveWiring()
        {
            if (motor == null) motor = FindAnyObjectByType<ThirdPersonController>();
            if (survival == null) survival = FindAnyObjectByType<PlayerSurvival>();
            if (inventory == null) inventory = FindAnyObjectByType<PlayerInventory>();
            if (missions == null) missions = FindAnyObjectByType<MissionService>();
            if (journal == null) journal = FindAnyObjectByType<JournalService>();
            if (map == null) map = FindAnyObjectByType<WorldMapService>();
            if (clock == null) clock = FindAnyObjectByType<IslandTimeOfDay>();
            if (weather == null) weather = FindAnyObjectByType<IslandWeather>();
            if (cameraRig == null) cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (interactionBridge == null)
                interactionBridge = FindAnyObjectByType<PlayerInteractionBridge>();
            if (saveController == null) saveController = FindAnyObjectByType<Phase6SaveController>();
            if (fieldKit == null && motor != null) fieldKit = motor.GetComponent<FieldCraftingKit>();
            if (interactionBridge != null)
            {
                PromptHud hud = interactionBridge.Hud as PromptHud;
                if (hud != null)
                {
                    hud.BuildIfMissing();
                    Transform canvas = hud.transform.Find("HUD_Canvas");
                    if (canvas != null)
                    {
                        promptHudCanvas = canvas.gameObject;
                        // The Phase 4 controls line duplicates the Phase 6 help
                        // line and collides with the vitals card at 1080p.
                        Transform legacyControls = canvas.Find("ControlsLabel");
                        if (legacyControls != null) legacyControls.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void Update()
        {
            HandleInput();
            UpdateHud();
            if (open && activeTab == Tab.Map) UpdateMapInteraction();
        }

        // ------------------------------------------------------------- input

        private void HandleInput()
        {
            if (CinematicGate.Active) return;
            if (open)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (openStorage != null || openBench != null)
                    {
                        openStorage = null;
                        openBench = null;
                        ShowTab(activeTab);
                    }
                    else Close();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.M)) ShowTab(Tab.Map);
                else if (Input.GetKeyDown(KeyCode.I)) ShowTab(Tab.Inventory);
                else if (Input.GetKeyDown(KeyCode.C)) ShowTab(Tab.Crafting);
                else if (Input.GetKeyDown(KeyCode.J)) ShowTab(Tab.Journal);
                else if (Input.GetKeyDown(KeyCode.L)) ShowTab(Tab.Missions);
                if (activeTab == Tab.Map)
                {
                    if (Input.GetKeyDown(KeyCode.R)) ResetMapView();
                    if (Input.GetKeyDown(KeyCode.F)) CycleFilter();
                    if (Input.GetKeyDown(KeyCode.T)) TrackObjective();
                    if (Input.GetKeyDown(KeyCode.X)) ClearWaypoints();
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.M)) OpenTab(Tab.Map);
            else if (Input.GetKeyDown(KeyCode.I)) OpenTab(Tab.Inventory);
            else if (Input.GetKeyDown(KeyCode.J)) OpenTab(Tab.Journal);
            else if (Input.GetKeyDown(KeyCode.L)) OpenTab(Tab.Missions);
            else if (Input.GetKeyDown(KeyCode.C)) OpenCraftingNearby();
            else if (Input.GetKeyDown(KeyCode.Escape)) OpenTab(Tab.Settings);
            else if (Input.GetKeyDown(KeyCode.F5) && saveController != null)
            {
                saveController.Save();
                OnNotification("Record saved.");
            }
        }

        public void OpenTab(Tab tab)
        {
            if (!open)
            {
                open = true;
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                SetPanelVisible(true);
                SetCursorLocked(false);
                if (interactionBridge != null) interactionBridge.ReadPlayerInput = false;
                if (promptHudCanvas != null) promptHudCanvas.SetActive(false);
                if (motor != null) motor.ControlEnabled = false;
                if (cameraRig != null) cameraRig.ReadPlayerInput = false;
            }
            ShowTab(tab);
        }

        public void ToggleMap() => Toggle(Tab.Map);
        public void ToggleInventory() => Toggle(Tab.Inventory);
        public void ToggleJournal() => Toggle(Tab.Journal);
        public void ToggleMissions() => Toggle(Tab.Missions);
        public void ToggleCrafting() => Toggle(Tab.Crafting);

        /// <summary>
        /// Hides the gameplay HUD and prompt canvas while a cinematic owns the
        /// screen, without destroying or rebuilding any UI state. The cinematic
        /// system calls this with false when it hands control back.
        /// </summary>
        public void SetCinematicMode(bool active)
        {
            CinematicMode = active;
            if (active && open) Close();
            if (hudRoot != null) hudRoot.SetActive(!active);
            if (promptHudCanvas != null) promptHudCanvas.SetActive(!active);
        }

        /// <summary>True while a cinematic owns the HUD.</summary>
        public bool CinematicMode { get; private set; }

        private void Toggle(Tab tab)
        {
            if (open && activeTab == tab) Close();
            else OpenTab(tab);
        }

        public void Close()
        {
            if (!open) return;
            open = false;
            openStorage = null;
            openBench = null;
            Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
            SetPanelVisible(false);
            SetCursorLocked(true);
            if (interactionBridge != null) interactionBridge.ReadPlayerInput = true;
            if (promptHudCanvas != null) promptHudCanvas.SetActive(true);
            if (motor != null && (survival == null || !survival.IsDead))
                motor.ControlEnabled = true;
            if (cameraRig != null && (survival == null || !survival.IsDead))
                cameraRig.ReadPlayerInput = true;
        }

        public void OpenStorage(StorageContainer container)
        {
            openStorage = container;
            openBench = null;
            OpenTab(Tab.Inventory);
        }

        public void OpenCrafting(CraftStation station)
        {
            benchAvailable = station == CraftStation.CampBench;
            if (!benchAvailable) openBench = null;
            OpenTab(Tab.Crafting);
        }

        private void OpenCraftingNearby()
        {
            openBench = null;
            benchAvailable = false;
            if (motor != null)
            {
                CraftingStation[] stations = FindObjectsByType<CraftingStation>();
                for (int i = 0; i < stations.Length; i++)
                {
                    if (stations[i] == null ||
                        stations[i].Station != CraftStation.CampBench) continue;
                    if (Vector3.Distance(motor.transform.position,
                            stations[i].transform.position) <= 4.5f)
                    {
                        openBench = stations[i];
                        benchAvailable = true;
                        break;
                    }
                }
            }
            OpenTab(Tab.Crafting);
        }

        private void SetPanelVisible(bool visible)
        {
            if (panelRoot != null) panelRoot.SetActive(visible);
            // The full-screen panels carry their own status; hiding the HUD
            // removes compass and vitals bleed-through behind translucent cards.
            if (hudRoot != null) hudRoot.SetActive(!visible);
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        // --------------------------------------------------------------- HUD

        private void BuildHud()
        {
            hudCanvas = CreateCanvas("PHASE6_HUD", 90, out hudScaler);
            hudRoot = CreateRect(hudCanvas.transform, "HUDRoot", Vector2.zero,
                Vector2.one, Vector2.zero, Vector2.zero).gameObject;

            // Objective card, top-left.
            RectTransform objective = CreatePanel(hudRoot.transform, "Objective",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -34f),
                new Vector2(560f, 126f));
            objective.pivot = new Vector2(0f, 1f);
            CreateText(objective, "Kicker", "ACTIVE OBJECTIVE", 15, TextAnchor.UpperLeft,
                Amber);
            objectiveTitle = CreateText(objective, "Title", "", 23, TextAnchor.UpperLeft,
                Paper);
            objectiveText = CreateText(objective, "Text", "", 19, TextAnchor.UpperLeft,
                Paper);
            objectiveProgress = CreateText(objective, "Progress", "", 16, TextAnchor.LowerRight,
                Muted);
            Place(objectiveTitle.rectTransform, new Vector2(22f, -30f), new Vector2(516f, 30f));
            Place(objectiveText.rectTransform, new Vector2(22f, -60f), new Vector2(516f, 40f));
            Place(objectiveProgress.rectTransform, new Vector2(22f, 8f), new Vector2(516f, 24f));

            // Region, clock and weather, top-right.
            RectTransform region = CreatePanel(hudRoot.transform, "Region",
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-34f, -34f),
                new Vector2(420f, 92f));
            region.pivot = new Vector2(1f, 1f);
            regionText = CreateText(region, "RegionText", "", 24, TextAnchor.UpperRight, Paper);
            clockText = CreateText(region, "ClockText", "", 17, TextAnchor.LowerRight, Amber);
            Place(regionText.rectTransform, new Vector2(18f, -14f), new Vector2(384f, 32f));
            Place(clockText.rectTransform, new Vector2(18f, 8f), new Vector2(384f, 24f));

            // Compass strip, top-centre.
            RectTransform compassFrame = CreatePanel(hudRoot.transform, "Compass",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f),
                new Vector2(780f, 74f));
            compassFrame.pivot = new Vector2(0.5f, 1f);
            var mask = compassFrame.gameObject.AddComponent<RectMask2D>();
            mask.padding = Vector4.zero;
            compassMarks = CreateRect(compassFrame, "Marks", new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 50f));
            BuildCompassMarks();
            compassHeading = CreateText(compassFrame, "Heading", "", 15, TextAnchor.UpperCenter,
                Amber);
            Place(compassHeading.rectTransform, new Vector2(0f, -4f), new Vector2(760f, 20f));
            compassWaypoint = CreateText(compassFrame, "Waypoint", "◆", 21, TextAnchor.MiddleCenter,
                Cyan);
            Place(compassWaypoint.rectTransform, new Vector2(0f, 16f), new Vector2(30f, 30f));
            compassDistance = CreateText(compassFrame, "Distance", "", 14, TextAnchor.LowerCenter,
                Cyan);
            Place(compassDistance.rectTransform, new Vector2(0f, 2f), new Vector2(200f, 20f));

            // Vitals, bottom-left.
            RectTransform vitals = CreatePanel(hudRoot.transform, "Vitals",
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(34f, 34f),
                new Vector2(430f, 214f));
            vitals.pivot = Vector2.zero;
            CreateText(vitals, "VitalsKicker", "ROWAN  ·  FIELD CONDITION", 14,
                TextAnchor.UpperLeft, Muted);
            string[] labels = { "HEALTH", "STAMINA", "WATER", "CALORIES", "WARMTH", "REST" };
            Color[] colors =
            {
                new Color(0.86f, 0.38f, 0.31f), new Color(0.90f, 0.69f, 0.29f),
                new Color(0.31f, 0.67f, 0.82f), new Color(0.73f, 0.65f, 0.37f),
                new Color(0.85f, 0.52f, 0.30f), new Color(0.50f, 0.58f, 0.84f)
            };
            for (int i = 0; i < 6; i++)
            {
                float y = -28f - i * 28f;
                Text label = CreateText(vitals, "Label" + i, labels[i], 13,
                    TextAnchor.MiddleLeft, Muted);
                Place(label.rectTransform, new Vector2(18f, y), new Vector2(82f, 20f));
                RectTransform track = CreateRect(vitals, "Track" + i, new Vector2(0f, 1f),
                    new Vector2(0f, 1f), new Vector2(104f, y), new Vector2(238f, 10f));
                track.pivot = new Vector2(0f, 0.5f);
                Image trackImage = track.gameObject.AddComponent<Image>();
                trackImage.color = new Color(0.16f, 0.19f, 0.18f, 1f);
                trackImage.raycastTarget = false;
                RectTransform fill = CreateRect(track, "Fill", Vector2.zero,
                    new Vector2(0f, 1f), Vector2.zero, new Vector2(238f, 0f));
                Image fillImage = fill.gameObject.AddComponent<Image>();
                fillImage.color = colors[i];
                fillImage.raycastTarget = false;
                vitalFillRects[i] = fill;
                vitalValues[i] = CreateText(vitals, "Value" + i, "", 13,
                    TextAnchor.MiddleRight, Paper);
                Place(vitalValues[i].rectTransform, new Vector2(346f, y),
                    new Vector2(62f, 20f));
            }
            conditionsText = CreateText(vitals, "Conditions", "", 14, TextAnchor.LowerLeft,
                Danger);
            // Anchor the condition line to the bottom of the card. Place() uses
            // a top-left anchor, which put BLEEDING over the ROWAN kicker.
            conditionsText.rectTransform.anchorMin = new Vector2(0f, 0f);
            conditionsText.rectTransform.anchorMax = new Vector2(0f, 0f);
            conditionsText.rectTransform.pivot = new Vector2(0f, 0f);
            conditionsText.rectTransform.anchoredPosition = new Vector2(18f, 8f);
            conditionsText.rectTransform.sizeDelta = new Vector2(394f, 18f);

            // Pack load and controls, bottom-right.
            weightText = CreateText(hudRoot.transform, "Weight", "", 16, TextAnchor.LowerRight,
                Paper);
            RectTransform weightRect = weightText.rectTransform;
            weightRect.anchorMin = new Vector2(1f, 0f);
            weightRect.anchorMax = new Vector2(1f, 0f);
            weightRect.pivot = new Vector2(1f, 0f);
            weightRect.anchoredPosition = new Vector2(-34f, 34f);
            weightRect.sizeDelta = new Vector2(430f, 24f);

            Text help = CreateText(hudRoot.transform, "Help",
                "WASD move   Shift sprint   Space jump   E interact   Q cycle   " +
                "M map   I pack   J journal   L missions   C craft   Esc settings",
                14, TextAnchor.LowerRight, new Color(0.78f, 0.80f, 0.76f, 0.75f));
            RectTransform helpRect = help.rectTransform;
            helpRect.anchorMin = new Vector2(1f, 0f);
            helpRect.anchorMax = new Vector2(1f, 0f);
            helpRect.pivot = new Vector2(1f, 0f);
            helpRect.anchoredPosition = new Vector2(-34f, 60f);
            helpRect.sizeDelta = new Vector2(1080f, 22f);

            // Toast, below compass.
            RectTransform toastPanel = CreatePanel(hudRoot.transform, "Toast",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -122f),
                new Vector2(900f, 44f));
            toastPanel.pivot = new Vector2(0.5f, 1f);
            toastGroup = toastPanel.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;
            toastText = CreateText(toastPanel, "ToastText", "", 19, TextAnchor.MiddleCenter,
                Amber);
            Stretch(toastText.rectTransform, 18f, 6f);
        }

        private void BuildCompassMarks()
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            for (int cycle = -1; cycle <= 1; cycle++)
            {
                for (int i = 0; i < 8; i++)
                {
                    float degree = i * 45f + cycle * 360f;
                    float x = degree * 2f;
                    bool cardinal = i % 2 == 0;
                    Text mark = CreateText(compassMarks, "Mark" + cycle + "_" + i,
                        names[i], cardinal ? 20 : 15, TextAnchor.MiddleCenter,
                        cardinal ? Paper : Muted);
                    RectTransform rect = mark.rectTransform;
                    rect.anchorMin = new Vector2(0.5f, 0.5f);
                    rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.anchoredPosition = new Vector2(x, 0f);
                    rect.sizeDelta = new Vector2(64f, 32f);
                }
            }
        }

        private void UpdateHud()
        {
            if (toastGroup != null)
            {
                float remaining = toastUntil - Time.unscaledTime;
                float alpha = remaining <= 0f ? 0f : Mathf.Clamp01(remaining / 0.4f);
                toastGroup.alpha = Mathf.MoveTowards(toastGroup.alpha, alpha,
                    Time.unscaledDeltaTime * 4f);
            }

            float heading = map != null ? map.PlayerHeading : 0f;
            if (compassMarks != null)
                compassMarks.anchoredPosition = new Vector2(-heading * 2f, 0f);
            if (compassHeading != null)
                compassHeading.text = CompassName(heading) + "  " + Mathf.RoundToInt(heading) + "°";
            if (compassWaypoint != null && compassDistance != null)
            {
                bool hasWaypoint = map != null && map.Waypoints.Count > 0;
                compassWaypoint.gameObject.SetActive(hasWaypoint);
                compassDistance.gameObject.SetActive(hasWaypoint);
                if (hasWaypoint)
                {
                    float delta = Mathf.Repeat(map.BearingToWaypoint - heading + 540f, 360f) - 180f;
                    float x = Mathf.Clamp(delta * 2f, -350f, 350f);
                    compassWaypoint.rectTransform.anchoredPosition = new Vector2(x, 16f);
                    compassWaypoint.text = Mathf.Abs(delta) > 45f
                        ? (delta > 0f ? "▶" : "◀")
                        : "◆";
                    compassDistance.text = Mathf.RoundToInt(map.DistanceToWaypoint) + " m";
                }
            }

            hudRefresh -= Time.unscaledDeltaTime;
            if (hudRefresh > 0f) return;
            hudRefresh = 0.12f;
            if (survival != null)
            {
                SetVital(0, survival.Health, survival.Health.ToString("0"));
                SetVital(1, survival.Stamina, survival.Stamina.ToString("0"));
                SetVital(2, survival.Hydration, survival.Hydration.ToString("0"));
                SetVital(3, survival.Calories, survival.Calories.ToString("0"));
                SetVital(4, survival.Warmth, survival.Warmth.ToString("0"));
                SetVital(5, survival.Rest, survival.Rest.ToString("0"));
                conditionsText.text = ConditionLine(survival);
                conditionsText.color = survival.IsBleeding || survival.IsInfected ||
                                       survival.IsFractured ? Danger : Muted;
            }
            if (map != null) regionText.text = map.CurrentRegionName.ToUpperInvariant();
            if (clock != null)
            {
                int hours = Mathf.FloorToInt(clock.Hour);
                int minutes = Mathf.FloorToInt((clock.Hour - hours) * 60f);
                clockText.text = hours.ToString("00") + ":" + minutes.ToString("00") +
                                 "  ·  " + (clock.IsNight ? "NIGHT" : "DAY") +
                                 (weather != null && weather.IsStorming ? "  ·  SQUALL" : "");
            }
            if (inventory != null)
                weightText.text = "PACK " + inventory.Weight.ToString("0.0") + " / " +
                                  PlayerInventory.WeightCapacity.ToString("0") + " kg   ·   " +
                                  inventory.LoadTier.ToString().ToUpperInvariant();
            if (missions != null)
            {
                MissionDefinition mission = missions.Active;
                objectiveTitle.text = mission != null
                    ? mission.id + "  ·  " + mission.title
                    : "NO ACTIVE OBJECTIVE";
                ObjectiveDefinition objective = missions.CurrentObjective;
                objectiveText.text = objective != null ? objective.text : "Review the log at a shelter.";
                objectiveProgress.text = mission != null
                    ? missions.CompletedPrimaryCount + " / " + missions.PrimaryCount + " PRIMARY"
                    : "";
            }
        }

        private void SetVital(int index, float value, string label)
        {
            float fraction = Mathf.Clamp01(value / 100f);
            RectTransform rect = vitalFillRects[index];
            if (rect != null)
            {
                Vector2 size = rect.sizeDelta;
                size.x = 238f * fraction;
                rect.sizeDelta = size;
            }
            if (vitalValues[index] != null) vitalValues[index].text = label;
        }

        private static string ConditionLine(PlayerSurvival body)
        {
            if (body.IsDead) return "SIGNAL LOST";
            var parts = new List<string>();
            if (body.IsBleeding) parts.Add("BLEEDING");
            if (body.IsInfected) parts.Add("INFECTED");
            if (body.IsFractured) parts.Add("FRACTURE");
            if (body.IsIll) parts.Add("ILL");
            if (body.IsExhausted) parts.Add("EXHAUSTED");
            if (body.IsSheltered) parts.Add("SHELTERED");
            if (body.ActiveHazards.Count > 0) parts.Add(string.Join("/",
                body.ActiveHazards).ToUpperInvariant());
            return parts.Count == 0 ? "STABLE" : string.Join("  ·  ", parts);
        }

        private static string CompassName(float heading)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int index = Mathf.RoundToInt(Mathf.Repeat(heading, 360f) / 45f) % 8;
            return names[index];
        }

        // ------------------------------------------------------------- panel

        private void BuildPanel()
        {
            panelCanvas = CreateCanvas("PHASE6_PANEL", 220, out panelScaler);
            panelRoot = CreateRect(panelCanvas.transform, "PanelRoot", Vector2.zero,
                Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            Image dim = panelRoot.AddComponent<Image>();
            dim.color = new Color(0.01f, 0.015f, 0.014f, 0.72f);
            dim.raycastTarget = true;

            RectTransform frame = CreatePanel(panelRoot.transform, "Frame",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(1700f, 920f));
            frame.gameObject.AddComponent<RectMask2D>();

            RectTransform header = CreateRect(frame, "Header", new Vector2(0f, 1f),
                new Vector2(1f, 1f), new Vector2(0f, -40f), new Vector2(0f, 80f));
            Image headerImage = header.gameObject.AddComponent<Image>();
            headerImage.color = Ink;
            tabTitle = CreateText(header, "Title", "FIELD MAP", 30, TextAnchor.MiddleLeft,
                Paper);
            Place(tabTitle.rectTransform, new Vector2(32f, -8f), new Vector2(1000f, 64f));
            Text closeHint = CreateText(header, "CloseHint", "ESC TO CLOSE", 15,
                TextAnchor.MiddleRight, Muted);
            closeHint.rectTransform.anchorMin = new Vector2(1f, 1f);
            closeHint.rectTransform.anchorMax = new Vector2(1f, 1f);
            closeHint.rectTransform.pivot = new Vector2(1f, 0.5f);
            closeHint.rectTransform.anchoredPosition = new Vector2(-190f, -40f);
            closeHint.rectTransform.sizeDelta = new Vector2(160f, 64f);
            Button closeButton = CreateButton(header, "CloseButton", "CLOSE", 15,
                new Vector2(150f, 40f), Vector2.zero, Close);
            RectTransform closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 1f);
            closeRect.anchorMax = new Vector2(1f, 1f);
            closeRect.pivot = new Vector2(1f, 0.5f);
            closeRect.anchoredPosition = new Vector2(-24f, -40f);

            RectTransform tabs = CreateRect(frame, "Tabs", new Vector2(0f, 1f),
                new Vector2(1f, 1f), new Vector2(0f, -112f), new Vector2(0f, 64f));
            Image tabsImage = tabs.gameObject.AddComponent<Image>();
            tabsImage.color = new Color(0.06f, 0.075f, 0.07f, 1f);
            string[] names = { "MAP  [M]", "PACK  [I]", "CRAFT  [C]", "JOURNAL  [J]",
                "MISSIONS  [L]", "SETTINGS  [ESC]" };
            for (int i = 0; i < names.Length; i++)
            {
                int captured = i;
                Button button = CreateButton(tabs, "Tab" + i, names[i], 16,
                    new Vector2(248f, 44f), new Vector2(18f + i * 258f, 0f),
                    () => ShowTab((Tab)captured));
                RectTransform tabRect = button.GetComponent<RectTransform>();
                tabRect.pivot = new Vector2(0f, 0.5f);
                Image underline = CreateImage(tabRect, "Active", Amber, new Vector2(0f, 4f),
                    new Vector2(0f, 0f), new Vector2(0f, 2f));
                underline.rectTransform.anchorMin = new Vector2(0f, 0f);
                underline.rectTransform.anchorMax = new Vector2(1f, 0f);
                underline.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                underline.rectTransform.anchoredPosition = new Vector2(0f, 2f);
                underline.rectTransform.sizeDelta = new Vector2(0f, 4f);
                tabUnderlines.Add(underline);
                Text label = button.transform.Find("Label").GetComponent<Text>();
                tabLabels.Add(label);
            }

            contentRoot = CreateRect(frame, "Content", Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            contentRoot.offsetMin = new Vector2(0f, 64f);
            contentRoot.offsetMax = new Vector2(0f, -152f);

            RectTransform footerBar = CreateRect(frame, "Footer", new Vector2(0f, 0f),
                new Vector2(1f, 0f), new Vector2(0f, 32f), new Vector2(0f, 64f));
            Image footerImage = footerBar.gameObject.AddComponent<Image>();
            footerImage.color = Ink;
            footer = CreateText(footerBar, "FooterText", "", 16, TextAnchor.MiddleLeft, Muted);
            Place(footer.rectTransform, new Vector2(28f, -5f), new Vector2(1640f, 54f));
        }

        private void ShowTab(Tab tab)
        {
            activeTab = tab;
            if (tabTitle == null) return;
            switch (tab)
            {
                case Tab.Map: tabTitle.text = "TIDEWATCH SURVEY"; BuildMapPanel(); break;
                case Tab.Inventory: tabTitle.text = "PACK AND BELT"; BuildInventoryPanel(); break;
                case Tab.Crafting: tabTitle.text = "FIELD CRAFT"; BuildCraftingPanel(); break;
                case Tab.Journal: tabTitle.text = "FIELD JOURNAL"; BuildJournalPanel(); break;
                case Tab.Missions: tabTitle.text = "OPERATIONS LOG"; BuildMissionsPanel(); break;
                default: tabTitle.text = "SETTINGS AND RECORD"; BuildSettingsPanel(); break;
            }
            SetFooter(tab);
            for (int i = 0; i < tabUnderlines.Count; i++)
            {
                bool active = i == (int)tab;
                if (tabUnderlines[i] != null)
                    tabUnderlines[i].enabled = active;
                if (i < tabLabels.Count && tabLabels[i] != null)
                    tabLabels[i].color = active ? Amber : Paper;
            }
            Canvas.ForceUpdateCanvases();
            if (contentRoot != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRoot);
        }

        private void SetFooter(Tab tab)
        {
            switch (tab)
            {
                case Tab.Map:
                    footer.text = "Scroll zoom   Drag pan   Click charted ground to set a waypoint   " +
                                  "R reset   F filter   T track objective   X clear waypoints";
                    break;
                case Tab.Inventory:
                    footer.text = "Click a slot to select   Use, drop or store the selected stack. " +
                                  "Quest items cannot be dropped.";
                    break;
                case Tab.Crafting:
                    footer.text = benchAvailable
                        ? "Camp bench recipes and field recipes are available here."
                        : "Field recipes are always available. Camp bench recipes need the Tideline bench.";
                    break;
                case Tab.Journal:
                    footer.text = "Observation fills the journal. Look at calm wildlife long enough to record it.";
                    break;
                case Tab.Missions:
                    footer.text = "M1 and the recoverable beats of M2 are playable in this southern slice. " +
                                  "Later missions stay locked until their content exists.";
                    break;
                default:
                    footer.text = "Settings persist in PlayerPrefs and in the version-2 save. " +
                                  "F5 saves immediately when the panel is closed.";
                    break;
            }
        }

        private void ClearContent()
        {
            // Deactivate before the deferred Destroy so the previous tab cannot
            // render for a frame underneath the new one.
            for (int i = contentRoot.childCount - 1; i >= 0; i--)
            {
                GameObject child = contentRoot.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
            mapDynamic.Clear();
            markerRects.Clear();
            inventoryDynamic.Clear();
        }

        // ---------------------------------------------------------------- map

        private void BuildMapPanel()
        {
            ClearContent();
            RectTransform viewportFrame = CreatePanel(contentRoot, "MapFrame",
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(24f, 0f),
                new Vector2(860f, -24f));
            viewportFrame.pivot = new Vector2(0f, 0.5f);
            mapViewport = CreateRect(viewportFrame, "Viewport", Vector2.zero, Vector2.one,
                new Vector2(10f, 10f), new Vector2(-10f, -10f));
            mapViewport.gameObject.AddComponent<RectMask2D>();
            mapZoomRoot = CreateRect(mapViewport, "ZoomRoot", new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(MapPixels, MapPixels));
            mapBase = CreateRawImage(mapZoomRoot, "Survey", map != null ? map.MapTexture : null,
                Color.white);
            Stretch(mapBase.rectTransform, 0f, 0f);
            mapFog = CreateRawImage(mapZoomRoot, "Fog", map != null ? map.FogTexture : null,
                Color.white);
            Stretch(mapFog.rectTransform, 0f, 0f);
            mapBase.raycastTarget = false;
            mapFog.raycastTarget = false;

            regionLayer = CreateRect(mapZoomRoot, "Regions", Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            waypointLayer = CreateRect(mapZoomRoot, "Waypoints", Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            if (map != null)
            {
                for (int i = 0; i < map.Regions.Count; i++)
                {
                    MapRegion region = map.Regions[i];
                    Text label = CreateText(regionLayer, "Region_" + region.id, region.name, 13,
                        TextAnchor.MiddleCenter, new Color(0.95f, 0.93f, 0.82f, 0.85f));
                    RectTransform rect = label.rectTransform;
                    rect.anchorMin = new Vector2(0.5f, 0.5f);
                    rect.anchorMax = new Vector2(0.5f, 0.5f);
                    Vector2 local = MapLocal(new Vector3(region.centerX, 0f, region.centerZ));
                    rect.anchoredPosition = local;
                    rect.sizeDelta = new Vector2(170f, 24f);
                    mapDynamic.Add(label.gameObject);
                }
                for (int i = 0; i < map.Markers.Count; i++)
                {
                    MapMarker marker = map.Markers[i];
                    if (marker.kind == MapMarkerKind.Resource && i > 10) continue;
                    Image dot = CreateImage(mapZoomRoot, "Marker_" + marker.id,
                        MarkerColor(marker.kind), new Vector2(14f, 14f),
                        new Vector2(0.5f, 0.5f), MapLocal(new Vector3(marker.x, 0f, marker.z)));
                    dot.raycastTarget = false;
                    markerRects[marker.id] = dot.rectTransform;
                }
                playerMarker = CreateText(mapZoomRoot, "PlayerMarker", "▲", 28,
                    TextAnchor.MiddleCenter, Cyan).rectTransform;
                playerMarker.anchorMin = new Vector2(0.5f, 0.5f);
                playerMarker.anchorMax = new Vector2(0.5f, 0.5f);
                playerMarker.sizeDelta = new Vector2(40f, 40f);
            }

            RectTransform side = CreatePanel(contentRoot, "MapSide", new Vector2(0f, 0f),
                new Vector2(0f, 1f), new Vector2(900f, 0f), new Vector2(760f, -24f));
            side.pivot = new Vector2(0f, 0.5f);
            mapCoordinates = CreateText(side, "Coordinates", "", 18, TextAnchor.UpperLeft,
                Paper);
            Place(mapCoordinates.rectTransform, new Vector2(22f, -16f), new Vector2(716f, 56f));
            mapStatus = CreateText(side, "Status", "", 15, TextAnchor.UpperLeft, Muted);
            Place(mapStatus.rectTransform, new Vector2(22f, -78f), new Vector2(716f, 26f));

            CreateText(side, "LegendTitle", "CHART LEGEND", 14, TextAnchor.UpperLeft, Amber)
                .rectTransform.anchoredPosition = new Vector2(22f, -118f);
            float legendY = -146f;
            AddLegend(side, "Shelter", MapMarkerKind.Shelter, legendY);
            AddLegend(side, "Landmark", MapMarkerKind.Landmark, legendY - 28f);
            AddLegend(side, "Resource", MapMarkerKind.Resource, legendY - 56f);
            AddLegend(side, "Mission", MapMarkerKind.Mission, legendY - 84f);
            AddLegend(side, "Waypoint", MapMarkerKind.Shelter, legendY - 112f, Cyan);

            Button track = CreateButton(side, "Track", "TRACK CURRENT OBJECTIVE  [T]", 16,
                new Vector2(716f, 44f), new Vector2(22f, legendY - 168f), TrackObjective);
            track.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            Button clear = CreateButton(side, "Clear", "CLEAR WAYPOINTS  [X]", 16,
                new Vector2(716f, 40f), new Vector2(22f, legendY - 220f), ClearWaypoints);
            clear.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);

            mapWaypointList = CreateText(side, "Waypoints", "", 15, TextAnchor.UpperLeft,
                Muted);
            Place(mapWaypointList.rectTransform, new Vector2(22f, legendY - 276f),
                new Vector2(716f, 130f));
            mapWaypointList.verticalOverflow = VerticalWrapMode.Truncate;

            Text hint = CreateText(side, "Hint",
                "The survey is generated from the same height field as the island. " +
                "Fog lifts as Rowan walks. No fast travel is offered because no canon " +
                "route network is authored in this slice.", 14, TextAnchor.LowerLeft, Muted);
            hint.rectTransform.anchorMin = new Vector2(0f, 0f);
            hint.rectTransform.anchorMax = new Vector2(0f, 0f);
            hint.rectTransform.pivot = new Vector2(0f, 0f);
            hint.rectTransform.anchoredPosition = new Vector2(22f, 18f);
            hint.rectTransform.sizeDelta = new Vector2(716f, 96f);
            hint.verticalOverflow = VerticalWrapMode.Truncate;

            RefreshMap();
            ResetMapView();
        }

        private void AddLegend(Transform parent, string label, MapMarkerKind kind, float y,
            Color? color = null)
        {
            Image swatch = CreateImage(parent, "Legend" + label, color ?? MarkerColor(kind),
                new Vector2(14f, 14f), new Vector2(0f, 1f), new Vector2(16f, y));
            swatch.raycastTarget = false;
            Text text = CreateText(parent, "LegendText" + label, label, 15,
                TextAnchor.MiddleLeft, Paper);
            Place(text.rectTransform, new Vector2(38f, y - 10f), new Vector2(240f, 22f));
        }

        private void RefreshMap()
        {
            if (map == null || mapBase == null) return;
            mapBase.texture = map.MapTexture;
            mapFog.texture = map.FogTexture;
            for (int i = 0; i < map.Markers.Count; i++)
            {
                MapMarker marker = map.Markers[i];
                if (markerRects.TryGetValue(marker.id, out RectTransform rect))
                    rect.gameObject.SetActive(marker.discovered && PassesFilter(marker.kind));
            }
            for (int i = 0; i < map.Regions.Count; i++)
            {
                MapRegion region = map.Regions[i];
                if (i < mapDynamic.Count && mapDynamic[i] != null)
                    mapDynamic[i].SetActive(region.discovered);
            }
            if (playerMarker != null && map.Player != null)
            {
                playerMarker.anchoredPosition = MapLocal(map.Player.position);
                playerMarker.localEulerAngles = new Vector3(0f, 0f, -map.PlayerHeading);
            }
            RebuildWaypointLayer();
            if (mapCoordinates != null)
            {
                Vector3 p = map.Player != null ? map.Player.position : Vector3.zero;
                mapCoordinates.text = "X " + p.x.ToString("0.0") + "   Z " + p.z.ToString("0.0") +
                    "\n" + map.CurrentRegionName.ToUpperInvariant() + "   ·   " +
                    Mathf.RoundToInt(map.RevealPercent * 100f) + "% CHARTED   ·   " +
                    map.DiscoveredMarkerCount + " MARKS";
            }
            if (mapStatus != null)
            {
                mapStatus.text = map.Waypoints.Count > 0
                    ? "TRACKING  " + map.Waypoints[0].name.ToUpperInvariant() + "  ·  " +
                      Mathf.RoundToInt(map.DistanceToWaypoint) + " m  ·  BEARING " +
                      Mathf.RoundToInt(map.BearingToWaypoint).ToString("000") + "°"
                    : "NO WAYPOINT SET";
                mapStatus.color = map.Waypoints.Count > 0 ? Cyan : Muted;
            }
            if (mapWaypointList != null)
            {
                if (map.Waypoints.Count == 0)
                {
                    mapWaypointList.text = "No waypoints. Click charted ground on the survey.";
                }
                else
                {
                    var lines = new List<string>();
                    for (int i = 0; i < map.Waypoints.Count; i++)
                    {
                        MapWaypoint waypoint = map.Waypoints[i];
                        float dx = waypoint.x - map.Player.position.x;
                        float dz = waypoint.z - map.Player.position.z;
                        lines.Add((i == 0 ? "◆ " : "· ") + waypoint.name + "   " +
                                  Mathf.RoundToInt(Mathf.Sqrt(dx * dx + dz * dz)) + " m");
                    }
                    mapWaypointList.text = string.Join("\n", lines);
                }
            }
        }

        private bool PassesFilter(MapMarkerKind kind)
        {
            return !markerFilter.HasValue || markerFilter.Value == kind;
        }

        private void CycleFilter()
        {
            if (!markerFilter.HasValue) markerFilter = MapMarkerKind.Shelter;
            else if (markerFilter.Value == MapMarkerKind.Shelter)
                markerFilter = MapMarkerKind.Landmark;
            else if (markerFilter.Value == MapMarkerKind.Landmark)
                markerFilter = MapMarkerKind.Resource;
            else if (markerFilter.Value == MapMarkerKind.Resource)
                markerFilter = MapMarkerKind.Mission;
            else markerFilter = null;
            OnNotification(markerFilter.HasValue
                ? "Map filter: " + markerFilter.Value + " only."
                : "Map filter: all charted markers.");
            RefreshMap();
        }

        private void RebuildWaypointLayer()
        {
            if (waypointLayer == null || map == null) return;
            for (int i = waypointLayer.childCount - 1; i >= 0; i--)
                Destroy(waypointLayer.GetChild(i).gameObject);
            for (int i = 0; i < map.Waypoints.Count; i++)
            {
                MapWaypoint waypoint = map.Waypoints[i];
                Text label = CreateText(waypointLayer, "WP" + i, "◆", i == 0 ? 22 : 16,
                    TextAnchor.MiddleCenter, i == 0 ? Cyan : new Color(0.42f, 0.66f, 0.67f, 0.8f));
                RectTransform rect = label.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = MapLocal(new Vector3(waypoint.x, 0f, waypoint.z));
                rect.sizeDelta = new Vector2(30f, 30f);
            }
        }

        private Vector2 MapLocal(Vector3 world)
        {
            Vector2 uv = WorldMapService.WorldToUv(world);
            return new Vector2((uv.x - 0.5f) * MapPixels, (uv.y - 0.5f) * MapPixels);
        }

        private Vector3 MapWorld(Vector2 local)
        {
            return WorldMapService.UvToWorld(new Vector2(local.x / MapPixels + 0.5f,
                local.y / MapPixels + 0.5f));
        }

        private void UpdateMapInteraction()
        {
            if (mapViewport == null || mapZoomRoot == null) return;
            Vector2 pointer = Input.mousePosition;
            bool inside = RectTransformUtility.RectangleContainsScreenPoint(mapViewport,
                pointer, null);
            if (inside && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f)
            {
                mapZoom = Mathf.Clamp(mapZoom + Input.mouseScrollDelta.y * 0.2f, 1f, 4f);
                mapZoomRoot.localScale = Vector3.one * mapZoom;
                ClampMapPan();
            }
            if (Input.GetMouseButtonDown(0) && inside)
            {
                mapDragging = true;
                mapDragMoved = false;
                mapDragStart = pointer;
                mapPanStart = mapPan;
            }
            if (mapDragging && Input.GetMouseButton(0))
            {
                Vector2 delta = pointer - mapDragStart;
                if (delta.sqrMagnitude > 64f) mapDragMoved = true;
                mapPan = mapPanStart + delta;
                ClampMapPan();
            }
            if (mapDragging && Input.GetMouseButtonUp(0))
            {
                mapDragging = false;
                if (!mapDragMoved && inside)
                {
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(mapViewport,
                            pointer, null, out Vector2 local))
                    {
                        Vector3 world = MapWorld(local);
                        if (map.IsDiscovered(world))
                        {
                            map.SetWaypoint(world, "Chart mark " +
                                Mathf.RoundToInt(world.x) + "/" +
                                Mathf.RoundToInt(world.z));
                            RefreshMap();
                        }
                        else OnNotification("That ground is still under fog.");
                    }
                }
            }
            if (map.Player != null && playerMarker != null)
            {
                mapZoomRoot.anchoredPosition = mapPan;
                playerMarker.anchoredPosition = MapLocal(map.Player.position);
                playerMarker.localEulerAngles = new Vector3(0f, 0f, -map.PlayerHeading);
            }
        }

        private void ClampMapPan()
        {
            float limit = (mapZoom - 1f) * (MapPixels * 0.5f);
            mapPan.x = Mathf.Clamp(mapPan.x, -limit, limit);
            mapPan.y = Mathf.Clamp(mapPan.y, -limit, limit);
            if (mapZoomRoot != null) mapZoomRoot.anchoredPosition = mapPan;
        }

        private void ResetMapView()
        {
            mapZoom = 1f;
            mapPan = Vector2.zero;
            if (mapZoomRoot != null)
            {
                mapZoomRoot.localScale = Vector3.one;
                mapZoomRoot.anchoredPosition = Vector2.zero;
            }
            RefreshMap();
        }

        private void TrackObjective()
        {
            if (map == null || !map.TrackCurrentObjective())
                OnNotification("No charted objective marker to track.");
            RefreshMap();
        }

        private void ClearWaypoints()
        {
            if (map != null) map.ClearWaypoints();
            RefreshMap();
        }

        private static Color MarkerColor(MapMarkerKind kind)
        {
            switch (kind)
            {
                case MapMarkerKind.Shelter: return Good;
                case MapMarkerKind.Resource: return new Color(0.68f, 0.62f, 0.38f);
                case MapMarkerKind.Mission: return Amber;
                default: return new Color(0.72f, 0.76f, 0.72f);
            }
        }

        // ------------------------------------------------------------ inventory

        private void BuildInventoryPanel()
        {
            ClearContent();
            RectTransform leftFrame = CreateRect(contentRoot, "Left", new Vector2(0f, 0f),
                new Vector2(0f, 1f), new Vector2(22f, 0f), new Vector2(980f, -14f));
            leftFrame.pivot = new Vector2(0f, 0.5f);
            Image leftBackground = leftFrame.gameObject.AddComponent<Image>();
            leftBackground.color = new Color(0.09f, 0.10f, 0.095f, 0.35f);
            leftBackground.raycastTarget = true;
            leftFrame.gameObject.AddComponent<RectMask2D>();
            RectTransform left = CreateRect(leftFrame, "ScrollContent", new Vector2(0f, 1f),
                new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 960f));
            left.pivot = new Vector2(0.5f, 1f);
            left.anchoredPosition = Vector2.zero;
            ScrollRect inventoryScroll = leftFrame.gameObject.AddComponent<ScrollRect>();
            inventoryScroll.viewport = leftFrame;
            inventoryScroll.content = left;
            inventoryScroll.horizontal = false;
            inventoryScroll.vertical = true;
            inventoryScroll.movementType = ScrollRect.MovementType.Clamped;
            inventoryScroll.scrollSensitivity = 36f;

            RectTransform right = CreatePanel(contentRoot, "Detail", new Vector2(1f, 0f),
                new Vector2(1f, 1f), new Vector2(-22f, 0f), new Vector2(660f, -14f));
            right.pivot = new Vector2(1f, 0.5f);

            Text packLabel = CreateText(left, "PackLabel", "PACK  ·  12 SLOTS", 14,
                TextAnchor.UpperLeft, Amber);
            Place(packLabel.rectTransform, new Vector2(8f, -8f), new Vector2(500f, 22f));
            packGrid = CreateRect(left, "PackGrid", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(6f, -40f), new Vector2(930f, 390f));
            packGrid.pivot = new Vector2(0f, 1f);
            BuildSlotGrid(packGrid, 4, 3, 132f, false);

            Text beltLabel = CreateText(left, "BeltLabel", "BELT  ·  4 QUICK SLOTS", 14,
                TextAnchor.UpperLeft, Amber);
            Place(beltLabel.rectTransform, new Vector2(8f, -442f), new Vector2(500f, 22f));
            beltGrid = CreateRect(left, "BeltGrid", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(6f, -472f), new Vector2(930f, 132f));
            beltGrid.pivot = new Vector2(0f, 1f);
            BuildSlotGrid(beltGrid, 4, 1, 132f, true);

            storageSection = CreateRect(left, "StorageSection", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(6f, -620f), new Vector2(930f, 270f));
            storageSection.pivot = new Vector2(0f, 1f);
            Text storeLabel = CreateText(storageSection, "StoreLabel", "CAMP STORAGE", 14,
                TextAnchor.UpperLeft, Amber);
            Place(storeLabel.rectTransform, new Vector2(2f, -2f), new Vector2(500f, 22f));
            storageGrid = CreateRect(storageSection, "StorageGrid", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(0f, -30f), new Vector2(930f, 220f));
            storageGrid.pivot = new Vector2(0f, 1f);
            storageSection.gameObject.SetActive(openStorage != null);

            itemName = CreateText(right, "ItemName", "SELECT AN ITEM", 26, TextAnchor.UpperLeft,
                Paper);
            Place(itemName.rectTransform, new Vector2(24f, -24f), new Vector2(612f, 44f));
            itemMeta = CreateText(right, "ItemMeta", "", 15, TextAnchor.UpperLeft, Muted);
            Place(itemMeta.rectTransform, new Vector2(24f, -70f), new Vector2(612f, 28f));
            itemDescription = CreateText(right, "ItemDescription", "", 18, TextAnchor.UpperLeft,
                Paper);
            Place(itemDescription.rectTransform, new Vector2(24f, -108f), new Vector2(612f, 300f));
            itemDescription.verticalOverflow = VerticalWrapMode.Truncate;

            useButton = CreateButton(right, "Use", "USE", 17, new Vector2(190f, 48f),
                new Vector2(24f, 24f), UseSelected);
            dropButton = CreateButton(right, "Drop", "DROP ONE", 17, new Vector2(190f, 48f),
                new Vector2(228f, 24f), DropSelected);
            storeButton = CreateButton(right, "Store", "STORE ONE", 17, new Vector2(190f, 48f),
                new Vector2(432f, 24f), StoreSelected);
            Button[] detailButtons = { useButton, dropButton, storeButton };
            for (int i = 0; i < detailButtons.Length; i++)
            {
                RectTransform rect = detailButtons[i].GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0f, 0f);
                rect.anchorMax = new Vector2(0f, 0f);
                rect.pivot = new Vector2(0f, 0f);
            }
            useButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(24f, 24f);
            dropButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(228f, 24f);
            storeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(432f, 24f);
            Text storageHint = CreateText(right, "StorageHint", "", 14, TextAnchor.LowerLeft,
                Muted);
            storageHint.rectTransform.anchorMin = new Vector2(0f, 0f);
            storageHint.rectTransform.anchorMax = new Vector2(0f, 0f);
            storageHint.rectTransform.pivot = new Vector2(0f, 0f);
            storageHint.rectTransform.anchoredPosition = new Vector2(24f, 84f);
            storageHint.rectTransform.sizeDelta = new Vector2(612f, 48f);

            RefreshInventory();
        }

        private void BuildSlotGrid(RectTransform parent, int columns, int rows, float size,
            bool belt)
        {
            for (int i = 0; i < columns * rows; i++)
            {
                int captured = i;
                int column = i % columns;
                int rowIndex = i / columns;
                RectTransform card = CreatePanel(parent, "Slot" + i, new Vector2(0f, 1f),
                    new Vector2(0f, 1f), new Vector2(column * (size + 12f),
                        -rowIndex * (size + 12f)), new Vector2(size, size));
                card.pivot = new Vector2(0f, 1f);
                Button button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = card.GetComponent<Image>();
                button.onClick.AddListener(() => SelectSlot(belt, captured));
                var navigation = button.navigation;
                navigation.mode = Navigation.Mode.None;
                button.navigation = navigation;

                Text glyph = CreateText(card, "Glyph", "", 30, TextAnchor.MiddleCenter,
                    Paper);
                Place(glyph.rectTransform, new Vector2(8f, -34f),
                    new Vector2(size - 16f, 48f));
                Text count = CreateText(card, "Count", "", 18, TextAnchor.LowerRight, Amber);
                count.rectTransform.anchorMin = new Vector2(1f, 0f);
                count.rectTransform.anchorMax = new Vector2(1f, 0f);
                count.rectTransform.pivot = new Vector2(1f, 0f);
                count.rectTransform.anchoredPosition = new Vector2(-8f, 8f);
                count.rectTransform.sizeDelta = new Vector2(60f, 22f);
                Text name = CreateText(card, "SlotName", "", 12, TextAnchor.LowerLeft, Muted);
                name.rectTransform.anchorMin = new Vector2(0f, 0f);
                name.rectTransform.anchorMax = new Vector2(0f, 0f);
                name.rectTransform.pivot = new Vector2(0f, 0f);
                name.rectTransform.anchoredPosition = new Vector2(8f, 8f);
                name.rectTransform.sizeDelta = new Vector2(size - 50f, 36f);
            }
        }

        private void RefreshInventory()
        {
            if (packGrid == null || inventory == null) return;
            RefreshSlotGrid(packGrid, false);
            RefreshSlotGrid(beltGrid, true);
            if (storageSection != null) storageSection.gameObject.SetActive(openStorage != null);
            if (openStorage != null) RefreshStorageGrid();
            RefreshItemDetail();
        }

        private void RefreshSlotGrid(RectTransform grid, bool belt)
        {
            int index = 0;
            for (int i = 0; i < grid.childCount; i++)
            {
                RectTransform card = grid.GetChild(i) as RectTransform;
                if (card == null) continue;
                InventorySlot slot = belt
                    ? inventory.GetBeltSlot(index)
                    : inventory.GetPackSlot(index);
                index++;
                string glyph = "";
                string count = "";
                string name = "";
                Color tint = Paper;
                if (slot != null && !slot.IsEmpty)
                {
                    ItemDefinition item = Phase6Content.GetItem(slot.itemId);
                    glyph = item != null ? item.glyph : "?";
                    count = slot.count > 1 ? "x" + slot.count : "";
                    name = item != null ? item.displayName : slot.itemId;
                    tint = item != null ? item.iconColor : Paper;
                }
                Text glyphText = card.Find("Glyph")?.GetComponent<Text>();
                Text countText = card.Find("Count")?.GetComponent<Text>();
                Text nameText = card.Find("SlotName")?.GetComponent<Text>();
                if (glyphText != null) { glyphText.text = glyph; glyphText.color = tint; }
                if (countText != null) countText.text = count;
                if (nameText != null) nameText.text = name;
                bool selected = belt ? (selectedFromBelt && selectedBelt == index - 1)
                                     : (!selectedFromBelt && selectedPack == index - 1);
                var image = card.GetComponent<Image>();
                if (image != null)
                    image.color = selected ? new Color(0.18f, 0.24f, 0.21f, 1f)
                                          : Card;
            }
        }

        private void RefreshStorageGrid()
        {
            if (storageGrid == null || openStorage == null) return;
            for (int i = storageGrid.childCount - 1; i >= 0; i--)
                Destroy(storageGrid.GetChild(i).gameObject);
            for (int i = 0; i < StorageContainer.SlotCount; i++)
            {
                int captured = i;
                int column = i % 6;
                int rowIndex = i / 6;
                RectTransform card = CreatePanel(storageGrid, "Store" + i,
                    new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(column * 154f, -rowIndex * 108f), new Vector2(146f, 98f));
                card.pivot = new Vector2(0f, 1f);
                InventorySlot slot = openStorage.Slots[i];
                Button button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = card.GetComponent<Image>();
                button.onClick.AddListener(() => WithdrawStorage(captured));
                ItemDefinition item = slot != null && !slot.IsEmpty
                    ? Phase6Content.GetItem(slot.itemId)
                    : null;
                Text glyph = CreateText(card, "Glyph", item != null ? item.glyph : "",
                    24, TextAnchor.UpperLeft, item != null ? item.iconColor : Muted);
                Place(glyph.rectTransform, new Vector2(12f, -8f), new Vector2(60f, 30f));
                Text label = CreateText(card, "Label",
                    item != null ? item.displayName : "empty", 12, TextAnchor.LowerLeft,
                    item != null ? Paper : Muted);
                Place(label.rectTransform, new Vector2(10f, 6f), new Vector2(126f, 36f));
                Text count = CreateText(card, "Count",
                    slot != null && !slot.IsEmpty && slot.count > 1 ? "x" + slot.count : "",
                    14, TextAnchor.UpperRight, Amber);
                Place(count.rectTransform, new Vector2(80f, -8f), new Vector2(54f, 24f));
            }
        }

        private void SelectSlot(bool belt, int index)
        {
            selectedFromBelt = belt;
            if (belt) { selectedBelt = index; selectedPack = -1; }
            else { selectedPack = index; selectedBelt = -1; }
            RefreshInventory();
        }

        private InventorySlot SelectedSlot =>
            selectedFromBelt
                ? inventory != null ? inventory.GetBeltSlot(selectedBelt) : null
                : inventory != null ? inventory.GetPackSlot(selectedPack) : null;

        private void RefreshItemDetail()
        {
            if (itemName == null) return;
            InventorySlot slot = SelectedSlot;
            if (slot == null || slot.IsEmpty)
            {
                itemName.text = "SELECT AN ITEM";
                itemMeta.text = "Pack and belt share the same stack rules.";
                itemDescription.text = "Twelve pack slots and four belt slots. " +
                    "Weight changes movement speed and noise. Quest items cannot be dropped.";
                useButton.interactable = false;
                dropButton.interactable = false;
                storeButton.interactable = false;
                return;
            }
            ItemDefinition item = Phase6Content.GetItem(slot.itemId);
            itemName.text = item != null ? item.displayName : slot.itemId;
            itemMeta.text = (item != null ? item.category.ToString().ToUpperInvariant() : "ITEM") +
                            "  ·  " + slot.count + "  ·  " +
                            (item != null ? item.weight.ToString("0.0") : "0.0") + " kg each  ·  " +
                            (selectedFromBelt ? "BELT" : "PACK");
            itemDescription.text = item != null ? item.description : "Unknown item.";
            useButton.interactable = item != null && item.IsConsumable;
            dropButton.interactable = item != null && item.droppable && !item.questItem;
            storeButton.interactable = openStorage != null && item != null &&
                                        item.droppable && !item.questItem;
        }

        private void UseSelected()
        {
            InventorySlot slot = SelectedSlot;
            if (slot == null || slot.IsEmpty) return;
            ItemDefinition item = Phase6Content.GetItem(slot.itemId);
            if (item == null) return;
            if (!inventory.Use(slot.itemId))
                OnNotification("That item cannot be used right now.");
            RefreshInventory();
        }

        private void DropSelected()
        {
            InventorySlot slot = SelectedSlot;
            if (slot == null || slot.IsEmpty) return;
            if (!inventory.Drop(slot.itemId, 1))
                OnNotification("That item cannot be dropped.");
            RefreshInventory();
        }

        private void StoreSelected()
        {
            InventorySlot slot = SelectedSlot;
            if (slot == null || slot.IsEmpty || openStorage == null) return;
            if (!openStorage.Deposit(inventory, slot.itemId, 1))
                OnNotification("Storage is full.");
            RefreshInventory();
        }

        private void WithdrawStorage(int index)
        {
            if (openStorage == null) return;
            if (!openStorage.Withdraw(inventory, index, 1))
                OnNotification("No room for that item.");
            RefreshInventory();
        }

        private void OnInventoryChanged()
        {
            if (activeTab == Tab.Inventory) RefreshInventory();
            if (activeTab == Tab.Crafting) ShowTab(Tab.Crafting);
        }

        // ------------------------------------------------------------- crafting

        private void BuildCraftingPanel()
        {
            ClearContent();
            RectTransform list = CreateRect(contentRoot, "Recipes", new Vector2(0f, 0f),
                new Vector2(1f, 1f), new Vector2(24f, 14f), new Vector2(-24f, -14f));
            RectTransform viewport = CreateRect(list, "Viewport", Vector2.zero, Vector2.one,
                new Vector2(0f, 0f), new Vector2(-20f, 0f));
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = CreateRect(viewport, "Content", new Vector2(0f, 1f),
                new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 0f));
            content.pivot = new Vector2(0.5f, 1f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 12f;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = list.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 36f;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            IReadOnlyList<CraftingRecipe> recipes = Phase6Content.Recipes;
            for (int i = 0; i < recipes.Count; i++)
            {
                CraftingRecipe recipe = recipes[i];
                bool stationOk = recipe.station == CraftStation.Field ||
                                 (benchAvailable && openBench != null);
                bool hasItems = true;
                var ingredientText = new List<string>();
                for (int j = 0; j < recipe.ingredients.Count; j++)
                {
                    RecipeIngredient ingredient = recipe.ingredients[j];
                    ItemDefinition item = Phase6Content.GetItem(ingredient.itemId);
                    int held = inventory != null ? inventory.Count(ingredient.itemId) : 0;
                    if (held < ingredient.amount) hasItems = false;
                    ingredientText.Add((item != null ? item.displayName : ingredient.itemId) +
                        " " + held + "/" + ingredient.amount);
                }
                bool craftable = stationOk && hasItems;
                RectTransform row = CreatePanel(content, "Recipe" + i, new Vector2(0f, 1f),
                    new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 110f));
                var element = row.gameObject.AddComponent<LayoutElement>();
                element.preferredHeight = 110f;
                Text title = CreateText(row, "Title", recipe.displayName.ToUpperInvariant(),
                    20, TextAnchor.UpperLeft, Paper);
                Place(title.rectTransform, new Vector2(22f, -14f), new Vector2(520f, 28f));
                Text station = CreateText(row, "Station",
                    recipe.station == CraftStation.Field ? "FIELD KIT" : "CAMP BENCH", 13,
                    TextAnchor.UpperRight, recipe.station == CraftStation.Field ? Cyan : Amber);
                Place(station.rectTransform, new Vector2(580f, -16f), new Vector2(240f, 22f));
                Text detail = CreateText(row, "Detail",
                    recipe.description + "   ·   " + string.Join("   ", ingredientText), 15,
                    TextAnchor.UpperLeft, hasItems ? Muted : Danger);
                Place(detail.rectTransform, new Vector2(22f, -48f), new Vector2(740f, 48f));
                Button craft = CreateButton(row, "Craft", hasItems && stationOk ? "CRAFT" : "NEED",
                    15, new Vector2(160f, 44f), new Vector2(-22f, 0f),
                    () => Craft(recipe));
                RectTransform craftRect = craft.GetComponent<RectTransform>();
                craftRect.anchorMin = new Vector2(1f, 0.5f);
                craftRect.anchorMax = new Vector2(1f, 0.5f);
                craftRect.pivot = new Vector2(1f, 0.5f);
                craft.interactable = craftable;
            }
        }

        private void Craft(CraftingRecipe recipe)
        {
            if (recipe == null || inventory == null) return;
            bool success;
            if (recipe.station == CraftStation.Field)
            {
                if (fieldKit == null && motor != null)
                    fieldKit = motor.gameObject.AddComponent<FieldCraftingKit>();
                success = fieldKit != null && fieldKit.TryCraft(recipe, inventory);
            }
            else
            {
                success = openBench != null && openBench.TryCraft(recipe, inventory);
            }
            if (!success && recipe.station == CraftStation.CampBench && !benchAvailable)
                OnNotification("This recipe needs the Tideline camp bench.");
            ShowTab(Tab.Crafting);
        }

        // -------------------------------------------------------------- journal

        private void BuildJournalPanel()
        {
            ClearContent();
            RectTransform list = CreatePanel(contentRoot, "JournalList", new Vector2(0f, 0f),
                new Vector2(0f, 1f), new Vector2(22f, 0f), new Vector2(560f, -14f));
            list.pivot = new Vector2(0f, 0.5f);
            RectTransform viewport = CreateRect(list, "Viewport", Vector2.zero, Vector2.one,
                new Vector2(12f, 12f), new Vector2(-12f, -12f));
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = CreateRect(viewport, "Content", new Vector2(0f, 1f),
                new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            content.pivot = new Vector2(0.5f, 1f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = list.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 36f;

            RectTransform detailCard = CreatePanel(contentRoot, "JournalDetail",
                new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-22f, 0f),
                new Vector2(1040f, -14f));
            detailCard.pivot = new Vector2(1f, 0.5f);
            journalDetail = CreateText(detailCard, "Detail", "", 19, TextAnchor.UpperLeft,
                Paper);
            Place(journalDetail.rectTransform, new Vector2(28f, -28f), new Vector2(984f, 760f));
            journalDetail.verticalOverflow = VerticalWrapMode.Truncate;

            if (journal == null || journal.Entries.Count == 0)
            {
                RectTransform row = CreatePanel(content, "Empty", new Vector2(0f, 1f),
                    new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 58f));
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;
                CreateText(row, "Text", "Nothing recorded yet. Observe wildlife, identify plants and read lore.",
                    15, TextAnchor.MiddleLeft, Muted);
                journalDetail.text = "The journal records three kinds of evidence:\n\n" +
                    "WILDLIFE — look at a calm animal for about a second without flushing it.\n\n" +
                    "FLORA — identify the twelve species that make up the island's cover.\n\n" +
                    "LORE — read the safety card, the Tide Keeper lintel and the camp map.";
                return;
            }

            for (int i = 0; i < journal.Entries.Count; i++)
            {
                JournalEntry entry = journal.Entries[i];
                RectTransform row = CreatePanel(content, "Entry" + i, new Vector2(0f, 1f),
                    new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 62f));
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 62f;
                Button button = row.gameObject.AddComponent<Button>();
                button.targetGraphic = row.GetComponent<Image>();
                JournalEntry captured = entry;
                button.onClick.AddListener(() => ShowJournalEntry(captured));
                Text kind = CreateText(row, "Kind", entry.kind.ToUpperInvariant(), 11,
                    TextAnchor.UpperLeft, entry.kind == "wildlife" ? Good :
                    entry.kind == "flora" ? new Color(0.62f, 0.78f, 0.52f) : Amber);
                Place(kind.rectTransform, new Vector2(16f, -8f), new Vector2(120f, 18f));
                Text title = CreateText(row, "Title", entry.title, 17, TextAnchor.UpperLeft,
                    Paper);
                Place(title.rectTransform, new Vector2(16f, -26f), new Vector2(490f, 30f));
            }
            if (journal.Entries.Count > 0) ShowJournalEntry(journal.Entries[0]);
        }

        private void ShowJournalEntry(JournalEntry entry)
        {
            if (entry == null || journalDetail == null) return;
            journalDetail.text = entry.title.ToUpperInvariant() +
                "\n\n" + entry.kind.ToUpperInvariant() + "\n\n" + entry.detail;
        }

        private void OnJournalChanged()
        {
            if (activeTab == Tab.Journal) ShowTab(Tab.Journal);
        }

        // ------------------------------------------------------------- missions

        private void BuildMissionsPanel()
        {
            ClearContent();
            RectTransform activeCard = CreatePanel(contentRoot, "ActiveMission",
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -8f),
                new Vector2(-44f, 210f));
            activeCard.pivot = new Vector2(0.5f, 1f);
            MissionDefinition active = missions != null ? missions.Active : null;
            Text heading = CreateText(activeCard, "Heading",
                active != null ? active.id + "  ·  " + active.title : "NO ACTIVE MISSION",
                24, TextAnchor.UpperLeft, Paper);
            Place(heading.rectTransform, new Vector2(24f, -18f), new Vector2(1000f, 34f));
            Text summary = CreateText(activeCard, "Summary",
                active != null ? active.summary : "All available operations are complete in this slice.",
                16, TextAnchor.UpperLeft, Muted);
            Place(summary.rectTransform, new Vector2(24f, -56f), new Vector2(1500f, 48f));
            float y = -110f;
            if (active != null)
            {
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    bool complete = missions.IsObjectiveComplete(active.id, objective.id);
                    Text line = CreateText(activeCard, "Objective" + i,
                        (complete ? "✓  " : "○  ") + objective.text +
                        (objective.optional ? "   (optional)" : ""), 17,
                        TextAnchor.UpperLeft, complete ? Muted :
                        objective.optional ? Amber : Paper);
                    Place(line.rectTransform, new Vector2(32f, y), new Vector2(1480f, 26f));
                    y -= 30f;
                }
            }
            float cardHeight = Mathf.Max(210f, -y + 18f);
            activeCard.sizeDelta = new Vector2(-44f, cardHeight);

            float listTop = 8f + cardHeight + 14f;
            RectTransform list = CreatePanel(contentRoot, "MissionList", new Vector2(0f, 0f),
                new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            list.offsetMin = new Vector2(22f, 16f);
            list.offsetMax = new Vector2(-22f, -listTop);
            missionDetail = CreateText(list, "MissionListText", "", 16, TextAnchor.UpperLeft,
                Paper);
            Place(missionDetail.rectTransform, new Vector2(24f, -18f),
                new Vector2(1580f, 360f));
            var lines = new List<string>();
            lines.Add("OPERATION LOG\n");
            if (missions != null)
            {
                for (int i = 0; i < missions.Definitions.Count; i++)
                {
                    MissionDefinition definition = missions.Definitions[i];
                    bool complete = ContainsMission(missions.CompletedMissions, definition.id);
                    bool unlocked = missions.IsUnlocked(definition.id);
                    string state = complete ? "COMPLETE" : unlocked ? "AVAILABLE" : "LOCKED";
                    lines.Add(definition.id + "   " + definition.title + "   ·   " +
                              definition.location + "   ·   " + state);
                }
            }
            lines.Add("");
            lines.Add("M3–M6 are recorded from Story Bible v1.5 and remain locked because their " +
                      "water, food, roof, trail, camp and relay set-piece content is outside " +
                      "the Phase 6 southern slice. Later acts are not started.");
            missionDetail.text = string.Join("\n", lines);
        }

        private static bool ContainsMission(IReadOnlyList<string> list, string id)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == id) return true;
            return false;
        }

        private void OnMissionsChanged()
        {
            if (activeTab == Tab.Missions) ShowTab(Tab.Missions);
            if (activeTab == Tab.Map) RefreshMap();
            hudRefresh = 0f;
        }

        // ------------------------------------------------------------- settings

        private void BuildSettingsPanel()
        {
            ClearContent();
            RectTransform card = CreatePanel(contentRoot, "SettingsCard", new Vector2(0f, 0f),
                new Vector2(1f, 1f), new Vector2(22f, 14f), new Vector2(-22f, -14f));
            float y = -24f;
            CreateText(card, "Heading", "DISPLAY AND ACCESSIBILITY", 18, TextAnchor.UpperLeft,
                Amber).rectTransform.anchoredPosition = new Vector2(28f, y);
            y -= 52f;

            AddSettingRow(card, ref y, "UI SCALE",
                SettingsService.UiScale.ToString("0.00") + "x",
                () => SettingsService.SetUiScale(SettingsService.UiScale - 0.1f),
                () => SettingsService.SetUiScale(SettingsService.UiScale + 0.1f));
            AddSettingRow(card, ref y, "QUALITY PROFILE",
                QualityTierController.TierName(SettingsService.QualityLevel),
                () => SettingsService.SetQuality(SettingsService.QualityLevel - 1),
                () => SettingsService.SetQuality(SettingsService.QualityLevel + 1));
            AddSettingRow(card, ref y, "LOOK SENSITIVITY",
                SettingsService.LookSensitivity.ToString("0.00"),
                () => SettingsService.SetLookSensitivity(SettingsService.LookSensitivity - 0.1f),
                () => SettingsService.SetLookSensitivity(SettingsService.LookSensitivity + 0.1f));
            AddToggleRow(card, ref y, "INVERT LOOK", SettingsService.InvertY,
                () => SettingsService.SetInvertY(!SettingsService.InvertY));
            AddToggleRow(card, ref y, "SUBTITLES", SettingsService.Subtitles,
                () => SettingsService.SetSubtitles(!SettingsService.Subtitles));
            AddToggleRow(card, ref y, "FULLSCREEN", SettingsService.Fullscreen,
                () => SettingsService.SetFullscreen(!SettingsService.Fullscreen));
            AddResolutionRow(card, ref y);

            y -= 16f;
            Button save = CreateButton(card, "SaveNow", "SAVE NOW", 17, new Vector2(220f, 48f),
                new Vector2(28f, y), () =>
                {
                    if (saveController != null) saveController.Save();
                    OnNotification("Record saved to slot " + LastSignal.Game.GameSession.CurrentSlot + ".");
                });
            save.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            save.GetComponent<RectTransform>().anchoredPosition = new Vector2(28f, y);
            Button menu = CreateButton(card, "ReturnMenu", "RETURN TO MAIN MENU", 17,
                new Vector2(300f, 48f), new Vector2(266f, y), ReturnToMenu);
            menu.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            menu.GetComponent<RectTransform>().anchoredPosition = new Vector2(266f, y);

            Text note = CreateText(card, "Note",
                "The scene keeps the Ultra asset set at every quality profile; the profile only " +
                "changes render scale, MSAA, shadow budget, LOD bias, texture streaming and target " +
                "frame rate. Native 3840x2160 is selectable. This build was measured on the " +
                "development Mac only, not on Windows or RTX hardware.", 15, TextAnchor.LowerLeft,
                Muted);
            note.rectTransform.anchorMin = new Vector2(0f, 0f);
            note.rectTransform.anchorMax = new Vector2(0f, 0f);
            note.rectTransform.pivot = new Vector2(0f, 0f);
            note.rectTransform.anchoredPosition = new Vector2(28f, 20f);
            note.rectTransform.sizeDelta = new Vector2(1600f, 96f);
        }

        private void AddSettingRow(RectTransform card, ref float y, string label, string value,
            Action minus, Action plus)
        {
            Text labelText = CreateText(card, label, label, 16, TextAnchor.MiddleLeft, Paper);
            Place(labelText.rectTransform, new Vector2(28f, y), new Vector2(360f, 36f));
            Text valueText = CreateText(card, label + "Value", value, 16, TextAnchor.MiddleCenter,
                Amber);
            Place(valueText.rectTransform, new Vector2(410f, y), new Vector2(200f, 36f));
            Button minusButton = CreateButton(card, label + "Minus", "−", 20,
                new Vector2(64f, 36f), new Vector2(636f, y), () =>
                {
                    minus();
                    ShowTab(Tab.Settings);
                });
            minusButton.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            minusButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(636f, y);
            Button plusButton = CreateButton(card, label + "Plus", "+", 20,
                new Vector2(64f, 36f), new Vector2(712f, y), () =>
                {
                    plus();
                    ShowTab(Tab.Settings);
                });
            plusButton.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            plusButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(712f, y);
            y -= 54f;
        }

        private void AddToggleRow(RectTransform card, ref float y, string label, bool value,
            Action toggle)
        {
            Text labelText = CreateText(card, label, label, 16, TextAnchor.MiddleLeft, Paper);
            Place(labelText.rectTransform, new Vector2(28f, y), new Vector2(360f, 36f));
            Text valueText = CreateText(card, label + "Value", value ? "ON" : "OFF", 16,
                TextAnchor.MiddleCenter, value ? Good : Muted);
            Place(valueText.rectTransform, new Vector2(410f, y), new Vector2(200f, 36f));
            Button button = CreateButton(card, label + "Toggle", "TOGGLE", 15,
                new Vector2(140f, 36f), new Vector2(636f, y), () =>
                {
                    toggle();
                    ShowTab(Tab.Settings);
                });
            button.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            button.GetComponent<RectTransform>().anchoredPosition = new Vector2(636f, y);
            y -= 54f;
        }

        private void AddResolutionRow(RectTransform card, ref float y)
        {
            int[] widths = { 1600, 1920, 2560, 3840 };
            int[] heights = { 900, 1080, 1440, 2160 };
            int index = 0;
            for (int i = 0; i < widths.Length; i++)
                if (SettingsService.ResolutionWidth == widths[i]) index = i;
            Text label = CreateText(card, "Resolution", "WINDOW RESOLUTION", 16,
                TextAnchor.MiddleLeft, Paper);
            Place(label.rectTransform, new Vector2(28f, y), new Vector2(360f, 36f));
            Text value = CreateText(card, "ResolutionValue",
                widths[index] + " x " + heights[index], 16, TextAnchor.MiddleCenter, Amber);
            Place(value.rectTransform, new Vector2(410f, y), new Vector2(200f, 36f));
            Button nextButton = CreateButton(card, "ResolutionNext", "NEXT", 15,
                new Vector2(110f, 36f), new Vector2(636f, y), () =>
                {
                    int next = (index + 1) % widths.Length;
                    SettingsService.SetResolution(widths[next], heights[next]);
                    ShowTab(Tab.Settings);
                });
            nextButton.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            nextButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(636f, y);
            y -= 54f;
        }

        private void ReturnToMenu()
        {
            if (saveController != null) saveController.Save();
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        // --------------------------------------------------------------- events

        private void OnNotification(string message)
        {
            if (toastText == null) return;
            toastText.text = message ?? "";
            toastUntil = Time.unscaledTime + 2.8f;
            if (toastGroup != null) toastGroup.alpha = 1f;
        }

        private void OnNotificationEvent(NotificationEvent evt) => OnNotification(evt.Message);

        private void OnOpenCrafting(OpenCraftingEvent evt)
        {
            if (Enum.TryParse(evt.Station, out CraftStation station)) OpenCrafting(station);
        }

        private void OnOpenStorage(OpenStorageEvent evt)
        {
            StorageContainer[] containers = FindObjectsByType<StorageContainer>();
            for (int i = 0; i < containers.Length; i++)
            {
                if (containers[i] != null && containers[i].StorageId == evt.StorageId)
                {
                    OpenStorage(containers[i]);
                    return;
                }
            }
            OnNotification("Storage is unavailable.");
        }

        private void OnSurvivalChanged()
        {
            hudRefresh = 0f;
        }

        private void OnMapChanged()
        {
            if (open && activeTab == Tab.Map) RefreshMap();
        }

        private void RefreshAll()
        {
            hudRefresh = 0f;
            if (open && activeTab == Tab.Map) RefreshMap();
        }

        private void ApplyUiScale()
        {
            float scale = Mathf.Clamp(SettingsService.UiScale, 0.75f, 1.5f);
            if (hudScaler != null)
                hudScaler.referenceResolution = new Vector2(1920f / scale, 1080f / scale);
            if (panelScaler != null)
                panelScaler.referenceResolution = new Vector2(1920f / scale, 1080f / scale);
        }

        // ------------------------------------------------------------- helpers

        private Canvas CreateCanvas(string name, int sortingOrder, out CanvasScaler scaler)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem),
                typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }

        private static Font LoadFont()
        {
            Font loaded = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (loaded == null) loaded = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (loaded == null) loaded = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);
            return loaded;
        }

        private static RectTransform CreateRect(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static RectTransform CreatePanel(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            RectTransform rect = CreateRect(parent, name, anchorMin, anchorMax, position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = Panel;
            image.raycastTarget = true;
            return rect;
        }

        private static Image CreateImage(Transform parent, string name, Color color,
            Vector2 size, Vector2 anchor, Vector2 position)
        {
            RectTransform rect = CreateRect(parent, name, anchor, anchor, position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static RawImage CreateRawImage(Transform parent, string name, Texture texture,
            Color color)
        {
            RectTransform rect = CreateRect(parent, name, Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero);
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text CreateText(Transform parent, string name, string value, int size,
            TextAnchor alignment, Color color)
        {
            RectTransform rect = CreateRect(parent, name, new Vector2(0f, 1f),
                new Vector2(0f, 1f), Vector2.zero, new Vector2(400f, 30f));
            rect.pivot = new Vector2(0f, 1f);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.text = value ?? "";
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            return text;
        }

        private Button CreateButton(Transform parent, string name, string label, int size,
            Vector2 dimensions, Vector2 position, Action onClick)
        {
            RectTransform rect = CreateRect(parent, name, new Vector2(0f, 1f),
                new Vector2(0f, 1f), position, dimensions);
            rect.pivot = new Vector2(0.5f, 0.5f);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(0.16f, 0.20f, 0.18f, 1f);
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = new Color(0.85f, 0.88f, 0.84f, 1f);
            colors.highlightedColor = new Color(1f, 0.90f, 0.64f, 1f);
            colors.pressedColor = new Color(0.93f, 0.72f, 0.36f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.38f, 0.40f, 0.38f, 0.45f);
            button.colors = colors;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            button.onClick.AddListener(() =>
                LastSignal.Core.AudioCue.Ui("Click"));
            if (onClick != null) button.onClick.AddListener(() => onClick());

            Text text = CreateText(rect, "Label", label, size, TextAnchor.MiddleCenter,
                Paper);
            Stretch(text.rectTransform, 8f, 4f);
            text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = new Vector2(8f, 4f);
            text.rectTransform.offsetMax = new Vector2(-8f, -4f);
            return button;
        }

        private static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect, float horizontal, float vertical)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(horizontal, vertical);
            rect.offsetMax = new Vector2(-horizontal, -vertical);
        }
    }
}

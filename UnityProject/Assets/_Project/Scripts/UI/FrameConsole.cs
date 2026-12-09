using LastSignal.Core;
using System;
using System.Linq;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// Frame console from Story Bible v1.5 §J.2 / §K.1.4 and mission D12.
    ///
    /// The console shows the live mast count, the frame demand, the bank's
    /// delivery envelope and the forecast tier at the same time, and it prints
    /// the arithmetic rather than disabling a button without explanation. Until
    /// the D12 charger is armed it runs as a forecast-only panel; the same code
    /// path commits the frame when a charger link exists.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FrameConsole : MonoBehaviour
    {
        public static FrameConsole Instance { get; private set; }

        public bool IsOpen { get; private set; }
        public FrameKind SelectedKind => kind;
        public int DisabledMasts => disabledMasts;
        public bool IsForecastOnly => !ChargerLinked;
        public OutcomeTier ForecastTier =>
            FrameMath.TierForDisabled(disabledMasts, CounterweightArmed);
        public bool CommitAvailable => FrameMath.IsLegal(kind, disabledMasts) &&
            (kind != FrameKind.Handover || FullEvidence);

        public bool FullEvidence
        {
            get
            {
                CampaignStateService campaign = Campaign;
                if (campaign == null) return false;
                string level = campaign.GetWorldState("evidence.level");
                return level == "full" ||
                       campaign.GetWorldState("evidence.full") == "true" ||
                       campaign.HasWorldFlag("evidence_full");
            }
        }

        public bool CounterweightArmed
        {
            get
            {
                CampaignStateService campaign = Campaign;
                return campaign != null &&
                       (campaign.GetWorldState("counterweight.armed") == "true" ||
                        campaign.HasWorldFlag("counterweight_armed"));
            }
        }

        public bool ChargerLinked
        {
            get
            {
                CampaignStateService campaign = Campaign;
                return campaign != null &&
                       (campaign.GetWorldState("charger.armed") == "true" ||
                        campaign.HasWorldFlag("charger_armed") ||
                        campaign.HasWorldFlag("d12_complete"));
            }
        }

        private CampaignStateService Campaign =>
            campaign != null ? campaign : FindAnyObjectByType<CampaignStateService>();

        private FrameKind kind = FrameKind.Plain;
        private int disabledMasts;
        private CampaignStateService campaign;
        private MissionService missions;

        private Canvas canvas;
        private CanvasGroup group;
        private Text mastCountText;
        private Image[] mastPips;
        private Text demandText;
        private Text tierText;
        private Text arithmeticText;
        private Text bankText;
        private Text statusText;
        private readonly Button[] frameButtons = new Button[3];
        private readonly Text[] frameLabels = new Text[3];

        private ThirdPersonController motor;
        private ThirdPersonCameraRig cameraRig;
        private PlayerInteractionBridge interactionBridge;
        private float previousTimeScale = 1f;
        private bool controlCaptured;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_FrameConsole");
            DontDestroyOnLoad(host);
            host.AddComponent<FrameConsole>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildUi();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void BuildUi()
        {
            NarrativeUIKit.EnsureEventSystem();
            canvas = NarrativeUIKit.CreateCanvas(transform, "UI_FrameConsole", 85);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            RectTransform panel = NarrativeUIKit.CreatePanel(canvas.transform,
                "UI_FramePanel", new Color(0.015f, 0.045f, 0.05f, 0.97f),
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-28f, 0f), new Vector2(600f, 780f));
            panel.pivot = new Vector2(1f, 0.5f);

            Text header = NarrativeUIKit.CreateText(panel, "Header", "FRAME CONSOLE", 26,
                TextAnchor.UpperLeft, NarrativeUIKit.Accent);
            Anchor(header.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -22f), new Vector2(-30f, -60f));

            Text sub = NarrativeUIKit.CreateText(panel, "Sub",
                "CORMORANT TOWER  \u00b7  TUNING ROOM", 12,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(sub.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -60f), new Vector2(-30f, -84f));

            mastCountText = NarrativeUIKit.CreateText(panel, "Masts", "7 LIVE  \u00b7  0 DISABLED",
                30, TextAnchor.UpperLeft, NarrativeUIKit.Paper);
            Anchor(mastCountText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -98f), new Vector2(-30f, -142f));

            mastPips = new Image[FrameMath.TotalMasts];
            for (int i = 0; i < mastPips.Length; i++)
            {
                Image pip = NarrativeUIKit.CreateImage(panel, "Mast_" + i,
                    NarrativeUIKit.Accent, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(30f + i * 54f, -154f), new Vector2(44f, 16f));
                pip.rectTransform.pivot = new Vector2(0f, 1f);
                mastPips[i] = pip;
            }

            demandText = NarrativeUIKit.CreateText(panel, "Demand", "DEMAND  110 QU", 22,
                TextAnchor.UpperLeft, NarrativeUIKit.Warning);
            Anchor(demandText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -190f), new Vector2(-30f, -222f));

            bankText = NarrativeUIKit.CreateText(panel, "Bank", "BANK  0 / 130 QU", 16,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(bankText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(300f, -194f), new Vector2(-30f, -220f));

            arithmeticText = NarrativeUIKit.CreateText(panel, "Arithmetic",
                "110 - 10 x 0 = 110 QU  <=  130 QU envelope", 15,
                TextAnchor.UpperLeft, NarrativeUIKit.CaptionColor);
            Anchor(arithmeticText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -230f), new Vector2(-30f, -254f));

            tierText = NarrativeUIKit.CreateText(panel, "Tier", "FORECAST  SAFE", 20,
                TextAnchor.UpperLeft, NarrativeUIKit.Good);
            Anchor(tierText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -264f), new Vector2(-30f, -296f));

            Image rule = NarrativeUIKit.CreateImage(panel, "Rule", NarrativeUIKit.Accent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -308f), new Vector2(-60f, 1f));
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);

            Text choose = NarrativeUIKit.CreateText(panel, "Choose",
                "FRAME PATH   \u2190 \u2192", 14, TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(choose.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(30f, -320f), new Vector2(-30f, -346f));

            for (int i = 0; i < 3; i++)
            {
                int captured = i;
                RectTransform row = NarrativeUIKit.CreatePanel(panel, "FrameRow_" + i,
                    new Color(0.07f, 0.12f, 0.13f, 1f), new Vector2(0f, 1f),
                    new Vector2(1f, 1f), new Vector2(0f, -354f - i * 62f),
                    new Vector2(-60f, 54f));
                row.pivot = new Vector2(0.5f, 1f);
                var button = row.gameObject.AddComponent<Button>();
                Image image = row.GetComponent<Image>();
                image.raycastTarget = true;
                button.targetGraphic = image;
                Navigation nav = button.navigation;
                nav.mode = Navigation.Mode.None;
                button.navigation = nav;
                button.onClick.AddListener(() =>
                {
                    kind = (FrameKind)captured;
                    AudioCue.Ui("Toggle");
                    Refresh();
                });

                Text label = NarrativeUIKit.CreateText(row, "Label", "", 18,
                    TextAnchor.MiddleLeft, NarrativeUIKit.Paper);
                RectTransform labelRect = label.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = new Vector2(18f, 4f);
                labelRect.offsetMax = new Vector2(-18f, -4f);
                frameButtons[i] = button;
                frameLabels[i] = label;
            }

            statusText = NarrativeUIKit.CreateText(panel, "Status", "", 14,
                TextAnchor.UpperLeft, NarrativeUIKit.Warning);
            Anchor(statusText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(30f, 96f), new Vector2(-30f, 150f));

            Text footer = NarrativeUIKit.CreateText(panel, "Footer",
                "\u2191 \u2193  MASTS     \u2190 \u2192  FRAME     E  COMMIT     V  CLOSE", 12,
                TextAnchor.LowerLeft, NarrativeUIKit.Muted);
            Anchor(footer.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(30f, 22f), new Vector2(-30f, 48f));

            Text hint = NarrativeUIKit.CreateText(canvas.transform, "UI_FrameHint",
                "V  FRAME CONSOLE", 14, TextAnchor.LowerRight,
                new Color(0.7f, 0.8f, 0.8f, 0.7f));
            RectTransform hintRect = hint.rectTransform;
            hintRect.anchorMin = new Vector2(1f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.anchoredPosition = new Vector2(-28f, 50f);
            hintRect.sizeDelta = new Vector2(220f, 24f);

            SetOpen(false);
        }

        private static void Anchor(RectTransform rect, Vector2 min, Vector2 max,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private void Update()
        {
            if (canvas == null) return;
            if (CinematicGate.Active)
            {
                if (IsOpen) SetOpen(false);
                return;
            }
            string scene = UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().name;
            bool inIsland = scene == "Island_Phase6" || scene == "Island_Phase5";
            bool blocked = DialogueRunner.Instance != null &&
                           DialogueRunner.Instance.IsActive;
            bool otherUi = (Phase6UI.Instance != null && Phase6UI.Instance.IsOpen) ||
                           (CampaignArchive.Instance != null &&
                            CampaignArchive.Instance.IsOpen);
            bool radio = RadioSystem.Instance != null && RadioSystem.Instance.IsOpen;

            if (!inIsland || blocked || otherUi || radio)
            {
                if (IsOpen) SetOpen(false);
                return;
            }

            if (Input.GetKeyDown(KeyCode.V))
            {
                SetOpen(!IsOpen);
                return;
            }

            if (!IsOpen) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SetOpen(false);
                return;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                SetDisabledMasts(disabledMasts + 1);
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                SetDisabledMasts(disabledMasts - 1);
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                CycleFrame(-1);
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                CycleFrame(1);
            if (Input.GetKeyDown(KeyCode.E))
                Commit();
        }

        public void SetOpen(bool open)
        {
            if (open && !IsOpen) CaptureControl();
            else if (!open && IsOpen) ReleaseControl();
            IsOpen = open;
            group.alpha = open ? 1f : 0f;
            group.blocksRaycasts = open;
            group.interactable = open;
            if (open)
            {
                SyncFromCampaign();
                Refresh();
            }
        }

        private void CaptureControl()
        {
            if (controlCaptured) return;
            controlCaptured = true;
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            motor = motor != null ? motor : FindAnyObjectByType<ThirdPersonController>();
            cameraRig = cameraRig != null
                ? cameraRig
                : FindAnyObjectByType<ThirdPersonCameraRig>();
            interactionBridge = interactionBridge != null
                ? interactionBridge
                : FindAnyObjectByType<PlayerInteractionBridge>();
            if (motor != null) motor.ControlEnabled = false;
            if (cameraRig != null) cameraRig.ReadPlayerInput = false;
            if (interactionBridge != null) interactionBridge.ReadPlayerInput = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void ReleaseControl()
        {
            if (!controlCaptured) return;
            controlCaptured = false;
            Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
            if (motor != null) motor.ControlEnabled = true;
            if (cameraRig != null) cameraRig.ReadPlayerInput = true;
            if (interactionBridge != null) interactionBridge.ReadPlayerInput = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void SyncFromCampaign()
        {
            CampaignStateService state = Campaign;
            if (state == null) return;
            string storedKind = state.GetWorldState("frame.kind");
            if (storedKind == "plain") kind = FrameKind.Plain;
            else if (storedKind == "disclosure") kind = FrameKind.Disclosure;
            else if (storedKind == "handover") kind = FrameKind.Handover;

            if (int.TryParse(state.GetWorldState("masts.disabled"),
                out int storedDisabled))
                disabledMasts = FrameMath.ClampDisabledMasts(storedDisabled);
        }

        public void SetDisabledMasts(int value)
        {
            disabledMasts = FrameMath.ClampDisabledMasts(value);
            AudioCue.Ui("Hover");
            if (kind == FrameKind.Handover && !FullEvidence)
                kind = FrameKind.Disclosure;
            Refresh();
        }

        public void CycleFrame(int direction)
        {
            int next = ((int)kind + direction + 3) % 3;
            kind = (FrameKind)next;
            AudioCue.Ui("Toggle");
            Refresh();
        }

        public void SelectFrame(FrameKind value)
        {
            kind = value;
            Refresh();
        }

        public bool Commit()
        {
            if (!CommitAvailable)
            {
                AudioCue.Ui("Error");
                Refresh();
                return false;
            }
            if (!ChargerLinked)
            {
                statusText.text =
                    "FORECAST ONLY  \u00b7  no charger link. Frame selection is not stored " +
                    "until D12 arms the charger.";
                AudioCue.Ui("Error");
                return false;
            }

            CampaignStateService state = Campaign;
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();
            state?.SetWorldState("frame.kind", kind.ToString().ToLowerInvariant());
            state?.SetWorldState("masts.disabled", disabledMasts.ToString());
            state?.SetWorldState("frame.demand",
                FrameMath.Demand(kind, disabledMasts).ToString());
            state?.SetWorldState("frame.tier",
                FrameMath.TierName(ForecastTier));
            state?.SetWorldState("frame.committed", "true");
            state?.SetWorldFlag("frame_committed");
            missions?.NotifyEvent("frame_committed");
            AudioCue.Ui("Confirm");
            statusText.text = "FRAME COMMITTED  \u00b7  " +
                FrameMath.KindName(kind) + "  \u00b7  " +
                FrameMath.TierName(ForecastTier) + "  \u00b7  CHARGER ARMED";
            statusText.color = NarrativeUIKit.Good;
            Refresh();
            return true;
        }

        private void Refresh()
        {
            CampaignStateService state = Campaign;
            int live = FrameMath.LiveMasts(disabledMasts);
            int demand = FrameMath.Demand(kind, disabledMasts);
            bool legal = FrameMath.IsLegal(kind, disabledMasts);
            bool handoverGate = kind == FrameKind.Handover && !FullEvidence;
            bool canCommit = legal && !handoverGate;
            OutcomeTier tier = ForecastTier;

            mastCountText.text = live + " LIVE  \u00b7  " + disabledMasts + " DISABLED";
            for (int i = 0; i < mastPips.Length; i++)
            {
                bool isLive = i < live;
                mastPips[i].color = isLive
                    ? NarrativeUIKit.Accent
                    : new Color(0.22f, 0.28f, 0.29f, 1f);
            }

            demandText.text = "DEMAND  " + demand + " QU";
            demandText.color = legal ? NarrativeUIKit.Warning : NarrativeUIKit.Danger;
            arithmeticText.text = FrameMath.ArithmeticLine(kind, disabledMasts);
            arithmeticText.color = legal ? NarrativeUIKit.CaptionColor
                : NarrativeUIKit.Danger;

            int charge = 0;
            if (state != null)
                int.TryParse(state.GetWorldState("bank.charge"), out charge);
            bankText.text = "BANK  " + charge + " / " + FrameMath.BankCapacity +
                " QU" + (state != null &&
                state.GetWorldState("charger.armed") == "true"
                    ? "  \u00b7  CHARGING" : "");
            bankText.color = charge >= demand ? NarrativeUIKit.Good
                : NarrativeUIKit.Muted;

            tierText.text = "FORECAST  " + FrameMath.TierName(tier) +
                (CounterweightArmed ? "  \u00b7  COUNTERWEIGHT OVERRIDE" : "");
            tierText.color = tier == OutcomeTier.Safe ? NarrativeUIKit.Good
                : tier == OutcomeTier.Strain ? NarrativeUIKit.Warning
                : NarrativeUIKit.Danger;

            for (int i = 0; i < 3; i++)
            {
                FrameKind rowKind = (FrameKind)i;
                int rowDemand = FrameMath.Demand(rowKind, disabledMasts);
                bool rowLegal = FrameMath.IsLegal(rowKind, disabledMasts);
                bool rowHandoverGate = rowKind == FrameKind.Handover && !FullEvidence;
                bool selected = rowKind == kind;
                string label = (selected ? "\u25b8  " : "   ") +
                    FrameMath.KindName(rowKind) + "      " + rowDemand + " QU";
                if (!rowLegal) label += "   \u00b7  OVER ENVELOPE";
                else if (rowHandoverGate) label += "   \u00b7  FULL EVIDENCE REQUIRED";
                else label += "   \u00b7  LEGAL";
                frameLabels[i].text = label;
                frameLabels[i].color = selected ? NarrativeUIKit.Accent
                    : rowLegal && !rowHandoverGate ? NarrativeUIKit.Paper
                    : NarrativeUIKit.Muted;
                frameButtons[i].interactable = true;
            }

            if (kind == FrameKind.Handover && !FullEvidence)
            {
                statusText.text =
                    "HANDOVER LOCKED  \u00b7  Full Evidence is required. Get the manifest " +
                    "original or a verified bonded copy, and open the Ledger.";
                statusText.color = NarrativeUIKit.Warning;
            }
            else if (!legal)
            {
                statusText.text = disabledMasts == 0
                    ? "DISCLOSURE GATE  \u00b7  140 QU exceeds the 130 QU envelope. " +
                      "Disable at least one mast."
                    : "FRAME OVER ENVELOPE  \u00b7  disable another mast.";
                statusText.color = NarrativeUIKit.Danger;
            }
            else if (!ChargerLinked)
            {
                statusText.text =
                    "FORECAST ONLY  \u00b7  charger offline. The arithmetic is live; " +
                    "commit opens when D12 arms the charger.";
                statusText.color = NarrativeUIKit.Muted;
            }
            else
            {
                statusText.text =
                    "READY  \u00b7  " + FrameMath.KindName(kind) + " at " +
                    live + " live masts  \u00b7  " + FrameMath.TierName(tier) +
                    ". Press E to commit.";
                statusText.color = NarrativeUIKit.Good;
            }

            if (!canCommit) statusText.color = NarrativeUIKit.Danger;
        }

        /// <summary>Test hook: set the campaign evidence level directly.</summary>
        public void ApplyForTest(int mastsDisabled, FrameKind frame, bool fullEvidence,
            bool counterweight, bool chargerLinked)
        {
            disabledMasts = FrameMath.ClampDisabledMasts(mastsDisabled);
            kind = frame;
            CampaignStateService state = Campaign;
            if (state == null) return;
            state.SetWorldState("evidence.level", fullEvidence ? "full" : "none");
            state.SetWorldState("counterweight.armed", counterweight ? "true" : "false");
            state.SetWorldState("charger.armed", chargerLinked ? "true" : "false");
            Refresh();
        }
    }
}

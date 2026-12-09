using LastSignal.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.UI
{
    [Serializable]
    public sealed class RadioLine
    {
        public string speaker;
        public string text;

        public RadioLine(string speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }

    [Serializable]
    public sealed class RadioTransmission
    {
        public string id;
        public string title;
        public string source;
        public float carrier;
        public string requiredMission;
        public string eventKey;
        public RadioLine[] lines;

        public RadioTransmission(string id, string title, float carrier, string source,
            string requiredMission, string eventKey, params RadioLine[] lines)
        {
            this.id = id;
            this.title = title;
            this.carrier = carrier;
            this.source = source;
            this.requiredMission = requiredMission;
            this.eventKey = eventKey;
            this.lines = lines ?? Array.Empty<RadioLine>();
        }
    }

    /// <summary>
    /// Canon radio traffic. Every quoted line is copied from Story Bible v1.5
    /// (§H mission dialogue sections); the carrier positions are interface
    /// parameters, not canon frequencies, and are documented as such.
    /// </summary>
    public static class RadioLibrary
    {
        public static readonly RadioTransmission[] Transmissions =
        {
            new RadioTransmission(
                "RADIO_M1_NULL", "UNKNOWN CARRIER", 91.3f,
                "Story Bible v1.5 §H.1 M1", "",
                "radio_m1_null",
                new RadioLine("UNKNOWN", "\u2014can you hear me? Don't\u2014")),
            new RadioTransmission(
                "RADIO_M2_NORTHWAY", "NORTHWAY SEVEN", 88.7f,
                "Story Bible v1.5 §H.1 M2", "M2",
                "radio_m2_northway",
                new RadioLine("MAREN'S RECORDING",
                    "Northway Seven, we're picking up a null on the north lane. " +
                    "Requesting a heading change."),
                new RadioLine("MAREN'S RECORDING",
                    "\u2026 Northway Seven, do you copy? We're in the null. " +
                    "I say again, we are in the null."),
                new RadioLine("MAREN'S RECORDING",
                    "Tell Rowan I'm sorry. Tell her I tried to\u2014")),
            new RadioTransmission(
                "RADIO_M4_WARDEN", "WARDEN SWEEP", 97.1f,
                "Story Bible v1.5 §H.1 M4", "M4",
                "radio_m4_warden",
                new RadioLine("VASK",
                    "North track, this is Actual. Do not approach the wreck. " +
                    "Repeat, do not approach the wreck. The site is not a rescue scene. " +
                    "Acknowledge."),
                new RadioLine("WARDEN", "Copy. What about the survivor?"),
                new RadioLine("VASK", "There is no survivor. Acknowledge.")),
            new RadioTransmission(
                "RADIO_M5_TIDELINE", "TIDELINE", 103.5f,
                "Story Bible v1.5 §H.1 M5", "M5",
                "radio_m5_tideline",
                new RadioLine("NUWAN",
                    "You want the map. Everyone wants the map. First you fix the water. " +
                    "Then we eat. Then we talk about maps."),
                new RadioLine("MIRI",
                    "Sit. Drink. You're not useful to anyone dehydrated."),
                new RadioLine("ISHA",
                    "He likes you. That's not the same as trusting you.")),
            new RadioTransmission(
                "RADIO_M6_RELAY", "RELAY BURST", 101.9f,
                "Story Bible v1.5 §H.1 M6", "M6",
                "radio_m6_relay",
                new RadioLine("ISHA", "You see the cut? Clean or torn?"),
                new RadioLine("ROWAN", "Clean. Someone used cutters. This wasn't weather."),
                new RadioLine("ISHA", "Then they know we're listening."),
                new RadioLine("ROWAN",
                    "Quiet window. Zero four ten to zero seven forty. " +
                    "That's a schedule. Someone's turning the island off.")),
            new RadioTransmission(
                "RADIO_M10_PULSE", "HARD PULSE", 95.4f,
                "Story Bible v1.5 §H.1 M10", "M10",
                "radio_m10_pulse",
                new RadioLine("WARDEN", "Pulse in thirty. Go dark."),
                new RadioLine("ROWAN",
                    "Four pulses a day. Every day. That's not weather. That's a schedule.")),
            new RadioTransmission(
                "RADIO_M22_WHISPER", "UNREGISTERED SET", 105.8f,
                "Story Bible v1.5 §H.1 M22", "M22",
                "radio_m22_whisper",
                new RadioLine("NOOR",
                    "Rowan. Don't shout. The Ledger remembers. Trust the one who limps."),
                new RadioLine("OSTRANDER", "That was not authorised."),
                new RadioLine("VASK",
                    "She's not lying about the route. She's lying about what she knew " +
                    "when she signed it.")),
            new RadioTransmission(
                "RADIO_M26_DIAGNOSTIC", "DIAGNOSTIC LOOP", 99.2f,
                "Story Bible v1.5 §H.1 M26", "M26",
                "radio_m26_diagnostic",
                new RadioLine("NOOR",
                    "Thirteen units. From the dam, not the bank. " +
                    "The bank stays at zero until the night we mean it."),
                new RadioLine("NOOR", "Don't shout. That's all I could send.")),
            new RadioTransmission(
                "RADIO_M27_TUNING", "ARRAY TUNING", 107.1f,
                "Story Bible v1.5 §H.1 M27", "M27",
                "radio_m27_tuning",
                new RadioLine("NOOR",
                    "Seat it flat. If the collar bites unevenly, the whole array sings off-key."),
                new RadioLine("ROWAN", "Everything on this island sings."),
                new RadioLine("NOOR", "Yes. That's the problem."),
                new RadioLine("VASK",
                    "Patrol's at the base. They're arguing about who climbs. " +
                    "You have maybe six minutes.")),
            new RadioTransmission(
                "RADIO_M29_RIDGE", "RIDGE LINE", 93.6f,
                "Story Bible v1.5 §H.1 M29", "M29",
                "radio_m29_ridge",
                new RadioLine("VASK",
                    "Strand, the Array is not being stolen. It's being used. " +
                    "There's a difference and you know it."),
                new RadioLine("STRAND", "I know what happens to us if it stops."),
                new RadioLine("ROWAN", "It doesn't stop. It speaks."),
                new RadioLine("NOOR", "Cell three is running hot. Vent it or lose it."),
                new RadioLine("ALLY LEADER", "Ridge is holding. Send us the next load.")),
            new RadioTransmission(
                "RADIO_M30_PARLEY", "CORE PARLEY", 89.9f,
                "Story Bible v1.5 §H.1 M30 Part B", "M30",
                "radio_m30_parley",
                new RadioLine("OSTRANDER", "You have the evidence. You do not have the authority."),
                new RadioLine("ROWAN", "Then authorise it."),
                new RadioLine("OSTRANDER",
                    "And if I do, what happens to the people who kept this running?"),
                new RadioLine("ROWAN",
                    "They get to be in the record. That's more than the wrecks got.")),
            new RadioTransmission(
                "RADIO_M30_RECEIPT", "PSN WATCH DESK", 87.9f,
                "Story Bible v1.5 §H.1 M30 Part C", "M30",
                "radio_m30_receipt",
                new RadioLine("PSN WATCH DESK",
                    "Station receiving. Signal authenticated. Receipt code follows."),
                new RadioLine("PSN WATCH DESK",
                    "Vessel dispatched. Maintain position. Help is coming.")),
        };

        public static RadioTransmission Find(string id)
        {
            for (int i = 0; i < Transmissions.Length; i++)
            {
                if (Transmissions[i].id == id) return Transmissions[i];
            }
            return null;
        }
    }

    /// <summary>
    /// Field radio: continuous tuning across the band, carrier lock, and a held
    /// burst decode that writes the transcript into the journal/campaign state.
    /// The panel is created at runtime so the binary island scene does not need
    /// to be rebuilt to gain the feature.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RadioSystem : MonoBehaviour
    {
        public static RadioSystem Instance { get; private set; }

        public bool IsOpen { get; private set; }
        public float Frequency => frequency;
        public float Signal => CurrentSignal();
        public RadioTransmission LockedTransmission => FindLocked();
        public int DecodedCount { get; private set; }
        public bool IsDecoding => decodeProgress > 0f && !decodeComplete;
        public string LastDecodedId { get; private set; } = "";

        private const float TuneSpeed = 1.7f;
        private const float DecodeSeconds = 1.6f;

        private Canvas canvas;
        private CanvasGroup group;
        private Text frequencyText;
        private Text carrierText;
        private Text titleText;
        private Text sourceText;
        private Text transcriptText;
        private Text footerText;
        private Text hintText;
        private RectTransform needle;
        private Image[] signalBars;
        private Image decodeFill;
        private RectTransform panel;
        private AudioSource staticSource;
        private float frequency = 88.0f;
        private float decodeProgress;
        private bool decodeComplete;
        private bool wasOpen;
        private CampaignStateService campaign;
        private MissionService missions;
        private readonly StringBuilder transcriptBuilder = new StringBuilder();
        private ThirdPersonController motor;
        private ThirdPersonCameraRig cameraRig;
        private PlayerInteractionBridge interactionBridge;
        private float previousTimeScale = 1f;
        private bool controlCaptured;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_RadioSystem");
            DontDestroyOnLoad(host);
            host.AddComponent<RadioSystem>();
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
            canvas = NarrativeUIKit.CreateCanvas(transform, "UI_Radio", 80);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            panel = NarrativeUIKit.CreatePanel(canvas.transform, "UI_RadioPanel",
                new Color(0.015f, 0.04f, 0.045f, 0.97f), new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f), new Vector2(28f, 0f), new Vector2(520f, 760f));
            panel.pivot = new Vector2(0f, 0.5f);

            Text header = NarrativeUIKit.CreateText(panel, "Header", "FIELD RADIO", 26,
                TextAnchor.UpperLeft, NarrativeUIKit.Accent);
            Anchor(header.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(28f, -22f), new Vector2(-28f, -60f));

            Text sub = NarrativeUIKit.CreateText(panel, "Sub",
                "RK-7 SURVIVAL SET  \u00b7  BAND 88.0\u2013108.0", 13,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(sub.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(28f, -60f), new Vector2(-28f, -86f));

            frequencyText = NarrativeUIKit.CreateText(panel, "Frequency", "088.0 MHz", 54,
                TextAnchor.MiddleLeft, NarrativeUIKit.Paper);
            Anchor(frequencyText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(28f, -98f), new Vector2(-28f, -170f));

            RectTransform band = NarrativeUIKit.CreateRect(panel, "Band",
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -190f), new Vector2(-56f, 34f));
            band.pivot = new Vector2(0.5f, 1f);
            Image bandBg = band.gameObject.AddComponent<Image>();
            bandBg.color = new Color(0.07f, 0.13f, 0.14f, 1f);
            bandBg.raycastTarget = false;

            Image bandLine = NarrativeUIKit.CreateImage(band, "Line", NarrativeUIKit.Muted,
                new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero,
                new Vector2(-20f, 1f));
            bandLine.rectTransform.pivot = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < RadioLibrary.Transmissions.Length; i++)
            {
                RadioTransmission transmission = RadioLibrary.Transmissions[i];
                float t = Mathf.InverseLerp(RadioBand.MinimumFrequency,
                    RadioBand.MaximumFrequency, transmission.carrier);
                Image tick = NarrativeUIKit.CreateImage(band, "Tick_" + i,
                    IsAvailable(transmission)
                        ? new Color(0.36f, 0.82f, 0.95f, 0.75f)
                        : new Color(0.30f, 0.36f, 0.36f, 0.45f),
                    new Vector2(t, 0.5f), new Vector2(t, 0.5f), Vector2.zero,
                    new Vector2(2f, 20f));
                tick.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            }

            needle = NarrativeUIKit.CreateRect(band, "Needle",
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero,
                new Vector2(4f, 44f));
            Image needleImage = needle.gameObject.AddComponent<Image>();
            needleImage.color = NarrativeUIKit.Warning;
            needleImage.raycastTarget = false;

            signalBars = new Image[8];
            for (int i = 0; i < signalBars.Length; i++)
            {
                Image bar = NarrativeUIKit.CreateImage(panel, "Signal_" + i,
                    new Color(0.18f, 0.26f, 0.27f, 1f), new Vector2(0f, 1f),
                    new Vector2(0f, 1f), new Vector2(28f + i * 18f, -232f),
                    new Vector2(12f, 16f));
                bar.rectTransform.pivot = new Vector2(0f, 1f);
                signalBars[i] = bar;
            }

            carrierText = NarrativeUIKit.CreateText(panel, "Carrier", "NO CARRIER", 15,
                TextAnchor.MiddleLeft, NarrativeUIKit.Warning);
            Anchor(carrierText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(186f, -228f), new Vector2(-28f, -250f));

            titleText = NarrativeUIKit.CreateText(panel, "Title", "", 22,
                TextAnchor.UpperLeft, NarrativeUIKit.Paper);
            Anchor(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(28f, -266f), new Vector2(-28f, -300f));

            sourceText = NarrativeUIKit.CreateText(panel, "Source", "", 12,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(sourceText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(28f, -300f), new Vector2(-28f, -322f));

            Image rule = NarrativeUIKit.CreateImage(panel, "Rule", NarrativeUIKit.Accent,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -334f),
                new Vector2(-56f, 1f));
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);

            transcriptText = NarrativeUIKit.CreateText(panel, "Transcript", "", 17,
                TextAnchor.UpperLeft, NarrativeUIKit.CaptionColor);
            Anchor(transcriptText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(28f, 92f), new Vector2(-28f, -348f));
            transcriptText.verticalOverflow = VerticalWrapMode.Truncate;

            RectTransform decodeBg = NarrativeUIKit.CreateRect(panel, "DecodeBg",
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 58f),
                new Vector2(-56f, 14f));
            decodeBg.pivot = new Vector2(0.5f, 0f);
            Image decodeBgImage = decodeBg.gameObject.AddComponent<Image>();
            decodeBgImage.color = new Color(0.08f, 0.14f, 0.15f, 1f);
            decodeBgImage.raycastTarget = false;

            Image decode = NarrativeUIKit.CreateImage(decodeBg, "DecodeFill",
                NarrativeUIKit.Accent, new Vector2(0f, 0f), new Vector2(0f, 1f),
                Vector2.zero, new Vector2(0f, 0f));
            decode.rectTransform.pivot = new Vector2(0f, 0.5f);
            decodeFill = decode;

            footerText = NarrativeUIKit.CreateText(panel, "Footer",
                "\u2190 \u2192  TUNE     TAB  NEXT SIGNAL     HOLD E  DECODE     R  CLOSE", 12,
                TextAnchor.LowerLeft, NarrativeUIKit.Muted);
            Anchor(footerText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(28f, 22f), new Vector2(-28f, 48f));

            hintText = NarrativeUIKit.CreateText(canvas.transform, "UI_RadioHint",
                "R  RADIO", 14, TextAnchor.LowerRight, new Color(0.7f, 0.8f, 0.8f, 0.7f));
            RectTransform hintRect = hintText.rectTransform;
            hintRect.anchorMin = new Vector2(1f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.anchoredPosition = new Vector2(-28f, 22f);
            hintRect.sizeDelta = new Vector2(220f, 24f);

            staticSource = gameObject.AddComponent<AudioSource>();
            staticSource.playOnAwake = false;
            staticSource.loop = true;
            staticSource.spatialBlend = 0f;
            staticSource.volume = 0.10f;
            AudioClip staticClip = Resources.Load<AudioClip>("Audio/Radio/RADIO_Static");
            if (staticClip != null)
            {
                staticSource.clip = staticClip;
                staticSource.Play();
            }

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
                hintText.gameObject.SetActive(false);
                return;
            }
            string scene = UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().name;
            bool inIsland = scene == "Island_Phase6" || scene == "Island_Phase5";
            bool blocked = DialogueRunner.Instance != null &&
                           DialogueRunner.Instance.IsActive;
            bool otherUi = (Phase6UI.Instance != null && Phase6UI.Instance.IsOpen) ||
                           (FrameConsole.Instance != null && FrameConsole.Instance.IsOpen) ||
                           (CampaignArchive.Instance != null &&
                            CampaignArchive.Instance.IsOpen);
            hintText.gameObject.SetActive(inIsland && !IsOpen && !blocked && !otherUi);

            if (!inIsland || blocked || otherUi)
            {
                if (IsOpen) SetOpen(false);
                return;
            }

            if (Input.GetKeyDown(KeyCode.R) && !otherUi)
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

            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                TuneBy(-TuneSpeed * Time.unscaledDeltaTime);
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                TuneBy(TuneSpeed * Time.unscaledDeltaTime);
            if (Input.GetKeyDown(KeyCode.Tab))
                NextSignal();

            RadioTransmission locked = FindLocked();
            if (locked != null && !decodeComplete &&
                (IsDecoded(locked) || RadioBand.CanDecode(frequency, locked.carrier)))
            {
                if (Input.GetKey(KeyCode.E))
                {
                    decodeProgress += Time.unscaledDeltaTime / DecodeSeconds;
                    if (decodeProgress >= 1f)
                    {
                        decodeProgress = 1f;
                        CompleteDecode(locked);
                    }
                }
                else if (!IsDecoded(locked))
                {
                    decodeProgress = Mathf.MoveTowards(decodeProgress, 0f,
                        Time.unscaledDeltaTime * 1.8f);
                }
            }
            else if (!Input.GetKey(KeyCode.E) && !decodeComplete)
            {
                decodeProgress = Mathf.MoveTowards(decodeProgress, 0f,
                    Time.unscaledDeltaTime * 1.8f);
            }

            Refresh();
        }

        public void SetOpen(bool open)
        {
            if (open && !IsOpen) CaptureControl();
            else if (!open && IsOpen) ReleaseControl();

            IsOpen = open;
            group.alpha = open ? 1f : 0f;
            group.blocksRaycasts = open;
            group.interactable = open;
            panel.gameObject.SetActive(true);
            if (staticSource != null) staticSource.volume = open ? 0.10f : 0f;
            if (open)
            {
                wasOpen = true;
                decodeProgress = 0f;
                decodeComplete = false;
                FrequencyToNearestAvailable();
                Refresh();
            }
            else if (wasOpen)
            {
                wasOpen = false;
                decodeProgress = 0f;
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

        public void TuneBy(float delta)
        {
            frequency = RadioBand.Clamp(frequency + delta);
            decodeProgress = 0f;
            decodeComplete = false;
            if (Mathf.Abs(delta) > 0.35f)
                AudioCue.Radio("RADIO_Tune", 0.35f);
        }

        public void NextSignal()
        {
            RadioTransmission[] available = Available();
            if (available.Length == 0) return;
            float best = frequency;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < available.Length; i++)
            {
                float distance = Mathf.Abs(available[i].carrier - frequency);
                if (distance < 0.02f) distance = 200f;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = available[i].carrier;
                }
            }
            frequency = best;
            AudioCue.Radio("RADIO_Beep", 0.6f);
        }

        private void FrequencyToNearestAvailable()
        {
            RadioTransmission[] available = Available();
            if (available.Length == 0) return;
            float best = available[0].carrier;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < available.Length; i++)
            {
                float distance = Mathf.Abs(available[i].carrier - frequency);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = available[i].carrier;
                }
            }
            if (bestDistance > 6f) frequency = best;
        }

        public bool IsDecoded(RadioTransmission transmission)
        {
            if (transmission == null) return false;
            if (LastDecodedId == transmission.id) return true;
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            return campaign != null &&
                   campaign.GetWorldState("radio." + transmission.id + ".decoded") == "true";
        }

        private bool IsAvailable(RadioTransmission transmission)
        {
            if (transmission == null) return false;
            if (string.IsNullOrEmpty(transmission.requiredMission)) return true;
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();
            if (missions == null) return false;
            if (missions.ActiveMissionId == transmission.requiredMission) return true;
            return missions.CompletedMissions.Contains(transmission.requiredMission);
        }

        private RadioTransmission[] Available()
        {
            var list = new List<RadioTransmission>();
            for (int i = 0; i < RadioLibrary.Transmissions.Length; i++)
            {
                if (IsAvailable(RadioLibrary.Transmissions[i]))
                    list.Add(RadioLibrary.Transmissions[i]);
            }
            return list.ToArray();
        }

        private float CurrentSignal()
        {
            float best = 0f;
            RadioTransmission[] available = Available();
            for (int i = 0; i < available.Length; i++)
                best = Mathf.Max(best, RadioBand.Signal(frequency, available[i].carrier));
            return best;
        }

        private RadioTransmission FindLocked()
        {
            RadioTransmission[] available = Available();
            for (int i = 0; i < available.Length; i++)
            {
                if (RadioBand.IsLocked(frequency, available[i].carrier))
                    return available[i];
            }
            return null;
        }

        private void CompleteDecode(RadioTransmission transmission)
        {
            decodeComplete = true;
            LastDecodedId = transmission.id;
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            campaign?.SetWorldState("radio." + transmission.id + ".decoded", "true");
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();
            if (!string.IsNullOrEmpty(transmission.eventKey))
                missions?.NotifyEvent(transmission.eventKey);
            AudioCue.Radio("RADIO_Burst", 0.8f);
            GameNotifications.Show("TRANSCRIPT DECODED  \u00b7  " + transmission.title);
        }

        private void Refresh()
        {
            frequencyText.text = frequency.ToString("000.0") + " MHz";
            float t = Mathf.InverseLerp(RadioBand.MinimumFrequency,
                RadioBand.MaximumFrequency, frequency);
            needle.anchorMin = new Vector2(t, 0.5f);
            needle.anchorMax = new Vector2(t, 0.5f);

            float signal = CurrentSignal();
            int lit = Mathf.RoundToInt(signal * signalBars.Length);
            for (int i = 0; i < signalBars.Length; i++)
            {
                signalBars[i].color = i < lit
                    ? Color.Lerp(NarrativeUIKit.Warning, NarrativeUIKit.Good,
                        signal)
                    : new Color(0.18f, 0.26f, 0.27f, 1f);
            }

            RadioTransmission locked = FindLocked();
            if (locked == null)
            {
                carrierText.text = signal > 0.2f ? "CARRIER DRIFT" : "NO CARRIER";
                carrierText.color = signal > 0.2f ? NarrativeUIKit.Warning
                    : NarrativeUIKit.Muted;
                titleText.text = "";
                sourceText.text = "";
                transcriptText.text = transcriptBuilder.Length == 0
                    ? "Tune across the band. Signals appear as ticks above."
                    : transcriptBuilder.ToString();
            }
            else
            {
                bool decoded = IsDecoded(locked);
                carrierText.text = decoded ? "CARRIER LOCKED  \u00b7  DECODED"
                    : "CARRIER LOCKED";
                carrierText.color = decoded ? NarrativeUIKit.Good
                    : NarrativeUIKit.Warning;
                titleText.text = locked.title;
                sourceText.text = locked.source;
                transcriptText.text = decoded
                    ? BuildTranscript(locked)
                    : "ENCRYPTED BURST  \u00b7  HOLD E TO DECODE";
            }

            decodeFill.rectTransform.anchorMax = new Vector2(
                Mathf.Clamp01(decodeProgress), 1f);
            decodeFill.color = decodeProgress >= 1f
                ? NarrativeUIKit.Good
                : NarrativeUIKit.Accent;

            if (locked != null && IsDecoded(locked))
                footerText.text = "DECODED  \u00b7  " + locked.lines.Length +
                    " LINES  \u00b7  R  CLOSE";
            else if (locked != null)
                footerText.text = "HOLD E  DECODE     \u2190 \u2192  TUNE     R  CLOSE";
            else
                footerText.text =
                    "\u2190 \u2192  TUNE     TAB  NEXT SIGNAL     R  CLOSE";
        }

        private string BuildTranscript(RadioTransmission transmission)
        {
            transcriptBuilder.Length = 0;
            for (int i = 0; i < transmission.lines.Length; i++)
            {
                RadioLine line = transmission.lines[i];
                transcriptBuilder.Append("<color=#5CD1E8>");
                transcriptBuilder.Append(line.speaker);
                transcriptBuilder.Append("</color>\n");
                transcriptBuilder.Append(line.text);
                if (i < transmission.lines.Length - 1)
                    transcriptBuilder.Append("\n\n");
            }
            return transcriptBuilder.ToString();
        }

        /// <summary>Test and accessibility hook: decode a transmission directly.</summary>
        public bool DecodeById(string transmissionId)
        {
            RadioTransmission transmission = RadioLibrary.Find(transmissionId);
            if (transmission == null || !IsAvailable(transmission)) return false;
            frequency = transmission.carrier;
            CompleteDecode(transmission);
            Refresh();
            return true;
        }

        public void CountDecodedForTest()
        {
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            DecodedCount = 0;
            for (int i = 0; i < RadioLibrary.Transmissions.Length; i++)
            {
                if (IsDecoded(RadioLibrary.Transmissions[i])) DecodedCount++;
            }
        }
    }
}

using LastSignal.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.UI
{
    [Serializable]
    public sealed class CampaignCanon
    {
        public float islandKm2;
        public float playableKm2;
        public float scenicKm2;
        public int mountVessaMetres;
        public int campaignMinutes;
        public int d12Minutes;
    }

    [Serializable]
    public sealed class CampaignObjective
    {
        public string kind;
        public string text;
    }

    [Serializable]
    public sealed class CampaignMission
    {
        public string id;
        public string title;
        public string act;
        public string location;
        public string minutes;
        public string components;
        public string characters;
        public string factions;
        public string purpose;
        public string summary;
        public CampaignObjective[] objectives;
        public bool playable;
        public string canonSource;
    }

    [Serializable]
    public sealed class CampaignRegion
    {
        public string name;
        public string areaKm2;
        public string elevation;
        public string surface;
        public string landmark;
        public string act;
    }

    [Serializable]
    public sealed class CampaignCinematic
    {
        public string id;
        public string title;
        public string duration;
        public string trigger;
        public string skippable;
        public string type;
    }

    [Serializable]
    public sealed class CampaignEnding
    {
        public string id;
        public string title;
        public string cinematic;
        public string oneLine;
        public string[] gates;
        public string island;
    }

    [Serializable]
    public sealed class CampaignManifest
    {
        public string schema;
        public CampaignCanon canon;
        public CampaignMission[] missions;
        public CampaignRegion[] regions;
        public CampaignCinematic[] cinematics;
        public CampaignEnding[] endings;
    }

    /// <summary>
    /// In-game campaign archive. It presents the canonical mission, region,
    /// cinematic and ending records from <c>campaign_manifest.json</c>, which is
    /// generated from the Story Bible and the Production Bible. It is a reading
    /// surface for real data, not a substitute for mission gameplay: a mission is
    /// labelled PLAYABLE only when its MissionDefinition asset is flagged
    /// playable, and regions state the current build's actual extent.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CampaignArchive : MonoBehaviour
    {
        public static CampaignArchive Instance { get; private set; }

        public bool IsOpen { get; private set; }
        public CampaignManifest Manifest { get; private set; }
        public int ActiveTab { get; private set; }
        public int SelectedIndex { get; private set; }
        public int Page { get; private set; }
        public const int PageSize = 10;

        private Canvas canvas;
        private CanvasGroup group;
        private RectTransform listColumn;
        private Text headerText;
        private Text tabText;
        private Text listText;
        private Text detailText;
        private Text footerText;
        private CampaignMission[] missions = Array.Empty<CampaignMission>();
        private CampaignRegion[] regions = Array.Empty<CampaignRegion>();
        private CampaignCinematic[] cinematics = Array.Empty<CampaignCinematic>();
        private CampaignEnding[] endings = Array.Empty<CampaignEnding>();
        private MissionService missionService;

        private ThirdPersonController motor;
        private ThirdPersonCameraRig cameraRig;
        private PlayerInteractionBridge interactionBridge;
        private float previousTimeScale = 1f;
        private bool controlCaptured;

        private static readonly string[] TabNames =
            { "MISSIONS", "REGIONS", "CINEMATICS", "ENDINGS" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_CampaignArchive");
            DontDestroyOnLoad(host);
            host.AddComponent<CampaignArchive>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadManifest();
            BuildUi();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void LoadManifest()
        {
            TextAsset asset = Resources.Load<TextAsset>("Data/campaign_manifest");
            if (asset == null)
            {
                Debug.LogWarning("[ARCHIVE] campaign_manifest.json missing.");
                Manifest = new CampaignManifest();
                return;
            }
            Manifest = JsonUtility.FromJson<CampaignManifest>(asset.text);
            if (Manifest == null) Manifest = new CampaignManifest();
            missions = Manifest.missions ?? Array.Empty<CampaignMission>();
            regions = Manifest.regions ?? Array.Empty<CampaignRegion>();
            cinematics = Manifest.cinematics ?? Array.Empty<CampaignCinematic>();
            endings = Manifest.endings ?? Array.Empty<CampaignEnding>();
        }

        private void BuildUi()
        {
            NarrativeUIKit.EnsureEventSystem();
            canvas = NarrativeUIKit.CreateCanvas(transform, "UI_CampaignArchive", 88);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            RectTransform panel = NarrativeUIKit.CreatePanel(canvas.transform,
                "UI_ArchivePanel", new Color(0.015f, 0.035f, 0.042f, 0.98f),
                Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-120f, -90f));

            headerText = NarrativeUIKit.CreateText(panel, "Header",
                "CAMPAIGN ARCHIVE", 32, TextAnchor.UpperLeft, NarrativeUIKit.Accent);
            Anchor(headerText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(40f, -34f), new Vector2(-40f, -74f));

            tabText = NarrativeUIKit.CreateText(panel, "Tabs", "", 16,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(tabText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(40f, -78f), new Vector2(-40f, -104f));

            Image rule = NarrativeUIKit.CreateImage(panel, "Rule", NarrativeUIKit.Accent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -112f), new Vector2(-80f, 1f));
            rule.rectTransform.pivot = new Vector2(0.5f, 1f);

            listText = NarrativeUIKit.CreateText(panel, "List", "", 18,
                TextAnchor.UpperLeft, NarrativeUIKit.Paper);
            Anchor(listText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(40f, 70f), new Vector2(600f, -130f));
            listText.verticalOverflow = VerticalWrapMode.Truncate;

            Image divider = NarrativeUIKit.CreateImage(panel, "Divider",
                new Color(0.24f, 0.36f, 0.38f, 0.8f), new Vector2(0f, 0f),
                new Vector2(0f, 1f), new Vector2(622f, 0f), new Vector2(1f, 0f));
            divider.rectTransform.pivot = new Vector2(0.5f, 1f);

            detailText = NarrativeUIKit.CreateText(panel, "Detail", "", 17,
                TextAnchor.UpperLeft, NarrativeUIKit.CaptionColor);
            Anchor(detailText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(648f, 70f), new Vector2(-40f, -130f));
            detailText.verticalOverflow = VerticalWrapMode.Truncate;

            footerText = NarrativeUIKit.CreateText(panel, "Footer",
                "\u2191 \u2193  SELECT     PAGE UP / DOWN  SCROLL     1-4  TAB     B  CLOSE", 13,
                TextAnchor.LowerLeft, NarrativeUIKit.Muted);
            Anchor(footerText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(40f, 26f), new Vector2(-40f, 52f));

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

        private int Count => ActiveTab == 0 ? missions.Length
            : ActiveTab == 1 ? regions.Length
            : ActiveTab == 2 ? cinematics.Length
            : endings.Length;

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
            bool otherUi = Phase6UI.Instance != null && Phase6UI.Instance.IsOpen;
            bool radio = RadioSystem.Instance != null && RadioSystem.Instance.IsOpen;
            bool frame = FrameConsole.Instance != null && FrameConsole.Instance.IsOpen;

            if (!inIsland || blocked || otherUi || radio || frame)
            {
                if (IsOpen) SetOpen(false);
                return;
            }

            if (Input.GetKeyDown(KeyCode.B))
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

            for (int i = 0; i < 4; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    SetTab(i);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
                Select(SelectedIndex - 1);
            if (Input.GetKeyDown(KeyCode.DownArrow))
                Select(SelectedIndex + 1);
            if (Input.GetKeyDown(KeyCode.PageUp))
                Page = Mathf.Max(0, Page - 1);
            if (Input.GetKeyDown(KeyCode.PageDown))
                Page = Mathf.Min(Mathf.Max(0, (Count - 1) / PageSize), Page + 1);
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
            if (open) Refresh();
        }

        public void SetTab(int tab)
        {
            ActiveTab = Mathf.Clamp(tab, 0, 3);
            SelectedIndex = 0;
            Page = 0;
            AudioCue.Ui("Toggle");
            Refresh();
        }

        public void Select(int index)
        {
            if (Count == 0) return;
            SelectedIndex = Mathf.Clamp(index, 0, Count - 1);
            Page = SelectedIndex / PageSize;
            AudioCue.Ui("Hover");
            Refresh();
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

        private void Refresh()
        {
            if (Manifest == null || headerText == null) return;
            missionService = missionService != null
                ? missionService
                : FindAnyObjectByType<MissionService>();

            headerText.text = "CAMPAIGN ARCHIVE  \u00b7  " + missions.Length +
                " MISSIONS  \u00b7  " + regions.Length + " REGIONS  \u00b7  " +
                cinematics.Length + " CINEMATICS  \u00b7  " + endings.Length + " ENDINGS";

            var tabs = new StringBuilder();
            for (int i = 0; i < TabNames.Length; i++)
            {
                if (i > 0) tabs.Append("     ");
                tabs.Append(i == ActiveTab ? "<color=#5CD1E8>\u25b8 " : "  ");
                tabs.Append((i + 1) + "  " + TabNames[i]);
                if (i == ActiveTab) tabs.Append("</color>");
            }
            tabText.text = tabs.ToString();

            var list = new StringBuilder();
            int start = Page * PageSize;
            int end = Mathf.Min(Count, start + PageSize);
            for (int i = start; i < end; i++)
            {
                if (i > 0) list.Append('\n');
                list.Append(i == SelectedIndex ? "<color=#5CD1E8>\u25b8 </color>"
                    : "   ");
                list.Append(ListLabel(i));
            }
            if (Count == 0) list.Append("No records.");
            listText.text = list.ToString();

            detailText.text = SelectedIndex < Count ? Detail(SelectedIndex)
                : "No record selected.";

            footerText.text =
                "\u2191 \u2193  SELECT     PAGE UP / DOWN  SCROLL     1-4  TAB     B  CLOSE" +
                "     \u00b7     CANON: 214 km\u00b2 island, 70.3 km\u00b2 playable, " +
                "Vessa 780 m";
        }

        private string ListLabel(int index)
        {
            switch (ActiveTab)
            {
                case 0:
                {
                    CampaignMission mission = missions[index];
                    bool complete = missionService != null &&
                        missionService.CompletedMissions.Contains(mission.id);
                    string status = mission.playable
                        ? (complete ? "<color=#84DB9E>PLAYED</color>"
                                    : "<color=#84DB9E>PLAYABLE</color>")
                        : "<color=#8A9A9B>DATA ONLY</color>";
                    return mission.id + "   " + mission.title + "   " + status;
                }
                case 1:
                    return regions[index].name + "   " +
                        regions[index].areaKm2 + " km\u00b2";
                case 2:
                    return cinematics[index].id + "   " + cinematics[index].title +
                        "   <color=#8A9A9B>" + cinematics[index].duration + "</color>";
                default:
                    return endings[index].title + "   <color=#8A9A9B>" +
                        endings[index].cinematic + "</color>";
            }
        }

        private string Detail(int index)
        {
            var text = new StringBuilder();
            switch (ActiveTab)
            {
                case 0: return MissionDetail(missions[index]);
                case 1:
                {
                    CampaignRegion region = regions[index];
                    text.Append(Title(region.name));
                    text.Append(Line("ACT", region.act));
                    text.Append(Line("AREA", region.areaKm2 + " km\u00b2"));
                    text.Append(Line("ELEVATION", region.elevation + " m"));
                    text.Append(Line("SURFACE", region.surface));
                    text.Append(Line("LANDMARK", region.landmark));
                    text.Append("\n<color=#E0A54E>IMPLEMENTATION</color>\n");
                    text.Append("Design data only. The current playable build is a " +
                        "260 \u00d7 260 m southern slice (0.0676 km\u00b2); the full " +
                        "70.3 km\u00b2 region set and Mount Vessa at 780 m are not " +
                        "implemented.");
                    return text.ToString();
                }
                case 2:
                {
                    CampaignCinematic cinematic = cinematics[index];
                    text.Append(Title(cinematic.id + "  \u00b7  " + cinematic.title));
                    text.Append(Line("DURATION", cinematic.duration));
                    text.Append(Line("TRIGGER", cinematic.trigger));
                    text.Append(Line("SKIPPABLE", cinematic.skippable));
                    text.Append(Line("TYPE", cinematic.type));
                    text.Append("\n<color=#E0A54E>IMPLEMENTATION</color>\n");
                    bool seen = false;
                    CampaignStateService campaign =
                        FindAnyObjectByType<CampaignStateService>();
                    if (campaign != null) seen = campaign.HasSeenCinematic(cinematic.id);
                    text.Append(seen
                        ? "Marked seen in this save. No cinematic renderer or authored " +
                          "sequence is present in the current build."
                        : "Not built. The current build has no cinematic renderer, " +
                          "shot authoring or sequencing for this entry.");
                    return text.ToString();
                }
                default:
                {
                    CampaignEnding ending = endings[index];
                    text.Append(Title(ending.title));
                    text.Append(Line("CINEMATIC", ending.cinematic));
                    text.Append(Line("ONE LINE", ending.oneLine));
                    text.Append(Line("ISLAND", ending.island));
                    text.Append("\n<color=#E0A54E>GATES (Story Bible v1.5 \u00a7K)</color>\n");
                    if (ending.gates != null)
                        for (int i = 0; i < ending.gates.Length; i++)
                            text.Append("  \u00b7 " + ending.gates[i] + "\n");
                    text.Append("\n<color=#E0A54E>IMPLEMENTATION</color>\n");
                    text.Append("Gate arithmetic is implemented and unit-tested " +
                        "(EndingResolver). The ending cinematic and epilogue are not " +
                        "built.");
                    return text.ToString();
                }
            }
        }

        private string MissionDetail(CampaignMission mission)
        {
            var text = new StringBuilder();
            text.Append(Title(mission.id + "  \u00b7  " + mission.title));
            text.Append(Line("ACT", mission.act));
            text.Append(Line("LOCATION", mission.location));
            text.Append(Line("DURATION", mission.minutes));
            text.Append(Line("COMPONENTS", string.IsNullOrEmpty(mission.components)
                ? "\u2014" : mission.components));
            text.Append(Line("CHARACTERS", mission.characters));
            text.Append(Line("FACTIONS", mission.factions));
            text.Append(Line("SOURCE", mission.canonSource));

            if (!string.IsNullOrEmpty(mission.purpose))
                text.Append("\n<color=#E0A54E>STORY PURPOSE</color>\n" +
                    mission.purpose + "\n");
            if (!string.IsNullOrEmpty(mission.summary))
                text.Append("\n<color=#E0A54E>NARRATIVE SUMMARY</color>\n" +
                    mission.summary + "\n");

            text.Append("\n<color=#E0A54E>OBJECTIVES</color>\n");
            var definition = missionService != null
                ? missionService.FindDefinition(mission.id)
                : null;
            if (mission.objectives != null && mission.objectives.Length > 0)
            {
                for (int i = 0; i < mission.objectives.Length; i++)
                {
                    CampaignObjective objective = mission.objectives[i];
                    string kind = objective.kind == "optional" ? "OPTIONAL"
                        : objective.kind == "sub" ? "SUB" : "PRIMARY";
                    string objectiveId = definition != null &&
                        definition.objectives != null &&
                        i < definition.objectives.Count &&
                        definition.objectives[i] != null
                        ? definition.objectives[i].id
                        : Slug(objective.text);
                    bool complete = missionService != null &&
                        missionService.IsObjectiveComplete(mission.id, objectiveId);
                    string mark = complete ? "<color=#84DB9E>[x]</color>"
                        : mission.playable ? "[ ]" : "[ ]";
                    text.Append("  " + mark + "  <color=#8A9A9B>" + kind +
                        "</color>  " + objective.text + "\n");
                }
            }

            text.Append("\n<color=#E0A54E>IMPLEMENTATION</color>\n");
            text.Append(mission.playable
                ? "MissionDefinition is playable in the current build. The archive " +
                  "reports completion from MissionService."
                : "Canonical data only. No playable mission definition, objectives, " +
                  "encounters, voice or cinematic integration exists for this record " +
                  "in the current build.");
            return text.ToString();
        }

        private static string Slug(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            var builder = new StringBuilder(value.Length);
            bool lastUnderscore = false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = char.ToLowerInvariant(value[i]);
                if (char.IsLetterOrDigit(c))
                {
                    builder.Append(c);
                    lastUnderscore = false;
                }
                else if (!lastUnderscore)
                {
                    builder.Append('_');
                    lastUnderscore = true;
                }
            }
            return builder.ToString().Trim('_');
        }

        private static string Title(string value)
        {
            return "<size=26><color=#5CD1E8>" + value + "</color></size>\n";
        }

        private static string Line(string label, string value)
        {
            return "<color=#8A9A9B>" + label + "</color>   " +
                (string.IsNullOrEmpty(value) ? "\u2014" : value) + "\n";
        }
    }
}

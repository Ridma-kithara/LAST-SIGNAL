using LastSignal.Core;
using System.Collections;
using System.Collections.Generic;
using LastSignal.Data;
using LastSignal.Menu;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// Wires the narrative systems into the running island:
    /// mission start/completion title cards, the mission's authored dialogue
    /// graph, and a one-line contextual hint for the new panels. It does not
    /// invent mission content; it only presents what the data already contains.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NarrativeRuntime : MonoBehaviour
    {
        public static NarrativeRuntime Instance { get; private set; }

        /// <summary>True while a mission title card is scheduled on screen.</summary>
        public bool BannerVisible => bannerTimer > 0f;
        public float BannerAlpha => bannerGroup != null ? bannerGroup.alpha : 0f;
        public string BannerTitle => bannerTitle != null ? bannerTitle.text : "";
        public string BannerBody => bannerBody != null ? bannerBody.text : "";

        private Canvas canvas;
        private CanvasGroup bannerGroup;
        private Text bannerKicker;
        private Text bannerTitle;
        private Text bannerBody;
        private CanvasGroup hintGroup;
        private Text hintText;
        private float bannerTimer;
        private float bannerHold;
        private MissionService missions;
        private CampaignStateService campaign;
        private readonly HashSet<string> startedThisSession = new HashSet<string>();
        private Coroutine dialogueRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_NarrativeRuntime");
            DontDestroyOnLoad(host);
            host.AddComponent<NarrativeRuntime>();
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
            if (missions != null)
            {
                missions.MissionStarted -= OnMissionStarted;
                missions.MissionCompleted -= OnMissionCompleted;
            }
        }

        private void BuildUi()
        {
            NarrativeUIKit.EnsureEventSystem();
            canvas = NarrativeUIKit.CreateCanvas(transform, "UI_Narrative", 70);

            RectTransform card = NarrativeUIKit.CreatePanel(canvas.transform,
                "UI_MissionCard", new Color(0.02f, 0.05f, 0.06f, 0.90f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -34f), new Vector2(760f, 152f));
            card.pivot = new Vector2(0.5f, 1f);
            Image cardImage = card.GetComponent<Image>();
            cardImage.raycastTarget = false;

            bannerGroup = card.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            bannerGroup.interactable = false;

            Image edge = NarrativeUIKit.CreateImage(card, "Edge", NarrativeUIKit.Accent,
                new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero,
                new Vector2(3f, 0f));
            edge.rectTransform.pivot = new Vector2(0f, 0.5f);

            bannerKicker = NarrativeUIKit.CreateText(card, "Kicker", "MISSION", 13,
                TextAnchor.UpperLeft, NarrativeUIKit.Accent);
            Anchor(bannerKicker.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(26f, -18f), new Vector2(-22f, -38f));

            bannerTitle = NarrativeUIKit.CreateText(card, "Title", "", 30,
                TextAnchor.UpperLeft, NarrativeUIKit.Paper);
            Anchor(bannerTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(26f, -40f), new Vector2(-22f, -78f));

            bannerBody = NarrativeUIKit.CreateText(card, "Body", "", 14,
                TextAnchor.UpperLeft, NarrativeUIKit.Muted);
            Anchor(bannerBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(26f, 14f), new Vector2(-22f, -86f));
            bannerBody.verticalOverflow = VerticalWrapMode.Truncate;

            RectTransform hintPanel = NarrativeUIKit.CreatePanel(canvas.transform,
                "UI_ControlHint", new Color(0.02f, 0.05f, 0.06f, 0.55f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 22f), new Vector2(820f, 30f));
            hintPanel.pivot = new Vector2(0.5f, 0f);
            hintGroup = hintPanel.gameObject.AddComponent<CanvasGroup>();
            hintGroup.alpha = 0f;
            hintPanel.GetComponent<Image>().raycastTarget = false;
            hintText = NarrativeUIKit.CreateText(hintPanel, "Hint",
                "M  MAP    I  PACK    J  JOURNAL    L  MISSIONS    R  RADIO    V  FRAME    B  ARCHIVE",
                13, TextAnchor.MiddleCenter, NarrativeUIKit.Muted);
            NarrativeUIKit.Stretch(hintText.rectTransform, 8f);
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
            if (CinematicGate.Active)
            {
                if (bannerGroup != null) bannerGroup.alpha = 0f;
                if (hintGroup != null) hintGroup.alpha = 0f;
                return;
            }
            string scene = UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().name;
            bool inIsland = scene == "Island_Phase6" || scene == "Island_Phase5";

            if (!inIsland)
            {
                if (bannerGroup != null) bannerGroup.alpha = 0f;
                if (hintGroup != null) hintGroup.alpha = 0f;
                return;
            }

            if (missions == null) BindMissionService();
            if (campaign == null)
                campaign = FindAnyObjectByType<CampaignStateService>();

            if (bannerTimer > 0f)
            {
                bannerTimer -= Time.unscaledDeltaTime;
                float alpha = bannerTimer > bannerHold - 0.4f
                    ? Mathf.InverseLerp(bannerHold, bannerHold - 0.4f, bannerTimer)
                    : bannerTimer < 0.5f ? bannerTimer / 0.5f : 1f;
                bannerGroup.alpha = Mathf.Clamp01(alpha);
            }
            else
            {
                bannerGroup.alpha = Mathf.MoveTowards(bannerGroup.alpha, 0f,
                    Time.unscaledDeltaTime * 4f);
            }

            bool otherUi = (Phase6UI.Instance != null && Phase6UI.Instance.IsOpen) ||
                           (RadioSystem.Instance != null && RadioSystem.Instance.IsOpen) ||
                           (FrameConsole.Instance != null && FrameConsole.Instance.IsOpen) ||
                           (CampaignArchive.Instance != null &&
                            CampaignArchive.Instance.IsOpen) ||
                           (DialogueRunner.Instance != null &&
                            DialogueRunner.Instance.IsActive);
            float hintTarget = otherUi ? 0f : 0.85f;
            hintGroup.alpha = Mathf.MoveTowards(hintGroup.alpha, hintTarget,
                Time.unscaledDeltaTime * 3f);
        }

        private void BindMissionService()
        {
            missions = FindAnyObjectByType<MissionService>();
            if (missions == null) return;
            missions.MissionStarted += OnMissionStarted;
            missions.MissionCompleted += OnMissionCompleted;
            if (missions.Active != null && !startedThisSession.Contains(
                missions.Active.id))
                OnMissionStarted(missions.Active);
        }

        private void OnMissionStarted(MissionDefinition mission)
        {
            if (mission == null) return;
            if (!startedThisSession.Add(mission.id)) return;
            ShowBanner("MISSION " + mission.id + "  \u00b7  ACT " + mission.act,
                mission.title, mission.summary, 6.5f);
            AudioCue.Ui("Mission");

            if (mission.dialogue != null && dialogueRoutine == null)
                dialogueRoutine = StartCoroutine(PlayMissionDialogue(mission));
        }

        private IEnumerator PlayMissionDialogue(MissionDefinition mission)
        {
            yield return new WaitForSecondsRealtime(1.6f);
            if (DialogueRunner.Instance != null && !DialogueRunner.Instance.IsActive)
                DialogueRunner.Instance.Play(mission.dialogue);
            dialogueRoutine = null;
        }

        private void OnMissionCompleted(MissionDefinition mission)
        {
            if (mission == null) return;
            ShowBanner("MISSION COMPLETE  \u00b7  " + mission.id,
                mission.title, "Record updated. Check the journal for what changed.",
                5.5f);
            AudioCue.Ui("Objective");
        }

        private void ShowBanner(string kicker, string title, string body, float hold)
        {
            if (bannerKicker == null) return;
            bannerKicker.text = kicker ?? "";
            bannerTitle.text = title ?? "";
            bannerBody.text = body ?? "";
            bannerHold = Mathf.Max(0.5f, hold);
            bannerTimer = bannerHold;
            bannerGroup.alpha = 1f;
        }

        /// <summary>Test hook for the mission title card.</summary>
        public void ShowBannerForTest(string kicker, string title, string body)
        {
            ShowBanner(kicker, title, body, 2f);
        }
    }
}

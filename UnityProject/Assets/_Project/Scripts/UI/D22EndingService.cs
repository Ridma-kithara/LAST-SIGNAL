using System;
using System.Collections;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using LastSignal.Core;

namespace LastSignal.UI
{
    /// <summary>
    /// D22 ending presentation. It resolves the ending from real campaign state
    /// through the canonical <see cref="EndingResolver"/>, plays the matching
    /// five-beat C11–C14 ending on the shared cinematic runtime, then shows an
    /// end-of-game screen. It never adds a fifth ending and never replaces the
    /// resolver's precedence.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D22EndingService : MonoBehaviour
    {
        public static D22EndingService Instance { get; private set; }

        public EndingId CurrentEnding { get; private set; } = EndingId.Retry;
        public string CurrentClipId { get; private set; } = "";
        public bool IsPlayingEnding { get; private set; }
        public bool EndScreenVisible { get; private set; }
        public bool CreditsRolling => creditsRoutine != null;
        public int PlayedCount { get; private set; }

        private D21CinematicPlayer player;
        private Canvas canvas;
        private Coroutine creditsRoutine;
        private bool autoResolveChecked;
        private int previewIndex = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_D22_Endings");
            DontDestroyOnLoad(host);
            host.AddComponent<D22EndingService>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (IsPlayingEnding || EndScreenVisible) return;
            if (CinematicGate.Active) return;
            var scene = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(scene.name) || !scene.name.StartsWith("Island_")) return;

            // The canonical trigger: once the burst has actually completed, the
            // canonical resolver owns the outcome. Nothing here invents a state.
            if (!autoResolveChecked)
            {
                var campaign = FindAnyObjectByType<CampaignStateService>();
                if (campaign != null && campaign.GetWorldState("burst.completed") == "true")
                {
                    autoResolveChecked = true;
                    ResolveAndPlay(campaign);
                    return;
                }
            }

            // Development builds only: F9 walks the four canon endings so a
            // reviewer can inspect each one before the M7–M30 campaign exists.
            if (!Debug.isDebugBuild || Application.isEditor) return;
            if (!Input.GetKeyDown(KeyCode.F9)) return;
            previewIndex = (previewIndex + 1) % 4;
            Play((EndingId)(previewIndex + 1));
        }

        /// <summary>
        /// Resolves and plays only when the campaign actually completed the
        /// burst. A retry never presents an ending.
        /// </summary>
        public bool ResolveAndPlay(CampaignStateService campaign)
        {
            if (campaign == null) campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign == null) return false;
            if (campaign.GetWorldState("burst.completed") != "true") return false;

            string frameKey = campaign.GetWorldState("frame.kind");
            FrameKind frame = FrameKind.Plain;
            if (frameKey == "disclosure") frame = FrameKind.Disclosure;
            else if (frameKey == "handover") frame = FrameKind.Handover;

            string modeKey = campaign.GetWorldState("core.mode");
            CoreMode mode = modeKey == "open" ? CoreMode.OpenMode : CoreMode.Terms;

            bool oversight = campaign.GetWorldState("psn.oversight") == "true" ||
                             campaign.HasWorldFlag("psn_oversight");
            bool evidence = campaign.GetWorldState("evidence.level") == "full" ||
                            campaign.GetWorldState("evidence.full") == "true" ||
                            campaign.HasWorldFlag("evidence_full");
            int disabledMasts = 0;
            int.TryParse(campaign.GetWorldState("masts.disabled"), out disabledMasts);
            bool counterweight = campaign.GetWorldState("counterweight.armed") == "true" ||
                                 campaign.HasWorldFlag("counterweight_armed");

            EndingId ending = EndingResolver.Resolve(mode, frame, oversight, evidence,
                disabledMasts, counterweight, true);
            if (ending == EndingId.Retry) return false;
            return Play(ending);
        }

        /// <summary>Plays the canonical ending presentation for an ending.</summary>
        public bool Play(EndingId ending)
        {
            if (IsPlayingEnding || EndScreenVisible) return false;
            D21CinematicClip clip = D22EndingLibrary.For(ending);
            if (clip == null) return false;

            var campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign != null)
                campaign.UnlockEnding(EndingKey(ending), clip.id);

            CurrentEnding = ending;
            CurrentClipId = clip.id;
            IsPlayingEnding = true;
            string bed = ending == EndingId.Retry
                ? "Audio/Cinematic/CINE_Ending_Tense"
                : "Audio/Cinematic/CINE_Ending_Calm";
            AudioCue.OneShot(bed, 0.45f);
            PlayedCount++;

            player = D21CinematicPlayer.Play(clip);
            if (player == null)
            {
                IsPlayingEnding = false;
                return false;
            }
            player.HoldOnFinish = true;
            player.Finished = OnCinematicFinished;
            return true;
        }

        /// <summary>Verification hook: expose the live player for seeking.</summary>
        public D21CinematicPlayer Player => player;

        private void OnCinematicFinished()
        {
            IsPlayingEnding = false;
            ShowEndScreen();
        }

        private void ShowEndScreen()
        {
            if (EndScreenVisible) return;
            EndScreenVisible = true;
            CinematicGate.Active = true;
            GameSession.CinematicBlockingSave = true;
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);

            var host = new GameObject("D22_END_SCREEN", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            host.transform.SetParent(transform, false);
            canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 400;
            var scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var background = CreateImage(host.transform, "D22_EndBlack", Color.black);
            Stretch(background.rectTransform);

            CreateText(host.transform, "D22_EndStudio", font, 20,
                TextAnchor.MiddleCenter, new Color(0.55f, 0.62f, 0.64f),
                new Vector2(0f, 330f), new Vector2(1200f, 30f))
                .text = "RK VANTAGE GAMES  \u00b7  NEXUS FORGE";

            CreateText(host.transform, "D22_EndTitle", font, 72,
                TextAnchor.MiddleCenter, new Color(0.90f, 0.96f, 0.98f),
                new Vector2(0f, 120f), new Vector2(1400f, 100f))
                .text = EndingResolver.Name(CurrentEnding);

            CreateText(host.transform, "D22_EndCode", font, 22,
                TextAnchor.MiddleCenter, new Color(0.58f, 0.66f, 0.68f),
                new Vector2(0f, 50f), new Vector2(1200f, 30f))
                .text = "ENDING  \u00b7  " + CurrentClipId;

            CreateText(host.transform, "D22_EndLine", font, 26,
                TextAnchor.MiddleCenter, new Color(0.80f, 0.84f, 0.84f),
                new Vector2(0f, -40f), new Vector2(1200f, 70f))
                .text = "The frame is resolved. The island keeps its record.";

            // §K.11.6 rule 5: credits follow every ending. The roll starts on
            // its own and ends with the return control, so no ending can finish
            // without the credit sequence.
            var button = CreateButton(host.transform, font, "RETURN TO MAIN MENU",
                new Vector2(0f, -300f));
            button.onClick.AddListener(ReturnToMenu);
            button.gameObject.SetActive(false);

            var credits = CreateText(host.transform, "D22_EndCredits", font, 22,
                TextAnchor.UpperCenter, new Color(0.72f, 0.78f, 0.79f),
                new Vector2(0f, -560f), new Vector2(1100f, 900f));
            credits.text =
                "LAST SIGNAL\n\n" +
                "A survival mystery on Vessa Island.\n\n" +
                "DESIGN, ENGINEERING AND ENVIRONMENT ART\n" +
                "RK VANTAGE GAMES\n\n" +
                "PRODUCED WITH NEXUS FORGE\n\n" +
                "Built on Unity 6 and Blender.\n" +
                "All island assets, the title logo and the application icon\n" +
                "are original work created for this project.\n\n" +
                "Official studio and technology marks remain the property\n" +
                "of their respective owners and are supplied by them.";

            AudioCue.OneShot("Audio/Cinematic/CINE_Credits", 0.5f);
            creditsRoutine = StartCoroutine(RollCredits(credits, button));
        }

        private IEnumerator RollCredits(Text credits, Button button)
        {
            yield return new WaitForSecondsRealtime(2.5f);
            RectTransform rect = credits.rectTransform;
            Vector2 start = rect.anchoredPosition;
            Vector2 end = new Vector2(start.x, 1500f);
            const float duration = 22f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                rect.anchoredPosition = Vector2.Lerp(start, end,
                    Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            credits.gameObject.SetActive(false);
            if (button != null) button.gameObject.SetActive(true);
            creditsRoutine = null;
        }

        /// <summary>Verification hook: skip the credit roll to the return control.</summary>
        public void SkipCreditsForTest()
        {
            if (creditsRoutine != null)
            {
                StopCoroutine(creditsRoutine);
                creditsRoutine = null;
            }
        }

        public void ReturnToMenu()
        {
            StopCredits();
            EndScreenVisible = false;
            CinematicGate.Active = false;
            GameSession.CinematicBlockingSave = false;
            Time.timeScale = 1f;
            if (canvas != null) Destroy(canvas.gameObject);
            canvas = null;
            SceneManager.LoadScene("MainMenu");
        }

        /// <summary>Verification hook: dismiss without leaving the island.</summary>
        public void DismissForTest()
        {
            StopCredits();
            EndScreenVisible = false;
            CinematicGate.Active = false;
            GameSession.CinematicBlockingSave = false;
            if (canvas != null) Destroy(canvas.gameObject);
            canvas = null;
        }

        public static string EndingKey(EndingId ending)
        {
            switch (ending)
            {
                case EndingId.ClearSky: return "clear_sky";
                case EndingId.BlackBox: return "black_box";
                case EndingId.OpenChannel: return "open_channel";
                case EndingId.StandingWatch: return "standing_watch";
                default: return "retry";
            }
        }

        // ------------------------------------------------------------ UI helper
        private static Image CreateImage(Transform parent, string name, Color colour)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = colour;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateText(Transform parent, string name, Font font, int size,
            TextAnchor anchor, Color colour, Vector2 position, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = colour;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            var rect = text.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = sizeDelta;
            return text;
        }

        private static Button CreateButton(Transform parent, Font font, string label,
            Vector2 position)
        {
            var go = new GameObject("D22_EndButton", typeof(RectTransform),
                typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(360f, 56f);
            go.GetComponent<Image>().color = new Color(0.11f, 0.16f, 0.17f, 1f);

            var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(go.transform, false);
            var text = textObject.GetComponent<Text>();
            text.font = font;
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.86f, 0.92f, 0.93f);
            var textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            text.text = label;
            return go.GetComponent<Button>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void StopCredits()
        {
            if (creditsRoutine != null) StopCoroutine(creditsRoutine);
            creditsRoutine = null;
        }
    }
}

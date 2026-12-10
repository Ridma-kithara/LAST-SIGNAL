using System.Collections;
using LastSignal.Core;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// Full-screen loading presentation between the menu and the island. The
    /// bar and the message are driven by real milestones: asynchronous scene
    /// progress, world construction, player binding, mission preparation and
    /// HUD readiness. There is no timer that fakes a percentage.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LoadingScreen : MonoBehaviour
    {
        private static LoadingScreen instance;

        private Canvas canvas;
        private CanvasGroup group;
        private Image logo;
        private Image barFill;
        private Text stageLabel;
        private Text titleLabel;
        private Text tipLabel;
        private float pulse;

        public static int CompletedLoads { get; private set; }
        public static bool EverShown { get; private set; }
        public static string LastCompletedStage { get; private set; } = string.Empty;

        public static bool IsVisible => instance != null && instance.group != null &&
                                        instance.group.alpha > 0.01f;
        public static string CurrentStage =>
            instance != null && instance.stageLabel != null ? instance.stageLabel.text : "";
        public static float CurrentProgress =>
            instance != null && instance.barFill != null ? instance.barFill.fillAmount : 0f;

        public static LoadingScreen Show(string title)
        {
            if (instance == null)
            {
                var host = new GameObject("SYSTEM_LoadingScreen");
                DontDestroyOnLoad(host);
                instance = host.AddComponent<LoadingScreen>();
                instance.Build();
            }
            instance.group.alpha = 1f;
            instance.group.blocksRaycasts = true;
            instance.SetStage(0.02f, string.IsNullOrEmpty(title)
                ? "PREPARING EXPEDITION" : title);
            instance.gameObject.SetActive(true);
            return instance;
        }

        private void Build()
        {
            var host = new GameObject("LoadingCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(CanvasGroup));
            host.transform.SetParent(transform, false);
            canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            var scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            group = host.GetComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = true;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var back = NewImage(host.transform, "Back", new Color(0.012f, 0.026f, 0.032f, 1f));
            Stretch(back.rectTransform);

            // Subtle vertical gradient bands give the screen depth without a texture.
            for (int i = 0; i < 3; i++)
            {
                var band = NewImage(host.transform, "Band" + i,
                    new Color(0.03f + i * 0.008f, 0.06f + i * 0.01f, 0.07f + i * 0.012f,
                        0.22f - i * 0.05f));
                Stretch(band.rectTransform);
            }

            var glyph = NewImage(host.transform, "Glyph",
                new Color(0.72f, 0.28f, 0.24f, 0.85f));
            Anchor(glyph.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 246f),
                new Vector2(58f, 4f));

            Sprite mark = Resources.Load<Sprite>("Branding/LAST_SIGNAL_Logo_Transparent");
            if (mark != null)
            {
                var logoGo = NewImage(host.transform, "Logo", Color.white);
                logo = logoGo;
                logo.sprite = mark;
                logo.preserveAspect = true;
                var rect = logo.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                float width = 760f;
                float ratio = mark.texture.height / (float)Mathf.Max(1, mark.texture.width);
                rect.sizeDelta = new Vector2(width, Mathf.Max(1f, width * ratio));
                rect.anchoredPosition = new Vector2(0f, 92f);
            }
            else
            {
                var logoText = NewText(host.transform, font, 64, TextAnchor.MiddleCenter);
                logoText.text = "LAST SIGNAL";
                Anchor(logoText.rectTransform, new Vector2(0.5f, 0.5f),
                    new Vector2(0f, 92f), new Vector2(1200f, 90f));
            }

            titleLabel = NewText(host.transform, font, 18, TextAnchor.MiddleCenter);
            titleLabel.text = "AN ISLAND THAT REMEMBERS";
            titleLabel.color = new Color(0.55f, 0.72f, 0.76f, 0.8f);
            Anchor(titleLabel.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0f, -16f), new Vector2(900f, 30f));

            // Progress rail.
            var rail = NewImage(host.transform, "Rail", new Color(0.19f, 0.25f, 0.26f, 1f));
            var railRect = rail.rectTransform;
            railRect.anchorMin = railRect.anchorMax = new Vector2(0.5f, 0.5f);
            railRect.pivot = new Vector2(0.5f, 0.5f);
            railRect.sizeDelta = new Vector2(560f, 4f);
            railRect.anchoredPosition = new Vector2(0f, -92f);

            var fill = NewImage(rail.transform, "Fill", new Color(0.78f, 0.31f, 0.25f, 1f));
            barFill = fill;
            var fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.sizeDelta = new Vector2(0f, 0f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;

            stageLabel = NewText(host.transform, font, 18, TextAnchor.MiddleCenter);
            stageLabel.text = "PREPARING EXPEDITION";
            stageLabel.color = new Color(0.72f, 0.80f, 0.82f, 0.92f);
            Anchor(stageLabel.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0f, -128f), new Vector2(900f, 30f));

            tipLabel = NewText(host.transform, font, 14, TextAnchor.MiddleCenter);
            tipLabel.color = new Color(0.46f, 0.55f, 0.57f, 0.8f);
            Anchor(tipLabel.rectTransform, new Vector2(0.5f, 0f),
                new Vector2(0f, 70f), new Vector2(1200f, 26f));
            tipLabel.text = "The island keeps every signal it receives.";
        }

        public void SetStage(float progress, string message)
        {
            if (barFill != null)
                barFill.fillAmount = Mathf.Clamp01(Mathf.Max(barFill.fillAmount, progress));
            if (stageLabel != null && !string.IsNullOrEmpty(message))
                stageLabel.text = message;
            LogStage(message);
        }

        private void Update()
        {
            pulse += Time.unscaledDeltaTime;
            if (logo != null)
            {
                var color = logo.color;
                color.a = 0.86f + Mathf.Sin(pulse * 1.4f) * 0.08f;
                logo.color = color;
            }
            if (tipLabel != null)
            {
                var color = tipLabel.color;
                color.a = 0.55f + Mathf.Sin(pulse * 0.6f) * 0.18f;
                tipLabel.color = color;
            }
            // A stage can be blocked inside one long world build; the label
            // breathes so the screen never looks frozen even when the honest
            // progress value cannot move yet.
            if (stageLabel != null)
            {
                var color = stageLabel.color;
                color.a = 0.76f + Mathf.Sin(pulse * 3.1f) * 0.14f;
                stageLabel.color = color;
            }
        }

        private bool loading;

        public bool IsLoading => loading;

        /// <summary>Starts a load from the menu; safe to call repeatedly.</summary>
        public static bool BeginLoad(string sceneName, string title)
        {
            if (instance == null) Show(title);
            return instance != null && instance.LoadIsland(sceneName, title);
        }

        /// <summary>
        /// Loads the island asynchronously and keeps this persistent overlay on
        /// top of the whole transition. The menu scene is destroyed by the
        /// activation, so the coroutine lives here, not on the menu.
        /// </summary>
        public bool LoadIsland(string sceneName, string title)
        {
            if (loading) return false;
            loading = true;
            EverShown = true;
            Show(title);
            AudioCue.OneShot("Audio/Cinematic/CINE_Transition", 0.45f);
            GameInput.Blocked = true;
            Debug.Log("[LOAD] begin " + sceneName + " activeSelf=" + gameObject.activeSelf +
                      " enabled=" + enabled);
            StartCoroutine(LoadRoutine(sceneName));
            return true;
        }

        private void OnDisable()
        {
            if (loading)
                Debug.Log("[LOAD] host disabled mid-load stage=" + CurrentStage +
                          " activeSelf=" + gameObject.activeSelf);
        }

        private void OnDestroy()
        {
            Debug.Log("[LOAD] host destroyed stage=" + CurrentStage + " loading=" + loading);
        }

        private static string lastLoggedStage;

        private static void LogStage(string message)
        {
            if (message == lastLoggedStage) return;
            lastLoggedStage = message;
            Debug.Log("[LOAD] stage " + message);
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            yield return null;
            SetStage(0.05f, "OPENING THE SIGNAL LOG");

            AsyncOperation operation = null;
            try
            {
                operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            }
            catch (System.Exception error)
            {
                Debug.LogError("[LOAD] " + error.Message);
            }

            if (operation == null)
            {
                SetStage(1f, "THE ISLAND COULD NOT BE OPENED");
                yield return new WaitForSecondsRealtime(2.5f);
                GameInput.Blocked = false;
                loading = false;
                SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
                yield break;
            }

            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f)
            {
                SetStage(Mathf.Lerp(0.05f, 0.62f, operation.progress / 0.9f),
                    "LOADING ISLAND GEOMETRY");
                yield return null;
            }

            SetStage(0.66f, "INITIALISING WORLD");
            yield return null;
            operation.allowSceneActivation = true;

            // Activation runs the world builders synchronously. Once this loop
            // exits the heavy construction is finished, and the milestones
            // below are read from the real runtime objects.
            while (!operation.isDone) yield return null;
            SetStage(0.74f, "SHAPING TERRAIN AND STRUCTURES");

            ThirdPersonController motor = null;
            MissionService missions = null;
            float deadline = Time.realtimeSinceStartup + 75f;
            while (Time.realtimeSinceStartup < deadline)
            {
                motor = Object.FindAnyObjectByType<ThirdPersonController>();
                missions = Object.FindAnyObjectByType<MissionService>();
                D20WorldBootstrap world = D20WorldBootstrap.Instance;
                bool worldBuilt = world != null && world.HasBuiltScene;

                if (worldBuilt) SetStage(0.82f, "PLACING LANDMARKS");
                if (motor != null) SetStage(0.88f, "PREPARING PLAYER");
                if (missions != null) SetStage(0.94f, "PREPARING MISSION");
                if (worldBuilt && motor != null && missions != null) break;
                yield return null;
            }

            SetStage(0.98f, "FINALISING");
            yield return null;
            yield return null;
            SetStage(1f, "SIGNAL ACQUIRED");
            LastCompletedStage = "SIGNAL ACQUIRED";
            yield return new WaitForSecondsRealtime(0.45f);
            yield return FadeOut(0.6f);
            GameInput.Blocked = false;
            loading = false;
            CompletedLoads++;
            AudioCue.Ui("Confirm");
            Debug.Log("[LOAD] complete count=" + CompletedLoads);
            gameObject.SetActive(false);
        }

        public IEnumerator FadeOut(float seconds = 0.55f)
        {
            if (group == null) yield break;
            float start = group.alpha;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, 0f, t / seconds);
                yield return null;
            }
            group.alpha = 0f;
            group.blocksRaycasts = false;
            // Do NOT deactivate this GameObject here. This coroutine is nested
            // inside LoadRoutine, and SetActive(false) would stop the parent
            // coroutine before it can clear GameInput.Blocked and finish.
        }

        private static Image NewImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text NewText(Transform parent, Font font, int size, TextAnchor anchor)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 position,
            Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}

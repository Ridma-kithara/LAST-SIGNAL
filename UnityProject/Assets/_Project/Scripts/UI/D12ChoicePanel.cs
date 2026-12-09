using System;
using LastSignal.Core;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// D25 modal decision panel for the D12 commitment gate. Story Bible v1.5
    /// §H.5 names two binary decisions the player must take inside the quiet
    /// window: whether to send a team to the Listeners' Gallery (Counterweight)
    /// and whether to send a final PSN message. Both are choices, not toggles,
    /// so they get an explicit two-option panel rather than a single interact.
    ///
    /// The panel is a real, cancellable modal: it holds unscaled time at zero,
    /// releases the cursor, and closes on Escape. The same public
    /// <see cref="Choose"/> method backs both the buttons and the built-player
    /// verification, so the check exercises the shipped path.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D12ChoicePanel : MonoBehaviour
    {
        public static D12ChoicePanel Instance { get; private set; }

        public bool IsOpen { get; private set; }
        public string Heading { get; private set; } = "";
        public string Prompt { get; private set; } = "";
        public string OptionA { get; private set; } = "";
        public string OptionB { get; private set; } = "";
        /// <summary>0 = first option, 1 = second option, -1 = dismissed.</summary>
        public int LastChoice { get; private set; } = -1;

        private Canvas canvas;
        private CanvasGroup group;
        private Text headingText;
        private Text promptText;
        private Text optionAText;
        private Text optionBText;
        private Action onA;
        private Action onB;
        private float previousTimeScale = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_D12ChoicePanel");
            DontDestroyOnLoad(host);
            host.AddComponent<D12ChoicePanel>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Build();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Opens the panel. A null callback is a dismissal.</summary>
        public void Show(string heading, string prompt, string optionA, string optionB,
            Action onFirst, Action onSecond)
        {
            Heading = heading ?? "";
            Prompt = prompt ?? "";
            OptionA = optionA ?? "";
            OptionB = optionB ?? "";
            onA = onFirst;
            onB = onSecond;
            LastChoice = -1;
            if (headingText != null) headingText.text = Heading;
            if (promptText != null) promptText.text = Prompt;
            if (optionAText != null) optionAText.text = OptionA;
            if (optionBText != null) optionBText.text = OptionB;
            if (!IsOpen)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            IsOpen = true;
            group.alpha = 1f;
            group.blocksRaycasts = true;
            group.interactable = true;
        }

        /// <summary>Chooses an option. Called by the buttons and by verification.</summary>
        public void Choose(int index)
        {
            if (!IsOpen) return;
            if (index != 0 && index != 1) return;
            LastChoice = index;
            Action callback = index == 0 ? onA : onB;
            Close();
            AudioCue.Ui("Confirm");
            callback?.Invoke();
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            onA = null;
            onB = null;
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
        }

        private void Update()
        {
            if (IsOpen && (Input.GetKeyDown(KeyCode.Escape) ||
                           Input.GetKeyDown(KeyCode.Backspace)))
            {
                LastChoice = -1;
                Close();
            }
        }

        // ------------------------------------------------------------- build

        private void Build()
        {
            var canvasObject = new GameObject("D12_ChoiceCanvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 80;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            group = canvasObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            Image scrim = MakeImage(canvasObject.transform, "D12_ChoiceScrim",
                new Color(0.01f, 0.02f, 0.026f, 0.82f));
            Stretch(scrim.rectTransform);

            Image card = MakeImage(canvasObject.transform, "D12_ChoiceCard",
                new Color(0.035f, 0.06f, 0.068f, 0.98f));
            Place(card.rectTransform, Vector2.zero, new Vector2(860f, 430f));

            Image rule = MakeImage(card.transform, "D12_ChoiceRule",
                new Color(0.72f, 0.16f, 0.19f, 1f));
            Place(rule.rectTransform, new Vector2(0f, 176f), new Vector2(760f, 2f));

            headingText = MakeText(card.transform, "D12_ChoiceHeading", 34,
                TextAnchor.MiddleLeft, new Color(0.93f, 0.95f, 0.96f, 1f));
            Place(headingText.rectTransform, new Vector2(-380f, 122f), new Vector2(760f, 60f));
            headingText.alignment = TextAnchor.MiddleLeft;

            promptText = MakeText(card.transform, "D12_ChoicePrompt", 20,
                TextAnchor.UpperLeft, new Color(0.62f, 0.72f, 0.75f, 1f));
            Place(promptText.rectTransform, new Vector2(0f, 26f), new Vector2(760f, 150f));
            promptText.horizontalOverflow = HorizontalWrapMode.Wrap;

            optionAText = MakeButton(card.transform, "D12_ChoiceA", 0,
                new Vector2(0f, -118f));
            optionBText = MakeButton(card.transform, "D12_ChoiceB", 1,
                new Vector2(0f, -186f));
        }

        private Text MakeButton(Transform parent, string name, int index, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image),
                typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            Place(rect, position, new Vector2(760f, 54f));
            var image = go.GetComponent<Image>();
            image.color = new Color(0.10f, 0.16f, 0.17f, 1f);
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            int captured = index;
            button.onClick.AddListener(() => Choose(captured));
            var text = MakeText(go.transform, name + "_Label", 20,
                TextAnchor.MiddleLeft, new Color(0.86f, 0.90f, 0.91f, 1f));
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(22f, 0f);
            text.rectTransform.offsetMax = new Vector2(-22f, 0f);
            return text;
        }

        private static Image MakeImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = true;
            return image;
        }

        private static Text MakeText(Transform parent, string name, int size,
            TextAnchor anchor, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}

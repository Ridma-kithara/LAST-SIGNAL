using LastSignal.Core;
using System;
using System.Collections.Generic;
using LastSignal.Game;
using LastSignal.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// Boot scene controller for LAST SIGNAL. Builds the whole menu at runtime
    /// (matching the PromptHud approach so the scene file stays tiny and the
    /// layout is identical in editor, build and tests), and only offers actions
    /// that are genuinely available: Continue and Load are disabled with no
    /// readable save, and every settings control writes to a persisted value
    /// that the island actually consumes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuController : MonoBehaviour
    {
        private enum Modal
        {
            None,
            Load,
            Overwrite,
            Settings,
            Graphics,
            Accessibility,
            Controls,
            Credits
        }

        [SerializeField] private string islandScene = "Island_Phase6";
        [SerializeField] private string versionLabel = "MASTER PRODUCTION  ·  D25";

        private Canvas canvas;
        private CanvasGroup canvasGroup;
        private Font font;
        private Text statusLabel;
        private Text headerLabel;
        private readonly List<Button> menuButtons = new List<Button>();
        private readonly List<string> menuButtonLabels = new List<string>();

        private GameObject modalRoot;
        private RectTransform modalPanel;
        private Text modalTitle;
        private RectTransform modalBody;
        private Modal modal;
        private Text continueLabel;
        private IntroSequence intro;
        private MenuCinematic cinematic;
        private MenuTitleSequence titleSequence;

        public bool IsMenuOpen => modal == Modal.None;
        public MenuCinematic Cinematic => cinematic;
        public MenuTitleSequence TitleSequence => titleSequence;
        public int MenuButtonCount => menuButtons.Count;
        public string ActiveModal => modal.ToString();
        public string StatusText => statusLabel != null ? statusLabel.text : string.Empty;

        /// <summary>CanvasGroup that the startup ident sequence drives to fade
        /// the menu in from the logo sequence.</summary>
        public CanvasGroup CanvasGroup => canvasGroup;

        private StartupSequence startup;

        private void Awake()
        {
            SettingsService.Load();
            EnsureEventSystem();
            Build();
            RefreshAvailability();
            int recordedSlots = 0;
            for (int slot = 1; slot <= 3; slot++)
                if (SaveGameService.Exists(slot)) recordedSlots++;
            statusLabel.text = recordedSlots > 0
                ? "SIGNAL LOG FOUND  ·  " + recordedSlots + " SLOT(S) ON RECORD"
                : "NO SIGNAL LOG  ·  BEGIN A NEW EXPEDITION";

            // Startup ident sequence: RK VANTAGE GAMES -> NEXUS FORGE -> menu.
            // SkipIntros (and the reduced-motion preset) are honoured here.
            startup = gameObject.AddComponent<StartupSequence>();
            startup.menu = this;

            // D25: a distinct cinematic title stage between the idents and the
            // interactive menu. SkipIntros/reduced motion resolves it at once so
            // automated checks and returning players are never held up.
            titleSequence = gameObject.AddComponent<MenuTitleSequence>();
            titleSequence.Build(canvas.transform, font, SettingsService.SkipIntros);
            startup.OnCompleted += titleSequence.Play;
        }

        // ------------------------------------------------------------- public API

        public string IslandScene => islandScene;
        public Canvas Canvas => canvas;
        public IntroSequence ActiveIntro => intro;

        public Button GetMenuButton(string label)
        {
            int index = menuButtonLabels.FindIndex(l =>
                string.Equals(l, label, StringComparison.OrdinalIgnoreCase));
            return index >= 0 && index < menuButtons.Count ? menuButtons[index] : null;
        }

        public bool IsButtonEnabled(string label)
        {
            var button = GetMenuButton(label);
            return button != null && button.interactable;
        }

        public bool HasMenuButton(string label)
        {
            return menuButtonLabels.Exists(l =>
                string.Equals(l, label, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Starts a fresh expedition in the first free slot.</summary>
        public void StartNewGame()
        {
            int slot = FirstFreeSlot();
            if (slot < 0)
            {
                OpenSlots(Modal.Overwrite);
                return;
            }
            BeginNewGame(slot);
        }

        /// <summary>Starts a fresh expedition in a chosen slot (overwrite flow).</summary>
        public void StartNewGameInSlot(int slot)
        {
            if (slot < 1 || slot > SaveGameService.SlotCount) return;
            BeginNewGame(slot);
        }

        /// <summary>Continues the most recently written slot, if any.</summary>
        public void ContinueGame()
        {
            int slot = SaveGameService.NewestSlot();
            if (slot < 0)
            {
                statusLabel.text = SaveGameService.IsCorrupt(1) ||
                                   SaveGameService.IsCorrupt(2) ||
                                   SaveGameService.IsCorrupt(3)
                    ? "NO READABLE SIGNAL LOG  ·  USE LOAD GAME TO INSPECT"
                    : "NO SIGNAL LOG TO CONTINUE";
                return;
            }
            LoadSlot(slot);
        }

        /// <summary>Loads a specific slot, restoring the saved position.</summary>
        public bool LoadSlot(int slot)
        {
            if (!SaveGameService.TryRead(slot, out SaveData data))
            {
                statusLabel.text = SaveGameService.IsCorrupt(slot)
                    ? "SLOT " + slot + " IS UNREADABLE  ·  BACKUP ALSO FAILED"
                    : "SLOT " + slot + " IS EMPTY";
                return false;
            }
            GameSession.CurrentSlot = slot;
            GameSession.PendingOpeningCinematic = false;
            GameSession.RequestContinue(data.position, data.yaw, slot);
            GameSession.SessionSeconds = data.playSeconds;
            LoadIsland();
            return true;
        }

        public void OpenLoad() => OpenSlots(Modal.Load);

        public void OpenSettings() => BuildSettings();

        public void OpenCredits() => BuildCredits();

        private void Update()
        {
            // Escape closes any open menu modal, matching the in-game panel.
            if (modal != Modal.None && Input.GetKeyDown(KeyCode.Escape)) CloseModal();
        }

        public void CloseModal()
        {
            modal = Modal.None;
            if (modalRoot != null) modalRoot.SetActive(false);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ------------------------------------------------------------ game start

        private int FirstFreeSlot()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
                if (!SaveGameService.Exists(slot)) return slot;
            return -1;
        }

        private void BeginNewGame(int slot)
        {
            GameSession.CurrentSlot = slot;
            GameSession.SessionSeconds = 0f;
            SaveGameService.Delete(slot);
            GameSession.ClearRestore();
            GameSession.ClearContinueTransition();
            GameSession.PendingOpeningCinematic = false;
            CloseModal();

            if (SettingsService.SkipIntros)
            {
                GameSession.PendingOpeningCinematic = false;
                LoadIsland();
                return;
            }

            if (intro == null)
            {
                var introObject = new GameObject("IntroSequence");
                introObject.transform.SetParent(transform, false);
                intro = introObject.AddComponent<IntroSequence>();
            }

            // The card sequence is the story briefing; the island then plays
            // the in-engine opening cinematic before handing over control.
            intro.Play(() =>
            {
                GameSession.PendingOpeningCinematic = true;
                LoadIsland();
            });
        }

        private void LoadIsland()
        {
            if (string.IsNullOrEmpty(islandScene))
            {
                statusLabel.text = "ISLAND SCENE NOT CONFIGURED";
                return;
            }

            string title = GameSession.HasPendingRestore
                ? "RECOVERING SIGNAL LOG"
                : "PREPARING EXPEDITION";
            if (!LoadingScreen.BeginLoad(islandScene, title))
            {
                statusLabel.text = "A LOAD IS ALREADY IN PROGRESS";
                return;
            }
            if (canvasGroup != null)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }

        private void RefreshAvailability()
        {
            bool hasSave = SaveGameService.HasAny();
            if (continueLabel != null)
                continueLabel.text = hasSave
                    ? "CONTINUE  ·  SLOT " + SaveGameService.NewestSlot()
                    : "CONTINUE";
            SetButtonEnabled("CONTINUE", hasSave);
            SetButtonEnabled("LOAD GAME", hasSave);
        }

        private void SetButtonEnabled(string label, bool enabled)
        {
            int index = menuButtonLabels.FindIndex(l =>
                string.Equals(l, label, StringComparison.OrdinalIgnoreCase));
            if (index < 0 || index >= menuButtons.Count) return;
            var button = menuButtons[index];
            button.interactable = enabled;
            var text = button.GetComponentInChildren<Text>();
            if (text != null) text.color = enabled
                ? new Color(0.88f, 0.95f, 0.98f)
                : new Color(0.45f, 0.50f, 0.52f);
        }

        // ------------------------------------------------------------------ build

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem),
                typeof(StandaloneInputModule));
            go.transform.SetParent(transform, false);
        }

        private void Build()
        {
            versionLabel = "MASTER PRODUCTION  ·  D25";
            font = LoadFont();

            var canvasObject = new GameObject("MENU_Canvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGroup = canvas.gameObject.AddComponent<CanvasGroup>();

            var background = CreateImage(canvasObject.transform, "MENU_Background",
                Color.white);
            Stretch(background.rectTransform);
            var sprite = LoadSprite("Branding/LAST_SIGNAL_Menu_Background");
            if (sprite != null)
            {
                background.sprite = sprite;
                background.preserveAspect = false;
            }
            else
            {
                background.color = new Color(0.02f, 0.05f, 0.07f, 1f);
            }

            // Left-to-right gradient scrim keeps type legible over the artwork.
            var scrim = CreateImage(canvasObject.transform, "MENU_Scrim", Color.white);
            Stretch(scrim.rectTransform);
            var scrimSprite = LoadSprite("Branding/LAST_SIGNAL_Menu_Scrim");
            if (scrimSprite != null) scrim.sprite = scrimSprite;

            var logo = CreateImage(canvasObject.transform, "MENU_Logo", Color.white);
            var logoSprite = LoadSprite("Branding/LAST_SIGNAL_Logo");
            if (logoSprite != null)
            {
                logo.sprite = logoSprite;
                logo.preserveAspect = true;
            }
            var logoRect = logo.rectTransform;
            logoRect.anchorMin = new Vector2(0f, 1f);
            logoRect.anchorMax = new Vector2(0f, 1f);
            logoRect.pivot = new Vector2(0f, 1f);
            logoRect.sizeDelta = new Vector2(520f, 260f);
            logoRect.anchoredPosition = new Vector2(96f, -84f);

            // D24 animated cinematic menu beneath the interface.
            cinematic = gameObject.AddComponent<MenuCinematic>();
            cinematic.Configure(canvasObject.transform, background, logo);

            headerLabel = CreateText(canvasObject.transform, "MENU_Header", 16,
                TextAnchor.UpperLeft, new Color(0.52f, 0.72f, 0.78f, 0.85f));
            var headerRect = headerLabel.rectTransform;
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(0f, 1f);
            headerRect.pivot = new Vector2(0f, 1f);
            headerRect.sizeDelta = new Vector2(720f, 30f);
            headerRect.anchoredPosition = new Vector2(100f, -398f);
            headerLabel.text = "SURVIVAL  ·  MYSTERY  ·  ONE ISLAND";

            BuildMenuButtons(canvasObject.transform);

            statusLabel = CreateText(canvasObject.transform, "MENU_Status", 15,
                TextAnchor.LowerLeft, new Color(0.62f, 0.68f, 0.70f, 0.9f));
            var statusRect = statusLabel.rectTransform;
            statusRect.anchorMin = new Vector2(0f, 0f);
            statusRect.anchorMax = new Vector2(0f, 0f);
            statusRect.pivot = new Vector2(0f, 0f);
            statusRect.sizeDelta = new Vector2(760f, 30f);
            statusRect.anchoredPosition = new Vector2(100f, 88f);

            var footer = CreateText(canvasObject.transform, "MENU_Footer", 14,
                TextAnchor.LowerLeft, new Color(0.42f, 0.47f, 0.49f, 0.9f));
            var footerRect = footer.rectTransform;
            footerRect.anchorMin = new Vector2(0f, 0f);
            footerRect.anchorMax = new Vector2(0f, 0f);
            footerRect.pivot = new Vector2(0f, 0f);
            footerRect.sizeDelta = new Vector2(760f, 24f);
            footerRect.anchoredPosition = new Vector2(100f, 52f);
            footer.text = "LAST SIGNAL  ·  " + versionLabel;

            BuildModalHost(canvasObject.transform);
            Canvas.ForceUpdateCanvases();
        }

        private void BuildMenuButtons(Transform parent)
        {
            string[] labels = { "NEW GAME", "CONTINUE", "LOAD GAME", "SETTINGS",
                "CONTROLS", "CREDITS", "QUIT" };
            const float startY = -440f;
            const float step = 76f;

            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                var button = CreateButton(parent, "MENU_Button_" + label.Replace(" ", ""),
                    label, new Vector2(96f, startY - i * step), new Vector2(470f, 60f));
                button.onClick.AddListener(() => OnMenuButton(label));
                menuButtons.Add(button);
                menuButtonLabels.Add(label);
            }

            continueLabel = menuButtons[1].GetComponentInChildren<Text>();
        }

        private void OnMenuButton(string label)
        {
            switch (label)
            {
                case "NEW GAME": StartNewGame(); break;
                case "CONTINUE": ContinueGame(); break;
                case "LOAD GAME": OpenLoad(); break;
                case "SETTINGS": OpenSettings(); break;
                case "CONTROLS": BuildControls(); break;
                case "CREDITS": OpenCredits(); break;
                case "QUIT": QuitGame(); break;
            }
        }

        // ------------------------------------------------------------------ modal

        private void BuildModalHost(Transform parent)
        {
            modalRoot = new GameObject("MENU_Modal", typeof(RectTransform));
            modalRoot.transform.SetParent(parent, false);
            Stretch((RectTransform)modalRoot.transform);

            var dim = CreateImage(modalRoot.transform, "MENU_ModalDim",
                new Color(0f, 0f, 0f, 0.78f));
            dim.raycastTarget = true;
            Stretch(dim.rectTransform);

            var panel = CreateImage(modalRoot.transform, "MENU_ModalPanel",
                new Color(0.045f, 0.075f, 0.09f, 0.98f));
            modalPanel = panel.rectTransform;
            modalPanel.anchorMin = new Vector2(0.5f, 0.5f);
            modalPanel.anchorMax = new Vector2(0.5f, 0.5f);
            modalPanel.pivot = new Vector2(0.5f, 0.5f);
            modalPanel.sizeDelta = new Vector2(900f, 700f);
            modalPanel.anchoredPosition = Vector2.zero;

            var edge = CreateImage(modalPanel, "MENU_ModalEdge",
                new Color(0.36f, 0.82f, 0.95f, 0.4f));
            var edgeRect = edge.rectTransform;
            edgeRect.anchorMin = new Vector2(0f, 1f);
            edgeRect.anchorMax = new Vector2(1f, 1f);
            edgeRect.pivot = new Vector2(0.5f, 1f);
            edgeRect.sizeDelta = new Vector2(0f, 2f);
            edgeRect.anchoredPosition = Vector2.zero;

            modalTitle = CreateText(modalPanel, "MENU_ModalTitle", 30,
                TextAnchor.UpperLeft, new Color(0.88f, 0.96f, 0.99f));
            var titleRect = modalTitle.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0f, 1f);
            titleRect.sizeDelta = new Vector2(-240f, 54f);
            titleRect.anchoredPosition = new Vector2(56f, -36f);

            var close = CreateButton(modalPanel, "MENU_ModalClose", "CLOSE",
                new Vector2(-56f, -36f), new Vector2(150f, 46f), TextAnchor.MiddleCenter,
                new Vector2(1f, 1f));
            close.onClick.AddListener(CloseModal);

            modalBody = new GameObject("MENU_ModalBody", typeof(RectTransform))
                .GetComponent<RectTransform>();
            modalBody.SetParent(modalPanel, false);
            modalBody.anchorMin = new Vector2(0f, 0f);
            modalBody.anchorMax = new Vector2(1f, 1f);
            modalBody.offsetMin = new Vector2(56f, 48f);
            modalBody.offsetMax = new Vector2(-56f, -112f);

            modalRoot.SetActive(false);
        }

        private void BeginModal(Modal mode, string title)
        {
            modal = mode;
            modalRoot.SetActive(true);
            modalTitle.text = title;
            ClearChildren(modalBody);
            Canvas.ForceUpdateCanvases();
        }

        private void OpenSlots(Modal mode)
        {
            BeginModal(mode, mode == Modal.Overwrite
                ? "CHOOSE A SLOT TO REPLACE"
                : "LOAD SIGNAL LOG");

            const float rowHeight = 84f;
            const float gap = 10f;

            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
            {
                int captured = slot;
                bool exists = SaveGameService.Exists(slot);
                string caption = exists
                    ? "SLOT " + slot + "   " + SaveGameService.Describe(slot)
                    : "SLOT " + slot + "   EMPTY";

                var row = CreateButton(modalBody, "MENU_Slot_" + slot, caption,
                    new Vector2(0f, -(slot - 1) * (rowHeight + gap)),
                    new Vector2(0f, rowHeight), TextAnchor.MiddleLeft,
                    new Vector2(0f, 1f), new Vector2(1f, 1f));
                var rowRect = row.GetComponent<RectTransform>();
                rowRect.pivot = new Vector2(0.5f, 1f);
                rowRect.sizeDelta = new Vector2(0f, rowHeight);

                bool canUse = exists || mode == Modal.Overwrite;
                row.interactable = canUse;
                row.onClick.AddListener(() =>
                {
                    if (mode == Modal.Overwrite) StartNewGameInSlot(captured);
                    else LoadSlot(captured);
                });
            }

            var note = CreateText(modalBody, "MENU_SlotNote", 14,
                TextAnchor.LowerLeft, new Color(0.55f, 0.63f, 0.66f, 0.9f));
            var noteRect = note.rectTransform;
            noteRect.anchorMin = new Vector2(0f, 0f);
            noteRect.anchorMax = new Vector2(1f, 0f);
            noteRect.pivot = new Vector2(0f, 0f);
            noteRect.sizeDelta = new Vector2(0f, 44f);
            noteRect.anchoredPosition = new Vector2(0f, 0f);
            note.text = mode == Modal.Overwrite
                ? "The chosen slot is erased and a new expedition begins."
                : "Saves are written automatically while you explore the island.";
        }

        private void BuildSettings()
        {
            BeginModal(Modal.Settings, "SETTINGS");
            float y = 0f;

            y = AddSlider("QUALITY PRESET", SettingsService.QualityLevel, 0f, 3f,
                value => SettingsService.SetQuality(Mathf.RoundToInt(value)), y);
            y = AddResolutionRow(y);
            y = AddSlider("LOOK SENSITIVITY", SettingsService.LookSensitivity, 0.2f, 2.5f,
                SettingsService.SetLookSensitivity, y);

            y = AddToggle("FULLSCREEN", SettingsService.Fullscreen,
                SettingsService.SetFullscreen, y);
            y = AddToggle("INVERT LOOK Y", SettingsService.InvertY,
                SettingsService.SetInvertY, y);
            y = AddToggle("SKIP INTRO SEQUENCES", SettingsService.SkipIntros,
                SettingsService.SetSkipIntros, y);

            var audio = CreateButton(modalBody, "MENU_Audio",
                "AUDIO OPTIONS", new Vector2(0f, y - 4f),
                new Vector2(0f, 46f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f));
            var audioRect = audio.GetComponent<RectTransform>();
            audioRect.pivot = new Vector2(0.5f, 1f);
            audioRect.sizeDelta = new Vector2(0f, 46f);
            audio.onClick.AddListener(BuildAudio);
            y -= 58f;

            var graphics = CreateButton(modalBody, "MENU_Graphics",
                "GRAPHICS OPTIONS", new Vector2(0f, y - 4f),
                new Vector2(0f, 46f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f));
            var graphicsRect = graphics.GetComponent<RectTransform>();
            graphicsRect.pivot = new Vector2(0.5f, 1f);
            graphicsRect.sizeDelta = new Vector2(0f, 46f);
            graphics.onClick.AddListener(BuildGraphics);
            y -= 58f;

            var accessibility = CreateButton(modalBody, "MENU_Accessibility",
                "ACCESSIBILITY OPTIONS", new Vector2(0f, y - 4f),
                new Vector2(0f, 46f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f));
            var accessibilityRect = accessibility.GetComponent<RectTransform>();
            accessibilityRect.pivot = new Vector2(0.5f, 1f);
            accessibilityRect.sizeDelta = new Vector2(0f, 46f);
            accessibility.onClick.AddListener(BuildAccessibility);
            y -= 58f;

            var reset = CreateButton(modalBody, "MENU_SettingsReset", "RESET TO DEFAULTS",
                new Vector2(0f, y - 8f), new Vector2(0f, 50f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f));
            var resetRect = reset.GetComponent<RectTransform>();
            resetRect.pivot = new Vector2(0.5f, 1f);
            resetRect.sizeDelta = new Vector2(0f, 50f);
            reset.onClick.AddListener(() =>
            {
                SettingsService.ResetToDefaults();
                BuildSettings();
            });
        }

        private void BuildAudio()
        {
            BeginModal(Modal.Settings, "AUDIO OPTIONS");
            float y = 0f;
            y = AddSlider("MASTER VOLUME", SettingsService.MasterVolume, 0f, 1f,
                SettingsService.SetMasterVolume, y);
            y = AddSlider("MUSIC", SettingsService.MusicVolume, 0f, 1f,
                SettingsService.SetMusicVolume, y);
            y = AddSlider("SOUND EFFECTS", SettingsService.SfxVolume, 0f, 1f,
                SettingsService.SetSfxVolume, y);
            y = AddSlider("AMBIENCE", SettingsService.AmbientVolume, 0f, 1f,
                SettingsService.SetAmbientVolume, y);

            var note = CreateText(modalBody, "MENU_AudioNote", 14,
                TextAnchor.UpperLeft, new Color(0.55f, 0.63f, 0.66f, 0.9f));
            var noteRect = note.rectTransform;
            noteRect.anchorMin = new Vector2(0f, 1f);
            noteRect.anchorMax = new Vector2(1f, 1f);
            noteRect.pivot = new Vector2(0f, 1f);
            noteRect.sizeDelta = new Vector2(0f, 72f);
            noteRect.anchoredPosition = new Vector2(0f, y - 4f);
            note.text = "Master scales the whole listener. Music, effects and ambience " +
                "are separate buses applied by the audio director, and every value is " +
                "saved between sessions.";

            var back = CreateButton(modalBody, "MENU_AudioBack", "BACK TO SETTINGS",
                new Vector2(0f, y - 86f), new Vector2(0f, 46f),
                TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f));
            var backRect = back.GetComponent<RectTransform>();
            backRect.pivot = new Vector2(0.5f, 1f);
            backRect.sizeDelta = new Vector2(0f, 46f);
            back.onClick.AddListener(BuildSettings);
        }

        private void BuildControls()
        {
            BeginModal(Modal.Controls, "CONTROLS AND COMBAT");
            string[] lines =
            {
                "ON FOOT",
                "WASD / arrows  move      SHIFT  sprint      SPACE  jump",
                "Mouse  look             E  interact      TAB  cycle target",
                "M  map     I  inventory     J  journal     ESC  pause",
                "",
                "CLOSE QUARTERS",
                "LMB or F  light strike     RMB  heavy strike",
                "CTRL (hold)  guard         ALT  dodge with i-frames",
                "F1  show or hide this card in play",
                "",
                "Light strikes chain up to three times. Heavy strikes cost more",
                "stamina and stagger a Warden. Guarding cuts incoming damage to a",
                "quarter but drains stamina, and a dodge spends stamina for a short",
                "window of immunity. Every action is priced: exhaustion disables",
                "sprinting and slows the body until breath returns.",
                "",
                "Wardens are driven off, not killed. Removing a patrol never blocks",
                "a mission objective; the canonical story and endings are unchanged."
            };
            var text = CreateText(modalBody, "MENU_ControlsText", 17,
                TextAnchor.UpperLeft, new Color(0.82f, 0.88f, 0.89f));
            Stretch(text.rectTransform);
            text.text = string.Join("\n", lines);
        }

        private void BuildGraphics()
        {
            BeginModal(Modal.Graphics, "GRAPHICS OPTIONS");
            float y = 0f;

            y = AddSlider("RENDER SCALE", SettingsService.RenderScale, 0.5f, 1f,
                SettingsService.SetRenderScale, y);
            y = AddSlider("TEXTURE QUALITY", SettingsService.TextureQuality, 0f, 3f,
                SettingsService.SetTextureQuality, y);
            y = AddSlider("SHADOW QUALITY", SettingsService.ShadowQuality, 0f, 2f,
                SettingsService.SetShadowQuality, y);
            y = AddSlider("ANTI-ALIASING", SettingsService.AntiAliasing, 0f, 2f,
                SettingsService.SetAntiAliasing, y);

            y = AddToggle("V-SYNC", SettingsService.VSync,
                SettingsService.SetVSync, y);
            y = AddToggle("POST-PROCESSING", SettingsService.PostProcessing,
                SettingsService.SetPostProcessing, y);
            y = AddToggle("MOTION BLUR", SettingsService.MotionBlur,
                SettingsService.SetMotionBlur, y);
            y = AddToggle("DEPTH OF FIELD", SettingsService.DepthOfField,
                SettingsService.SetDepthOfField, y);

            var note = CreateText(modalBody, "MENU_GraphicsNote", 13,
                TextAnchor.UpperLeft, new Color(0.55f, 0.63f, 0.66f, 0.9f));
            var noteRect = note.rectTransform;
            noteRect.anchorMin = new Vector2(0f, 1f);
            noteRect.anchorMax = new Vector2(1f, 1f);
            noteRect.pivot = new Vector2(0f, 1f);
            noteRect.sizeDelta = new Vector2(0f, 64f);
            noteRect.anchoredPosition = new Vector2(0f, y - 4f);
            note.text = "Every option changes the live URP rendering path. The quality " +
                "preset still controls shadow range, cascades, LOD bias and streaming.";

            var back = CreateButton(modalBody, "MENU_GraphicsBack", "BACK TO SETTINGS",
                new Vector2(0f, y - 78f), new Vector2(0f, 46f),
                TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f));
            var backRect = back.GetComponent<RectTransform>();
            backRect.pivot = new Vector2(0.5f, 1f);
            backRect.sizeDelta = new Vector2(0f, 46f);
            back.onClick.AddListener(BuildSettings);
        }

        private void BuildAccessibility()
        {
            BeginModal(Modal.Accessibility, "ACCESSIBILITY");
            float y = 0f;

            y = AddSlider("UI SCALE", SettingsService.UiScale, 0.75f, 1.5f,
                SettingsService.SetUiScale, y);
            y = AddSlider("SUBTITLE SIZE", SettingsService.SubtitleScale, 0.8f, 1.8f,
                SettingsService.SetSubtitleScale, y);
            y = AddToggle("HIGH CONTRAST", SettingsService.HighContrast,
                SettingsService.SetHighContrast, y);
            y = AddToggle("SUBTITLES", SettingsService.Subtitles,
                SettingsService.SetSubtitles, y);
            y = AddToggle("REDUCED MOTION", SettingsService.ReducedMotion,
                SettingsService.SetReducedMotion, y);

            var note = CreateText(modalBody, "MENU_AccessibilityNote", 13,
                TextAnchor.UpperLeft, new Color(0.55f, 0.63f, 0.66f, 0.9f));
            var noteRect = note.rectTransform;
            noteRect.anchorMin = new Vector2(0f, 1f);
            noteRect.anchorMax = new Vector2(1f, 1f);
            noteRect.pivot = new Vector2(0f, 1f);
            noteRect.sizeDelta = new Vector2(0f, 70f);
            noteRect.anchoredPosition = new Vector2(0f, y - 4f);
            note.text = "Subtitles carry dialogue because this build has no recorded " +
                "voice cast. High contrast strengthens caption text and HUD edges.";

            var back = CreateButton(modalBody, "MENU_AccessibilityBack", "BACK TO SETTINGS",
                new Vector2(0f, y - 80f), new Vector2(0f, 46f),
                TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f));
            var backRect = back.GetComponent<RectTransform>();
            backRect.pivot = new Vector2(0.5f, 1f);
            backRect.sizeDelta = new Vector2(0f, 46f);
            back.onClick.AddListener(BuildSettings);
        }

        private float AddSlider(string label, float value, float min, float max,
            Action<float> apply, float y)
        {
            var caption = CreateText(modalBody, "MENU_Label_" + label, 16,
                TextAnchor.MiddleLeft, new Color(0.78f, 0.86f, 0.88f));
            var captionRect = caption.rectTransform;
            captionRect.anchorMin = new Vector2(0f, 1f);
            captionRect.anchorMax = new Vector2(1f, 1f);
            captionRect.pivot = new Vector2(0f, 1f);
            captionRect.sizeDelta = new Vector2(0f, 26f);
            captionRect.anchoredPosition = new Vector2(0f, y);
            caption.text = label + "   " + FormatValue(label, value);

            var slider = CreateSliderRow(modalBody, new Vector2(0f, y - 32f),
                new Vector2(0f, 18f), min, max, value);
            slider.onValueChanged.AddListener(v =>
            {
                apply(v);
                caption.text = label + "   " + FormatValue(label, v);
            });
            return y - 66f;
        }

        private static string FormatValue(string label, float value)
        {
            if (label == "QUALITY PRESET")
                return QualityTierController.TierName(Mathf.RoundToInt(value));
            if (label == "RENDER SCALE")
                return Mathf.RoundToInt(value * 100f) + "%";
            if (label == "TEXTURE QUALITY")
                return LastSignal.World.D22GraphicsSettings.TextureQualityNames[
                    Mathf.Clamp(Mathf.RoundToInt(value), 0, 3)];
            if (label == "SHADOW QUALITY")
                return LastSignal.World.D22GraphicsSettings.ShadowQualityNames[
                    Mathf.Clamp(Mathf.RoundToInt(value), 0, 2)];
            if (label == "ANTI-ALIASING")
                return LastSignal.World.D22GraphicsSettings.AntiAliasingNames[
                    Mathf.Clamp(Mathf.RoundToInt(value), 0, 2)];
            return value.ToString("0.00");
        }

        private static readonly Vector2Int[] Resolutions =
        {
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080),
            new Vector2Int(2560, 1440),
            new Vector2Int(3840, 2160),
        };

        private float AddResolutionRow(float y)
        {
            var button = CreateButton(modalBody, "MENU_Resolution", "",
                new Vector2(0f, y), new Vector2(0f, 46f), TextAnchor.MiddleCenter,
                new Vector2(0f, 1f), new Vector2(1f, 1f));
            var rect = button.GetComponent<RectTransform>();
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, 46f);
            var label = button.GetComponentInChildren<Text>();
            Action refresh = () =>
            {
                if (label != null)
                    label.text = string.Format("RESOLUTION   {0} x {1}",
                        SettingsService.ResolutionWidth, SettingsService.ResolutionHeight);
            };
            refresh();
            button.onClick.AddListener(() =>
            {
                int index = 0;
                for (int i = 0; i < Resolutions.Length; i++)
                {
                    if (Resolutions[i].x == SettingsService.ResolutionWidth &&
                        Resolutions[i].y == SettingsService.ResolutionHeight)
                    {
                        index = i;
                        break;
                    }
                }
                index = (index + 1) % Resolutions.Length;
                SettingsService.SetResolution(Resolutions[index].x, Resolutions[index].y);
                refresh();
            });
            return y - 54f;
        }

        private float AddToggle(string label, bool value, Action<bool> apply, float y)
        {
            var toggle = CreateToggleRow(modalBody, "MENU_Toggle_" + label.Replace(" ", ""),
                label, new Vector2(0f, y), value);
            toggle.onValueChanged.AddListener(v =>
            {
                apply(v);
                SettingsService.Apply();
            });
            return y - 54f;
        }

        private void BuildCredits()
        {
            BeginModal(Modal.Credits, "CREDITS");

            string[] lines =
            {
                "LAST SIGNAL",
                "",
                "A survival mystery on Vessa Island.",
                "",
                "DESIGN, ENGINEERING AND ENVIRONMENT ART",
                "RK VANTAGE GAMES",
                "",
                "PRODUCED WITH NEXUS FORGE",
                "",
                "Built on Unity 6 and Blender.",
                "All island assets, the title logo and the application icon are",
                "original work created for this project.",
                "",
                "Official studio and technology marks remain the property of their",
                "respective owners and are supplied by them."
            };

            var text = CreateText(modalBody, "MENU_CreditsText", 19,
                TextAnchor.UpperLeft, new Color(0.80f, 0.86f, 0.87f));
            Stretch(text.rectTransform);
            text.text = string.Join("\n", lines);
        }

        // ------------------------------------------------------------- ui helpers

        private Button CreateButton(Transform parent, string name, string label,
            Vector2 position, Vector2 size, TextAnchor alignment = TextAnchor.MiddleLeft,
            Vector2? anchor = null, Vector2? anchorMax = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image),
                typeof(Button));
            go.transform.SetParent(parent, false);

            var rect = (RectTransform)go.transform;
            Vector2 pivotAnchor = anchor ?? new Vector2(0f, 1f);
            rect.anchorMin = pivotAnchor;
            rect.anchorMax = anchorMax ?? pivotAnchor;
            rect.pivot = pivotAnchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;

            var image = go.GetComponent<Image>();
            image.color = new Color(0.10f, 0.15f, 0.17f, 0.94f);

            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.55f, 0.85f, 0.95f, 1f);
            colors.pressedColor = new Color(0.36f, 0.72f, 0.85f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.42f, 0.45f, 0.46f, 1f);
            button.colors = colors;
            button.onClick.AddListener(() =>
                LastSignal.Core.AudioCue.Ui("Click"));
            var hover = go.AddComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ =>
            {
                if (button.interactable)
                    LastSignal.Core.AudioCue.Ui("Hover", 0.5f);
            });
            hover.triggers.Add(enter);

            var accent = CreateImage(go.transform, name + "_Accent",
                new Color(0.36f, 0.82f, 0.95f, 0.55f));
            var accentRect = accent.rectTransform;
            accentRect.anchorMin = new Vector2(0f, 0f);
            accentRect.anchorMax = new Vector2(0f, 1f);
            accentRect.pivot = new Vector2(0f, 0.5f);
            accentRect.sizeDelta = new Vector2(3f, 0f);
            accentRect.anchoredPosition = Vector2.zero;

            var text = CreateText(go.transform, name + "_Label", 24, alignment,
                new Color(0.88f, 0.95f, 0.98f));
            var textRect = text.rectTransform;
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.offsetMin = new Vector2(22f, 0f);
            textRect.offsetMax = new Vector2(-16f, 0f);
            text.text = label;
            return button;
        }

        private Slider CreateSliderRow(Transform parent, Vector2 position, Vector2 size,
            float min, float max, float value)
        {
            var go = new GameObject("MENU_Slider", typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-8f, size.y);
            rect.anchoredPosition = position;

            var background = CreateImage(go.transform, "MENU_SliderTrack",
                new Color(0.16f, 0.24f, 0.27f, 1f));
            background.raycastTarget = true;
            var backgroundRect = background.rectTransform;
            backgroundRect.anchorMin = new Vector2(0f, 0.5f);
            backgroundRect.anchorMax = new Vector2(1f, 0.5f);
            backgroundRect.sizeDelta = new Vector2(0f, 4f);

            var fillArea = new GameObject("MENU_SliderFillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var fillAreaRect = (RectTransform)fillArea.transform;
            Stretch(fillAreaRect);
            fillAreaRect.offsetMin = new Vector2(6f, 0f);
            fillAreaRect.offsetMax = new Vector2(-6f, 0f);

            var fill = CreateImage(fillArea.transform, "MENU_SliderFill",
                new Color(0.36f, 0.82f, 0.95f, 0.9f));
            var fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0.5f);
            fillRect.anchorMax = new Vector2(1f, 0.5f);
            fillRect.sizeDelta = new Vector2(0f, 4f);

            var handleArea = new GameObject("MENU_SliderHandleArea", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            Stretch((RectTransform)handleArea.transform);

            var handle = CreateImage(handleArea.transform, "MENU_SliderHandle",
                new Color(0.90f, 0.97f, 1f, 1f));
            handle.rectTransform.sizeDelta = new Vector2(16f, 16f);

            var slider = go.GetComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            slider.fillRect = fillRect;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private Toggle CreateToggleRow(Transform parent, string name, string label,
            Vector2 position, bool value)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, 38f);
            rect.anchoredPosition = position;

            var box = CreateImage(go.transform, name + "_Box",
                new Color(0.16f, 0.24f, 0.27f, 1f));
            box.raycastTarget = true;
            var boxRect = box.rectTransform;
            boxRect.anchorMin = new Vector2(0f, 0.5f);
            boxRect.anchorMax = new Vector2(0f, 0.5f);
            boxRect.pivot = new Vector2(0f, 0.5f);
            boxRect.sizeDelta = new Vector2(26f, 26f);
            boxRect.anchoredPosition = new Vector2(0f, 0f);

            var check = CreateImage(box.transform, name + "_Check",
                new Color(0.36f, 0.82f, 0.95f, 1f));
            var checkRect = check.rectTransform;
            Stretch(checkRect);
            checkRect.offsetMin = new Vector2(6f, 6f);
            checkRect.offsetMax = new Vector2(-6f, -6f);

            var text = CreateText(go.transform, name + "_Label", 18,
                TextAnchor.MiddleLeft, new Color(0.78f, 0.86f, 0.88f));
            var textRect = text.rectTransform;
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.offsetMin = new Vector2(42f, 0f);
            textRect.offsetMax = Vector2.zero;
            text.text = label;

            var toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = box;
            toggle.graphic = check;
            toggle.isOn = value;
            return toggle;
        }

        private Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text CreateText(Transform parent, string name, int size,
            TextAnchor alignment, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject child = parent.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }

        private static Font LoadFont()
        {
            Font loaded = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (loaded == null) loaded = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (loaded == null)
                loaded = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);
            return loaded;
        }

        private static Sprite LoadSprite(string resourcePath)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null) return null;
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}

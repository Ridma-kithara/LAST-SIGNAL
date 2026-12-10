using System.Collections;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using LastSignal.Core;

namespace LastSignal.UI
{
    /// <summary>
    /// In-engine opening cinematic for a new campaign.
    ///
    /// It is a provisional production of C01 "The Fall" (Production Bible §K.1,
    /// 2:10) built from the shipped Act I set and the canonical island. C01-A
    /// (the 45-second first-person cockpit crash) is not shot: the cockpit
    /// interior, water volume, Maren performance and voice casting are blocked
    /// assets. This cut therefore opens with the approved storm/wreck captions
    /// and the approved Maren/Rowan lines from §H.1 M1, then uses the approved
    /// environment beats only. It does not invent a character performance, a
    /// line of dialogue or an event that the Story Bible does not contain.
    ///
    /// The sequence runs on unscaled time, hides the gameplay HUD, freezes
    /// survival damage, disables player input, and hands control back at the
    /// player's spawn. The first viewing is not skippable (§K.2.3); later
    /// viewings can be skipped. Every exit path goes through the same restore
    /// routine, so skipping cannot lock the player out.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D20OpeningCinematic : MonoBehaviour
    {
        public const string CinematicId = "C01";
        public const float Duration = 130f;
        private const string SeenPrefKey = "last_signal_c01_seen_v1";

        private struct Shot
        {
            public float start;
            public float length;
            public Vector3 from;
            public Vector3 to;
            public Vector3 lookFrom;
            public Vector3 lookTo;
            public float fov;
            public string subtitle;
            public string title;

            public Shot(float start, float length, Vector3 from, Vector3 to,
                Vector3 lookFrom, Vector3 lookTo, float fov, string subtitle,
                string title = "")
            {
                this.start = start;
                this.length = length;
                this.from = from;
                this.to = to;
                this.lookFrom = lookFrom;
                this.lookTo = lookTo;
                this.fov = fov;
                this.subtitle = subtitle;
                this.title = title;
            }
        }

        // C01-A (0:00–0:45) is blocked. The cut opens with the two approved
        // §H.1 M1 lines as subtitles, then follows the approved environment
        // beats. No action, performance or dialogue beyond the Story Bible is
        // invented.
        private static readonly Shot[] Shots =
        {
            new Shot(0f, 8f,
                new Vector3(-900f, 160f, -650f), new Vector3(-520f, 95f, -380f),
                new Vector3(-200f, 60f, -100f), new Vector3(-60f, 30f, -80f),
                55f,
                "MAREN: \"Rowan. Rowan, look at me. You're all right. Now I need you to get out. Not yet — on my count.\"",
                "LAST SIGNAL"),

            new Shot(8f, 8f,
                new Vector3(-130f, 26f, -210f), new Vector3(-55f, 16f, -140f),
                new Vector3(-10f, 8f, -95f), new Vector3(-2f, 3f, -82f),
                52f,
                "ROWAN: \"The beacon's dead. Say that again. The beacon's dead.\" The aircraft came down in a squall off the south-west coast."),

            new Shot(16f, 18f,
                new Vector3(-130f, 26f, -210f), new Vector3(-55f, 16f, -140f),
                new Vector3(-10f, 8f, -95f), new Vector3(-2f, 3f, -82f),
                52f,
                "WRECK COAST\nNorthway Survey 7 came down in a squall off the south-west coast."),

            new Shot(34f, 16f,
                new Vector3(34f, 7f, -108f), new Vector3(18f, 5f, -96f),
                new Vector3(-1f, 2f, -85f), new Vector3(-1f, 1.5f, -84f),
                46f,
                "THE WRECK\nRowan wakes in a flooding cockpit with broken ribs and a lacerated forearm."),

            new Shot(50f, 16f,
                new Vector3(-31f, 11f, -95f), new Vector3(-17f, 7f, -80f),
                new Vector3(-13f, 3f, -72f), new Vector3(-6f, 2f, -64f),
                50f,
                "THE DUNE SHELTER\nA hut above the tide line, and the first rest point on the coast."),

            new Shot(66f, 18f,
                new Vector3(-20f, 8f, -64f), new Vector3(-8f, 5f, -50f),
                new Vector3(0f, 3.2f, -46f), new Vector3(6f, 4f, -36f),
                50f,
                "THE TRAIL\nThe camp bridge leads inland, toward the relay ridge."),

            new Shot(84f, 18f,
                new Vector3(18f, 58f, -36f), new Vector3(26f, 68f, 4f),
                new Vector3(10f, 32f, 70f), new Vector3(20f, 44f, 150f),
                55f,
                "HIGH GROUND\nFrom the ridge, the island opens north toward Mount Vessa."),

            new Shot(102f, 14f,
                Beacon() + new Vector3(150f, -30f, -180f),
                Beacon() + new Vector3(110f, -18f, -130f),
                Beacon() + new Vector3(0f, -45f, 0f),
                Beacon() + new Vector3(0f, -42f, 0f),
                52f,
                "CORMORANT TOWER\nAt the north cape, the old relay tower stands above the cloud."),

            new Shot(116f, 8f,
                Beacon() + new Vector3(95f, -16f, -115f),
                Beacon() + new Vector3(72f, -10f, -88f),
                Beacon() + new Vector3(0f, -20f, 0f),
                Beacon() + new Vector3(0f, -16f, 0f),
                42f,
                "CORMORANT TOWER\nA single light blinks once, then goes dark."),

            new Shot(124f, 6f,
                new Vector3(14f, 4f, -99f), new Vector3(20f, 5f, -108f),
                new Vector3(120f, 2f, -210f), new Vector3(160f, 3f, -240f),
                54f,
                "The beacon cannot acquire a channel. Static carries a fragment of a voice she thinks she knows.",
                "REACH THE RELAY. SEND ONE SIGNAL."),
        };

        private static Vector3 Beacon()
        {
            float ground = LastSignal.World.D20WorldLayout.Height(2900f, 19800f);
            return new Vector3(2900f, ground + 96.2f, 19800f);
        }

        public static D20OpeningCinematic Instance { get; private set; }

        public bool IsPlaying { get; private set; }
        public float Elapsed { get; private set; }
        public int CurrentShot { get; private set; }
        public bool CanSkip { get; private set; }
        public bool Completed { get; private set; }
        public int ShotCount => Shots.Length;
        public static int AuthoredShotCount => Shots.Length;
        public static string FirstSubtitle => Shots.Length > 0 ? Shots[0].subtitle : "";
        public string CurrentSubtitle => subtitleLabel != null ? subtitleLabel.text : "";

        private ThirdPersonController motor;
        private ThirdPersonCameraRig cameraRig;
        private Camera cameraComponent;
        private PlayerSurvival survival;
        private PlayerSafetyNet safetyNet;
        private CampaignStateService campaign;
        private Phase6UI ui;
        private CanvasGroup fadeGroup;
        private Image fadeImage;
        private Text subtitleLabel;
        private Text titleLabel;
        private Text skipLabel;
        private Renderer beaconRenderer;
        private Light beaconGlow;
        private bool beaconWasEnabled;
        private float originalFov;
        private bool originalMotorControl;
        private bool originalCameraInput;
        private bool originalCameraRigEnabled;
        private bool originalSurvivalEnabled;
        private bool originalSafetyEnabled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            // The installer is persistent so a New Game load later in the
            // session still raises the cinematic; a single AfterSceneLoad
            // callback only happens once per application launch.
            if (FindAnyObjectByType<D20OpeningCinematicInstaller>() != null) return;
            var host = new GameObject("SYSTEM_D20OpeningCinematicInstaller");
            DontDestroyOnLoad(host);
            host.AddComponent<D20OpeningCinematicInstaller>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            CinematicGate.Active = true;
            GameSession.CinematicBlockingSave = true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            CinematicGate.Active = false;
            GameSession.CinematicBlockingSave = false;
        }

        private IEnumerator Start()
        {
            // Consume the request immediately: a save/load or reload must not
            // replay the opening over an existing campaign.
            GameSession.PendingOpeningCinematic = false;
            Completed = false;

            for (int frame = 0; frame < 12; frame++)
            {
                ResolveReferences();
                if (motor != null && cameraComponent != null) break;
                yield return null;
            }

            if (motor == null || cameraComponent == null)
            {
                Debug.LogWarning("[D20] Opening cinematic skipped: no player camera yet.");
                Destroy(gameObject);
                yield break;
            }

            BuildOverlay();
            LastSignal.Core.AudioCue.OneShot("Audio/Cinematic/CINE_Transition", 0.5f);
            campaign = FindAnyObjectByType<CampaignStateService>();
            CanSkip = (campaign != null && campaign.HasSeenCinematic(CinematicId)) ||
                      PlayerPrefs.GetInt(SeenPrefKey, 0) == 1;
            if (skipLabel != null) skipLabel.gameObject.SetActive(CanSkip);

            ResolveBeacon();
            IsPlaying = true;
            Elapsed = 0f;
            CaptureOriginalState();
            SetPlayerControl(false);

            while (Elapsed < Duration)
            {
                float dt = Time.unscaledDeltaTime;
                Elapsed += dt;
                Sample(Elapsed);
                UpdateOverlay(Elapsed);
                if (CanSkip && (Input.GetKeyDown(KeyCode.Escape) ||
                                Input.GetKeyDown(KeyCode.Space)))
                {
                    yield return Finish();
                    yield break;
                }
                yield return null;
            }

            yield return Finish();
        }

        private void ResolveReferences()
        {
            if (motor == null) motor = FindAnyObjectByType<ThirdPersonController>();
            if (cameraRig == null) cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (cameraComponent == null && cameraRig != null)
                cameraComponent = cameraRig.GetComponent<Camera>();
            if (cameraComponent == null) cameraComponent = Camera.main;
            if (survival == null) survival = FindAnyObjectByType<PlayerSurvival>();
            if (safetyNet == null && motor != null)
                safetyNet = motor.GetComponent<PlayerSafetyNet>();
            if (ui == null) ui = Phase6UI.Instance;
        }

        private void ResolveBeacon()
        {
            GameObject beacon = GameObject.Find("CORMORANT_Beacon");
            if (beacon == null) return;
            beaconRenderer = beacon.GetComponent<Renderer>();
            if (beaconRenderer != null)
            {
                beaconWasEnabled = beaconRenderer.enabled;
                beaconRenderer.enabled = false;
            }
            var glowObject = new GameObject("CINEMATIC_BeaconGlow");
            glowObject.transform.SetParent(transform, false);
            glowObject.transform.position = beacon.transform.position;
            beaconGlow = glowObject.AddComponent<Light>();
            beaconGlow.type = LightType.Point;
            beaconGlow.color = new Color(1f, 0.32f, 0.18f);
            beaconGlow.intensity = 14f;
            beaconGlow.range = 90f;
            beaconGlow.shadows = LightShadows.None;
            beaconGlow.enabled = false;
        }

        private void CaptureOriginalState()
        {
            originalFov = cameraComponent.fieldOfView;
            originalMotorControl = motor.ControlEnabled;
            if (cameraRig != null)
            {
                originalCameraInput = cameraRig.ReadPlayerInput;
                originalCameraRigEnabled = cameraRig.enabled;
            }
            if (survival != null) originalSurvivalEnabled = survival.enabled;
            if (safetyNet != null) originalSafetyEnabled = safetyNet.enabled;
        }

        private void SetPlayerControl(bool enabled)
        {
            motor.ControlEnabled = enabled ? originalMotorControl : false;
            if (cameraRig != null)
            {
                cameraRig.enabled = enabled ? originalCameraRigEnabled : false;
                cameraRig.ReadPlayerInput = enabled ? originalCameraInput : false;
            }
            if (survival != null) survival.enabled = enabled ? originalSurvivalEnabled : false;
            if (safetyNet != null) safetyNet.enabled = enabled ? originalSafetyEnabled : false;
            if (ui != null) ui.SetCinematicMode(!enabled);
        }

        private void Sample(float elapsed)
        {
            int index = Shots.Length - 1;
            for (int i = 0; i < Shots.Length; i++)
            {
                if (elapsed < Shots[i].start + Shots[i].length)
                {
                    index = i;
                    break;
                }
            }
            Shot shot = Shots[index];
            CurrentShot = index;
            float u = Mathf.Clamp01((elapsed - shot.start) / Mathf.Max(0.01f, shot.length));
            // Slow at the ends, steady through the middle: a dolly, not a lerp.
            float eased = u * u * (3f - 2f * u);
            Vector3 position = Vector3.LerpUnclamped(shot.from, shot.to, eased);
            Vector3 target = Vector3.LerpUnclamped(shot.lookFrom, shot.lookTo, eased);
            float ground = D20Height(position.x, position.z);
            if (position.y < ground + 2.2f) position.y = ground + 2.2f;
            cameraComponent.transform.SetPositionAndRotation(position,
                Quaternion.LookRotation((target - position).normalized, Vector3.up));
            cameraComponent.fieldOfView = shot.fov;

            // C01-C: the tower light is dark until the single approved blink.
            if (beaconRenderer != null)
            {
                bool blink = index == 8 && elapsed >= 116.6f && elapsed <= 119.4f;
                beaconRenderer.enabled = blink;
                if (beaconGlow != null) beaconGlow.enabled = blink;
            }
        }

        private static float D20Height(float x, float z)
        {
            return LastSignal.World.D20WorldLayout.Height(x, z);
        }

        private void BuildOverlay()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);

            var canvasObject = new GameObject("CINEMATIC_Canvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            fadeGroup = canvasObject.GetComponent<CanvasGroup>();
            fadeGroup.alpha = 1f;
            fadeGroup.interactable = false;
            fadeGroup.blocksRaycasts = false;

            fadeImage = CreateImage(canvasObject.transform, "CINEMATIC_Fade",
                new Color(0f, 0f, 0f, 1f));
            Stretch(fadeImage.rectTransform);

            CreateImage(canvasObject.transform, "CINEMATIC_BarTop", Color.black,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -86f),
                Vector2.zero);
            CreateImage(canvasObject.transform, "CINEMATIC_BarBottom", Color.black,
                Vector2.zero, new Vector2(1f, 0f), Vector2.zero,
                new Vector2(0f, 86f));

            titleLabel = CreateText(canvasObject.transform, "CINEMATIC_Title", font, 62,
                TextAnchor.MiddleCenter, new Color(0.88f, 0.95f, 0.98f));
            var titleRect = titleLabel.rectTransform;
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -140f);
            titleRect.sizeDelta = new Vector2(1400f, 90f);

            subtitleLabel = CreateText(canvasObject.transform, "CINEMATIC_Subtitle", font,
                28, TextAnchor.LowerCenter, new Color(0.92f, 0.93f, 0.89f, 0.96f));
            var subtitleRect = subtitleLabel.rectTransform;
            subtitleRect.anchorMin = new Vector2(0.5f, 0f);
            subtitleRect.anchorMax = new Vector2(0.5f, 0f);
            subtitleRect.pivot = new Vector2(0.5f, 0f);
            subtitleRect.anchoredPosition = new Vector2(0f, 112f);
            subtitleRect.sizeDelta = new Vector2(1360f, 120f);

            skipLabel = CreateText(canvasObject.transform, "CINEMATIC_Skip", font, 17,
                TextAnchor.LowerRight, new Color(0.62f, 0.70f, 0.72f, 0.85f));
            var skipRect = skipLabel.rectTransform;
            skipRect.anchorMin = new Vector2(1f, 0f);
            skipRect.anchorMax = new Vector2(1f, 0f);
            skipRect.pivot = new Vector2(1f, 0f);
            skipRect.anchoredPosition = new Vector2(-40f, 108f);
            skipRect.sizeDelta = new Vector2(300f, 30f);
            skipLabel.text = "ESC — SKIP";
            skipLabel.gameObject.SetActive(false);

            Canvas.ForceUpdateCanvases();
        }

        private void UpdateOverlay(float elapsed)
        {
            // Fade up over 1.2 s and down over the final 2 s. The middle of the
            // sequence must be clear; a default of 1 leaves the whole cinematic
            // behind an opaque black plate.
            float alpha = 0f;
            if (elapsed < 1.2f) alpha = 1f - Mathf.Clamp01(elapsed / 1.2f);
            else if (elapsed > Duration - 2f)
                alpha = Mathf.Clamp01((elapsed - (Duration - 2f)) / 2f);
            if (fadeImage != null)
                fadeImage.color = new Color(0f, 0f, 0f, alpha);

            int index = CurrentShot;
            Shot shot = Shots[index];
            subtitleLabel.text = shot.subtitle;
            bool showTitle = !string.IsNullOrEmpty(shot.title) &&
                             elapsed >= shot.start + 2f;
            titleLabel.gameObject.SetActive(showTitle);
            if (showTitle) titleLabel.text = shot.title;
        }

        private IEnumerator Finish()
        {
            if (Completed) yield break;
            IsPlaying = false;
            Completed = true;

            // Fade to black before handing control back so the player never
            // sees the camera snap to the gameplay rig.
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.unscaledDeltaTime;
                if (fadeImage != null)
                    fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 0.45f));
                yield return null;
            }

            if (beaconRenderer != null) beaconRenderer.enabled = beaconWasEnabled;
            if (beaconGlow != null) beaconGlow.enabled = false;
            CinematicGate.Active = false;
            GameSession.CinematicBlockingSave = false;
            SetPlayerControl(true);
            LastSignal.Core.AudioCue.OneShot("Audio/Cinematic/CINE_Transition", 0.3f);
            cameraComponent.fieldOfView = originalFov;
            if (campaign != null) campaign.MarkCinematicSeen(CinematicId);
            PlayerPrefs.SetInt(SeenPrefKey, 1);
            PlayerPrefs.Save();
            GameSession.PendingOpeningCinematic = false;

            // The intro owns the camera until this point. Save once the world
            // is playable so Continue can never resume inside the crash cut.
            var saveController = FindAnyObjectByType<Phase6SaveController>();
            if (saveController != null) saveController.Save();
            GameNotifications.Show("M1 — DEAD AIR. Escape the cockpit and find shelter before dark.");

            t = 0f;
            while (t < 0.65f)
            {
                t += Time.unscaledDeltaTime;
                if (fadeImage != null)
                    fadeImage.color = new Color(0f, 0f, 0f,
                        1f - Mathf.Clamp01(t / 0.65f));
                yield return null;
            }

            Destroy(gameObject);
        }

        /// <summary>
        /// Test/dev hook: completes the cinematic through the real restore path
        /// without waiting for the full duration. Never used by gameplay input.
        /// </summary>
        public void CompleteForTest()
        {
            if (!IsPlaying) return;
            StartCoroutine(Finish());
        }

        /// <summary>Test/dev hook: clears the cross-session first-view flag so a
        /// verification run can prove the first viewing is not skippable.</summary>
        public static void ClearSeenFlagForTest()
        {
            PlayerPrefs.DeleteKey(SeenPrefKey);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Test/dev hook: moves the playhead for frame capture. It uses the same
        /// Sample and overlay path as real playback, so the captured frame is the
        /// frame the cinematic would show at that time.
        /// </summary>
        public void SeekForTest(float seconds)
        {
            if (!IsPlaying) return;
            Elapsed = Mathf.Clamp(seconds, 0f, Duration - 0.05f);
            Sample(Elapsed);
            UpdateOverlay(Elapsed);
        }

        // ------------------------------------------------------------ UI helper

        private static Image CreateImage(Transform parent, string name, Color colour,
            Vector2? anchorMin = null, Vector2? anchorMax = null,
            Vector2? offsetMin = null, Vector2? offsetMax = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = colour;
            image.raycastTarget = false;
            var rect = image.rectTransform;
            if (anchorMin.HasValue) rect.anchorMin = anchorMin.Value;
            if (anchorMax.HasValue) rect.anchorMax = anchorMax.Value;
            if (offsetMin.HasValue) rect.offsetMin = offsetMin.Value;
            if (offsetMax.HasValue) rect.offsetMax = offsetMax.Value;
            return image;
        }

        private static Text CreateText(Transform parent, string name, Font font, int size,
            TextAnchor anchor, Color colour)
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
    }

    /// <summary>
    /// Persistent scene listener: New Game can load the island many times in
    /// one session, so the opening must be raised by sceneLoaded, not only by
    /// the one-shot runtime initialisation callback.
    /// </summary>
    internal sealed class D20OpeningCinematicInstaller : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryCreate(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryCreate(scene);
        }

        private static void TryCreate(Scene scene)
        {
            if (!GameSession.PendingOpeningCinematic) return;
            if (D20OpeningCinematic.Instance != null) return;
            if (!scene.IsValid() || scene.name == null ||
                !scene.name.StartsWith("Island_")) return;

            var host = new GameObject("SYSTEM_D20OpeningCinematic");
            host.AddComponent<D20OpeningCinematic>();
        }
    }
}

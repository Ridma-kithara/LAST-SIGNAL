using System.Collections;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.UI;
using LastSignal.Core;

namespace LastSignal.UI
{
    /// <summary>
    /// Generic D21 cinematic player. It runs a <see cref="D21CinematicClip"/> on
    /// unscaled time, locks player input, hides the HUD through
    /// <see cref="CinematicGate"/> and restores everything through one exit
    /// path. It is deliberately data-driven so C02, C15 and later mission beats
    /// share one tested runtime instead of one bespoke script per cinematic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D21CinematicPlayer : MonoBehaviour
    {
        public static D21CinematicPlayer Instance { get; private set; }

        public static D21CinematicPlayer Play(D21CinematicClip clip)
        {
            if (clip == null) return null;
            if (Instance != null) return Instance;
            if (CinematicGate.Active) return null;
            var host = new GameObject("SYSTEM_D21_Cinematic_" + clip.id);
            var player = host.AddComponent<D21CinematicPlayer>();
            player.clip = clip;
            return player;
        }

        private D21CinematicClip clip;
        private ThirdPersonController motor;
        private ThirdPersonCameraRig cameraRig;
        private Camera cameraComponent;
        private PlayerSurvival survival;
        private PlayerSafetyNet safetyNet;
        private CampaignStateService campaign;
        private Phase6UI ui;
        private Image fadeImage;
        private Text subtitleLabel;
        private Text titleLabel;
        private Text skipLabel;
        private float originalFov;
        private bool originalMotorControl;
        private bool originalCameraInput;
        private bool originalCameraRigEnabled;
        private bool originalSurvivalEnabled;
        private bool originalSafetyEnabled;

        public bool IsPlaying { get; private set; }
        public float Elapsed { get; private set; }
        public int CurrentShot { get; private set; }
        public bool Completed { get; private set; }
        /// <summary>
        /// D22: ending sequences hold the cinematic gate after the last frame so
        /// the end screen can own the screen without a frame of live gameplay.
        /// The caller is then responsible for releasing the gate.
        /// </summary>
        public bool HoldOnFinish { get; set; }
        /// <summary>Invoked after the final fade, before the host is destroyed.</summary>
        public System.Action Finished;
        public string CurrentSubtitle => subtitleLabel != null ? subtitleLabel.text : "";
        public string ClipId => clip != null ? clip.id : "";
        public int ShotCount => clip != null ? clip.ShotCount : 0;
        public float Duration => clip != null ? clip.duration : 0f;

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
            if (!HoldOnFinish)
            {
                CinematicGate.Active = false;
                GameSession.CinematicBlockingSave = false;
            }
        }

        private IEnumerator Start()
        {
            if (clip == null || clip.ShotCount == 0)
            {
                Destroy(gameObject);
                yield break;
            }

            for (int frame = 0; frame < 12; frame++)
            {
                ResolveReferences();
                if (motor != null && cameraComponent != null) break;
                yield return null;
            }
            if (motor == null || cameraComponent == null)
            {
                Debug.LogWarning("[D21] Cinematic " + clip.id + " skipped: no player camera.");
                Destroy(gameObject);
                yield break;
            }

            BuildOverlay();
            campaign = FindAnyObjectByType<CampaignStateService>();
            if (skipLabel != null) skipLabel.gameObject.SetActive(true);

            IsPlaying = true;
            Elapsed = 0f;
            CaptureOriginalState();
            SetPlayerControl(false);

            while (Elapsed < clip.duration)
            {
                Elapsed += Time.unscaledDeltaTime;
                Sample(Elapsed);
                UpdateOverlay(Elapsed);
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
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
            int index = clip.ShotCount - 1;
            for (int i = 0; i < clip.ShotCount; i++)
            {
                if (elapsed < clip.shots[i].start + clip.shots[i].length)
                {
                    index = i;
                    break;
                }
            }
            D21Shot shot = clip.shots[index];
            CurrentShot = index;
            float u = Mathf.Clamp01((elapsed - shot.start) / Mathf.Max(0.01f, shot.length));
            float eased = u * u * (3f - 2f * u);
            Vector3 position = Vector3.LerpUnclamped(shot.from, shot.to, eased);
            Vector3 target = Vector3.LerpUnclamped(shot.lookFrom, shot.lookTo, eased);
            float ground = LastSignal.World.D20WorldLayout.Height(position.x, position.z);
            if (position.y < ground + 3f) position.y = ground + 3f;
            cameraComponent.transform.SetPositionAndRotation(position,
                Quaternion.LookRotation((target - position).normalized, Vector3.up));
            cameraComponent.fieldOfView = shot.fov;
        }

        private void BuildOverlay()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Helvetica Neue", 24);

            var canvasObject = new GameObject("D21_CINEMATIC_Canvas", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 310;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            fadeImage = CreateImage(canvasObject.transform, "D21_Fade", Color.black);
            Stretch(fadeImage.rectTransform);

            CreateImage(canvasObject.transform, "D21_BarTop", Color.black,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -86f), Vector2.zero);
            CreateImage(canvasObject.transform, "D21_BarBottom", Color.black,
                Vector2.zero, new Vector2(1f, 0f), Vector2.zero,
                new Vector2(0f, 86f));

            titleLabel = CreateText(canvasObject.transform, "D21_Title", font, 58,
                TextAnchor.MiddleCenter, new Color(0.88f, 0.95f, 0.98f));
            var titleRect = titleLabel.rectTransform;
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -140f);
            titleRect.sizeDelta = new Vector2(1400f, 90f);

            subtitleLabel = CreateText(canvasObject.transform, "D21_Subtitle", font, 28,
                TextAnchor.LowerCenter, new Color(0.92f, 0.93f, 0.89f, 0.96f));
            var subtitleRect = subtitleLabel.rectTransform;
            subtitleRect.anchorMin = new Vector2(0.5f, 0f);
            subtitleRect.anchorMax = new Vector2(0.5f, 0f);
            subtitleRect.pivot = new Vector2(0.5f, 0f);
            subtitleRect.anchoredPosition = new Vector2(0f, 112f);
            subtitleRect.sizeDelta = new Vector2(1360f, 120f);

            skipLabel = CreateText(canvasObject.transform, "D21_Skip", font, 17,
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
            float alpha = 0f;
            if (elapsed < 1.2f) alpha = 1f - Mathf.Clamp01(elapsed / 1.2f);
            else if (elapsed > clip.duration - 1.5f)
                alpha = Mathf.Clamp01((elapsed - (clip.duration - 1.5f)) / 1.5f);
            if (fadeImage != null) fadeImage.color = new Color(0f, 0f, 0f, alpha);

            D21Shot shot = clip.shots[CurrentShot];
            subtitleLabel.text = shot.subtitle;
            bool showTitle = !string.IsNullOrEmpty(shot.title) && elapsed >= shot.start + 1.5f;
            titleLabel.gameObject.SetActive(showTitle);
            if (showTitle) titleLabel.text = shot.title;
        }

        private IEnumerator Finish()
        {
            if (Completed) yield break;
            IsPlaying = false;
            Completed = true;

            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.unscaledDeltaTime;
                if (fadeImage != null)
                    fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 0.4f));
                yield return null;
            }

            CinematicGate.Active = false;
            GameSession.CinematicBlockingSave = false;
            SetPlayerControl(true);
            if (cameraComponent != null) cameraComponent.fieldOfView = originalFov;
            if (campaign != null && clip.recordAsSeen) campaign.MarkCinematicSeen(clip.id);

            if (HoldOnFinish)
            {
                CinematicGate.Active = true;
                GameSession.CinematicBlockingSave = true;
                SetPlayerControl(false);
            }

            t = 0f;
            while (t < 0.6f)
            {
                t += Time.unscaledDeltaTime;
                if (fadeImage != null)
                    fadeImage.color = new Color(0f, 0f, 0f,
                        1f - Mathf.Clamp01(t / 0.6f));
                yield return null;
            }

            Finished?.Invoke();
            Destroy(gameObject);
        }

        public void CompleteForTest()
        {
            if (!IsPlaying) return;
            StartCoroutine(Finish());
        }

        public void SeekForTest(float seconds)
        {
            if (!IsPlaying) return;
            Elapsed = Mathf.Clamp(seconds, 0f, clip.duration - 0.05f);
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
}

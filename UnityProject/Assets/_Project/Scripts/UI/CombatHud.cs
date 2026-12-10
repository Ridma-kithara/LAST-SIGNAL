using LastSignal.Core;
using LastSignal.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// Combat presentation for play: a target health bar, a hit marker, a
    /// stamina-aware guard hint and a compact controls card that appears on
    /// arrival and on F1. It also keeps every runtime Warden patrol supplied
    /// with a <see cref="CombatEnemy"/> component, since the patrolling agents
    /// are built procedurally.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatHud : MonoBehaviour
    {
        private Canvas canvas;
        private CanvasGroup group;
        private GameObject targetPanel;
        private Text targetName;
        private Image targetFill;
        private Image hitMarker;
        private GameObject controlsCard;
        private Text controlsText;
        private float hitMarkerUntil;
        private float targetVisibleUntil;
        private float cardHideAt;
        private float nextSweep;
        private PlayerCombat combat;
        private bool wasCinematic;
        private bool userToggledCard;

        private void Awake()
        {
            Build();
            CombatEnemy.Hit += OnEnemyHit;
            CombatEnemy.Defeated += OnEnemyDefeated;
            PlayerCombat.HitLanded += OnPlayerHit;
        }

        private void OnDestroy()
        {
            CombatEnemy.Hit -= OnEnemyHit;
            CombatEnemy.Defeated -= OnEnemyDefeated;
            PlayerCombat.HitLanded -= OnPlayerHit;
        }

        private void Start()
        {
            cardHideAt = Time.time + 26f;
            if (controlsCard != null) controlsCard.SetActive(true);
        }

        /// <summary>
        /// The card belongs to free play, not to a cinematic. It is hidden for
        /// the whole opening film and re-armed for 26 seconds when control is
        /// handed back, so the reference is visible exactly when it is useful.
        /// </summary>
        private void UpdateCardVisibility()
        {
            if (controlsCard == null) return;
            bool cinematic = CinematicGate.Active;
            if (cinematic)
            {
                if (controlsCard.activeSelf) controlsCard.SetActive(false);
                wasCinematic = true;
                return;
            }
            if (wasCinematic)
            {
                wasCinematic = false;
                cardHideAt = Time.time + 26f;
                if (!userToggledCard) controlsCard.SetActive(true);
            }
            if (userToggledCard) return;
            if (controlsCard.activeSelf && Time.time > cardHideAt)
                controlsCard.SetActive(false);
        }

        private void Build()
        {
            var host = new GameObject("COMBAT_HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(CanvasGroup));
            host.transform.SetParent(transform, false);
            canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 95;
            var scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            group = host.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Crosshair + hit marker, centre.
            var cross = new GameObject("Crosshair", typeof(RectTransform), typeof(Image));
            cross.transform.SetParent(host.transform, false);
            var crossImage = cross.GetComponent<Image>();
            crossImage.color = new Color(1f, 1f, 1f, 0.35f);
            crossImage.raycastTarget = false;
            var crossRect = crossImage.rectTransform;
            crossRect.anchorMin = crossRect.anchorMax = new Vector2(0.5f, 0.5f);
            crossRect.sizeDelta = new Vector2(5f, 5f);

            var marker = new GameObject("HitMarker", typeof(RectTransform), typeof(Image));
            marker.transform.SetParent(host.transform, false);
            hitMarker = marker.GetComponent<Image>();
            hitMarker.color = new Color(1f, 0.84f, 0.45f, 0f);
            hitMarker.raycastTarget = false;
            var markerRect = hitMarker.rectTransform;
            markerRect.anchorMin = markerRect.anchorMax = new Vector2(0.5f, 0.5f);
            markerRect.sizeDelta = new Vector2(26f, 26f);

            // Target health bar, lower centre.
            targetPanel = new GameObject("Target", typeof(RectTransform), typeof(Image));
            targetPanel.transform.SetParent(host.transform, false);
            var targetBg = targetPanel.GetComponent<Image>();
            targetBg.color = new Color(0.02f, 0.03f, 0.035f, 0.86f);
            targetBg.raycastTarget = false;
            var targetRect = targetBg.rectTransform;
            targetRect.anchorMin = targetRect.anchorMax = new Vector2(0.5f, 0.5f);
            targetRect.pivot = new Vector2(0.5f, 1f);
            targetRect.anchoredPosition = new Vector2(0f, -92f);
            targetRect.sizeDelta = new Vector2(430f, 52f);

            targetName = MakeText(targetPanel.transform, font, 18, TextAnchor.UpperLeft);
            var nameRect = targetName.rectTransform;
            nameRect.anchorMin = new Vector2(0f, 1f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.pivot = new Vector2(0f, 1f);
            nameRect.offsetMin = new Vector2(14f, -30f);
            nameRect.offsetMax = new Vector2(-14f, -6f);
            targetName.text = "WARDEN PATROL";

            var barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(targetPanel.transform, false);
            var barBgImage = barBg.GetComponent<Image>();
            barBgImage.color = new Color(0.18f, 0.12f, 0.11f, 0.95f);
            barBgImage.raycastTarget = false;
            var barBgRect = barBgImage.rectTransform;
            barBgRect.anchorMin = new Vector2(0f, 0f);
            barBgRect.anchorMax = new Vector2(1f, 0f);
            barBgRect.pivot = new Vector2(0.5f, 0f);
            barBgRect.offsetMin = new Vector2(14f, 8f);
            barBgRect.offsetMax = new Vector2(-14f, 22f);

            var fillGo = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(barBg.transform, false);
            targetFill = fillGo.GetComponent<Image>();
            targetFill.color = new Color(0.78f, 0.30f, 0.24f, 1f);
            targetFill.raycastTarget = false;
            var fillRect = targetFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.pivot = new Vector2(0f, 0.5f);
            targetFill.type = Image.Type.Filled;
            targetFill.fillMethod = Image.FillMethod.Horizontal;
            targetFill.fillAmount = 1f;

            targetPanel.SetActive(false);

            // Controls card, left side above the vitals panel.
            controlsCard = new GameObject("ControlsCard", typeof(RectTransform), typeof(Image));
            controlsCard.transform.SetParent(host.transform, false);
            var cardBg = controlsCard.GetComponent<Image>();
            cardBg.color = new Color(0.02f, 0.035f, 0.04f, 0.82f);
            cardBg.raycastTarget = false;
            var cardRect = cardBg.rectTransform;
            cardRect.anchorMin = new Vector2(0f, 0f);
            cardRect.anchorMax = new Vector2(0f, 0f);
            cardRect.pivot = new Vector2(0f, 0f);
            cardRect.anchoredPosition = new Vector2(34f, 280f);
            cardRect.sizeDelta = new Vector2(360f, 168f);

            controlsText = MakeText(controlsCard.transform, font, 15, TextAnchor.UpperLeft);
            var controlsRect = controlsText.rectTransform;
            controlsRect.anchorMin = Vector2.zero;
            controlsRect.anchorMax = Vector2.one;
            controlsRect.offsetMin = new Vector2(16f, 12f);
            controlsRect.offsetMax = new Vector2(-16f, -12f);
            controlsText.color = new Color(0.78f, 0.84f, 0.85f, 0.95f);
            controlsText.text =
                "COMBAT\n" +
                "LMB  light strike  ·  RMB  heavy strike\n" +
                "CTRL  guard  ·  ALT  dodge (i-frames)\n" +
                "E  interact  ·  SHIFT  sprint  ·  F1  hide card\n\n" +
                "Stamina gates every action. Guarding\n" +
                "cuts damage but cannot be held forever.";
        }

        private static Text MakeText(Transform parent, Font font, int size, TextAnchor anchor)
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

        private void Update()
        {
            if (Time.time >= nextSweep)
            {
                nextSweep = Time.time + 1f;
                EnsureEnemies();
            }

            if (combat == null) combat = PlayerCombat.Instance;

            if (Input.GetKeyDown(KeyCode.F1) && controlsCard != null)
            {
                userToggledCard = true;
                controlsCard.SetActive(!controlsCard.activeSelf);
            }
            UpdateCardVisibility();

            if (hitMarker != null)
            {
                float remaining = Mathf.Max(0f, hitMarkerUntil - Time.time);
                var color = hitMarker.color;
                color.a = remaining > 0f ? Mathf.Clamp01(remaining / 0.18f) : 0f;
                hitMarker.color = color;
                hitMarker.rectTransform.localScale =
                    Vector3.one * (1f + (1f - color.a) * 0.35f);
            }

            if (targetPanel != null)
            {
                CombatEnemy target = combat != null ? combat.CurrentTarget : null;
                bool visible = target != null && !target.IsDefeated &&
                               Time.time < targetVisibleUntil;
                targetPanel.SetActive(visible);
                if (visible)
                {
                    targetName.text = target.DisplayName.ToUpperInvariant() +
                                      "   " + Mathf.CeilToInt(target.Health) + " / " +
                                      Mathf.CeilToInt(target.MaxHealth);
                    targetFill.fillAmount = target.Health01;
                }
            }
        }

        private void EnsureEnemies()
        {
            var agents = FindObjectsByType<WardenPatrolAgent>(FindObjectsSortMode.None);
            for (int i = 0; i < agents.Length; i++)
            {
                var agent = agents[i];
                if (agent == null) continue;
                var enemy = agent.GetComponent<CombatEnemy>();
                if (enemy == null)
                {
                    enemy = agent.gameObject.AddComponent<CombatEnemy>();
                    enemy.SetAgent(agent);
                    enemy.Configure("Warden patrol", 120f, 0.25f);
                }
            }
        }

        private void OnEnemyHit(CombatEnemy enemy)
        {
            if (enemy == null) return;
            targetVisibleUntil = Time.time + 4f;
            hitMarkerUntil = Time.time + 0.18f;
        }

        private void OnEnemyDefeated(CombatEnemy enemy)
        {
            if (enemy == null) return;
            targetVisibleUntil = Time.time + 3f;
            AudioCue.OneShot("Audio/Combat/SFX_Victory", 0.55f);
        }

        private void OnPlayerHit(CombatEnemy enemy, float damage, bool heavy)
        {
            if (enemy == null) return;
            targetVisibleUntil = Time.time + 5f;
            hitMarkerUntil = Time.time + (heavy ? 0.24f : 0.16f);
            if (hitMarker != null)
                hitMarker.color = heavy
                    ? new Color(1f, 0.55f, 0.32f, 1f)
                    : new Color(1f, 0.88f, 0.58f, 1f);
        }
    }

    /// <summary>Installs the combat HUD once per island scene.</summary>
    public static class CombatHudBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Island_Phase6" && scene.name != "Island_Phase5")
                return;
            if (Object.FindAnyObjectByType<CombatHud>() != null) return;
            var host = new GameObject("SYSTEM_CombatHud");
            host.AddComponent<CombatHud>();
        }
    }
}

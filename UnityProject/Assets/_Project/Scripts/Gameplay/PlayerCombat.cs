using System;
using System.Collections;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Gameplay
{
    /// <summary>
    /// Rowan's close-quarters combat: light and heavy strikes with a three-hit
    /// chain, a real guard, a stamina-priced dodge with i-frames, hit detection
    /// against <see cref="CombatEnemy"/> and audio/UI feedback through the
    /// existing event bus. It is deliberately grounded in the survival fiction:
    /// the pry bar and field cutter are tools used in an emergency, there are no
    /// superpowers, and every action costs stamina.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        public static PlayerCombat Instance { get; private set; }

        public static event Action<CombatEnemy, float, bool> HitLanded;
        public event Action<float> DamageTaken;
        public event Action GuardBroken;

        [Header("Strikes")]
        [SerializeField, Min(1f)] private float lightDamage = 16f;
        [SerializeField, Min(1f)] private float heavyDamage = 31f;
        [SerializeField, Min(0.5f)] private float lightRange = 2.5f;
        [SerializeField, Min(0.5f)] private float heavyRange = 2.8f;
        [SerializeField, Range(10f, 220f)] private float strikeArc = 105f;
        [SerializeField, Min(0.05f)] private float lightCooldown = 0.42f;
        [SerializeField, Min(0.05f)] private float heavyCooldown = 0.9f;
        [SerializeField, Min(0f)] private float lightStamina = 9f;
        [SerializeField, Min(0f)] private float heavyStamina = 23f;

        [Header("Guard and dodge")]
        [SerializeField, Min(0f)] private float guardDamageScale = 0.25f;
        [SerializeField, Min(0f)] private float guardDrainPerSecond = 4f;
        [SerializeField, Min(0f)] private float dodgeStamina = 18f;
        [SerializeField, Min(0.05f)] private float dodgeSeconds = 0.24f;
        [SerializeField, Min(0f)] private float dodgeSpeed = 9.5f;
        [SerializeField, Min(0.05f)] private float dodgeCooldown = 0.75f;

        private ThirdPersonController motor;
        private PlayerSurvival survival;
        private PlayerInventory inventory;
        private PlayerAvatar avatar;
        private CharacterController body;
        private Camera viewCamera;

        private float nextLight;
        private float nextHeavy;
        private float nextDodge;
        private float comboExpires;
        private int comboStep;
        private bool blocking;
        private bool dodging;
        private bool exhaustedNotified;

        public bool IsBlocking => blocking;
        public bool IsDodging => dodging;
        public int ComboStep => comboStep;
        public float Stamina01 => survival != null ? survival.Stamina / 100f : 0f;
        public bool HasTarget => CurrentTarget != null && !CurrentTarget.IsDefeated;
        public CombatEnemy CurrentTarget { get; private set; }
        public float LightDamage => lightDamage;
        private float lastHealth = -1f;
        private ThirdPersonCameraRig cameraRig;
        public float HeavyDamage => heavyDamage;

        private void Awake()
        {
            Instance = this;
            body = GetComponent<CharacterController>();
            motor = GetComponent<ThirdPersonController>();
            survival = GetComponent<PlayerSurvival>();
            inventory = GetComponent<PlayerInventory>();
            avatar = GetComponentInChildren<PlayerAvatar>();
            if (avatar == null) avatar = GetComponent<PlayerAvatar>();
            viewCamera = Camera.main;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (motor == null || survival == null) return;
            if (!motor.ControlEnabled || survival.IsDead || GameInput.Blocked)
            {
                SetBlocking(false);
                return;
            }
            // A cinematic owns the screen: no swings, guards or dodges.
            if (CinematicGate.Active || DialogueGate.Active)
            {
                SetBlocking(false);
                return;
            }

            // Damage awareness runs even while the cursor is free: a shot from
            // an unseen Warden should still turn the camera and raise the bar.
            if (lastHealth < 0f) lastHealth = survival.Health;
            else if (survival.Health < lastHealth - 0.01f)
            {
                CombatEnemy threat = FindNearestThreat(30f);
                if (threat != null)
                {
                    CurrentTarget = threat;
                    if (cameraRig == null)
                        cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
                    if (cameraRig != null)
                        cameraRig.FramePoint(threat.transform.position, 0.85f, 320f);
                }
            }
            lastHealth = survival.Health;

            if (CurrentTarget != null &&
                (CurrentTarget.IsDefeated ||
                 Vector3.Distance(transform.position, CurrentTarget.transform.position) > 40f))
                CurrentTarget = null;

            bool gameplayInput = Cursor.lockState == CursorLockMode.Locked;
            if (!gameplayInput) return;

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))
                TryLightAttack();
            if (Input.GetMouseButtonDown(1))
                TryHeavyAttack();

            bool guard = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            SetBlocking(guard && !dodging);

            if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
                TryDodge();

            if (blocking && survival.Stamina > 0f)
            {
                // Guard is not free: it burns stamina while held.
                survival.TrySpendStamina(guardDrainPerSecond * Time.deltaTime);
                if (survival.Stamina <= 0.1f)
                {
                    SetBlocking(false);
                    GuardBroken?.Invoke();
                    CameraShake.Pulse(0.2f);
                }
            }
        }

        private void SetBlocking(bool value)
        {
            if (blocking == value) return;
            blocking = value;
            if (survival != null)
                survival.IncomingDamageMultiplier = blocking ? guardDamageScale : 1f;
            if (motor != null && !dodging)
                motor.SpeedMultiplier = blocking ? 0.55f : 1f;
        }

        /// <summary>Light strike. Public so automated checks can exercise the real path.</summary>
        public bool TryLightAttack()
        {
            if (Time.time < nextLight || dodging) return false;
            if (!Spend(lightStamina, "Too winded to strike.")) return false;
            nextLight = Time.time + lightCooldown;
            comboStep = Time.time <= comboExpires ? Mathf.Min(3, comboStep + 1) : 1;
            comboExpires = Time.time + 1.15f;
            float damage = lightDamage * (1f + (comboStep - 1) * 0.14f);
            if (avatar != null) avatar.PlayAttackPose(0.26f, false);
            AudioCue.OneShot("Audio/Combat/SFX_Swing_Light", 0.8f);
            StartCoroutine(ResolveStrike(damage, lightRange, false, 0.10f));
            return true;
        }

        /// <summary>Heavy strike: slower, more stamina, breaks a guard stagger.</summary>
        public bool TryHeavyAttack()
        {
            if (Time.time < nextHeavy || dodging) return false;
            if (!Spend(heavyStamina, "Not enough breath for a heavy swing.")) return false;
            nextHeavy = Time.time + heavyCooldown;
            comboStep = 0;
            if (avatar != null) avatar.PlayAttackPose(0.42f, true);
            AudioCue.OneShot("Audio/Combat/SFX_Swing_Heavy", 0.9f);
            StartCoroutine(ResolveStrike(heavyDamage, heavyRange, true, 0.17f));
            return true;
        }

        /// <summary>Test hook: raises or lowers the real guard state.</summary>
        public void SetGuardForTest(bool value) => SetBlocking(value);

        /// <summary>Short evasive dash with i-frames in the movement direction.</summary>
        public bool TryDodge()
        {
            if (dodging || Time.time < nextDodge) return false;
            if (!Spend(dodgeStamina, "Too exhausted to evade.")) return false;
            nextDodge = Time.time + dodgeCooldown;
            StartCoroutine(DodgeRoutine());
            return true;
        }

        private bool Spend(float amount, string message)
        {
            if (survival == null) return false;
            if (survival.TrySpendStamina(amount))
            {
                exhaustedNotified = false;
                return true;
            }
            if (!exhaustedNotified)
            {
                exhaustedNotified = true;
                GameNotifications.Show(message);
                AudioCue.Ui("Error");
            }
            return false;
        }

        private IEnumerator ResolveStrike(float damage, float range, bool heavy, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (survival == null || survival.IsDead) yield break;

            Vector3 forward = viewCamera != null
                ? Vector3.ProjectOnPlane(viewCamera.transform.forward, Vector3.up).normalized
                : transform.forward;
            if (forward.sqrMagnitude < 0.01f) forward = transform.forward;

            // Prefer an enemy inside the swing arc, but assist the last few
            // degrees when a Warden is already pressed against the player:
            // a strike at arm's length must not whiff because the camera was
            // looking slightly past the target.
            CombatEnemy target = FindTarget(forward, range);
            if (target == null) target = FindNearestThreat(range);
            CurrentTarget = target;
            if (target == null)
            {
                // Whiff still costs the swing; no phantom damage.
                yield break;
            }

            float weaponBonus = inventory != null && inventory.Has("field_cutter") ? 1.25f : 1f;
            bool defeated = target.ApplyHit(damage * weaponBonus,
                forward + Vector3.up * 0.15f, heavy);
            AudioCue.OneShot("Audio/Combat/SFX_Impact", heavy ? 0.85f : 0.5f);
            HitLanded?.Invoke(target, damage * weaponBonus, heavy);
            CameraShake.Pulse(heavy ? 0.3f : 0.16f);
            if (defeated) CurrentTarget = null;
        }

        private CombatEnemy FindTarget(Vector3 forward, float range)
        {
            Vector3 origin = transform.position + Vector3.up * 1.05f;
            CombatEnemy best = null;
            float bestDistance = float.MaxValue;

            for (int i = CombatEnemy.Active.Count - 1; i >= 0; i--)
            {
                CombatEnemy enemy = CombatEnemy.Active[i];
                if (enemy == null || enemy.IsDefeated || !enemy.isActiveAndEnabled) continue;
                Vector3 to = enemy.transform.position - origin;
                to.y = 0f;
                float distance = to.magnitude;
                if (distance > range + 0.6f) continue;
                if (distance > 0.4f &&
                    Vector3.Angle(forward, to.normalized) > strikeArc * 0.5f) continue;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = enemy;
                }
            }
            return best;
        }

        private CombatEnemy FindNearestThreat(float range)
        {
            Vector3 origin = transform.position + Vector3.up * 1.05f;
            CombatEnemy best = null;
            float bestDistance = float.MaxValue;
            for (int i = CombatEnemy.Active.Count - 1; i >= 0; i--)
            {
                CombatEnemy enemy = CombatEnemy.Active[i];
                if (enemy == null || enemy.IsDefeated || !enemy.isActiveAndEnabled) continue;
                Vector3 to = enemy.transform.position - origin;
                to.y = 0f;
                float distance = to.magnitude;
                if (distance > range || distance > bestDistance) continue;
                bestDistance = distance;
                best = enemy;
            }
            return best;
        }

        private IEnumerator DodgeRoutine()
        {
            dodging = true;
            SetBlocking(false);
            float previousIncoming = survival.IncomingDamageMultiplier;
            survival.IncomingDamageMultiplier = 0f;
            if (motor != null) motor.SpeedMultiplier = 1.9f;

            Vector2 input = motor != null ? motor.MoveInput : Vector2.zero;
            Vector3 direction = transform.forward;
            if (input.sqrMagnitude > 0.04f)
            {
                Vector3 cameraForward = viewCamera != null
                    ? Vector3.ProjectOnPlane(viewCamera.transform.forward, Vector3.up).normalized
                    : transform.forward;
                Vector3 cameraRight = viewCamera != null
                    ? Vector3.ProjectOnPlane(viewCamera.transform.right, Vector3.up).normalized
                    : transform.right;
                direction = (cameraForward * input.y + cameraRight * input.x).normalized;
            }
            else
            {
                direction = -transform.forward;
            }

            AudioCue.OneShot("Audio/Combat/SFX_Dodge", 0.8f);
            float elapsed = 0f;
            while (elapsed < dodgeSeconds)
            {
                if (body != null && body.enabled)
                    body.Move(direction * dodgeSpeed * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            survival.IncomingDamageMultiplier = previousIncoming;
            if (motor != null) motor.SpeedMultiplier = 1f;
            dodging = false;
        }
    }

    /// <summary>Very small camera impulse used for strike and guard feedback.</summary>
    public static class CameraShake
    {
        private static float amplitude;
        private static float decay = 12f;

        public static void Pulse(float strength)
        {
            amplitude = Mathf.Max(amplitude, Mathf.Clamp(strength, 0f, 0.5f));
        }

        public static float Sample(float deltaTime)
        {
            if (amplitude <= 0f) return 0f;
            amplitude = Mathf.Max(0f, amplitude - decay * deltaTime * amplitude);
            return amplitude * Mathf.Sin(Time.time * 57f);
        }
    }

    /// <summary>Installs combat on the island player and every Warden patrol.</summary>
    public static class CombatBootstrap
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
            var motor = UnityEngine.Object.FindAnyObjectByType<ThirdPersonController>();
            if (motor != null && motor.GetComponent<PlayerCombat>() == null)
                motor.gameObject.AddComponent<PlayerCombat>();
        }
    }
}

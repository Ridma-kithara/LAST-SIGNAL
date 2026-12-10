using System;
using System.Collections;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Survival
{
    public enum SurvivalHazard
    {
        ColdWater,
        RipCurrent,
        SharpMetal,
        Heat,
        ColdExposure
    }

    [Serializable]
    public sealed class SurvivalSnapshot
    {
        public float health = 100f;
        public float hydration = 100f;
        public float calories = 100f;
        public float warmth = 100f;
        public float rest = 100f;
        public float stamina = 100f;
        public float pain;
        public bool bleeding;
        public bool infected;
        public bool fractured;
        public bool ill;
        public bool exhausted;
        public int painkillerUses;
        public float respawnX;
        public float respawnY;
        public float respawnZ;
    }

    /// <summary>
    /// Rowan's body in the Phase 6 slice: health, blood loss, hydration, calories,
    /// warmth, rest, pain and stamina. The values follow Story Bible §I.2–I.4;
    /// they are route constraints, not a rapidly draining shooter health bar.
    /// Death uses the canonical failure rule: return to the last shelter with
    /// injuries cleared and resources kept (§I.17).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerSurvival : MonoBehaviour
    {
        [Header("Needs (0-100)")]
        [SerializeField] private float health = 100f;
        [SerializeField] private float hydration = 100f;
        [SerializeField] private float calories = 100f;
        [SerializeField] private float warmth = 100f;
        [SerializeField] private float rest = 100f;
        [SerializeField] private float stamina = 100f;
        [SerializeField] private float pain;

        [Header("Condition")]
        [SerializeField] private bool bleeding;
        [SerializeField] private bool infected;
        [SerializeField] private bool fractured;
        [SerializeField] private bool ill;
        [SerializeField] private bool exhausted;
        [SerializeField] private int painkillerUses;

        [Header("Wiring")]
        [SerializeField] private ThirdPersonController motor;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private IslandTimeOfDay clock;
        [SerializeField] private IslandWeather weather;
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private Transform respawnPoint;

        [Header("Tuning")]
        [SerializeField, Min(0f)] private float hydrationPerSecond = 1f / 180f;
        [SerializeField, Min(0f)] private float caloriesPerSecond = 1f / 300f;
        [SerializeField, Min(0f)] private float restPerSecond = 1f / 360f;
        [SerializeField, Min(0f)] private float warmthWetPerSecond = 1f / 120f;
        [SerializeField, Min(0f)] private float sprintDrainPerSecond = 12f;
        [SerializeField, Min(0f)] private float staminaRegenPerSecond = 8f;
        [SerializeField, Min(0f)] private float bleedingPerSecond = 0.45f;
        [SerializeField, Min(0f)] private float infectionPerSecond = 0.18f;
        [SerializeField, Min(0f)] private float starvationPerSecond = 0.12f;
        [SerializeField, Min(0f)] private float fallDamageThreshold = 8f;
        [SerializeField, Min(0f)] private float deathHoldSeconds = 2.2f;
        [SerializeField] private float survivalRate = 1f;

        private readonly HashSet<SurvivalHazard> hazards = new HashSet<SurvivalHazard>();
        private bool sheltered;
        private bool dead;
        private float nextHurtCue;
        private float emptyNeedsTimer;
        private float exhaustedUntil;
        private float nextHazardDamage;
        private float lastAirVerticalVelocity;
        private bool wasGrounded;
        private float painkillerAddictionFlag;

        public float Health => health;
        public float Hydration => hydration;
        public float Calories => calories;
        public float Warmth => warmth;
        public float Rest => rest;
        public float Stamina => stamina;
        public float Pain => pain;
        public bool IsBleeding => bleeding;
        public bool IsInfected => infected;
        public bool IsFractured => fractured;
        public bool IsIll => ill;
        public bool IsExhausted => exhausted || Time.time < exhaustedUntil;
        public bool IsDead => dead;
        public bool IsSheltered => sheltered;
        public bool IsWet => weather != null && weather.Wetness > 0.35f;
        public int PainkillerUses => painkillerUses;
        public bool HasPainkillerHabit => painkillerUses >= 6;
        public float SurvivalRate => survivalRate;

        /// <summary>
        /// Scales incoming damage. Guarding and dodge i-frames set this from
        /// the combat controller; 1 means normal damage.
        /// </summary>
        public float IncomingDamageMultiplier { get; set; } = 1f;
        public Transform RespawnPoint => respawnPoint;
        public IReadOnlyCollection<SurvivalHazard> ActiveHazards => hazards;

        public event Action Changed;
        public event Action<string> StatusMessage;
        public event Action Died;
        public event Action Respawned;
        public event Action Bandaged;
        public event Action ShelterReached;

        private void Awake()
        {
            if (motor == null) motor = GetComponent<ThirdPersonController>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (clock == null) clock = FindAnyObjectByType<IslandTimeOfDay>();
            if (weather == null) weather = FindAnyObjectByType<IslandWeather>();
            if (cameraRig == null) cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            if (respawnPoint == null) respawnPoint = transform;
            if (motor != null) lastAirVerticalVelocity = motor.VerticalVelocity;
        }

        private void Update()
        {
            if (dead) return;
            Tick(Time.deltaTime, clock != null ? clock.Hour : 12f,
                weather != null ? weather.Wetness : 0f,
                motor != null && motor.IsSprinting,
                motor != null && motor.CurrentSpeed > 0.2f,
                sheltered);
        }

        /// <summary>
        /// Deterministic survival step. All environment factors are injected so
        /// tests can exercise heat, wetness, shelter and sprinting directly.
        /// </summary>
        public void Tick(float deltaTime, float hour, float wetness, bool sprinting,
            bool moving, bool isSheltered)
        {
            if (dead || deltaTime <= 0f) return;
            float dt = deltaTime * survivalRate;

            hydration = Mathf.Max(0f, hydration - hydrationPerSecond * dt);
            calories = Mathf.Max(0f, calories - caloriesPerSecond * dt);
            if (!isSheltered) rest = Mathf.Max(0f, rest - restPerSecond * dt);

            bool night = hour < 6f || hour >= 18.5f;
            if (!isSheltered)
            {
                float exposure = 0.35f + wetness * (night ? 2.7f : 1.8f);
                if (night) exposure += 0.35f;
                if (hazards.Contains(SurvivalHazard.ColdWater)) exposure += 1.2f;
                if (hazards.Contains(SurvivalHazard.ColdExposure)) exposure += 0.8f;
                warmth = Mathf.Max(0f, warmth - warmthWetPerSecond * exposure * dt);
            }
            else
            {
                warmth = Mathf.Min(100f, warmth + 0.9f * dt);
            }

            if (stamina > 0f && sprinting && moving && !IsExhausted)
                stamina = Mathf.Max(0f, stamina - sprintDrainPerSecond * dt);
            else
                stamina = Mathf.Min(100f, stamina + staminaRegenPerSecond * dt);

            if (stamina <= 0f)
            {
                exhausted = true;
                exhaustedUntil = Time.time + 6f;
            }
            if (exhausted && Time.time >= exhaustedUntil && stamina > 12f)
                exhausted = false;

            if (bleeding)
            {
                health -= bleedingPerSecond * dt;
                pain = Mathf.Min(100f, pain + 0.18f * dt);
            }
            if (infected) health -= infectionPerSecond * dt;
            if (ill) hydration = Mathf.Max(0f, hydration - 0.12f * dt);

            bool starving = hydration <= 0.01f || calories <= 0.01f;
            emptyNeedsTimer = starving ? emptyNeedsTimer + dt : 0f;
            if (emptyNeedsTimer > 8f)
                health -= starvationPerSecond * dt;
            if (warmth <= 0.01f && !isSheltered)
                health -= 0.15f * dt;

            if (!bleeding && !infected && hydration > 20f && calories > 20f &&
                warmth > 20f && health < 100f)
                health = Mathf.Min(100f, health + 0.035f * dt);

            ApplyMotorPenalties();
            DetectFallDamage();

            if (health <= 0f && !dead) BeginDeath();
            Changed?.Invoke();
        }

        private void ApplyMotorPenalties()
        {
            if (motor == null) return;
            float multiplier = 1f;
            if (IsExhausted) multiplier *= 0.72f;
            if (hydration <= 20f) multiplier *= 0.92f;
            if (calories <= 20f) multiplier *= 0.92f;
            if (pain >= 50f) multiplier *= 0.94f;
            if (fractured) multiplier *= 0.78f;
            if (inventory != null) multiplier *= inventory.SpeedMultiplier;
            motor.SpeedMultiplier = Mathf.Clamp(multiplier, 0.35f, 1f);
            motor.SprintAllowed = !IsExhausted && !fractured && stamina > 0.5f &&
                                  (inventory == null || inventory.LoadTier != LoadTier.Overloaded);
        }

        private void DetectFallDamage()
        {
            if (motor == null)
            {
                wasGrounded = false;
                return;
            }

            // Vertical velocity is zero on the landing frame, so the speed that
            // matters is the last value sampled while airborne. Keeping that
            // value across the landing frame is what makes fall damage real.
            float current = motor.VerticalVelocity;
            if (!wasGrounded && motor.IsGrounded && lastAirVerticalVelocity < -fallDamageThreshold)
            {
                float impact = Mathf.Abs(lastAirVerticalVelocity);
                float damage = (impact - fallDamageThreshold) * 2.0f;
                if (damage > 1f)
                {
                    ApplyDamage(damage, "fall");
                    if (damage > 10f) fractured = true;
                }
            }
            if (!motor.IsGrounded) lastAirVerticalVelocity = current;
            wasGrounded = motor.IsGrounded;
        }

        /// <summary>Applies damage and updates the persistent injury state.</summary>
        public void ApplyDamage(float amount, string cause = "injury")
        {
            if (dead || amount <= 0f) return;
            amount *= Mathf.Clamp(IncomingDamageMultiplier, 0f, 2f);
            if (amount <= 0f) return;
            health = Mathf.Max(0f, health - amount);
            pain = Mathf.Min(100f, pain + Mathf.Clamp(amount * 1.4f, 2f, 35f));
            bool guarded = IncomingDamageMultiplier > 0f &&
                           IncomingDamageMultiplier < 0.5f;
            if (guarded)
            {
                AudioCue.OneShot("Audio/Combat/SFX_Blocked", 0.55f);
            }
            else if (Time.time >= nextHurtCue)
            {
                nextHurtCue = Time.time + 0.28f;
                AudioCue.OneShot("Audio/Combat/SFX_PlayerHurt", 0.5f);
                AudioCue.Foley(UnityEngine.Random.value < 0.5f ? "Pain_1" : "Pain_2", 0.4f);
            }
            if (cause == "metal" || cause == "fall" || cause == "gored")
            {
                if (amount >= 4f) bleeding = true;
            }
            if (cause == "gored") fractured = fractured || amount >= 12f;
            StatusMessage?.Invoke(cause == "gored"
                ? "The boar made contact. You are bleeding."
                : "Injury: " + cause + ".");
            if (health <= 0f && !dead) BeginDeath();
            Changed?.Invoke();
        }

        /// <summary>
        /// The M1 crash condition: a cut forearm, bruised ribs and a body that
        /// has just spent a night in the wreck. Applied only to a brand-new
        /// record, never to a restored one.
        /// </summary>
        public void ApplyNewGameState()
        {
            health = 82f;
            hydration = 70f;
            calories = 65f;
            warmth = 74f;
            rest = 60f;
            stamina = 85f;
            pain = 28f;
            bleeding = true;
            infected = false;
            fractured = false;
            ill = false;
            exhausted = false;
            dead = false;
            Changed?.Invoke();
        }

        /// <summary>
        /// Spends stamina for a combat action. Returns false when the body is
        /// exhausted or the cost cannot be paid, so combat never fires a free
        /// attack from an empty bar.
        /// </summary>
        public bool TrySpendStamina(float amount)
        {
            if (dead || amount <= 0f) return false;
            if (IsExhausted || stamina < amount) return false;
            stamina = Mathf.Max(0f, stamina - amount);
            if (stamina <= 0f)
            {
                exhausted = true;
                exhaustedUntil = Time.time + 6f;
            }
            Changed?.Invoke();
            return true;
        }

        /// <summary>Restores stamina (used by guard recovery and rest states).</summary>
        public void RestoreStamina(float amount)
        {
            if (dead || amount <= 0f) return;
            stamina = Mathf.Min(100f, stamina + amount);
            Changed?.Invoke();
        }

        public void SetBleeding(bool value)
        {
            bleeding = value;
            Changed?.Invoke();
        }

        public void SetInfected(bool value)
        {
            infected = value;
            Changed?.Invoke();
        }

        public void SetFractured(bool value)
        {
            fractured = value;
            Changed?.Invoke();
        }

        public void SetIll(bool value)
        {
            ill = value;
            Changed?.Invoke();
        }

        /// <summary>Adds a hazard source. Hazards are reference-free flags so a
        /// volume can come and go without leaking a collider reference.</summary>
        public void AddHazard(SurvivalHazard hazard)
        {
            if (hazards.Add(hazard) && hazard == SurvivalHazard.RipCurrent)
                StatusMessage?.Invoke("Rip current — get out of the surf.");
        }

        public void RemoveHazard(SurvivalHazard hazard)
        {
            hazards.Remove(hazard);
        }

        public void SetSheltered(bool value)
        {
            if (sheltered == value) return;
            sheltered = value;
            if (value)
            {
                ShelterReached?.Invoke();
                GameEventBus.Publish(new ShelterReachedEvent("shelter"));
            }
            Changed?.Invoke();
        }

        public void SetRespawnPoint(Vector3 point)
        {
            Transform anchor = respawnPoint != null ? respawnPoint : transform;
            anchor.SetPositionAndRotation(point, Quaternion.identity);
        }

        /// <summary>Uses one item from the inventory. Returns false for a no-op
        /// so the UI never consumes medicine that cannot help.</summary>
        public bool TryUse(ItemDefinition item)
        {
            if (item == null || dead) return false;

            switch (item.useKind)
            {
                case ItemUseKind.Bandage:
                    health = Mathf.Min(100f, health + item.health);
                    bool hadBleeding = bleeding;
                    bleeding = false;
                    pain = Mathf.Max(0f, pain - 12f);
                    AudioCue.Foley("Bandage", 0.8f);
                    Bandaged?.Invoke();
                    GameEventBus.Publish(new PlayerBandagedEvent());
                    StatusMessage?.Invoke(hadBleeding
                        ? "Forearm dressed. The bleeding has stopped."
                        : "Bandage applied.");
                    break;
                case ItemUseKind.Antiseptic:
                    health = Mathf.Min(100f, health + item.health);
                    infected = false;
                    AudioCue.Foley("Bandage", 0.6f);
                    StatusMessage?.Invoke("Antiseptic applied. Infection risk lowered.");
                    break;
                case ItemUseKind.Painkiller:
                    pain = Mathf.Max(0f, pain - item.painRelief);
                    stamina = Mathf.Min(100f, stamina + item.stamina);
                    painkillerUses++;
                    if (HasPainkillerHabit)
                        StatusMessage?.Invoke("Pain eased. Six uses — the save now carries a habit flag.");
                    else
                        StatusMessage?.Invoke("Pain eased.");
                    break;
                case ItemUseKind.Splint:
                    if (!fractured && pain < 30f)
                    {
                        StatusMessage?.Invoke("No fracture needs splinting.");
                        return false;
                    }
                    fractured = false;
                    pain = Mathf.Max(0f, pain - 25f);
                    StatusMessage?.Invoke("Splint fitted. The limb is usable again.");
                    break;
                case ItemUseKind.Antibiotic:
                    infected = false;
                    health = Mathf.Min(100f, health + 4f);
                    StatusMessage?.Invoke("Antibiotic course started.");
                    break;
                case ItemUseKind.Blanket:
                    warmth = Mathf.Min(100f, warmth + item.warmth);
                    StatusMessage?.Invoke("Space blanket wrapped. Warmth restored.");
                    break;
                case ItemUseKind.Water:
                    hydration = Mathf.Min(100f, hydration + item.hydration);
                    AudioCue.Foley("Drink", 0.7f);
                    if (item.id == "untreated_water" && UnityEngine.Random.value < 0.25f)
                    {
                        ill = true;
                        StatusMessage?.Invoke("The water tasted wrong. Illness risk realised.");
                    }
                    else
                    {
                        StatusMessage?.Invoke("Water drunk.");
                    }
                    break;
                case ItemUseKind.Food:
                    calories = Mathf.Min(100f, calories + item.calories);
                    AudioCue.Foley("Eat", 0.7f);
                    hydration = Mathf.Min(100f, hydration + item.hydration);
                    if (item.id == "shellfish" && UnityEngine.Random.value < 0.12f)
                    {
                        ill = true;
                        StatusMessage?.Invoke("The shellfish spoiled. You feel ill.");
                    }
                    else
                    {
                        StatusMessage?.Invoke("Food eaten.");
                    }
                    break;
                case ItemUseKind.Flare:
                    StatusMessage?.Invoke("Flare lit. The beach answers with red light.");
                    break;
                default:
                    return false;
            }

            Changed?.Invoke();
            return true;
        }

        /// <summary>Sleeps in a shelter. Advances the world clock and restores rest.</summary>
        public bool RestAtShelter(int hours = 6)
        {
            if (dead) return false;
            if (clock != null) clock.AdvanceHours(Mathf.Max(1, hours));
            rest = 100f;
            warmth = Mathf.Min(100f, warmth + 25f);
            health = Mathf.Min(100f, health + 12f);
            stamina = 100f;
            exhausted = false;
            StatusMessage?.Invoke("Rested until " + (clock != null
                ? clock.Hour.ToString("0.0") + "h"
                : "morning") + ".");
            Changed?.Invoke();
            return true;
        }

        private void BeginDeath()
        {
            if (dead) return;
            dead = true;
            AudioCue.OneShot("Audio/Combat/SFX_PlayerDeath", 0.8f);
            health = 0f;
            if (motor != null)
            {
                motor.SetMoveInput(Vector2.zero);
                motor.ControlEnabled = false;
                motor.SprintAllowed = false;
            }
            if (cameraRig != null) cameraRig.ReadPlayerInput = false;
            Died?.Invoke();
            GameEventBus.Publish(new PlayerDiedEvent());
            StatusMessage?.Invoke("Signal lost. Returning to the last shelter.");
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSecondsRealtime(deathHoldSeconds);

            Vector3 point = respawnPoint != null
                ? respawnPoint.position
                : IslandLayout.Spawn;
            if (motor != null)
            {
                motor.Teleport(point + Vector3.up * 0.2f,
                    Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
                motor.ControlEnabled = true;
            }

            health = 40f;
            hydration = Mathf.Max(hydration, 35f);
            calories = Mathf.Max(calories, 35f);
            warmth = Mathf.Max(warmth, 45f);
            rest = Mathf.Max(rest, 45f);
            stamina = 60f;
            pain = 25f;
            bleeding = false;
            infected = false;
            fractured = false;
            ill = false;
            exhausted = false;
            dead = false;
            if (cameraRig != null) cameraRig.ReadPlayerInput = true;
            Respawned?.Invoke();
            GameEventBus.Publish(new PlayerRespawnedEvent());
            StatusMessage?.Invoke("You wake at the shelter. Injuries cleared; resources kept.");
            Changed?.Invoke();
        }

        public SurvivalSnapshot Capture()
        {
            return new SurvivalSnapshot
            {
                health = health,
                hydration = hydration,
                calories = calories,
                warmth = warmth,
                rest = rest,
                stamina = stamina,
                pain = pain,
                bleeding = bleeding,
                infected = infected,
                fractured = fractured,
                ill = ill,
                exhausted = exhausted,
                painkillerUses = painkillerUses,
                respawnX = respawnPoint != null ? respawnPoint.position.x : transform.position.x,
                respawnY = respawnPoint != null ? respawnPoint.position.y : transform.position.y,
                respawnZ = respawnPoint != null ? respawnPoint.position.z : transform.position.z
            };
        }

        public void Restore(SurvivalSnapshot snapshot)
        {
            if (snapshot == null) return;
            health = Mathf.Clamp(snapshot.health, 1f, 100f);
            hydration = Mathf.Clamp(snapshot.hydration, 0f, 100f);
            calories = Mathf.Clamp(snapshot.calories, 0f, 100f);
            warmth = Mathf.Clamp(snapshot.warmth, 0f, 100f);
            rest = Mathf.Clamp(snapshot.rest, 0f, 100f);
            stamina = Mathf.Clamp(snapshot.stamina, 0f, 100f);
            pain = Mathf.Clamp(snapshot.pain, 0f, 100f);
            bleeding = snapshot.bleeding;
            infected = snapshot.infected;
            fractured = snapshot.fractured;
            ill = snapshot.ill;
            exhausted = snapshot.exhausted;
            painkillerUses = Mathf.Max(0, snapshot.painkillerUses);
            if (respawnPoint != null)
                respawnPoint.position = new Vector3(snapshot.respawnX, snapshot.respawnY,
                    snapshot.respawnZ);
            dead = false;
            Changed?.Invoke();
        }

        /// <summary>Configures wiring from the scene builder or a test.</summary>
        public void Configure(ThirdPersonController controller, PlayerInventory bag,
            IslandTimeOfDay time, IslandWeather sky, ThirdPersonCameraRig camera,
            Transform checkpoint)
        {
            motor = controller;
            inventory = bag;
            clock = time;
            weather = sky;
            cameraRig = camera;
            if (checkpoint != null) respawnPoint = checkpoint;
        }

        /// <summary>Test and debug hook; does not bypass the death rule.</summary>
        public void ConfigureForTests(float rate)
        {
            if (respawnPoint == null) respawnPoint = transform;
            survivalRate = Mathf.Max(0.01f, rate);
        }

        public void DebugSetNeeds(float newHealth, float newHydration, float newCalories,
            float newWarmth, float newRest, float newStamina)
        {
            health = Mathf.Clamp(newHealth, 0f, 100f);
            hydration = Mathf.Clamp(newHydration, 0f, 100f);
            calories = Mathf.Clamp(newCalories, 0f, 100f);
            warmth = Mathf.Clamp(newWarmth, 0f, 100f);
            rest = Mathf.Clamp(newRest, 0f, 100f);
            stamina = Mathf.Clamp(newStamina, 0f, 100f);
            Changed?.Invoke();
        }
    }
}

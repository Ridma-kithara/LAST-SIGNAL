using System;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.World
{
    public enum WildlifeState
    {
        Idle,
        Wander,
        Graze,
        Look,
        Call,
        Warn,
        Flee,
        Defend,
        Sleep,
        Fly,
        Rest,
        Dead
    }

    /// <summary>
    /// One simulated animal. The agent owns the species state machine, sensory
    /// checks, group alarm response and animation/audio selection. Movement is
    /// transform-based and terrain-sampled so hundreds of animals can run
    /// without a physics body each; the manager controls simulation interval by
    /// distance, and only nearby animals tick every frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WildlifeAgent : MonoBehaviour
    {
        [SerializeField] private SpeciesProfile profile;
        [SerializeField] private WildlifeManager manager;
        [SerializeField] private Transform player;
        [SerializeField] private Animator animator;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Collider bodyCollider;
        [SerializeField] private float groundOffset = 0.025f;
        [SerializeField] private float acceleration = 6f;

        private System.Random random = new System.Random();
        private WildlifeState state = WildlifeState.Idle;
        private Vector3 home;
        private Vector3 wanderTarget;
        private float stateTimer;
        private float stateDuration;
        private float detectionTimer;
        private float callTimer;
        private float updateAccumulator;
        private float currentSpeed;
        private string currentClip = "";
        private bool playerDetected;
        private bool simulationEnabled = true;
        private bool initialised;
        private float lastDetectionDistance = float.MaxValue;
        private float lastFleeSoundTime = -100f;
        private float lastPlayerDistance = float.MaxValue;

        public SpeciesProfile Profile => profile;
        public WildlifeState State => state;
        public bool IsPlayerDetected => playerDetected;
        public bool IsSimulated => simulationEnabled;
        public bool IsSleeping => state == WildlifeState.Sleep;
        public float LastDetectionDistance => lastDetectionDistance;
        public float DistanceToPlayer => player != null
            ? Vector3.Distance(transform.position, player.position)
            : float.MaxValue;
        public float SimulationInterval { get; private set; }
        public string CurrentClip => currentClip;
        public Vector3 Home => home;
        public float CurrentSpeed => currentSpeed;
        public AudioSource Audio => audioSource;

        private void Awake()
        {
            Cache();
        }

        private void OnEnable()
        {
            Initialize();
        }

        private void Start()
        {
            Initialize();
        }

        private void Update()
        {
            if (!simulationEnabled || profile == null) return;

            float distance = DistanceToPlayer;
            SimulationInterval = manager != null
                ? manager.GetUpdateInterval(distance)
                : (distance < 30f ? 0f : 0.12f);

            updateAccumulator += Time.deltaTime;
            if (SimulationInterval > 0f && updateAccumulator < SimulationInterval) return;

            float dt = Mathf.Max(0.0001f, updateAccumulator);
            updateAccumulator = 0f;
            float hour = manager != null ? manager.Hour : 10f;
            Tick(dt, hour);
        }

        /// <summary>Configures an instance from the editor pipeline or a test.</summary>
        public void Configure(SpeciesProfile species, WildlifeManager owner, Transform playerTransform)
        {
            profile = species;
            manager = owner;
            player = playerTransform;
            Cache();
            if (Application.isPlaying) Initialize();
        }

        public void SetPlayer(Transform playerTransform)
        {
            player = playerTransform;
        }

        public void SetSimulationEnabled(bool enabled)
        {
            simulationEnabled = enabled;
            if (animator != null)
            {
                animator.cullingMode = enabled
                    ? AnimatorCullingMode.CullUpdateTransforms
                    : AnimatorCullingMode.CullCompletely;
            }
            if (bodyCollider != null) bodyCollider.enabled = enabled;
        }

        private void Cache()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (bodyCollider == null) bodyCollider = GetComponent<Collider>();
            if (manager == null) manager = FindAnyObjectByType<WildlifeManager>();
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
        }

        private void Initialize()
        {
            if (initialised || profile == null) return;
            initialised = true;
            home = transform.position;
            random = new System.Random(StableSeed(home, profile.speciesId));
            SnapToHabitat();
            callTimer = Mathf.Lerp(profile.callIntervalMin, profile.callIntervalMax,
                (float)random.NextDouble());
            SetState(WildlifeState.Idle, 1.5f + (float)random.NextDouble() * 3f);
        }

        private static int StableSeed(Vector3 point, string species)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + Mathf.RoundToInt(point.x * 10f);
                hash = hash * 31 + Mathf.RoundToInt(point.y * 10f);
                hash = hash * 31 + Mathf.RoundToInt(point.z * 10f);
                hash = hash * 31 + (species != null ? species.GetHashCode() : 0);
                return hash;
            }
        }

        /// <summary>Deterministic simulation step used by tests and the manager.</summary>
        public void Tick(float deltaTime, float hour)
        {
            if (profile == null || deltaTime <= 0f) return;
            if (state == WildlifeState.Dead) return;

            if (!initialised) Initialize();
            stateTimer -= deltaTime;
            detectionTimer -= deltaTime;
            callTimer -= deltaTime;

            if (detectionTimer <= 0f)
            {
                detectionTimer = 0.15f;
                DetectPlayer();
            }

            if (playerDetected)
            {
                float distance = DistanceToPlayer;
                float warningRadius = profile.defendDistance * 2.4f;
                if (profile.aggression >= 0.35f && distance <= warningRadius)
                {
                    if (state != WildlifeState.Defend && state != WildlifeState.Warn)
                        BeginWarn();
                }
                else if (state != WildlifeState.Flee && state != WildlifeState.Defend &&
                         state != WildlifeState.Warn)
                {
                    BeginFlee();
                }
            }

            if (profile.callSfx != null && callTimer <= 0f)
            {
                float distance = DistanceToPlayer;
                if (distance < 34f && state != WildlifeState.Flee && state != WildlifeState.Sleep)
                {
                    SetState(WildlifeState.Call, 1.6f);
                    PlaySound(profile.callSfx, 0.8f);
                }
                callTimer = Mathf.Lerp(profile.callIntervalMin, profile.callIntervalMax,
                    (float)random.NextDouble());
            }

            if (!profile.IsActiveAt(hour) && !playerDetected &&
                (state == WildlifeState.Idle || state == WildlifeState.Wander ||
                 state == WildlifeState.Graze || state == WildlifeState.Look))
            {
                SetState(WildlifeState.Sleep, 6f + (float)random.NextDouble() * 8f);
            }

            switch (state)
            {
                case WildlifeState.Idle:
                case WildlifeState.Rest:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    if (stateTimer <= 0f) ChooseCalmState(hour);
                    break;

                case WildlifeState.Wander:
                    if (stateTimer <= 0f || Vector3.Distance(Flat(transform.position),
                            Flat(wanderTarget)) < 0.7f)
                    {
                        ChooseCalmState(hour);
                        break;
                    }
                    MoveTowards(wanderTarget, profile.walkSpeed, deltaTime);
                    break;

                case WildlifeState.Graze:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    if (stateTimer <= 0f) ChooseCalmState(hour);
                    break;

                case WildlifeState.Look:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    FaceTowards(player != null ? player.position : transform.position +
                        transform.forward, deltaTime, profile.turnSpeed * 0.5f);
                    if (stateTimer <= 0f) ChooseCalmState(hour);
                    break;

                case WildlifeState.Call:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    if (stateTimer <= 0f) ChooseCalmState(hour);
                    break;

                case WildlifeState.Sleep:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    if (playerDetected || stateTimer <= 0f)
                        ChooseCalmState(hour);
                    break;

                case WildlifeState.Flee:
                    FleeStep(deltaTime);
                    if (stateTimer <= 0f && !playerDetected) ChooseCalmState(hour);
                    break;

                case WildlifeState.Warn:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                    FaceTowards(player != null ? player.position : transform.position,
                        deltaTime, profile.turnSpeed);
                    if (stateTimer <= 0f)
                    {
                        if (playerDetected && DistanceToPlayer <= profile.defendDistance)
                            BeginDefend();
                        else
                            BeginFlee();
                    }
                    break;

                case WildlifeState.Defend:
                    DefendStep(deltaTime);
                    if (stateTimer <= 0f) BeginFlee();
                    break;

                case WildlifeState.Fly:
                    FlyStep(deltaTime, hour);
                    break;
            }
        }

        private void ChooseCalmState(float hour)
        {
            if (!profile.IsActiveAt(hour))
            {
                SetState(WildlifeState.Sleep, 6f + (float)random.NextDouble() * 8f);
                return;
            }

            double roll = random.NextDouble();
            if (roll < 0.30)
            {
                SetState(WildlifeState.Idle, 1.5f + (float)random.NextDouble() * 3.5f);
            }
            else if (roll < 0.58)
            {
                SetState(WildlifeState.Graze, 3f + (float)random.NextDouble() * 5f);
            }
            else if (roll < 0.72)
            {
                SetState(WildlifeState.Look, 1.5f + (float)random.NextDouble() * 2.5f);
            }
            else
            {
                wanderTarget = ChooseWanderTarget();
                SetState(profile.canFly ? WildlifeState.Fly : WildlifeState.Wander,
                    3f + (float)random.NextDouble() * 5f);
            }
        }

        private Vector3 ChooseWanderTarget()
        {
            for (int attempt = 0; attempt < 10; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float radius = Mathf.Lerp(3f, profile.territoryRadius,
                    (float)Math.Sqrt(random.NextDouble()));
                var candidate = home + new Vector3(Mathf.Cos(angle) * radius, 0f,
                    Mathf.Sin(angle) * radius);
                if (candidate.magnitude > 118f) continue;
                float height = IslandLayout.Height(candidate.x, candidate.z);
                if (height < profile.habitatMinHeight - 0.5f ||
                    height > profile.habitatMaxHeight + 0.5f) continue;
                if (IslandLayout.SlopeDegrees(candidate.x, candidate.z) > profile.maxSlope)
                    continue;
                candidate.y = height;
                return candidate;
            }
            return home;
        }

        private void BeginFlee()
        {
            if (state == WildlifeState.Flee) return;
            SetState(WildlifeState.Flee, 4f + (float)random.NextDouble() * 3f);
            if (Time.time - lastFleeSoundTime > 1.5f && profile.fleeSfx != null)
            {
                PlaySound(profile.fleeSfx, 0.9f);
                lastFleeSoundTime = Time.time;
            }
            if (manager != null) manager.AlertNearby(transform.position, profile, 16f);
        }

        private void BeginWarn()
        {
            SetState(WildlifeState.Warn, 0.9f + (float)random.NextDouble() * 0.5f);
            if (profile.callSfx != null) PlaySound(profile.callSfx, 1f);
            else if (profile.fleeSfx != null) PlaySound(profile.fleeSfx, 0.8f);
        }

        private void BeginDefend()
        {
            SetState(WildlifeState.Defend, 1.2f + (float)random.NextDouble());
            if (profile.fleeSfx != null) PlaySound(profile.fleeSfx, 1f);
        }

        private void FleeStep(float deltaTime)
        {
            Vector3 away = transform.position - (player != null ? player.position : home);
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = transform.forward;
            away.Normalize();
            Vector3 side = Vector3.Cross(Vector3.up, away) * (float)(random.NextDouble() - 0.5) * 0.8f;
            Vector3 target = transform.position + (away + side).normalized * 10f;
            float height = IslandLayout.Height(target.x, target.z);
            if (height < profile.habitatMinHeight - 1.5f ||
                target.magnitude > 116f)
            {
                target = home;
            }
            MoveTowards(target, profile.fleeSpeed, deltaTime);
        }

        private void DefendStep(float deltaTime)
        {
            if (player == null) return;
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            float distance = toPlayer.magnitude;
            FaceTowards(player.position, deltaTime, profile.turnSpeed * 1.3f);
            if (distance > 1.2f)
            {
                Vector3 target = transform.position + toPlayer.normalized *
                    Mathf.Min(1.4f, distance);
                MoveTowards(target, profile.runSpeed * 0.75f, deltaTime);
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
            }
        }

        private void FlyStep(float deltaTime, float hour)
        {
            if (stateTimer <= 0f)
            {
                ChooseCalmState(hour);
                return;
            }
            Vector3 target = wanderTarget;
            target.y = FlightAltitude(target);
            MoveTowards(target, profile.walkSpeed * 1.8f, deltaTime, true);
        }

        private void MoveTowards(Vector3 target, float speed, float deltaTime,
            bool flying = false)
        {
            Vector3 flat = target - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.04f)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * deltaTime);
                return;
            }

            Vector3 direction = flat.normalized;
            FaceTowards(transform.position + direction, deltaTime, profile.turnSpeed);
            currentSpeed = Mathf.MoveTowards(currentSpeed, speed, acceleration * deltaTime);

            Vector3 next = transform.position + transform.forward * currentSpeed * deltaTime;
            if (next.magnitude > 118f) next = home;

            float ground = IslandLayout.Height(next.x, next.z);
            float slope = IslandLayout.SlopeDegrees(next.x, next.z);
            if (!flying && (ground < profile.habitatMinHeight - 1.5f ||
                            slope > profile.maxSlope + 8f))
            {
                wanderTarget = home;
                currentSpeed = 0f;
                return;
            }

            if (flying)
                next.y = Mathf.Lerp(transform.position.y, FlightAltitude(next),
                    Mathf.Clamp01(deltaTime * 2.2f));
            else
                next.y = ground + groundOffset;

            transform.position = next;
        }

        private float FlightAltitude(Vector3 point)
        {
            float ground = IslandLayout.Height(point.x, point.z);
            float minimum = Mathf.Max(ground + 1.2f, 2.2f);
            return Mathf.Max(minimum, ground + Mathf.Max(1.2f, profile.flightHeight));
        }

        private void FaceTowards(Vector3 target, float deltaTime, float speed)
        {
            Vector3 flat = target - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.01f) return;
            Quaternion desired = Quaternion.LookRotation(flat.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desired,
                speed * deltaTime);
        }

        private void SnapToHabitat()
        {
            float ground = IslandLayout.Height(transform.position.x, transform.position.z);
            if (profile.canFly)
            {
                transform.position = new Vector3(transform.position.x,
                    Mathf.Max(ground + profile.flightHeight, 2.2f),
                    transform.position.z);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, ground + groundOffset,
                    transform.position.z);
            }
            home = transform.position;
        }

        private void DetectPlayer()
        {
            playerDetected = false;
            lastDetectionDistance = float.MaxValue;
            if (player == null)
            {
                Cache();
                if (player == null) return;
            }

            Vector3 eye = transform.position + Vector3.up * Mathf.Max(0.35f,
                profile.bodyHeight * 0.72f);
            Vector3 target = player.position + Vector3.up * 1.0f;
            Vector3 toPlayer = target - eye;
            float distance = toPlayer.magnitude;
            lastDetectionDistance = distance;
            lastPlayerDistance = distance;

            if (distance > profile.sightRange && distance > profile.hearingRange * 1.5f)
                return;

            ThirdPersonController motor = player.GetComponent<ThirdPersonController>();
            bool loud = motor != null &&
                        (motor.IsSprinting || motor.CurrentSpeed > 3.4f);

            float noise = Mathf.Max(0.6f, PlayerNoise.Level);
            if (distance <= profile.hearingRange * noise && loud)
            {
                playerDetected = true;
                return;
            }

            if (distance > profile.sightRange) return;
            Vector3 flat = toPlayer;
            flat.y = 0f;
            float angle = Vector3.Angle(transform.forward, flat);
            if (angle > profile.sightAngle * 0.5f && !loud) return;

            if (Physics.Linecast(eye, target, out RaycastHit hit,
                    WildlifeLayers(), QueryTriggerInteraction.Ignore))
            {
                if (hit.transform != player && !hit.transform.IsChildOf(player))
                    return;
            }
            playerDetected = true;
        }

        private static int WildlifeLayers()
        {
            int layer = LayerMask.NameToLayer("Wildlife");
            return layer >= 0 ? ~(1 << layer) : ~0;
        }

        /// <summary>Group alarm from another animal of the same species.</summary>
        public void Alert(Vector3 source, SpeciesProfile alarmedBy)
        {
            if (alarmedBy != null && profile != null &&
                alarmedBy.speciesId != profile.speciesId) return;
            if (state == WildlifeState.Dead) return;
            if (state != WildlifeState.Flee && state != WildlifeState.Defend)
            {
                SetState(WildlifeState.Flee, 3.5f + (float)random.NextDouble() * 2f);
                if (profile.fleeSfx != null) PlaySound(profile.fleeSfx, 0.65f);
            }
        }

        private void SetState(WildlifeState next, float duration)
        {
            state = next;
            stateDuration = duration;
            stateTimer = duration;
            if (state != WildlifeState.Flee && state != WildlifeState.Defend &&
                state != WildlifeState.Warn)
                playerDetected = false;
            PlayStateClip();
        }

        private void PlayStateClip()
        {
            if (animator == null || animator.runtimeAnimatorController == null) return;
            string clip = null;
            switch (state)
            {
                case WildlifeState.Wander:
                    clip = profile.walkClip;
                    break;
                case WildlifeState.Graze:
                    clip = profile.SelectEatClip();
                    break;
                case WildlifeState.Look:
                    clip = profile.lookClip;
                    break;
                case WildlifeState.Call:
                    clip = profile.SelectCallClip();
                    break;
                case WildlifeState.Warn:
                case WildlifeState.Flee:
                case WildlifeState.Defend:
                    clip = profile.SelectFleeClip();
                    break;
                case WildlifeState.Sleep:
                case WildlifeState.Idle:
                case WildlifeState.Rest:
                    clip = profile.SelectIdleClip();
                    break;
                case WildlifeState.Fly:
                    clip = string.IsNullOrEmpty(profile.specialClip) ? "Fly" : profile.specialClip;
                    break;
            }
            PlayClip(clip);
        }

        /// <summary>Cross-fades to a clip if the controller contains that state.</summary>
        public void PlayClip(string clip)
        {
            if (animator == null || string.IsNullOrEmpty(clip) || clip == currentClip) return;
            if (animator.runtimeAnimatorController == null) return;
            int hash = Animator.StringToHash(clip);
            if (!animator.HasState(0, hash)) return;
            animator.CrossFadeInFixedTime(hash, 0.18f, 0, 0f);
            currentClip = clip;
        }

        private void PlaySound(AudioClip clip, float volume)
        {
            if (audioSource == null || clip == null) return;
            audioSource.PlayOneShot(clip, volume);
        }

        private static Vector3 Flat(Vector3 value)
        {
            value.y = 0f;
            return value;
        }

        private void OnDrawGizmosSelected()
        {
            if (profile == null) return;
            Gizmos.color = new Color(0.2f, 0.8f, 0.3f, 0.35f);
            Gizmos.DrawWireSphere(home, profile.territoryRadius);
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, profile.sightRange);
            Gizmos.color = state == WildlifeState.Flee
                ? new Color(1f, 0.2f, 0.1f, 0.8f)
                : new Color(0.2f, 0.8f, 1f, 0.8f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.2f,
                transform.position + Vector3.up * 0.2f + transform.forward * 1.4f);
        }
    }
}

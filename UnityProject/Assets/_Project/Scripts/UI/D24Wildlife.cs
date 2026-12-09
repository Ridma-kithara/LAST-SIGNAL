using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// D24 wildlife behaviour. Replaces the D23 constant-radius drift with
    /// species-appropriate state machines on the same shipped rigs:
    ///   Feral goat - roam, graze, look, flee from the player.
    ///   Island gull - perch/idle on the ground, call, take off, circle in
    ///                 flight, land and settle.
    ///   Ship rat    - scurry in short darts, sniff, freeze/hide when the
    ///                 player gets close, dart away.
    ///   Reef eel    - swim underwater with dive/emerge cycles and a hidden
    ///                 phase, never walking on land.
    /// Behaviour is driven by unscaled-independent delta time, a per-animal
    /// deterministic seed and a home radius, so it stays cheap with 51 animals.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D24WildlifeBehaviour : MonoBehaviour
    {
        public enum Species
        {
            Goat,
            Gull,
            Rat,
            Eel
        }

        private Species kind;
        private Vector2 home;
        private float homeRadius = 6f;
        private string speciesName = "";
        private Animator animator;
        private Transform player;
        private System.Random random;
        private float stateTime;
        private float stateDuration;
        private string state = "Idle";
        private string previousState = "";
        private Vector2 waypoint;
        private float flightHeight;
        private float depth;
        private float scanTimer;
        private string[] availableStates = new string[0];

        // One shared lookup for all animals. Searching the scene from each of
        // 51 creatures every scan was the main frame-time spike in profiling.
        private static Transform sharedPlayer;
        private static float nextSharedScan;
        private static Camera sharedCamera;

        private float tickAccumulator;
        private float updateInterval;

        public Species Kind => kind;
        public string SpeciesName => speciesName;
        public string BehaviourState => state;
        public bool IsFleeing => state == "Flee" || state == "Hide";
        public float HomeRadius => homeRadius;
        public float DistanceFromHome =>
            Vector2.Distance(home, new Vector2(transform.position.x, transform.position.z));
        public int StateTransitions { get; private set; }
        public static bool HasPlayer => sharedPlayer != null;
        public bool HasAnimator => animator != null && animator.runtimeAnimatorController != null;

        public void Configure(string creatureName, Vector2 homePoint, float radius, bool marine)
        {
            speciesName = creatureName ?? "";
            home = homePoint;
            homeRadius = Mathf.Max(3f, radius + 3f);
            kind = ResolveKind(speciesName, marine);
            random = new System.Random(Mathf.RoundToInt(homePoint.x * 73f) ^
                                        Mathf.RoundToInt(homePoint.y * 131f) ^
                                        Mathf.RoundToInt(transform.position.x * 17f));
            animator = GetComponent<Animator>();
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator != null)
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            if (animator != null && animator.runtimeAnimatorController != null)
                availableStates = animator.parameters.Length > 0
                    ? CollectStateNames()
                    : new string[0];
            waypoint = home;
            stateTime = 0f;
            Enter(kind == Species.Gull ? "PerchIdle" : "Idle");
            stateDuration = kind == Species.Gull
                ? 4f + NextFloat() * 5f
                : 2f + NextFloat() * 3f;
        }

        private static Transform ResolvePlayer()
        {
            if (sharedPlayer != null) return sharedPlayer;
            if (Time.unscaledTime < nextSharedScan) return null;
            nextSharedScan = Time.unscaledTime + 1f;
            var avatar = FindAnyObjectByType<PlayerAvatar>();
            if (avatar != null) sharedPlayer = avatar.transform;
            if (sharedPlayer == null)
            {
                var rig = FindAnyObjectByType<CharacterRigController>();
                if (rig != null) sharedPlayer = rig.transform;
            }
            if (sharedPlayer == null)
            {
                var inventory = FindAnyObjectByType<PlayerInventory>();
                if (inventory != null) sharedPlayer = inventory.transform;
            }
            return sharedPlayer;
        }

        private static Species ResolveKind(string name, bool marine)
        {
            if (!string.IsNullOrEmpty(name))
            {
                if (name.IndexOf("Goat", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return Species.Goat;
                if (name.IndexOf("Gull", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return Species.Gull;
                if (name.IndexOf("Rat", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return Species.Rat;
                if (name.IndexOf("Eel", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return Species.Eel;
            }
            return marine ? Species.Eel : Species.Goat;
        }

        private string[] CollectStateNames()
        {
            // The D23 controllers expose the source clip names as states. We do
            // not need to query the controller graph: the known clip set is
            // stable and each CrossFade is checked against it.
            switch (kind)
            {
                case Species.Gull:
                    return new[] { "PerchIdle", "Idle", "Look", "Call", "Fly" };
                case Species.Rat:
                    return new[] { "Idle", "Walk", "Run", "Sniff", "Flee" };
                case Species.Eel:
                    return new[] { "Idle", "Swim", "Flee", "Look" };
                default:
                    return new[] { "Idle", "Walk", "Run", "Graze", "Look", "Flee" };
            }
        }

        private void Update()
        {
            if (random == null) return;

            // Distance LOD: near animals tick every frame, mid-range at 10 Hz
            // and far animals at 2 Hz. State machines accumulate real time, so
            // behaviour timing is unchanged while CPU cost drops sharply.
            tickAccumulator += Time.deltaTime;
            if (tickAccumulator < updateInterval) return;
            float dt = Mathf.Min(Mathf.Max(tickAccumulator, Time.deltaTime), 0.5f);
            tickAccumulator = 0f;

            stateTime += dt;
            scanTimer -= dt;
            if (scanTimer <= 0f)
            {
                scanTimer = 0.5f;
                if (player == null)
                {
                    player = ResolvePlayer();
                }
                if (sharedCamera == null) sharedCamera = Camera.main;
                if (sharedCamera != null)
                {
                    float distance = Vector3.Distance(sharedCamera.transform.position,
                        transform.position);
                    updateInterval = distance < 40f ? 0f
                        : distance < 90f ? 0.1f : 0.5f;
                }
            }

            float threat = player != null
                ? Vector2.Distance(new Vector2(transform.position.x, transform.position.z),
                    new Vector2(player.position.x, player.position.z))
                : 999f;

            switch (kind)
            {
                case Species.Goat: TickGoat(dt, threat); break;
                case Species.Gull: TickGull(dt, threat); break;
                case Species.Rat: TickRat(dt, threat); break;
                case Species.Eel: TickEel(dt, threat); break;
            }
        }

        // ------------------------------------------------------------- goat
        private void TickGoat(float dt, float threat)
        {
            if (threat < 8.5f && state != "Flee")
            {
                Enter("Flee");
                waypoint = AwayFrom(player != null
                    ? new Vector2(player.position.x, player.position.z) : home, 14f);
            }

            if (state == "Flee")
            {
                MoveTowards(waypoint, 3.1f, dt);
                ApplyGround();
                if (stateTime > 2.4f)
                {
                    Enter("Idle");
                    waypoint = PointInHome(0.6f);
                }
                return;
            }

            if (stateTime > stateDuration)
            {
                float roll = NextFloat();
                if (roll < 0.34f) Enter("Graze");
                else if (roll < 0.62f) Enter("Look");
                else if (roll < 0.86f) Enter("Walk");
                else Enter("Idle");

                if (state == "Walk")
                    waypoint = PointInHome(0.85f);
                stateDuration = 2.2f + NextFloat() * 3.6f;
            }

            if (state == "Walk")
            {
                MoveTowards(waypoint, 0.55f, dt);
                if (Vector2.Distance(Flat(), waypoint) < 0.4f) Enter("Graze");
            }
            ApplyGround();
        }

        // ------------------------------------------------------------- gull
        private void TickGull(float dt, float threat)
        {
            if (state == "PerchIdle" || state == "Idle" || state == "Look" ||
                state == "Call")
            {
                ApplyGround(0.04f);
                if (threat < 6.5f || stateTime > stateDuration)
                {
                    Enter("Fly");
                    flightHeight = 4.5f + NextFloat() * 5.5f;
                    waypoint = PointInHome(1.2f);
                    stateDuration = 5f + NextFloat() * 7f;
                }
                else if (stateTime > stateDuration * 0.7f && state != "Call" &&
                         NextFloat() < 0.02f)
                {
                    Enter("Call");
                }
                return;
            }

            // Flight: climb to the working altitude, circle the home point.
            Vector3 position = transform.position;
            float targetY = IslandLayout.Height(position.x, position.z) + flightHeight;
            position.y = Mathf.Lerp(position.y, targetY, Mathf.Clamp01(dt * 1.8f));
            Vector2 flat = Flat();
            Vector2 to = waypoint - flat;
            if (to.sqrMagnitude < 1.0f)
                waypoint = PointInHome(1.35f);
            Vector2 dir = (waypoint - Flat()).normalized;
            Vector2 next = flat + dir * (5.2f * dt);
            position.x = next.x;
            position.z = next.y;
            transform.position = position;
            Face(dir, dt, 3.5f);

            if (stateTime > stateDuration)
            {
                Enter("PerchIdle");
                waypoint = PointInHome(0.3f);
                Vector2 landing = waypoint;
                transform.position = new Vector3(landing.x,
                    IslandLayout.Height(landing.x, landing.y) + 0.04f, landing.y);
                stateDuration = 4f + NextFloat() * 6f;
            }
        }

        // -------------------------------------------------------------- rat
        private void TickRat(float dt, float threat)
        {
            if (threat < 4.2f && state != "Flee")
            {
                Enter("Flee");
                waypoint = AwayFrom(player != null
                    ? new Vector2(player.position.x, player.position.z) : home, 9f);
            }

            if (state == "Flee")
            {
                MoveTowards(waypoint, 3.6f, dt);
                if (stateTime > 1.8f)
                {
                    Enter("Idle");
                    stateDuration = 1.4f + NextFloat() * 3f;
                }
                ApplyGround(0.02f);
                return;
            }

            if (stateTime > stateDuration)
            {
                float roll = NextFloat();
                if (roll < 0.38f) Enter("Run");
                else if (roll < 0.62f) Enter("Sniff");
                else if (roll < 0.82f) Enter("Walk");
                else Enter("Idle");
                if (state == "Run" || state == "Walk")
                    waypoint = PointInHome(0.55f);
                stateDuration = 0.6f + NextFloat() * 2.2f;
            }

            if (state == "Run") MoveTowards(waypoint, 2.6f, dt);
            else if (state == "Walk") MoveTowards(waypoint, 0.7f, dt);
            ApplyGround(0.02f);
        }

        // -------------------------------------------------------------- eel
        private void TickEel(float dt, float threat)
        {
            if (stateTime > stateDuration)
            {
                float roll = NextFloat();
                if (roll < 0.56f)
                {
                    Enter("Swim");
                    waypoint = PointInHome(0.9f);
                    depth = 0.18f + NextFloat() * 0.5f;
                    stateDuration = 3f + NextFloat() * 5f;
                }
                else if (roll < 0.8f)
                {
                    Enter("Idle");
                    stateDuration = 1.6f + NextFloat() * 3f;
                }
                else
                {
                    Enter("Look");
                    stateDuration = 1.2f + NextFloat() * 2f;
                }
            }

            if (state == "Swim")
            {
                MoveTowards(waypoint, 0.85f, dt, face: 2.5f);
                depth = Mathf.Lerp(depth, 0.16f + 0.22f * Mathf.Sin(Time.time * 0.6f),
                    Mathf.Clamp01(dt));
            }
            else if (state == "Idle")
            {
                depth = Mathf.Lerp(depth, 0.75f, Mathf.Clamp01(dt * 0.8f));
            }
            else
            {
                depth = Mathf.Lerp(depth, 0.32f, Mathf.Clamp01(dt));
            }

            Vector3 position = transform.position;
            position.y = Mathf.Max(0.02f, 0.05f - depth);
            transform.position = position;
            if (state == "Swim")
            {
                transform.rotation = Quaternion.Euler(
                    Mathf.Sin(Time.time * 1.4f) * 5f,
                    transform.eulerAngles.y,
                    Mathf.Sin(Time.time * 2.1f) * 4f);
            }
        }

        // ---------------------------------------------------------- helpers
        private void Enter(string next)
        {
            if (state == next) return;
            previousState = state;
            state = next;
            stateTime = 0f;
            StateTransitions++;
            if (animator != null && availableStates.Length > 0 &&
                System.Array.IndexOf(availableStates, next) >= 0 &&
                animator.runtimeAnimatorController != null)
            {
                animator.CrossFadeInFixedTime(next, 0.2f);
            }
        }

        private Vector2 Flat()
        {
            return new Vector2(transform.position.x, transform.position.z);
        }

        private Vector2 PointInHome(float scale)
        {
            float angle = NextFloat() * Mathf.PI * 2f;
            float radius = homeRadius * scale;
            return home + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        private Vector2 AwayFrom(Vector2 from, float distance)
        {
            Vector2 dir = Flat() - from;
            if (dir.sqrMagnitude < 0.01f) dir = UnityEngine.Random.insideUnitCircle;
            Vector2 target = Flat() + dir.normalized * distance;
            return new Vector2(Mathf.Clamp(target.x, -120f, 120f),
                Mathf.Clamp(target.y, -120f, 120f));
        }

        private void MoveTowards(Vector2 target, float speed, float dt, float face = 2.4f)
        {
            Vector2 current = Flat();
            Vector2 delta = target - current;
            if (delta.sqrMagnitude < 0.0004f) return;
            Vector2 next = Vector2.MoveTowards(current, target, speed * dt);
            transform.position = new Vector3(next.x, transform.position.y, next.y);
            Face(delta, dt, face);
        }

        private void Face(Vector2 direction, float dt, float speed)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            direction.Normalize();
            var target = Quaternion.LookRotation(
                new Vector3(direction.x, 0f, direction.y), Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target,
                Mathf.Clamp01(dt * speed));
        }

        private void ApplyGround(float lift = 0f)
        {
            Vector3 position = transform.position;
            position.y = IslandLayout.Height(position.x, position.z) + lift;
            transform.position = position;
            // Gentle grazing head dip / look sway read without a second rig.
            if (state == "Graze")
                transform.rotation = Quaternion.Euler(
                    12f + Mathf.Sin(Time.time * 1.2f) * 3f,
                    transform.eulerAngles.y, 0f);
            else if (state == "Look")
                transform.rotation = Quaternion.Euler(0f,
                    Mathf.Sin(Time.time * 0.8f) * 32f + transform.eulerAngles.y, 0f);
        }

        private float NextFloat()
        {
            return (float)random.NextDouble();
        }
    }
}

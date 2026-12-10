using System;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// Lightweight Warden patrol/search agent for the Act I missions. It uses a
    /// CharacterController, a visual cone test and a line-of-sight check against
    /// the existing terrain and props. It is deliberately not a full tactical
    /// combat AI: it patrols, spots, pursues, fires and gives up. The D19 report
    /// records that limitation rather than calling it final enemy AI.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WardenPatrolAgent : MonoBehaviour
    {
        private static readonly List<WardenPatrolAgent> Active =
            new List<WardenPatrolAgent>();

        public static event Action<WardenPatrolAgent> Spotted;
        public static event Action<WardenPatrolAgent> Lost;

        public static IReadOnlyList<WardenPatrolAgent> All => Active;

        public string AgentId { get; private set; } = "warden";
        public bool IsAlerted { get; private set; }
        public bool IsSearchAgent { get; private set; }
        public bool HasSpottedPlayer => alerted && Time.time - lastSeenTime < 3f;

        private CharacterController controller;
        private Transform player;
        private PlayerSurvival survival;
        private Vector3[] waypoints = Array.Empty<Vector3>();
        private int waypointIndex;
        private float patrolSpeed = 1.45f;
        private float chaseSpeed = 3.1f;
        private float sightRange = 26f;
        private float fieldOfView = 105f;
        private float eyeHeight = 1.62f;
        private float nextShot;
        private float stepTimer;
        private int stepIndex;
        private float lastSeenTime = -99f;
        private float searchUntil;
        private bool alerted;
        private bool defeated;
        private float staggerUntil;
        private float stuckTimer;
        private Vector3 lastPosition;

        public bool IsDefeated => defeated;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (controller == null)
            {
                controller = gameObject.AddComponent<CharacterController>();
                controller.height = 1.8f;
                controller.radius = 0.34f;
                controller.center = new Vector3(0f, 0.9f, 0f);
            }
        }

        private void OnEnable()
        {
            if (!Active.Contains(this)) Active.Add(this);
            lastPosition = transform.position;
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        public void Configure(string id, Vector3[] patrolPoints, bool searchAgent = false)
        {
            AgentId = string.IsNullOrEmpty(id) ? "warden" : id;
            IsSearchAgent = searchAgent;
            waypoints = patrolPoints ?? Array.Empty<Vector3>();
            waypointIndex = 0;
            BuildVisual();
        }

        private void BuildVisual()
        {
            Color coat = IsSearchAgent
                ? new Color(0.16f, 0.19f, 0.24f)
                : new Color(0.19f, 0.23f, 0.29f);
            Color armor = new Color(0.28f, 0.33f, 0.36f);
            D19Visuals.Box(transform, "Body", new Vector3(0f, 1.05f, 0f),
                new Vector3(0.52f, 0.78f, 0.30f), coat);
            D19Visuals.Box(transform, "Vest", new Vector3(0f, 1.12f, 0.02f),
                new Vector3(0.56f, 0.48f, 0.34f), armor);
            D19Visuals.Sphere(transform, "Head", new Vector3(0f, 1.62f, 0f),
                new Vector3(0.28f, 0.30f, 0.28f), new Color(0.64f, 0.49f, 0.38f));
            D19Visuals.Box(transform, "Helmet", new Vector3(0f, 1.74f, 0f),
                new Vector3(0.34f, 0.14f, 0.34f), new Color(0.13f, 0.15f, 0.17f));
            D19Visuals.Box(transform, "LegL", new Vector3(-0.16f, 0.44f, 0f),
                new Vector3(0.20f, 0.72f, 0.22f), coat);
            D19Visuals.Box(transform, "LegR", new Vector3(0.16f, 0.44f, 0f),
                new Vector3(0.20f, 0.72f, 0.22f), coat);
            D19Visuals.Box(transform, "BootL", new Vector3(-0.16f, 0.10f, 0.05f),
                new Vector3(0.22f, 0.20f, 0.32f), new Color(0.10f, 0.10f, 0.10f));
            D19Visuals.Box(transform, "BootR", new Vector3(0.16f, 0.10f, 0.05f),
                new Vector3(0.22f, 0.20f, 0.32f), new Color(0.10f, 0.10f, 0.10f));
            D19Visuals.Box(transform, "Rifle", new Vector3(0.28f, 1.18f, 0.30f),
                new Vector3(0.08f, 0.08f, 0.76f), new Color(0.08f, 0.08f, 0.09f));
            D19Visuals.Box(transform, "Visor", new Vector3(0f, 1.64f, 0.13f),
                new Vector3(0.24f, 0.08f, 0.04f), new Color(0.85f, 0.68f, 0.25f));

            Light lamp = D19Visuals.SpotLight(transform, "Searchlight",
                new Vector3(0.18f, 1.35f, 0.22f), new Color(1f, 0.93f, 0.74f),
                IsSearchAgent ? 26f : 16f, IsSearchAgent ? 5.5f : 2.2f, 34f);
            lamp.transform.localRotation = Quaternion.Euler(5f, 0f, 0f);
        }

        private void Update()
        {
            if (defeated) return;
            // A patrol must never open fire during a cutscene: the player has no
            // control and the opening wake sequence would otherwise be lethal.
            if (CinematicGate.Active || DialogueGate.Active)
            {
                AnimateLegs(0f);
                return;
            }
            if (Time.time < staggerUntil)
            {
                AnimateLegs(0f);
                return;
            }
            if (player == null) BindPlayer();
            if (player == null) return;

            bool sees = CanSeePlayer();
            if (sees)
            {
                lastSeenTime = Time.time;
                if (!alerted)
                {
                    alerted = true;
                    IsAlerted = true;
                    Spotted?.Invoke(this);
                    LastSignal.Audio.AudioDirector.PlayWorldOneShot(
                        "Audio/Combat/SFX_EnemyAlert", transform.position, 0.65f);
                    GameNotifications.Show("Warden patrol: contact.");
                }
            }
            else if (alerted && Time.time - lastSeenTime > 6f)
            {
                alerted = false;
                IsAlerted = false;
                searchUntil = Time.time + 4f;
                Lost?.Invoke(this);
                LastSignal.Audio.AudioDirector.PlayWorldOneShot(
                    "Audio/Combat/SFX_Disengage", transform.position, 0.5f);
            }

            Vector3 destination;
            float speed;
            if (alerted)
            {
                destination = player.position;
                speed = chaseSpeed;
                float range = Vector3.Distance(transform.position, player.position);
                if (range > 4f && range < 22f && Time.time >= nextShot)
                {
                    nextShot = Time.time + 1.35f;
                    survival?.ApplyDamage(9f, "gunshot");
                    LastSignal.Audio.AudioDirector.PlayWorldOneShot(
                        "Audio/Combat/SFX_Gunshot", transform.position, 0.6f);
                }
            }
            else if (Time.time < searchUntil)
            {
                destination = LastKnownPoint();
                speed = patrolSpeed * 1.35f;
            }
            else
            {
                destination = NextWaypoint();
                speed = patrolSpeed;
            }

            MoveToward(destination, speed);
            AnimateLegs(speed);
            FootstepAudio(speed);
        }

        private void FootstepAudio(float speed)
        {
            if (speed < 0.05f) return;
            stepTimer += Time.deltaTime;
            float cadence = speed > chaseSpeed * 0.9f ? 0.36f : 0.55f;
            if (stepTimer < cadence) return;
            stepTimer = 0f;
            stepIndex = stepIndex % 3 + 1;
            LastSignal.Audio.AudioDirector.PlayWorldOneShot(
                "Audio/Combat/SFX_EnemyFootstep_" + stepIndex,
                transform.position, 0.45f);
        }

        private void BindPlayer()
        {
            ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
            if (motor == null) return;
            player = motor.transform;
            survival = motor.GetComponent<PlayerSurvival>();
            if (survival == null) survival = motor.GetComponentInParent<PlayerSurvival>();
        }

        private bool CanSeePlayer()
        {
            if (player == null || survival == null || survival.IsDead) return false;
            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Vector3 target = player.position + Vector3.up * 1.1f;
            Vector3 toTarget = target - eye;
            float distance = toTarget.magnitude;
            if (distance > sightRange) return false;
            if (Vector3.Angle(transform.forward, toTarget) > fieldOfView * 0.5f)
                return false;
            if (Physics.Linecast(eye, target, out RaycastHit hit, ~0,
                QueryTriggerInteraction.Ignore))
            {
                if (hit.collider == null) return false;
                if (hit.collider.GetComponentInParent<PlayerSurvival>() == null)
                    return false;
            }
            return true;
        }

        private Vector3 LastKnownPoint()
        {
            if (player == null || waypoints.Length == 0)
                return transform.position;
            return new Vector3(player.position.x, D19Visuals.Ground(player.position.x,
                player.position.z), player.position.z);
        }

        private Vector3 NextWaypoint()
        {
            if (waypoints.Length == 0)
                return transform.position;
            if (Vector3.Distance(transform.position, waypoints[waypointIndex]) < 1.2f)
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
            return waypoints[waypointIndex];
        }

        private void MoveToward(Vector3 target, float speed)
        {
            Vector3 flat = target - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.04f) return;
            Vector3 direction = flat.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), Time.deltaTime * 5f);
            controller.SimpleMove(direction * speed);

            // The deterministic island height field is authoritative for test
            // scenes without a baked collider; keep the agent from sinking.
            float ground = D19Visuals.Ground(transform.position.x, transform.position.z);
            if (transform.position.y < ground - 0.4f)
                transform.position = new Vector3(transform.position.x, ground + 0.1f,
                    transform.position.z);
        }

        private void AnimateLegs(float speed)
        {
            Transform left = transform.Find("LegL");
            Transform right = transform.Find("LegR");
            if (left == null || right == null) return;
            float swing = Mathf.Sin(Time.time * (speed > 2f ? 9f : 5f)) * 18f;
            left.localRotation = Quaternion.Euler(swing, 0f, 0f);
            right.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        }

        /// <summary>Marks the patrol hostile through the normal alert path.</summary>
        public void Alert()
        {
            ForceAlertForTest();
        }

        /// <summary>Short hit-stun from a player strike; movement and fire pause.</summary>
        public void Stagger(float seconds)
        {
            staggerUntil = Mathf.Max(staggerUntil, Time.time + Mathf.Max(0f, seconds));
        }

        /// <summary>
        /// Non-lethal defeat: the patrol is driven off. Mission watchers treat
        /// this as the patrol no longer seeing the player, so no objective
        /// becomes unreachable.
        /// </summary>
        public void CombatDefeat()
        {
            if (defeated) return;
            defeated = true;
            alerted = false;
            IsAlerted = false;
            lastSeenTime = -99f;
            Lost?.Invoke(this);
            if (controller != null) controller.enabled = false;
        }

        /// <summary>Test hook: reports detection through the same public event path.</summary>
        public void ForceAlertForTest()
        {
            if (alerted) return;
            alerted = true;
            IsAlerted = true;
            lastSeenTime = Time.time;
            Spotted?.Invoke(this);
        }

        public void ResetAlertForTest()
        {
            alerted = false;
            IsAlerted = false;
            lastSeenTime = -99f;
            searchUntil = 0f;
        }
    }

    /// <summary>
    /// Runs the M6 Warden search line: spawns two searchers, waits out the
    /// sweep and reports the canon combat trigger when the player survives.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WardenSearchController : MonoBehaviour
    {
        private float endsAt;
        private bool running;
        private bool completed;
        private readonly List<GameObject> agents = new List<GameObject>();

        public bool IsRunning => running;
        public bool HasCompleted => completed;

        public void Begin(float seconds = 22f)
        {
            if (running || completed) return;
            running = true;
            endsAt = Time.time + Mathf.Max(6f, seconds);
            Spawn("search_west", new Vector3(17f, 0f, -10f));
            Spawn("search_east", new Vector3(27f, 0f, -18f));
            GameNotifications.Show("Warden search line approaching. Stay hidden.");
            AudioCue.Ui("Pause");
        }

        private void Spawn(string id, Vector3 position)
        {
            float ground = D19Visuals.Ground(position.x, position.z);
            var host = new GameObject("D19_WARDEN_" + id);
            host.transform.SetParent(transform, false);
            host.transform.position = new Vector3(position.x, ground + 0.12f, position.z);
            var agent = host.AddComponent<WardenPatrolAgent>();
            agent.Configure(id, new[]
            {
                new Vector3(16f, D19Visuals.Ground(16f, -8f), -8f),
                new Vector3(22f, D19Visuals.Ground(22f, -18f), -18f),
                new Vector3(27f, D19Visuals.Ground(27f, -9f), -9f),
                new Vector3(20f, D19Visuals.Ground(20f, -16f), -16f)
            }, true);
            agents.Add(host);
        }

        private void Update()
        {
            if (!running) return;
            if (Time.time < endsAt) return;
            running = false;
            completed = true;
            MissionService missions = FindAnyObjectByType<MissionService>();
            missions?.NotifyCombat("warden_search");
            GameNotifications.Show("The search line moves on.");
            for (int i = 0; i < agents.Count; i++)
                if (agents[i] != null) agents[i].SetActive(false);
        }

        /// <summary>Test hook for the end-of-search report.</summary>
        public void CompleteForTest()
        {
            running = true;
            endsAt = Time.time;
            Update();
        }
    }
}

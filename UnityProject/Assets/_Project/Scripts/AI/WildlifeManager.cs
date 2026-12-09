using System.Collections.Generic;
using LastSignal.Player;
using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Owns the Phase 5 wildlife population and the shared clock. The manager
    /// does not move animals itself; it sets each agent's simulation interval by
    /// distance, activates nearby groups, and provides group-alarm propagation
    /// so a flushed deer warns the herd without a per-frame physics query.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WildlifeManager : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private IslandTimeOfDay timeOfDay;
        [SerializeField] private float activeRadius = 96f;
        [SerializeField] private float nearRadius = 24f;
        [SerializeField] private int maxActiveAgents = 64;
        [SerializeField] private bool autoRegister = true;

        private readonly List<WildlifeAgent> agents = new List<WildlifeAgent>();
        private float refreshTimer;

        public IReadOnlyList<WildlifeAgent> Agents => agents;
        public int TotalAgents => agents.Count;
        public int ActiveAgents { get; private set; }
        public int SpeciesCount { get; private set; }
        public float Hour => timeOfDay != null ? timeOfDay.Hour : 10f;
        public Transform Player => player;
        public float ActiveRadius => activeRadius;

        private void Awake()
        {
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            if (timeOfDay == null) timeOfDay = FindAnyObjectByType<IslandTimeOfDay>();
        }

        private void Start()
        {
            if (autoRegister) RegisterSceneAgents();
        }

        /// <summary>Collects every WildlifeAgent already authored in the scene.</summary>
        public void RegisterSceneAgents()
        {
            agents.Clear();
            WildlifeAgent[] found = FindObjectsByType<WildlifeAgent>();
            foreach (WildlifeAgent agent in found) Register(agent);
            RecalculateSpecies();
        }

        public void Register(WildlifeAgent agent)
        {
            if (agent == null || agents.Contains(agent)) return;
            agents.Add(agent);
            if (agent.Profile != null) agent.Configure(agent.Profile, this, player);
            RecalculateSpecies();
        }

        public void Unregister(WildlifeAgent agent)
        {
            if (agent == null) return;
            agents.Remove(agent);
            RecalculateSpecies();
        }

        private void RecalculateSpecies()
        {
            var seen = new HashSet<string>();
            foreach (WildlifeAgent agent in agents)
            {
                if (agent != null && agent.Profile != null)
                    seen.Add(agent.Profile.speciesId);
            }
            SpeciesCount = seen.Count;
        }

        private void Update()
        {
            if (timeOfDay == null) timeOfDay = FindAnyObjectByType<IslandTimeOfDay>();
            refreshTimer -= Time.deltaTime;
            if (refreshTimer > 0f) return;
            refreshTimer = 0.4f;
            RefreshSimulationWindows();
        }

        private void RefreshSimulationWindows()
        {
            if (player == null) return;
            int active = 0;
            for (int i = 0; i < agents.Count; i++)
            {
                WildlifeAgent agent = agents[i];
                if (agent == null) continue;
                float distance = Vector3.Distance(agent.transform.position, player.position);
                bool enabled = distance <= activeRadius && active < maxActiveAgents;
                agent.SetSimulationEnabled(enabled);
                if (enabled) active++;
            }
            ActiveAgents = active;
        }

        /// <summary>Per-agent update interval in seconds, by distance band.</summary>
        public float GetUpdateInterval(float distance)
        {
            if (distance <= nearRadius) return 0f;
            if (distance <= 48f) return 0.08f;
            if (distance <= 72f) return 0.18f;
            if (distance <= activeRadius) return 0.35f;
            return 0.6f;
        }

        /// <summary>Propagates a flush response through a local group.</summary>
        public void AlertNearby(Vector3 origin, SpeciesProfile species, float radius)
        {
            if (species == null) return;
            float sqr = radius * radius;
            for (int i = 0; i < agents.Count; i++)
            {
                WildlifeAgent agent = agents[i];
                if (agent == null || agent.Profile == null) continue;
                if (agent.Profile.speciesId != species.speciesId) continue;
                if ((agent.transform.position - origin).sqrMagnitude > sqr) continue;
                agent.Alert(origin, species);
            }
        }

        /// <summary>Sets the clock used by every agent's activity rules.</summary>
        public void Configure(Transform playerTransform, IslandTimeOfDay clock)
        {
            player = playerTransform;
            timeOfDay = clock;
        }
    }
}

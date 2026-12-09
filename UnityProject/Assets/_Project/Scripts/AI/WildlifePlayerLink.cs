using System.Collections.Generic;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// Process-wide player noise level used by wildlife hearing. It is updated by
    /// the survival layer rather than hard-coded inside each species, so sprint,
    /// load, storms and injury all feed the same detection rule.
    /// </summary>
    public static class PlayerNoise
    {
        public static float Level { get; set; } = 1f;
    }

    /// <summary>
    /// Connects the Phase 5 wildlife population to Phase 6 play. It does not add
    /// hunting or universal aggression: it makes player noise real, records
    /// observation as a journal act, and lets a cornered boar warn and defend
    /// itself. Deer, macaques, birds, crabs and butterflies keep their authored
    /// flee/rest behaviour.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WildlifePlayerLink : MonoBehaviour
    {
        [SerializeField] private ThirdPersonController motor;
        [SerializeField] private PlayerSurvival survival;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private JournalService journal;
        [SerializeField] private WildlifeManager manager;
        [SerializeField] private Transform head;
        [SerializeField, Min(1f)] private float observationRange = 24f;
        [SerializeField, Min(1f)] private float observationAngle = 32f;
        [SerializeField, Min(0.2f)] private float observationSeconds = 1.2f;

        private readonly Dictionary<WildlifeAgent, float> observation = new
            Dictionary<WildlifeAgent, float>();
        private float observeTimer;
        private float nextDamageTime;
        private float nextFloraScan;
        private VegetationSpecies[] flora;
        private WildlifeAgent lastWarned;

        private void Awake()
        {
            if (motor == null) motor = GetComponent<ThirdPersonController>();
            if (survival == null) survival = GetComponent<PlayerSurvival>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (journal == null) journal = FindAnyObjectByType<JournalService>();
            if (manager == null) manager = FindAnyObjectByType<WildlifeManager>();
            if (head == null) head = transform;
        }

        private void Update()
        {
            UpdateNoise();
            if (survival == null || survival.IsDead) return;

            if (Time.time >= nextDamageTime) CheckDefence();
            if (Time.time >= nextFloraScan)
            {
                nextFloraScan = Time.time + 1.25f;
                IdentifyNearbyFlora();
            }
            observeTimer -= Time.deltaTime;
            if (observeTimer <= 0f)
            {
                observeTimer = 0.2f;
                Observe();
            }
        }

        private void UpdateNoise()
        {
            float noise = 1f;
            if (inventory != null)
            {
                switch (inventory.LoadTier)
                {
                    case LoadTier.Loaded: noise += 0.15f; break;
                    case LoadTier.Heavy: noise += 0.35f; break;
                    case LoadTier.Overloaded: noise += 0.55f; break;
                }
            }
            if (survival != null && survival.IsWet) noise += 0.15f;
            if (motor != null)
            {
                if (motor.IsSprinting) noise += 1.1f;
                else if (motor.CurrentSpeed > 3.4f) noise += 0.55f;
                else if (motor.CurrentSpeed > 0.4f) noise += 0.12f;
            }
            PlayerNoise.Level = Mathf.Clamp(noise, 0.6f, 2.5f);
        }

        private void CheckDefence()
        {
            nextDamageTime = Time.time + 0.85f;
            if (manager == null) return;
            IReadOnlyList<WildlifeAgent> agents = manager.Agents;
            for (int i = 0; i < agents.Count; i++)
            {
                WildlifeAgent agent = agents[i];
                if (agent == null || agent.Profile == null) continue;
                if (agent.State != WildlifeState.Defend) continue;
                if (agent.DistanceToPlayer > 1.75f) continue;
                survival.ApplyDamage(5.5f, "gored");
                GameNotifications.Show(agent.Profile.displayName +
                    " defends its ground. Back away.");
                return;
            }
        }

        private void IdentifyNearbyFlora()
        {
            if (journal == null) return;
            if (flora == null)
                flora = FindObjectsByType<VegetationSpecies>();
            Vector3 point = transform.position;
            for (int i = 0; i < flora.Length; i++)
            {
                VegetationSpecies plant = flora[i];
                if (plant == null) continue;
                if ((plant.transform.position - point).sqrMagnitude > 64f) continue;
                if (journal.DiscoverFlora(plant)) return;
            }
        }

        private void Observe()
        {
            if (manager == null || journal == null || head == null) return;
            Camera camera = Camera.main;
            Vector3 forward = camera != null ? camera.transform.forward : head.forward;
            IReadOnlyList<WildlifeAgent> agents = manager.Agents;
            for (int i = 0; i < agents.Count; i++)
            {
                WildlifeAgent agent = agents[i];
                if (agent == null || agent.Profile == null) continue;
                if (agent.State == WildlifeState.Flee || agent.State == WildlifeState.Defend ||
                    agent.State == WildlifeState.Warn)
                {
                    observation.Remove(agent);
                    continue;
                }

                Vector3 to = agent.transform.position + Vector3.up * 0.4f -
                             (camera != null ? camera.transform.position : head.position);
                float distance = to.magnitude;
                if (distance > observationRange) continue;
                if (Vector3.Angle(forward, to) > observationAngle) continue;

                if (Physics.Linecast(camera != null ? camera.transform.position : head.position,
                        agent.transform.position + Vector3.up * 0.4f,
                        out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (!hit.transform.IsChildOf(agent.transform)) continue;
                }

                observation.TryGetValue(agent, out float held);
                held += 0.2f;
                observation[agent] = held;
                if (held >= observationSeconds)
                {
                    if (journal.DiscoverWildlife(agent.Profile))
                        GameNotifications.Show("Observed: " + agent.Profile.displayName + ".");
                    observation[agent] = -999f;
                }
            }
        }

        public void Configure(ThirdPersonController controller, PlayerSurvival body,
            PlayerInventory bag, JournalService journalService, WildlifeManager wildlife)
        {
            motor = controller;
            survival = body;
            inventory = bag;
            journal = journalService;
            manager = wildlife;
        }
    }
}

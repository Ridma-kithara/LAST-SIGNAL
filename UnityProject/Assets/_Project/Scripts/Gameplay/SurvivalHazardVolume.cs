using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A local environmental hazard. It never replaces the controller's safety
    /// net; it adds a real survival cost (cold, bleeding, exhaustion) inside the
    /// authored hazard footprint. The player can always walk out of a volume.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class SurvivalHazardVolume : MonoBehaviour
    {
        [SerializeField] private SurvivalHazard hazard = SurvivalHazard.ColdWater;
        [SerializeField] private float damagePerSecond;
        [SerializeField] private string warning = "";

        private int occupants;

        private void Reset()
        {
            var collider = GetComponent<Collider>();
            collider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerSurvival survival = other.GetComponent<PlayerSurvival>();
            if (survival == null) survival = other.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;
            occupants++;
            survival.AddHazard(hazard);
            if (!string.IsNullOrEmpty(warning) && occupants == 1)
                GameNotifications.Show(warning);
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerSurvival survival = other.GetComponent<PlayerSurvival>();
            if (survival == null) survival = other.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;
            occupants = Mathf.Max(0, occupants - 1);
            if (occupants == 0) survival.RemoveHazard(hazard);
        }

        private void OnTriggerStay(Collider other)
        {
            if (damagePerSecond <= 0f) return;
            PlayerSurvival survival = other.GetComponent<PlayerSurvival>();
            if (survival == null) survival = other.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;
            survival.ApplyDamage(damagePerSecond * Time.deltaTime,
                hazard == SurvivalHazard.SharpMetal ? "metal" : "exposure");
        }

        public void Configure(SurvivalHazard kind, string message, float damage = 0f)
        {
            hazard = kind;
            warning = message;
            damagePerSecond = Mathf.Max(0f, damage);
            var collider = GetComponent<Collider>();
            if (collider != null) collider.isTrigger = true;
        }
    }
}

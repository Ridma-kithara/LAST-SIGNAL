using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// Child trigger that marks the player as sheltered from exposure while
    /// they remain inside the authored shelter footprint. A separate file keeps
    /// the component serialisable as a first-class Unity script.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShelterZone : MonoBehaviour
    {
        private int occupants;

        private void OnTriggerEnter(Collider other)
        {
            PlayerSurvival survival = other.GetComponent<PlayerSurvival>();
            if (survival == null) survival = other.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;
            occupants++;
            survival.SetSheltered(true);
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerSurvival survival = other.GetComponent<PlayerSurvival>();
            if (survival == null) survival = other.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;
            occupants = Mathf.Max(0, occupants - 1);
            if (occupants == 0) survival.SetSheltered(false);
        }
    }
}

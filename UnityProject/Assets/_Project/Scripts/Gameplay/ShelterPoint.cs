using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A safe rest point. Entering its trigger shelters the player from exposure;
    /// interacting sets the checkpoint, advances the clock and restores rest.
    /// The dune hut and Tideline camp are the two Phase 6 safe points.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShelterPoint : InteractableBase
    {
        [SerializeField] private Transform sleepAnchor;
        [SerializeField] private string shelterName = "the dune shelter";

        public string ShelterName => shelterName;
        public Transform SleepAnchor => sleepAnchor != null ? sleepAnchor : transform;

        protected override void OnInteract(GameObject interactor)
        {
            PlayerSurvival survival = interactor.GetComponent<PlayerSurvival>();
            if (survival == null) survival = interactor.GetComponentInParent<PlayerSurvival>();
            if (survival == null) return;

            survival.SetRespawnPoint(SleepAnchor.position);
            if (!survival.RestAtShelter(6))
            {
                GameNotifications.Show("You cannot rest right now.");
                return;
            }

            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions != null) missions.NotifyEvent("shelter:" + shelterName);
            Phase6SaveController save = Object.FindAnyObjectByType<Phase6SaveController>();
            if (save != null) save.Save();
            GameNotifications.Show("Rested at " + shelterName + ".");
        }

        public void ConfigureShelter(string displayName, Transform anchor = null)
        {
            shelterName = string.IsNullOrEmpty(displayName) ? "shelter" : displayName;
            sleepAnchor = anchor != null ? anchor : transform;
            Configure(shelterName, "Rest", 3.0f, 0f, 3);
        }
    }
}

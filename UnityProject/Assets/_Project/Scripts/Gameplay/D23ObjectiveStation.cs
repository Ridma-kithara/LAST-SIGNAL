using LastSignal.Core;
using LastSignal.Interaction;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Gameplay
{
    /// <summary>
    /// One physical beat of a D23 campaign mission. The station reports a
    /// mission event when used, may hand over the item the beat describes, and
    /// removes itself once the owning objective is complete. It only answers
    /// while its mission is active so an early visit cannot consume the beat.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D23ObjectiveStation : InteractableBase
    {
        private string missionId = "";
        private string objectiveId = "";
        private string eventKey = "";
        private string grantItemId = "";
        private int grantAmount = 1;
        private string loreId = "";
        private string loreTitle = "";
        private string loreDetail = "";

        public string MissionId => missionId;
        public string ObjectiveId => objectiveId;
        public string EventKey => eventKey;

        /// <summary>
        /// D25: optional gate that runs before the objective event is fired.
        /// Returning false defers completion (the station stays in the world);
        /// the gate owner is responsible for calling <see cref="CompleteNow"/>
        /// once the real pre-condition is satisfied. Used by D12 for decisions
        /// that need the frame console or a binary choice, so a station cannot
        /// be "clicked through" without the canonical commitment.
        /// </summary>
        public System.Func<GameObject, bool> BeforeComplete;

        public void ConfigureStation(string mission, string objective, string key,
            string displayName, string verb, string itemId, int amount)
        {
            missionId = mission ?? "";
            objectiveId = objective ?? "";
            eventKey = key ?? "";
            grantItemId = itemId ?? "";
            grantAmount = Mathf.Max(1, amount);
            Configure(displayName, verb, 3.0f, 0f, 5);
        }

        public void ConfigureLore(string id, string title, string detail)
        {
            loreId = id ?? "";
            loreTitle = title ?? "";
            loreDetail = detail ?? "";
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (string.IsNullOrEmpty(missionId)) return false;
            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions == null || missions.ActiveMissionId != missionId) return false;
            if (missions.IsObjectiveComplete(missionId, objectiveId)) return false;
            return base.CanInteract(interactor);
        }

        protected override void OnInteract(GameObject interactor)
        {
            PlayerInventory inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = interactor.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;

            if (!string.IsNullOrEmpty(grantItemId))
                inventory.TryAdd(grantItemId, grantAmount);

            if (!string.IsNullOrEmpty(loreId))
            {
                JournalService journal = Object.FindAnyObjectByType<JournalService>();
                if (journal != null) journal.DiscoverLore(loreId, loreTitle, loreDetail);
            }

            if (BeforeComplete != null && !BeforeComplete(interactor))
            {
                AudioCue.Ui("Hover");
                return;
            }

            CompleteNow();
        }

        /// <summary>
        /// Fires the objective event and retires the station. Public so a gate
        /// owner can finish the beat after its real pre-condition is met.
        /// </summary>
        public void CompleteNow()
        {
            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(eventKey))
                missions.NotifyEvent(eventKey);

            AudioCue.Ui("Confirm");
            if (missions != null && missions.IsObjectiveComplete(missionId, objectiveId))
            {
                Available = false;
                gameObject.SetActive(false);
            }
        }
    }
}

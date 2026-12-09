using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A repeatable world interactable that forwards gameplay events to the
    /// active mission. It is used for the wreck's cargo pod and cockpit recorder:
    /// reading them once must not lock the player out of a later mission beat.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MissionEventInteractable : InteractableBase
    {
        [SerializeField] private string eventKey = "";
        [SerializeField] private string loreId = "";
        [SerializeField] private string loreTitle = "";
        [SerializeField, TextArea(2, 6)] private string loreDetail = "";
        [SerializeField] private string requiredMission = "";

        public override bool CanInteract(GameObject interactor)
        {
            if (string.IsNullOrEmpty(requiredMission)) return base.CanInteract(interactor);
            MissionService missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
            return missions != null && missions.ActiveMissionId == requiredMission &&
                   base.CanInteract(interactor);
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (!string.IsNullOrEmpty(loreId))
            {
                JournalService journal = UnityEngine.Object.FindAnyObjectByType<JournalService>();
                if (journal != null)
                    journal.DiscoverLore(loreId, loreTitle, loreDetail);
            }
            if (!string.IsNullOrEmpty(eventKey))
            {
                MissionService missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
                if (missions != null) missions.NotifyEvent(eventKey);
            }
            GameNotifications.Show(string.IsNullOrEmpty(loreTitle)
                ? "Logged."
                : "Recorded: " + loreTitle + ".");
        }

        public void ConfigureEvent(string key, string displayName, string verb = "Inspect",
            string id = null, string title = null, string detail = null)
        {
            eventKey = key ?? "";
            loreId = id ?? "";
            loreTitle = string.IsNullOrEmpty(title) ? displayName : title;
            loreDetail = detail ?? "";
            Configure(displayName, verb, 2.6f, 0f, 2);
        }

        public void RequireMission(string missionId)
        {
            requiredMission = missionId ?? "";
        }
    }
}

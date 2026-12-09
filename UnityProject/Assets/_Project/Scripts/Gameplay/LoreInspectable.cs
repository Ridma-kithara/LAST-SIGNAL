using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>A canon lore object that fills the journal and can advance an optional objective.</summary>
    [DisallowMultipleComponent]
    public sealed class LoreInspectable : InteractableBase
    {
        [SerializeField] private string loreId = "";
        [SerializeField] private string title = "";
        [SerializeField, TextArea(2, 6)] private string detail = "";
        [SerializeField] private string objectiveEvent = "";
        private bool read;

        protected override void OnInteract(GameObject interactor)
        {
            read = true;
            JournalService journal = Object.FindAnyObjectByType<JournalService>();
            if (journal != null) journal.DiscoverLore(loreId, title, detail);
            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(objectiveEvent))
                missions.NotifyEvent(objectiveEvent);
            GameNotifications.Show("Recorded: " + title + ".");
            Available = false;
        }

        public bool HasBeenRead => read;

        /// <summary>
        /// Disables lore objects whose entry is already in a restored journal,
        /// so a load cannot show an already-read card as new.
        /// </summary>
        public static void RefreshAllFromJournal()
        {
            JournalService journal = Object.FindAnyObjectByType<JournalService>();
            if (journal == null) return;
            LoreInspectable[] objects = Object.FindObjectsByType<LoreInspectable>();
            for (int i = 0; i < objects.Length; i++)
            {
                LoreInspectable lore = objects[i];
                if (lore != null && journal.Has(lore.loreId))
                    lore.Available = false;
            }
        }

        public void ConfigureLore(string id, string loreTitle, string body,
            string missionEvent = null)
        {
            loreId = id;
            title = loreTitle;
            detail = body;
            objectiveEvent = missionEvent ?? "";
            Configure(loreTitle, "Read", 2.5f, 0f, 2);
        }
    }
}

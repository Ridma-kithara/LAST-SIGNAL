using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// A power cable that can be spliced once. Splicing consumes a splice kit
    /// from the pack and wears the multitool; both costs are paid only after
    /// every precondition has passed. The repaired state lives in the campaign
    /// world flags so the Phase 6 save controller restores it without a schema
    /// change. The official Phase 3 wrapper keeps its visual and provenance;
    /// this component replaces the event-only SimpleInteractable on playable
    /// instances.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpliceableCable : InteractableBase
    {
        [Header("Identity")]
        [SerializeField] private string cableId = "camp_cable";
        [SerializeField] private string spliceFlag = "b3.cable.camp.spliced";

        [Header("Cost")]
        [SerializeField] private string requiredItemId = "splice_kit";
        [SerializeField, Min(0f)] private float conditionCost = 8f;

        [Header("State")]
        [SerializeField] private bool splicedLocally;
        [SerializeField] private string lastRefusal = "";

        private CampaignStateService campaign;

        public string CableId => cableId;
        public string SpliceFlag => spliceFlag;
        public string RequiredItemId => requiredItemId;
        public float ConditionCost => conditionCost;
        public string LastRefusal => lastRefusal;

        /// <summary>
        /// Resolves the campaign flag when a campaign service exists. The local
        /// flag is the edit-mode/test fallback and never overrides a restored
        /// campaign flag.
        /// </summary>
        public bool IsSpliced
        {
            get
            {
                if (campaign == null) campaign = FindCampaign();
                if (campaign != null && !string.IsNullOrEmpty(spliceFlag))
                    return campaign.HasWorldFlag(spliceFlag);
                return splicedLocally;
            }
        }

        private void OnEnable()
        {
            campaign = FindCampaign();
            RefreshAvailability();
        }

        private void Update()
        {
            RefreshAvailability();
        }

        public override InteractionPrompt GetPrompt()
        {
            return IsSpliced
                ? new InteractionPrompt(TargetName, "Spliced", 0f)
                : base.GetPrompt();
        }

        public override bool CanInteract(GameObject interactor)
        {
            return base.CanInteract(interactor) && !IsSpliced;
        }

        protected override void OnInteract(GameObject interactor)
        {
            lastRefusal = "";
            if (IsSpliced) return;

            PlayerInventory inventory = interactor != null
                ? interactor.GetComponentInParent<PlayerInventory>()
                : null;
            if (inventory == null)
            {
                Refuse("No pack is available to carry a splice kit.");
                return;
            }

            MultitoolService tool = interactor.GetComponentInParent<MultitoolService>();
            if (tool == null || !tool.Owned)
            {
                Refuse("A multitool is needed to splice this cable.");
                return;
            }

            if (tool.Condition <= 0f)
            {
                Refuse("The multitool is broken. Repair it before splicing.");
                return;
            }

            if (!inventory.Has(requiredItemId, 1))
            {
                Refuse("A splice kit is required to repair this cable.");
                return;
            }

            // Every cost is paid only after the full validation above, so a
            // refused splice can never consume a kit or wear the tool.
            if (!inventory.TryRemove(requiredItemId, 1))
            {
                Refuse("The splice kit could not be taken from the pack.");
                return;
            }

            tool.AddWear(conditionCost);
            splicedLocally = true;

            if (campaign == null) campaign = FindCampaign();
            if (campaign != null && !string.IsNullOrEmpty(spliceFlag))
                campaign.SetWorldFlag(spliceFlag);

            Available = false;
            GameNotifications.Show("Cable spliced. Splice kit consumed; multitool condition -" +
                                   conditionCost.ToString("F0") + ".");

            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions != null) missions.NotifyEvent("b3:cable:" + cableId);

            Phase6SaveController save = Object.FindAnyObjectByType<Phase6SaveController>();
            if (save != null) save.RequestAutoSave();
        }

        private void Refuse(string message)
        {
            lastRefusal = message;
            GameNotifications.Show(message);
        }

        private void RefreshAvailability()
        {
            bool spliced = IsSpliced;
            if (Available == spliced) Available = !spliced;
        }

        /// <summary>Editor/test setup; does not mutate the prefab or content asset.</summary>
        public void ConfigureCable(string id, string displayName, string flag,
            float range, float cost)
        {
            cableId = string.IsNullOrEmpty(id) ? "camp_cable" : id;
            spliceFlag = flag ?? "";
            conditionCost = Mathf.Max(0f, cost);
            Configure(string.IsNullOrEmpty(displayName) ? "cable" : displayName,
                "Splice", range, 0f, 5);
            splicedLocally = false;
            lastRefusal = "";
            RefreshAvailability();
        }

        public void ConfigureForTests(string id, string flag, float cost = 8f)
        {
            ConfigureCable(id, "cable", flag, 2.5f, cost);
        }

        public void MarkSplicedForTests()
        {
            splicedLocally = true;
            Available = false;
        }

        private static CampaignStateService FindCampaign()
        {
            return Object.FindAnyObjectByType<CampaignStateService>();
        }
    }
}

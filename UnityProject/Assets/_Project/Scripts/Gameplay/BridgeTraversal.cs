using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Weight-tested crossing for the official stream bridge. A trigger volume
    /// spanning the deck reports the player's carried weight when they step on.
    /// A load at or below the limit crosses and sets a campaign flag; a heavier
    /// load is refused with visible feedback and is never recorded as crossed.
    /// The bridge collider itself is untouched, so traversal stays physical.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BridgeTraversal : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string bridgeId = "stream_bridge";
        [SerializeField] private string crossedFlag = "b3.bridge.stream.crossed";

        [Header("Load")]
        [SerializeField, Min(1f)] private float maximumLoad = 35f;
        [SerializeField] private Collider crossingTrigger;

        [Header("State")]
        [SerializeField] private bool crossedLocally;

        public string BridgeId => bridgeId;
        public string CrossedFlag => crossedFlag;
        public float MaximumLoad => maximumLoad;
        public Collider CrossingTrigger => crossingTrigger;
        public int Crossings { get; private set; }
        public int Refusals { get; private set; }
        public float LastCrossingWeight { get; private set; }
        public float LastRefusalWeight { get; private set; }

        /// <summary>
        /// True once a legal crossing has happened. The campaign flag is the
        /// persistent record; the local flag is the edit-mode/test fallback.
        /// </summary>
        public bool HasCrossed
        {
            get
            {
                CampaignStateService campaign = FindCampaign();
                if (campaign != null && !string.IsNullOrEmpty(crossedFlag))
                    return campaign.HasWorldFlag(crossedFlag);
                return crossedLocally;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other == null) return;
            if (other.isTrigger) return;

            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = other.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;

            TryCross(inventory);
        }

        /// <summary>
        /// Evaluates one crossing attempt. Returns true only when the carried
        /// load is within the limit; the result is mirrored into the campaign
        /// flag so a save keeps the bridge crossed.
        /// </summary>
        public bool TryCross(PlayerInventory inventory)
        {
            float weight = inventory != null ? inventory.Weight : 0f;
            if (weight > maximumLoad)
            {
                Refusals++;
                LastRefusalWeight = weight;
                GameNotifications.Show("The bridge flexes under " + weight.ToString("F1") +
                                       " kg. Leave something behind before crossing.");
                return false;
            }

            Crossings++;
            LastCrossingWeight = weight;
            crossedLocally = true;

            CampaignStateService campaign = FindCampaign();
            if (campaign != null && !string.IsNullOrEmpty(crossedFlag))
                campaign.SetWorldFlag(crossedFlag);

            GameNotifications.Show("Bridge deck holds at " + weight.ToString("F1") + " kg.");

            MissionService missions = Object.FindAnyObjectByType<MissionService>();
            if (missions != null) missions.NotifyEvent("b3:bridge:" + bridgeId);

            Phase6SaveController save = Object.FindAnyObjectByType<Phase6SaveController>();
            if (save != null) save.RequestAutoSave();
            return true;
        }

        /// <summary>Editor setup for the authored bridge instance.</summary>
        public void ConfigureBridge(string id, string flag, float limit, Collider trigger)
        {
            bridgeId = string.IsNullOrEmpty(id) ? "stream_bridge" : id;
            crossedFlag = flag ?? "";
            maximumLoad = Mathf.Max(1f, limit);
            crossingTrigger = trigger;
            crossedLocally = false;
        }

        public void ConfigureForTests(string id, string flag, float limit)
        {
            ConfigureBridge(id, flag, limit, null);
        }

        public void MarkCrossedForTests()
        {
            crossedLocally = true;
        }

        private static CampaignStateService FindCampaign()
        {
            return Object.FindAnyObjectByType<CampaignStateService>();
        }
    }
}

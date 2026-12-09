using System;
using System.Collections.Generic;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Interaction
{
    [Serializable]
    public sealed class CrateLootEntry
    {
        public string itemId = "";
        [Min(1)] public int amount = 1;
    }

    /// <summary>
    /// A one-shot searchable crate. The official Phase 3 wrapper already owns
    /// the visual, collider and prompt data; this component replaces the
    /// event-only SimpleInteractable on playable instances with real loot and a
    /// persistent campaign flag, so a searched crate stays searched across a
    /// save/load without mutating the prefab or the content asset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SearchableCrate : InteractableBase
    {
        [Header("Identity")]
        [SerializeField] private string crateId = "camp_crate";
        [SerializeField] private string searchFlag = "b3.crate.camp.searched";

        [Header("Loot")]
        [SerializeField] private List<CrateLootEntry> loot = new List<CrateLootEntry>();

        [Header("State")]
        [SerializeField] private bool searchedLocally;
        [SerializeField] private string lastSearchSummary = "";

        private CampaignStateService campaign;

        public string CrateId => crateId;
        public string SearchFlag => searchFlag;
        public IReadOnlyList<CrateLootEntry> Loot => loot;
        public string LastSearchSummary => lastSearchSummary;

        /// <summary>
        /// Resolves the persistent flag when a campaign service exists. The
        /// local flag is the edit-mode/test fallback and never overrides a
        /// restored campaign flag.
        /// </summary>
        public bool IsSearched
        {
            get
            {
                if (campaign == null) campaign = FindCampaign();
                if (campaign != null && !string.IsNullOrEmpty(searchFlag))
                    return campaign.HasWorldFlag(searchFlag);
                return searchedLocally;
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
            return IsSearched
                ? new InteractionPrompt(TargetName, "Searched", 0f)
                : base.GetPrompt();
        }

        public override bool CanInteract(GameObject interactor)
        {
            return base.CanInteract(interactor) && !IsSearched;
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (IsSearched) return;

            PlayerInventory inventory = interactor != null
                ? interactor.GetComponentInParent<PlayerInventory>()
                : null;
            if (inventory == null)
            {
                GameNotifications.Show("No pack is available to search into.");
                return;
            }

            // Validate the whole haul before granting any of it. A one-shot
            // crate must never be marked searched after handing over only part
            // of its contents, so a full pack is a clean refusal instead.
            var recovered = new List<string>();
            var valid = new List<CrateLootEntry>();
            for (int i = 0; i < loot.Count; i++)
            {
                CrateLootEntry entry = loot[i];
                if (entry == null || string.IsNullOrEmpty(entry.itemId) || entry.amount <= 0)
                    continue;
                if (!inventory.CanAdd(entry.itemId, entry.amount))
                {
                    GameNotifications.Show(
                        "Make room in the pack; the crate holds more than you can carry.");
                    return;
                }
                valid.Add(entry);
            }

            if (valid.Count == 0)
            {
                GameNotifications.Show("The crate holds nothing the pack can take.");
                return;
            }

            for (int i = 0; i < valid.Count; i++)
            {
                CrateLootEntry entry = valid[i];
                if (!inventory.TryAdd(entry.itemId, entry.amount)) continue;

                ItemDefinition item = Phase6Content.GetItem(entry.itemId);
                string label = item != null ? item.displayName : entry.itemId;
                recovered.Add(label + (entry.amount > 1 ? " x" + entry.amount : ""));
            }

            if (recovered.Count == 0)
            {
                GameNotifications.Show("The crate holds nothing the pack can take.");
                return;
            }

            searchedLocally = true;
            if (campaign == null) campaign = FindCampaign();
            if (campaign != null && !string.IsNullOrEmpty(searchFlag))
                campaign.SetWorldFlag(searchFlag);

            lastSearchSummary = "Crate searched: " + string.Join(", ", recovered) + ".";
            GameNotifications.Show(lastSearchSummary);
            Available = false;

            MissionService missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
            if (missions != null) missions.NotifyEvent("b3:crate:" + crateId);
        }

        /// <summary>Editor/test setup. The loot list is copied, not aliased.</summary>
        public void ConfigureCrate(string id, string displayName, string flag,
            float range, IEnumerable<CrateLootEntry> entries)
        {
            crateId = string.IsNullOrEmpty(id) ? "camp_crate" : id;
            searchFlag = flag ?? "";
            Configure(string.IsNullOrEmpty(displayName) ? "crate" : displayName,
                "Search", range, 1.2f, 10);
            loot.Clear();
            if (entries != null)
            {
                foreach (CrateLootEntry entry in entries)
                {
                    if (entry == null || string.IsNullOrEmpty(entry.itemId)) continue;
                    loot.Add(new CrateLootEntry
                    {
                        itemId = entry.itemId,
                        amount = Mathf.Max(1, entry.amount)
                    });
                }
            }
            searchedLocally = false;
            lastSearchSummary = "";
            RefreshAvailability();
        }

        public void ConfigureForTests(string id, string flag, params string[] itemIds)
        {
            var entries = new List<CrateLootEntry>();
            if (itemIds != null)
            {
                for (int i = 0; i < itemIds.Length; i++)
                    if (!string.IsNullOrEmpty(itemIds[i]))
                        entries.Add(new CrateLootEntry { itemId = itemIds[i], amount = 1 });
            }
            ConfigureCrate(id, "crate", flag, 2.5f, entries);
        }

        /// <summary>For a deterministic test of an already-searched crate.</summary>
        public void MarkSearchedForTests()
        {
            searchedLocally = true;
            Available = false;
        }

        private void RefreshAvailability()
        {
            bool searched = IsSearched;
            if (Available == searched) Available = !searched;
        }

        private static CampaignStateService FindCampaign()
        {
            return UnityEngine.Object.FindAnyObjectByType<CampaignStateService>();
        }
    }
}

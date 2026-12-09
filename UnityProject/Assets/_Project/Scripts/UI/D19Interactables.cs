using System;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Data;
using LastSignal.Interaction;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>Fires a mission event once when the player enters a world volume.</summary>
    [DisallowMultipleComponent]
    public sealed class MissionTriggerVolume : MonoBehaviour
    {
        private string eventKey = "";
        private bool once = true;
        private bool fired;
        private float rearmAfter;
        private string requiredMission = "";

        public string EventKey => eventKey;
        public bool HasFired => fired;

        public void Configure(string key, float radius, bool fireOnce = true)
        {
            eventKey = key ?? "";
            once = fireOnce;
            var sphere = gameObject.GetComponent<SphereCollider>();
            if (sphere == null) sphere = gameObject.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = Mathf.Max(0.5f, radius);
            sphere.center = new Vector3(0f, 1f, 0f);
        }

        /// <summary>Only fires while this mission is active; early crossings do not
        /// consume the beat.</summary>
        public void RequireMission(string missionId)
        {
            requiredMission = missionId ?? "";
        }

        private bool MissionIsActive()
        {
            if (string.IsNullOrEmpty(requiredMission)) return true;
            MissionService missions = FindAnyObjectByType<MissionService>();
            return missions != null && missions.ActiveMissionId == requiredMission;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (fired && once) return;
            if (!MissionIsActive()) return;
            if (other == null || other.isTrigger) return;
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = other.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;
            Fire();
        }

        private void Fire()
        {
            if (fired && once) return;
            if (!MissionIsActive()) return;
            fired = true;
            MissionService missions = FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(eventKey))
                missions.NotifyEvent(eventKey);
        }

        /// <summary>Test hook that runs the same path as a player entering the volume.</summary>
        public bool TriggerForTest()
        {
            if (fired && once) return false;
            Fire();
            return true;
        }
    }

    /// <summary>
    /// A repair/assembly station that consumes canonical components, writes a
    /// persistent flag and reports a mission event. The broken and repaired
    /// visuals are swapped in place; loading a save reads the flag and shows the
    /// repaired state without consuming components twice.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MissionRepairInteractable : InteractableBase
    {
        private sealed class Requirement
        {
            public string itemId;
            public int amount;
        }

        private readonly List<Requirement> requirements = new List<Requirement>();
        private string eventKey = "";
        private string repairedFlag = "";
        private string requiredFlag = "";
        private string requiredMission = "";
        private GameObject brokenVisual;
        private GameObject repairedVisual;
        private bool repaired;

        public bool IsRepaired => repaired;
        public string EventKey => eventKey;

        public void ConfigureRepair(string displayName, string verb, string missionEvent,
            string flag, GameObject broken, GameObject fixedState)
        {
            eventKey = missionEvent ?? "";
            repairedFlag = flag ?? "";
            brokenVisual = broken;
            repairedVisual = fixedState;
            Configure(displayName, verb, 2.8f, 0f, 3);
        }

        /// <summary>Gates the repair behind an earlier camp/relay step.</summary>
        public void RequireWorldFlag(string flag)
        {
            requiredFlag = flag ?? "";
        }

        /// <summary>Only interactable while this mission is active, so an early
        /// repair cannot consume the beat before its mission begins.</summary>
        public void RequireMission(string missionId)
        {
            requiredMission = missionId ?? "";
        }

        public void Require(string itemId, int amount)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0) return;
            requirements.Add(new Requirement { itemId = itemId, amount = amount });
        }

        private void Start()
        {
            CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign != null && !string.IsNullOrEmpty(repairedFlag) &&
                campaign.HasWorldFlag(repairedFlag))
                ApplyRepaired();
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (repaired) return false;
            if (!MissionActive()) return false;
            if (!string.IsNullOrEmpty(requiredFlag))
            {
                CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
                if (campaign == null || !campaign.HasWorldFlag(requiredFlag)) return false;
            }
            return base.CanInteract(interactor);
        }

        private bool MissionActive()
        {
            if (string.IsNullOrEmpty(requiredMission)) return true;
            MissionService missions = FindAnyObjectByType<MissionService>();
            return missions != null && missions.ActiveMissionId == requiredMission;
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (repaired) return;
            PlayerInventory inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = interactor.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;

            for (int i = 0; i < requirements.Count; i++)
            {
                Requirement requirement = requirements[i];
                if (!inventory.Has(requirement.itemId, requirement.amount))
                {
                    ItemDefinition item = Phase6Content.GetItem(requirement.itemId);
                    GameNotifications.Show("Need " + requirement.amount + " x " +
                        (item != null ? item.displayName : requirement.itemId) + ".");
                    return;
                }
            }

            for (int i = 0; i < requirements.Count; i++)
            {
                Requirement requirement = requirements[i];
                inventory.TryRemove(requirement.itemId, requirement.amount);
            }

            CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
            campaign?.SetWorldFlag(repairedFlag);
            ApplyRepaired();

            MissionService missions = FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(eventKey))
                missions.NotifyEvent(eventKey);

            AudioCue.Foley("Interact", 0.8f);
            AudioCue.Ui("Confirm");
            GameNotifications.Show("Repaired " + TargetName + ".");
        }

        private void ApplyRepaired()
        {
            repaired = true;
            if (brokenVisual != null) brokenVisual.SetActive(false);
            if (repairedVisual != null) repairedVisual.SetActive(true);
            Available = false;
        }

        /// <summary>Test helper that skips components but exercises the repaired state.</summary>
        public void MarkRepairedForTests()
        {
            ApplyRepaired();
        }
    }

    /// <summary>
    /// A named story NPC. It can require a carried item (medicine delivery),
    /// consume it, and report a mission event when its dialogue completes.
    /// Dialogue text comes from <see cref="CampaignDialogueLibrary"/> and is
    /// transcribed from Story Bible v1.5.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MissionNpc : InteractableBase
    {
        private string npcId = "";
        private string npcName = "";
        private string requiredItem = "";
        private bool consumeRequired;
        private string completedEvent = "";
        private string completedFlag = "";
        private string requiredMission = "";
        private bool completed;

        public string NpcId => npcId;
        public string NpcName => npcName;
        public bool HasCompleted => completed;

        public void ConfigureNpc(string id, string displayName, string verb = "Talk")
        {
            npcId = id ?? "";
            npcName = string.IsNullOrEmpty(displayName) ? id : displayName;
            Configure(npcName, verb, 2.8f, 0f, 4);
        }

        /// <summary>Only starts the mission conversation while this mission is active.</summary>
        public void RequireMission(string missionId)
        {
            requiredMission = missionId ?? "";
        }

        public void RequireItem(string itemId, bool consume, string eventKey,
            string flag)
        {
            requiredItem = itemId ?? "";
            consumeRequired = consume;
            completedEvent = eventKey ?? "";
            completedFlag = flag ?? "";
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (completed) return false;
            if (!string.IsNullOrEmpty(requiredMission))
            {
                MissionService missions = FindAnyObjectByType<MissionService>();
                if (missions == null || missions.ActiveMissionId != requiredMission)
                    return false;
            }
            return base.CanInteract(interactor);
        }

        protected override void OnInteract(GameObject interactor)
        {
            PlayerInventory inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = interactor.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;

            if (!string.IsNullOrEmpty(requiredItem) && !inventory.Has(requiredItem))
            {
                ItemDefinition item = Phase6Content.GetItem(requiredItem);
                GameNotifications.Show(npcName + " needs " +
                    (item != null ? item.displayName : requiredItem) + ".");
                return;
            }

            DialogueGraph graph = CampaignDialogueLibrary.ForNpc(npcId);
            DialogueRunner runner = DialogueRunner.Instance;
            if (runner != null && graph != null && !runner.IsActive)
            {
                Action<DialogueGraph> finished = null;
                finished = completedGraph =>
                {
                    runner.Finished -= finished;
                    Complete(inventory);
                };
                runner.Finished += finished;
                runner.Play(graph, CampaignDialogueLibrary.EntryFor(npcId));
                return;
            }

            Complete(inventory);
        }

        private void Complete(PlayerInventory inventory)
        {
            if (completed) return;
            completed = true;
            Available = false;
            if (!string.IsNullOrEmpty(requiredItem) && consumeRequired)
                inventory?.TryRemove(requiredItem, 1);

            CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
            campaign?.SetNpcState(npcId, "met");
            campaign?.SetWorldFlag(completedFlag);
            MissionService missions = FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(completedEvent))
                missions.NotifyEvent(completedEvent);
            GameNotifications.Show("Spoke with " + npcName + ".");
        }
    }

    /// <summary>Reads the shelter carving and the camp missing-wall photographs.</summary>
    [DisallowMultipleComponent]
    public sealed class MissionLoreObject : InteractableBase
    {
        private string loreId = "";
        private string loreTitle = "";
        private string loreBody = "";
        private string eventKey = "";
        private string requiredMission = "";
        private bool read;

        public bool HasBeenRead => read;

        public void ConfigureLore(string id, string title, string body, string missionEvent)
        {
            loreId = id ?? "";
            loreTitle = title ?? "";
            loreBody = body ?? "";
            eventKey = missionEvent ?? "";
            Configure(loreTitle, "Read", 2.5f, 0f, 2);
        }

        public void RequireMission(string missionId)
        {
            requiredMission = missionId ?? "";
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (read) return false;
            if (!string.IsNullOrEmpty(requiredMission))
            {
                MissionService missions = FindAnyObjectByType<MissionService>();
                if (missions == null || missions.ActiveMissionId != requiredMission)
                    return false;
            }
            return base.CanInteract(interactor);
        }

        protected override void OnInteract(GameObject interactor)
        {
            read = true;
            Available = false;
            JournalService journal = FindAnyObjectByType<JournalService>();
            journal?.DiscoverLore(loreId, loreTitle, loreBody);
            MissionService missions = FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(eventKey))
                missions.NotifyEvent(eventKey);
            AudioCue.Foley("Interact", 0.7f);
            GameNotifications.Show("Recorded: " + loreTitle + ".");
        }
    }

    /// <summary>Reports food/water acquisition to the active mission exactly once per item type.</summary>
    [DisallowMultipleComponent]
    public sealed class MissionSupplyObserver : MonoBehaviour
    {
        private IDisposable addedSubscription;
        private IDisposable startedSubscription;
        private readonly HashSet<string> reported = new HashSet<string>();

        private static readonly string[] Water = { "water" };
        private static readonly string[] Food =
            { "shellfish", "edible_roots", "fruit", "ration", "cooked_fish" };

        private void OnEnable()
        {
            addedSubscription = GameEventBus.Subscribe<ItemAddedEvent>(OnItemAdded);
            startedSubscription = GameEventBus.Subscribe<MissionStartedEvent>(
                OnMissionStarted);
        }

        private void OnDisable()
        {
            addedSubscription?.Dispose();
            addedSubscription = null;
            startedSubscription?.Dispose();
            startedSubscription = null;
        }

        private void OnMissionStarted(MissionStartedEvent evt)
        {
            // A player can gather water and food before M3 begins. StartMission
            // scans Item objectives but not event objectives, so rescan the pack
            // and re-report once for the new mission.
            reported.Clear();
            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();
            if (inventory == null) return;
            if (HasAny(inventory, Water) && reported.Add("water"))
                Notify("water_secured", "Drinking water secured.");
            if (HasAny(inventory, Food) && reported.Add("food"))
                Notify("food_secured", "Food secured.");
        }

        private static bool HasAny(PlayerInventory inventory, string[] values)
        {
            for (int i = 0; i < values.Length; i++)
                if (inventory.Has(values[i])) return true;
            return false;
        }

        private void OnItemAdded(ItemAddedEvent evt)
        {
            if (Contains(Water, evt.ItemId) && reported.Add("water"))
                Notify("water_secured", "Drinking water secured.");
            if (Contains(Food, evt.ItemId) && reported.Add("food"))
                Notify("food_secured", "Food secured.");
        }

        private static bool Contains(string[] values, string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            for (int i = 0; i < values.Length; i++)
                if (values[i] == value) return true;
            return false;
        }

        private void Notify(string key, string message)
        {
            MissionService missions = FindAnyObjectByType<MissionService>();
            missions?.NotifyEvent(key);
            GameNotifications.Show(message);
        }
    }
}

using System;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class MissionSnapshot
    {
        public string activeMissionId = "";
        public List<string> completedMissions = new List<string>();
        public List<string> unlockedMissions = new List<string>();
        public List<string> completedObjectives = new List<string>();
        public List<string> firedTriggers = new List<string>();
    }

    /// <summary>
    /// Mission runtime for the Phase 6 slice, now driven entirely by the
    /// Phase 7A ScriptableObject catalogue. The service owns per-playthrough
    /// state only; it never writes completion flags into a mission or objective
    /// asset. M1/M2 are playable, M3-M6 are authored and locked because their
    /// set pieces remain outside this southern slice.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MissionService : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerSurvival survival;
        [SerializeField] private Transform player;
        [SerializeField] private Phase7AContentCatalog contentCatalog;
        [SerializeField] private CampaignStateService campaign;
        [SerializeField] private string activeMissionId = "";
        [SerializeField] private List<string> completedMissions = new List<string>();
        [SerializeField] private List<string> unlockedMissions = new List<string>();
        [SerializeField] private List<string> completedObjectives = new List<string>();
        [SerializeField] private List<string> firedTriggers = new List<string>();

        private readonly List<MissionDefinition> definitions = new List<MissionDefinition>();
        private MissionDefinition active;
        private float beachTimer;
        private bool subscribed;

        public event Action Changed;
        public event Action<MissionDefinition> MissionStarted;
        public event Action<MissionDefinition> MissionCompleted;
        public event Action<ObjectiveDefinition> ObjectiveChanged;

        public MissionDefinition Active => active;
        public string ActiveMissionId => activeMissionId;
        public IReadOnlyList<string> CompletedMissions => completedMissions;
        public IReadOnlyList<string> UnlockedMissions => unlockedMissions;
        public IReadOnlyList<MissionDefinition> Definitions => definitions;
        public Phase7AContentCatalog ContentCatalog => contentCatalog;
        public string StartupMissionId =>
            contentCatalog != null ? contentCatalog.startupMissionId : "";
        public bool IsStartupMissionComplete =>
            !string.IsNullOrEmpty(StartupMissionId) &&
            completedMissions.Contains(StartupMissionId);
        // Compatibility alias used by the Phase 6 save/validation code.
        public bool IsM1Complete => IsStartupMissionComplete;

        private void Awake()
        {
            LoadCatalog();
            BuildDefinitions();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (survival == null) survival = GetComponent<PlayerSurvival>();
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            if (campaign == null) campaign = FindAnyObjectByType<CampaignStateService>();
            EnsureSubscribed();
        }

        private void OnEnable()
        {
            EnsureSubscribed();
        }

        private void OnDisable()
        {
            if (!subscribed) return;
            GameEventBus.Unsubscribe<ItemAddedEvent>(OnItemAdded);
            GameEventBus.Unsubscribe<PlayerBandagedEvent>(OnBandaged);
            subscribed = false;
        }

        private void EnsureSubscribed()
        {
            if (subscribed) return;
            GameEventBus.Subscribe<ItemAddedEvent>(OnItemAdded);
            GameEventBus.Subscribe<PlayerBandagedEvent>(OnBandaged);
            subscribed = true;
        }

        private void Start()
        {
            if (string.IsNullOrEmpty(activeMissionId))
                StartDefaultMission();
            else
                active = FindDefinition(activeMissionId);
            Changed?.Invoke();
        }

        private void Update()
        {
            if (active == null || player == null) return;

            bool needsBeach = false;
            for (int i = 0; i < active.objectives.Count; i++)
            {
                ObjectiveDefinition objective = active.objectives[i];
                if (objective == null || IsObjectiveComplete(active.id, objective.id))
                    continue;
                if (objective.type == ObjectiveType.Location &&
                    objective.target == "beach")
                {
                    needsBeach = true;
                    break;
                }
            }
            if (!needsBeach) return;

            // "Reach the beach" is a place test, not a timer. The spawn shelf is
            // the canonical beach; walking onto any dry southern shore counts,
            // but standing at the relay does not.
            Vector3 point = player.position;
            bool onBeach = point.z < -70f && IslandLayout.Height(point.x, point.z) > -0.1f &&
                           point.y < 6f;
            beachTimer = onBeach ? beachTimer + Time.deltaTime : 0f;
            if (beachTimer > 0.8f) NotifyEvent("beach");
        }

        private void OnItemAdded(ItemAddedEvent evt)
        {
            NotifyItem(evt.ItemId);
        }

        private void OnBandaged(PlayerBandagedEvent evt)
        {
            NotifyEvent("bandaged");
        }

        public bool StartDefaultMission()
        {
            return !string.IsNullOrEmpty(StartupMissionId) &&
                   StartMission(StartupMissionId);
        }

        public bool StartMission(string missionId)
        {
            if (definitions.Count == 0) BuildDefinitions();
            MissionDefinition definition = FindDefinition(missionId);
            if (definition == null || !definition.playable) return false;
            if (!string.IsNullOrEmpty(activeMissionId) && activeMissionId != missionId &&
                !completedMissions.Contains(activeMissionId))
                return false;
            if (!definition.startUnlocked && !unlockedMissions.Contains(missionId) &&
                !completedMissions.Contains(missionId))
                return false;

            active = definition;
            activeMissionId = missionId;
            if (!unlockedMissions.Contains(missionId)) unlockedMissions.Add(missionId);

            // Items already in the pack must count when a mission starts. A
            // player can recover Tidewatch before finishing M1, so waiting for
            // a new ItemAdded event would strand the objective.
            if (inventory != null && definition.objectives != null)
            {
                for (int i = 0; i < definition.objectives.Count; i++)
                {
                    if (active != definition) break;
                    ObjectiveDefinition objective = definition.objectives[i];
                    if (objective == null || objective.type != ObjectiveType.Item) continue;
                    if (!IsObjectiveComplete(definition.id, objective.id) &&
                        inventory.Has(objective.target))
                        Complete(objective);
                }
            }
            MissionStarted?.Invoke(definition);
            GameEventBus.Publish(new MissionStartedEvent(definition.id, definition.title));
            GameNotifications.Show("Mission: " + definition.title + ".");
            Changed?.Invoke();
            return true;
        }

        public void NotifyItem(string itemId)
        {
            if (active == null || string.IsNullOrEmpty(itemId)) return;
            MissionDefinition definition = active;
            for (int i = 0; i < definition.objectives.Count; i++)
            {
                if (active != definition) break;
                ObjectiveDefinition objective = definition.objectives[i];
                if (objective == null || IsObjectiveComplete(definition.id, objective.id))
                    continue;
                if (objective.type == ObjectiveType.Item &&
                    objective.target == itemId)
                    Complete(objective);
            }
            EvaluateTriggers(MissionTriggerType.OnItem, itemId);
        }

        /// <summary>Reports a gameplay event. Event keys are prefixes, so
        /// "shelter" matches "shelter:the dune shelter".</summary>
        public void NotifyEvent(string eventKey)
        {
            Notify(MissionTriggerType.OnFlag, eventKey);
        }

        public void NotifyInteract(string interactableId)
        {
            Notify(MissionTriggerType.OnInteract, interactableId);
        }

        public void NotifyDialogue(string dialogueKey)
        {
            Notify(MissionTriggerType.OnDialogue, dialogueKey);
        }

        public void NotifyCombat(string encounterId)
        {
            Notify(MissionTriggerType.OnCombat, encounterId);
        }

        public void NotifyEnter(string regionId)
        {
            Notify(MissionTriggerType.OnEnter, regionId);
        }

        private void Notify(MissionTriggerType type, string key)
        {
            if (active == null || string.IsNullOrEmpty(key)) return;
            MissionDefinition definition = active;
            for (int i = 0; i < definition.objectives.Count; i++)
            {
                if (active != definition) break;
                ObjectiveDefinition objective = definition.objectives[i];
                if (objective == null || IsObjectiveComplete(definition.id, objective.id))
                    continue;
                if (!MatchesType(objective.type, type)) continue;
                if (Matches(objective.target, key)) Complete(objective);
            }
            EvaluateTriggers(type, key);
        }

        private static bool MatchesType(ObjectiveType objectiveType, MissionTriggerType type)
        {
            switch (type)
            {
                case MissionTriggerType.OnItem:
                    return objectiveType == ObjectiveType.Item;
                case MissionTriggerType.OnInteract:
                    return objectiveType == ObjectiveType.Interact;
                case MissionTriggerType.OnDialogue:
                    return objectiveType == ObjectiveType.Dialogue;
                case MissionTriggerType.OnCombat:
                    return objectiveType == ObjectiveType.Combat;
                case MissionTriggerType.OnEnter:
                    return objectiveType == ObjectiveType.Location;
                case MissionTriggerType.OnFlag:
                    // The Phase 6 slice reports place beats through NotifyEvent
                    // ("beach", "wreck:cargo"). Location objectives stay a
                    // distinct schema type, but the legacy event path still
                    // satisfies them; NotifyEnter remains the region entry path.
                    return objectiveType == ObjectiveType.Event ||
                           objectiveType == ObjectiveType.Flag ||
                           objectiveType == ObjectiveType.Location;
                default:
                    return false;
            }
        }

        private static bool Matches(string expected, string actual)
        {
            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(actual)) return false;
            return actual == expected || actual.StartsWith(expected + ":", StringComparison.Ordinal) ||
                   expected == actual;
        }

        private void Complete(ObjectiveDefinition objective)
        {
            if (active == null || objective == null) return;
            string key = active.id + ":" + objective.id;
            if (!completedObjectives.Contains(key)) completedObjectives.Add(key);
            GameNotifications.Show((objective.optional ? "Optional: " : "Objective: ") +
                                   objective.text);
            GameEventBus.Publish(new ObjectiveCompletedEvent(active.id, objective.id,
                objective.optional));
            ObjectiveChanged?.Invoke(objective);
            TryCompleteMission();
            Changed?.Invoke();
        }

        private void TryCompleteMission()
        {
            if (active == null) return;
            bool allPrimary = true;
            for (int i = 0; i < active.objectives.Count; i++)
            {
                ObjectiveDefinition objective = active.objectives[i];
                if (objective == null || objective.optional) continue;
                if (!IsObjectiveComplete(active.id, objective.id))
                {
                    allPrimary = false;
                    break;
                }
            }
            if (!allPrimary) return;

            MissionDefinition completed = active;
            if (!completedMissions.Contains(completed.id)) completedMissions.Add(completed.id);
            MissionCompleted?.Invoke(completed);
            GameEventBus.Publish(new MissionCompletedEvent(completed.id, completed.title));
            GameNotifications.Show("Mission complete: " + completed.title + ".");
            ApplyRewards(completed);

            string nextMission = completed.autoStartMissionId;
            active = null;
            activeMissionId = "";
            if (!string.IsNullOrEmpty(nextMission))
            {
                if (!unlockedMissions.Contains(nextMission))
                    unlockedMissions.Add(nextMission);
                StartMission(nextMission);
            }
            Changed?.Invoke();
        }

        private void ApplyRewards(MissionDefinition mission)
        {
            if (mission.rewards == null) return;
            for (int i = 0; i < mission.rewards.Count; i++)
            {
                MissionRewardDefinition reward = mission.rewards[i];
                if (reward == null) continue;
                if (!string.IsNullOrEmpty(reward.itemId) && inventory != null)
                    inventory.TryAdd(reward.itemId, Mathf.Max(1, reward.amount));
                if (!string.IsNullOrEmpty(reward.flag) && campaign != null)
                    campaign.SetWorldFlag(reward.flag);
                if (reward.trustDelta != 0 && !string.IsNullOrEmpty(reward.factionId) &&
                    campaign != null)
                    campaign.AddTrust(reward.factionId, reward.trustDelta);
                if (!string.IsNullOrEmpty(reward.unlockMissionId) &&
                    !unlockedMissions.Contains(reward.unlockMissionId))
                    unlockedMissions.Add(reward.unlockMissionId);
            }
        }

        private void EvaluateTriggers(MissionTriggerType type, string key)
        {
            if (active == null || active.triggers == null) return;
            MissionDefinition definition = active;
            for (int i = 0; i < definition.triggers.Count; i++)
            {
                MissionTriggerDefinition trigger = definition.triggers[i];
                if (trigger == null || trigger.type != type) continue;
                if (!Matches(trigger.target, key)) continue;
                string firedKey = definition.id + ":" + trigger.id;
                if (!trigger.repeatable && firedTriggers.Contains(firedKey)) continue;
                if (!firedTriggers.Contains(firedKey)) firedTriggers.Add(firedKey);
                ApplyTrigger(definition, trigger);
                if (active != definition) break;
            }
        }

        private void ApplyTrigger(MissionDefinition definition,
            MissionTriggerDefinition trigger)
        {
            switch (trigger.effect)
            {
                case MissionTriggerEffect.CompleteObjective:
                    if (definition.objectives != null)
                    {
                        for (int i = 0; i < definition.objectives.Count; i++)
                        {
                            ObjectiveDefinition objective = definition.objectives[i];
                            if (objective != null && objective.id == trigger.effectTarget)
                            {
                                Complete(objective);
                                break;
                            }
                        }
                    }
                    break;
                case MissionTriggerEffect.SetFlag:
                    if (campaign != null) campaign.SetWorldFlag(trigger.effectTarget);
                    break;
                case MissionTriggerEffect.UnlockMission:
                    if (!string.IsNullOrEmpty(trigger.effectTarget) &&
                        !unlockedMissions.Contains(trigger.effectTarget))
                        unlockedMissions.Add(trigger.effectTarget);
                    break;
                case MissionTriggerEffect.StartMission:
                    StartMission(trigger.effectTarget);
                    break;
                case MissionTriggerEffect.FailMission:
                    active = null;
                    activeMissionId = "";
                    GameEventBus.Publish(new MissionFailedEvent(definition.id));
                    GameNotifications.Show("Mission failed: " + definition.title + ".");
                    Changed?.Invoke();
                    break;
                case MissionTriggerEffect.SaveCheckpoint:
                    // The save controller listens to mission changes and writes
                    // the checkpoint; a trigger never writes the file itself.
                    break;
            }
        }

        public bool IsObjectiveComplete(string missionId, string objectiveId)
        {
            if (string.IsNullOrEmpty(missionId) || string.IsNullOrEmpty(objectiveId))
                return false;
            return completedObjectives.Contains(missionId + ":" + objectiveId);
        }

        public ObjectiveDefinition CurrentObjective
        {
            get
            {
                if (active == null) return null;
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    if (objective != null && !objective.optional &&
                        !IsObjectiveComplete(active.id, objective.id))
                        return objective;
                }
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    if (objective != null && !IsObjectiveComplete(active.id, objective.id))
                        return objective;
                }
                return null;
            }
        }

        public int CompletedPrimaryCount
        {
            get
            {
                if (active == null) return 0;
                int count = 0;
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    if (objective != null && !objective.optional &&
                        IsObjectiveComplete(active.id, objective.id)) count++;
                }
                return count;
            }
        }

        public int PrimaryCount
        {
            get
            {
                if (active == null) return 0;
                int count = 0;
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    if (objective != null && !objective.optional) count++;
                }
                return count;
            }
        }

        public string CurrentObjectiveMarker => CurrentObjective != null
            ? CurrentObjective.markerId
            : "";

        public MissionDefinition FindDefinition(string id)
        {
            if (definitions.Count == 0) BuildDefinitions();
            for (int i = 0; i < definitions.Count; i++)
                if (definitions[i].id == id) return definitions[i];
            return null;
        }

        public bool IsUnlocked(string id)
        {
            MissionDefinition definition = FindDefinition(id);
            return definition != null && definition.playable &&
                   (definition.startUnlocked || unlockedMissions.Contains(id) ||
                    completedMissions.Contains(id));
        }

        public MissionSnapshot Capture()
        {
            var snapshot = new MissionSnapshot
            {
                activeMissionId = activeMissionId
            };
            snapshot.completedMissions.AddRange(completedMissions);
            snapshot.unlockedMissions.AddRange(unlockedMissions);
            snapshot.completedObjectives.AddRange(completedObjectives);
            snapshot.firedTriggers.AddRange(firedTriggers);
            return snapshot;
        }

        public void Restore(MissionSnapshot snapshot)
        {
            completedMissions.Clear();
            unlockedMissions.Clear();
            completedObjectives.Clear();
            firedTriggers.Clear();
            // A null snapshot is an empty campaign, not "keep the current
            // mission". Leaking the previous id here made a reset keep the old
            // mission active and refuse to start M1.
            activeMissionId = snapshot != null
                ? snapshot.activeMissionId ?? ""
                : "";
            beachTimer = 0f;
            if (snapshot != null)
            {
                if (snapshot.completedMissions != null)
                    completedMissions.AddRange(snapshot.completedMissions);
                if (snapshot.unlockedMissions != null)
                    unlockedMissions.AddRange(snapshot.unlockedMissions);
                if (snapshot.completedObjectives != null)
                    completedObjectives.AddRange(snapshot.completedObjectives);
                if (snapshot.firedTriggers != null)
                    firedTriggers.AddRange(snapshot.firedTriggers);
            }
            active = string.IsNullOrEmpty(activeMissionId) ? null : FindDefinition(activeMissionId);
            Changed?.Invoke();
        }

        public void Configure(PlayerInventory bag, PlayerSurvival body)
        {
            Configure(bag, body, contentCatalog, campaign);
        }

        public void Configure(PlayerInventory bag, PlayerSurvival body,
            Phase7AContentCatalog catalog, CampaignStateService campaignState = null)
        {
            inventory = bag;
            survival = body;
            contentCatalog = catalog;
            campaign = campaignState;
            BuildDefinitions();
            EnsureSubscribed();
        }

        public void ConfigureCatalog(Phase7AContentCatalog catalog)
        {
            contentCatalog = catalog;
            BuildDefinitions();
        }

        private void LoadCatalog()
        {
            if (contentCatalog != null) return;
            contentCatalog = Resources.Load<Phase7AContentCatalog>(
                "Phase7A/Phase7AContentCatalog");
        }

        private void BuildDefinitions()
        {
            definitions.Clear();
            LoadCatalog();
            if (contentCatalog == null || contentCatalog.missions == null) return;
            for (int i = 0; i < contentCatalog.missions.Count; i++)
            {
                MissionDefinition mission = contentCatalog.missions[i];
                if (mission != null) definitions.Add(mission);
            }
        }
    }
}

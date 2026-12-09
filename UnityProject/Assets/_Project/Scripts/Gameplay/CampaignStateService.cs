using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class FactionTrustState
    {
        public string factionId = "";
        public int value;
    }

    [Serializable]
    public sealed class RelationshipState
    {
        public string characterId = "";
        public int value;
        public string state = "";
    }

    [Serializable]
    public sealed class DialogueChoiceState
    {
        public string dialogueId = "";
        public string nodeId = "";
        public string choiceId = "";
        public string value = "";
    }

    [Serializable]
    public sealed class NpcState
    {
        public string npcId = "";
        public string state = "";
        public string locationId = "";
    }

    [Serializable]
    public sealed class EndingGateState
    {
        public string endingId = "";
        public bool unlocked;
        public string evidence = "";
    }

    [Serializable]
    public sealed class WorldStateEntry
    {
        public string key = "";
        public string value = "";
    }

    /// <summary>
    /// Persistent campaign state that is wider than the Phase 6 slice: world
    /// flags, faction trust, character relationships, dialogue choices and seen
    /// nodes, NPC states, ending gates and cinematics. MissionService writes
    /// rewards and trigger flags here; the save controller serialises the whole
    /// snapshot. Nothing in this class is written back into a data asset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CampaignStateService : MonoBehaviour
    {
        [SerializeField] private List<string> worldFlags = new List<string>();
        [SerializeField] private List<FactionTrustState> trust = new List<FactionTrustState>();
        [SerializeField] private List<RelationshipState> relationships =
            new List<RelationshipState>();
        [SerializeField] private List<DialogueChoiceState> dialogueChoices =
            new List<DialogueChoiceState>();
        [SerializeField] private List<string> seenDialogueNodes = new List<string>();
        [SerializeField] private List<NpcState> npcs = new List<NpcState>();
        [SerializeField] private List<EndingGateState> endingGates =
            new List<EndingGateState>();
        [SerializeField] private List<string> cinematics = new List<string>();
        [SerializeField] private List<WorldStateEntry> worldState =
            new List<WorldStateEntry>();

        public event Action Changed;

        public IReadOnlyList<string> WorldFlags => worldFlags;
        public IReadOnlyList<FactionTrustState> Trust => trust;
        public IReadOnlyList<RelationshipState> Relationships => relationships;
        public IReadOnlyList<DialogueChoiceState> DialogueChoices => dialogueChoices;
        public IReadOnlyList<string> SeenDialogueNodes => seenDialogueNodes;
        public IReadOnlyList<NpcState> Npcs => npcs;
        public IReadOnlyList<EndingGateState> EndingGates => endingGates;
        public IReadOnlyList<string> Cinematics => cinematics;
        public IReadOnlyList<WorldStateEntry> WorldState => worldState;

        public bool HasWorldFlag(string key)
        {
            return !string.IsNullOrEmpty(key) && worldFlags.Contains(key);
        }

        public void SetWorldFlag(string key)
        {
            if (string.IsNullOrEmpty(key) || worldFlags.Contains(key)) return;
            worldFlags.Add(key);
            Changed?.Invoke();
        }

        public void ClearWorldFlag(string key)
        {
            if (worldFlags.Remove(key)) Changed?.Invoke();
        }

        public int GetTrust(string factionId)
        {
            FactionTrustState entry = FindTrust(factionId);
            return entry != null ? entry.value : 0;
        }

        public void SetTrust(string factionId, int value)
        {
            if (string.IsNullOrEmpty(factionId)) return;
            FactionTrustState entry = FindTrust(factionId);
            if (entry == null)
            {
                entry = new FactionTrustState { factionId = factionId };
                trust.Add(entry);
            }
            entry.value = value;
            Changed?.Invoke();
        }

        public void AddTrust(string factionId, int delta)
        {
            SetTrust(factionId, GetTrust(factionId) + delta);
        }

        public int GetRelationship(string characterId)
        {
            RelationshipState entry = FindRelationship(characterId);
            return entry != null ? entry.value : 0;
        }

        public string GetRelationshipState(string characterId)
        {
            RelationshipState entry = FindRelationship(characterId);
            return entry != null ? entry.state : "";
        }

        public void SetRelationship(string characterId, int value, string state = null)
        {
            if (string.IsNullOrEmpty(characterId)) return;
            RelationshipState entry = FindRelationship(characterId);
            if (entry == null)
            {
                entry = new RelationshipState { characterId = characterId };
                relationships.Add(entry);
            }
            entry.value = value;
            if (state != null) entry.state = state;
            Changed?.Invoke();
        }

        public void RecordChoice(string dialogueId, string nodeId, string choiceId,
            string value = "")
        {
            if (string.IsNullOrEmpty(dialogueId) || string.IsNullOrEmpty(choiceId)) return;
            if (HasChosen(dialogueId, choiceId)) return;
            dialogueChoices.Add(new DialogueChoiceState
            {
                dialogueId = dialogueId,
                nodeId = nodeId,
                choiceId = choiceId,
                value = value ?? ""
            });
            Changed?.Invoke();
        }

        public bool HasChosen(string dialogueId, string choiceId)
        {
            for (int i = 0; i < dialogueChoices.Count; i++)
            {
                DialogueChoiceState choice = dialogueChoices[i];
                if (choice != null && choice.dialogueId == dialogueId &&
                    choice.choiceId == choiceId) return true;
            }
            return false;
        }

        public string ChoiceValue(string dialogueId, string choiceId)
        {
            for (int i = 0; i < dialogueChoices.Count; i++)
            {
                DialogueChoiceState choice = dialogueChoices[i];
                if (choice != null && choice.dialogueId == dialogueId &&
                    choice.choiceId == choiceId) return choice.value;
            }
            return "";
        }

        public void MarkDialogueNodeSeen(string dialogueId, string nodeId)
        {
            string key = dialogueId + ":" + nodeId;
            if (string.IsNullOrEmpty(dialogueId) || string.IsNullOrEmpty(nodeId) ||
                seenDialogueNodes.Contains(key)) return;
            seenDialogueNodes.Add(key);
            Changed?.Invoke();
        }

        public bool HasSeenDialogueNode(string dialogueId, string nodeId)
        {
            return seenDialogueNodes.Contains(dialogueId + ":" + nodeId);
        }

        public void SetNpcState(string npcId, string state, string locationId = null)
        {
            if (string.IsNullOrEmpty(npcId)) return;
            NpcState entry = FindNpc(npcId);
            if (entry == null)
            {
                entry = new NpcState { npcId = npcId };
                npcs.Add(entry);
            }
            entry.state = state ?? "";
            if (locationId != null) entry.locationId = locationId;
            Changed?.Invoke();
        }

        public string GetNpcState(string npcId)
        {
            NpcState entry = FindNpc(npcId);
            return entry != null ? entry.state : "";
        }

        public void UnlockEnding(string endingId, string evidence = "")
        {
            if (string.IsNullOrEmpty(endingId)) return;
            EndingGateState entry = FindEnding(endingId);
            if (entry == null)
            {
                entry = new EndingGateState { endingId = endingId };
                endingGates.Add(entry);
            }
            entry.unlocked = true;
            entry.evidence = evidence ?? "";
            Changed?.Invoke();
        }

        public bool IsEndingUnlocked(string endingId)
        {
            EndingGateState entry = FindEnding(endingId);
            return entry != null && entry.unlocked;
        }

        public void MarkCinematicSeen(string cinematicId)
        {
            if (string.IsNullOrEmpty(cinematicId) || cinematics.Contains(cinematicId)) return;
            cinematics.Add(cinematicId);
            Changed?.Invoke();
        }

        public bool HasSeenCinematic(string cinematicId)
        {
            return !string.IsNullOrEmpty(cinematicId) && cinematics.Contains(cinematicId);
        }

        public void SetWorldState(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            WorldStateEntry entry = FindWorldState(key);
            if (entry == null)
            {
                entry = new WorldStateEntry { key = key };
                worldState.Add(entry);
            }
            entry.value = value ?? "";
            Changed?.Invoke();
        }

        public string GetWorldState(string key)
        {
            WorldStateEntry entry = FindWorldState(key);
            return entry != null ? entry.value : "";
        }

        public CampaignSnapshot Capture()
        {
            var snapshot = new CampaignSnapshot();
            snapshot.worldFlags.AddRange(worldFlags);
            snapshot.seenDialogueNodes.AddRange(seenDialogueNodes);
            snapshot.cinematics.AddRange(cinematics);
            for (int i = 0; i < trust.Count; i++)
            {
                if (trust[i] == null) continue;
                snapshot.trust.Add(new FactionTrustState
                {
                    factionId = trust[i].factionId,
                    value = trust[i].value
                });
            }
            for (int i = 0; i < relationships.Count; i++)
            {
                if (relationships[i] == null) continue;
                snapshot.relationships.Add(new RelationshipState
                {
                    characterId = relationships[i].characterId,
                    value = relationships[i].value,
                    state = relationships[i].state
                });
            }
            for (int i = 0; i < dialogueChoices.Count; i++)
            {
                if (dialogueChoices[i] == null) continue;
                snapshot.dialogueChoices.Add(new DialogueChoiceState
                {
                    dialogueId = dialogueChoices[i].dialogueId,
                    nodeId = dialogueChoices[i].nodeId,
                    choiceId = dialogueChoices[i].choiceId,
                    value = dialogueChoices[i].value
                });
            }
            for (int i = 0; i < npcs.Count; i++)
            {
                if (npcs[i] == null) continue;
                snapshot.npcs.Add(new NpcState
                {
                    npcId = npcs[i].npcId,
                    state = npcs[i].state,
                    locationId = npcs[i].locationId
                });
            }
            for (int i = 0; i < endingGates.Count; i++)
            {
                if (endingGates[i] == null) continue;
                snapshot.endingGates.Add(new EndingGateState
                {
                    endingId = endingGates[i].endingId,
                    unlocked = endingGates[i].unlocked,
                    evidence = endingGates[i].evidence
                });
            }
            for (int i = 0; i < worldState.Count; i++)
            {
                if (worldState[i] == null) continue;
                snapshot.worldState.Add(new WorldStateEntry
                {
                    key = worldState[i].key,
                    value = worldState[i].value
                });
            }
            return snapshot;
        }

        public void Restore(CampaignSnapshot snapshot)
        {
            worldFlags.Clear();
            trust.Clear();
            relationships.Clear();
            dialogueChoices.Clear();
            seenDialogueNodes.Clear();
            npcs.Clear();
            endingGates.Clear();
            cinematics.Clear();
            worldState.Clear();
            if (snapshot != null)
            {
                if (snapshot.worldFlags != null) worldFlags.AddRange(snapshot.worldFlags);
                if (snapshot.seenDialogueNodes != null)
                    seenDialogueNodes.AddRange(snapshot.seenDialogueNodes);
                if (snapshot.cinematics != null) cinematics.AddRange(snapshot.cinematics);
                CopyTrust(snapshot.trust);
                CopyRelationships(snapshot.relationships);
                CopyChoices(snapshot.dialogueChoices);
                CopyNpcs(snapshot.npcs);
                CopyEndings(snapshot.endingGates);
                CopyWorldState(snapshot.worldState);
            }
            Changed?.Invoke();
        }

        public void ConfigureForTests()
        {
            worldFlags.Clear();
            trust.Clear();
            relationships.Clear();
            dialogueChoices.Clear();
            seenDialogueNodes.Clear();
            npcs.Clear();
            endingGates.Clear();
            cinematics.Clear();
            worldState.Clear();
        }

        private void CopyTrust(List<FactionTrustState> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    trust.Add(new FactionTrustState
                    {
                        factionId = source[i].factionId,
                        value = source[i].value
                    });
        }

        private void CopyRelationships(List<RelationshipState> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    relationships.Add(new RelationshipState
                    {
                        characterId = source[i].characterId,
                        value = source[i].value,
                        state = source[i].state
                    });
        }

        private void CopyChoices(List<DialogueChoiceState> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    dialogueChoices.Add(new DialogueChoiceState
                    {
                        dialogueId = source[i].dialogueId,
                        nodeId = source[i].nodeId,
                        choiceId = source[i].choiceId,
                        value = source[i].value
                    });
        }

        private void CopyNpcs(List<NpcState> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    npcs.Add(new NpcState
                    {
                        npcId = source[i].npcId,
                        state = source[i].state,
                        locationId = source[i].locationId
                    });
        }

        private void CopyEndings(List<EndingGateState> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    endingGates.Add(new EndingGateState
                    {
                        endingId = source[i].endingId,
                        unlocked = source[i].unlocked,
                        evidence = source[i].evidence
                    });
        }

        private void CopyWorldState(List<WorldStateEntry> source)
        {
            if (source == null) return;
            for (int i = 0; i < source.Count; i++)
                if (source[i] != null)
                    worldState.Add(new WorldStateEntry
                    {
                        key = source[i].key,
                        value = source[i].value
                    });
        }

        private FactionTrustState FindTrust(string factionId)
        {
            for (int i = 0; i < trust.Count; i++)
                if (trust[i] != null && trust[i].factionId == factionId) return trust[i];
            return null;
        }

        private RelationshipState FindRelationship(string characterId)
        {
            for (int i = 0; i < relationships.Count; i++)
                if (relationships[i] != null &&
                    relationships[i].characterId == characterId) return relationships[i];
            return null;
        }

        private NpcState FindNpc(string npcId)
        {
            for (int i = 0; i < npcs.Count; i++)
                if (npcs[i] != null && npcs[i].npcId == npcId) return npcs[i];
            return null;
        }

        private EndingGateState FindEnding(string endingId)
        {
            for (int i = 0; i < endingGates.Count; i++)
                if (endingGates[i] != null && endingGates[i].endingId == endingId)
                    return endingGates[i];
            return null;
        }

        private WorldStateEntry FindWorldState(string key)
        {
            for (int i = 0; i < worldState.Count; i++)
                if (worldState[i] != null && worldState[i].key == key) return worldState[i];
            return null;
        }
    }

    [Serializable]
    public sealed class CampaignSnapshot
    {
        public List<string> worldFlags = new List<string>();
        public List<FactionTrustState> trust = new List<FactionTrustState>();
        public List<RelationshipState> relationships = new List<RelationshipState>();
        public List<DialogueChoiceState> dialogueChoices = new List<DialogueChoiceState>();
        public List<string> seenDialogueNodes = new List<string>();
        public List<NpcState> npcs = new List<NpcState>();
        public List<EndingGateState> endingGates = new List<EndingGateState>();
        public List<string> cinematics = new List<string>();
        public List<WorldStateEntry> worldState = new List<WorldStateEntry>();
    }
}

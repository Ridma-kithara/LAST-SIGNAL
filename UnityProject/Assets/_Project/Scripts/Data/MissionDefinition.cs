using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    public enum MissionTriggerType
    {
        OnEnter,
        OnInteract,
        OnItem,
        OnFlag,
        OnTimer,
        OnDialogue,
        OnCombat
    }

    public enum MissionTriggerEffect
    {
        CompleteObjective,
        SetFlag,
        UnlockMission,
        StartMission,
        FailMission,
        SaveCheckpoint
    }

    [Serializable]
    public sealed class MissionTriggerDefinition
    {
        public string id = "";
        public MissionTriggerType type = MissionTriggerType.OnFlag;
        public string target = "";
        public MissionTriggerEffect effect = MissionTriggerEffect.CompleteObjective;
        public string effectTarget = "";
        public bool repeatable;
        [Min(0f)] public float timerSeconds;
    }

    [Serializable]
    public sealed class SavePointDefinition
    {
        public string id = "";
        public string label = "";
        public bool autosave = true;
    }

    [Serializable]
    public sealed class MissionRewardDefinition
    {
        public string itemId = "";
        [Min(1)] public int amount = 1;
        public string flag = "";
        public string factionId = "";
        public int trustDelta;
        public string unlockMissionId = "";
    }

    /// <summary>
    /// Production Bible §L.4.1 mission asset. One asset describes one mission;
    /// objectives are separate assets so the validator and the authoring flow
    /// can check every objective independently. Runtime state is never written
    /// into these assets.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Mission", fileName = "MIS_")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string id = "";
        public string title = "";
        [Min(1)] public int act = 1;
        public string regionId = "";
        [Min(1)] public int estimatedMinutes = 1;
        [TextArea(2, 6)] public string summary = "";
        public string location = "";
        public string canonSource = "";

        [Header("Runtime")]
        public bool playable;
        public bool startUnlocked;
        public string autoStartMissionId = "";

        [Header("Content")]
        public List<ObjectiveDefinition> objectives = new List<ObjectiveDefinition>();
        public List<MissionTriggerDefinition> triggers = new List<MissionTriggerDefinition>();
        public List<string> dependencies = new List<string>();
        public List<SavePointDefinition> savePoints = new List<SavePointDefinition>();
        public List<string> testCaseIds = new List<string>();
        public DialogueGraph dialogue;
        public List<MissionRewardDefinition> rewards = new List<MissionRewardDefinition>();
        public List<string> tags = new List<string>();
    }
}

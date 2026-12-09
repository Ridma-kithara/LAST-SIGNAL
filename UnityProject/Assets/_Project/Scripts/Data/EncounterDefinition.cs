using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    [Serializable]
    public sealed class EncounterSpawn
    {
        public string enemyId = "";
        [Min(1)] public int count = 1;
        public string spawnPoint = "";
    }

    [Serializable]
    public sealed class EncounterWave
    {
        public string id = "";
        [Min(0)] public int delaySeconds;
        public List<EncounterSpawn> spawns = new List<EncounterSpawn>();
    }

    /// <summary>
    /// Production Bible §L.4.1 encounter asset. Spawns, waves, triggers and the
    /// exit condition are data; the encounter runtime belongs to the AI phase.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Encounter", fileName = "ENC_")]
    public sealed class EncounterDefinition : ScriptableObject
    {
        public string id = "";
        public string displayName = "";
        public string regionId = "";
        public bool repeatable;
        public string exitCondition = "";
        public string canonSource = "";
        public List<EncounterSpawn> spawns = new List<EncounterSpawn>();
        public List<EncounterWave> waves = new List<EncounterWave>();
        public List<MissionTriggerDefinition> triggers =
            new List<MissionTriggerDefinition>();
    }
}

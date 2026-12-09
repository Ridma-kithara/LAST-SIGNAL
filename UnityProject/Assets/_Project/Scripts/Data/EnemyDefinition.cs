using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    [Serializable]
    public sealed class EnemyStats
    {
        [Min(1f)] public float maxHealth = 100f;
        [Min(0f)] public float damage = 10f;
        [Min(0f)] public float speed = 3f;
        [Min(0f)] public float armor;
    }

    [Serializable]
    public sealed class EnemyPerception
    {
        [Min(0f)] public float sightRange = 40f;
        [Min(0f)] public float hearingRange = 20f;
        [Range(0f, 360f)] public float fieldOfView = 110f;
        [Min(0f)] public float alertMemorySeconds = 12f;
    }

    [Serializable]
    public sealed class EnemyBehaviour
    {
        public string archetype = "";
        public string combatStyle = "";
        public bool patrols = true;
        public bool canCallBackup;
    }

    [Serializable]
    public sealed class LootEntry
    {
        public string itemId = "";
        [Min(1)] public int amount = 1;
        [Range(0f, 1f)] public float chance = 1f;
    }

    /// <summary>
    /// Production Bible §L.4.1 enemy archetype asset. Art and rigging are
    /// ENM-12 / 8A work; this asset defines the gameplay data contract only.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Enemy", fileName = "ENM_")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        public string id = "";
        public string displayName = "";
        public string factionId = "";
        public bool provisional;
        public string canonSource = "";
        public EnemyStats stats = new EnemyStats();
        public EnemyPerception perception = new EnemyPerception();
        public EnemyBehaviour behaviour = new EnemyBehaviour();
        public List<LootEntry> loot = new List<LootEntry>();
    }
}
